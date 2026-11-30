using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.OnlineOrderingManagement;
using NEXTEP.Licensing.Common;
using System;
using System.Text;
using System.Web.Services;
using System.Xml;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Data.SqlClient;
using System.Data;
using System.Web.Script.Services;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;

namespace NEXTEP.Gateway.Web.SystemManagement
{
    [WebService(Namespace = "NSM.mynextep.net")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class LocationService : System.Web.Services.WebService
    {
        static string AppSettingsPath;

        public LocationService()
        {
            AppSettingsPath = Server.MapPath("~/Web/SystemManagement/NSM/xml/application-settings.xml");
        }

        [WebMethod]
        public string getPanelValues(string customer, string location, string panel)
        {
            CheckUserIsAuthenticated("GetPanelValues");

            XmlDocument applicationsettingsxml;
            XmlNode locationapplicationnode;
            applicationsettingsxml = new XmlDocument();
            applicationsettingsxml.Load(AppSettingsPath);

            if (Modules.GetDataBaseType(customer) == Modules.DataBaseType.Kiosk)
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Location']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Location']");
            }

            try
            {
                Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(location);

                XmlNode panelnode = locationapplicationnode.SelectSingleNode(string.Format("./panel[@id='{0}']", panel));

                string filename = panelnode.Attributes["fileid"].Value;

                XmlNode temp = locationapplicationnode.SelectSingleNode(string.Format("./configurationfiles/configurationfile[@fileid='{0}']", filename));
                string dbfilenumber = temp.Attributes["dbfilenumber"].Value;

                Common.API.Configuration config = new Common.API.Configuration((ConfigurationFileType)Enum.Parse(typeof(ConfigurationFileType), dbfilenumber), loc);

                XmlDocument settingsxml = config.Get();

                if (settingsxml == null || settingsxml.DocumentElement == null)
                {
                    throw new Exception("configuration XMl is NUll");
                }

                if (panel.Equals("tenders"))
                {
                    CloneLoyaltyElement(ref settingsxml);
                }

                NEXTEP.Gateway.Common.SystemManagement.Panel settingsPanel = new NEXTEP.Gateway.Common.SystemManagement.Panel(panelnode, settingsxml.DocumentElement);
                JObject jObject = settingsPanel.getSetJson();

                if (panel.Equals("tenders"))
                {

                    foreach (JObject jSystemGenericTender in jObject["systemgenerictenders"])
                    {
                        JObject jSystemGenericTendersData = (JObject)jSystemGenericTender.GetValue("data");
                        string paymentTypeName = jSystemGenericTendersData.GetValue("type").ToString();
                        StringBuilder sb = new StringBuilder(paymentTypeName);
                        sb.Replace("generic", "External ");
                        sb.Replace("tender", "Tender ");
                        jSystemGenericTendersData.Add("paymenttypedisplay", sb.ToString());
                    }
                }
                string result = jObject.ToString();
                return result;
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}\n", "Location", "getPanelValues", customer, location, panel));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public void savePanelValues(string customer, string location, string panel, string sdata, string tenderImagesData)
        {
            CheckUserIsAuthenticated("SavePanelValues");

            JObject data = (JObject)JsonConvert.DeserializeObject(sdata);

            XmlDocument applicationsettingsxml;
            XmlNode locationapplicationnode;
            applicationsettingsxml = new XmlDocument();
            applicationsettingsxml.Load(AppSettingsPath);

            if (Modules.GetDataBaseType(customer) == Modules.DataBaseType.Kiosk)
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Location']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Location']");
            }

            try
            {
                Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(location);

                XmlNode panelnode = locationapplicationnode.SelectSingleNode(string.Format("./panel[@id='{0}']", panel));

                string filename = panelnode.Attributes["fileid"].Value;

                XmlNode temp = locationapplicationnode.SelectSingleNode(string.Format("./configurationfiles/configurationfile[@fileid='{0}']", filename));
                string dbfilenumber = temp.Attributes["dbfilenumber"].Value;

                Common.API.Configuration config = new Common.API.Configuration((ConfigurationFileType)Enum.Parse(typeof(ConfigurationFileType), dbfilenumber), loc);

                XmlDocument settingsxml = config.Get();

                if (settingsxml == null || settingsxml.DocumentElement == null)
                {
                    throw new Exception("configuration XMl is NUll");
                }

                if (panel.Equals("tenders"))
                {
                    Locations currentLocation = Locations.GetLocation(location);

                    applicationsettingsxml = new XmlDocument();
                    applicationsettingsxml.Load(AppSettingsPath);
                    locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/lookups");

                    XmlNodeList lookupNodes = locationapplicationnode.SelectNodes("media");
                   
                    //used to determine which folder the selected tender image is from
                    List<string> compareArray = new List<string>();
                    compareArray.Add("");
                    foreach (XmlNode lookupNode in lookupNodes)
                    {

                        string folder = lookupNode.Attributes["folder"].Value;

                        if (folder == @"html/images/tenders")
                        {
                            DataView dv = NEXTEP.Gateway.Common.API.MediaManagement.GetMedia(customer, currentLocation.Theme.ThemeName, folder);

                            if (dv != null)
                            {
                                compareArray.Add("");
                                foreach (DataRow dr in dv.Table.Rows)
                                {
                                    compareArray.Add(dr[0].ToString() + "-CT");
                                }
                            }

                            if (currentLocation.Theme.ProductThemeID > 0)
                            {
                                LookupService lookupService = new LookupService();
                                string[] media = lookupService.GetProductThemeMediaFileList(customer, currentLocation.Theme.ProductThemeName, folder);

                                if (media != null)
                                {
                                    compareArray.Add("");
                                    foreach (string file in media)
                                    {
                                        compareArray.Add(file + "-PT");
                                    }
                                }
                            }

                            JObject tendersData = (JObject)JsonConvert.DeserializeObject(tenderImagesData);

                            if (tendersData.HasValues)
                            {
                                foreach (var item in tendersData)
                                {
                                    if (item.Value.ToString() != "0")
                                    {
                                        var compareArrIndex = compareArray[(int)item.Value];
                                        var tendersImgFolder = compareArrIndex.Substring(compareArrIndex.LastIndexOf('-') + 1);
                                        data[$"{item.Key}folder"] = tendersImgFolder;
                                    }
                                }
                            }
                        }

                        CloneLoyaltyElement(ref settingsxml);
                    }

                }
                NEXTEP.Gateway.Common.SystemManagement.Panel settingsPanel = new NEXTEP.Gateway.Common.SystemManagement.Panel(panelnode, settingsxml.DocumentElement);
                settingsPanel.SaveJsonValues(data);

                config.Update(settingsPanel.ConfigurationFile.OwnerDocument, "System Settings Saving Panel: " + panel);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}\nData: {5}", "Location", "savePanelValues", customer, location, panel, data.ToString()));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getNotificationData(string customer, string location, string panel)
        {
            CheckUserIsAuthenticated("GetNotificationData");
            CustomerNotification customerNotification = new CustomerNotification();
            return customerNotification.GetNotificationData(customer, location, panel, false);
        }

        [WebMethod]
        public string getPastNotificationData(string customer, string location, string panel)
        {
            CheckUserIsAuthenticated("GetPastNotificationData");
            CustomerNotification customerNotification = new CustomerNotification();
            return customerNotification.GetPastNotificationData(customer, location, panel);
        }

        [WebMethod]
        public void saveNotification(string customer, string location, string panel, string sdata)
        {
            var not = ConvertJsonToNotification(sdata);
            not.SaveNotificationToDataBase(customer);
        }

        [WebMethod]
        public void UpdateCustomerNotification(string customer, string location, string sdata)
        {
            CheckUserIsAuthenticated("UpdateCustomerNotification");
            CustomerNotification notification = ConvertJsonToNotification(sdata);
            notification.UpdateCustomerNotification(customer);
        }
        [WebMethod]
        public void ExpireCustomerNotification(string customer, string location, string sdata)
        {
            CheckUserIsAuthenticated("ExpireCustomerNotification");
            CustomerNotification.ExpireCustomerNotification(sdata);
        }

        [WebMethod]
        public void DeleteCustomerNotification(string notificationId)
        {
            CheckUserIsAuthenticated("DeleteCustomerNotification");
            CustomerNotification.DeleteCustomerNotification(notificationId);
        }

        private CustomerNotification ConvertJsonToNotification(string jsonString)
        {
            JObject v = JObject.Parse(jsonString);
            var index = v["Index"].ToString();
            bool canClose = bool.TryParse(v["Canclose"].ToString(), out canClose) ? canClose : false;
            bool broadcast = bool.TryParse(v["Broadcast"].ToString(), out broadcast) ? broadcast : false;
            CustomerNotification not = new CustomerNotification();
            not.Startdate = v["Startdate"].ToString();
            not.EndDate = v["EndDate"].ToString();
            not.Title = v["Title"].ToString();
            not.Text = v["Text"].ToString();
            not.NotificationType = v["NotificationType"].ToString();
            not.Revenuecenters = v["Revenuecenters"].ToObject<string[]>();
            not.Canclose = canClose;
            not.Broadcast = broadcast;
            if (index.Length > 0)
            {
                not.Index = Convert.ToInt32(index);
            }
            return not;
        }

        protected virtual void CheckUserIsAuthenticated(string callingMethod)
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"LocationService {callingMethod} - User is not authenticated!");
                throw new Exception("User Not Authenticated!");
            }
        }

        [WebMethod]
        public string getControlValue(string customer, string location, string panel, string control)
        {
            CheckUserIsAuthenticated("GetControlValue");

            XmlDocument applicationsettingsxml;
            XmlNode locationapplicationnode;
            applicationsettingsxml = new XmlDocument();
            applicationsettingsxml.Load(AppSettingsPath);

            if (Modules.GetDataBaseType(customer) == Modules.DataBaseType.Kiosk)
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Location']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Location']");
            }

            try
            {
                Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(location);

                XmlNode panelnode = locationapplicationnode.SelectSingleNode(string.Format("./panel[@id='{0}']", panel));

                string filename = panelnode.Attributes["fileid"].Value;

                XmlNode temp = locationapplicationnode.SelectSingleNode(string.Format("./configurationfiles/configurationfile[@fileid='{0}']", filename));
                string dbfilenumber = temp.Attributes["dbfilenumber"].Value;

                Common.API.Configuration config = new Common.API.Configuration((ConfigurationFileType)Enum.Parse(typeof(ConfigurationFileType), dbfilenumber), loc);

                XmlDocument settingsxml = config.Get();

                if (settingsxml == null || settingsxml.DocumentElement == null)
                {
                    throw new Exception("configuration XMl is NUll");
                }

                NEXTEP.Gateway.Common.SystemManagement.Panel settingsPanel = new NEXTEP.Gateway.Common.SystemManagement.Panel(panelnode, settingsxml.DocumentElement);

                JObject sjo = settingsPanel.getSetJson();

                JProperty jprop = sjo.Property(control);

                JObject jo = new JObject();

                jo.Add(control, jprop.Value);

                return jo.ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}\nControl: {5}", "Location", "getControlValue", customer, location, panel, control));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getDefaultValues(string customer, string location, string panel)
        {
            CheckUserIsAuthenticated("GetDefaultValues");

            XmlDocument applicationsettingsxml;
            XmlNode locationapplicationnode;
            applicationsettingsxml = new XmlDocument();
            applicationsettingsxml.Load(AppSettingsPath);

            if (Modules.GetDataBaseType(customer) == Modules.DataBaseType.Kiosk)
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Location']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Location']");
            }

            try
            {
                Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(location);

                XmlNode panelnode = locationapplicationnode.SelectSingleNode(string.Format("./panel[@id='{0}']", panel));

                string filename = panelnode.Attributes["fileid"].Value;

                XmlNode temp = locationapplicationnode.SelectSingleNode(string.Format("./configurationfiles/configurationfile[@fileid='{0}']", filename));
                string dbfilenumber = temp.Attributes["dbfilenumber"].Value;

                Common.API.Configuration config = new Common.API.Configuration((ConfigurationFileType)Enum.Parse(typeof(ConfigurationFileType), dbfilenumber), loc);

                XmlDocument settingsxml = config.Get();

                if (settingsxml == null || settingsxml.DocumentElement == null)
                {
                    throw new Exception("configuration XMl is NUll");
                }

                NEXTEP.Gateway.Common.SystemManagement.Panel settingsPanel = new NEXTEP.Gateway.Common.SystemManagement.Panel(panelnode, settingsxml.DocumentElement);
                return settingsPanel.getDefaultJson().ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}", "Location", "getDefualtValues", customer, location, panel));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public bool createLocation(string licence, string locationId)
        {
            CheckUserIsAuthenticated("CreateLocation");
            string serviceUrl = "";
            Locations currentLocation = Locations.GetLocation(locationId);

            try
            {
                if (Modules.GetDataBaseType(currentLocation.CompanyId) == Modules.DataBaseType.Deli)
                {
                    serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Deli_Management;
                }
                else
                {
                    serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
                }


                Management mgt = new Management();
                mgt.Url = serviceUrl;
                mgt.CreateLocation(licence, currentLocation.Company.CompanyIdentifier, currentLocation.LocationIdentifier, currentLocation.Theme.ThemeId);
                return true;
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format($"Create Location Failure: Customer: {currentLocation.Company.CompanyIdentifier} Location: {currentLocation.LocationIdentifier}"));
                Log.Logger.Publish(ex);
                return false;
            }
        }

        [WebMethod]
        public bool convertToUX(string customer, string location)
        {
            CheckUserIsAuthenticated("ConvertToUX");

            try
            {
                Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(location);

                Common.API.Configuration config = new Common.API.Configuration(ConfigurationFileType.TMProfile, loc);

                if (config == null)
                {
                    throw new Exception("ConvertToUX - The TM Profile configuration XML is null");
                }
                else
                {
                    // load the kiosk xml, if the pctype is 'Local', and update the pctype to 'Kiosk' 
                    XmlDocument tmprofilexml = config.Get();
                    XmlElement kiosksxml = (XmlElement)tmprofilexml.SelectSingleNode("./PROFILE").SelectSingleNode("./FILE[@name='kiosk.xml']").SelectSingleNode("./kiosks");
                    XmlNodeList localkioskxmlnodelist = (XmlNodeList)kiosksxml.SelectNodes(string.Format("./kiosk[@pctype='Local' and location/@id='{0}']", loc.LocationIdentifier));

                    foreach (XmlElement localkioskxml in localkioskxmlnodelist)
                    {
                        if (localkioskxml != null)
                        {
                            localkioskxml.SetAttribute("pctype", "Kiosk");
                            localkioskxml.SetAttribute("uxmigration", "true");

                            // update the movie path
                            XmlAttribute kioskMovie = (XmlAttribute)localkioskxml.SelectSingleNode("computer-device/configuration/kiosk-movie/@path");
                            if (kioskMovie != null)
                            {
                                kioskMovie.Value = @"C:\Program Files\NEXTEP\Client\UX\NEXTEP.UX.exe"; // Set to new kiosk movie value.
                            }
                        }
                    }

                    // update the tm profile
                    config.Update(tmprofilexml, "Saving Kiosk pctype, and movie path, in the TM Profile");
                }

                // update the system xml with the uxconversion date
                config = new Common.API.Configuration(ConfigurationFileType.SystemXml, loc);

                if (config == null)
                {
                    throw new Exception("The System configuration XML is null");
                }
                else
                {
                    XmlDocument settingsxml = config.Get();

                    if (settingsxml == null || settingsxml.DocumentElement == null)
                    {
                        throw new Exception("System XML is null");
                    }
                    else
                    {
                        XmlElement rootSettingsXml = (XmlElement)settingsxml.SelectSingleNode("./SYSTEM");

                        rootSettingsXml.SetAttribute("uxconversion", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                        config.Update(settingsxml, "Saving UX Conversion datetime in System Settings");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}", "Location", "convertToUX", customer, location));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod(EnableSession = true)]
        public bool showConvertToUX(string customer, string location)
        {
            CheckUserIsAuthenticated("ShowConvertToUX");

            try
            {
                Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(location);

                Common.API.Configuration config = new Common.API.Configuration(ConfigurationFileType.TMProfile, loc);
                if (config == null)
                {
                    throw new Exception("LocationService showConvertToUX - The TM Profile configuration XML is null");
                }
                else
                {
                    // load the kiosk xml, and check for the pctype of 'Local'
                    XmlDocument tmprofilexml = config.Get();
                    XmlElement kiosksxml = (XmlElement)tmprofilexml.SelectSingleNode("./PROFILE").SelectSingleNode("./FILE[@name='kiosk.xml']").SelectSingleNode("./kiosks");
                    XmlNodeList localkioskxmlnodelist = (XmlNodeList)kiosksxml.SelectNodes(string.Format("./kiosk[@pctype='Local' and location/@id='{0}']", loc.LocationIdentifier));
                    bool hasFlashKiosk = false;
                    bool htmlThemeXmlExists = false;

                    if (localkioskxmlnodelist != null && localkioskxmlnodelist.Count > 0)
                    {
                        foreach (XmlElement localkioskxml in localkioskxmlnodelist)
                        {
                            if (localkioskxml != null)
                            {
                                // location has a Flash kiosk
                                hasFlashKiosk = true;
                                Log.Logger.Publish(Log.LogLevel.Informational, "LocationService showConvertToUX - the location has a Flash Kiosk.");
                            }
                        }
                    }
                    else
                    {
                        Log.Logger.Publish(Log.LogLevel.Informational, "LocationService showConvertToUX - the location does not have a Flash Kiosk.");
                    }

                    if (!string.IsNullOrEmpty(MenuManagement.Preview.Utility.GetMediaFile(string.Empty, "htmltheme.xml")))
                    {
                        htmlThemeXmlExists = true;
                        Log.Logger.Publish(Log.LogLevel.Informational, "LocationService showConvertToUX - the htmltheme xml exists.");
                    }
                    else
                    {
                        Log.Logger.Publish(Log.LogLevel.Informational, "LocationService showConvertToUX - the htmltheme xml does not exist.");
                    }

                    if (hasFlashKiosk && htmlThemeXmlExists)
                    {
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}", "Location", "showConvertToUX", customer, location));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public bool uploadPrivacyPolicy(int policyType, string locationId, string filename, string fileString, string fileOrUrl, string url)
        {
            CheckUserIsAuthenticated("UploadPrivacyPolicy");

            bool hasRCPermission = CheckUserPermissionForControl(Permissions.MySystem_RevenueCenterPrivacyPolicy);
            bool hasCompanyPermission = CheckUserPermissionForControl(Permissions.MySystem_CompanyPrivacyPolicy);

            if ((policyType == 2 && !hasCompanyPermission) || (policyType == 3 && !hasRCPermission))
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "User does not have permission!");
                throw new Exception("User does not have permission!");
            }

            bool success = false;
            try
            {
                PrivacyPolicy privacyPolicy = new PrivacyPolicy();
                success = privacyPolicy.UploadPrivacyPolicy(policyType, locationId, filename, fileString, fileOrUrl, url);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "Error uploading privacy policy");
                Log.Logger.Publish(ex);
            }

            return success;
        }

        [WebMethod]
        public string viewPrivacyPolicy(int policyType, string locationId)
        {
            CheckUserIsAuthenticated("ViewPrivacyPolicy");

            string fileData = string.Empty;
            try
            {
                PrivacyPolicy privacyPolicy = new PrivacyPolicy();
                fileData = privacyPolicy.ViewPrivacyPolicy(policyType, locationId);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "Error viewing uploaded privacy policy");
                Log.Logger.Publish(ex);
            }

            return fileData;
        }

        [WebMethod]
        public bool deletePrivacyPolicy(int policyType, string locationId)
        {
            CheckUserIsAuthenticated("DeletePrivacyPolicy");

            bool hasRCPermission = CheckUserPermissionForControl(Permissions.MySystem_RevenueCenterPrivacyPolicy);
            bool hasCompanyPermission = CheckUserPermissionForControl(Permissions.MySystem_CompanyPrivacyPolicy);

            if ((policyType == 2 && !hasCompanyPermission) || (policyType == 3 && !hasRCPermission))
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "User does not have permission!");
                throw new Exception("User does not have permission!");
            }

            bool success = false;
            try
            {
                PrivacyPolicy privacyPolicy = new PrivacyPolicy();
                success = privacyPolicy.DeletePrivacyPolicy(policyType, locationId);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "Error deleting uploaded privacy policy");
                Log.Logger.Publish(ex);
            }

            return success;
        }

        [WebMethod]
        public string getExternalIds(string customer, string location, string panel)
        {
            CheckUserIsAuthenticated("GetExternalIds");
            Locations currentLocation = Locations.GetLocation(location);

            try
            {
                string serviceUrl;
                if (Modules.GetDataBaseType(currentLocation.CompanyId) == Modules.DataBaseType.Deli)
                {
                    serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Deli_Management;
                }
                else
                {
                    serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
                }

                Management mgt = new Management
                {
                    Url = serviceUrl
                };
                return mgt.GetExternalIds(WebServiceUtility.GetLicenseKey(), currentLocation.CompanyIdentifier, currentLocation.LocationIdentifier, currentLocation.ThemeId);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format($"Get External Ids Failure: Customer: {currentLocation.Company.CompanyIdentifier} Location: {currentLocation.LocationIdentifier}"));
                Log.Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string ValidateExternalIds(string locationid, string sdata)
        {
            CheckUserIsAuthenticated("UpdateExternalIds");
            Locations currentLocation = Locations.GetLocation(locationid);

            try
            {
                string serviceUrl;
                if (Modules.GetDataBaseType(currentLocation.CompanyId) == Modules.DataBaseType.Deli)
                {
                    serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Deli_Management;
                }
                else
                {
                    serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
                }

                Management mgt = new Management
                {
                    Url = serviceUrl
                };
                return mgt.ValidateExternalIds(currentLocation.CompanyIdentifier, currentLocation.LocationIdentifier, sdata);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format($"Update External Ids Failure: Customer: {currentLocation.Company.CompanyIdentifier} Location: {currentLocation.LocationIdentifier}"));
                Log.Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public void UpdateExternalIds(string customer, string location, string panel, string sdata)
        {
            CheckUserIsAuthenticated("UpdateExternalIds");
            Locations currentLocation = Locations.GetLocation(location);

            try
            {
                string serviceUrl;
                if (Modules.GetDataBaseType(currentLocation.CompanyId) == Modules.DataBaseType.Deli)
                {
                    serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Deli_Management;
                }
                else
                {
                    serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
                }

                Management mgt = new Management
                {
                    Url = serviceUrl
                };
                mgt.UpdateExternalIds(WebServiceUtility.GetLicenseKey(), currentLocation.CompanyIdentifier, currentLocation.LocationIdentifier, currentLocation.ThemeId, sdata);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format($"Update External Ids Failure: Customer: {currentLocation.Company.CompanyIdentifier} Location: {currentLocation.LocationIdentifier}"));
                Log.Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getLocationSalesTax(string customer, string location)
        {
            try
            {
                JArray ja = new JArray();

                Company comp = Company.GetCompany(customer);
                Locations currentLocation = Locations.GetLocation(location);

                DataSet ds = NEXTEP.Gateway.Common.API.LocationSalesTax.GetLocationSalesTax(comp.CompanyId, currentLocation.LocationId);

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    JObject jo = new JObject();
                    jo.Add("salestaxenum", row[0].ToString());
                    jo.Add("salestaxname", row[1].ToString());

                    ja.Add(jo);
                }

                return ja.ToString();

            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}", "Lookup", "GetLocationSalesTax", customer));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public bool saveLocationSalesTax(string customer, string location, string salestaxarr)
        {
            try
            {
                Company comp = Company.GetCompany(customer);
                Locations currentLocation = Locations.GetLocation(location);

                JObject salesTaxArr = JObject.Parse(salestaxarr);

                foreach (KeyValuePair<string, JToken> obj in salesTaxArr)
                {
                    string salesTaxEnum = obj.Key;
                    string salesTaxName = obj.Value.ToString();

                    NEXTEP.Gateway.Common.API.LocationSalesTax.SaveLocationSalesTax(comp.CompanyId, currentLocation.LocationId, salesTaxEnum, salesTaxName);
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}", "Save", "SaveLocationSalesTax", customer));
                Logger.Publish(ex);
                throw;
            }
        }

        private bool CheckUserPermissionForControl(Permissions permissionToCheck)
        {
            Users currentUser = new Users(this.User.Identity.Name);
            if (currentUser.IsNEXTEPUser)
            {
                return true;
            }
            else
            {
                return currentUser.GetRights(permissionToCheck) == PermissionRights.Full;
            }
        }

        /// <summary>
        /// Adds loyalty2 tender type element by cloning the loyalty tender, but only if the loyalty2 tender does not already exist
        /// </summary>
        /// <param name="settingsXml"></param>
        private void CloneLoyaltyElement(ref XmlDocument settingsXml)
        {
            try
            {
                XmlNode loyalty2Node = settingsXml.SelectSingleNode("/SYSTEM/TENDERS/TENDER[@type='loyalty2']");
                if (loyalty2Node == null)
                {
                    XmlNode loyaltyNode = settingsXml.SelectSingleNode("/SYSTEM/TENDERS/TENDER[@type='loyalty']");
                    loyalty2Node = loyaltyNode.Clone();
                    loyalty2Node.Attributes["type"].Value = "loyalty2";
                    settingsXml.SelectSingleNode("/SYSTEM/TENDERS").InsertAfter(loyalty2Node, loyaltyNode);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "Error cloning loyalty tender to loyalty2 tender");
                Log.Logger.Publish(ex);
            }
        }

        [WebMethod(true)]
        public string LoadPreview(string imageName)
        {
            try
            {
                Locations oLocation = null;
                Company oCompany = null;
                Themes oTheme = null;

                if (HttpContext.Current.Session["LocationId"] != null)
                {
                    oLocation = new Locations(HttpContext.Current.Session["LocationId"].ToString());
                    oCompany = new Company(oLocation.CompanyId);
                    oTheme = new Themes(oLocation.ThemeId);
                }
                else
                {
                    oCompany = new Company(HttpContext.Current.Session["CompanyId"].ToString());
                    oTheme = new Themes(HttpContext.Current.Session["ThemeName"].ToString());
                }

                Logger.Publish(Log.LogLevel.Debug, $"Calling Software Updates Download File.  Customer Id.: {oCompany.CompanyIdentifier} Theme Name : {oTheme.ThemeName} Image Name {imageName}");

                FileTransferStream stream = new PublishSoftwareUpdateWse().DownloadFile(oCompany.CompanyIdentifier, oTheme.ThemeName, FileType.Media, "html/images/tenders", imageName);

                if (stream != null)
                {
                    string ext = "jpg";
                    if (imageName.ToLower().EndsWith(".svg"))
                    {
                        ext = "svg+xml";
                    }
                    else if(imageName.ToLower().EndsWith(".png"))
                    {
                        ext = "png";
                    }
                    else if (imageName.ToLower().EndsWith(".gif"))
                    {
                        ext = "gif";
                    }

                    var filedatastring = System.Convert.ToBase64String(stream.fileData);
                    return "data:image/" + ext + ";base64," + filedatastring;
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Debug, $"Licensing did not find file: {imageName}");
                    return "../../Images/preview-unavailable.jpg";
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return "../../Images/preview-unavailable.jpg";
            }
        }
    }
}
