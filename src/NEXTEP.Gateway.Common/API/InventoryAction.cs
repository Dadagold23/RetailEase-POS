using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class InventoryAction
    {
        public static DataSet GetAllActions(string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "InventoryAction_GetAll", null);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
