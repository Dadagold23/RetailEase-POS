using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common;
using NEXTEP.Gateway.Common.API;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NEXTEP.Gateway.Common.SystemManagement;
using System.Data.SqlClient;
using System.Data;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Web.SystemManagement
{
    [WebService(Namespace = "NSM.mynextep.net")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class DeviceService : System.Web.Services.WebService
    {
        static string AppSettingsPath;

        public DeviceService()
        {
            AppSettingsPath = Server.MapPath("~/Web/SystemManagement/NSM/xml/application-settings.xml");
        }

        [WebMethod]
        public string getPanelValues(string customer, string location, string kiosk, string panel)
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "User is not authenticted!");
                throw new Exception("User Not Authenticated!");
            }


            XmlDocument applicationsettingsxml;
            XmlNode locationapplicationnode;
            applicationsettingsxml = new XmlDocument();
            applicationsettingsxml.Load(AppSettingsPath);


            if (Modules.GetDataBaseType(customer) == Modules.DataBaseType.Kiosk)
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Client']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Client']");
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
                    throw new Exception("configuration XMl is NUll!");
                }

                XmlNode kiosknode = settingsxml.SelectSingleNode(string.Format("PROFILE/FILE[@name='kiosk.xml']/kiosks/kiosk[@pcid='{0}']/computer-device", kiosk));

                if (kiosknode == null)
                {
                    throw new Exception("Kiosk Node is NUll!");
                }

                NEXTEP.Gateway.Common.SystemManagement.Panel settingsPanel = new NEXTEP.Gateway.Common.SystemManagement.Panel(panelnode, kiosknode);
                return settingsPanel.getSetJson().ToString();

            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}\n", "Device", "getPanelValues", customer, location, panel));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public void savePanelValues(string customer, string location, string kiosk, string panel, string sdata)
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "User is not authenticted!");
                throw new Exception("User Not Authenticated!");
            }

            JObject data = (JObject)JsonConvert.DeserializeObject(sdata);

            XmlDocument applicationsettingsxml;
            XmlNode locationapplicationnode;
            applicationsettingsxml = new XmlDocument();
            applicationsettingsxml.Load(AppSettingsPath);

            if (Modules.GetDataBaseType(customer) == Modules.DataBaseType.Kiosk)
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Client']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Client']");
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

                XmlNode kioskNode = settingsxml.SelectSingleNode(string.Format("PROFILE/FILE[@name='kiosk.xml']/kiosks/kiosk[@pcid='{0}']", kiosk));

                if (kioskNode == null)
                {
                    throw new Exception("Kiosk Node is NUll!");
                }

                string deviceType = kioskNode.Attributes["pctype"].Value;

                XmlNode computerDeviceNode = kioskNode.SelectSingleNode(string.Format("computer-device", kiosk));

                if (computerDeviceNode == null)
                {
                    throw new Exception("Computer Device Node is NUll!");
                }

                //UX DMD needs to know the device type to run properly, so we add it in behind the scenes here
                if (panel == "movie" && deviceType == "DMD")
                {
                    if(data["devicetype"] == null)
                    {
                        data.Add("devicetype", deviceType);
                    }
                    else
                    {
                        data["devicetype"] = deviceType;
                    }
                }
                
                NEXTEP.Gateway.Common.SystemManagement.Panel settingsPanel = new NEXTEP.Gateway.Common.SystemManagement.Panel(panelnode, computerDeviceNode);
                settingsPanel.SaveJsonValues(data);

				config.Update(settingsxml, "System Settings Saving Panel: " + panel);
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}\nData: {5}", "Device", "savePanelValues", customer, location, panel, data.ToString()));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public void cloneClient(string customer, string location, string origClient, string copyCLient)
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "User is not authenticted!");
                throw new Exception("User Not Authenticated!");
            }


            XmlDocument applicationsettingsxml;
            XmlNode locationapplicationnode;
            applicationsettingsxml = new XmlDocument();
            applicationsettingsxml.Load(AppSettingsPath);


            if (Modules.GetDataBaseType(customer) == Modules.DataBaseType.Kiosk)
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Client']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Client']");
            }

            try
            {
                Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(location);
                Common.API.Configuration config = new Common.API.Configuration(ConfigurationFileType.TMProfile, loc);

                XmlDocument settingsxml = config.Get();

                if (settingsxml == null || settingsxml.DocumentElement == null)
                {
                    throw new Exception("configuration XMl is NUll");
                }

                XmlNode origNode = settingsxml.SelectSingleNode(string.Format("PROFILE/FILE[@name='kiosk.xml']/kiosks/kiosk[@pcid='{0}']", origClient));

                if (origNode != null)
                {
                    XmlNode kiosks = settingsxml.SelectSingleNode("PROFILE/FILE[@name='kiosk.xml']/kiosks");
                    XmlNode cloneNode = origNode.Clone();
                    cloneNode.Attributes["pcid"].Value = copyCLient;
                    kiosks.AppendChild(cloneNode);
					config.Update(settingsxml, "System Settings Saving Copying Client: " + origClient + " to: " + copyCLient);
                }
                else
                {
                    throw new Exception("Kiosk Node is NUll!");
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getControlValue(string customer, string location, string kiosk, string panel, string control)
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "User is not authenticted!");
                throw new Exception("User Not Authenticated!");
            }

            XmlDocument applicationsettingsxml;
            XmlNode locationapplicationnode;
            applicationsettingsxml = new XmlDocument();
            applicationsettingsxml.Load(AppSettingsPath);

            if (Modules.GetDataBaseType(customer) == Modules.DataBaseType.Kiosk)
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Client']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Client']");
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

                XmlNode kiosknode = settingsxml.SelectSingleNode(string.Format("PROFILE/FILE[@name='kiosk.xml']/kiosks/kiosk[@pcid='{0}']/computer-device", kiosk));

                if (kiosknode == null)
                {
                    throw new Exception("Kiosk Node is NUll!");
                }

                NEXTEP.Gateway.Common.SystemManagement.Panel settingsPanel = new NEXTEP.Gateway.Common.SystemManagement.Panel(panelnode, kiosknode);

                JObject sjo = settingsPanel.getSetJson();

                JProperty jprop = sjo.Property(control);

                JObject jo = new JObject();

                jo.Add(control, jprop.Value);

                return jo.ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}\nControl: {5}", "Device", "getControlValue", customer, location, panel, control));

                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getDefaultValues(string customer, string location, string kiosk, string panel)
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "User is not authenticted!");
                throw new Exception("User Not Authenticated!");
            }

            XmlDocument applicationsettingsxml;
            XmlNode locationapplicationnode;
            applicationsettingsxml = new XmlDocument();
            applicationsettingsxml.Load(AppSettingsPath);

            if (Modules.GetDataBaseType(customer) == Modules.DataBaseType.Kiosk)
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Client']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Client']");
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

                XmlNode kiosknode = settingsxml.SelectSingleNode(string.Format("PROFILE/FILE[@name='kiosk.xml']/kiosks/kiosk[@pcid='{0}']/computer-device", kiosk));

                if (kiosknode == null)
                {
                    throw new Exception("Kiosk Node is NUll!");
                }

                NEXTEP.Gateway.Common.SystemManagement.Panel settingsPanel = new NEXTEP.Gateway.Common.SystemManagement.Panel(panelnode, kiosknode);
                return settingsPanel.getDefaultJson().ToString();
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}\n", "Device", "getDefaultValues", customer, location, panel));

                Logger.Publish(ex);
                throw;
            }
        }

    }
}
