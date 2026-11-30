using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;
using NEXTEP.Gateway.Common.OnlineOrderingManagement;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
    public class AutoFundingJob : ScheduleJob
    {
        private const string AUTOFUNDING_ACCOUNT_MUTEX = @"Global\AUTOFUNDING_MUTEX";
        public override ScheduleJobResult Execute(string connectionString, Scheduler scheduler)
        {
            ScheduleJobResult result = new ScheduleJobResult(ScheduleJobId, this.ScheduleJobResultId);
            using (Mutex m = new Mutex(false, AUTOFUNDING_ACCOUNT_MUTEX))
            {
                if (m.WaitOne(0, false))
                {
                    try
                    {
                        Dictionary<string, Company> companies = Company.GetAllCompaniesAsObjects();
                        ParallelOptions pOptions = new ParallelOptions() { MaxDegreeOfParallelism = 3 };
                        //foreach (KeyValuePair<string, Company> companyKVP in companies.Where(u => Modules.GetDataBaseTypeByCompanyIdentifier(u.Value.CompanyIdentifier) == Modules.DataBaseType.Kiosk))
                        Parallel.ForEach(companies.Values.Where(u => Modules.GetDataBaseTypeByCompanyIdentifier(u.CompanyIdentifier) == Modules.DataBaseType.Kiosk), pOptions, company =>
                        { //should not filter out NDV.  remove before goes to prod.

                            DataSet autoFundingRecordsDS = GuestAccountLocal.PendingAutoFundingActivity(company.CompanyIdentifier, null);
                            if (autoFundingRecordsDS.Tables.Count > 0 && autoFundingRecordsDS.Tables[0].Rows.Count > 0)
                            {
                                DataTable autoFundingRecords = autoFundingRecordsDS.Tables[0];
                                foreach (DataRow autoFundingRecord in autoFundingRecords.Rows)
                                {
                                    try
                                    {

                                        string customerId = company.CompanyIdentifier;
                                        string locationId = autoFundingRecord["LocationId"].ToString();
                                        int guestAccountLocalId = int.Parse(autoFundingRecord["GuestAccountLocalID"].ToString());
                                        decimal amount = decimal.Parse(autoFundingRecord["FundingAmount"].ToString());
                                        int paymentId = int.Parse(autoFundingRecord["PaymentID"].ToString());
                                        string themeid = Locations.GetLocation(company.CompanyId, locationId).Theme.ThemeName;//"BonAppetitLocal";//Locations.GetAllLocationsForCompany(company).FirstOrDefault(u => u.LocationIdentifier == locationId).Theme.ThemeName;


                                        //Make a call to the DB to make sure it hasn't already been processed, and we're not working on old data.
                                        DataSet guestAccountLocalPendingAutoFunding = GuestAccountLocal.PendingAutoFundingActivity(company.CompanyIdentifier, guestAccountLocalId);
                                        if (guestAccountLocalPendingAutoFunding.Tables.Count > 0 && guestAccountLocalPendingAutoFunding.Tables[0].Rows.Count > 0)
                                        {
                                            Log.Logger.Publish(Log.LogLevel.Informational, $"Processing Auto-Fund for Customer {customerId}, GuestAccountLocalId {guestAccountLocalId}, for {amount}, charging paymentId {paymentId}.");

                                            StringBuilder sb = new StringBuilder();
                                            XmlWriterSettings settings = new XmlWriterSettings();
                                            settings.OmitXmlDeclaration = true;
                                            XmlWriter writer = XmlWriter.Create(sb, settings);
                                            writer.WriteStartElement("PROCESSAUTOFUND");
                                            writer.WriteAttributeString("guestaccountlocalid", guestAccountLocalId.ToString());
                                            writer.WriteAttributeString("amount", amount.ToString());
                                            writer.WriteAttributeString("paymentid", paymentId.ToString());
                                            writer.WriteEndElement(); //PROCESSAUTOFUND
                                            writer.Close();

                            Log.Logger.Publish(Log.LogLevel.Informational, $"Sending command to Licensing to perform Auto-Fund for Customer {customerId}, guestaccountlocalid {guestAccountLocalId}, XML: {sb.ToString()}");
                            string autoFundResult = Common.Utilities.LicensingUtility.SendCommand(customerId, locationId, themeid, sb.ToString(), returnString:true);
                            
                            if (!string.IsNullOrEmpty(autoFundResult))
                            {
                                Log.Logger.Publish(Log.LogLevel.Informational, $"Response received from Auto-Fund licensing command for Customer {customerId}, guestaccountlocalid {guestAccountLocalId}.");
                                XmlDocument resultDoc = new XmlDocument();
                                resultDoc.LoadXml(autoFundResult);
                                XmlElement resultXml = resultDoc.DocumentElement.SelectSingleNode("IORDERFASTRESPONSE/PROCESSAUTOFUNDRESULT") as XmlElement;

                                bool success = bool.Parse(resultXml.GetAttribute("success"));
                                decimal amountcharged = 0.0m;
                                decimal surcharge = 0.0m;

                                                decimal.TryParse(resultXml.GetAttribute("amountcharged"), out amountcharged);
                                                decimal.TryParse(resultXml.GetAttribute("surcharge"), out surcharge);

                                                //Locations location = Locations.GetLocation(locationId);
                                                GuestAccountLocal gal = GuestAccountLocal.GetById(company.CompanyIdentifier, guestAccountLocalId);
                                                GuestAccount ga = GuestAccount.GetById(company.CompanyIdentifier, gal.GuestAccountId.ToString(), 0, false, false, false, string.Empty, string.Empty);

                                                GuestAccountLocalAutoFundingActivity activity = new GuestAccountLocalAutoFundingActivity(autoFundingRecord);
                                                activity.FundingAttempts += 1;
                                                activity.IsCancelled = false;

                                                if (success)
                                                {
                                                    activity.IsComplete = true;
                                                    activity.FundingDate = DateTime.UtcNow;
                                                    decimal newBalance = decimal.Parse(resultXml.GetAttribute("newbalance"));
                                                    SendSuccessEmail(gal, ga, newBalance, amountcharged, DateTime.Now, surcharge);
                                                }
                                                else
                                                {
                                                    bool finalAttempt = false;
                                                    if (activity.FundingAttempts >= 3)
                                                    {
                                                        finalAttempt = true;
                                                        GuestAccountLocalAutoFunding.Disable(company.CompanyIdentifier, guestAccountLocalId);
                                                    // explcitly calling the cancel PROC to set IsCancelled to true
                                                    activity.Cancel(company.CompanyIdentifier, activity.GuestAccountLocalAutoFundingActivityId.Value);
                                                    }

                                                    SendFailureEmail(gal, ga, amountcharged, DateTime.Now, activity.FundingAttempts, finalAttempt);
                                                }

                                                activity.Save(company.CompanyIdentifier);
                                            }
                                            else
                                            {
                                                Log.Logger.Publish(Log.LogLevel.Informational, $"Empty or Null Response received from Auto-Fund licensing command for Customer {customerId}, guestaccountlocalid {guestAccountLocalId}.");
                                            }

                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Logger.Publish(ex);
                                    }

                                }
                            }
                        });
                    }
                    catch(Exception ex)
                    {
                        Log.Logger.Publish(ex);
                    }
                    finally
                    {
                        m.ReleaseMutex();
                    }
                }
                else
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Failed to acquire Mutex for Auto-Funding job");
                }
            }

            result.Result = ResultType.Success;
            return result;
        }

        private void SendSuccessEmail(GuestAccountLocal gal, GuestAccount ga, decimal newBalance, decimal amountCharged, DateTime dateTime, decimal? surcharge = null)
        {
            string emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Utilities.EmailTemplate.AutoFunding);
            string emailSubject = NEXTEP.Gateway.Common.Utilities.Messages.GetNotificationMessage("AutoFunding_EmailSubject");
            string message = NEXTEP.Gateway.Common.Utilities.Messages.GetNotificationMessage("AutoFunding_SuccessMessage");
            string accountNumber = gal.AccountNumber;
            accountNumber = accountNumber.PadLeft(4, '0');
            accountNumber = accountNumber.Substring(accountNumber.Length - 4);
            accountNumber = accountNumber.PadLeft(8, 'X');
            message = message.Replace("ACCOUNTNUMBER", accountNumber);
            message = message.Replace("NEWBALANCE", newBalance.ToString("c"));
            message = message.Replace("AMOUNTCHARGED", amountCharged.ToString("c"));
            message = message.Replace("DATE", dateTime.ToLongDateString());
            message = message.Replace("TIME", dateTime.ToShortTimeString());

            if (surcharge.HasValue && surcharge.Value > 0)
            {
                message = message.Replace("SURCHARGE", $"(which included a surcharge of {surcharge.Value.ToString("c")})");
            }
            else
            {
                message = message.Replace("SURCHARGE", string.Empty);
            }

            emailBody = emailBody.Replace("FIRSTNAME", ga.FirstName);
            emailBody = emailBody.Replace("LASTNAME", ga.LastName);
            emailBody = emailBody.Replace("MESSAGE", message);

            try
            {
                Utilities.Email.SendEmail(Utilities.Email.DefaultFromEmail, ga.Email, emailSubject, emailBody);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }

        private void SendFailureEmail(GuestAccountLocal gal, GuestAccount ga, decimal amountCharged, DateTime dateTime, int attempts, bool finalNotice = false)
        {
            string emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Utilities.EmailTemplate.AutoFunding);
            string emailSubject = Utilities.Messages.GetNotificationMessage("AutoFunding_EmailSubject");
            string message = Utilities.Messages.GetNotificationMessage("AutoFunding_FailureMessage");
            string accountNumber = gal.AccountNumber;
            accountNumber = accountNumber.PadLeft(4, '0');
            accountNumber = accountNumber.Substring(accountNumber.Length - 4);
            accountNumber = accountNumber.PadLeft(8, 'X');
            message = message.Replace("ACCOUNTNUMBER", accountNumber);
            message = message.Replace("DATE", dateTime.ToLongDateString());
            message = message.Replace("AMOUNTCHARGED", amountCharged.ToString("c"));
            message = message.Replace("NEWDATE", dateTime.AddDays(1).ToLongDateString());
            if (finalNotice)
            {
                string finalNoticeString = Utilities.Messages.GetNotificationMessage("AutoFunding_FinalNotice");
                message = message.Replace("FINALNOTICE", $"<br /><br />{finalNoticeString}");
            }
            else
            {
                message = message.Replace("FINALNOTICE", string.Empty);
            }

            emailBody = emailBody.Replace("FIRSTNAME", ga.FirstName);
            emailBody = emailBody.Replace("LASTNAME", ga.LastName);
            emailBody = emailBody.Replace("MESSAGE", message);

            try
            {
                Utilities.Email.SendEmail(Utilities.Email.DefaultFromEmail, ga.Email, emailSubject, emailBody);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }
    }
}
