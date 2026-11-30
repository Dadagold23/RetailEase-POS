using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System;

namespace NEXTEP.Gateway.Web.SystemManagement
{
    public partial class Publish : BasePage
    {
        private bool _restartTm { get; set; }
        private bool _publishAll = true;

        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.SystemManagement_Access;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["publishAll"] != null)
                {
                    _publishAll = Request.QueryString["publishAll"].ToLower() == "true";
                }
                EffectiveDateInput.Enabled = false;
                EffectiveDateInput.SelectedDate = null;
            }
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            SystemPublishLog systemPublishLog = SystemPublishLog.GetSystemManagementPublishLogByLocationId(CurrentCompany.CompanyId, new Guid(CurrentLocation.LocationId));

            if (systemPublishLog != null && !systemPublishLog.IsPublishComplete && systemPublishLog.SchedulePublishDate.HasValue)
            {
                var time = systemPublishLog.SchedulePublishDate.Value.ToString("hh:mm tt");
                var date = systemPublishLog.SchedulePublishDate.Value.ToString("MM/dd/yyyy");
                string message = $"There are system setting updates scheduled by {systemPublishLog.CreatedUser} to be available after {time} on {date}.";
                string title = "Publish Pending";
                AddNotificationMsg(title, message);
                btnOK.Enabled = false;
                return;
            }

            try
            {
                Guid publishId = Guid.NewGuid();
                _restartTm = false;
                bool didPublish = false;
                bool didTMPublish = false;
                DateTime? delayExecuteTime = rbPublishNow.Checked ? null : EffectiveDateInput.SelectedDate;
                DateTime? delayExecuteTimeUTC = null;

                foreach (string locationNumber in Common.API.Configuration.GetLocationsFromTM(CurrentCompany.CompanyId, CurrentLocation.LocationId))
                {
                    Locations _loc = Locations.GetLocation(CurrentCompany.CompanyId, locationNumber);

                    //This stops the following exception from preventing all locations to be published.  The issue only 
                    //occurs in DEV at the moment so its okay to blow past the bad location. In prod, this might be bad.
                    //An unexpected error has occurred. Contact support if errors continue. Error: Value cannot be null. Parameter name: g
                    if (_loc.LocationId == null)
                    {
                        Log.Logger.Publish(Log.LogLevel.Informational, $"Locations.GetLocation returned location object for {locationNumber} which has a null locationId. Skipping publish for this location!!");
                        continue;
                        // comment out the continue and uncomment the throw below if this code goes beyond DEV
                        //throw new Exception($"Locations.GetLocation returned location object for {locationNumber} which has a null locationId.  Publishing stopped.");
                    }
                    var logToTM = delayExecuteTime.HasValue
                        ? $"SystemManagement Publish from mynextep started. Location: {_loc.LocationIdentifier}, User {base.CurrentUser.UserName}, Delay execute time: {delayExecuteTime.Value.ToString("yyyy-MM-dd HH:mm")}. mynextep time: {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}"
                        : $"SystemManagement Publish from mynextep started. Location: {_loc.LocationIdentifier}, User {base.CurrentUser.UserName}. mynextep time: {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}";
                    Common.Utilities.LicensingUtility.SendLogToTM(_loc, logToTM);
                    var auditMessage = delayExecuteTime.HasValue ? $"System Management Publish Pending, delay execute time: {delayExecuteTime.Value.ToString("yyyy-MM-dd HH:mm")}" : "System Management Publish";
                    Audit locAudit = new Audit(CurrentCompany.CompanyId, Audit.AuditAction.Publish, "ConfigurationXml", new Guid(_loc.LocationId), auditMessage);

                    if (_loc.CurrentTimeZone != null && delayExecuteTime.HasValue)
                    {
                        TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(_loc.CurrentTimeZone.FullName);
                        delayExecuteTimeUTC = TimeZoneInfo.ConvertTimeToUtc(delayExecuteTime.Value, timeZoneInfo);
                    }
                    else
                    {
                        delayExecuteTimeUTC = delayExecuteTime;
                    }
                    didPublish = PublishConfigFile(_loc, locAudit, publishId, ConfigurationFileType.SystemXml, delayExecuteTimeUTC);
                    if (_loc.LocationId == CurrentLocation.LocationId)
                    {
                        didPublish = PublishConfigFile(_loc, locAudit, publishId, ConfigurationFileType.PrintJobs, delayExecuteTimeUTC) || didPublish;
                        didPublish = PublishConfigFile(_loc, locAudit, publishId, ConfigurationFileType.KioskTextXML, delayExecuteTimeUTC) || didPublish;
                        didPublish = PublishConfigFile(_loc, locAudit, publishId, ConfigurationFileType.POSPaymentButtons, delayExecuteTimeUTC) || didPublish;
                        didTMPublish = PublishConfigFile(_loc, locAudit, publishId, ConfigurationFileType.TMProfile, delayExecuteTimeUTC);
                    }
                    locAudit.Save();

                    // The following code has been moved to the file: SystemPublishCompleteResponse.cs
                    //System.Threading.ThreadPool.QueueUserWorkItem(UpdateLocationData, _loc.LocationId);
                }

                if (didTMPublish || didPublish)
                {
                    SystemPublishLog.SaveSystemManagementPublishLog(CurrentCompany.CompanyId, new Guid(CurrentLocation.LocationId), publishId,
                        _restartTm, delayExecuteTime, "", CurrentUser.UserName);

                    //let the TM know that publish is complete and to reload, this is not needed if the TM profile was published
                    var commandXml = $"<SYSTEMPUBLISHCOMPLETE source='System Management' locationid='{CurrentLocation.LocationIdentifier}' publishid='{publishId}' isscheduled='{delayExecuteTime.HasValue}' ts='{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}' tm='{didTMPublish.ToString().ToLower()}' user='{CurrentUser.UserName}' />";
                    Common.Utilities.LicensingUtility.SendCommand(CurrentLocation, "SYSTEMPUBLISHCOMPLETE", commandXml, delayExecuteTimeUTC);
                }
                Common.API.Configuration.CleanOldConfiguraitonBackups(CurrentCompany.CompanyId);

                _publishAll = true;
                pnlSuccess.Visible = true;

                if (rbPublishNow.Checked)
                {
                    lblMessage.Text = "The changes made will be available within the next few minutes.";
                }
                else if (delayExecuteTime.HasValue)
                {
                    var time = delayExecuteTime.Value.ToString("hh:mm tt");
                    var date = delayExecuteTime.Value.ToString("MM/dd/yyyy");
                    lblMessage.Text = $"The changes made will be available after {time} on {date}.";
                }
                pnlEditor.Visible = false;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/SystemManagement/Menu.aspx");
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {

        }

        private bool PublishConfigFile(Locations loc, Audit locAudit, Guid publishId, ConfigurationFileType configtype, DateTime? delayExecuteTime)
        {
            bool publishedConfig = false;
            try
            {
                Common.API.Configuration config = new Common.API.Configuration(configtype, loc);

                if (!string.IsNullOrEmpty(config.GetConfiguration())
                    && (_publishAll || config.GetConfigurationPublishStatus(loc.CompanyId, loc.LocationId, Convert.ToInt16(configtype))))
                {
                    if (config.CheckIntegrity())
                    {
                        System.Data.DataTable oldConfigDataTable = Common.API.Configuration.GetLatestPublishedConfiguration(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, configtype);
                        Common.API.Configuration.ConfigurationPublishResults published = config.Publish(locAudit, publishId, CurrentCompany, delayExecuteTime: delayExecuteTime);

                        switch (published)
                        {
                            case Common.API.Configuration.ConfigurationPublishResults.Success:
                                publishedConfig = true;
                                if (configtype == ConfigurationFileType.TMProfile && oldConfigDataTable != null && oldConfigDataTable.Rows.Count > 0 && !_restartTm)
                                {
                                    _restartTm = DetermineTmRestartMessageNeeded(oldConfigDataTable.Rows[0]["Configuration"].ToString(), config);
                                }
                                break;
                            case Common.API.Configuration.ConfigurationPublishResults.FailToPublish:
                                AddNotificationError(string.Format(Resources.ErrorMessages.SystemMan_Config_ErrorPublish, configtype.ToString()));
                                break;
                            case Common.API.Configuration.ConfigurationPublishResults.FailToBackup:
                                AddNotificationError(string.Format(Resources.ErrorMessages.SystemMan_Config_ErrorBackup, configtype.ToString()));
                                break;
                        }

                        string configId = config.GetConfigurationId();
                        // set the boolean values for the configuration records back to 0 (not waiting to publish)
                        config.ResetConfigurationPublishStatus(loc.CompanyId, configId);
                    }
                    else
                    {
                        AddNotificationError(string.Format(Resources.ErrorMessages.SystemMan_Config_Malformed, configtype.ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }

            return publishedConfig;
        }

        private bool DetermineTmRestartMessageNeeded(string oldConfig, Common.API.Configuration newConfig)
        {
            bool needsRestart = false;

            try
            {
                System.Xml.XmlDocument newConfigXml = newConfig.Get();
                System.Xml.XmlDocument oldConfigXml = new System.Xml.XmlDocument();
                oldConfigXml.LoadXml(oldConfig);

                //Check Payment Devices
                needsRestart = !DetermineXmlNodesAreSame("//payment-device", oldConfigXml, newConfigXml);

                //Check CC Processor
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//payment-processor", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//abanco", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//jet-pay", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//bam", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//authorize-net", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//cardconnectswipe", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//usaepay", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//mercurypay", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//nova", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//micros-9700-sim", oldConfigXml, newConfigXml);
                }

                //Check Loyalty
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//custom-settings", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//loyalty-interface", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//loyalty-interface-alt", oldConfigXml, newConfigXml);
                }

                //Check POS Interface
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//pos-interface", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//epicor", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//netpos", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//micros-simphony-v1", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//halo-v1", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//positouch", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//micros-9700", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//micros-3700", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//micros-3700-com", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//hotsauce", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//speedline", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//hsi", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//lms-interface", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//agilysys-lms", oldConfigXml, newConfigXml);
                }

                //Check Apex Lockers
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//locker-interface", oldConfigXml, newConfigXml);
                }
                if (!needsRestart)
                {
                    needsRestart = !DetermineXmlNodesAreSame("//apex", oldConfigXml, newConfigXml);
                }
            }
            catch (Exception e)
            {
                Log.Logger.Publish(e);
            }

            return needsRestart;
        }

        private bool DetermineXmlNodesAreSame(string nodeXPath, System.Xml.XmlDocument oldConfigXml, System.Xml.XmlDocument newConfigXml)
        {
            string newPaymentDeviceString = newConfigXml.SelectSingleNode(nodeXPath)?.OuterXml;
            string oldPaymentDeviceString = oldConfigXml.SelectSingleNode(nodeXPath)?.OuterXml;
            bool compareXml = false;
            if (newPaymentDeviceString != null && oldPaymentDeviceString != null)
            {
                compareXml = newPaymentDeviceString == oldPaymentDeviceString;
            }
            else if (newPaymentDeviceString == null && oldPaymentDeviceString == null)
            {
                compareXml = true;
            }

            return compareXml;
        }

        private void UpdateLocationData(object state)
        {
            string locationId = (string)state;
            // Didn't really want to put this in the UI, but it's the spot in the logic it needs to happen....update the Universal Dashboard data after publish
            Common.API.Universe.UniverseData.UpdateLocationData(locationId, true, true);
        }

        protected void rbPublishNow_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPublishNow.Checked)
            {
                EffectiveDateInput.Enabled = false;
                EffectiveDateInput.SelectedDate = null;
            }
        }

        protected void rbPublishLater_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPublishLater.Checked)
            {
                EffectiveDateInput.Enabled = true;
                txtEffectiveDateInput.Text = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
            }
        }
    }
}