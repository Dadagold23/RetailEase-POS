using System;
using System.Data;

using System.Web;

using System.Threading;

using System.Net.Mail;

using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Xml;
using System.Net;
using System.Text;
using Microsoft.Reporting.WebForms;
using NEXTEP.Common.Cryptography;
using NEXTEP.Common.Utilities;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Log;

using Logger = NEXTEP.Gateway.Common.API.Logger;

namespace NEXTEP.Gateway.Common.Process
{
	public class ReportSchedule
	{



		//singleton for handling location event alerts
		private static ReportSchedule _reportSchedules;
		private string _appPath;

		private static volatile bool _processingReports = false;

		private System.Threading.Timer _timer;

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


		/// <summary>
		/// returns the singleton instance of the ReportSchedule
		/// </summary>
		/// <returns></returns>
		public static ReportSchedule GetProcess()
		{
			return _reportSchedules ?? (_reportSchedules = new ReportSchedule());
		}

		/// <summary>
		/// Starts execution of the process
		/// </summary>
		public void Start(string appPath)
		{
			//bail out if scheduled hour is not between 0 and 24 (inclusive).
			if (Properties.Settings.Default.ReportSchedule_HourToRun < 0 || Properties.Settings.Default.ReportSchedule_HourToRun > 24)
			{
				Logger.Publish(LogLevel.Informational, "Skipping report schedule since range is outside of 24 hours");
				return;
			}

			_appPath = appPath;
			_timer = new System.Threading.Timer(new TimerCallback(ProcessReports));

			//always run at X hour of the day (24 hour clock)
			DateTime todayRun = DateTime.Now.Date.AddHours(Properties.Settings.Default.ReportSchedule_HourToRun);

			long timeToWait;
			//get time till next run
			TimeSpan diff = todayRun.TimeOfDay - DateTime.Now.TimeOfDay;
			if (diff.TotalMilliseconds < 0)
			{
				//4AM already happened, wait 24 hours plus difference
				timeToWait = TWENTY_FOUR_HOURS_IN_MILLISECONDS + (long)diff.TotalMilliseconds;
			}
			else
			{
				//4 AM hasn't happened, just wait the difference
				timeToWait = (long)diff.TotalMilliseconds;
			}

			//for testing, uncomment this, reports will fire when app starts
			//timeToWait = 10000;

			//run at the next 4 AM then rerun every 24 hours
			_timer.Change(timeToWait, TWENTY_FOUR_HOURS_IN_MILLISECONDS);

			Logger.Publish(LogLevel.Informational, $"The Report Schedule Process is now running. Next report process will happen in {timeToWait} ms");
		}

		/// <summary>
		/// Stops the process from executing
		/// </summary>
		public void Stop()
		{
			if (_timer != null)
			{
				_timer.Change(Timeout.Infinite, Timeout.Infinite);
				_timer.Dispose();
				_timer = null;
			}

			Logger.Publish(LogLevel.Informational, "The Report Schedule Process is has stopped");
		}


		private static void CheckWhitelistDnsEntries()
		{
			try
			{
				PublishWhitelistRules();
			}
			catch (Exception ex)
			{
				Logger.Publish(LogLevel.Informational, "Report Schedule Processor Whitelist Process failed with the following exception: ");
				Logger.Publish(ex);
			}
		}

		protected static void PublishWhitelistRules()
		{
			// Insert those roles that were not there at the beginning.

			Dictionary<string, string> whitelistRules = new Dictionary<string,string>();

			List<string> urls = new List<string>();
			DataSet rules = WhitelistRule.GetWhitelistRules(string.Empty, true, false);
			foreach (DataRow rule in rules.Tables[0].Rows)
			{
				string tempUrl = rule["RuleUrl"].ToString();
				string tempIp = rule["RuleIp"].ToString();
				if (string.IsNullOrEmpty(tempUrl))
				{
					tempUrl = "IP:" + tempIp;
				}
				else
				{
					urls.Add(tempUrl);
				}
				whitelistRules.Add(tempUrl, tempIp);

			}
			//look for new DNS entries for urls
			bool dirtyXml = false;


			foreach (string url in urls)
			{
				if (!url.Contains("IP:"))
				{
					IPAddress[] ips = Dns.GetHostAddresses(url);
					bool dirtyUrl = false;
					foreach (IPAddress ip in ips)
					{
						if (!whitelistRules[url].Contains(ip.ToString()))
						{
							dirtyUrl = true;
						}
					}

					if (dirtyUrl)
					{

						DataSet rulesToUpdate = WhitelistRule.GetWhitelistRules(url, true);
						foreach (DataRow ruleToUpdateData in rulesToUpdate.Tables[0].Rows)
						{
							WhitelistRule.Delete(new Guid(ruleToUpdateData["RuleId"].ToString()));
						}
						string tempIPstring = string.Empty;
						foreach (IPAddress ip in ips)
						{
							if(tempIPstring == string.Empty)
							{
								tempIPstring = ip.ToString();
							}
							else
							{
								tempIPstring = $"{tempIPstring},{ip}";
							}
						}
						whitelistRules[url] = tempIPstring;
						SaveNewRule(tempIPstring, url);
						dirtyXml = true;
					}
				}
			}
			if (dirtyXml)
			{
				StringBuilder sb = new StringBuilder();
				XmlWriter writer = XmlTextWriter.Create(sb);
				writer.WriteStartElement("SAVEWHITELIST");
				writer.WriteStartElement("WHITELIST");
				foreach (string url in whitelistRules.Keys)
				{
					writer.WriteStartElement("ADDRESS");
					writer.WriteAttributeString("url", url.Contains("IP:") ? string.Empty : url);

					writer.WriteAttributeString("ip", whitelistRules[url]);
					writer.WriteEndElement();
				}


				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.Close();

				try
				{
					XmlDocument doc = new XmlDocument();
					doc.LoadXml(sb.ToString());
					Logger.Publish(LogLevel.Informational, "Dispatching White List to all locations in a new thread, this may take a while.");

					ThreadPool.QueueUserWorkItem(DispatchWhitelist, doc);
				}
				catch (HttpException)
				{
					// Do not log since System.Web.HttpException is risen as designed.
				}
				catch (Exception ex)
				{
					Logger.Publish(ex);
				}
			}
		}

		private static void SaveNewRule(string ip, string url)
		{
			try
			{
				WhitelistRule rule = new WhitelistRule
				{
					RuleUrl = url,
					RuleIP = ip
				};

				WhitelistRule.SQLResults result = rule.Save();

				if (result == WhitelistRule.SQLResults.SaveFail_DuplicateWhitelistRule)
				{
					Logger.Publish(LogLevel.Informational, string.Format("The IP Address {0} is already registered", rule.RuleIP));
				}
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		private static void DispatchWhitelist(object state)
		{
			XmlDocument doc = (XmlDocument)state;
			foreach (Company company in Company.GetAllCompaniesAsObjects().Values)
			{
				foreach(Locations location in Locations.GetAllLocationsForCompany(company))
				{
					doc.DocumentElement?.SetAttribute("locationid", location.LocationIdentifier);
					Utilities.LicensingUtility.SendCommand(company.CompanyIdentifier, location.LocationIdentifier, doc.DocumentElement);
				}
			}
		}


		/// <summary>
		/// This method is called on a timer to process any alerts that are waiting to fire
		/// </summary>
		public static void ProcessReports(object state)
		{
			CheckWhitelistDnsEntries(); //this should be called once a day, so we're throwing it here.

			// check if locations with "future archive" status have expired, and process
			CheckFutureArchiveStatus();

			//Generate ITEMRANK.XML and call SAVEITEMRANK command
			SetItemRank();

			//check just in case timers start overlapping!
			if (_processingReports)
			{
				Logger.Publish(LogLevel.Informational, "Report Schedule Processor timers are overlapping! Need to change processing");

				return;
			}

			try
			{
				_processingReports = true;

				Logger.Publish(LogLevel.Informational, "ReportSchedule - Starting to Process Reports");

				DataSet ds = Reports.GetScheduledReports();

				//bail out if there is nothing to process
				if(ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
				{
					_processingReports = false;

					return;
				}

				string userId = string.Empty;
				string emails = string.Empty;
				StringBuilder emailMessage = new StringBuilder();
				string name = string.Empty;
				string reportName = string.Empty;
				List<Attachment> reportAttachments = new List<Attachment>(1);
				ReportSettings settings = null;
				Reports.ScheduledReportDeliveryMethod deliveryMethod = Reports.ScheduledReportDeliveryMethod.None;

				//grab the in-line template once for use on in-line reports....
				string inlineBody = Utilities.EmailTemplateManager.GetTemplate(Utilities.EmailTemplate.InlineReport);

				foreach(DataRow dr in ds.Tables[0].Rows)
				{
					try
					{
						string userName = Convert.ToString(dr["UserName"]);

						name = Convert.ToString(dr["Name"]);
						reportName = Convert.ToString(dr["ReportName"]);

						int format = Convert.ToInt32(dr["Format"]);
						string ext = ".pdf";
						switch((ReportSettings.ReportRenderFormat)format)
						{
							case ReportSettings.ReportRenderFormat.Excel:
								ext = ".xls";
								break;
							case ReportSettings.ReportRenderFormat.Word:
								ext = ".doc";
								break;
						}

						int frequency = Convert.ToInt32(dr["Frequency"]);

						settings = new ReportSettings();
						settings.FromXml(Convert.ToString(dr["Settings"]));
						settings.UserId = new Guid(Convert.ToString(dr["UserId"]));
						settings.UserName = userName;
						settings.ForScheduler = true;

                        //Double Check to see if the report is server report and does not have the server report attribute saved
                        if (!settings.IsServerReport)
                        {
                            string companyId = Convert.ToString(dr["CompanyId"]);
                            Reports rp = new Reports(companyId, settings.ReportName);
                            if (rp.IsServerReport)
                            {
                                settings.IsServerReport = true;
                            }

                        }

						bool okToRun = SetAndCheckDate(settings, frequency);

						deliveryMethod = (Reports.ScheduledReportDeliveryMethod)dr["DeliveryMethod"];

						if(deliveryMethod == Reports.ScheduledReportDeliveryMethod.Email && okToRun)
						{
							string tmpUser = Convert.ToString(dr["UserId"]);
							string tmpEmails = Convert.ToString(dr["Emails"]);

							if(((userId != string.Empty && tmpUser != userId) || (emails != string.Empty && tmpEmails != emails)) && reportAttachments != null && reportAttachments.Count > 0)
							{
								EmailProcessedReports(emails, reportAttachments, string.Format(EMAILBODY, emailMessage), string.Format(SUBJECT, DateTime.Now.AddDays(-1).ToShortDateString()), userId);
								reportAttachments = new List<Attachment>(1);
								emailMessage = new StringBuilder();
							}

							userId = tmpUser;

							emails = tmpEmails.Trim();

							Attachment attachDoc = null;

							if(settings.Report.Formats == Reports.ReportFormats.Export)
							{
								Logger.Publish(LogLevel.Informational, string.Format("ReportSchedule - Begin Processing Report Export: Email: {0}, Name: {1}, Report: {2}, Location: {3}", emails, name, reportName, (settings.Location ?? string.Empty)));

								string tempFilePath = TempFileCleanUp.GetProcess().CreateTempFileForSession(Guid.NewGuid().ToString(), "export.tmp");

								//process the export report
								ReportUtility.ProcessExport(settings, tempFilePath, string.Empty);

								if(settings.EmailInline)
								{
									//if emailing in-line send as a separate email with no attachment and content in-line
									string inlineReportString = File.ReadAllText(tempFilePath);

									//if a report body contains the error out tag don't email. this is a way for report to tell the engine to not email in case of there be no data or whatever
									if(inlineReportString.Contains(EXPORT_ERROR_OUT))
									{
										Logger.Publish(LogLevel.Informational, string.Format("skipping report in-line send because no data found for report: {0}, Email: {1}, Company: {2}", settings.ReportName, emails, settings.CompanyIdentifier));
									}
									else
									{
										string inlineEmailBody = inlineBody.Replace("#REPORTNAME", name);
										inlineEmailBody = inlineEmailBody.Replace("#REPORT", inlineReportString);

										EmailProcessedReports(emails, null, inlineEmailBody, string.Format(INLINE_SUBJECT, name, settings.StartDate, settings.EndDate), userId);
									}
								}
								else
								{
									emailMessage.Append(string.Format(REPORT_LIST, name, settings.ReportName));

									//prepare to read the attachment
									byte[] reportBytes = File.ReadAllBytes(tempFilePath);

									//create a stream to use to create the attachment
									MemoryStream stream = new MemoryStream(reportBytes);
									stream.Seek(0, SeekOrigin.Begin);

									//create the attachment
									attachDoc = new Attachment(stream, $"{name} - {settings.Report.ExportFileName}");

									Logger.Publish(LogLevel.Informational, $"ReportSchedule - Done Processing Report: Email: {emails}, Name: {name}, Report: {reportName}");
								}
							}
							else
							{
								emailMessage.Append(string.Format(REPORT_LIST, name, settings.ReportName));

								Logger.Publish(LogLevel.Informational, $"ReportSchedule - Begin Processing Report: Email: {emails}, Name: {name}, Report: {reportName}, Location: {(settings.Location ?? string.Empty)}");

                                MemoryStream stream;
                                //render the report in memory and save as an attachment
                                if (settings.IsServerReport)
                                {
                                    ServerReport sr = new ServerReport();

                                    stream = GetReportData(sr, settings, (ReportSettings.ReportRenderFormat)format);
                                }
                                else
                                {
                                    LocalReport lr = new LocalReport { ReportPath = settings.GetFullFilePath() };

                                    stream = GetReportData(lr, settings, (ReportSettings.ReportRenderFormat)format);
                                }

								if(stream.Length == 0)
								{
									SendErrorEmail(null, null, $"<p style='color: red; font-weight: bold'>Error in processing report {settings.ScheduleName}. Please check the scheduled report settings.</p></b>{string.Format(EMAILBODY, emailMessage)}", string.Format("Error in Processing Report {0}", settings.ScheduleName), userId, true);

									Logger.Publish(LogLevel.Informational, $"Scheduled Report was empty Name: {name}, Report: {reportName} settings might be wrong. Email sent to report owner.");
								}
								else
								{
									//standard reports are always done as an attachment
									attachDoc = new Attachment(stream, $"{name} - {reportName}{ext}");

									Logger.Publish(LogLevel.Debug, $"ReportSchedule - Done Processing Report: Email: {emails}, Name: {name}, Report: {reportName}");
								}
							}


							if(attachDoc != null)
							{
								reportAttachments.Add(attachDoc);
							}
						}
						else if(deliveryMethod == Reports.ScheduledReportDeliveryMethod.Ftp && okToRun)
						{
							MemoryStream stream;

							string reportFileName;

							if(settings.Report.Formats == Reports.ReportFormats.Export)
							{
								Logger.Publish(LogLevel.Informational, string.Format("ReportSchedule - Begin Processing Report Export: Email: {0}, Name: {1}, Report: {2}, Location: {3}", emails, name, reportName, (settings.Location ?? string.Empty)));

								string tempFilePath = TempFileCleanUp.GetProcess().CreateTempFileForSession(Guid.NewGuid().ToString(), "export.tmp");

								API.ReportClasses.Export.ExportResults results = ReportUtility.ProcessExport(settings, tempFilePath, string.Empty);

								byte[] reportBytes = File.ReadAllBytes(tempFilePath);

								reportFileName = settings.Report.ExportFileName;

								stream = new MemoryStream(reportBytes);
								stream.Seek(0, SeekOrigin.Begin);
							}
							else
							{
								reportFileName = string.Format("{0}-{1}{2}", name, reportName, ext);

                                if (settings.IsServerReport)
                                {
                                    ServerReport report = new ServerReport();

                                    stream = GetReportData(report, settings, (ReportSettings.ReportRenderFormat)format);
                                }
                                else
                                {
                                    LocalReport report = new LocalReport() { ReportPath = settings.GetFullFilePath() };

                                    stream = GetReportData(report, settings, (ReportSettings.ReportRenderFormat)format);
                                }



								if(stream.Length == 0)
								{
									SendErrorEmail(null, null, string.Format("<p style='color: red; font-weight: bold'>Error in processing report {0}. Please check the scheduled report settings.</p></b>{1}", settings.ScheduleName, string.Format(EMAILBODY, emailMessage)), string.Format("Error in Processing Report {0}", settings.ScheduleName), userId, true);

									Logger.Publish(LogLevel.Informational, string.Format("Scheduled Report was empty Name: {0}, Report: {1} settings might be wrong. Email sent to report owner.", name, reportName));
								}
							}

							string ftpResponseMessage;

							string ftpAddress = dr["FtpAddress"].ToString();
							string ftpUsername = dr["FtpUsername"].ToString();
							string ftpPassword = Security.Decrypt(dr["FtpPassword"].ToString(), EncryptionType.Enhanced);

							bool isSecureFtp = Convert.ToBoolean(dr["IsSecureFtp"]);

							DateTime today = DateTime.Now;

							string month = today.Month < 10 ? string.Format("0{0}", today.Month) : today.Month.ToString();

							string day = today.Day < 10 ? string.Format("0{0}", today.Day) : today.Day.ToString();

							string fileName = string.Format("{0}{1}{2}_{3}", today.Year, month, day, reportFileName);

							bool success = Ftp.UploadFile(ftpAddress, ftpUsername, ftpPassword, isSecureFtp, stream, null, fileName, out ftpResponseMessage);

                            stream.Dispose();

							if(!success)
							{
								SendErrorEmail(null, null, string.Format("<p style='color: red; font-weight: bold'>Error in processing report {0} -- unable to send the results via FTP. Please check the scheduled report settings.</p></b>{1}", settings.ScheduleName, string.Format(EMAILBODY, emailMessage)), string.Format("Error in Processing Report {0}", settings.ScheduleName), userId, true);

								Logger.Publish(LogLevel.Informational, string.Format("ReportSchedule - Error Processing Report: Schedule Name = {0}, Report Name = {1}, Delivery Method = {2} - FTP response message: {3}", name, reportName, deliveryMethod, ftpResponseMessage));
							}
						}
					}
					catch(Exception ex)
					{
						Logger.Publish(LogLevel.Informational, string.Format("ReportSchedule - Error Processing Report: Delivery Method: {0}, Schedule Name: {1}, Report: {2}", deliveryMethod, name, reportName));

						Logger.Publish(ex);
					}
				}

				//only email if there is an attachment to worry about
				if(emails != string.Empty && reportAttachments != null && reportAttachments.Count > 0)
				{
					EmailProcessedReports(emails, reportAttachments, string.Format(EMAILBODY, emailMessage), string.Format(SUBJECT, DateTime.Now.AddDays(-1).ToShortDateString()), userId);
				}
			}
			catch(Exception ex)
			{
				Logger.Publish(ex);
			}
			finally
			{
				Logger.Publish(Log.LogLevel.Informational, "ReportSchedule - DONE Processing Reports");

				_processingReports = false;
			}
		}

		private static void SetItemRank()
		{
			try
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				Logger.Publish(LogLevel.Informational, $"Item Ranking Started: {DateTime.Now}");
				ItemRank itemRank = new ItemRank();
				itemRank.SaveItemRank();
				stopwatch.Stop();
				Logger.Publish(LogLevel.Informational, $"Item Ranking Ended: {DateTime.Now} Elapsed Time:  {stopwatch.Elapsed}");
			}
			catch (Exception ex)
			{
				Logger.Publish(LogLevel.Informational, "Failed setting Item Rank");
				Logger.Publish(ex);
			}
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
				
				if(attachments != null)
				{
					foreach(Attachment a in attachments)
					{
						msg.Attachments.Add(a);
					}
				}

				client.Timeout = 200000;
				client.Send(msg);
                client.Dispose();
            }
			catch(Exception ex)
			{
				Logger.Publish(ex);
				emailSent = false;
			}

			if(emailSent == false && reportOwner != null)
			{
				SendErrorEmail(emails, attachments, body, subject, reportOwner, false);
			}
		}


		private static void SendErrorEmail(string emails, List<Attachment> attachments, string body, string subject, string reportOwner, bool errorInProcessing)
		{
			Users user = new Users(new Guid(reportOwner));

			try
			{
				SmtpClient client = new SmtpClient();
				MailMessage msg = new MailMessage {From = new MailAddress(Utilities.Email.DefaultFromEmail)};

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

		private static bool SetAndCheckDate(Common.API.ReportSettings settings, int frequency)
		{

			bool okToRun = false;
			DateTime endDate = DateTime.Now.AddDays(-1); //get current date at midnight;

			settings.EndDate = endDate.ToShortDateString();

			switch ((Common.API.ReportSettings.ReportFrequency)frequency)
			{
				case NEXTEP.Gateway.Common.API.ReportSettings.ReportFrequency.Daily:
					okToRun = true;
					settings.StartDate = endDate.Date.ToShortDateString();
					break;
				case NEXTEP.Gateway.Common.API.ReportSettings.ReportFrequency.Weekly:
					okToRun = (endDate.DayOfWeek == (DayOfWeek)NEXTEP.Gateway.Common.Properties.Settings.Default.ReportSchedule_LastDayOfWeek); //we count SuN as the last day of the week
					settings.StartDate = endDate.Date.AddDays(-6).ToShortDateString();
					break;
				case NEXTEP.Gateway.Common.API.ReportSettings.ReportFrequency.Monthly:
					okToRun = (DateTime.Now.Day == 1); //first day of the month
					settings.StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1).ToShortDateString(); //first day of last month from current
                    break;
			}

			if (Properties.Settings.Default.ReportSchedule_RunEveryDay)
			{
				//used for testing
				return true;
			}
			else
			{
				return okToRun;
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

		private static void CheckFutureArchiveStatus()
		{
			try
			{
				List<LocationInfo> locInfo = LocationFutureArchive.GetFutureArchiveExpired();

				foreach (LocationInfo li in locInfo)
				{
					Common.API.Locations location = new Common.API.Locations(li.LocationId);
					location.SupportState = SupportStateType.Archive;
					location.UpdateFutureArchive();

					Logger.Publish(Log.LogLevel.Informational, "ReportSchedule CheckFutureArchiveStatus - Location " + location.LocationId + " has been archived.");
				}
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Report Schedule Processor FutureArchive Process failed with the following exception: ");
				Common.API.Logger.Publish(ex);
			}
		}
	}
}
