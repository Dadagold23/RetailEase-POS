using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Microsoft.Reporting.WebForms;
using NEXTEP.Gateway.Common.API;
using System.Xml;
using System.Reflection;

namespace NEXTEP.Gateway.Web.Reporting
{
    public partial class ViewReportPopup : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                RunReport();
            }
        }

        /// <summary>
        /// executes the current report or export
        /// </summary>
        private void RunReport()
        {
            bool reportPopulated = false;
            ReportSettings reportSettings = (ReportSettings)Session["ReportSettings"];
            
                // Check for transaction database.
                reportPopulated = PopulateReport();

                panMain.Visible = reportPopulated;
            
        }

        private bool PopulateReport()
        {
            try
            {
                // Find viewer and initialize it.
                ReportViewer.Reset();

                ReportSettings reportSettings = (ReportSettings)Session["ReportSettings"];

                if (reportSettings.IsServerReport)
                {
                    ReportViewer.ProcessingMode = ProcessingMode.Remote;

                    ServerReport serverReport = ReportViewer.ServerReport;

                    ReportUtility.ProcessReport(serverReport, reportSettings);

                }
                else
                {

                    ReportViewer.ProcessingMode = ProcessingMode.Local;

                    // Set report viewer for local mode.
                    LocalReport localReport = ReportViewer.LocalReport;
                    localReport.EnableExternalImages = true;
                    localReport.EnableHyperlinks = true;
                    localReport.Refresh();

                    // Process the report and then bind it.
                    ReportUtility.ProcessReport(localReport, reportSettings);
                    ReportViewer.DataBind();

                }

                return true;
            }
            catch (Exception ex)
            {
                HandleException(ex);
                return false;
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Reporting_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }
    }
}