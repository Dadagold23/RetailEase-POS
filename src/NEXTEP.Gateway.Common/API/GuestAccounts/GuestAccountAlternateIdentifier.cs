using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountAlternateIdentifier
    {
        public GuestAccountAlternateIdentiferType AlternateIdentifierType { get; set; }
        public string Identifier { get; set; }
        public int GuestAccountId { get; set; }
        public int GuestAccountAlternateIdentifierId { get; set; }


        public GuestAccountAlternateIdentifier(int guestAccountId)
        {
            GuestAccountId = guestAccountId;
        }

        public GuestAccountAlternateIdentifier(DataRow dr, int guestAccountId)
        {
            GuestAccountId = guestAccountId;

            Identifier = dr["Identifier"].ToString();
            GuestAccountAlternateIdentifierId = Convert.ToInt32(dr["GuestAccountAlternateIdentifierId"]);

            AlternateIdentifierType = new GuestAccountAlternateIdentiferType();

            AlternateIdentifierType.GuestAccountAlternateIdentifierTypeId = Convert.ToInt32(dr["GuestAccountIdentifierTypeId"]);
            AlternateIdentifierType.Name = dr["TypeName"].ToString();
        }

        public void Save(string companyCode)
        {
            if (GuestAccountAlternateIdentifierId > 0)
            {
                Update(companyCode); 
            }
            else
            {
                Insert(companyCode);
            }
        }

        private void Insert(string companyCode)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = GuestAccountId;

                prm[1] = new SqlParameter("@Identifier", SqlDbType.VarChar, 128);
                prm[1].Value = Identifier;

                prm[2] = new SqlParameter("@GuestAccountIdentifierTypeId", SqlDbType.Int);
                prm[2].Value = AlternateIdentifierType.GuestAccountAlternateIdentifierTypeId;
                
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountAlternateIdentifier_Create", prm);
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("UNIQUE KEY"))
                {
                    throw new Common.Exceptions.BusinessRuleException("Associated ID's must be unique by  type");
                }
                else
                {
                    throw;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private void Update(string companyCode)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@GuestAccountAlternateIdentifierId", SqlDbType.Int);
                prm[0].Value = GuestAccountAlternateIdentifierId;

                prm[1] = new SqlParameter("@Identifier", SqlDbType.VarChar, 128);
                prm[1].Value = Identifier;

                prm[2] = new SqlParameter("@GuestAccountIdentifierTypeId", SqlDbType.Int);
                prm[2].Value = AlternateIdentifierType.GuestAccountAlternateIdentifierTypeId;

                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountAlternateIdentifier_Update", prm);
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("UNIQUE KEY"))
                {
                    throw new Common.Exceptions.BusinessRuleException("Associated ID's must be unique by  type");
                }
                else
                {
                    throw;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public static void Delete(string companyCode, int guestAccountAlternateIdentifierId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountAlternateIdentifierId", SqlDbType.Int);
                prm[0].Value = guestAccountAlternateIdentifierId;
               
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountAlternateIdentifier_Delete", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }
        /// <summary>
        /// Imports Alternate Identifier accounts based on identifier type, guest Identifier name and a guest account id
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="guestAccountAlternateIdentifierId"></param>
        public static void Import(string companyCode, string identifier, int guestAccountId, string guestAccountIdentifierType)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@Identifier", SqlDbType.VarChar, 128);
                prm[1] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[2] = new SqlParameter("@GuestAccountIdentifierIdType", SqlDbType.VarChar, 128);
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = identifier;
                prm[1].Value = guestAccountId;
                prm[2].Value = guestAccountIdentifierType;
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountAlternateIdentifier_Import", prm);

            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("This associated account type does not exist."))
                {
                    var associatedTypeName = ex.Message.Substring(ex.Message.IndexOf("("));
                    throw new Common.Exceptions.BusinessRuleException($"The associated account type {associatedTypeName} must be created before assigning it to a guest account.");
                }
                else
                {
                    throw;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable SearchForGuest(string companyCode, int guestAccountId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = guestAccountId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountAlternateIdentifier_Search", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
