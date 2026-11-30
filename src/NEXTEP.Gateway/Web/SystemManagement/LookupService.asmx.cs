using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.IO;
using System.Collections;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common;
using NEXTEP.Gateway.Common.API;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NEXTEP.Gateway.Common.SystemManagement;
using System.Data.SqlClient;
using System.Data;
using NEXTEP.Gateway.Common.Utilities;
using System.Text;
using NEXTEP.Gateway.Common.OnlineOrderingManagement;
using NEXTEP.Gateway.Web.MenuManagement;

namespace NEXTEP.Gateway.Web.SystemManagement
{
    [WebService(Namespace = "NSM.mynextep.net")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class LookupService : System.Web.Services.WebService
    {

        static string AppSettingsPath; //

        public LookupService()
        {
            AppSettingsPath = Server.MapPath("~/Web/SystemManagement/NSM/xml/application-settings.xml");
        }

        [WebMethod]
        public string getLocationID(string customer, string location)
        {
            Authenticate();

            try
            {
                Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(customer, location);
                return loc.LocationId.ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}", "Lookup", "getLocationID", customer, location));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getThemes(string customer)
        {
            Authenticate();

            try
            {
                JArray ja = new JArray();

                ja.Add("");

                Company comp = Company.GetCompany(customer);

                DataSet ds = NEXTEP.Gateway.Common.API.Themes.GetThemes(comp.CompanyId);

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    ja.Add(row[0].ToString());
                }

                return ja.ToString();

            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}", "Lookup", "getThemes", customer));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getMediaLookupValuesForTM(string customer, string location)
        {
            Authenticate();

            try
            {
                XmlDocument applicationsettingsxml;
                XmlNode locationapplicationnode;
                Locations currentLocation = Locations.GetLocation(location);

                applicationsettingsxml = new XmlDocument();
                applicationsettingsxml.Load(AppSettingsPath);
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/lookups");

                Common.API.Configuration config = new Common.API.Configuration(ConfigurationFileType.TMProfile, currentLocation);
                XmlDocument tmprofile = config.Get();

                XmlNodeList lookupNodes = locationapplicationnode.SelectNodes("media");

                JObject jo = new JObject();

                foreach (XmlElement locxml in tmprofile.SelectNodes("/PROFILE/LOCATIONS/LOCATION"))
                {

                    JObject jloc = new JObject();

                    Locations loc = Locations.GetLocation(customer, locxml.GetAttribute("id"));
                    if (loc != null && loc.LocationIdentifier != null)
                    {
                        // TODO
                        foreach (XmlNode lookupNode in lookupNodes)
                        {
                            JArray jlookupdata = new JArray();
                            jlookupdata.Add("");

                            string folder = lookupNode.Attributes["folder"].Value;

                            if (!string.IsNullOrEmpty(loc.Theme.ProductThemeName) && !folder.Equals("Other"))
                            {
                                string[] media = GetProductThemeMediaFileList(customer, loc.Theme.ProductThemeName, folder);

                                if (media == null)
                                {
                                    Logger.Publish(Log.LogLevel.Informational, $"Did not retrive media Company: {customer}, Product Theme {loc.Theme.ProductThemeName}");
                                }
                                else
                                {
                                    foreach (string file in media)
                                    {
                                        jlookupdata.Add(file);
                                    }
                                }
                            }
                            else
                            {
                                DataView dv = NEXTEP.Gateway.Common.API.MediaManagement.GetMedia(customer, loc.Theme.ThemeName, folder);

                                if (dv != null)
                                {
                                    foreach (DataRow dr in dv.Table.Rows)
                                    {
                                        try
                                        {
                                            jlookupdata.Add(dr[0].ToString());
                                        }
                                        catch (Exception) { }
                                    }
                                }
                            }

                            jloc.Add(folder.Replace("/", ""), jlookupdata);
                        }

                        jo.Add(loc.LocationIdentifier, jloc);
                    }
                }

                return jo.ToString();

            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}", "Lookup", "getMediaLookupValues", customer, location));
                Logger.Publish(ex);
                throw;
            }

        }

        internal string[] GetProductThemeMediaFileList(string customerId, string productTheme, string folder)
        {
            Logger.Publish(Log.LogLevel.Informational, string.Format("LookupService.GetMediaFileList - Customer/Product Theme Id: {0}/{1}", customerId, productTheme));
            string customerPath = customerId;
            string mediaPath = Path.Combine(HttpContext.Current.Server.MapPath("~\\ProductThemes"), productTheme, "Media");
            mediaPath = Path.Combine(mediaPath, folder);

            ArrayList supportedFiles = new ArrayList();
            if (Directory.Exists(mediaPath))
            {
                string[] files = Directory.GetFiles(mediaPath, "*.*", SearchOption.AllDirectories);

                // return just the file name
                for (int i = 0; i < files.Length; i++)
                {
                    if (!files[i].EndsWith(".bmp", true, null))
                    {
                        supportedFiles.Add((string)Path.GetFileName(files[i]));
                    }
                }

                return (supportedFiles.Count > 0) ? (string[])supportedFiles.ToArray(typeof(string)) : new string[0];
            }
            else
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Path not found. {0}/{1}; Path: {2}", customerId, productTheme, folder));
                return null;
            }
        }

        [WebMethod]
        public string getMediaLookupValues(string customer, string location)
        {
            Authenticate();


            try
            {
                XmlDocument applicationsettingsxml;
                XmlNode locationapplicationnode;
                Locations currentLocation = Locations.GetLocation(location);

                applicationsettingsxml = new XmlDocument();
                applicationsettingsxml.Load(AppSettingsPath);
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/lookups");

                XmlNodeList lookupNodes = locationapplicationnode.SelectNodes("media");

                JObject jo = new JObject();

                // TODO
                foreach (XmlNode lookupNode in lookupNodes)
                {
                    JArray jlookupdata = new JArray();
                    jlookupdata.Add("");

                    string folder = lookupNode.Attributes["folder"].Value;

                    if (folder == @"html/images/tenders")
                    {
                        DataView dv = NEXTEP.Gateway.Common.API.MediaManagement.GetMedia(customer, currentLocation.Theme.ThemeName, folder);

                        if (dv != null)
                        {
                            jlookupdata.Add("-- Customer Theme --");
                            foreach (DataRow dr in dv.Table.Rows)
                            {
                                try
                                {
                                    jlookupdata.Add(dr[0].ToString());
                                }
                                catch (Exception) { }
                            }
                        }

                        if (currentLocation.Theme.ProductThemeID > 0)
                        {
                            string[] media = GetProductThemeMediaFileList(customer, currentLocation.Theme.ProductThemeName, folder);

                            if (media != null)
                            {
                                jlookupdata.Add("-- Product Theme --");
                                foreach (string file in media)
                                {
                                    jlookupdata.Add(file);
                                }
                            }
                        }
                        jo.Add(folder.Replace("/", ""), jlookupdata);
                    }
                    else if (currentLocation.Theme.ProductThemeID > 0 && (folder == "Sounds"))
                    {
                        if (folder == "Sounds")
                        {
                            //new magic... go to product theme folder
                            string[] media = GetProductThemeMediaFileList(customer, currentLocation.Theme.ProductThemeName, folder);
                            if (media != null)
                            {
                                foreach (string file in media)
                                {
                                    jlookupdata.Add(file);
                                }
                            }
                        }
                        jo.Add(folder.Replace("/", ""), jlookupdata);
                    }
                    else
                    {
                        DataView dv = NEXTEP.Gateway.Common.API.MediaManagement.GetMedia(customer, currentLocation.Theme.ThemeName, folder);

                        if (dv != null)
                        {
                            foreach (DataRow dr in dv.Table.Rows)
                            {
                                try
                                {
                                    jlookupdata.Add(dr[0].ToString());
                                }
                                catch (Exception) { }
                            }
                        }

                        jo.Add(folder.Replace("/", ""), jlookupdata);
                    }
                }

                return jo.ToString();

            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}", "Lookup", "getMediaLookupValues", customer, location));
                Logger.Publish(ex);
                throw;
            }

        }


        [WebMethod]
        public string getLocations(string customer)
        {
            Authenticate();

            try
            {

                JArray ja = new JArray();

                ja.Add("");

                Company comp = Company.GetCompany(customer);

                foreach (Locations x in Locations.GetAllLocationsForCompany(comp))
                {
                    ja.Add(x.LocationIdentifier);
                }

                return ja.ToString();

            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}", "Lookup", "getLocations", customer));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getGenericTenders(string customer, string location)
        {
            Authenticate();

            try
            {
                List<Common.API.PaymentType> genericTypes = Common.API.PaymentType.GetAllGenericPaymentTypes(customer, location);

                JArray ja = new JArray();
                int maxDefaultGenericCount = 10;
                
                for (int i = 0; i < maxDefaultGenericCount; i++)
                {
                   Common.API.PaymentType pt = genericTypes[i];

                   JObject jo = new JObject();
                    jo.Add("paymenttype", pt.PaymentTypeId.ToString().ToLower());
                    jo.Add("enabled", "false");
                    jo.Add("name", pt.Description);
                    jo.Add("preauth", "false");
                    StringBuilder sb = new StringBuilder(pt.PaymentTypeId.ToString().ToLower());
                    sb.Replace("generic", "");
                    sb.Replace("tender", "");
                    jo.Add("paymenttypedisplay", sb.ToString());
                    jo.Add("nextgenerictender", "");
                    jo.Add("required", "false");

                    ja.Add(jo);
                }

                return ja.ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}", "Lookup", "getGenericTenders", customer));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getOrderTypes(string customer, string location)
        {

            Authenticate();
            try
            {
                List<OrderType> orderTypes = OrderType.GetAllGenericOrderTypes(customer, location);
                JArray ja = new JArray();
                foreach (OrderType ot in orderTypes)
                {
                    JObject jo = new JObject();
                    jo.Add("ordertype", ot.OrderTypeId.ToString().ToLower());
                    jo.Add("enabled", "false");
                    jo.Add("name", ot.Description);
                    StringBuilder sb = new StringBuilder(ot.OrderTypeId.ToString().ToLower());
                    sb.Replace("custom", "Custom ");
                    sb.Replace("type", "Type ");
                    jo.Add("ordertypedisplay", sb.ToString());
                    if (sb.ToString().Equals(ot.Description))
                    {
                        jo.Add("visible", false);
                    }
                    else
                    {
                        jo.Add("visible", true);
                    }
                    ja.Add(jo);
                }
                return ja.ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}", "Lookup", "getOrderTypes", customer));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getDiscounts(string customer, string location)
        {
            Authenticate();
            try
            {
                List<Discount> discounts = Discount.GetAllDiscounts(customer, location);
                JArray ja = new JArray();
                foreach (Discount ds in discounts)
                {
                    JObject jo = new JObject();
                    jo.Add("id", ds.DiscountId.ToString().ToLower());
                    jo.Add("name", ds.DiscountName);
                    jo.Add("type", ds.DiscountType);
                    jo.Add("value", ds.DiscountValue);
                    ja.Add(jo);
                }
                return ja.ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}", "Lookup", "getDiscounts", customer));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getDayParts(string customer, string location)
        {
            Authenticate();
            try
            {
                Company comp = Company.GetCompany(customer);
                List<string> dlist = new List<string>();
                JArray ja = new JArray();
                DataTable locationMenuIds = Common.API.MenuManagement.GetLocationMenuIdsForLocation(comp, location);

                foreach (DataRow dr in locationMenuIds.Rows)
                {
                    string locationMenuId = dr["LocationMenuId"].ToString();

                    string dayParts = Common.API.MenuManagement.GetDaypartsForLocation(comp, location, locationMenuId);

                    XmlDocument doc = new XmlDocument();

                    doc.LoadXml(dayParts);
                    XmlElement root = doc.DocumentElement;
                    XmlNodeList list = root.SelectNodes("/DAYPARTS/DAYPART");
                    foreach (XmlNode node in list)
                    {
                        String name = node.Attributes["name"].Value;
                        if (!dlist.Contains(name))
                        {
                            dlist.Add(name);
                            JObject jo = new JObject();
                            jo.Add("daypart", name);
                            ja.Add(jo);
                        }
                    }
                }
                return ja.ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}", "Lookup", "getDayParts", customer));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
		public string GetTimeZones()
		{
			Authenticate();

            try
            {
                JArray ja = new JArray();

                foreach (TimeZoneInfo tz in TimeZoneInfo.GetSystemTimeZones().OrderBy(x => x.Id))
                {
                    ja.Add(tz.Id);
                }

                return ja.ToString();
            }
            catch (Exception ex)
            {

                Logger.Publish(ex);
                throw;
            }
        }


        private void Authenticate()
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "User is not authenticated!");
                throw new Exception("User Not Authenticated!");
            }
        }


        [WebMethod]
        public string getGuestAcountLocalTypes(string customer)
        {
            Authenticate();

            try
            {
                JArray ja = new JArray();

                //add a default value of empty
                JObject jo = new JObject();
                jo.Add("localtypeid", string.Empty);
                jo.Add("name", string.Empty);
                ja.Add(jo);

                //first add account type groups.....
                Company comp = Company.GetCompany(customer);
                DataSet ds = Common.API.GuestAccounts.GuestAccountLocalTypeGroup.Search(comp.CompanyIdentifier, null);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    jo = new JObject();
                    jo.Add("localtypeid", dr["GuestAccountLocalTypeGroupId"].ToString());
                    jo.Add("name", "Group - " + dr["Name"].ToString());
                    ja.Add(jo);
                }

                //then add any account type
                Users user = new Users(User.Identity.Name, true);
                ds = Common.API.GuestAccounts.GuestAccountLocalType.Search(comp.CompanyIdentifier, null, true, user);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    jo = new JObject();
                    jo.Add("localtypeid", dr["LocalTypeId"].ToString());
                    jo.Add("name", dr["Name"].ToString());
                    ja.Add(jo);
                }

                return ja.ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}", "Lookup", "getGuestAcountLocalTypes", customer));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getLocationCreationStatus(string locationId)
        {
            Authenticate();
            string serviceUrl = "";
            Locations currentLocation = Locations.GetLocation(locationId);
            try
            {
                // add the customer/theme to the appropriate service
                if (Modules.GetDataBaseType(currentLocation.CompanyId) == Modules.DataBaseType.Deli)
                {
                    serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Deli_Management;
                }
                else
                {
                    serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
                }

                Logger.Publish(Log.LogLevel.Informational, string.Format($"Create Location Look Up: Customer: {currentLocation.Company.CompanyIdentifier} Location: {currentLocation.LocationIdentifier} Url: {serviceUrl}"));
                /*
                Management mgt = new Management();
                if (!String.IsNullOrWhiteSpace(serviceUrl))
                {
                    mgt.Url = serviceUrl;
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, string.Format($"Create Location Look Up Using Default Url: {mgt.Url}"));
                }
               Common.OnlineOrderingManagement.LocationCreationStatus locationCreationStatus;
                bool locationResultSpecific;
                mgt.LocationExists(currentLocation.Company.CompanyIdentifier, currentLocation.LocationIdentifier, out locationCreationStatus, out locationResultSpecific);
                */
                return "False"; // locationCreationStatus.ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format($"Create Location Look Up Failure: Customer: {currentLocation.Company.CompanyIdentifier} Location: {currentLocation.LocationIdentifier}"));
                Logger.Publish(ex);
                return Common.OnlineOrderingManagement.LocationCreationStatus.Unknown.ToString();
            }
        }
    }
}
