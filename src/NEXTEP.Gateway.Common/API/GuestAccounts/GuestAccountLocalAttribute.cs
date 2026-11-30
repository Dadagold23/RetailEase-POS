using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    [Serializable]
    public class GuestAccountLocalAttribute
    {
        public int GuestAccountLocalAttributeId { get; set; }
        public int GuestAccountLocalId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public DateTime InsertDate { get; set; }

        public static DatabaseSPResult Insert(string companyCode, int guestAccountLocalId, string attributeName, string attributeValue)
        {
            DatabaseSPResult result = DatabaseSPResult.FailureUnknown;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[1].Value = attributeName;
                prm[2] = new SqlParameter("@Value", SqlDbType.VarChar, 256);
                prm[2].Value = attributeValue;
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalAttribute_Create", prm);
                result = DatabaseSPResult.Success;
            }
            catch (SqlException ex)
            {
                Logger.Publish(ex);
                if (ex.Number == 2627)
                {
                    //Duplicate Attribute - Violation of Unique Constraint
                    result = DatabaseSPResult.UniqueConstraintViolation;
                }
                else
                {
                    result = DatabaseSPResult.FailureUnknown;
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static bool Update(string companyCode, int guestAccountLocalId, int guestAccountLocalAttributelId, string attributeName, string attributeValue)
        {
            bool result = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@GuestAccountLocalAttributeId", SqlDbType.Int);
                prm[1] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[3] = new SqlParameter("@Value", SqlDbType.VarChar, 256);
                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);

                prm[0].Value = guestAccountLocalAttributelId;
                prm[1].Value = guestAccountLocalId;
                prm[2].Value = attributeName;
                prm[3].Value = attributeValue;
                prm[4].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalAttribute_Update", prm);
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

        public static bool Delete(string companyCode, int guestAccountLocalId, int guestAccountLocalAttributeId, string attributeName, string attributeValue)
        {
            bool result = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@GuestAccountLocalAttributeId", SqlDbType.Int);
                prm[1] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[3] = new SqlParameter("@Value", SqlDbType.VarChar, 256);

                prm[0].Value = guestAccountLocalAttributeId;
                prm[1].Value = guestAccountLocalId;
                prm[2].Value = attributeName;
                prm[3].Value = attributeValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalAttribute_Delete", prm);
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

        public static bool Save(GuestAccountLocalAttribute attribute, string companyCode, int guestAccountLocalId)
        {
            bool result = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[1].Value = attribute.Name;
                prm[2] = new SqlParameter("@Value", SqlDbType.VarChar, 256);
                prm[2].Value = attribute.Value;
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId();
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalAttribute_Save", prm);

                result = true;
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static DataTable Search(string companyCode, int guestAccountLocalId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalAttribute_Search", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }

    public enum DatabaseSPResult
    {
        Success = 1,
        FailureUnknown = 2,
        UniqueConstraintViolation =3
    }
}
