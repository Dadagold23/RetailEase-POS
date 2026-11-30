using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.SystemManagement
{
    public partial class SystemSettingsMulti : BasePage
    {
        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.SystemManagement_Access; }
        }


        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            // This is the same method used in the main SystemSettings
			if (Modules.GetDataBaseType(CurrentCompany.CompanyId) == Modules.DataBaseType.Kiosk)
			{
				Response.Cookies.Add(new HttpCookie("DBType", "Foundation"));
			}
			else
			{
				Response.Cookies.Add(new HttpCookie("DBType", "Deli"));
			}

            if (CurrentUser.GetRights(Common.Enumerations.Permissions.SystemManagement_Access) == Common.Enumerations.PermissionRights.Full)
            {
                Response.Cookies.Add(new HttpCookie("isSysMg", "true"));
            }
            else
            {
                Response.Cookies.Add(new HttpCookie("isSysMg", "false"));
            }
        }


        protected void btnSubmitSetting_Click(object sender, EventArgs e)
        {
            string logPrefix = "SystemSettingsMulti.SubmitSetting_Click: ";
            locationsdiv.Style["display"] = "none";

            if (Request.Form["ControlType"] == null)
            {
                Logger.Publish(Log.LogLevel.Informational, String.Format(logPrefix + "Error: ControlType not received for System Setting panel [{0}], setting [{1}], or value [{2}]", 
                    (Request.Form["settingspanelselect"] == null ? "" : Request.Form["settingspanelselect"]),
                    (Request.Form["settingselect"] == null ? "" : Request.Form["settingselect"]),
                    (Request.Form["settingvaluehidden"] == null ? "" : Request.Form["settingvaluehidden"])));
            }
            else
            {   // settingvalue will come in as null if the control type is a checkbox and it's not checked; in this case the value should be "false"
                string controlType = Request.Form["ControlType"];
                string settingValue = "";

                if (Request.Form["settingvaluehidden"] == null)
                {
                    if (controlType == "checkbox")
                    {
                        settingValue = "false";
                    }
                    else
                    {   // If settingvalue is null and it's not a checkbox, no good - setting it to null will get it caught in the next check
                        settingValue = null;
                    }
                }
                else
                {
                    settingValue = Request.Form["settingvaluehidden"];
                }

                if (settingValue == null || Request.Form["settingspanelselect"] == null || Request.Form["settingselect"] == null)
                {
                    Logger.Publish(Log.LogLevel.Informational, String.Format(logPrefix + "Error: Missing parameter(s): System Setting panel [{0}], setting [{1}], or value [{2}]", 
                        (Request.Form["settingspanelselect"] == null ? "" : Request.Form["settingspanelselect"]),
                        (Request.Form["settingselect"] == null ? "" : Request.Form["settingselect"]),
                        (Request.Form["settingvaluehidden"] == null ? "" : Request.Form["settingvaluehidden"])));
                }
                else
                {
                    string settingsPanel = Request.Form["settingspanelselect"];
                    string settingId = Request.Form["settingselect"];

                    string[] settingsPanelParts = settingsPanel.Split('.');
                    if (settingsPanelParts == null || settingsPanelParts.Count() != 3)
                    {
                        Logger.Publish(Log.LogLevel.Informational, logPrefix + "Error: SettingsPanelSelect parameter should have 3 parts; received invalid value of [" + (settingsPanel == null ? "NULL" : settingsPanel) + "]");
                    }
                    else
                    {
                        string settingsPanelType = settingsPanelParts[0];
                        string settingsPanelApplication = settingsPanelParts[1];
                        string settingsPanelArea = settingsPanelParts[2];
                        string settingAttribute = "";

                        XmlDocument applicationSettingsXml = GetApplicationSettingsXml();
                        if (applicationSettingsXml != null && applicationSettingsXml.OuterXml.Length > 0)
                        {
                            int fileType = 0;
                            string xPath = "";
                            switch (settingsPanelApplication)
                            {
                                case "Server":
                                    fileType = 4;   // TM app config
                                    break;

                                case "Location":
                                    fileType = 2;   // System.xml
                                    break;

                                default:
                                    Logger.Publish(Log.LogLevel.Informational, logPrefix + "Error: settingsPanelApplication parameter has unknown invalid value of [" + (settingsPanelApplication == null ? "NULL" : settingsPanelApplication) + "]");
                                    break;
                            }

                            // Get the locations for this company and display the current value for this setting
                            if (fileType > 0)
                            {
                                // Get the path used in the config file for the setting from application-settings.xml
                                XmlElement panelElement = (XmlElement)applicationSettingsXml.SelectSingleNode(String.Format("/config/settings[@name='{0}']/application[@id='{1}']/panel[@id='{2}']", 
                                    settingsPanelType, settingsPanelApplication, settingsPanelArea));
                                if (panelElement == null)
                                {
                                    Logger.Publish(Log.LogLevel.Informational, logPrefix + String.Format("Error: Panel element not found for Type [{0}], Application [{1}], Panel [{2}]",
                                        (String.IsNullOrEmpty(settingsPanelType) ? "" : settingsPanelType), 
                                        (String.IsNullOrEmpty(settingsPanelApplication) ? "" : settingsPanelApplication),
                                        (String.IsNullOrEmpty(settingsPanelArea) ? "" : settingsPanelArea)
                                    ));
                                }
                                else
                                {
                                    XmlElement settingElement = (XmlElement)panelElement.SelectSingleNode("setting[@id='" + settingId + "']");
                                    if (settingElement == null)
                                    {
                                        Logger.Publish(Log.LogLevel.Informational, logPrefix + String.Format("Error: Setting element not found for Type [{0}], Application [{1}], Panel [{2}], Setting [{3}]",
                                            (String.IsNullOrEmpty(settingsPanelType) ? "" : settingsPanelType), 
                                            (String.IsNullOrEmpty(settingsPanelApplication) ? "" : settingsPanelApplication),
                                            (String.IsNullOrEmpty(settingsPanelArea) ? "" : settingsPanelArea),
                                            (String.IsNullOrEmpty(settingId) ? "" : settingId)
                                        ));
                                    }
                                    {
                                        string panelPath = panelElement.GetAttribute("elementpath");
                                        string panelPath2 = panelElement.GetAttribute("elementpath2");
                                        string settingPath = settingElement.GetAttribute("elementpath");

                                        xPath = panelPath;
                                        xPath += (String.IsNullOrEmpty(settingPath) ? "" : "/" + settingPath);

                                        if (! String.IsNullOrEmpty(panelPath2))
                                        {
                                            xPath += ", " + panelPath2;
                                            xPath += (String.IsNullOrEmpty(settingPath) ? "" : "/" + settingPath);
                                        }

                                        settingAttribute = settingElement.GetAttribute("attributename");
                                    }
                                }

                                if (!String.IsNullOrEmpty(xPath) && !String.IsNullOrEmpty(settingAttribute))
                                {
                                    // Get the list of company locations and each of their current value for this setting
                                    DataTable locations = NEXTEP.Gateway.Common.API.SystemManagement.GetCompanyLocationsSetting(this.CompanyId, fileType, xPath, settingAttribute);
				                    if (locations != null && locations.Rows.Count > 0)
                                    {
                                        locations.Columns.Add("Result", Type.GetType("System.String"));  // For later use when this data is transferred to the Save/Publish confirmation grid
                                        rgLocations.DataSource = locations;
                	                    rgLocations.DataBind();

                                        ViewState["LocationsList"] = locations;   // Save this for use after the submit of location selections
                                        locationsdiv.Style["display"] = "inline";
                                    }
                                }
                                else
                                {
                                    Logger.Publish(Log.LogLevel.Informational, logPrefix + String.Format(
                                        "Unable to process setting value change; all necessary parameters are not set. Filetype [{0}], Xpath [{1}], SettingAttribute [{2}]",
                                        fileType, 
                                        (String.IsNullOrEmpty(xPath) ? "" : xPath),
                                        (String.IsNullOrEmpty(settingAttribute) ? "" : settingAttribute)));
                                }
                            }
                            else
                            {
                                Logger.Publish(Log.LogLevel.Informational, logPrefix + String.Format(
                                    "Unable to process setting value change; Filetype could not be determined. Filetype = [{0}]", fileType));
                            }
                        }
                        else
                        {
                            Logger.Publish(Log.LogLevel.Informational, logPrefix + "Unable to process setting value change; application-settings.xml could not be loaded");
                        }
                    }
                }
            }
        }


		protected void btnCancel_Click(object sender, EventArgs e)
		{
            Response.Redirect("~/Web/SystemManagement/Menu.aspx");
		}


        protected void SubmitLocations_Click(object sender, EventArgs e)
        {
            string logPrefix = "SystemSettingsMulti.SubmitLocations_Click: ";

            if (Request.Form["ControlType"] == null)
            {
                Logger.Publish(Log.LogLevel.Informational, String.Format(logPrefix + "Error: ControlType not received for System Setting panel [{0}], setting [{1}], or value [{2}]", 
                    (Request.Form["settingspanelselect"] == null ? "" : Request.Form["settingspanelselect"]),
                    (Request.Form["settingselect"] == null ? "" : Request.Form["settingselect"]),
                    (Request.Form["settingvaluehidden"] == null ? "" : Request.Form["settingvaluehidden"])));
            }
            else
            {   // settingvalue will come in as null if the control type is a checkbox and it's not checked; in this case the value should be "false"
                string controlType = Request.Form["ControlType"];
                string settingValue = "";

                if (Request.Form["settingvaluehidden"] == null)
                {
                    if (controlType == "checkbox")
                    {
                        settingValue = "false";
                    }
                    else
                    {   // If settingvalue is null and it's not a checkbox, no good - setting it to null will get it caught in the next check
                        settingValue = null;
                    }
                }
                else
                {
                    settingValue = Request.Form["settingvaluehidden"];
                }

                string settingsPanel = Request.Form["settingspanelselect"];
                string settingId = Request.Form["settingselect"];

                string[] settingsPanelParts = settingsPanel.Split('.');
                if (settingsPanelParts == null || settingsPanelParts.Count() != 3)
                {
                    Logger.Publish(Log.LogLevel.Informational, logPrefix + "Error: SettingsPanelSelect parameter should have 3 parts; received invalid value of [" + (settingsPanel == null ? "NULL" : settingsPanel) + "]");
                }
                else
                {
                    string settingsPanelType = settingsPanelParts[0];
                    string settingsPanelApplication = settingsPanelParts[1];
                    string settingsPanelArea = settingsPanelParts[2];

                    DataTable updatedLocations = new DataTable();
                    updatedLocations.Columns.Add("LocationId", Type.GetType("System.String"));
                    updatedLocations.Columns.Add("LocationNumber", Type.GetType("System.String"));
                    updatedLocations.Columns.Add("Name", Type.GetType("System.String"));
                    updatedLocations.Columns.Add("CityState", Type.GetType("System.String"));
                    updatedLocations.Columns.Add("Theme", Type.GetType("System.String"));
                    updatedLocations.Columns.Add("SettingValue", Type.GetType("System.String"));
                    updatedLocations.Columns.Add("Result", Type.GetType("System.String"));

                    DataTable locationsDataTable = (DataTable)ViewState["LocationsList"];

                    bool anyChecked = false;
                    bool publishSystemXml = false;
                    bool publishTMProfile = false;

                    foreach (GridDataItem dataitem in rgLocations.Items)
                    {
                        CheckBox checkBox = (CheckBox)dataitem.FindControl("chkSelect");
                        publishSystemXml = false;
                        publishTMProfile = false;

                        if (checkBox != null)
                        {
                            if (checkBox.Checked == true)
                            {
                                anyChecked = true;
                                string locationId = dataitem["LocationId"].Text;
                                bool saved = SaveConfigChange(locationId, settingsPanelType, settingsPanelApplication, settingsPanelArea, settingId, settingValue);

                                string publishResult = "";
                                if (saved && chkPublish.Checked)
                                {
                                    bool fileTypeSet = false;
                                    ConfigurationFileType fileType = ConfigurationFileType.TMProfile;
                                    switch (settingsPanelApplication)
                                    {
                                        case "Server":
                                            publishTMProfile = true;
                                            fileType = ConfigurationFileType.TMProfile;
                                            fileTypeSet = true;
                                            break;

                                        case "Location":
                                            publishSystemXml = true;
                                            fileType = ConfigurationFileType.SystemXml;
                                            fileTypeSet = true;
                                            break;

                                        default:
                                            Logger.Publish(Log.LogLevel.Informational, logPrefix + "Error: settingsPanelApplication parameter has unknown invalid value of [" + (settingsPanelApplication == null ? "NULL" : settingsPanelApplication) + "]");
                                            break;
                                    }

                                    if (fileTypeSet)
                                    {
                                        publishResult = PublishConfig(locationId, fileType);
                                    }
                                }

                                DataRow[] locationRow = locationsDataTable.Select("LocationId='" + locationId + "'");
                                if (! String.IsNullOrEmpty(publishResult))
                                {
                                    locationRow[0]["Result"] = "Saved / " + publishResult;
                                }
                                else
                                {
                                    locationRow[0]["Result"] = (saved ? "Saved" : "Save Failed!");
                                }
                                locationRow[0]["SettingValue"] = settingValue;
                                updatedLocations.ImportRow(locationRow[0]);
                            }
                        }
                    }  // rgLocations loop

                    if (anyChecked)
                    {
                        rgLocationsUpdated.DataSource = updatedLocations;
                        rgLocationsUpdated.DataBind();
                        locationsdiv.Style["display"] = "none";
                        editdivserver.Style["display"] = "none";
                        locationsupdateddiv.Style["display"] = "inline";
                    }

                }  // Check for 3 settingsPanelParts
            }  // Check for ControlType
        }  // SubmitLocations_Click

  
        // This is the same logic as used in ServerService.asmx.cs > savePanelValues method (and the same in LocationService.asmx.cs)
        protected bool SaveConfigChange(string locationId, string settingsPanelType, string settingsPanelApplication, string settingsPanelArea, string settingId, string settingValue)
        {
            bool success = true;
            string logPrefix = "SystemSettingsMulti.aspx.cs.SaveConfigChange: ";

            // The pre-existing update code is designed to take this JObject parameter, so this will generate it from the raw string values
			JObject data = (JObject)JsonConvert.DeserializeObject("{\"" + settingId + "\":\"" + settingValue + "\"}");

            XmlDocument applicationSettingsXml = GetApplicationSettingsXml();
            if (applicationSettingsXml != null && applicationSettingsXml.OuterXml.Length > 0)
            {
    		    XmlNode locationApplicationNode = applicationSettingsXml.SelectSingleNode("/config/settings[@name='" + settingsPanelType + "']/application[@id='" + settingsPanelApplication + "']");
			    try
			    {
				    Locations location = NEXTEP.Gateway.Common.API.Locations.GetLocation(locationId);
				    XmlNode panelNode = locationApplicationNode.SelectSingleNode(String.Format("./panel[@id='{0}']", settingsPanelArea));

				    string filename = panelNode.Attributes["fileid"].Value;

				    XmlNode tempFileNode = locationApplicationNode.SelectSingleNode(String.Format("./configurationfiles/configurationfile[@fileid='{0}']", filename));

				    ConfigurationFileType dbFileNumber = (ConfigurationFileType)Enum.Parse(typeof(ConfigurationFileType), tempFileNode.Attributes["dbfilenumber"].Value);

				    Common.API.Configuration config = new Common.API.Configuration(dbFileNumber, location);

				    XmlDocument settingsXml = config.Get();  // This fails when it tries for the TM profile of a location that isn't the primary; then it just gets skipped
				    if (settingsXml == null || settingsXml.DocumentElement == null)
				    {
                        success = false;
				    }
                    else
                    {
				        NEXTEP.Gateway.Common.SystemManagement.Panel settingsPanel = new NEXTEP.Gateway.Common.SystemManagement.Panel(panelNode, settingsXml.DocumentElement);
				        settingsPanel.SaveJsonValues(data);
				        config.Update(settingsPanel.ConfigurationFile.OwnerDocument, "Multi Location System Setting - Saving setting [" + settingId + "] for panel [" + settingsPanelArea + "]");
                    }
			    }
			    catch (Exception ex)
			    {
                    success = false;
				    Logger.Publish(Log.LogLevel.Informational, String.Format(logPrefix +
                        "Error Attempting to save setting for Location [{0}], Panel Type [{1}], Application [{2}], Panel Area [{3}], Setting ID [{4}], Setting Value [{5}]",
                        (locationId == null ? "NULL" : locationId), 
                        (settingsPanelType == null ? "NULL" : settingsPanelType), 
                        (settingsPanelApplication == null ? "NULL" : settingsPanelApplication), 
                        (settingsPanelArea == null ? "NULL" : settingsPanelArea), 
                        (settingId == null ? "NULL" : settingId), 
                        (settingValue == null ? "NULL" : settingValue)));
				    Logger.Publish(ex);
			    }
            }
            else
            {
				Logger.Publish(Log.LogLevel.Informational, logPrefix + String.Format(logPrefix +
                    "application-settings.xml could not be loaded; Unable to save setting for Location [{0}], Panel Type [{1}], Application [{2}], Panel Area [{3}], Setting ID [{4}], Setting Value [{5}]",
                    (locationId == null ? "NULL" : locationId), 
                    (settingsPanelType == null ? "NULL" : settingsPanelType), 
                    (settingsPanelApplication == null ? "NULL" : settingsPanelApplication), 
                    (settingsPanelArea == null ? "NULL" : settingsPanelArea), 
                    (settingId == null ? "NULL" : settingId), 
                    (settingValue == null ? "NULL" : settingValue)));
            }
            return success;
        }  // SaveConfigChange


        // Return value is a user-friendly result message of the Publish
        private string PublishConfig(string locationId, ConfigurationFileType configType)
        {
            string logPrefix = "SystemSettingsMulti.PublishConfig: ";
            string publishResult = "Unable to Publish";

            Locations location = Locations.GetLocation(locationId);
            if (location == null)
            {
                Logger.Publish(Log.LogLevel.Informational, logPrefix + "Error: Unable to obtain Locations object for LocationId [" + (String.IsNullOrEmpty(locationId) ? "" : locationId) + "]");
            }
            else
            {
                try
                {
                    if (location.SupportState != SupportStateType.Active)
                    {
                        publishResult = "SupportState Inactive";
                    }
                    else
                    {
        	            Common.API.Configuration config = new NEXTEP.Gateway.Common.API.Configuration(configType, location);

			            if (!string.IsNullOrEmpty(config.GetConfiguration()))
			            {
				            if (config.CheckIntegrity())
				            {
                                Common.API.Configuration.ConfigurationPublishResults published = config.Publish();

					            switch(published)
					            {
						            case Common.API.Configuration.ConfigurationPublishResults.Success:
                                        publishResult = "Published";
                                        Logger.Publish(Log.LogLevel.Informational, logPrefix + String.Format("Successfully published [{0}] configuration for Location [{1}]", configType.ToString(), location.LocationIdentifier));
							            break;

						            case Common.API.Configuration.ConfigurationPublishResults.FailToPublish:
                                        publishResult = "Publish Failed!";
                                        Logger.Publish(Log.LogLevel.Informational, logPrefix + String.Format("Publish failed for configuration type [{0}] for Location [{1}]", configType.ToString(), location.LocationIdentifier));
							            break;

						            case Common.API.Configuration.ConfigurationPublishResults.FailToBackup:
                                        publishResult = "Published";
                                        Logger.Publish(Log.LogLevel.Informational, logPrefix + String.Format("Publish backup failed for configuration type [{0}] for Location [{1}]", configType.ToString(), location.LocationIdentifier));
							            break;
					            }
				            }
				            else
				            {
					            AddNotificationError(string.Format(Resources.ErrorMessages.SystemMan_Config_Malformed, configType.ToString()));
				            }
			            }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(Log.LogLevel.Informational, logPrefix + String.Format("Error occurred while attempting to publish configuration type [{0}] for Location [{1}]", configType.ToString(), location.LocationIdentifier));
                    Logger.Publish(ex);
                }
            }  // location check

            return publishResult;
        }  // PublishConfig


        protected DataTable NewUpdatedLocationsDatatable()
        {
            DataTable updatedLocations = new DataTable();
            updatedLocations.Columns.Add("LocationNumber", Type.GetType("System.String"));
            updatedLocations.Columns.Add("Name", Type.GetType("System.String"));
            updatedLocations.Columns.Add("CityState", Type.GetType("System.String"));
            updatedLocations.Columns.Add("Theme", Type.GetType("System.String"));
            updatedLocations.Columns.Add("SettingValue", Type.GetType("System.String"));
            updatedLocations.Columns.Add("Result", Type.GetType("System.String"));

            return updatedLocations;
        }


        protected void rgLocations_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridHeaderItem)
            {
                GridHeaderItem hItem = (GridHeaderItem)e.Item;
                CheckBox chkAll = (CheckBox)hItem.FindControl("chkAll");
                chkAllname.Value = chkAll.ClientID.ToString();
            }            
        }


        protected XmlDocument GetApplicationSettingsXml()
        {
			XmlDocument applicationSettingsXml = new XmlDocument();
			applicationSettingsXml.Load(Server.MapPath("~/Web/SystemManagement/NSM/xml/application-settings.xml"));
            return applicationSettingsXml;
        }

    }   // SystemSettingsMulti
}
