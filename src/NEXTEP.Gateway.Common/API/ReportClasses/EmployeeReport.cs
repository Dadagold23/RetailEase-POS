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
    public class EmployeeReport : ReportClass
    {
        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            try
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

                rs.DataSetName = "OtherReports_EmployeeReport";
                rs.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_EmployeeReport", prm);

                //execute stored procedure
                return rs;
            }
            //TODO: BFM we even need this?
            catch
            {
                throw;
            }
        }
    }
}
