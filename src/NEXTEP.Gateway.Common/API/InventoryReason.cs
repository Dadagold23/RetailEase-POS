using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API
{
    public enum InventoryReasons
    {
        Exception = 0,
        Reset = 1
    }

    public class InventoryReason
    {

        public static DataTable GetAllInventoryReasons(Locations location, InventoryReasons reason)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(location.CompanyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[0].Value = location.LocationIdentifier;
                prm[1] = new SqlParameter("@ReasonType", SqlDbType.Int);
                prm[1].Value = (int)reason;
                ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryReason_GetAll", prm);
                return ds.Tables[0];
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
