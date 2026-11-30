using System;
using System.Data;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using System.Collections.Generic;
using System.Web.Script.Services;
using NEXTEP.Gateway.Web.MenuManagement.Preview.Commands;
using System.Xml;
using System.Text.RegularExpressions;
using System.Threading;
using Newtonsoft.Json;
using System.Text;
using NEXTEP.Gateway.Web.SignalR;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    /// <summary>
    /// Provides support for retrieving item attributes info and execute menu management command.
    /// </summary>
    [WebService(Namespace = "http://www.nextepsystems.com/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    [ScriptService]
    public class MenuManagement : System.Web.Services.WebService
    {
        [WebMethod(true)]
        public string[] GetItemAttributeNames(string prefixText, int count, string contextKey)
        {
            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn())
            {
                return new string[0];
            }

            bool includeNutritionalInfo = true;
            bool.TryParse(contextKey, out includeNutritionalInfo);

            List<string> names = CurrentMenuValues.CurrentOrderProcess.Items.GetAllUniqueAttributeNames(prefixText, includeNutritionalInfo);

            names.Sort();
            return names.ToArray();
        }

        [WebMethod(true)]
        public string[] GetItemAttributeValues(string prefixText, int count, string contextKey)
        {
            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn())
            {
                return new string[0];
            }

            List<string> values = CurrentMenuValues.CurrentOrderProcess.Items.GetAllUniqueAttributeValuesForName(contextKey, prefixText);

            values.Sort();
            return values.ToArray();
        }

        [WebMethod(true)]
        public string ExecuteCommand(string commandXml)
        {
            string resp = string.Empty;

            //only check for a valid login if not local host
            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn())
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MenuManagement.ExecuteCommand() - unlogged in user attempting to call web service");
                return resp;
            }

            try
            {
                XmlRequestCommand cmd = CommandFactory.GetCommand(commandXml);
                if (cmd != null)
                {
                    resp = cmd.Execute();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            return resp;
        }

        [WebMethod(true)] // must be true for it to work with our authentication...
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public void ExecuteCommandUX(string commandName, string jsonCommand)
        {
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MenuManagement.ExecuteCommandUX()");
            string resp = string.Empty;

            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn())
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MenuManagement.ExecuteCommandUX() - unlogged in user attempting to call web service");
                return;
            }

            try
            {
                string requestXml = "";
                string resultXml = "";
                string resultClean = "";

                if (jsonCommand.Length > 0)
                {
                    // Convert the JSON to XML using the JsonXmlConverter, the same way UX does.
                    NEXTEP.Common.Utilities.JsonXmlConverter converter = new NEXTEP.Common.Utilities.JsonXmlConverter();
                    requestXml = converter.JSONtoXML(jsonCommand, commandName);


                    XmlRequestCommand request = CommandFactory.GetCommand(requestXml) as XmlRequestCommand;
                    if (request == null)
                    {
                        System.Diagnostics.Debug.WriteLine("MenuManagement.ExecuteCommandUX(): Unrecognized command " + commandName);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("MenuManagement.ExecuteCommandUX(): Processing message " + request.Name);
                        resultXml = request.Execute();
                    }
                }

                if (!String.IsNullOrEmpty(resultXml))
                {
                    // the logical connection and optionally send information back up to the HTML.                                        
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(resultXml);
                    string result = new NEXTEP.Common.Utilities.JsonXmlConverter().XMLtoJSON(xmlDoc, true);
                    result = Regex.Replace(result, "(\"(?:[^\"\\\\]|\\\\.)*\")|\\s+", "$1");
                    resultClean = result.Replace("\\", "\\\\"); // replace backslashes with double backslashes for things like media paths

                    NEXTEP.Gateway.Common.Utilities.JsonUtility.IsValidJson(resultClean);
                }

                // Clear the response out and send header information.
                Context.Response.Clear();
                Context.Response.ClearHeaders();
                Context.Response.ClearContent();
                Context.Response.ContentType = "application/json";

                // Send the rest of the information. Could be ~500 Kilobytes.
                Context.Response.Write(resultClean);
                Context.Response.End();
            }
            catch (ThreadAbortException e)
            {
                HttpContext.Current.Response.Flush();
                HttpContext.Current.Response.SuppressContent = true;
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        [WebMethod(true)] // must be true for it to work with our authentication...
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public void ExecuteCommandMobile(string commandName, string jsonCommand)
        {
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MenuManagement.ExecuteCommandMobile()");
            string resp = string.Empty;

            if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn())
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MenuManagement.ExecuteCommandMobile() - unlogged in user attempting to call web service");
                return;
            }

            try
            {
                string requestXml = "";
                string resultXml = "";
                string resultClean = "";

                if (jsonCommand.Length > 0)
                {
                    // Convert the JSON to XML using the JsonXmlConverter, the same way Mobile does.
                    NEXTEP.Common.Utilities.JsonXmlConverter converter = new NEXTEP.Common.Utilities.JsonXmlConverter();
                    requestXml = converter.JSONtoXML(jsonCommand, commandName);

                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(requestXml);
                    string newRequestXml = xmlDoc.DocumentElement.FirstChild.OuterXml;

                    XmlRequestCommand request = CommandFactory.GetCommand(newRequestXml) as XmlRequestCommand;
                    if (request == null)
                    {
                        System.Diagnostics.Debug.WriteLine("MenuManagement.ExecuteCommandMobile(): Unrecognized command " + commandName);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("MenuManagement.ExecuteCommandMobile(): Processing message " + request.Name);
                        resultXml = request.Execute();
                    }
                }

                if (!String.IsNullOrEmpty(resultXml))
                {
                    // the logical connection and optionally send information back up to the HTML.                                        
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(resultXml);
                    string result = new NEXTEP.Common.Utilities.JsonXmlConverter().XMLtoJSON(xmlDoc, false);
                    result = Regex.Replace(result, "(\"(?:[^\"\\\\]|\\\\.)*\")|\\s+", "$1");
                    resultClean = result.Replace("\\", "\\\\"); // replace backslashes with double backslashes for things like media paths

                    NEXTEP.Gateway.Common.Utilities.JsonUtility.IsValidJson(resultClean);
                }

                // Clear the response out and send header information.
                Context.Response.Clear();
                Context.Response.ClearHeaders();
                Context.Response.ClearContent();
                Context.Response.ContentType = "application/json";

                // Send the rest of the information. Could be ~500 Kilobytes.
                Context.Response.Write(resultClean);
                Context.Response.End();
            }
            catch (ThreadAbortException e)
            {
                HttpContext.Current.Response.Flush();
                HttpContext.Current.Response.SuppressContent = true;
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        [WebMethod(true)]
        public bool HasLocationWaitingChanged()
        {
            try
            {
                if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn())
                {
                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MenuManagement.HasLocationWaitingChanged() - unlogged in user attempting to call web service");
                    return true;
                }

                if (HttpContext.Current != null && HttpContext.Current.Session != null && HttpContext.Current.Session["LocationId"] != null)
                {
                    string locId = HttpContext.Current.Session["LocationId"].ToString();
                    if (locId != null && locId.Length > 0)
                    {
                        Common.API.Locations loc = Common.API.Locations.GetLocation(locId);
                        if (loc != null)
                        {
                            return !loc.GetLocationMenuStatus().IsWaiting;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            return false;
        }

        [WebMethod(true)]
        public bool HasMenuSaveFinished()
        {
            try
            {
                if (!NEXTEP.Gateway.Common.Utilities.SecurityUtility.IsUserLoggedIn())
                {
                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "MenuManagement.HasMenuSaveFinished() - unlogged in user attempting to call web service");
                    return true;
                }

                if (HttpContext.Current != null
                    && HttpContext.Current.Session != null
                    && HttpContext.Current.Session["myMenus_Saving"] != null
                    && HttpContext.Current.Session["myMenus_Saving"].ToString() == "true")
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            return true;
        }

        [WebMethod(true)] // must be true for it to work with our authentication...
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string defaultLvTheme()
        {
            string result = string.Empty;

            try
            {
                string htmlThemeXmlFileName = Server.MapPath(@"Preview\UX\LowVision\Media\htmltheme.xml");
                if (System.IO.File.Exists(htmlThemeXmlFileName))
                {
                    XmlDocument settings = new XmlDocument();
                    settings.Load(htmlThemeXmlFileName);
                    if (settings.DocumentElement != null)
                    {
                        NEXTEP.Common.Utilities.JsonXmlConverter converter = new NEXTEP.Common.Utilities.JsonXmlConverter();
                        result = converter.XMLtoJSON(settings);
                    }

                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            return result;
        }

        [WebMethod(true)] // must be true for it to work with our authentication...
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string revertLvTheme()
        {
            string result = string.Empty;

            try
            {
                string htmlThemeXmlFileName = Preview.Utility.MediaTempPath + @"__htmltheme.xml";
                if (System.IO.File.Exists(htmlThemeXmlFileName))
                {
                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"Found htmltheme.xml at {htmlThemeXmlFileName}");
                    XmlDocument settings = new XmlDocument();
                    settings.Load(htmlThemeXmlFileName);
                    if (settings.DocumentElement != null)
                    {

                        NEXTEP.Common.Utilities.JsonXmlConverter converter = new NEXTEP.Common.Utilities.JsonXmlConverter();
                        result = converter.XMLtoJSON(settings);
                    }
                }
                else
                {
                    htmlThemeXmlFileName = Preview.Utility.GetMediaFile("", "htmltheme.xml");
                    if (!string.IsNullOrEmpty(htmlThemeXmlFileName))
                    {
                        XmlDocument settings = new XmlDocument();
                        settings.LoadXml(htmlThemeXmlFileName);
                        if (settings.DocumentElement != null)
                        {
                            NEXTEP.Common.Utilities.JsonXmlConverter converter = new NEXTEP.Common.Utilities.JsonXmlConverter();
                            result = converter.XMLtoJSON(settings);
                        }
                    }
                    else
                    {
                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"Previewer.Utility.GetMediaFile() - returned null or empty string retrieving htmltheme.xml");
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            return result;
        }

        [WebMethod(true)]
        public void NofifySystemPublishComplete(string companyId, string locationId, string scheduledUser)
        {
            LockOutHub.NotifyUsersRefreshSystemManagement(companyId, locationId, scheduledUser);
        }
    }
}
