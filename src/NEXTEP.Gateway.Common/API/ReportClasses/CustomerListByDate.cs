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
    public class CustomerListByDate : ReportClass
    {
        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            SqlParameter[] prm = new SqlParameter[2];
            prm[0] = new SqlParameter("@StartDate", SqlDbType.DateTime);
            prm[0].Value = prms[0];
            prm[1] = new SqlParameter("@EndDate", SqlDbType.DateTime);
            prm[1].Value = prms[1];

                
            //make empty parameters dbnull
            SqlHelper.NullifyEmptyParameters(prm);

            ReportResults rs = new ReportResults();

            rs.DataSetName = "OtherReports_CustomerListByDate";
            rs.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_CustomerListByDate", prm);

            return rs;
        }
    }
}
