using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class Diagnostics
    {
        public static DataSet GetDeviceDiagnosticSummaries(Guid companyId, Guid locationId, DateTime startDate, DateTime endDate)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = locationId;
                prm[2] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[2].Value = startDate;
                prm[3] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[3].Value = endDate;

                return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "DiagnosticSummaryOfDevices", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataSet GetDiagnosticAlertsByDevice(Guid companyId, Guid locationId, DateTime startDate, DateTime endDate, string pcid)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = locationId;
                prm[2] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[2].Value = startDate;
                prm[3] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[3].Value = endDate;
                prm[4] = new SqlParameter("@Pcid", SqlDbType.VarChar);
                prm[4].Value = pcid;

                return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "DiagnosticAlertsByDevice", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

    }
}
