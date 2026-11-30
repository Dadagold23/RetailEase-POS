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
    public class DisabledMenus : ReportClass
    {
        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            SqlParameter[] prm = new SqlParameter[1];
            prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 256);
            prm[0].Value = prms[0];

            //make empty parameters dbnull
            SqlHelper.NullifyEmptyParameters(prm);

            ReportResults rs = new ReportResults();

            rs.DataSetName = "TextReports_DisabledMenus";
            rs.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_DisabledMenus", prm);

            return rs;
        }
    }
}
