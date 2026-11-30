using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Web.SystemManagement;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

namespace NEXTEP.Gateway.Web.mySystem
{
    public partial class Default : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Common.API.Users.SetLastModule(User.Identity.Name, "mySystem");
            SetCookies();
            BindLocationsToRevenueCenterMultiSelect();
            SetMenuAreaVisibilityFromPermissions();
        }

        private void SetMenuAreaVisibilityFromPermissions()
        {
            List<PermissionRights> permissionList = new List<PermissionRights>();
            permissionList.Add(PermissionRights.Full);
            NotificationMenuArea.Visible = CheckUserPermissionForControl(Permissions.MySystem_CustomerNotifications, permissionList);
            PrivacyPolicyMenuArea.Visible = CheckUserPermissionForControl(Permissions.MySystem_RevenueCenterPrivacyPolicy, permissionList) ||
                CheckUserPermissionForControl(Permissions.MySystem_CompanyPrivacyPolicy, permissionList);
            ExternalIdMenuArea.Visible = CheckUserPermissionForControl(Permissions.MySystem_ExternalIds, permissionList);
            RCPrivacyPolicySection.Visible = CheckUserPermissionForControl(Permissions.MySystem_RevenueCenterPrivacyPolicy, permissionList);
            CompanyPrivacyPolicySection.Visible = CheckUserPermissionForControl(Permissions.MySystem_CompanyPrivacyPolicy, permissionList);
            
            permissionList.Add(PermissionRights.ReadOnly);

            PrintJobMenuArea.Visible = CheckUserPermissionForControl(Permissions.MySystem_PrintJobs, permissionList);
            OMSOrderRoutingMenuArea.Visible = CheckUserPermissionForControl(Permissions.MySystem_OmsOrderRouting, permissionList);
            OSMOrderRoutingMenuArea.Visible = CheckUserPermissionForControl(Permissions.MySystem_OsmOrderRouting, permissionList);
            PosButtonLayoutMenuArea.Visible = CheckUserPermissionForControl(Permissions.MySystem_PosButtonLayout, permissionList);
            SystemTextEditorMenuArea.Visible = CheckUserPermissionForControl(Permissions.MySystem_SystemTextEditor, permissionList);
            TenderEditorMenuArea.Visible = CheckUserPermissionForControl(Permissions.MySystem_TenderEditor, permissionList);
            OrderTypeEditorMenuArea.Visible = CheckUserPermissionForControl(Permissions.MySystem_OrderTypeEditor, permissionList);
            TendersMenuArea.Visible = CheckUserPermissionForControl(Permissions.MySystem_Tenders, permissionList);
        }

        protected void Page_LoadComplete(object sender, EventArgs e)
        {
            DataSet ds = PrivacyPolicy.GetPrivacyPolicyDetails(CurrentLocation.LocationId);
            LoadPrivacyPolicyDetails(ds);
        }

        public override bool AllowCompanyChange
		{
			get
			{
				return true;
			}
		}

		public override bool AllowLocationChange
		{
			get
			{
				return true;
			}
		}

        private bool CheckUserPermissionForControl(Permissions permissionToCheck, List<PermissionRights> permissionRights)
        {
            bool hasPermission = false;
            if (CurrentUser.IsNEXTEPUser)
            {
                return true;
            }
            else
            {
                foreach (PermissionRights pr in permissionRights)
                {
                    if (CurrentUser.GetRights(permissionToCheck) == pr)
                        hasPermission = true;
                }
                return hasPermission;
            }
        }

        private void BindLocationsToRevenueCenterMultiSelect()
        {
            DataTable locs, resultTable;
            InitializeRevenueCenterMultiSelectDataSource(out locs, out resultTable);
            LoadDataIntoRevenueCenterMultiSelectDataSource(locs, resultTable);
        }

        private void LoadDataIntoRevenueCenterMultiSelectDataSource(DataTable locs, DataTable resultTable)
        {
            for (int i = 0; i < locs.Rows.Count; i++)
            {
                string locId = locs.Rows[i]["LocationId"].ToString();
                string locString = FormatLocation(Locations.GetLocation(locId));
                resultTable.Rows.Add(locId, locString);
            }
        }

        private void InitializeRevenueCenterMultiSelectDataSource(out DataTable locs, out DataTable resultTable)
        {
            locs = GetLocationsForPage(true);
            resultTable = new DataTable("Locs");
            resultTable.Columns.Add("LocationId", Type.GetType("System.String"));
            resultTable.Columns.Add("Name", Type.GetType("System.String"));
        }

        private string FormatLocation(Locations loc)
        {
            string name = loc.Name;
            string city = loc.City + ", " + loc.State;
            name = name + " (" + city + ")";
            return name;
        }

        public override void LocationChanged()
		{
			base.LocationChanged();
			SetCookies();
		}

		public override void CompanyChanged()
		{
			base.CompanyChanged();
			SetCookies();
            BindLocationsToRevenueCenterMultiSelect();
        }

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.MySystem_Access; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
			
		}

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            try
            {
                Guid publishId = Guid.NewGuid();
                bool didPublish = false;
                bool didTMPublish = false;
                foreach (string locationNumber in Common.API.Configuration.GetLocationsFromTM(CurrentCompany.CompanyId, CurrentLocation.LocationId))
                {
                    Locations _loc = Locations.GetLocation(CurrentCompany.CompanyId, locationNumber);

                    Audit locAudit = new Audit(CurrentCompany.CompanyId, Audit.AuditAction.Publish, "ConfigurationXml", new Guid(_loc.LocationId), "mySystem Publish");

                    Common.Utilities.LicensingUtility.SendLogToTM(_loc, $"mySystem Publish from mynextep started. Location: {_loc.LocationIdentifier},  User {base.CurrentUser.UserName}. mynextep time: {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
                    didPublish = PublishConfigFile(_loc, locAudit, publishId, ConfigurationFileType.SystemXml);
                    if (_loc.LocationId == CurrentLocation.LocationId)
                    {
                        didPublish = PublishConfigFile(_loc, locAudit, publishId, ConfigurationFileType.PrintJobs) || didPublish;
                        didPublish = PublishConfigFile(_loc, locAudit, publishId, ConfigurationFileType.KioskTextXML) || didPublish;
                        didPublish = PublishConfigFile(_loc, locAudit, publishId, ConfigurationFileType.POSPaymentButtons) || didPublish;
                        didTMPublish = PublishConfigFile(_loc, locAudit, publishId, ConfigurationFileType.TMProfile);
                    }

                    locAudit.Save();

                    System.Threading.ThreadPool.QueueUserWorkItem(UpdateLocationData, _loc.LocationId);
                }

                if (didTMPublish || didPublish)
                {
                    //let the TM know that publish is complete and to reload, this is not needed if the TM profile was published
                    Common.Utilities.LicensingUtility.SendCommand(CurrentLocation, "SYSTEMPUBLISHCOMPLETE", $"<SYSTEMPUBLISHCOMPLETE source='mySystem' locationid='{CurrentLocation.LocationIdentifier}' ts='{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}' tm='{didTMPublish.ToString().ToLower()}' user='{CurrentUser.UserName}' />", null);
                }


                Common.API.Configuration.CleanOldConfiguraitonBackups(CurrentCompany.CompanyId);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void UpdateLocationData(object state)
        {
            string locationId = (string)state;
            Common.API.Universe.UniverseData.UpdateLocationData(locationId, true, true);
        }

        private bool PublishConfigFile(Locations loc, Audit locAudit, Guid publishId, ConfigurationFileType configtype)
		{
            bool publishedConfig = false;

            try
            {
				Common.API.Configuration config = new NEXTEP.Gateway.Common.API.Configuration(configtype, loc);

				if (!string.IsNullOrEmpty(config.GetConfiguration()))
				{
					if (config.CheckIntegrity())
					{
                        System.Data.DataTable oldConfigDataTable = Common.API.Configuration.GetLatestPublishedConfiguration(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, configtype);

                        Common.API.Configuration.ConfigurationPublishResults published = config.Publish(locAudit, publishId, CurrentCompany);

                        switch (published)
                        {
                            case Common.API.Configuration.ConfigurationPublishResults.Success:
                                bool tmRestart = false;
                                if (oldConfigDataTable != null && oldConfigDataTable.Rows.Count > 0)
                                {
                                    tmRestart = DetermineTmRestartMessageNeeded(oldConfigDataTable.Rows[0]["Configuration"].ToString(), config);
                                }
                                if (tmRestart)
                                {
                                    AddNotificationMsg(Resources.NotificationMessages.SystemMan_PublishTitle, Resources.NotificationMessages.SystemMan_PublishMsgTmRestart);
                                }
                                else
                                {
                                    AddNotificationMsg(Resources.NotificationMessages.SystemMan_PublishTitle, Resources.NotificationMessages.SystemMan_PublishMsg);
                                }
								break;
							case Common.API.Configuration.ConfigurationPublishResults.FailToPublish:
								AddNotificationError(string.Format(Resources.ErrorMessages.SystemMan_Config_ErrorPublish, configtype.ToString()));
								break;
							case Common.API.Configuration.ConfigurationPublishResults.FailToBackup:
								AddNotificationError(string.Format(Resources.ErrorMessages.SystemMan_Config_ErrorBackup, configtype.ToString()));
								break;
						}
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

        private void LoadPrivacyPolicyDetails(DataSet ds)
        {
            try
            {
                lblRCFileName.Text = "No file has been uploaded.";
                btnRCView.Style.Add("display", "none");
                btnRCDelete.Style.Add("display", "none");
                lblCompanyFileName.Text = "No file has been uploaded.";
                btnCompanyView.Style.Add("display", "none");
                btnCompanyDelete.Style.Add("display", "none");


                //reset visuals
                lblCompanyFileName.Text = "";
                CoPrivacyInputUrl.Text = "";
                lblRCFileName.Text = "";
                RcPrivacyInputUrl.Text = "";

                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables["Table"].Rows)
                    {
                        string urlOrPdf = dr["FileOrUrl"].ToString().ToLower();
                        
                        if (dr["PolicyType"].ToString() == "2")
                        {
                            CoPdf.Checked = urlOrPdf == "pdf";
                            CoUrl.Checked = urlOrPdf == "url";
                            // set company data
                            if (urlOrPdf == "pdf")
                            {
                                lblCompanyFileName.Text = dr["PrivacyPolicyFilename"].ToString();
                                btnCompanyView.Style.Remove("display");
                                btnCompanyDelete.Style.Remove("display");
                                CoPrivacyPdfUpload.Style.Remove("display");
                                CoPrivacyUrl.Style.Add("display", "none");
                            }
                            else if(urlOrPdf == "url") 
                            {
                                CoPrivacyInputUrl.Text = dr["Url"].ToString();
                                CoPrivacyUrl.Style.Remove("display");
                                CoPrivacyPdfUpload.Style.Add("display", "none");
                            }
                        }
                        else if (dr["PolicyType"].ToString() == "3")
                        {
                            RcPdf.Checked = urlOrPdf == "pdf";
                            RcUrl.Checked = urlOrPdf == "url";
                            // set revenue center data                            
                            if (urlOrPdf == "pdf")
                            {
                                lblRCFileName.Text = dr["PrivacyPolicyFilename"].ToString();
                                btnRCView.Style.Remove("display");
                                btnRCDelete.Style.Remove("display");
                                RcPrivacyPdfUpload.Style.Remove("display");
                                RcPrivacyUrl.Style.Add("display", "none");
                            }
                            else if (urlOrPdf == "url")
                            {
                                RcPrivacyInputUrl.Text = dr["Url"].ToString();
                                RcPrivacyUrl.Style.Remove("display");
                                RcPrivacyPdfUpload.Style.Add("display", "none");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }
        
        public void SetCookies()
		{
			Response.Cookies["mysystem_customerid"].Value = CurrentCompany.CompanyId;
			Response.Cookies["mysystem_customer"].Value = CurrentCompany.CompanyIdentifier;
			Response.Cookies["mysystem_locationid"].Value = CurrentLocation.LocationId;
			Response.Cookies["mysystem_location"].Value = CurrentLocation.LocationIdentifier;

			//set database type
			if (Modules.GetDataBaseType(CurrentCompany.CompanyId) == Modules.DataBaseType.Kiosk)
			{
				Response.Cookies.Add(new HttpCookie("mysystem_DBType", "Foundation"));
			}
			else
			{
				Response.Cookies.Add(new HttpCookie("mysystem_DBType", "Deli"));
			}
		}

        /// <summary>
        /// If the user clicks the link to go to the Payment Button Layout screen,
        /// redirect them to that screen.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void PageLayoutLink_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/SystemManagement/Shared/PaymentButton/PaymentButtonLayout.aspx");
        }

        private bool DetermineTmRestartMessageNeeded(string oldConfig, Common.API.Configuration newConfig)
        {
            bool needsRestart = false;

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

            return needsRestart;
        }

        private bool DetermineXmlNodesAreSame(string nodeXPath, System.Xml.XmlDocument oldConfigXml, System.Xml.XmlDocument newConfigXml)
        {
            string newPaymentDeviceString = newConfigXml.SelectSingleNode(nodeXPath)?.OuterXml;
            string oldPaymentDeviceString = oldConfigXml.SelectSingleNode(nodeXPath)?.OuterXml;
            return newPaymentDeviceString == oldPaymentDeviceString;
        }
	}
}