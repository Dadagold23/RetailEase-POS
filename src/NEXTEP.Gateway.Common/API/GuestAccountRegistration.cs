using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountRegistration
    {

        public string Identifier { get; set; }
        public int GuestAccountId { get; set; }
        public GuestAccountRegistration(string identifier, int guestAccountId)
        {
            GuestAccountId = guestAccountId;
        }
        public static DataTable GetRegistrationCode(string companyCode, int guestAccountId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            DataTable dt = null;
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = guestAccountId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountRegistrationCode_Get", prm);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return dt;
        }
        public static bool Insert(string companyCode, int guestAccountId, string regCode)
        {
            bool result = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = guestAccountId;
                prm[1] = new SqlParameter("@RegCode", SqlDbType.VarChar, 6);
                prm[1].Value = regCode;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountRegistrationCode_Create", prm);
                result = true;
            }
            catch (SqlException ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static bool Delete(string companyCode, int guestAccountId, string regCode)
        {
            bool result = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = guestAccountId;
                prm[1] = new SqlParameter("@RegCode", SqlDbType.VarChar, 6);
                prm[1].Value = regCode;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountRegistrationCode_Delete", prm);
                result = true;
            }
            catch (SqlException ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

    }
}
