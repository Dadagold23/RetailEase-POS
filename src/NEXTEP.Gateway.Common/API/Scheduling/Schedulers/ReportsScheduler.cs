using Microsoft.Reporting.WebForms;
using NEXTEP.Common.Cryptography;
using NEXTEP.Gateway.Common.API.Scheduling.Jobs;
using NEXTEP.Log;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.Scheduling.Schedulers
{

    public class ReportsScheduler : Scheduler
    {
        #region Constants
        private const string INLINE_SUBJECT = "{0} - {1} to {2}";

        private const string SUBJECT = "mynextep.net reports for {0}";
        private const string REPORT_LIST = " <tr><td>{1}</td><td>{0}</td><td></td></tr>";
        private const string EMAILBODY = @"<table style='font-family:Trebuchet MS'>
	<tr>
		<td colspan='3' style='padding-bottom:20px;font-weight:bold'>The following scheduled reports are attached:</td>

	</tr>    
<tr style='padding-bottom:5px;font-weight:bold'><td >Report Type</td><td>Scheduled Name</td></tr>
   {0}   

	<tr><td colspan='3'  style='padding-top:20px;font-weight:bold'>To edit your scheduled reports, log in to <a href='http://www.mynextep.net'>mynextep.net</a> and click on reporting.</td>
</table>



";
        private const string EXPORT_ERROR_OUT = " _ERROR_OUT_";


        private const int TWENTY_FOUR_HOURS_IN_MILLISECONDS = 24 * 60 * 60 * 1000;

        #endregion

        public ReportsScheduler(DataRow dr) : base(dr)
        {
        }
		/// <summary>
		/// This is a simple override so the user can
		/// re-run one or more scheduled reports.
		/// </summary>
		/// <param name="jobsToRun"></param>
		public void ForceProcessJobs(List<Jobs.ScheduleJob> jobsToRun)
		{
			ExecuteJobs(jobsToRun);
		}
        protected override void ExecuteJobs(List<Jobs.ScheduleJob> jobsToRun)
       { 
            int parallelThreads = Properties.Settings.Default.ParallelReportsThreadCount;
            List<ScheduledReportJob> jobList = new List<ScheduledReportJob>();
            foreach(ScheduledReportJob job in jobsToRun) { jobList.Add(job); } // have to convert each ScheduleJob to a ScheduledReportJob before parallel foreach
                                                                          //for reporting, the job itself doesn't do anything... all the work is done in the scheduler (here)
                                                                          // this was done to make it easier to port over all of the existing report schedule code.


            //get time metrics for logging
            DateTime ParallelStart = DateTime.Now;

            try
            {
                Logger.Publish(LogLevel.Informational, "ReportSchedule - Starting to Process Reports");
                Parallel.ForEach(jobList, 
                    new ParallelOptions { MaxDegreeOfParallelism = parallelThreads },
                    scheduledReport =>
                {
                    Reports.ScheduledReportDeliveryMethod deliveryMethod = Reports.ScheduledReportDeliveryMethod.None;
                    string inlineBody = Utilities.EmailTemplateManager.GetTemplate(Utilities.EmailTemplate.InlineReport);
                    LocalReport lr = null;
                    ServerReport sr = null;
                    StringBuilder emailMessage = new StringBuilder();
                    MemoryStream stream = null;
                    List<Attachment> reportAttachments = new List<Attachment>(1);
                    string userId = string.Empty;
                    string emails = string.Empty;
                    ReportSettings settings = null;
                    int count = 0;
                    ScheduleJobResult result = new ScheduleJobResult(scheduledReport.ScheduleJobId, scheduledReport.ScheduleJobResultId);
                    result.Result = ResultType.Success;
                    count++;
                    try
                    {

                        string ext = ".pdf";
                        switch ((ReportSettings.ReportRenderFormat)scheduledReport.Format)
                        {
                            case ReportSettings.ReportRenderFormat.Excel:
                                ext = ".xls";
                                break;
                            case ReportSettings.ReportRenderFormat.Word:
                                ext = ".doc";
                                break;
                        }

                        string userName = scheduledReport.UserName;

                        settings = new ReportSettings(null);
                        settings.FromXml(scheduledReport.Settings);
                        settings.UserId = scheduledReport.UserId;
                        settings.UserName = scheduledReport.UserName;
                        settings.ForScheduler = true;

                        Logger.Publish(LogLevel.Informational, string.Format("ReportSchedule - Begin Processing Report {4}: Email: {0}, Name: {1}, Report: {2}, Location: {3}", (scheduledReport.Emails ?? string.Empty), (scheduledReport.Name ?? string.Empty), (scheduledReport.ReportName ?? string.Empty), (settings.Location ?? string.Empty), count));
                        if (!settings.ForceDateTime)
                        {
                            SetAndCheckDate(settings, scheduledReport);
                        }

                        if (scheduledReport.DeliveryMethod == Reports.ScheduledReportDeliveryMethod.Email)
                        {
                            ProcessEmailScheduledReport(scheduledReport, userId, emails, reportAttachments, emailMessage, stream, settings, inlineBody, lr, sr, result, ext);
                        }
                        else if (scheduledReport.DeliveryMethod == Reports.ScheduledReportDeliveryMethod.Ftp)
                        {
                            ProcessFtpScheduledReports(scheduledReport, settings, stream, result, deliveryMethod, emailMessage, ext);
                        }
                        else if (scheduledReport.DeliveryMethod == Reports.ScheduledReportDeliveryMethod.Sftp)
                        {
                            ProcessFtpScheduledReports(scheduledReport, settings, stream, result, deliveryMethod, emailMessage, ext);
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Result = ResultType.Failure;
                        result.ErrorMessage = "Exception running report: " + ex.Message;

                        Logger.Publish(LogLevel.Informational, string.Format("ReportSchedule - Error Processing Report: Delivery Method: {0}, Schedule Name: {1}, Report: {2}", deliveryMethod, scheduledReport.Name, scheduledReport.ReportName));

                        Logger.Publish(ex);
                    }
                    result.Save(false);

                    try
                    {
                        if (lr != null)
                        {
                            lr.Dispose();
                            lr = null;
                        }

                        if (sr != null)
                        {
                            sr = null;
                        }
                    }
                    catch (Exception exs)
                    {
                        Logger.Publish(exs);
                    }

                });
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                Logger.Publish(Log.LogLevel.Informational, "ReportSchedule - DONE Processing Reports");
            }
            //log runtime metrics
            DateTime ParallelEnd = DateTime.Now;
            TimeSpan runtime = ParallelEnd - ParallelStart;
            Logger.Publish(LogLevel.Informational, $"**Report processing total run time: {runtime}, with {parallelThreads} parallel threads");
        }

        /// <summary>
        /// Processes scheduled reports with a delivery type of FTP
        /// </summary>
        /// <param name="scheduledReport"></param>
        /// <param name="settings"></param>
        /// <param name="stream"></param>
        /// <param name="result"></param>
        /// <param name="deliveryMethod"></param>
        /// <param name="emailMessage"></param>
        /// <param name="ext"></param>
        private static void ProcessFtpScheduledReports(ScheduledReportJob scheduledReport, ReportSettings settings, MemoryStream stream, ScheduleJobResult result, Reports.ScheduledReportDeliveryMethod deliveryMethod, StringBuilder emailMessage, string ext)
        {
            string reportFileName;

            if (settings.Report.Formats == Reports.ReportFormats.Export)
            {
                string tempFilePath = Process.TempFileCleanUp.GetProcess().CreateTempFileForSession(Guid.NewGuid().ToString(), "export.tmp");

                API.ReportClasses.Export.ExportResults results = ReportUtility.ProcessExport(settings, tempFilePath, string.Empty);

                byte[] reportBytes = File.ReadAllBytes(tempFilePath);

                reportFileName = settings.Report.ExportFileName;

                stream = new MemoryStream(reportBytes);
                stream.Seek(0, SeekOrigin.Begin);
            }
            else
            {
                reportFileName = string.Format("{0}-{1}{2}", scheduledReport.Name, scheduledReport.ReportName, ext);
                if (settings.IsServerReport)
                {
                    ServerReport sr = new ServerReport();

                    stream = GetReportData(sr, settings, scheduledReport.Format);
                }
                else
                {
                    LocalReport lr = new LocalReport() { ReportPath = settings.GetFullFilePath() };

                    stream = GetReportData(lr, settings, scheduledReport.Format);
                }


                if (stream.Length == 0)
                {
                    result.Result = ResultType.Failure;
                    result.ErrorMessage = "Schedule report rendered as empty";

                    SendErrorEmail(null, null, string.Format("<p style='color: red; font-weight: bold'>Error in processing report {0}. Please check the scheduled report settings.</p></b>{1}", settings.ScheduleName, string.Format(EMAILBODY, emailMessage)), string.Format("Error in Processing Report {0}", settings.ScheduleName), scheduledReport.UserName, true);

                    Logger.Publish(LogLevel.Informational, string.Format("Scheduled Report was empty.  Name: {0}, Report: {1} settings might be wrong. Email sent to report owner.", scheduledReport.Name, scheduledReport.ReportName));
                }
            }

            string ftpResponseMessage = string.Empty;

            string ftpAddress = scheduledReport.FtpAddress; // dr["FtpAddress"].ToString();
            string ftpUsername = scheduledReport.FtpUserName; // dr["FtpUsername"].ToString();
            string ftpPassword = Security.Decrypt(scheduledReport.FtpPassword, EncryptionType.Enhanced);

            bool isSecureFtp = scheduledReport.IsSecureFtp;// Convert.ToBoolean(dr["IsSecureFtp"]);

            DateTime today = DateTime.Now;

            string month = today.Month < 10 ? string.Format("0{0}", today.Month) : today.Month.ToString();

            string day = today.Day < 10 ? string.Format("0{0}", today.Day) : today.Day.ToString();

            string fileName = string.Format("{0}{1}{2}_{3}", today.Year, month, day, reportFileName);

            bool success = false;

            if (ftpAddress.ToLower().StartsWith("sftp") || scheduledReport.DeliveryMethod == Reports.ScheduledReportDeliveryMethod.Sftp)
            {
                try
                {
                    Common.Utilities.SFTPUtility.UploadFile(ftpAddress, ftpUsername, ftpPassword, stream, fileName);
                    success = true;
                }
                catch (Exception ex)
                {

                    Logger.Publish(ex);
                }
            }
            else
            {
                success = NEXTEP.Common.Utilities.Ftp.UploadFile(ftpAddress, ftpUsername, ftpPassword, isSecureFtp, stream, null, fileName, out ftpResponseMessage);
            }


            if (!success)
            {
                FTPReportFailureCallback(result, deliveryMethod, settings, ftpResponseMessage, scheduledReport, emailMessage);
            }
        }

        /// <summary>
        /// Processes scheduled reports with a delivery type of Email
        /// </summary>
        /// <param name="scheduledReport"></param>
        /// <param name="userId"></param>
        /// <param name="emails"></param>
        /// <param name="reportAttachments"></param>
        /// <param name="emailMessage"></param>
        /// <param name="stream"></param>
        /// <param name="settings"></param>
        /// <param name="inlineBody"></param>
        /// <param name="lr"></param>
        /// <param name="sr"></param>
        /// <param name="result"></param>
        private static void ProcessEmailScheduledReport(ScheduledReportJob scheduledReport, string userId, string emails, List<Attachment> reportAttachments, StringBuilder emailMessage, MemoryStream stream, ReportSettings settings, string inlineBody, LocalReport lr, ServerReport sr, ScheduleJobResult result, string ext)
        {                                                                                                                                                                                                                                           
            string tmpUser = scheduledReport.UserId.ToString();
            string tmpEmails = scheduledReport.Emails;

            if (((userId != string.Empty && tmpUser != userId) || (emails != string.Empty && tmpEmails != emails)) && reportAttachments != null && reportAttachments.Count > 0)
            {
                EmailProcessedReports(emails, reportAttachments, string.Format(EMAILBODY, emailMessage), string.Format(SUBJECT, DateTime.Now.AddDays(-1).ToShortDateString()), userId);
                //clear the stream after emails are sent
                if (stream != null)
                {
                    stream.Dispose();
                    stream = null;
                }

                reportAttachments = new List<Attachment>(1);
                emailMessage = new StringBuilder();
            }

            userId = tmpUser;

            emails = tmpEmails.Trim();

            Attachment attachDoc = null;

            if (settings.Report.Formats == Reports.ReportFormats.Export)
            {

                string tempFilePath = Process.TempFileCleanUp.GetProcess().CreateTempFileForSession(Guid.NewGuid().ToString(), "export.tmp");

                //process the export report
                ReportUtility.ProcessExport(settings, tempFilePath, string.Empty);

                if (settings.EmailInline)
                {
                    //if emailing in-line send as a separate email with no attachment and content in-line
                    string inlineReportString = File.ReadAllText(tempFilePath);

                    //if a report body contains the error out tag don't email. this is a way for report to tell the engine to not email in case of there be no data or whatever
                    if (inlineReportString.Contains(EXPORT_ERROR_OUT))
                    {
                        Logger.Publish(LogLevel.Informational, string.Format("skipping report in-line send because no data found for report: {0}, Email: {1}, Company: {2}", settings.ReportName, emails, settings.CompanyIdentifier));
                    }
                    else
                    {
                        string inlineEmailBody = inlineBody.Replace("#REPORTNAME", scheduledReport.Name);
                        inlineEmailBody = inlineEmailBody.Replace("#REPORT", inlineReportString);

                        EmailProcessedReports(emails, null, inlineEmailBody, string.Format(INLINE_SUBJECT, scheduledReport.Name, settings.StartDate, settings.EndDate), userId);
                    }
                }
                else
                {
                    emailMessage.Append(string.Format(REPORT_LIST, scheduledReport.Name, settings.ReportName));

                    //prepare to read the attachment
                    byte[] reportBytes = File.ReadAllBytes(tempFilePath);

                    //create a stream to use to create the attachment
                    stream = new MemoryStream(reportBytes);
                    stream.Seek(0, SeekOrigin.Begin);

                    //create the attachment
                    attachDoc = new Attachment(stream, $"{scheduledReport.Name} - {settings.Report.ExportFileName}");

                    Logger.Publish(LogLevel.Informational, $"ReportSchedule - Done Processing Report: Email: {emails}, Name: {scheduledReport.Name}, Report: {scheduledReport.ReportName}");
                }
            }
            else
            {
                emailMessage.Append(string.Format(REPORT_LIST, scheduledReport.Name, settings.ReportName));

                //render the report in memory and save as an attachment
                if (settings.IsServerReport)
                {
                    sr = new ServerReport();
                    stream = GetReportData(sr, settings, scheduledReport.Format);
                }
                else
                {
                    lr = new LocalReport { ReportPath = settings.GetFullFilePath() };

                    stream = GetReportData(lr, settings, scheduledReport.Format);
                }

                if (stream.Length == 0)
                {
                    result.Result = ResultType.Failure;
                    result.ErrorMessage = "Schedule report rendered as empty";

                    SendErrorEmail(null, null, $"<p style='color: red; font-weight: bold'>Error in processing report {settings.ScheduleName}. Please check the scheduled report settings.</p></b>{string.Format(EMAILBODY, emailMessage)}", string.Format("Error in Processing Report {0}", settings.ScheduleName), scheduledReport.UserName, true);

                    Logger.Publish(LogLevel.Informational, $"Scheduled Report was empty Name: {scheduledReport.Name}, Report: {scheduledReport.ReportName} settings might be wrong. Email sent to report owner.");
                }
                else
                {
                    //standard reports are always done as an attachment
                    attachDoc = new Attachment(stream, $"{scheduledReport.Name} - {scheduledReport.ReportName}{ext}");

                    Logger.Publish(LogLevel.Debug, $"ReportSchedule - Done Processing Report: Email: {emails}, Name: {scheduledReport.Name}, Report: {scheduledReport.ReportName}");
                }
            }


            if (attachDoc != null)
            {
                reportAttachments.Add(attachDoc);
            }

            //only email if there is an attachment to worry about
            if (emails != string.Empty && reportAttachments != null && reportAttachments.Count > 0)
            {
                EmailProcessedReports(emails, reportAttachments, string.Format(EMAILBODY, emailMessage), string.Format(SUBJECT, DateTime.Now.AddDays(-1).ToShortDateString()), userId);
            }
        }

        private static void FTPReportFailureCallback(ScheduleJobResult result, Reports.ScheduledReportDeliveryMethod deliveryMethod, ReportSettings settings, string ftpResponseMessage, ScheduledReportJob scheduledReport, StringBuilder emailMessage)
        {
            result.Result = ResultType.Failure;
            result.ErrorMessage = "Unable to sent report to FTP";
            SendErrorEmail(null, null, string.Format("<p style='color: red; font-weight: bold'>Error in processing report {0} -- unable to send the results via FTP. Please check the scheduled report settings.</p></b>{1}", settings.ScheduleName, string.Format(EMAILBODY, emailMessage)), string.Format("Error in Processing Report {0}", settings.ScheduleName), scheduledReport.UserName, true);
            Logger.Publish(LogLevel.Informational, string.Format("ReportSchedule - Error Processing Report: Schedule Name = {0}, Report Name = {1}, Delivery Method = {2} - FTP response message: {3}", scheduledReport.Name, scheduledReport.ReportName, deliveryMethod, ftpResponseMessage));
        }

		/// <summary>
		/// Override so we can run myNextep Qery for specific company...
		/// </summary>
		public List<Jobs.ScheduledReportJob> GetAllReportJobsForCompany(Guid? companyID)
		{
			IEnumerable<Jobs.ScheduledReportJob> jobList = null;
			using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(ConnectionString))
			{
				Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
				paramList.Add("CompanyId", companyID, System.Data.DbType.Guid, System.Data.ParameterDirection.Input);
				jobList = Utilities.Database.Query<Jobs.ScheduledReportJob>(con, "ScheduleJob_GetAllReportJobs", paramList);
				int totalFound = jobList.Count();
			}
			return jobList.ToList();
		}
		public  List<Jobs.ScheduledReportJob> GetAllReportJobsForCompany()
		{
			return GetAllReportJobsForCompany(CompanyId);
		}
		private static MemoryStream GetReportData(LocalReport report, ReportSettings settings, ReportSettings.ReportRenderFormat format)
        {
            byte[] reportData = ReportUtility.ProcessAndRenderReport(report, settings, format);

            MemoryStream stream = new MemoryStream(reportData);
            stream.Seek(0, SeekOrigin.Begin);

            return stream;
        }

        private static MemoryStream GetReportData(ServerReport report, ReportSettings settings, ReportSettings.ReportRenderFormat format)
        {
            byte[] reportData = ReportUtility.ProcessAndRenderReport(report, settings, format);

            MemoryStream stream = new MemoryStream(reportData);
            stream.Seek(0, SeekOrigin.Begin);

            return stream;
        }

        private static void EmailProcessedReports(string emails, List<Attachment> attachments, string body, string subject, string reportOwner = null)
        {
            bool emailSent = true;

            emails = emails.TrimEnd(',');

            try
            {
                SmtpClient client = new SmtpClient();
                MailMessage msg = new MailMessage
                {
                    From = new MailAddress(Utilities.Email.DefaultFromEmail),
                    Body = body,
                    Subject = subject,
                    IsBodyHtml = true
                };

                msg.To.Add(emails);
                
                if (attachments != null)
                {
                    foreach (Attachment a in attachments)
                    {
                        msg.Attachments.Add(a);
                    }
                }

                client.Timeout = 200000;
                client.Send(msg);
                client.Dispose();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                emailSent = false;
            }

            if (emailSent == false && reportOwner != null)
            {
                SendErrorEmail(emails, attachments, body, subject, reportOwner, false);
            }
        }

        private static void SendErrorEmail(string emails, List<Attachment> attachments, string body, string subject, string reportOwner, bool errorInProcessing)
        {
            Guid userId;
            Users user = (Guid.TryParse(reportOwner, out userId)) ? new Users(userId) : new Users(reportOwner);

            try
            {
                SmtpClient client = new SmtpClient();
                MailMessage msg = new MailMessage { From = new MailAddress(Utilities.Email.DefaultFromEmail) };

                //add the user's email address as MailAddress object to the message's To collection
                msg.To.Add(new MailAddress(user.UserName));
                
                if (errorInProcessing)
                {
                    msg.Subject = subject;
                    msg.Body = body;
                    msg.IsBodyHtml = true;
                }
                else
                {
                    msg.Subject = "Failed to send scheduled report: " + subject;

                    msg.Body = string.Format("<p style='color: red; font-weight: bold;'>The scheduled report failed to send to the following emails</p> <p><b> {0} </b></p> <p style='color: red; font-weight: bold;'>Please check the scheduled report settings.</p> <br> {1}", emails, body);
                    msg.IsBodyHtml = true;
                    if (attachments != null)
                    {
                        foreach (Attachment a in attachments)
                        {
                            msg.Attachments.Add(a);
                        }
                    }
                }

                client.Timeout = 200000;
                client.Send(msg);
                client.Dispose();
            }
            catch (Exception ex)
            {
                Logger.Publish(LogLevel.Informational, string.Format("Unable to Send Error Email to {0} - {1}", user.Email, ex.Message));
                Logger.Publish(ex);
            }
        }


        private static void SetAndCheckDate(Common.API.ReportSettings settings, Jobs.ScheduledReportJob scheduledReport)
        {
            DateTime endDate = DateTime.Now.AddDays(-1); //get yesterday for the end date

            settings.EndDate = endDate.ToShortDateString();

            switch (scheduledReport.Frequency)
            {
                case FrequencyType.Daily:
                    //start date is same as end date
                    settings.StartDate = endDate.Date.ToShortDateString();
                    break;
                case FrequencyType.Weekly:
                    settings.StartDate = endDate.Date.AddDays(-6).ToShortDateString();
                    break;
                case FrequencyType.Monthly:
                    //take the day of month last month and run until yesterday                    
                    //updated to handle saved dates that are greater then current month run end. 
                    int year = DateTime.Now.Year;
                    int month = DateTime.Now.Month - 1;
                    
                    //make sure we dont goto zero and subtract a year. 
                    if (month <= 0)
                    {
                        month = 12;
                        year -= 1;
                    }

                    int dayOfMonth = scheduledReport.DayOfMonth;
                    
                    if (dayOfMonth > DateTime.DaysInMonth(year, month))
                    {
                        dayOfMonth = DateTime.DaysInMonth(year, month);
                    }
                    
                    settings.StartDate = new DateTime(year, month,  dayOfMonth).ToShortDateString();
                    break;
            }
        }

        public static int HourToRun()
        {
            return NEXTEP.Gateway.Common.Properties.Settings.Default.ReportSchedule_HourToRun;
        }

        public static int LastDayOfWeek()
        {
            return NEXTEP.Gateway.Common.Properties.Settings.Default.ReportSchedule_LastDayOfWeek;
        }

    }
}
