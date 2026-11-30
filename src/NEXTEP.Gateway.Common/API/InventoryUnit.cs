using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class InventoryUnit
    {
        private string _name;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }


        private string _plural;

        public string Plural
        {
            get { return _plural; }
            set { _plural = value; }
        }

        private int _inventoryUnitId;

        public int InventoryUnitId
        {
            get { return _inventoryUnitId; }
            set { _inventoryUnitId = value; }
        }
        

        public InventoryUnit(DataRowView dr)
        {
            Name = dr["Name"].ToString();
            Plural = dr["Plural"].ToString();
            InventoryUnitId = Convert.ToInt32(dr["InventoryUnitId"]);
        }



        public static DataSet GetUnitsByLocation(string companyId, string locationIdentifier)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryUnit_GetForLocation", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /*
        public static string GetUnitName(string companyId, string locationIdentifier, int unitId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@UnitId", SqlDbType.Int);
                prm[1].Value = unitId;
                return SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "InventoryUnit_GetName", prm).ToString();
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                sqlConn.Close();
            }
        }*/

    }
}
