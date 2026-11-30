using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalTypeLocationPriceLevel
    {
        
        public static DataTable Search(string companyCode, int localTypeId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = localTypeId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeLocationPriceLevel_Search", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void Delete(int guestAccountLocalTypeLocationPriceLevelId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountLocalTypeLocationPriceLevelId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalTypeLocationPriceLevelId;
               
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeLocationPriceLevel_Delete", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void Insert(string locationId, string priceLevel, int localTypeId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                prm[1] = new SqlParameter("@PriceLevel", SqlDbType.VarChar, 50);
                prm[1].Value = priceLevel;
                prm[2] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[2].Value = localTypeId;
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeLocationPriceLevel_Create", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
