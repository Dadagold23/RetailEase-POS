using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;
using NEXTEP.Common.Transactions;
using NEXTEP.Common.Transactions.Types;
using System.Xml;

namespace NEXTEP.Gateway.Web.LocationMaintenance
{
    public partial class DrawerManagement : BasePage
    {
        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get
            {
                //this doesn't matter because AllPermissionForView is being returned
                return Common.Enumerations.Permissions.LocationMaintenance_DrawerManagement_Access;
            }
        }

        public override bool AllowLocationChange
        {
            get
            {
                return true;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            DateTime dtNow = DateTime.Now;

            if (!IsPostBack)
            {
                rdpDay.SelectedDate = dtNow;
                rdpDay.MaxDate = dtNow;

                LoadDrawerAssignments(dtNow);
                UpdateNextButton(dtNow);
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            // These are going to be managed in the actual repeater ItemBound event since the buttons get created with the repeater.
        }

        protected void btnPreviousDay_Click(object sender, EventArgs e)
        {
            DateTime dt = rdpDay.SelectedDate.Value;

            if (dt != null)
            {
                UpdateDateLabel(dt.AddDays(-1));
            }
        }

        protected void btnNextDay_Click(object sender, EventArgs e)
        {
            DateTime dt = rdpDay.SelectedDate.Value;

            if (dt != null)
            {
                UpdateDateLabel(dt.AddDays(1));
            }
        }
        protected void rptDrawerReport_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Footer)
            {
                Label lblNoRecords = (Label)e.Item.FindControl("lblDrawerReportNoRecords");

                if (rptDrawerAssignments.Items.Count > 0)
                {
                    lblNoRecords.Visible = false;
                }
                else
                {
                    lblNoRecords.Visible = true;
                }
            }
        }

        protected void rptDrawerAssignments_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            DateTime dt = rdpDay.SelectedDate.Value;
            DateTime dtMin = DateTime.Now.AddDays(-29);

            Common.Enumerations.PermissionRights prUserRights = CurrentUser.GetRights(Common.Enumerations.Permissions.LocationMaintenance_DrawerManagement_Access);

            Common.API.Users user = Common.API.Users.GetCurrentLoggedInUser();

            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DrawerAssignmentStatus das = e.Item.DataItem as DrawerAssignmentStatus;

                Button btnBalanaced = (Button)e.Item.FindControl("btnBalanaced");
                Button btnGenerateReport = (Button)e.Item.FindControl("btnGenerateReport");
                Label lblBalanced = (Label)e.Item.FindControl("lblBalanced");
                Label lblWaitBalanced = (Label)e.Item.FindControl("lblWaitBalanced");

                if (btnBalanaced != null && das != null)
                {
                    lblBalanced.Visible = false;

                    btnBalanaced.Visible = false;
                    btnBalanaced.CommandArgument = string.Format("{0}|{1}", das.AssignmentId, das.Device);

                    btnBalanaced.Enabled = (prUserRights == Common.Enumerations.PermissionRights.Full);

                    btnGenerateReport.Visible = false;
                    btnGenerateReport.Enabled = (prUserRights == Common.Enumerations.PermissionRights.Full);

                    lblWaitBalanced.Visible = false;

                    if (CurrentUser.GetRights(Common.Enumerations.Permissions.LocationMaintenance_DrawerManagement_Access) != Common.Enumerations.PermissionRights.Full)
                    {
                        return;
                    }

                    if (das.IsBalanced == true
                        && das.Action != NEXTEP.Common.Enumerations.DrawerAssignmentTypes.DrawerActions.BalanceInProgress)
                    {
                        if (dt != null && dt > dtMin)
                        {
                            btnGenerateReport.Visible = true;
                        }
                        else
                        {
                            lblBalanced.Visible = true;
                        }
                    }
                    else
                    {
                        if (das.Action == NEXTEP.Common.Enumerations.DrawerAssignmentTypes.DrawerActions.Remove
                            && !das.IsBalanceInProgress)
                        {
                            btnBalanaced.Visible = true;
                        }
                        else if (das.Action == NEXTEP.Common.Enumerations.DrawerAssignmentTypes.DrawerActions.Remove
                            && das.IsBalanceInProgress)
                        {
                            lblWaitBalanced.Visible = true;
                        }
                    }
                }
            }
            else if (e.Item.ItemType == ListItemType.Footer)
            {
                Label lblNoRecords = (Label)e.Item.FindControl("lblNoRecords");

                if (rptDrawerAssignments.Items.Count > 0)
                {
                    lblNoRecords.Visible = false;
                }
                else
                {
                    lblNoRecords.Visible = true;
                }
            }
        }

        protected void rdpDay_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            DateTime dtNew = e.NewDate.Value;

            UpdateDateLabel(dtNew);
        }

        protected void btnBalanaced_Click(Object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (CurrentUser.GetRights(Common.Enumerations.Permissions.LocationMaintenance_DrawerManagement_Access) != Common.Enumerations.PermissionRights.Full)
            {
                return;
            }

            if ( btn != null)
            {
                switch (btn.CommandName )
                {
                    case "Balance":
                    {
                        string sDeviceId = "";
                        string sAssignmentId = "";

                        string[] sCommandArgument = btn.CommandArgument.Split('|');

                        sDeviceId = sCommandArgument[1];
                        sAssignmentId = sCommandArgument[0];

                        hdfDeviceId.Value = sDeviceId;
                        hdfAssignmentId.Value = sAssignmentId;

                        pnlBalanaceDrawer.Visible = true;
                        pnlDrawerTipAmount.Visible = IsTipEnabled(sDeviceId);
                        break;
                    }
                    case "GenerateReport":
                    {
                        DisplayReport(btn.CommandArgument);
                        break;
                    }
                }
            }
        }

        protected void btnBalanceDrawer_Click(Object sender, EventArgs e)
        {
            bool bIsTipsEnabled = IsTipEnabled(hdfDeviceId.Value);

            double dAmount = 0.0;
            double dTipAmount = 0.0;

            string sAssignmentId = hdfAssignmentId.Value;
            string sAmount = txtAmount.Text;
            string sTipAmount = bIsTipsEnabled ? txtTipAmount.Text : "";

            DateTime dt = rdpDay.SelectedDate.Value;
            DateTime dtEndDate = DateTime.Now;
            DateTime dtStartDate = DateTime.Now;

            if (!string.IsNullOrEmpty(sAssignmentId)
                    && !string.IsNullOrEmpty(sAmount)
                    && dt != null )
            {
                dtStartDate = dt.Date;
                dtEndDate = dt.Date.AddDays(1).AddTicks(-1);

                if (bIsTipsEnabled
                    && !string.IsNullOrEmpty(sTipAmount))
                {
                    double.TryParse(sTipAmount, out dTipAmount);
                }

                double.TryParse(sAmount, out dAmount);

                double.TryParse(sAmount, out dAmount);

                if ( dAmount != 0.0)
                {
                    // Need to go ahead and update the database and let it know that it has been balanced
                    DrawerMaintenance.ProcessDrawerBalance(CurrentLocation.CompanyIdentifier, CurrentLocation.LocationId, sAssignmentId, CurrentUser.UserId, dAmount, dTipAmount);

                    SendDrawerBalanceCommand(sAssignmentId, dAmount, dTipAmount);

                    LoadDrawerAssignments(dt);
                }
            }
        }

        private void UpdateDateLabel(DateTime dt)
        {
            if (dt != null)
            {
                rdpDay.SelectedDate = dt;

                LoadDrawerAssignments(dt);
                UpdateNextButton(dt);
            }
        }

        private void LoadDrawerAssignments(DateTime dt)
        {
            DateTime dtStartDate = dt.Date;
            DateTime dtEndDate = dt.Date.AddDays(1).AddTicks(-1);
            List<DrawerAssignmentStatus> lstAssignments = DrawerMaintenance.GetDrawerAssignments(CurrentLocation.CompanyIdentifier, CurrentLocation.LocationId, dtStartDate, dtEndDate);

            rptDrawerAssignments.DataSource = lstAssignments;
            rptDrawerAssignments.DataBind();

            hdfDeviceId.Value = "";
            hdfAssignmentId.Value = "";

            txtAmount.Text = "";
            txtTipAmount.Text = "";

            pnlDrawerReport.Visible = false;
            pnlBalanaceDrawer.Visible = false;
            pnlBalanaceDrawer.Visible = false;
        }

        private void LoadDrawerTenders(string sDrawerAssignmentId)
        {
            if (!string.IsNullOrEmpty(sDrawerAssignmentId))
            {
                DrawerMaintenance.GetDrawerAssignmentTenders(sDrawerAssignmentId);
            }
        }

        private void UpdateNextButton(DateTime dt)
        {
            btnNextDay.Enabled = true;

            if (dt.Date >= DateTime.Now.Date)
            {
                btnNextDay.Enabled = false;
            }
        }

        private void DisplayReport(string sAssignmentId)
        {
            List<CashierSummary> lstCashierSummary = new List<CashierSummary>();

            DateTime dt = rdpDay.SelectedDate.Value;
            DateTime dtEndDate;
            DateTime dtStartDate;

            if (dt != null)
            {
                dtStartDate = dt.Date;
                dtEndDate = dt.Date.AddDays(1).AddTicks(-1);

                // Need to run the report and display it to the user.
                lstCashierSummary = DrawerMaintenance.RunDailyReportByCashierAsXML(CurrentLocation.CompanyIdentifier, CurrentLocation.LocationIdentifier, new Guid(sAssignmentId), dtStartDate, dtEndDate, false);

                rptDrawerReport.DataSource = lstCashierSummary;
                rptDrawerReport.DataBind();

                pnlDrawerReport.Visible = true;
            }
        }

        private void SendDrawerBalanceCommand(string sAssignmentId, double dAmount, double dTipAmount)
        {
            // Need to send the command to the TM and let it know that this drawer has been balanced.

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb);
            writer.WriteStartElement("DRAWERREMOTEBALANCED");
            writer.WriteAttributeString("companyid", CurrentLocation.CompanyIdentifier);
            writer.WriteAttributeString("managerid", CurrentUser.UserId);
            writer.WriteAttributeString("locationid", CurrentLocation.LocationIdentifier);
            writer.WriteAttributeString("assignmentid", sAssignmentId);
            writer.WriteAttributeString("amount", dAmount.ToString());
            writer.WriteAttributeString("tipamount", dTipAmount.ToString());
            writer.WriteEndElement();
            writer.Close();

            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
            doc.LoadXml(sb.ToString());

            NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, doc.DocumentElement);
        }

        private bool IsTipEnabled(string sDeviceId)
        {
            bool bIsTipEnabled = false;

            string sSettings = "";
            string sPaymentProfile = GetPaymentProfileName(sDeviceId.ToLower());

            XmlDocument xDoc = new XmlDocument();

            xDoc.LoadXml(NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.GetPaymentProfile());

            NEXTEP.Gateway.Common.API.Configuration c = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, CurrentLocation);

            sSettings = c.GetConfiguration();

            if (!string.IsNullOrWhiteSpace(sSettings))
            {
                xDoc.LoadXml(sSettings);

                XmlElement paymentProfileXml = (XmlElement)xDoc.DocumentElement.SelectSingleNode($"./FILE[@name='payment-profiles.xml']/PAYMENTPROFILES/PAYMENTPROFILE[@name='{ sPaymentProfile }']");

                if (paymentProfileXml != null
                    && paymentProfileXml.Attributes["posacceptingtips"] != null
                    && !string.IsNullOrEmpty(paymentProfileXml.Attributes["posacceptingtips"].Value))
                {
                    Boolean.TryParse(paymentProfileXml.Attributes["posacceptingtips"].Value, out bIsTipEnabled);
                }
            }

            return bIsTipEnabled;
        }

        private string GetPaymentProfileName(string sDeviceId)
        {
            string sPaymentProfile = "";

            XmlDocument kioskDoc;
            Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DeviceXml, CurrentLocation);

            kioskDoc = config.Get();

            if (kioskDoc.ChildNodes.Count == 0)
            {
                //try to pull from licensing if failed to get from config settings.
                string oldKioskXml = NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.GetMediaFile(string.Empty, "kiosk.xml", true);

                if (oldKioskXml.Length > 0)
                {
                    kioskDoc = new XmlDocument();
                    kioskDoc.LoadXml(oldKioskXml);
                }
            }


            if (kioskDoc.ChildNodes.Count > 0)
            {
                XmlNodeList kioskList = kioskDoc.DocumentElement.SelectNodes("kiosk");

                for (int i = 0; i < kioskList.Count; i++)
                {
                    XmlNode kioskItem = kioskList.Item(i);

                    if (kioskItem.Attributes["pcid"] != null 
                        && kioskItem.Attributes["pcid"].Value != null
                        && kioskItem.Attributes["pcid"].Value.ToLower() == sDeviceId)
                    {
                        if (kioskItem.Attributes["payment-profile"] != null
                            && kioskItem.Attributes["payment-profile"].Value != null)
                        {
                            sPaymentProfile = kioskItem.Attributes["payment-profile"].Value;
                        }

                        break;
                    }
                }
            }

            return sPaymentProfile;
        }

    }
}