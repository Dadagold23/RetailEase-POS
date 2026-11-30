using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    [Serializable]
    public class GuestAccountLocalActivity
    {
        internal string CompanyCode { get; set; }
        internal int GuestAccountLocalId { get; set; }
        internal GuestAccountLocalActivityType  GuestAccountLocalActivityType { get; set; }
        internal decimal? Amount { get; set; }
        internal string Notes { get; set; }
        internal ActivitySourceType ActivitySourceType { get; set; }
        internal Guid? OrderTenderId { get; set; }
        internal Guid? CreditCardLogId { get; set; }
        internal int? GuestAccountLocalTypeLocationJobResultId { get; set; }
        internal bool FromAutoFund { get; set; }
        internal Guid? LocationId { get; set; }

        public GuestAccountLocalActivity()
        {

        }

        public GuestAccountLocalActivity(string companyCode, int guestAccountLocalId, GuestAccountLocalActivityType activityType, decimal? amount, string notes, ActivitySourceType sourceType, Guid? orderTenderId, Guid? creditCardLogId, int? guestAccountLocalTypeLocationJobResultId = null, bool fromAutoFund = false, Guid? LocationId=null)
        {
            this.CompanyCode = companyCode;
            this.GuestAccountLocalId = guestAccountLocalId;
            this.GuestAccountLocalActivityType = activityType;
            this.Amount = amount;
            this.Notes = notes;
            this.ActivitySourceType = sourceType;
            this.OrderTenderId = orderTenderId;
            this.GuestAccountLocalTypeLocationJobResultId = guestAccountLocalTypeLocationJobResultId;
            this.FromAutoFund = fromAutoFund;
            this.LocationId = LocationId;
        }
        /// <summary>
        /// logs activity against the given chargeable local account
        /// </summary>
        public static int AddActivity(string companyCode, int guestAccountLocalId, GuestAccountLocalActivityType activity, 
                            decimal? amount, string notes, ActivitySourceType sourceType,
                            Guid? orderTenderId, Guid? creditCardLogId, int? guestAccountLocalTypeLocationJobResultId = null, bool fromAutoFund = false, Guid? locationId=null,
                            int? voucherId = null)
        {
            int guestAccoutLocalActivityId = 0;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;

                prm[1] = new SqlParameter("@ActivityType", SqlDbType.VarChar, 50);
                prm[1].Value = (int)activity;

                prm[2] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[2].Value = Users.GetCurrentLoggedInUserId();

                prm[3] = new SqlParameter("@Amount", SqlDbType.Money);
                if (amount != null)
                {
                    prm[3].Value = amount;
                }

                prm[4] = new SqlParameter("@Notes", SqlDbType.VarChar, 512);
                prm[4].Value = notes;

                prm[5] = new SqlParameter("@Source", SqlDbType.Int);
                prm[5].Value = (int)sourceType;

                prm[6] = new SqlParameter("@OrderTenderId", SqlDbType.UniqueIdentifier);
                if (orderTenderId != null)
                {
                    prm[6].Value = orderTenderId.Value;
                }

                prm[7] = new SqlParameter("@CreditCardLogId", SqlDbType.UniqueIdentifier);
                if (creditCardLogId != null)
                {
                    prm[7].Value = creditCardLogId.Value;
                }

                prm[8] = new SqlParameter("@GuestAccountLocalTypeLocationJobResultId", SqlDbType.Int);
                if (guestAccountLocalTypeLocationJobResultId.HasValue)
                {
                    prm[8].Value = guestAccountLocalTypeLocationJobResultId.Value;
                }

                prm[9] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                if (locationId!=null)
                {
                    prm[9].Value = locationId.Value;
                }

                prm[10] = new SqlParameter("@VoucherId", SqlDbType.Int);
                if (voucherId != null)
                {
                    prm[10].Value = voucherId.Value;
                }

                guestAccoutLocalActivityId = (int)SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalActivity_Create", prm);

                //SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalActivity_Create", prm);
            }
            finally
            {
                sqlConn.Close();
            }

            //if (!fromAutoFund)
            //{
            //    GuestAccountLocal.EvaluateAutoFunding(guestAccountLocalId, (int)activity, companyCode, false);
            //}

            return guestAccoutLocalActivityId;
        }

        public static int AddActivity_RewardPointsReset(string companyCode, int guestAccountLocalId, GuestAccountLocalActivityType activity,
                            decimal? resetAmount, string notes, ActivitySourceType sourceType, Guid? orderTenderId, Guid? creditCardLogId,
                            int? guestAccountLocalTypeLocationJobResultId = null, bool fromAutoFund = false, Guid? locationId=null)
        {
            int guestAccoutLocalActivityId = 0;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[10];

                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;

                prm[1] = new SqlParameter("@ActivityType", SqlDbType.VarChar, 50);
                prm[1].Value = (int)activity;

                prm[2] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[2].Value = Users.GetCurrentLoggedInUserId();

                prm[3] = new SqlParameter("@RewardPoints", SqlDbType.Money);
                if (resetAmount != null)
                {
                    prm[3].Value = resetAmount;
                }

                prm[4] = new SqlParameter("@Notes", SqlDbType.VarChar, 512);
                prm[4].Value = notes;

                prm[5] = new SqlParameter("@Source", SqlDbType.Int);
                prm[5].Value = (int)sourceType;

                prm[6] = new SqlParameter("@OrderTenderId", SqlDbType.UniqueIdentifier);
                if (orderTenderId != null)
                {
                    prm[6].Value = orderTenderId.Value;
                }

                prm[7] = new SqlParameter("@CreditCardLogId", SqlDbType.UniqueIdentifier);
                if (creditCardLogId != null)
                {
                    prm[7].Value = creditCardLogId.Value;
                }

                prm[8] = new SqlParameter("@GuestAccountLocalTypeLocationJobResultId", SqlDbType.Int);
                if (guestAccountLocalTypeLocationJobResultId.HasValue)
                {
                    prm[8].Value = guestAccountLocalTypeLocationJobResultId.Value;
                }

                prm[9] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                if (locationId != null)
                {
                    prm[9].Value = locationId.Value;
                }

                guestAccoutLocalActivityId = (int)SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalActivity_ResetRewardPoints", prm);

                //SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalActivity_ResetRewardPoints", prm);
            }
            finally
            {
                sqlConn.Close();
            }

            //if (!fromAutoFund)
            //{
            //    //GuestAccountLocal.EvaluateAutoFunding(guestAccountLocalId, (int)activity, companyCode, false);
            //}

            return guestAccoutLocalActivityId;
        }

        /// <summary>
        /// searches for activity against a given guest account
        /// </summary>
        public static DataTable SearchActivity(string companyCode, DateTime? startDate, DateTime? endDate, int guestAccountLocalId)
        {

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;

                prm[1] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[1].Value = startDate;

                prm[2] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[2].Value = endDate;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalActivity_Search", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
