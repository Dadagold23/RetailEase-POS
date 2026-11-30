using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class AccountType
    {

        public static DataSet Search(string companyId, string name, bool? isActive)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "AccountType_Search", null);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static bool Delete(int accountTypeId, string companyId)
        {
            bool result = false;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@AccountTypeId", SqlDbType.Int);
                prm[0].Value = accountTypeId;
                
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "AccountType_Delete", prm);
                result = true;
            }
            catch(SqlException ex)
            {
                result = false;
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static bool Update(int accountTypeId, string name, bool isActive, string companyId)
        {
            bool result = false;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@AccountTypeId", SqlDbType.Int);
                prm[0].Value = accountTypeId;
                prm[1] = new SqlParameter("@IsActive", SqlDbType.Bit);
                prm[1].Value = isActive;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[2].Value = name;
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "AccountType_Update", prm);
                result = true;
            }
            catch (SqlException ex)
            {
                result = false;
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }


        public static bool Insert(string name, bool isActive, string companyId)
        {
            bool result = false;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[0].Value = name;
                prm[1] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "AccountType_Create", prm);
                result = true;
            }
            catch (SqlException ex)
            {
                result = false;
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
