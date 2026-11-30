using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalItemActivity
    {
        public static void AddUpdateItemActivity(string companyCode, int guestAccountLocalId, string specifiedId, int purchasedQuantity, DateTime PurchaseDate, DateTime startDate)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;

                prm[1] = new SqlParameter("@SpecifiedId", SqlDbType.VarChar, 128);
                prm[1].Value = specifiedId;

                prm[2] = new SqlParameter("@PurchasedQuantity", SqlDbType.Int);
                prm[2].Value = purchasedQuantity;

                prm[3] = new SqlParameter("@PurchaseDate", SqlDbType.Date);
                prm[3].Value = PurchaseDate.ToShortDateString();

                prm[4] = new SqlParameter("@StartDate", SqlDbType.Date);
                prm[4].Value = startDate;

                SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalItemActivity_AddUpdate", prm);

            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void RedeemItemActivityReward(string companyCode, int guestAccountLocalId, string specifiedId, int purchasedQuantity, DateTime startDate)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;

                prm[1] = new SqlParameter("@SpecifiedId", SqlDbType.VarChar, 128);
                prm[1].Value = specifiedId;

                prm[2] = new SqlParameter("@PurchaseQuantityRedeemed", SqlDbType.Int);
                prm[2].Value = purchasedQuantity;

                prm[3] = new SqlParameter("@StartDate", SqlDbType.Date);
                prm[3].Value = startDate;

                SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalItemActivity_RedeemReward", prm);

            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable GetRedeemableItem(string companyCode, int guestAccountLocalId, string specifiedId, int purchasedThreshold, DateTime startDate)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;

                prm[1] = new SqlParameter("@SpecifiedId", SqlDbType.VarChar, 128);
                prm[1].Value = specifiedId;

                prm[2] = new SqlParameter("@PurchaseQuantityThreshold", SqlDbType.Int);
                prm[2].Value = purchasedThreshold;

                prm[3] = new SqlParameter("@StartDate", SqlDbType.Date);
                prm[3].Value = startDate;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalItemActivity_GetSpecificRedeemable", prm);

                return ds.Tables[0];

            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
