using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Microsoft.Reporting.WebForms;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Utility.Compress;
using System.Xml;
using System.Reflection;
using System.Linq;
using System.IO;


namespace NEXTEP.Gateway.Web.Reporting
{


    // Note:
    // If you are going to add a new report or edit an existing one you must do all of the following:
    //    1. Add the report file to the propper subfolder (Deli\Food)
    //    2. Update the Reports tables as needed
    public partial class ViewReport : BasePage
    {
        public override bool AllowCompanyChange
        {
            get
            {
                return false;
            }
        }

        public override bool ShowLocationChange
        {
            get
            {
                return false;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                RunReport();

            }

            else
            {
                if (ViewState["exportfile"] != null)
                {
                    SendExportFileToClient();
                }
            }

            SetControlsForPageRights(Common.Enumerations.PermissionRights.Full);
        }


        private void HideExportOptions(string exportOption)
        {
            RenderingExtension extension = reportViewer.LocalReport.ListRenderingExtensions().ToList().Find(x => x.LocalizedName.Equals(exportOption, StringComparison.CurrentCultureIgnoreCase));

            if(reportViewer.ProcessingMode == ProcessingMode.Remote)
            {
                extension = reportViewer.ServerReport.ListRenderingExtensions().ToList().Find(x => x.LocalizedName.Equals(exportOption, StringComparison.CurrentCultureIgnoreCase));
            }

            if (extension != null)
            {
                System.Reflection.FieldInfo fieldInfo = extension.GetType().GetField("m_isVisible", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                fieldInfo.SetValue(extension, false);
            }

        }

        /// <summary>
        /// executes the current report or export
        /// </summary>
        private void RunReport()
        {
            bool reportPopulated = false;
            ReportSettings reportSettings = (ReportSettings)Session["ReportSettings"];
            if (reportSettings.Report.Formats == Common.API.Reports.ReportFormats.Export)
            {
                //export type report, just run it and download the file...
                reportPopulated = PopulateExport();
                pnlViewExport.Visible = reportPopulated;
                rptcontainer.Visible = false;
            }

            else if (reportSettings.Report.Formats == Common.API.Reports.ReportFormats.GenerateZip)
            {

                reportPopulated = PopulateZipExport();
                pnlViewExport.Visible = reportPopulated;
                rptcontainer.Visible = false;
            }
            else
            {
                // Check for transaction database.
                reportPopulated = PopulateReport();

                pnlViewExport.Visible = false;
                rptcontainer.Visible = reportPopulated;
            }

            if (!reportPopulated)
            {
                AddNotificationError("Report Not Populated!");
            }
        }

        private bool PopulateExport()
        {
            try
            {
                ReportSettings reportSettings = (ReportSettings)Session["ReportSettings"];
                string tempFilePath = Common.Process.TempFileCleanUp.GetProcess().CreateTempFileForSession(Session.SessionID, "export.tmp");
                string exportPath = Server.MapPath("~/Web/Reporting/Reports/Export");
                Common.API.ReportClasses.Export.ExportResults results = ReportUtility.ProcessExport(reportSettings, tempFilePath, exportPath);

                ViewState["exportfile"] = tempFilePath;
                ViewState["ContentType"] = results.ContentType;
                ViewState["FileName"] = results.FileName;

                //write out the script to do a post back...
                ScriptManager.RegisterStartupScript(this, this.GetType(), "downloadexport", "DownloadScript();", true);

                return true;
            }
            catch (Exception ex)
            {
                HandleException(ex);
                return false;
            }
        }

        private bool PopulateZipExport()
        {

            try
            {
                ReportSettings reportSettings = (ReportSettings)Session["ReportSettings"];
                // string tempZipFilePath = Common.Process.TempFileCleanUp.GetProcess().CreateTempFileForSession(Session.SessionID, "zipFiles.tmp\\");// + @"\tozip\";
                Common.API.ReportClasses.ZipExport.ZipResults results = ReportUtility.ProcessReportResults(reportSettings);
                // iterate through dataset and populate the list
                Dictionary<string, string> ListOfSAFiles = new Dictionary<string, string>();

                DataSet ds = results.DataResults;
                DataTable dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    string newFileName = dr["FileName"].ToString();
                    string newFileContent = dr["Content"].ToString();

                    // Only add the file if it isn't already added.
                    if (!ListOfSAFiles.ContainsKey(newFileName))
                    {
                        ListOfSAFiles.Add(newFileName, newFileContent);
                    }
                }
                string tempFilePath = Common.Process.TempFileCleanUp.GetProcess().CreateTempFileForSession(Session.SessionID, "zipFiles.tmp\\");
                string zipFileName = NEXTEP.Gateway.Common.API.ReportClasses.ZipExport.LocationFileDetails.GenerateZipFiles(ListOfSAFiles, tempFilePath, CurrentLocation.LocationIdentifier);
                ViewState["exportfile"] = zipFileName;
                ViewState["ContentType"] = results.ContentType;
                ViewState["FileName"] = results.FileName;
                //write out the script to do a post back...
                ScriptManager.RegisterStartupScript(this, this.GetType(), "downloadexport", "DownloadScript();", true);

                return true;
            }
            catch (Exception ex)
            {
                HandleException(ex);
                return false;
            }

        }



        private void SendExportFileToClient()
        {
            string file = ViewState["exportfile"].ToString();
            //stream the file back up to the client.
            Common.Utilities.HttpUtility.SendFileToClient(Response, ViewState["FileName"].ToString(),
            ViewState["ContentType"].ToString(), file);
        }

        private bool PopulateReport()
        {
            try
            {              

                reportViewer.Reset();
                string reportLocationName = GetReportName();
                //Increase the timeout period for the report for the cases where a multi revenue
                //report may take longer than 90 seconds to process the data
                ScriptManager.GetCurrent(this).AsyncPostBackTimeout = 900; //15 Minutes

                ReportSettings reportSettings = (ReportSettings)Session["ReportSettings"];                

                if (reportSettings.IsServerReport)
                {
                    reportViewer.ProcessingMode = ProcessingMode.Remote;                    

                    ServerReport serverReport = reportViewer.ServerReport;
                    reportViewer.ServerReport.DisplayName = reportLocationName;
                    ReportUtility.ProcessReport(serverReport, reportSettings);
              
                }
                else
                {
                    
                    reportViewer.ProcessingMode = ProcessingMode.Local;

                    // Set report viewer for local mode.
                    LocalReport localReport = reportViewer.LocalReport;
                    localReport.EnableHyperlinks = true;
                    localReport.Refresh();

                    // Process the report and then bind it.
                    reportViewer.LocalReport.DisplayName = reportLocationName;
                    ReportUtility.ProcessReport(localReport, reportSettings);
                    reportViewer.DataBind();

                }
                // Find viewer and initialize it.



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
            get { return Common.Enumerations.Permissions.None; }


        }

        protected override Common.Enumerations.Permissions[] AllPermissionForView
        {
            get
            {
                Common.Enumerations.Permissions[] allPermissions = new Common.Enumerations.Permissions[4];
                allPermissions[0] = Common.Enumerations.Permissions.Reporting_Access;
                allPermissions[1] = Common.Enumerations.Permissions.Reporting_ExportExcel;
                allPermissions[2] = Common.Enumerations.Permissions.Reporting_ExportPdf;
                allPermissions[3] = Common.Enumerations.Permissions.Reporting_ExportWord;

                return allPermissions;
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights customRights)
        {
            List<RenderingExtension> extensions = reportViewer.LocalReport.ListRenderingExtensions().ToList();

            if(reportViewer.ProcessingMode == ProcessingMode.Remote)
            {
                extensions = reportViewer.ServerReport.ListRenderingExtensions().ToList();
            }

            //Hide all non supported options
            List<string> est = new List<string>(); // List Of Hidden Options
            foreach (RenderingExtension extension in extensions)
            {
                if (extension.LocalizedName == "Excel" || extension.LocalizedName == "PDF" || extension.LocalizedName == "Word")
                {
                    //Do Nothing. 
                }
                else
                {
                    HideExportOptions(extension.LocalizedName);
                    est.Add(extension.LocalizedName);
                }
            }

            customRights = CurrentUser.GetRights(Common.Enumerations.Permissions.Reporting_ExportExcel);
            if (customRights == Common.Enumerations.PermissionRights.None)
            {
                HideExportOptions("Excel");
            }

            customRights = CurrentUser.GetRights(Common.Enumerations.Permissions.Reporting_ExportPdf);
            if (customRights == Common.Enumerations.PermissionRights.None)
            {
                HideExportOptions("PDF");
            }

            //customRights = CurrentUser.GetRights(Common.Enumerations.Permissions.Reporting_ExportWord);
            //if (customRights == Common.Enumerations.PermissionRights.None)
            //{
                HideExportOptions("Word");
            //}
        }

        protected void lnkDownLoad_Click(object sender, EventArgs e)
        {
            try
            {
                SendExportFileToClient();
            }
            catch (System.Threading.ThreadAbortException)
            {

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void reportViewer_ReportError(object sender, ReportErrorEventArgs e)
        {
            Logger.Publish(e.Exception);
        }
        protected string GetReportName()
        {
            return (Session["reportName"]?.ToString() + " " + Session["selectedValue"]?.ToString())?.Trim();
        }



    }
}
