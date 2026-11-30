using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.ReportClasses
{
    public class SystemSummaryReport : ReportClass
    {
        public override ReportResults Init(SqlConnection sqlConnection, string[] prms)
        {
            SqlParameter[] prm = new SqlParameter[4];
            prm[0] = new SqlParameter("@FromDateTime", SqlDbType.VarChar, 256);
            prm[0].Value = prms[0];
            prm[1] = new SqlParameter("@ToDateTime", SqlDbType.VarChar, 256);
            prm[1].Value = prms[1];
            prm[2] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 256);
            prm[2].Value = prms[2];
            prm[3] = new SqlParameter("@ShowDetails", SqlDbType.Bit);
            prm[3].Value = prms[3];

            // Make empty parameters DbNull.
            SqlHelper.NullifyEmptyParameters(prm);

            ReportResults rs = new ReportResults();

            rs.DataSetName = "TextReports_SystemSummaryReport";
            rs.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_SystemSummaryReport", prm);

            return rs;
        }
    }
}
