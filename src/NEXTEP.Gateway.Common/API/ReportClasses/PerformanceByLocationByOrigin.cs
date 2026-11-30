using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.ReportClasses
{
    public class PerformanceByLocationByOrigin : ReportClass
    {
        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            SqlParameter[] prm = new SqlParameter[3];
            prm[0] = new SqlParameter("@FromDateTime", SqlDbType.VarChar, 256);
            prm[0].Value = prms[0];
            prm[1] = new SqlParameter("@ToDateTime", SqlDbType.VarChar, 256);
            prm[1].Value = prms[1];
            prm[2] = new SqlParameter("@Locations", SqlDbType.Xml);
            prm[2].Value = prms[2];

            //make empty parameters dbnull
            SqlHelper.NullifyEmptyParameters(prm);

            ReportResults rs = new ReportResults();

            if (Settings.Format.ToLower() == "graph")
            {
                rs.DataSetName = "MultiStoreReports_PerformanceByLocationByOrigin";
                rs.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_PerformanceByLocationByOrigin", prm);
            }
            else
            {
                rs.DataSetName = "MultiStoreReports_PerformanceByLocationByOriginText";
                rs.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_PerformanceByLocationByOriginText", prm);
            }

            return rs;
        }
    }
}
