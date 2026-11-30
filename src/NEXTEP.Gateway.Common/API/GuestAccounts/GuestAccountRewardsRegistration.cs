using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Common.Enumerations;
using NEXTEP.Common;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    [Serializable]
    public class GuestAccountRewardsRegistration
    {
        public int GuestAccountId { get; set; }
        public int GuestAccountLocalId { get; set; }
        public string AccountNumber { get; set; }
        public int LocalTypeId { get; set; }
        public GuestAccountLocalUsageType UsageType { get; set; }
        public string OriginatingPhone { get; set; }
        public StatusType Status { get; set; }

        public GuestAccountRewardsRegistration(DataRow dr)
        {
            GuestAccountId = Convert.ToInt32(dr["GuestAccountId"]);

            GuestAccountLocalId = Convert.ToInt32(dr["GuestAccountLocalId"]);
            
            if (dr["AccountNumber"] != DBNull.Value)
            {
                AccountNumber = dr["AccountNumber"].ToString();
            }

            if (dr["LocalTypeId"] != DBNull.Value)
            {
                LocalTypeId = Convert.ToInt32(dr["LocalTypeId"]);
            }

            UsageType = (GuestAccountLocalUsageType)Convert.ToInt32(dr["UsageType"]);

            if (dr["OriginatingPhone"] != DBNull.Value)
            {
                OriginatingPhone = dr["OriginatingPhone"].ToString();
            }

            Status = (StatusType)Convert.ToInt32(dr["Status"]);
        }

        /// <summary>
        /// Return a list of guest accounts based on the account type and date
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="localTypeId"></param>
        /// <param name="lookupDate"></param>
        /// <returns></returns>
        public static List<GuestAccountRewardsRegistration> GetByTypeAndDate(string companyCode, int localTypeId, DateTime lookupDate)
        {
            List<GuestAccountRewardsRegistration> result = new List<GuestAccountRewardsRegistration>();
            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                DataSet ds = new DataSet();
                try
                {
                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                    prm[0].Value = localTypeId;
                    prm[1] = new SqlParameter("@LookupDate", SqlDbType.DateTime);
                    prm[1].Value = lookupDate;

                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_GetByTypeAndDate", prm);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            result.Add(new GuestAccountRewardsRegistration(dr));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return result;
        }

        /// <summary>
        /// Create and resend a rewards registration SMS
        /// </summary>
        /// <param name="companyIdentifier"></param>
        /// <param name="companyId"></param>
        /// <param name="locationId"></param>
        /// <param name="accountNumber"></param>
        /// <param name="guestAccountLocalId"></param>
        /// <param name="phone"></param>
        /// <param name="additionalMessageDetail"></param>
        public static void ResendRewardsRegistrationSMS(string companyIdentifier, string companyId, string locationId, string accountNumber, int guestAccountLocalId, string phone, string additionalMessageDetail)
        {
            try
            {
                string url = Common.Access.UrlShorten.CreateUrl(Common.Access.UrlShorten.UrlShortenUsageType.RewardsActivation, new Guid(companyId), guestAccountLocalId, accountNumber, new Guid(locationId));
                string message = "Rewards Sign Up: " + url;
                if (additionalMessageDetail != null && additionalMessageDetail.Length > 0)
                {
                    message = additionalMessageDetail + " - " + message;
                }

                Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"GuestAccountLocal - Rewards signup url resending to:  {phone}. GuestAccountLocalId: {guestAccountLocalId}, Url: { url}");
                SmsProvider sms = new SmsProvider();
                sms.SendSMS(phone, message);
                string connString = Database.GetTransDBConnectionString(companyId);
                WriteSmsToDatabase smsWriter = new WriteSmsToDatabase(locationId, SmsContext.ResendRewardRegistration, "Sent", string.Empty, connString);
                smsWriter.Save();
            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }
        }
    }
}
