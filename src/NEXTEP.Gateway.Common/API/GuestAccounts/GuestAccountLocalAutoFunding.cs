using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    [Serializable]
    public class GuestAccountLocalAutoFunding
    {
        public GuestAccountLocalAutoFunding(int guestAccountLocalId)
        {
            this.GuestAccountLocalId = guestAccountLocalId;
        }

        public GuestAccountLocalAutoFunding(bool enabled, decimal threshold, decimal amount, int paymentId)
        {
            this.Enabled = enabled;
            this.Threshold = threshold;
            this.Amount = amount;
            this.PaymentId = paymentId;
        }

        public GuestAccountLocalAutoFunding(DataRow dr)
        {
            this.GuestAccountLocalId = int.Parse(dr["GuestAccountLocalID"].ToString());
            this.Enabled = bool.Parse(dr["Enabled"].ToString());
            this.Threshold = decimal.Parse(dr["Threshold"].ToString());
            this.Amount = decimal.Parse(dr["Amount"].ToString());
            this.PaymentId = int.Parse(dr["PaymentID"].ToString());
            this.LocationId = dr["Locationid"].ToString();
        }

        public int GuestAccountLocalId { get; set; }
        public bool Enabled { get; set; }
        public decimal Threshold { get; set; }
        public decimal Amount { get; set; }
        public int PaymentId { get; set; }
        public string LocationId { get; set; }

        public static void Disable(string companyCode, int guestAccountLocalId)
        {
            using (SqlConnection connection = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                using (SqlCommand command = new SqlCommand("GuestAccountLocalAutoFunding_Disable", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@GuestAccountLocalId", SqlDbType.Int) { Value = guestAccountLocalId });
                    command.Parameters.Add(new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier) { Value = Users.GetCurrentLoggedInUserId() });

                    try
                    {
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open();
                        }
                        command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
        }

        public static void SendDisabledEmail(GuestAccountLocal gal, GuestAccount ga, DateTime eventDate)
        {
            string accountNumber = gal.AccountNumber;
            accountNumber = accountNumber.PadLeft(4, '0');
            accountNumber = accountNumber.Substring(accountNumber.Length - 4);
            accountNumber = accountNumber.PadLeft(8, 'X');

            string emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Utilities.EmailTemplate.AutoFunding);
            string emailSubject = NEXTEP.Gateway.Common.Utilities.Messages.GetNotificationMessage("AutoFunding_EmailSubject");
            // may change back to the resx process for grabbing the string
            string emailMessage = $"On {eventDate.ToLongDateString()} auto-reload Account# {accountNumber} was disabled through myNEXTEP.";

            emailBody = emailBody.Replace("FIRSTNAME", ga.FirstName);
            emailBody = emailBody.Replace("LASTNAME", ga.LastName);
            emailBody = emailBody.Replace("MESSAGE", emailMessage);

            try
            {
                Utilities.Email.SendEmail(Utilities.Email.DefaultFromEmail, ga.Email, emailSubject, emailBody);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }

        public static void SendFailureEmail(GuestAccountLocal gal, GuestAccount ga, DateTime dateTimeAttempted, decimal amountAttempted)
        {
            string emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Utilities.EmailTemplate.AutoFunding);
            string emailSubject = Utilities.Messages.GetNotificationMessage("AutoFunding_EmailSubject");
            string message = Utilities.Messages.GetNotificationMessage("AutoFunding_FailureMessage");
            string accountNumber = gal.AccountNumber;
            accountNumber = accountNumber.PadLeft(4, '0');
            accountNumber = accountNumber.Substring(accountNumber.Length - 4);
            accountNumber = accountNumber.PadLeft(8, 'X');
            message = message.Replace("ACCOUNTNUMBER", accountNumber);
            message = message.Replace("DATE", dateTimeAttempted.ToLongDateString());
            message = message.Replace("AMOUNTATTEMPTED", amountAttempted.ToString("c"));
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

        public static void SendSuccessEmail(GuestAccountLocal gal, GuestAccount ga, decimal newBalance, decimal amountCharged, DateTime dateTime, decimal? surcharge = null)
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
    }
}
