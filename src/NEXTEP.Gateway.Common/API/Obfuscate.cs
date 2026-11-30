using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Log;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API
{
    public class Obfuscate
    {
        public GuestAccount GuestAccount;
        public string CompanyId;
        public List<GuestAccountPhone> PhoneNumbersOnAccount;
        public int GuestAccountLocalId;

        public Obfuscate() { }

        public Obfuscate(GuestAccount guestAccount, string companyId, List<GuestAccountPhone> phoneNumbersOnAccount, string guestAccountLocalId)
        {
            GuestAccount = guestAccount;
            CompanyId = companyId;
            PhoneNumbersOnAccount = phoneNumbersOnAccount;
            GuestAccountLocalId = int.TryParse(guestAccountLocalId, out GuestAccountLocalId) ? GuestAccountLocalId : 0;
        }

        public void ObfuscateGuestAccount()
        {
            RemoveSavedPaymentMethods();
            GuestAccountDeletePhoneNumbers();
            GuestAccountLogin_Delete();
            DeleteGuestAccountFaceData();
            ObfuscateGuestAccountData();
            WriteObfuscationHistory();
        }
        private static void LogExceptionMessage(Exception ex, string friendlyMessage)
        {
            Logger.Publish(LogLevel.Informational, friendlyMessage);
            Logger.Publish(LogLevel.Informational, $"{ex.Message}");
            Logger.Publish(LogLevel.Informational, $"{ex.StackTrace}");
        }

        private void RemoveSavedPaymentMethods()
        {
            List<PaymentMethod> paymentMethodList = GuestAccount.GetAvailablePaymentMethods(LicensingUtility.LicenseKey, GuestAccount.OriginatingLocationId);
            foreach (PaymentMethod pm in paymentMethodList)
            {
                GuestAccount.RemovePaymentMethod(LicensingUtility.LicenseKey, GuestAccount.OriginatingLocationId, $"{pm.PaymentMethodId}", CompanyId);
            }
        }

        private void GuestAccountLogin_Delete()
        {
            try
            {
                string connectionString = Database.GetTransDBConnectionString(CompanyId);
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("dbo.GuestAccountLogin_Delete"))
                {
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@userName", SqlDbType.VarChar);
                    prm[0].Value = GuestAccount.Email;
                    SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, command.CommandText, prm);
                }
            }
            catch (Exception ex)
            {
                LogExceptionMessage(ex, "GuestAccountLogin_Delete(): Failed.");
            }
        }

        private void GuestAccountDeletePhoneNumbers()
        {
            foreach (GuestAccountPhone phone in PhoneNumbersOnAccount)
            {
                GuestAccount.RemovePhoneAndCommit(phone);
            }
        }
        
        public virtual GuestAccount ObfuscateGuestAccountData()
        {
            GuestAccount.Company = "*********";
            GuestAccount.FirstName = "*********";
            GuestAccount.LastName = "*********";
            GuestAccount.Email = null;
            //GuestAccount.ChangedAddresses = GuestAccount.Addresses;
            GuestAccount.ChangedAddresses = new List<GuestAccountAddress>();
            foreach(GuestAccountAddress address in GuestAccount.Addresses)
            {
                ObfuscateAddress(address);
            }
            GuestAccount.Notes = "*********";
            GuestAccount.DateOfBirth = DateTime.Parse(@"01/01/1900");
            GuestAccount.Gender = GenderType.Unknown;
            GuestAccount.Status = StatusType.Archived;
            GuestAccount.Save(GuestAccount.OriginatingLocationId, true);
            return GuestAccount;
        }

        private void ObfuscateAddress(GuestAccountAddress address)
        {
            address.Address1 = "*********";
            address.Address2 = "*********";
            address.City = "*********";
            address.State = "";
            address.PostalCode = "*********";
            GuestAccount.ChangedAddresses.Add(address);
        }

        private void WriteObfuscationHistory()
        {
            if (GuestAccountLocalId > 0)
            {
                GuestAccountLocalActivity.AddActivity(GuestAccount.CompanyCode, GuestAccountLocalId, GuestAccountLocalActivityType.AccountObfuscated, null, $"Guest account {GuestAccountLocalId} Obfuscated.", ActivitySourceType.UserInterface, null, null);
            }
            WriteObfuscationAuditToDatabase();
        }

        private void WriteObfuscationAuditToDatabase()
        {
            try
            {
                string connectionString = Database.GetTransDBConnectionString(CompanyId);
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("dbo.GuestAccountObfuscationLog_Insert"))
                {
                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@guestAccountNumber", SqlDbType.Int);
                    prm[0].Value = GuestAccount.GuestAccountId;
                    prm[1] = new SqlParameter("@obfuscatingUser", SqlDbType.VarChar);
                    prm[1].Value = Users.GetCurrentLoggedInUserId().ToString();
                    SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, command.CommandText, prm);
                }
            }
            catch (Exception ex)
            {
                LogExceptionMessage(ex, "WriteObfuscationAuditToDatabase()): Failed.");
            }
        }

        private void DeleteGuestAccountFaceData()
        {
            try
            {
                string connectionString = Database.GetTransDBConnectionString(CompanyId);
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("dbo.GuestAccountFace_Delete"))
                {
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@guestAccountId", SqlDbType.Int);
                    prm[0].Value = GuestAccount.GuestAccountId;
                    SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, command.CommandText, prm);
                }
            }
            catch (Exception ex)
            {
                LogExceptionMessage(ex, "GuestAccountFace_Delete(): Failed.");
            }
        }
    }
}
