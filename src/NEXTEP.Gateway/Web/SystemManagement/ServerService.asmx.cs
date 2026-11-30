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
using System.Text;
using NEXTEP.Log;
using Logger = NEXTEP.Gateway.Common.API.Logger;
using System.Net;
using System.Net.Http;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Script.Services;

namespace NEXTEP.Gateway.Web.SystemManagement
{

    [WebService(Namespace = "NSM.mynextep.net")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class ServerService : System.Web.Services.WebService
    {
        static string AppSettingsPath;

        public ServerService()
        {
            AppSettingsPath = Server.MapPath("~/Web/SystemManagement/NSM/xml/application-settings.xml");
        }

		/// <summary>
		/// Check whether there are any employees for customer/location who have Switch Application capabilities
		/// </summary>
		/// <param name="customer"></param>
		/// <param name="location"></param>
		/// <returns></returns>
		[WebMethod]
		public string locationHasSwitchAppEmployees(string customer, string location)
		{
			
			if (!this.User.Identity.IsAuthenticated)
			{
				Log.Logger.Publish(Log.LogLevel.Informational, "User is not authenticated!");
				throw new Exception("User Not Authenticated!");
			}

			bool result = false;
			try
			{
				DataSet dsEmployees = Common.API.Employee.GetEmployeesForLocation(customer, location, false, string.Empty);

				foreach (DataRow empRow in dsEmployees.Tables[0].Rows)
				{
					Guid roleId = (Guid)empRow["RoleId"];				
					result = Common.API.EmployeeRoleCapability.IsCapabilityAssignedToRole(customer, 23, roleId);
					if (result)
					{
						Guid empId  = (Guid)empRow["EmployeeId"];
						Log.Logger.Publish(Log.LogLevel.Informational, $"locationHasSwitchAppEmployees: Employee {empId.ToString()} has Switch Application capability");
						break;
					}
				}				
			}			
			catch (Exception ex)
			{		
				Log.Logger.Publish(ex);
				result = false;
			}

			Log.Logger.Publish(Log.LogLevel.Informational, $"locationHasSwitchAppEmployees: returning {result.ToString().ToLower()} for customer={customer}, location={location}");
			return "{ \"hasswitchappemployees\": \"" + result.ToString().ToLower() + "\"}";
		}

		[WebMethod]
        public string getLevelUpToken(string customer, string password, string apikey)
        {
           string levelupBaseUrl = NEXTEP.Gateway.Properties.Settings.Default.LEVELUP_API_BASE_URL;

            if (!this.User.Identity.IsAuthenticated)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "User is not authenticted!");
                throw new Exception("User Not Authenticated!");
            }
            
            // get the configurations from teh web config. These keys are very important.
            string levelupApiKey = apikey;
            string levelupURL = levelupBaseUrl;

            try
            {

                string data = "{\n \"access_token\": {\n  \"api_key\": \"" + levelupApiKey + "\",\n  \"username\": \"" + customer + "\",\n  \"password\": \"" + password + "\"\n  }\n }";
                byte[] body = Encoding.ASCII.GetBytes(data);
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(levelupURL + "/v15/access_tokens");

                Log.Logger.Publish(Log.LogLevel.Informational, $"Sending request for auth token to LevelUp to: {request.RequestUri}");
                request.Accept = "application/json";
                request.ContentType = "application/json";
                request.Method = "POST";
                request.ContentLength = body.Length;
                request.AuthenticationLevel = System.Net.Security.AuthenticationLevel.None;

                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(body, 0, body.Length);
                }

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                string responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                Log.Logger.Publish(Log.LogLevel.Informational, $"Received response from LevelUp: {responseString}");
                return responseString; //let javascript parse the response back...

            }
            catch (WebException e)
            {
                Log.Logger.Publish(e);
                //if the password is wrong we will still get a web exception, so
                // we need to return an empty string and let the UI handle any error messages.
                using (WebResponse response = e.Response)
                {
                    HttpWebResponse httpResponse = (HttpWebResponse)response;
                    //Console.WriteLine("Error code: {0}", httpResponse.StatusCode);
                    using (Stream datar = response.GetResponseStream())
                    using (var reader = new StreamReader(datar))
                    {
                        string text = reader.ReadToEnd();
                        return text; //send back the json error
                    }
                };
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            return "";
        }
        
        [WebMethod(EnableSession=true)] //session true - allow session variable
        public string getPanelValues(string customer, string location, string panel)
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "User is not authenticted!");
                throw new Exception("User Not Authenticated!");
            }
            //this is the first panel loaded. Clear the cache so that we always have up to date data after save, refresh or browser close. 
            if(panel == "locations")
            {
                Session["ConfigFileCache"] = null;
            }

            XmlDocument applicationsettingsxml;
            XmlNode locationapplicationnode;

            applicationsettingsxml = new XmlDocument();
            applicationsettingsxml.Load(AppSettingsPath);

            if (Modules.GetDataBaseType(customer) == Modules.DataBaseType.Kiosk)
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Server']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Server']");
            }

            try
            {
                Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(location);

                XmlNode panelnode = locationapplicationnode.SelectSingleNode(string.Format("./panel[@id='{0}']", panel));

                XmlDocument settingsxml;
                //cache the config file to stop db calls. 
                if (Session["ConfigFileCache"] == null)
                {
                    string filename = panelnode.Attributes["fileid"].Value;

                    XmlNode temp = locationapplicationnode.SelectSingleNode(string.Format("./configurationfiles/configurationfile[@fileid='{0}']", filename));

                    ConfigurationFileType dbfilenumber = (ConfigurationFileType)Enum.Parse(typeof(ConfigurationFileType), temp.Attributes["dbfilenumber"].Value);

                    Common.API.Configuration config = new Common.API.Configuration(dbfilenumber, loc);

                    settingsxml = config.Get();
                    Session["ConfigFileCache"] = settingsxml;
                }
                else
                {
                    settingsxml = (XmlDocument)Session["ConfigFileCache"];
                }

                if (settingsxml == null || settingsxml.DocumentElement == null)
                {
                    throw new Exception("configuration XMl is NUll");
                }

                if (panelnode == null)
                {
                    throw new Exception("panelnode is NUll");
                }

                NEXTEP.Gateway.Common.SystemManagement.Panel settingsPanel = new NEXTEP.Gateway.Common.SystemManagement.Panel(panelnode, settingsxml.DocumentElement);

                if (settingsPanel == null)
                {
                    Logger.Publish(Log.LogLevel.Informational, string.Format(
                        "Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}\nError attempting to create new SystemManagement.Panel: returned Panel object is null. Panel parameters were panelNode=[{5}], settingsFile=[{6}]",
                        "Server", "getPanelValues", customer, location, panel, panelnode.OuterXml, settingsxml.DocumentElement.OuterXml));
                    return null;
                }
                else
                {
                    // Get the typical panel data.
                    JObject jObject = settingsPanel.getSetJson();

                    if (panel.Equals("paymentprofiles"))
                    {
                        foreach (JObject jPaymentProfile in jObject["mpaymentprofiles"])
                        {
                            JToken jData = jPaymentProfile["data"];

                            JToken jGenericTendersArray = jData["generictenders"];
                            //Manipulate display data to show External Tenders x instead of generictendersx
                            foreach (JObject jGenericTender in jGenericTendersArray.Children<JObject>())
                            {
                                JObject jGenericTendersData = (JObject)jGenericTender.GetValue("data");
                                string paymentTypeName = jGenericTendersData.GetValue("paymenttype").ToString();
                                StringBuilder sb = new StringBuilder(paymentTypeName);
                                sb.Replace("generic", "");
                                sb.Replace("tender", "");
                                jGenericTendersData.Add("paymenttypedisplay", sb.ToString());
                            }

                            JToken jOrderTypesArray = jData["ppordertype"];
                            //Manipulate display data to show Custom Type x instead of customtypex
                            foreach (JObject jOrderType in jOrderTypesArray.Children<JObject>())
                            {
                                JObject jOrderTypeData = (JObject)jOrderType.GetValue("data");
                                string ordertypeName = jOrderTypeData.GetValue("ordertype").ToString();
                                string name = jOrderTypeData.GetValue("name").ToString();
                                StringBuilder sb = new StringBuilder(ordertypeName);
                                sb.Replace("custom", "Custom ");
                                sb.Replace("type", "Type ");
                                string ordertypeDisplay = sb.ToString();
                                jOrderTypeData.Add("ordertypedisplay", ordertypeDisplay);
                                jOrderTypeData.Add("visible", !name.Equals(ordertypeDisplay));
                            }
                        }
                    }

                    // If it is the clients panel, we have to set things like whether or not the client
                    // has non-nextep hardware. This setting is stored in the database differently
                    // than the other panel values, so a separate method is called here.
                    if (panel == "clients")
                    {
                        string companyId = loc.CompanyId;
                        LocationDevicesInfo locationDevices = new LocationDevicesInfo(companyId);
                        locationDevices.Load();

                        jObject = setLocationDeviceFlags(jObject, locationDevices);
                    }

                    string result = jObject.ToString();

                    return result;
                }
            }
            catch (Exception ex)
            {
                Session["ConfigFileCache"] = null;
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}\n", "Server", "getPanelValues", customer, location, panel));
                Logger.Publish(ex);
                throw;
            }
        }

        /// <summary>
        /// Get device settings in the mynextep database under LocationDevice table.
        /// </summary>
        /// <returns></returns>
        private JObject setLocationDeviceFlags(JObject jvalues, LocationDevicesInfo locationDevices)
        {
            if (jvalues["clients"] != null)
            {
                // Foreach of the clients at that location...
                for (var index = 0; index < jvalues["clients"].Count(); index++)
                {
                    // Get the location id for the device from the default location.
                    string defaultLocationIdentifier = ((string)jvalues["clients"][index]["data"]["clientdefaultlocation"]).ToLower();
                    if (defaultLocationIdentifier == null)
                    {
                        defaultLocationIdentifier = "";
                    }
                    // Get the PCID for the device.
                    string pcid = ((string)jvalues["clients"][index]["data"]["pcid"]).ToLower();

                    // Set whether or not it has non-nextep hardware.
                    bool hasNonNextepHardware = locationDevices.Contains(defaultLocationIdentifier, pcid);
                    jvalues["clients"][index]["data"]["hasnonnextephardware"] = hasNonNextepHardware;

                }
            }
            return jvalues;
        }

        [WebMethod]
        public void savePanelValues(string customer, string location, string panel, string sdata)
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "User is not authenticted!");
                throw new Exception("User Not Authenticated!");
            }

            JObject data = (JObject)JsonConvert.DeserializeObject(sdata);

            //Logger.Publish(LogLevel.Informational, $"Panel: {panel} JSON Data: {data}");

            XmlDocument _applicationSettingsXml;
            XmlNode _locationApplicationNode;

            _applicationSettingsXml = new XmlDocument();
            _applicationSettingsXml.Load(AppSettingsPath);

            if (Modules.GetDataBaseType(customer) == Modules.DataBaseType.Kiosk)
            {
                _locationApplicationNode = _applicationSettingsXml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Server']");
            }
            else
            {
                _locationApplicationNode = _applicationSettingsXml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Server']");
            }

            try
            {
                Locations _loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(location);

                XmlNode _panelNode = _locationApplicationNode.SelectSingleNode(string.Format("./panel[@id='{0}']", panel));

                string _filename = _panelNode.Attributes["fileid"].Value;

                XmlNode _tempFileNode = _locationApplicationNode.SelectSingleNode(string.Format("./configurationfiles/configurationfile[@fileid='{0}']", _filename));

                ConfigurationFileType _dbFileNumber = (ConfigurationFileType)Enum.Parse(typeof(ConfigurationFileType), _tempFileNode.Attributes["dbfilenumber"].Value);

                Common.API.Configuration _config = new Common.API.Configuration(_dbFileNumber, _loc);

                XmlDocument _settingsXml = _config.Get();

                if (_settingsXml == null || _settingsXml.DocumentElement == null)
                {
                    throw new Exception("configuration XML is null");
                }

                NEXTEP.Gateway.Common.SystemManagement.Panel _settingsPanel = new NEXTEP.Gateway.Common.SystemManagement.Panel(_panelNode, _settingsXml.DocumentElement);

                _settingsPanel.SaveJsonValues(data);

                _config.Update(_settingsPanel.ConfigurationFile.OwnerDocument, "System Settings Saving Panel: " + panel);

                // pos interface settings
                if (panel != null && panel.ToLower() == "posinterface")
                {
                    JToken posInterfaceName = data.SelectToken("posinterface");
                    if (posInterfaceName != null && !string.IsNullOrEmpty(posInterfaceName.ToString()))
                    {
                        // if the pos interface settings are for xenial
                        if (posInterfaceName.ToString() == "NEXTEP.POP.Server.POSInterface.Xenial.XenialV1")
                        {
                            // parse the locations
                            JToken xenialLocations = data.SelectToken("xenialLocation");
                            // for all xenial location/site settings being saved 
                            foreach (JToken xenialLocation in xenialLocations.Children())
                            {
                                // parse out the nextep location id and the xenial site id
                                JToken nexLocationId = xenialLocation.SelectToken("data.nexlocationid");
                                JToken xenialSiteId = xenialLocation.SelectToken("data.xenialsiteid");

                                bool success = _config.UpdateXenialWebhookAttribute(nexLocationId.ToString(), xenialSiteId.ToString());
                                if (success)
                                {
                                    Log.Logger.Publish(Log.LogLevel.Debug, $"Successfully saved LocationAttribute reference for LocationId: {nexLocationId} and Xenial SiteId: {xenialSiteId}");
                                }
                                else
                                {
                                    Log.Logger.Publish(Log.LogLevel.Debug, $"Failed to saved LocationAttribute reference for LocationId: {nexLocationId} and Xenial SiteId: {xenialSiteId}");
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}\nData: {5}", "Server", "savePanelValues", customer, location, panel, data.ToString()));
                Logger.Publish(ex);
                throw;
            }
        }

        [WebMethod]
        public string getControlValue(string customer, string location, string panel, string control)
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
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Server']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Server']");
            }

            try
            {
                Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(location);

                XmlNode panelnode = locationapplicationnode.SelectSingleNode(string.Format("./panel[@id='{0}']", panel));

                string filename = panelnode.Attributes["fileid"].Value;

                XmlNode temp = locationapplicationnode.SelectSingleNode(string.Format("./configurationfiles/configurationfile[@fileid='{0}']", filename));

                ConfigurationFileType dbfilenumber = (ConfigurationFileType)Enum.Parse(typeof(ConfigurationFileType), temp.Attributes["dbfilenumber"].Value);

                Common.API.Configuration config = new Common.API.Configuration(dbfilenumber, loc);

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
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}\nControl: {5}", "Server", "getControlValue", customer, location, panel, control));
                Logger.Publish(ex);
                throw;
            }
        }


        [WebMethod]
        public string getDefaultValues(string customer, string location, string panel)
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
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Foundation']/application[@id='Server']");
            }
            else
            {
                locationapplicationnode = applicationsettingsxml.SelectSingleNode("/config/settings[@name='Deli']/application[@id='Server']");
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
                Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}\nLocation: {3}\nPanel: {4}", "Server", "getDefualtValues", customer, location, panel));
                Logger.Publish(ex);
                throw;
            }
        }



    }
}
