using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NEXTEP.Log;
using System.Diagnostics;
using System.Data;
using System.Net;
using System.Xml;
using System.Threading;
using System.Web;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
    
    /// <summary>
    /// moved some daily maintenance tasks out of the report schedule and into their own job type
    /// </summary>
    public class DailyMaintenanceJob : ScheduleJob
    {
        private const string ERROR_WHITELIST = "Whistlist creation failed\n";
        private const string ERROR_FUTUREARCHIVE = "Future archive failed\n";
        private const string ERROR_SENDFUTUREARCHIVEEMAIL = "Send future archive email failed\n";
        private const string ERROR_ITEMRANK = "Item rank failed\n";

        public override ScheduleJobResult Execute(string connectionString, Scheduler scheduler)
        {
            ScheduleJobResult result = new ScheduleJobResult(ScheduleJobId, this.ScheduleJobResultId);
            result.Result = ResultType.Success;

            bool success = CheckWhitelistDnsEntries(); //this should be called once a day, so we're throwing it here.
            if (!success)
            {
                result.ErrorMessage = ERROR_WHITELIST;
                result.Result = ResultType.Failure;
            }

            // check if locations with "future archive" status have expired, and process
            success = CheckFutureArchiveStatus();

            if (!success)
            {
                result.ErrorMessage += ERROR_FUTUREARCHIVE;
                result.Result = ResultType.Failure;
            }

            // Send revenue centers emails if they are about to be shutdown
            success = SendFutureArchiveEmail();

            if (!success)
            {
                result.ErrorMessage += ERROR_SENDFUTUREARCHIVEEMAIL;
                result.Result = ResultType.Failure;
            }

            //Generate ITEMRANK.XML and call SAVEITEMRANK command
            success = SetItemRank();

            if (!success)
            {
                result.ErrorMessage += ERROR_ITEMRANK;
                result.Result = ResultType.Failure;
            }

            return result;
        }

        private static bool SetItemRank()
        {
            bool result = true;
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
                result = false;
                Logger.Publish(LogLevel.Informational, "Failed setting Item Rank");
                Logger.Publish(ex);
            }
            return result;
        }

        private static bool CheckFutureArchiveStatus()
        {
            try
            {
                List<LocationInfo> locInfo = LocationFutureArchive.GetFutureArchiveExpired();

                foreach (LocationInfo li in locInfo)
                {
                    Common.API.Locations location = new Common.API.Locations(li.LocationId);
                    location.SupportState = SupportStateType.Archive;
                    location.UpdateFutureArchive();

                    Logger.Publish(Log.LogLevel.Informational, "CheckFutureArchiveStatus - Location " + location.LocationId + " has been archived.");
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "FutureArchive Process failed with the following exception: ");
                Common.API.Logger.Publish(ex);
                return false;
            }

            return true;
        }

        private static bool SendFutureArchiveEmail()
        {
            try
            {
                // need to get the archived numbers
                int maxDays = 0;

                List<int> DaysToCheck = new List<int>();
                List<string> userEmails = null;
                List<LocationInfo> locInfo = null;

                string intervalValues = Properties.Settings.Default.FutureArchiveEmailIntervals.ToString();

                if (intervalValues.Length > 0)
                {
                    foreach (var s in intervalValues.Split(','))
                    {
                        int num = 0;

                        if (int.TryParse(s, out num))
                        {
                            DaysToCheck.Add(num);
                        }
                    }

                    // only applying the sort just in case the valuse are not setup correctly in the given list.
                    DaysToCheck.Sort();

                    maxDays = DaysToCheck[DaysToCheck.Count - 1];

                    locInfo = LocationFutureArchive.GetFutureArchiveExpired(maxDays);

                    foreach (LocationInfo li in locInfo)
                    {
                        Common.API.Locations location = new Common.API.Locations(li.LocationId);

                        if (!location.IsFutureArchiveDisabled)
                        {
                            userEmails = GetUserEmailsByLocation(new Guid(li.LocationId));

                            if (userEmails.Count > 0)
                            {
                                string emails = String.Join(",", userEmails.ToArray());

                                int daysToExpire = (li.SoftwareExpirationDate.Date - DateTime.Now.Date).Days;

                                if (DaysToCheck.Contains(daysToExpire))
                                {
                                    string emailBody = "";
                                    string subject = "";

                                    // This means its the final notice
                                    if (DaysToCheck.IndexOf(daysToExpire) == 0)
                                    {
                                        emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Common.Utilities.EmailTemplate.SendFutureArchiveEmailFinalNotice);
                                        subject = Properties.Settings.Default.FutureArchiveEmailSubjectFinalNotice;
                                    }
                                    else
                                    {
                                        emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Common.Utilities.EmailTemplate.SendFutureArchiveEmailDays);
                                        subject = Properties.Settings.Default.FutureArchiveEmailSubjectDays;
                                    }

                                    subject = subject.Replace("[RVCName]", location.Name);
                                    emailBody = emailBody.Replace("[RVCName]", location.Name);

                                    if (subject.Contains("[Number]"))
                                    {
                                        subject = subject.Replace("[Number]", daysToExpire.ToString());
                                    }

                                    if (emailBody.Contains("[Month]"))
                                    {
                                        emailBody = emailBody.Replace("[Month]", li.SoftwareExpirationDate.ToString("MMMM"));
                                    }

                                    if (emailBody.Contains("[Day]"))
                                    {
                                        emailBody = emailBody.Replace("[Day]", li.SoftwareExpirationDate.Day.ToString());
                                    }

                                    if (emailBody.Contains("[Year]"))
                                    {
                                        emailBody = emailBody.Replace("[Year]", li.SoftwareExpirationDate.Year.ToString());
                                    }

                                    Common.Utilities.Email.SendEmail(NEXTEP.Gateway.Common.Utilities.Email.DefaultFromEmail, emails, subject, emailBody);

                                    Logger.Publish(Log.LogLevel.Informational, "SendFutureArchiveEmail - Location " + location.LocationId + " has been sent to " + emails);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "SendFutureArchiveEmail Process failed with the following exception: ");
                Common.API.Logger.Publish(ex);
                return false;
            }

            return true;
        }

        private static bool CheckWhitelistDnsEntries()
        {
            try
            {
                PublishWhitelistRules();
            }
            catch (Exception ex)
            {
                Logger.Publish(LogLevel.Informational, "Whitelist Process failed with the following exception: ");
                Logger.Publish(ex);
                return false;
            }

            return true;
        }

        protected static void PublishWhitelistRules()
        {
            // Insert those roles that were not there at the beginning.

            Dictionary<string, string> whitelistRules = new Dictionary<string, string>();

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
                            if (tempIPstring == string.Empty)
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
                foreach (Locations location in Locations.GetAllLocationsForCompany(company))
                {
                    doc.DocumentElement?.SetAttribute("locationid", location.LocationIdentifier);
                    Utilities.LicensingUtility.SendCommand(company.CompanyIdentifier, location.LocationIdentifier, doc.DocumentElement);
                }
            }
        }

        private static List<string> GetUserEmailsByLocation(Guid locationId)
        {
            List<string> userEmails = new List<string>();

            DataSet ds = Common.API.Locations.GetAllUsers(locationId);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                // add each location row to the list
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    string email = dr["Email"].ToString();

                    if (!userEmails.Contains(email))
                    {
                        userEmails.Add(email);
                    }
                }
            }

            return userEmails;
        }
    }
}