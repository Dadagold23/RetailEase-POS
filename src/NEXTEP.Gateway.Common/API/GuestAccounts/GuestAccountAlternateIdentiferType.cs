using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountAlternateIdentiferType
    {
        public int GuestAccountAlternateIdentifierTypeId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }


        public static bool Insert(string companyCode, string typeName)
        {
            bool result = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@Name", SqlDbType.VarChar, 128);
                prm[0].Value = typeName;
                prm[1] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = Users.GetCurrentLoggedInUserId();
                
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountIdentifierType_Create", prm);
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

        public static bool Update(string companyCode, int typeId, string typeName, bool isActive)
        {
            bool result = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@GuestAccountIdentifierTypeId", SqlDbType.Int);
                prm[0].Value = typeId;
                prm[1] = new SqlParameter("@IsActive", SqlDbType.Bit);
                prm[1].Value = isActive;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 128);
                prm[2].Value = typeName;
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountIdentifierType_Update", prm);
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
                prm[0] = new SqlParameter("@GuestAccountIdentifierTypeId", SqlDbType.Int);
                prm[0].Value = typeId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountIdentifierType_Delete", prm);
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

        public static DataSet Search(string companyCode)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountIdentifierType_Search", null);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

    }
}
