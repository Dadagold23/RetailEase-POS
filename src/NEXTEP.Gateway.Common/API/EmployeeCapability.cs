using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class EmployeeCapability
    {
        public static DataSet GetAllCapabilities(string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "EmployeeCapability_GetAll", null);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
