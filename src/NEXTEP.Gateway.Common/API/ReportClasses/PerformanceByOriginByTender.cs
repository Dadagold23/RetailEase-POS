using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.ReportClasses
{
    public class PerformanceByOriginByTender : ReportClass
    {
        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            SqlParameter[] prm = new SqlParameter[4];
            prm[0] = new SqlParameter("@FromDateTime", SqlDbType.VarChar, 256);
            prm[0].Value = prms[0];
            prm[1] = new SqlParameter("@ToDateTime", SqlDbType.VarChar, 256);
            prm[1].Value = prms[1];
            prm[2] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 256);
            prm[2].Value = prms[2];
            prm[3] = new SqlParameter("@ShowVoidsAndRefunds", SqlDbType.Bit);
            prm[3].Value = prms[3];

            //make empty parameters dbnull
            SqlHelper.NullifyEmptyParameters(prm);

            ReportResults rs = new ReportResults();

            if (Settings.Format.ToLower() == "graph")
            {
                rs.DataSetName = "OriginReports_PerformanceByOriginByTender";
                rs.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_PerformanceByOriginByTender", prm);
            }
            else
            {
                rs.DataSetName = "OriginReports_PerformanceByOriginByTenderText";
                rs.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_PerformanceByOriginByTenderText", prm);
            }

            return rs;
        }
    }
}
