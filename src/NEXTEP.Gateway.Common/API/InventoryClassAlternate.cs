using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class InventoryClassAlternate
    {

        public enum SaveResults
        {
            Success = 0,
            DuplicateAlternate = 1,
            AlternateRequired = 2,
            Fail_Other = -1
        }

        private Guid _inventoryClassAlternateId = Guid.Empty;
        private Guid _inventoryClassId;
        private string _companyId;
        private string _inventoryClassAlternateValue;
        private string _inventoryClassAlternateDescription;

        public Guid InventoryClassAlternateId
        {
            get { return _inventoryClassAlternateId; }
            set { _inventoryClassAlternateId = value; }
        }

        public Guid InventoryClassId
        {
            get { return _inventoryClassId; }
            set { _inventoryClassId = value; }
        }

        public string InventoryClassAlternateValue
        {
            get { return _inventoryClassAlternateValue; }
            set { _inventoryClassAlternateValue = value; }
        }

        public string InventoryClassAlternateDescription
        {
            get { return _inventoryClassAlternateDescription; }
            set { _inventoryClassAlternateDescription = value; }
        }



        public string CompanyId
        {
            get { return _companyId; }
        }


        /// <summary>
        /// create a new item class for saving
        /// </summary>
        public InventoryClassAlternate(Guid inventoryClassId, string companyId)
        {
            _inventoryClassId = inventoryClassId;
            _companyId = companyId;
        }

        /// <summary>
        /// Retrieves the record with the given  class id and initialize this instance with.
        /// </summary>
        public InventoryClassAlternate(Guid inventoryClassId, Guid inventoryClassAlternateId, string companyId)
        {
            _companyId = companyId;
            _inventoryClassId = inventoryClassId;
            _inventoryClassAlternateId = inventoryClassAlternateId;

            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@InventoryClassAlternateId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryClassAlternateId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClassAlternate_Get", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                InventoryClassAlternateValue = dr["InventoryClassAlternateValue"].ToString();
                InventoryClassAlternateDescription = dr["InventoryClassAlternateDescription"].ToString();

            }
            finally
            {
                sqlConn.Close();
            }
        }

        public SaveResults Save()
        {
            if (_inventoryClassAlternateValue == null || _inventoryClassAlternateValue.Length == 0)
            {
                return SaveResults.AlternateRequired;   
            }
            if (_inventoryClassAlternateId == Guid.Empty)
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
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);

            try
            {
                InventoryClassAlternateId = Guid.NewGuid();
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = InventoryClassId;

                prm[1] = new SqlParameter("@InventoryClassAlternateValue", SqlDbType.VarChar, 100);
                prm[1].Value = _inventoryClassAlternateValue;

                prm[2] = new SqlParameter("@InventoryClassAlternateDescription", SqlDbType.VarChar, 200);
                prm[2].Value = _inventoryClassAlternateDescription;

                prm[3] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;

                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = Users.GetCurrentLoggedInUserId();

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClassAlternates_Insert", prm);
                int ret = Convert.ToInt32(prm[3].Value);

                if (ret == 0)
                {
                    return SaveResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SaveResults.DuplicateAlternate;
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
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@InventoryClassAlternateId", SqlDbType.UniqueIdentifier);
                prm[0].Value = _inventoryClassAlternateId;
                prm[1] = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                prm[1].Value = InventoryClassId;
                prm[2] = new SqlParameter("@InventoryClassAlternateValue", SqlDbType.VarChar, 50);
                prm[2].Value = _inventoryClassAlternateValue;
                prm[3] = new SqlParameter("@InventoryClassAlternateDescription", SqlDbType.VarChar, 200);
                prm[3].Value = _inventoryClassAlternateDescription;

                prm[4] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[4].Direction = ParameterDirection.ReturnValue;
                prm[5] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[5].Value = Users.GetCurrentLoggedInUserId();

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClassAlternates_Update", prm);
                int ret = Convert.ToInt32(prm[4].Value);

                if (ret == 0)
                {
                    return SaveResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SaveResults.DuplicateAlternate;
                    }
                    return SaveResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static SaveResults DeleteInventoryClassAlternate(Guid inventoryClassAlternateId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@InventoryClassAlternateId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryClassAlternateId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClassAlternates_Delete", prm);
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

        public static DataTable GetAllInventoryClassAlternates(Guid inventoryClassId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@inventoryClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryClassId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClassAlternates_Search", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
