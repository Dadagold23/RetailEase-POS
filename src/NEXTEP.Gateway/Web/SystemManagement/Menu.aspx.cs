using System;
using System.Web.UI;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Web.SystemManagement
{
    public partial class Menu : BasePage
    {
        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

        public bool PublishAllSystemSettings
        {
            get
            {
                if (ViewState["PublishAllSystemSettings"] == null)
                {
                    ViewState["PublishAllSystemSettings"] = false;
                }
                return (bool)ViewState["PublishAllSystemSettings"];
            }
            set
            {
                ViewState["PublishAllSystemSettings"] = value;
            }
        }

        public override void LocationChanged()
        {
            CheckForPublishingItems();

            CheckReadyToPublish();
        }

        public override void CompanyChanged()
        {
            CheckForPublishingItems();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Set the current breadcrumb to the current company.
            if (!IsPostBack)
            {
                // Activate the appropriate panel based on the db type of the current company.
                switch (Modules.GetDataBaseTypeByCompanyIdentifier(base.CurrentCompany.CompanyIdentifier))
                {
                    case Modules.DataBaseType.Deli:
                        pnlSelforderMenuSettings.Visible = false;
                        pnlDeliMenuSettings.Visible = true;
                        break;
                    case Modules.DataBaseType.Kiosk:
                        pnlSelforderMenuSettings.Visible = true;
                        pnlDeliMenuSettings.Visible = false;
                        break;
                    default:
                        // Hide both panels.
                        pnlSelforderMenuSettings.Visible = false;
                        pnlDeliMenuSettings.Visible = false;
                        break;
                }

                CheckReadyToPublish();
            }

            CheckForPublishingItems();
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "startup",
                @"<script language='javascript'>
                window.onload = function(){
                    document.cookie = 'yPos=!~0~!';
                }
                </script>");
        }

        private enum SystemMaintenanceArea
        {
            Users = 0,
            // What was this for? (?!)
            //SystemSettings = 1
            AdvanceOrdering,
            General,
            GeneralDeli,
            Language,
            OnlineOrdering,
            OrderGovernor,
            OrderManagement,
            Receipt,
            ReceiptDeli,
            SalesTax,
            StoreInfo,
            Tenders,
            UserInterface,
            PrintJobs,
            OMSJobs,
            OSMJobs,
            KioskTextEditor,
            SystemSettings,
            CopyConfigs,
            DailyPassword,
            Audit,
            PaymentButtonLayout, // for the POS system
            TenderEditor,
            SystemSettingsMulti,// System Settings - one change for multiple locations
            OrderTypeEditor
        }

        private void Navigate(SystemMaintenanceArea area)
        {
            switch (area)
            {
                case SystemMaintenanceArea.PrintJobs:
                    Response.Redirect("~/Web/SystemManagement/Shared/PrintJobs.aspx");
                    break;
                case SystemMaintenanceArea.OMSJobs:
                    Response.Redirect("~/Web/SystemManagement/Shared/OmsJobs.aspx?destination=OMS");
                    break;
                case SystemMaintenanceArea.OSMJobs:
                    Response.Redirect("~/Web/SystemManagement/Shared/OmsJobs.aspx?destination=OSM");
                    break;
                case SystemMaintenanceArea.KioskTextEditor:
                    Response.Redirect("~/Web/SystemManagement/Shared/KioskTextEditor.aspx");
                    break;
                case SystemMaintenanceArea.PaymentButtonLayout:
                    Response.Redirect("~/Web/SystemManagement/Shared/PaymentButton/PaymentButtonLayout.aspx");
                    break;
                case SystemMaintenanceArea.TenderEditor:
                    Response.Redirect("~/Web/SystemManagement/Shared/TenderEditor.aspx");
                    break;
                case SystemMaintenanceArea.OrderTypeEditor:
                    Response.Redirect("~/Web/SystemManagement/Shared/OrderTypeEditor.aspx");
                    break;
                case SystemMaintenanceArea.SystemSettings:
                    Response.Redirect("~/Web/SystemManagement/SystemSettings.aspx");
                    break;
                case SystemMaintenanceArea.SystemSettingsMulti:
                    Response.Redirect("~/Web/SystemManagement/SystemSettingsMulti.aspx");
                    break;
                case SystemMaintenanceArea.CopyConfigs:
                    Response.Redirect("~/Web/SystemManagement/Shared/CopyConfiguration.aspx");
                    break;
                case SystemMaintenanceArea.DailyPassword:
                    Response.Redirect("~/Web/SystemManagement/Shared/DailyPassword.aspx");
                    break;
                case SystemMaintenanceArea.Audit:
                    Response.Redirect("~/Web/CustomerMaintenance/Audit.aspx?tableKey=" + CurrentLocation.LocationId + "&tableName=ConfigurationXml&pageTitle=Audit%20History");
                    break;
            }
        }

        protected void NSM_Click(object sender, EventArgs e)
        {
            Navigate(SystemMaintenanceArea.SystemSettings);
        }

        protected void SSmulti_Click(object sender, EventArgs e)
        {
            Navigate(SystemMaintenanceArea.SystemSettingsMulti);
        }

        protected void PrintJobs_Click(object sender, EventArgs e)
        {
            Navigate(SystemMaintenanceArea.PrintJobs);
        }

        protected void OMSJobs_Click(object sender, EventArgs e)
        {
            Navigate(SystemMaintenanceArea.OMSJobs);
        }

        protected void OSMJobs_Click(object sender, EventArgs e)
        {
            Navigate(SystemMaintenanceArea.OSMJobs);
        }

        protected void KioskTextEditor_Click(object sender, EventArgs e)
        {
            Navigate(SystemMaintenanceArea.KioskTextEditor);
        }

        protected void CopyConfig_Click(object sender, EventArgs e)
        {
            Navigate(SystemMaintenanceArea.CopyConfigs);
        }
        protected void DailyPassword_Click(object sender, EventArgs e)
        {
            Navigate(SystemMaintenanceArea.DailyPassword);
        }

        protected void Audit_Click(object sender, EventArgs e)
        {
            Navigate(SystemMaintenanceArea.Audit);
        }

        protected void ButtonLayout_Click(object sender, EventArgs e)
        {
            // Change payment button layout and colors for the POS payment screen.
            Navigate(SystemMaintenanceArea.PaymentButtonLayout);
        }

        protected void TenderEditor_Click(object sender, EventArgs e)
        {
            // Edit button text for all payment types.
            Navigate(SystemMaintenanceArea.TenderEditor);
        }
        protected void OrderTypeEditor_Click(object sender, EventArgs e)
        {
            // Edit button text for all payment types.
            // Trying to merge
            Navigate(SystemMaintenanceArea.OrderTypeEditor);
        }

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    return;
                }
                Response.Redirect("~/Web/SystemManagement/Publish.aspx?publishAll=" + PublishAllSystemSettings);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void CheckReadyToPublish()
        {
            if (Common.API.Configuration.ConfigurationFilesReadyToPublish(CurrentLocation.LocationId) == true)
            {
                btnPublish.OnClientClick = "return confirm('Publish updated files?');";
                PublishAllSystemSettings = false;
            }
            else
            {
                btnPublish.OnClientClick = "return confirm('All configuration files will be published. Continue?');";
                PublishAllSystemSettings = true;
            }
            base.MasterPage.ShowPendingChanges("SYSTEM");
        }

        private void CheckForPublishingItems()
        {
            SystemPublishLog systemPublishLog = SystemPublishLog.GetSystemManagementPublishLogByLocationId(CurrentCompany.CompanyId, new Guid(CurrentLocation.LocationId));

            if (systemPublishLog != null && !systemPublishLog.IsPublishComplete)
            {
                string message = "The changes have been published. It may take a minute for the changes to be pulled down by the local server. Please restart your TM due to changes in one of the following: Payment Devices, CC Processors, Loyalty, POS Interface, or Apex Lockers.";
                string title = "Publish Complete";
                if (systemPublishLog!= null && systemPublishLog.SchedulePublishDate.HasValue)
                {
                    btnPublish.Enabled = false;
                    var time = systemPublishLog.SchedulePublishDate.Value.ToString("hh:mm tt");
                    var date = systemPublishLog.SchedulePublishDate.Value.ToString("MM/dd/yyyy");
                    message = $"There are system setting updates scheduled by {systemPublishLog.CreatedUser} to be available after {time} on {date}.";
                    title = "Publish Pending";
                }

                AddNotificationMsg(title, message);

                MasterPage.MasterScriptManager.Services.Add(new ServiceReference("~/WebServices/PublishStatus.asmx"));
                string args = string.Concat("{", string.Format("location: '{0}', cat: {1}, type: {2}, isWaiting: true", "LaborManagement/Positions", (int)PublishItemCategory.CongifurationData, (int)PublishItemType.NullType), "}");
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SystemManagement_CheckForPublishComplete", "CheckForPublishItemIsWaiting(" + args + ");", true);
            }
            else
            {
                btnPublish.Enabled = true;
            }

            base.MasterPage.LoadMenu();
        }

        #region BasePage methods implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.SystemManagement_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            if (CurrentUser.GetRights(Permissions.SysMgt_Management_Access) == PermissionRights.Full)
            {
                DivMgt.Visible = true;
            }
            else
            {
                DivMgt.Visible = false;
            }
        }

        #endregion 
    }
}
