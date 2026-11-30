using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;
using System.IO;
using System.Net;
using System.Xml;
using System.Security.Authentication;
using System.Text;
using System.Threading;

namespace NEXTEP.Gateway.Sync.Business
{
    /// <summary>
    /// Xenial Sync
    /// </summary>
    public class XenialSync : BaseSync
    {
        private const string XENIAL_PUT_MENU = "menu?timestamp=";
        private const string XENIAL_GET_MENU_STATUS = "menu-status/";
        private const string XENIAL_GET_MENU = "menu/";

        public const string METHOD_GET = "GET";
        public const string METHOD_POST = "POST";
        public const string METHOD_PUT = "PUT";

        private XmlElement _settingsXml;
        private OAuth2 _accessToken;

        private string GetSetting(string setting, string locationId, string defaultValue)
        {
            XmlElement settingsXml = null;
            string settingValue = string.Empty;

            if (string.IsNullOrWhiteSpace(settingValue))
            {
                if (!string.IsNullOrWhiteSpace(locationId))
                {
                    settingsXml = (XmlElement)_settingsXml.SelectSingleNode("xenLocation[@id='" + locationId + "']");
                }
                else
                {
                    settingsXml = _settingsXml;
                }

                if (settingsXml != null)
                {
                    settingValue = settingsXml.GetAttribute(setting);
                }
            }

            if (string.IsNullOrWhiteSpace(settingValue))
            {
                return defaultValue;
            }

            return settingValue;
        }

        private string XPRTApiEndPoint => GetSetting("xprtapiendpoint", string.Empty, ""); // token integrator api
        private string XMEApiEndPoint => GetSetting("xmeapiendpoint", string.Empty, ""); // menu engine api
        private string ProductionCompanyId => GetSetting("productioncompanyid", string.Empty, ""); // designated by Xenial
        private bool PresetBundlePricing => Convert.ToBoolean(GetSetting("presetbundlepricing", string.Empty, "false")); // specifies if the customer menu has default pricing preset on bundles

        private string SiteId(string locationId)
        {
            return GetSetting("xensiteid", locationId, string.Empty);
        }
        private string APIKeyId(string locationId)
        {
            return GetSetting("apikeyid", locationId, string.Empty);
        }
        private string APIKeySecret(string locationId)
        {
            return GetSetting("apikeysecret", locationId, string.Empty);
        }

        /// <summary>
        /// Retrieve the POS interface settings from the server config, and request the menu items from the 3rd party api
        /// </summary>
        /// <returns></returns>
        protected override List<SynchronizationItem> GetItemsToProcess()
        {
            List<SynchronizationItem> xenItems = new List<SynchronizationItem>();
            string menuId = string.Empty; // MSG TODO: how does the webhook pass the menuid to this point? 

            try
            {
                // grab the xenial POS Interface settings
                _settingsXml = (XmlElement)GetServerConfigXml.SelectSingleNode("configuration/custom-settings/xenial");

                // only sync the items if the xenial settings were found
                if (_settingsXml != null)
                {
                    // if the menuid is provided, the process of building the list of menu items can be skipped (coming in a future update - MSG)
                    if (!string.IsNullOrEmpty(menuId))
                    {
                        xenItems = GetXenialItems(Location.LocationIdentifier, menuId);
                    }
                    else
                    {
                        xenItems = BuildRetrieveXenialItems(Location.LocationIdentifier);
                    }
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, $"XenialSync.GetItemsToProcess: Failed to retrieve the pos interface settings for location {Location.LocationId}. Unable to request an updated list of menu items.");
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }

            return xenItems;
        }

        private List<SynchronizationItem> BuildRetrieveXenialItems(string locationId)
        {
            List<SynchronizationItem> xenialItems = new List<SynchronizationItem>();

            try
            {
                // make the PUT call to build the menu
                string menuId = string.Empty;
                string timestamp = string.Empty;
                string url = $"{XMEApiEndPoint}{XENIAL_PUT_MENU}{DateTime.Now.ToString("yyyy-MM-dd")}T23:59:59.590Z";

                // menu items build format settings
                XenialMenuBuildParams xenialMenuBuildParams = new XenialMenuBuildParams();
                xenialMenuBuildParams.include_inactive = false;
                xenialMenuBuildParams.menu_type = "price";
                xenialMenuBuildParams.include_default_bundle_products = "true";

                JavaScriptSerializer js = new JavaScriptSerializer();
                string menuBuildParams = js.Serialize(xenialMenuBuildParams);

                // initiate a new menu build
                string jsonObj = CallAPI(string.Empty, locationId, false, url, METHOD_PUT, menuBuildParams);
                if (jsonObj.Length > 0)
                {
                    BuildMenuResponse buildMenuResp = new BuildMenuResponse();
                    buildMenuResp = js.Deserialize<BuildMenuResponse>(jsonObj);
                    menuId = buildMenuResp.mcid;
                    timestamp = buildMenuResp.timestamp;
                    Logger.Publish(Log.LogLevel.Informational, $"XenialSync.BuildRetrieveXenialItems: Initiated build for menu {menuId} at {timestamp} for location {locationId}");
                }
                else
                {
                    throw new Exception($"XenialSync.BuildRetrieveXenialItems: Failed to initiate menu build for location {locationId}");
                }

                // verify that the menu build process was successful and is now available
                if (!string.IsNullOrEmpty(menuId))
                {
                    string menuStatus = "pending";
                    DateTime timerStart = DateTime.UtcNow;
                    double maxWaitPeriod = 5.0;
                    while (menuStatus.ToLower() == "pending" && DateTime.UtcNow <= timerStart.AddMinutes(maxWaitPeriod))
                    {
                        // allow the menu build process time to complete before verifying the status
                        // set to every 30 seconds to avoid spamming the API
                        Thread.Sleep(TimeSpan.FromMinutes(0.5));

                        // check the menu build status
                        url = $"{XMEApiEndPoint}{XENIAL_GET_MENU_STATUS}{menuId}";
                        jsonObj = CallAPI(string.Empty, locationId, false, url, METHOD_GET);
                        if (jsonObj != null)
                        {
                            MenuStatusResponse menuStatusResp = new MenuStatusResponse();
                            menuStatusResp = js.Deserialize<MenuStatusResponse>(jsonObj);
                            menuStatus = menuStatusResp.status;
                            string xenialSiteId = menuStatusResp.site_id;

                            if (menuStatus.ToLower() == "available")
                            {
                                TimeSpan timeToComplete = DateTime.UtcNow.Subtract(timerStart);
                                Logger.Publish(Log.LogLevel.Informational, $"XenialSync.BuildRetrieveXenialItems: Menu build {menuId} is available for location {locationId} | Xenial site id {xenialSiteId} | Minutes to complete: {timeToComplete.TotalMinutes}");
                                // menu is ready. update the items.
                                xenialItems = GetXenialItems(locationId, menuId);
                            }
                            else if (menuStatus.ToLower() == "pending")
                            {
                                Logger.Publish(Log.LogLevel.Informational, $"XenialSync.BuildRetrieveXenialItems: Menu build {menuId} still pending for location {locationId} | Xenial site id {xenialSiteId}");
                            }
                        }
                        else
                        {
                            menuStatus = "notfound";
                            throw new Exception($"XenialSync.BuildRetrieveXenialItems: Failed to confirm menu build status for location {locationId}");
                        }
                    }

                    if (menuStatus.ToLower() == "pending" && DateTime.UtcNow > timerStart.AddMinutes(maxWaitPeriod))
                    {
                        Logger.Publish(Log.LogLevel.Informational, $"XenialSync.BuildRetrieveXenialItems: Menu build {menuId} was still pending after the max wait period of {maxWaitPeriod} minutes had expired for location {locationId}");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"XenialSync.BuildRetrieveXenialItems: failed for Location {locationId}");
                xenialItems = null;
            }

            return xenialItems;
        }

        private List<SynchronizationItem> GetXenialItems(string locationId, string menuId)
        {
            Logger.Publish(Log.LogLevel.Informational, $"XenialSync.GetXenialItems: Start for Location {locationId} | Xenial location {SiteId(locationId)}");
            if (PresetBundlePricing)
            {
                Logger.Publish(Log.LogLevel.Informational, $"XenialSync.GetXenialItems: Preset bundle pricing is enabled. The provided unit_price will be assigned to all bundle items for Location {locationId} | Xenial location {SiteId(locationId)}");
            }

            List<SynchronizationItem> xenialItems = new List<SynchronizationItem>();
            string xenialLocationId = SiteId(locationId);
            string posId = string.Empty;
            JavaScriptSerializer js = new JavaScriptSerializer();

            try
            {
                string name = string.Empty;
                decimal unitPrice = 0.0m;

                // call the xenial api 
                string url = $"{XMEApiEndPoint}{XENIAL_GET_MENU}{menuId}";
                string strItemsJson = CallAPI(string.Empty, locationId, false, url, METHOD_GET);
                if (strItemsJson.Length > 0)
                {
                    List<Tuple<string, XenialProduct>> standardItemList = new List<Tuple<string, XenialProduct>>();
                    List<Tuple<string, XenialProduct>> bundleSetList = new List<Tuple<string, XenialProduct>>();

                    XenialPriceFormattedItems xenPriceFormattedItems = new XenialPriceFormattedItems();
                    xenPriceFormattedItems = js.Deserialize<XenialPriceFormattedItems>(strItemsJson);
                    XenialProduct[] xenProducts = xenPriceFormattedItems.items[0].products;

                    // save for creating an easy csv format in the logs for exporting items and pricing for menu building team - MSG 
                    //Logger.Publish(Log.LogLevel.Informational, $",Product Id,Name,Price,Active,IsBundle");

                    // loop through the items and collect the posid, name, availabilty(may only be present when false), and pricing
                    foreach (XenialProduct xenProduct in xenProducts)
                    {
                        unitPrice = 0.0m;
                        posId = xenProduct.product_id;
                        name = xenProduct.name;
                        bool isAvailable = true;
                        bool isBundle = false;

                        // check for availabilty flag
                        if (xenProduct.is_available != null)
                        {
                            isAvailable = (xenProduct.is_available == true);
                        }

                        // check for bundle (combo meal) flag
                        if (xenProduct.is_bundle != null)
                        {
                            isBundle = (xenProduct.is_bundle == true);
                        }

                        // if this is a bundle, and the default items are defined, stow the bundle in a list for processing
                        if (isBundle && xenProduct.default_bundle_product_ids != null)
                        {
                            bundleSetList.Add(new Tuple<string, XenialProduct>(posId, xenProduct));
                            continue;
                        }
                        else
                        {
                            // get the standard unit price
                            unitPrice = (xenProduct.unit_price > 0) ? xenProduct.unit_price : 0;
                            // store the item in a list to use for bundle price processing
                            standardItemList.Add(new Tuple<string, XenialProduct>(posId, xenProduct));
                        }

                        // save for creating an easy csv format in the logs for exporting items and pricing for menu building team - MSG
                        //Logger.Publish(Log.LogLevel.Informational, $",{posId},{name.Replace(",","")},{unitPrice},{isAvailable},False");

                        //save to item list for sync 
                        xenialItems.Add(
                                    new SynchronizationItem
                                    {
                                        POSID = posId,
                                        Text = name,
                                        IsEnabled = isAvailable,
                                        Price = unitPrice
                                    }
                            );
                    }

                    // now calculate the bundle pricing
                    foreach (Tuple<string, XenialProduct> bundleSet in bundleSetList)
                    {
                        string bundlePosId = bundleSet.Item1;
                        XenialProduct bundleJson = bundleSet.Item2;
                        unitPrice = 0.0m;
                        bool isAvailable = true;

                        name = bundleSet.Item2.name;

                        if (!string.IsNullOrEmpty(bundlePosId))
                        {
                            if (PresetBundlePricing)
                            {
                                // get the standard unit price
                                unitPrice = (bundleSet.Item2.unit_price > 0) ? bundleSet.Item2.unit_price : 0;
                            }
                            else
                            {
                                // sum up the bundle price
                                unitPrice = CalculateBundlePrice(locationId, bundlePosId, bundleJson, standardItemList);
                            }

                            // check for availabilty flag
                            if (bundleSet.Item2.is_available != null)
                            {
                                isAvailable = (bundleSet.Item2.is_available == true);
                            }

                            // save for creating an easy csv format in the logs for exporting items and pricing for menu building team - MSG
                            //Logger.Publish(Log.LogLevel.Informational, $",{bundlePosId},{name.Replace(",", "")},{unitPrice},{isAvailable},True");

                            //save to item list for sync 
                            xenialItems.Add(
                                    new SynchronizationItem
                                    {
                                        POSID = bundlePosId,
                                        Text = name,
                                        IsEnabled = isAvailable,
                                        Price = unitPrice
                                    }
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"XenialSync.GetXenialItems: failed on item posid {posId} for Location {locationId} | Xenial location {xenialLocationId}");
            }

            Logger.Publish(Log.LogLevel.Informational, $"XenialSync.GetXenialItems: successfully returned {xenialItems.Count} items using menuid {menuId} for Location {locationId} | Xenial location {xenialLocationId}");
            return xenialItems;
        }

        private decimal CalculateBundlePrice(string locationId, string bundlePosId, XenialProduct bundleJson, List<Tuple<string, XenialProduct>> standardItemList)
        {
            decimal unitPrice = 0.0m;
            string xenialLocationId = SiteId(locationId);

            try
            {
                // iterate through the default items included in the bundle
                foreach (string bundleItem in bundleJson.default_bundle_product_ids)
                {
                    if (!string.IsNullOrEmpty(bundleItem.ToString()))
                    {
                        // pull the default item data from the standard item list
                        Tuple<string, XenialProduct> standardItem = standardItemList.Find(x => x.Item1.Contains(bundleItem.ToString()));
                        if (standardItem != null)
                        {
                            XenialProduct standardItemJson = standardItem.Item2;

                            // the default item needs to exist to determine pricing
                            if (standardItemJson != null)
                            {
                                // check to see if the item has a set of price levels
                                if (standardItemJson.prices != null)
                                {
                                    // pull the price levels
                                    if (standardItemJson.prices.Length > 0)
                                    {
                                        // if only one price level exists, use it
                                        if (standardItemJson.prices.Length == 1)
                                        {
                                            unitPrice += (standardItemJson.prices[0].unit_price > 0.0m) ? standardItemJson.prices[0].unit_price : 0;
                                        }
                                        else if (standardItemJson.prices.Length > 1)
                                        {
                                            // multiple price levels
                                            foreach (XenialPrice bundleItemPriceObj in standardItemJson.prices)
                                            {
                                                // get the parent product ids for each price level
                                                if (bundleItemPriceObj.parent_product_ids != null)
                                                {
                                                    // determine if the parent product id (the posid of the bundle) exists at this price level
                                                    if (bundleItemPriceObj.parent_product_ids.Contains(bundlePosId))
                                                    {
                                                        unitPrice += (bundleItemPriceObj.unit_price > 0.0m) ? bundleItemPriceObj.unit_price : 0;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        // if no price levels are found, use the default unit price if available
                                        unitPrice += (standardItemJson.unit_price > 0.0m) ? standardItemJson.unit_price : 0;
                                    }
                                }
                                else
                                {
                                    // if no price levels are found, use the default unit price if available
                                    unitPrice += (standardItemJson.unit_price > 0.0m) ? standardItemJson.unit_price : 0;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                unitPrice = 0.0m;
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"XenialSync.CalculateBundlePrice: failed to calculate the bundle price for posid {bundlePosId} for Location {locationId} | Xenial location {xenialLocationId}");
            }

            return unitPrice;
        }

        private OAuth2 GetAccessToken(string pcId, string locationId)
        {
            OAuth2 oAuth2 = null;
            try
            {
                string url = $"{XPRTApiEndPoint}integrator/token";

                XenialIntegratorKey xenIntegratorKey = new XenialIntegratorKey();
                xenIntegratorKey.key_id = APIKeyId(locationId);
                xenIntegratorKey.secret_key = APIKeySecret(locationId);

                // call the api
                JavaScriptSerializer js = new JavaScriptSerializer();
                string data = js.Serialize(xenIntegratorKey);
                string jsonObj = CallAPI(pcId, locationId, false, url, METHOD_POST, data, true);

                oAuth2 = new OAuth2();
                oAuth2 = js.Deserialize<OAuth2>(jsonObj);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"XenialSync.GetAccessToken: failed to generate oauth token");
                return null;
            }

            return oAuth2;
        }

        private string CallAPI(string pcId, string locationId, bool validatingDiscount, string url, string method, string data = null, bool gettingToken = false, int retryAttempts = 0)
        {
            Logger.Publish(Log.LogLevel.Informational, $"XenialSync.CallAPI: locationid={locationId}, method={method}, URL={url}");

            if (!gettingToken && !string.IsNullOrEmpty(data))
            {
                Logger.Publish(Log.LogLevel.Debug, $"XenialSync.CallAPI: DATA={data ?? string.Empty}");
            }

            string content = string.Empty;
            JavaScriptSerializer js = new JavaScriptSerializer();
            try
            {
                // Get the OAuth2 token
                if (!gettingToken && (_accessToken == null || _accessToken.access_token == string.Empty))
                {
                    _accessToken = GetAccessToken(pcId, locationId);
                }

                // security protocol required for thread monitor
                const SslProtocols _Tls12 = (SslProtocols)0x00000C00;
                const SecurityProtocolType Tls12 = (SecurityProtocolType)_Tls12;
                ServicePointManager.SecurityProtocol = Tls12;

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

                request.Headers.Add("Cache-Control", "no-cache");
                request.Headers.Add("Accept-Language", "en-us");

                request.ContentType = "application/json";

                // attach the authentication headers to the request
                if (_accessToken != null && _accessToken.access_token != string.Empty)
                {
                    request.Headers.Add("Authorization", $"Bearer {_accessToken.access_token}");
                    request.Headers.Add("X-Company-Id", $"{ProductionCompanyId}");
                    request.Headers.Add("X-Site-Ids", $"{SiteId(locationId)}");
                }

                request.Method = method.ToUpper();
                request.AutomaticDecompression = DecompressionMethods.Deflate | DecompressionMethods.GZip;

                if ((request.Method.Equals(METHOD_POST) || request.Method.Equals(METHOD_PUT)) && data != null)
                {
                    ASCIIEncoding encoder = new ASCIIEncoding();
                    byte[] bdata = encoder.GetBytes(data);
                    request.ContentLength = bdata.Length;
                    request.GetRequestStream().Write(bdata, 0, bdata.Length);
                }

                using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
                {
                    using (Stream stream = response.GetResponseStream())
                    {
                        using (StreamReader sr = new StreamReader(stream))
                        {
                            content = sr.ReadToEnd();
                        }
                    }
                }

                //Logger.Publish(Log.LogLevel.Debug, $"XenialSync.CallAPI: raw content: {content.Replace("\r\n", "")}"); save for debugging
                if (gettingToken)
                {
                    OAuth2 accessToken = new OAuth2();
                    accessToken.access_token = content;
                    content = js.Serialize(accessToken);
                }

                return content;
            }
            catch (WebException wex)
            {
                //if status!=200, then content will contain some error details
                try
                {
                    using (StreamReader sr = new StreamReader(wex.Response.GetResponseStream()))
                    {
                        content = sr.ReadToEnd();
                    }

                    APIError apiErr = APIErrorResponse(content);
                    if (apiErr != null)
                    {
                        // attempt to renew the token, if the request fails due to an authorization error; limit the number of renewal attempts
                        if (retryAttempts < 3 && apiErr.title.ToLower() == "unauthorizederror")
                        {
                            _accessToken = GetAccessToken(pcId, locationId);
                            if (_accessToken != null)
                            {
                                // track the number of attempts to renew the authentication
                                retryAttempts += 1;
                                string recoveredJson = CallAPI(pcId, locationId, false, url, method, data, false, retryAttempts);
                                return recoveredJson;
                            }
                            else
                            {
                                Logger.Publish(Log.LogLevel.Informational, $"XenialSync.CallAPI: Failed to recover from an authorization request error. Integrator token could not be renewed for Revenue Center: {locationId} and PCId: {pcId}");
                                throw new Exception($"Failed to recover from an authorization request error. Integrator token could not be renewed for Revenue Center: {locationId} and PCId: {pcId}");
                            }
                        }

                        Logger.Publish(Log.LogLevel.Informational, $"XenialSync.CallAPI: Xenial API returned {apiErr.status} --> Error: code='{apiErr.id}', error title='{apiErr.title}', error detail='{apiErr.detail}'");
                    }
                }
                catch
                {
                    HttpWebResponse webResponse = wex.Response as HttpWebResponse;
                    Logger.Publish(Log.LogLevel.Informational, $"XenialSync.CallAPI: Web Exception StatusCode='{webResponse.StatusCode}', Descr='{webResponse.StatusDescription}'");
                }
                Logger.Publish(wex);
                throw;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                throw;
            }
        }

        /// <summary>
        /// parses out the errors returned from the xenial api
        /// </summary>
        /// <param name="errObject"></param>
        /// <returns></returns>
        private APIError APIErrorResponse(string errObject)
        {
            JavaScriptSerializer js = new JavaScriptSerializer();
            APIError apiErr = new APIError();
            try
            {
                APIErrors apiErrs = new APIErrors();
                apiErrs = js.Deserialize<APIErrors>(errObject);

                if (apiErrs.errors != null)
                {
                    apiErr = apiErrs.errors[0];
                }
                else
                {
                    APIErrorMessage apiErrMessage = new APIErrorMessage();
                    apiErrMessage = js.Deserialize<APIErrorMessage>(errObject);

                    if (apiErrMessage != null)
                    {
                        apiErr.title = apiErrMessage.error_name;
                        apiErr.detail = apiErrMessage.message;
                    }
                }
            }
            catch
            {
                Logger.Publish(Log.LogLevel.Informational, $"XenialSync.XenialErrorResponse: Failed to parse error. errObject = {errObject}");
                return null;
            }
            return apiErr;
        }
    }
}