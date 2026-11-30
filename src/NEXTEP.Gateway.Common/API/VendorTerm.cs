using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class VendorTerm
    {

        public enum SaveResults
        {
            Success = 0,
            DuplicateTerm = 1,
            Fail_Other = -1
        }

        
        public Guid VendorTermId { get; set; }

        public string VendorTermText { get; set; }

        public string LocationMasterId  { get; set; }

        public string CompanyId { get; set; }

        public string LastChangedUser { get; set; }

        /// <summary>
        /// create a new item class for saving
        /// </summary>
        public VendorTerm(string companyId, string locationMasterId)
        {
            LocationMasterId = locationMasterId;
            CompanyId = companyId;
        }

        /// <summary>
        /// Retrieves the record with the given  class id and initialize this instance with.
        /// </summary>
        public VendorTerm(Guid vendorTermId, string companyId, string locationMasterId)
        {
            LocationMasterId = locationMasterId;
            CompanyId = companyId;
            VendorTermId = vendorTermId;

            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@VendorTermId", SqlDbType.UniqueIdentifier);
                prm[0].Value = vendorTermId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "VendorTerm_Get", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                VendorTermText = dr["VendorTerm"].ToString();

            }
            finally
            {
                sqlConn.Close();
            }
        }

        public SaveResults Save()
        {
            if (VendorTermId == Guid.Empty)
            {
                return Insert();
            }
            else
            {
                return Update();
            }
        }

        private SaveResults Insert()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@VendorTerm", SqlDbType.VarChar, 128);
                prm[0].Value = VendorTermText;

                prm[1] = new SqlParameter("@LocationMasterId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(LocationMasterId);

                prm[2] = new SqlParameter("@LastChangedDate", SqlDbType.DateTime);
                prm[2].Value = System.DateTime.Now;

                prm[3] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[3].Value = new Guid(LastChangedUser);

                prm[4] = new SqlParameter("@VendorTermId", SqlDbType.UniqueIdentifier);
                prm[4].Direction = ParameterDirection.Output;

                prm[5] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[5].Direction = ParameterDirection.ReturnValue;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "VendorTerm_Add", prm);
                int ret = Convert.ToInt32(prm[5].Value);

                if (ret == 0)
                {
                    return SaveResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SaveResults.DuplicateTerm;
                    }
                    return SaveResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private SaveResults Update()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(CompanyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@VendorTerm", SqlDbType.VarChar, 128);
                prm[0].Value = VendorTermText;

                prm[1] = new SqlParameter("@LastChangedDate", SqlDbType.DateTime);
                prm[1].Value = System.DateTime.Now;

                prm[2] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[2].Value = new Guid(LastChangedUser);

                prm[3] = new SqlParameter("@VendorTermId", SqlDbType.UniqueIdentifier);
                prm[3].Value = VendorTermId;

                prm[4] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[4].Direction = ParameterDirection.ReturnValue;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "VendorTerm_Update", prm);
                int ret = Convert.ToInt32(prm[4].Value);

                if (ret == 0)
                {
                    return SaveResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SaveResults.DuplicateTerm;
                    }
                    return SaveResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static SaveResults Delete(Guid vendorTermId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@VendorTermId", SqlDbType.UniqueIdentifier);
                prm[0].Value = vendorTermId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "VendorTerm_Delete", prm);
                int ret = Convert.ToInt32(prm[1].Value);

                if (ret == 0)
                {
                    return SaveResults.Success;
                }
                else
                {
                    return SaveResults.Fail_Other;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return SaveResults.Fail_Other;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable GetAllVendorTerms(string companyId, Guid locationMasterId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationMasterId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationMasterId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "VendorTerm_GetAll", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
