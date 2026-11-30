using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalTypeGroup
    {
        public int GuestAccountLocalTypeGroupId { get; set; }
        public string Name { get; set; }
        
        public static bool Insert(string companyCode, string typeName)
        {
            bool result = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[0].Value = typeName;
                prm[1] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = Users.GetCurrentLoggedInUserId();
                
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeGroup_Create", prm);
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

        public static bool Update(string companyCode, int typeId, string typeName)
        {
            bool result = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@GuestAccountLocalTypeGroupId", SqlDbType.Int);
                prm[0].Value = typeId;
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 128);
                prm[1].Value = typeName;
                prm[2] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[2].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeGroup_Update", prm);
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

        public static bool Delete(string companyCode, int typeId)
        {
            bool result = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountLocalTypeGroupId", SqlDbType.Int);
                prm[0].Value = typeId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeGroup_Delete", prm);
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

        public static DataSet Search(string companyCode, GuestAccountLocalUsageType? usageType)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UsageType", SqlDbType.Int);
                if (usageType != null)
                {
                    prm[0].Value = (int)usageType.Value;
                }
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeGroup_Search", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

    }
}
