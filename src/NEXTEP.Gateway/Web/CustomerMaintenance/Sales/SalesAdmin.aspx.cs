using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Enumerations;
using System.IO;
using Microsoft.Reporting.WebForms;
using NEXTEP.Gateway.Common.API;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Web.CustomerMaintenance.Sales
{
    public partial class SalesAdmin : BasePage
    {

        public override bool ShowLocationChange => false;
        public override bool ShowCompanyChange => false;

        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.CustomerMaintenance_LocationSales;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                lblInvoiceNotFound.Visible = false;
                invoiceControl.Visible = false;
                Common.API.Users.SetLastModule(User.Identity.Name, "SalesAdmin");
            }
            invoiceControl.SetSalesAdminMode();
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {

        }

        protected void lnkInvoiceSearch_Click(object sender, EventArgs e)
        {
            ShowTab(pnlInvoiceSearch);
        }

        protected void btnInvoiceSearch_Click(object sender, EventArgs e)
        {
            lblInvoiceNotFound.Visible = true;
            invoiceControl.Visible = false;

            try
            {
                Common.API.Location.LocationProjectInvoice invoice = Common.API.Location.LocationProjectInvoice.GetByNumber(txtInvoiceNum.Text);
                if (invoice != null)
                {
                    
                    invoiceControl.LoadInvioce(invoice);
                    invoiceControl.LocationProjectInvoiceId = invoice.LocationProjectInvoiceId;
                    ViewState["LocationProjectId"] = invoice.LocationProjectId;
                    lblInvoiceNotFound.Visible = false;
                    invoiceControl.Visible = true;
                }
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }

        protected void lnkReports_Click(object sender, EventArgs e)
        {
            ShowTab(pnlReports);
        }

        protected void btnRunOpenInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                //run the open invoice report directly. refactor this code if we ever add more reports. should be more generic 
                Common.API.Reports reportData = new NEXTEP.Gateway.Common.API.Reports(base.CompanyId, "Revenue Center Open Invoice Report");
                ReportSettings settings = new ReportSettings();
                settings.Report = reportData;

                settings.CompanyIdentifier = base.CurrentCompany.CompanyIdentifier;
                settings.ReportName = "RevenueCenterOpenInvoiceReport";
                settings.Format = "Text";

                // to send directly to browser
                byte[] reportRaw;
                if (settings.IsServerReport)
                {
                    ServerReport sr = new ServerReport();
                    reportRaw = GetReportData(sr, settings, ReportSettings.ReportRenderFormat.Excel);
                }
                else
                {
                    LocalReport lr = new LocalReport { ReportPath = settings.GetFullFilePath() };
                    reportRaw = GetReportData(lr, settings, ReportSettings.ReportRenderFormat.Excel);
                }
                NEXTEP.Gateway.Common.Utilities.HttpUtility.SendRawToClient(Response, "OpenProjectInvoiceReport.xls", "application/octet-stream", reportRaw);
                
                // to open as a popup
                //Session["ReportSettings"] = settings;
                //ScriptManager.RegisterClientScriptBlock((Control)sender, this.GetType(), "PrintChargeableAccountHistory", "<script>myWindow=window.open('" + Page.ResolveClientUrl("~/Web/Reporting/ViewReportPopup.aspx") + "','','width=1000px,height=700px,top=0,left=0');myWindow.focus();</script>", false);
            }
            catch (System.Threading.ThreadAbortException)
            { }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private static byte[] GetReportData(LocalReport report, ReportSettings settings, ReportSettings.ReportRenderFormat format)
        {
            byte[] reportData = ReportUtility.ProcessAndRenderReport(report, settings, format);
            return reportData;
        }

        private static byte[] GetReportData(ServerReport report, ReportSettings settings, ReportSettings.ReportRenderFormat format)
        {
            byte[] reportData = ReportUtility.ProcessAndRenderReport(report, settings, format);
            return reportData;

        }

        private void ShowTab(Panel panelToShow)
        {
            pnlInvoiceSearch.Visible = false;
            pnlReports.Visible = false;

            panelToShow.Visible = true;
        }
    }
}