using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class InventoryClassArea
    {

        public enum SaveResults
        {
            Success = 0,
            DuplicateName = 1,
            Fail_Other = -1
        }

        private Guid _inventoryClassAreaId = Guid.Empty;
        private string _companyId;
        private string _locationIdentifier;
        private string _name;

	    public Guid InventoryClassAreaId
	    {
		    get { return _inventoryClassAreaId;}
		    set { _inventoryClassAreaId = value;}
	    }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

         public string LocationIdentifier
         {
             get { return _locationIdentifier; }
         }


        /// <summary>
        /// create a new item class for saving
        /// </summary>
         public InventoryClassArea(string companyId, string locationIdentifier)
         {
             _locationIdentifier = locationIdentifier;
             _companyId = companyId;
         }

        /// <summary>
        /// Retrieves the record with the given  class id and initialize this instance with.
        /// </summary>
        public InventoryClassArea(Guid inventoryClassAreaId, string companyId, string locationIdentifier)
        {
            _locationIdentifier = locationIdentifier;
            _companyId = companyId;
            _inventoryClassAreaId = inventoryClassAreaId;

            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@InventoryClassAreaId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryClassAreaId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClassArea_Get", prm);
                DataRow dr = ds.Tables[0].Rows[0];
                
                Name = dr["Name"].ToString();
            
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public SaveResults Save()
        {
            if (_inventoryClassAreaId == Guid.Empty)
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
                InventoryClassAreaId = Guid.NewGuid();
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@InventoryClassAreaId", SqlDbType.UniqueIdentifier);
                prm[0].Value = InventoryClassAreaId;
                
                prm[1] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[1].Value = _locationIdentifier;
                
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[2].Value = _name;
                prm[3] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;
                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = Users.GetCurrentLoggedInUserId();

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClassArea_Insert", prm);
                int ret = Convert.ToInt32(prm[3].Value);

                if (ret == 0)
                {
                    return SaveResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SaveResults.DuplicateName;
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
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@InventoryClassAreaId", SqlDbType.UniqueIdentifier);
                prm[0].Value = _inventoryClassAreaId;
                
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[1].Value = _name;
                prm[2] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[2].Direction = ParameterDirection.ReturnValue;
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();
                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClassArea_Update", prm);
                int ret = Convert.ToInt32(prm[3].Value);

                if (ret == 0)
                {
                    return SaveResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SaveResults.DuplicateName;
                    }
                    return SaveResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static SaveResults DeleteInventoryClassArea(Guid inventoryClassAreaId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@InventoryClassAreaId", SqlDbType.UniqueIdentifier);
                prm[0].Value = inventoryClassAreaId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "InventoryClassArea_Delete", prm);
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
                catch(Exception ex)
            {
                   Logger.Publish(ex);
                    return SaveResults.Fail_Other;
                }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable GetAllInventoryClassAreas(string companyId, string locationIdentifier, string searchString)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@SearchString", SqlDbType.VarChar, 50);
                prm[1].Value = searchString;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryClassArea_Search", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
