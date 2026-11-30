using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.Scheduling;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Xml;
using System.Net.Http;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Threading;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class ThirdPartyMenuSyncSetup : BaseItemsPage
    {
        protected override Permissions RequiredPermissionForView => Permissions.MenuManagement_Access;
        private const string ThirdPartyMenuSyncRunTitle = "Third Party Menu Sync Status";
        private const string ThirdPartyMenuSyncRunContent = "Sync process is running. The page will be automatically refreshed and the user will be returned to the main page after the sync is complete. See History page for details.";

        private void SaveThirdPartySyncSettings()
        {
            try
            {
                SynchronizationType syncType = SynchronizationType.NextepTestSync;

                // sync type is found in system.xml now, retrieving it in order to save to DB
                if (Session["LoadedSystemXml"] != null && Session["LoadedSystemXml"].ToString().Length > 0)
                {
                    // check system setting value for 3rd party sync
                    XmlDocument systemDoc = new XmlDocument();
                    systemDoc.LoadXml(Session["LoadedSystemXml"].ToString());

                    string thirdPartySyncType = systemDoc.DocumentElement.GetAttribute("thirdpartysynctype");
                    int thirdPartySyncValue = -1;

                    if (int.TryParse(thirdPartySyncType, out thirdPartySyncValue) && thirdPartySyncValue >= 0)
                    {
                        syncType = (SynchronizationType)Enum.Parse(typeof(SynchronizationType), thirdPartySyncValue.ToString());

                        // retrieve form values, create new settings
                        ThirdPartyMenuSyncSettings newSettings = new ThirdPartyMenuSyncSettings(CurrentLocation.Company.CompanyId, CurrentLocation.LocationId);

                        newSettings.EnableMenuIntegration = chkTPSEnableMenuIntegration.Checked;
                        newSettings.EnableItemIntegration = chkTPSEnableItemIntegration.Checked;
                        newSettings.SyncType = syncType;
                        newSettings.AllowNewItemsInMyNextep = chkAllowNewItemsMyNextep.Checked;
                        newSettings.AutoPublish = chkTPSAutoPublish.Checked;
                        newSettings.SyncPrices = chkSyncPrices.Checked;
                        newSettings.SyncItemOnOff = chkSyncItems.Checked;
                        newSettings.SyncText = chkSyncText.Checked;
                        newSettings.SyncNutrition = chkSyncNutrition.Checked;
                        newSettings.EnableSchedule = chkSyncEnableSchedule.Checked;
                        newSettings.SyncImage = chkSyncImage.Checked;

                        if (syncType == SynchronizationType.XenialXmeFullMenuSync)
                        {
                            newSettings.ShowPriceFlag = chkTPSShowPriceFlag.Checked;
                        }

                        int newScheduleJobId = -1;

                        if (chkSyncEnableSchedule.Checked && thirdPartySyncSchedulePicker.IsValid())
                        {
                            if (newSettings.ScheduleJobId > 0)
                            {
                                newScheduleJobId = newSettings.UpdateSchedule(newSettings.ScheduleJobId, thirdPartySyncSchedulePicker.GetSchedule());
                            }
                            else
                            {
                                newScheduleJobId = newSettings.SaveSchedule(CurrentCompany.CompanyId, thirdPartySyncSchedulePicker.GetSchedule());

                                ThirdPartyMenuSyncSettings settings = new ThirdPartyMenuSyncSettings(CurrentLocation.Company.CompanyId, CurrentLocation.LocationId);
                                newSettings.ThirdPartyMenuSyncSettingsId = settings.ThirdPartyMenuSyncSettingsId;
                            }
                        }

                        if (chkTPSEnableMenuIntegration.Checked)
                        {
                            newSettings.MenuTemplate = ddlMenuDropDown.SelectedValue;
                            newSettings.MenuCategoryTemplate = ddlMenuCatDropDown.SelectedValue;
                            newSettings.MenuItemGroupTemplate = ddlMenuItemGroupDropDown.SelectedValue;
                            newSettings.ItemOptionsTemplate = ddlItemOptionsDropDown.SelectedValue;
                            newSettings.VariationsTemplate = ddlModVariationsDropDown.SelectedValue;
                            newSettings.ManyModifierQuantityTemplate = ddlManyModsQtyDropDown.SelectedValue;
                            newSettings.ManyModifierTemplate = ddlManyModsDropDown.SelectedValue;
                        } 
                        else
                        {
                            newSettings.MenuTemplate = null;
                            newSettings.MenuCategoryTemplate = null;
                            newSettings.MenuItemGroupTemplate = null;
                            newSettings.ItemOptionsTemplate = null;
                            newSettings.VariationsTemplate = null;
                            newSettings.ManyModifierQuantityTemplate = null;
                            newSettings.ManyModifierTemplate = null;
                        }

                        newSettings.ScheduleJobId = newScheduleJobId;

                        // Update the reference id in schedule job table to the sync settings id
                        ThirdPartyMenuSyncSettings.ThirdPartyMenuSync_UpdateReferenceId(newSettings.ScheduleJobId, newSettings.ThirdPartyMenuSyncSettingsId);

                        Logger.Publish(Log.LogLevel.Informational, $"ThirdPartyMenuSyncSetup.SaveThirdPartySyncSettings - Saving Third Party Menu Sync Settings");

                        bool success = newSettings.Save(CurrentCompany.CompanyId, CurrentLocation.LocationId);

                        if (success)
                        {
                            string auditNotes = $"Saved new Third Party Menu Sync Settings to Database. Location: {CurrentLocation.Name}. Menu Id: {Session["LocationMenuId"]}";

                            // write to audit DB regarding 3rd party menu sync action
                            Audit audit = new Audit(CurrentLocation.CompanyId, Audit.AuditAction.Add, "ThirdPartyMenuSyncSettings", CurrentMenuValues.CurrentOrderProcess.LocationId, auditNotes);
                            audit.AddDetail(Audit.AuditAction.Update, null, "Added New Third Party Menu Sync Settings");
                            audit.Save();

                            Logger.Publish(Log.LogLevel.Informational, $"ThirdPartyMenuSyncSetup.SaveThirdPartySyncSettings - Successfully saved Third Party Menu Sync Settings: {CurrentLocation.LocationIdentifier} {auditNotes}");
                        }
                        else
                        {
                            Logger.Publish(Log.LogLevel.Informational, "ThirdPartyMenuSyncSetup.SaveThirdPartySyncSettings error");
                        }
                    }
                    else
                    {
                        Logger.Publish(Log.LogLevel.Informational, $"SaveThirdPartySyncSettings - Could not parse sync type");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "ThirdPartyMenuSyncSetup.SaveThirdPartySyncSettings error:");
                Logger.Publish(ex);
            }
        }

        private void LoadThirdPartySyncSettings()
        {
            try
            {
                ThirdPartyMenuSyncSettings settings = new ThirdPartyMenuSyncSettings(CurrentLocation.Company.CompanyId, CurrentLocation.LocationId);

                // set page form 
                chkTPSEnableItemIntegration.Checked = settings.EnableItemIntegration;
                chkAllowNewItemsMyNextep.Checked = settings.AllowNewItemsInMyNextep;
                chkTPSAutoPublish.Checked = settings.AutoPublish;
                chkSyncPrices.Checked = settings.SyncPrices;
                chkSyncItems.Checked = settings.SyncItemOnOff;
                chkSyncText.Checked = settings.SyncText;
                chkSyncNutrition.Checked = settings.SyncNutrition;
                chkSyncEnableSchedule.Checked = settings.EnableSchedule;
                chkSyncImage.Checked = settings.SyncImage;

                if (chkTPSEnableItemIntegration.Checked)
                {
                    btnRunNow.Enabled = true;
                    pnlCommonSection.Visible = true;
                    pnlSchedulingSection.Visible = true;
                }
                else
                {
                    btnRunNow.Enabled = false;
                    pnlCommonSection.Visible = false;
                    pnlSchedulingSection.Visible = false;
                }

                if (chkSyncEnableSchedule.Checked)
                {
                    thirdPartySyncSchedulePicker.Visible = true;
                }
                else
                {
                    thirdPartySyncSchedulePicker.Visible = false;
                }                

                // Retrieve Sync name and set custom labels
                // sync type is found in system.xml now, retrieving it in order to load form data
                if (Session["LoadedSystemXml"] != null && Session["LoadedSystemXml"].ToString().Length > 0)
                {
                    try
                    {
                        // check system setting value for 3rd party sync
                        XmlDocument systemDoc = new XmlDocument();
                        systemDoc.LoadXml(Session["LoadedSystemXml"].ToString());

                        string thirdPartySyncType = systemDoc.DocumentElement.GetAttribute("thirdpartysynctype");
                        int thirdPartySyncValue = -1;

                        if (int.TryParse(thirdPartySyncType, out thirdPartySyncValue) && thirdPartySyncValue >= 0)
                        {
                            SynchronizationType syncType = (SynchronizationType)Enum.Parse(typeof(SynchronizationType), thirdPartySyncValue.ToString());

                            if (syncType == SynchronizationType.XenialXmeFullMenuSync)
                            {
                                ddlEnableMenuIntegration.Visible = true;
                                chkTPSEnableMenuIntegration.Checked = settings.EnableMenuIntegration;
                                ddlShowPriceFlag.Visible = true;
                                chkTPSShowPriceFlag.Checked = settings.ShowPriceFlag ?? true;
                                
                                List<string> templateDataSource = PopulateMenuTemplates("menubutton", settings.MenuTemplate);
                                ProcessDropDown(ddlMenuDropDown, templateDataSource, settings.MenuTemplate, "Main Menu");

                                templateDataSource = PopulateMenuTemplates("menubutton", settings.MenuCategoryTemplate);
                                ProcessDropDown(ddlMenuCatDropDown, templateDataSource, settings.MenuCategoryTemplate, "Select One Item");

                                templateDataSource = PopulateMenuTemplates("selectone", settings.MenuItemGroupTemplate, "selectonequantity");
                                ProcessDropDown(ddlMenuItemGroupDropDown, templateDataSource, settings.MenuItemGroupTemplate, "Select One Item");

                                templateDataSource = PopulateMenuTemplates("selectone", settings.ItemOptionsTemplate);
                                ProcessDropDown(ddlItemOptionsDropDown, templateDataSource, settings.ItemOptionsTemplate, "Select One Item Modification");

                                templateDataSource = PopulateMenuTemplates("lessmore", settings.VariationsTemplate, "variation");
                                ProcessDropDown(ddlModVariationsDropDown, templateDataSource, settings.VariationsTemplate, "Select Many Modifiers - LNM");

                                templateDataSource = PopulateMenuTemplates("selectonequantity", settings.ManyModifierQuantityTemplate);
                                ProcessDropDown(ddlManyModsQtyDropDown, templateDataSource, settings.ManyModifierQuantityTemplate, "Select Many Modifiers - Quantity");

                                templateDataSource = PopulateMenuTemplates("selectmanymodifier", settings.ManyModifierTemplate);
                                ProcessDropDown(ddlManyModsDropDown, templateDataSource, settings.ManyModifierTemplate, "Select Many Modifiers");
                            } 
                            else
                            {
                                ddlEnableMenuIntegration.Visible = false;
                                chkTPSEnableMenuIntegration.Checked = false;
                                ddlShowPriceFlag.Visible = false;
                            }

                            string syncName = ThirdPartyMenuSyncSettings.GetThirdPartyIntegrationName(syncType); // TODO: original was: settings.SyncType

                            if (syncName.Length > 0)
                            {
                                lblThirdPartyMenuSyncTitle.Text = $"Integration Settings - {syncName}";
                                lblThirdPartySyncMessage.Text = $"A {syncName} integration is available for this revenue center";
                            }
                        }
                        else
                        {
                            Log.Logger.Publish(Log.LogLevel.Informational, $"LoadThirdPartySyncSettings - Could not parse thirdPartySyncValue!");
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                }

                xenialMenuMappings.Visible = chkTPSEnableMenuIntegration.Checked;

                // retrieve schedule values
                int scheduleJobId = -1;

                scheduleJobId = settings.ScheduleJobId;

                if (scheduleJobId != -1)
                {
                    // load thirdPartySyncSchedulePicker values
                    Schedule thirdPartySchedule = Schedule.Get(scheduleJobId);
                    thirdPartySyncSchedulePicker.LoadSchedule(thirdPartySchedule);
                    thirdPartySyncSchedulePicker.ShowAdvancedSection = true;
                    thirdPartySyncSchedulePicker.AllowHoursEdit = true;
                    thirdPartySyncSchedulePicker.Visible = true;
                }


            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "ThirdPartyMenuSyncSetup.LoadThirdPartySyncSettings error:");
                Logger.Publish(ex);
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                LoadThirdPartySyncSettings();
            }

            ThirdPartyMenuSyncRun thirdPartyMenuSyncRun = new ThirdPartyMenuSyncRun(CurrentCompany.CompanyId);
            if (thirdPartyMenuSyncRun.IsRunning(new Guid(CurrentLocation.LocationId)))
            {
                SetControlsStatusWhenRunning();
            }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
            if (rights != PermissionRights.Full)
            {
                btnSave.Enabled = false;
                btnSave.Visible = false;
                btnRunNow.Enabled = false;
                btnRunNow.Visible = false;
                chkTPSEnableItemIntegration.Enabled = false;
                chkAllowNewItemsMyNextep.Enabled = false;
                chkTPSAutoPublish.Enabled = false;
                chkSyncPrices.Enabled = false;
                chkSyncItems.Enabled = false;
                chkSyncText.Enabled = false;
                chkSyncNutrition.Enabled = false;
                chkSyncEnableSchedule.Enabled = false;
                chkSyncImage.Enabled = false;

                // disable date picker custom control
                thirdPartySyncSchedulePicker.Disable();

                btnCancel.Text = "Back";
            }
        }

        protected override Permissions[] AllPermissionForView
        {
            get
            {
                Permissions[] perms = new Permissions[1];
                perms[0] = Permissions.MenuManagement_ThirdPartyMenuSync;
                return perms;
            }
        }

        protected void btnRunNow_Click(object sender, EventArgs e)
        {
            try
            {
                ThirdPartyMenuSyncRun thirdPartyMenuSyncRun = new ThirdPartyMenuSyncRun(CurrentCompany.CompanyId);

                Page.Validate();
                if (Page.IsValid)
                {
                    // Check if sync is already running
                    if (thirdPartyMenuSyncRun.IsRunning(new Guid(CurrentLocation.LocationId)))
                    {
                        SetControlsStatusWhenRunning();
                    }
                    else
                    {
                        PermissionRights menuSyncRights = CurrentUser.GetRights(Permissions.MenuManagement_ThirdPartyMenuSync);

                        if (menuSyncRights == PermissionRights.Full)
                        {
                            SaveThirdPartySyncSettings();
                        }

                        if ((!chkSyncEnableSchedule.Checked || thirdPartySyncSchedulePicker.IsValid()) && sender != null && DoRunNow())
                        {
                            Session["SynchronizationPublish"] = "true";
                            Response.Redirect("~/Web/MenuManagement/Publish.aspx");
                        }
                    }
                }
                else
                {
                    ValidationSummary1.HeaderText = "Please select applicable templates from the Xenial Menu Mappings dropdowns to run the sync.";
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private bool DoRunNow()
        {
            bool result = false;
            try
            {
                // call third party menu sync job / process / class
                SynchronizationInput syncInput = new SynchronizationInput();
                syncInput.CompanyId = CurrentCompany.CompanyId;
                syncInput.LocationId = CurrentLocation.LocationId;
                syncInput.UserId = CurrentUser.UserId;
                syncInput.Source = Convert.ToString((int)SynchronizationSource.RunNowFromMyNextep);

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(syncInput);

                string uri = ThirdPartyMenuSyncSettings.GetThirdPartyMenuSyncApiUri();
                HttpClient client = new HttpClient();
                HttpContent httpContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                HttpResponseMessage resp = client.PostAsync(uri, httpContent).Result;
                result = true;

                //Task.Factory.StartNew(() =>
                //{
                //    ThirdPartyMenuSyncRun thirdPartyMenuSyncRun = new ThirdPartyMenuSyncRun(CurrentCompany.CompanyId);
                //    do
                //    {
                //        Thread.Sleep(30 * 1000);
                //    }
                //    while (thirdPartyMenuSyncRun.IsRunning(new Guid(CurrentLocation.LocationId)));
                //}).ContinueWith(t =>
                //{
                //    if (t.IsCompleted)
                //    {
                //        SignalR.LockOutHub.NotifyAllUserRefreshMenusMessage(CompanyId, LocationId, "MenuManagement");
                //    }
                //});
            }
            catch (Exception ex)
            {
                base.AddNotificationError("An error has occurred running the integration: " + ex.Message);
                Log.Logger.Publish(Log.LogLevel.Informational, $"DoRunNow error: {ex.Message}");
            }

            // write to audit DB regarding 3rd party menu sync action
            string auditNotes = $"Manual Third Party Menu Sync Process Requested";
            Audit audit = new Audit(CurrentLocation.CompanyId, Audit.AuditAction.Informational, "ThirdPartyMenuSync", CurrentMenuValues.CurrentOrderProcess.LocationId, auditNotes);
            audit.AddDetail(Audit.AuditAction.Update, null, "Third Party Menu Sync Requested");
            audit.Save();

            return result;
        }

        protected void btnHistory_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/MenuManagement/ThirdPartyMenuSyncHistory.aspx");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                PermissionRights menuSyncRights = CurrentUser.GetRights(Permissions.MenuManagement_ThirdPartyMenuSync);

                Page.Validate();
                if (Page.IsValid)
                {
                    if (menuSyncRights == PermissionRights.Full)
                    {
                        SaveThirdPartySyncSettings();
                    }
                    if (!chkSyncEnableSchedule.Checked || thirdPartySyncSchedulePicker.IsValid())
                    {
                        Response.Redirect("~/Web/MenuManagement/Menu.aspx");
                    }
                } 
                else
                {
                    ValidationSummary1.HeaderText = $"Please select applicable templates from the Xenial Menu Mappings dropdowns save sync settings.";
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"btnSave_Click error: {ex.Message}");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }

        protected void chkSyncEnableSchedule_Clicked(object sender, EventArgs e)
        {
            try
            {
                // toggle schedule picker on / off
                if (chkSyncEnableSchedule.Checked)
                {
                    thirdPartySyncSchedulePicker.Visible = true;
                }
                else
                {
                    thirdPartySyncSchedulePicker.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"chkSyncEnableSchedule_Clicked error: {ex.Message}");
            }
        }

        protected void chkTPSEnableItemIntegration_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTPSEnableItemIntegration.Checked)
            {
                btnRunNow.Enabled = true;
                pnlCommonSection.Visible = true;
                pnlSchedulingSection.Visible = true;
            }
            else
            {
                btnRunNow.Enabled = false;
                pnlCommonSection.Visible = false;
                pnlSchedulingSection.Visible = false;
            }
        }

        protected void chkTPSEnableMenuIntegration_CheckedChanged(object sender, EventArgs e)
        {
            xenialMenuMappings.Visible = chkTPSEnableMenuIntegration.Checked;
            ddlMenuDropDownValidator.Enabled = chkTPSEnableMenuIntegration.Checked;
            ddlMenuCatDropDownValidator.Enabled = chkTPSEnableMenuIntegration.Checked;
            ddlItemOptionsValidator.Enabled = chkTPSEnableMenuIntegration.Checked;
            ddlModVariationsValidator.Enabled = chkTPSEnableMenuIntegration.Checked;
            ddlManyModsQtyValidator.Enabled = chkTPSEnableMenuIntegration.Checked;
            ddlManyModsValidator.Enabled = chkTPSEnableMenuIntegration.Checked;
        }

        private void SetControlsStatusWhenRunning()
        {
            // Inform user through banner that sync is running
            base.AddNotificationMsg(ThirdPartyMenuSyncRunTitle, ThirdPartyMenuSyncRunContent);

            // Disable the controls
            foreach (System.Web.UI.Control c in pnlThirdPartyMenuSync.Controls)
            {
                Type t = c.GetType();
                if (t.Name == "CheckBox" || t.Name == "Button")
                {
                    System.Web.UI.WebControls.WebControl wc = (System.Web.UI.WebControls.WebControl)c;
                    wc.Enabled = false;
                }
            }
            btnHistory.Enabled = true;
            btnCancel.Enabled = true;
        }

        protected List<string> PopulateMenuTemplates(string firstBtnType, string setting, string secondBtnType = null)
        {
            List<string> templateList = new List<string>();
            templateList.Add("");
            XmlDocument doc = new XmlDocument();

            try
            {
                if (Session["LoadedTemplatesXml"] != null)
                {
                    doc.LoadXml(Session["LoadedTemplatesXml"].ToString());
                }
                else
                {
                    string templatesXml = Preview.Utility.GetMediaFile("Templates", "templates.xml");
                    doc.LoadXml(templatesXml);
                }

                if (doc != null)
                {
                    XmlNodeList templateNodes = doc.SelectNodes("/TEMPLATES/TEMPLATE");

                    foreach (XmlElement node in templateNodes)
                    {
                        XmlNodeList supportedBtnTypes = node.SelectNodes("SUPPORTEDBUTTONTYPE");

                        bool supportedTemplate = supportedBtnTypes.Cast<XmlNode>().Any(n => n.Attributes["buttontype"]?.Value.ToLower() == firstBtnType.ToLower() || n.Attributes["buttontype"]?.Value.ToLower() == secondBtnType?.ToLower());
                
                        if (supportedTemplate && node.HasAttribute("name"))
                        {
                            templateList.Add(node.GetAttribute("name"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, $"PopulateMenuTemplates error: {ex.Message}");
            }
            return templateList;
        }

        private void ProcessDropDown(DropDownList dropDownList, List<string> dataSource, string settingValue, string defaultValue)
        {
            dropDownList.DataSource = dataSource;
            dropDownList.AppendDataBoundItems = true;
            dropDownList.DataBind();
            dropDownList.SelectedValue = String.IsNullOrEmpty(settingValue) ? dropDownList.Items?.FindByValue(defaultValue)?.ToString() : settingValue;
        }
    }
}