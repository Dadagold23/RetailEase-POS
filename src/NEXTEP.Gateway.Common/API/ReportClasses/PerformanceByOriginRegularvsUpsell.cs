using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.ReportClasses
{
    public class PerformanceByOriginRegularvsUpsell : ReportClass 
    {
        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            SqlParameter[] prm = new SqlParameter[3];
            prm[0] = new SqlParameter("@FromDateTime", SqlDbType.VarChar, 256);
            prm[0].Value = prms[0];
            prm[1] = new SqlParameter("@ToDateTime", SqlDbType.VarChar, 256);
            prm[1].Value = prms[1];
            prm[2] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 256);
            prm[2].Value = prms[2];

            //make empty parameters dbnull
            SqlHelper.NullifyEmptyParameters(prm);

            ReportResults rs = new ReportResults();

            if (Settings.Format.ToLower() == "graph")
            {
                rs.DataSetName = "OriginReports_PerformanceByOriginRegularvsUpsell";
                rs.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_PerformanceByOriginRegularvsUpsell", prm);
            }
            else
            {
                rs.DataSetName = "OriginReports_PerformanceByOriginRegularvsUpsellText";
                rs.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_PerformanceByOriginRegularvsUpsellText", prm);
            }

            return rs;
        }
    }
}
