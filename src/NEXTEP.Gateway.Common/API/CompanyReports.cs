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

namespace NEXTEP.Gateway.Common.API
{
    public static class CompanyReports
    {

		public static DataSet GetAllReports(string companyId)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

			try
			{
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(companyId);
                prm[1] = new SqlParameter("@DatabaseType", SqlDbType.Int);
                prm[1].Value = (int)Modules.GetDataBaseType(companyId);

                return SqlHelper.ExecuteDataset(sqlConn, CommandType.Text, "SELECT DISTINCT R.[ReportGroupId], R.[ReportGroupName], R.[ReportGroupDisplayName], R.[ReporgGroupDescription], CAST((case when C.CompanyId IS NULL THEN 0 ELSE 1 END) as bit) Checked FROM [ReportGroups] R LEFT OUTER JOIN [CompanyReportGroups] C on C.ReportGroupId = R.ReportGroupId AND C.CompanyId = @CompanyId inner join [ReportGroupReports] RGR on RGR.ReportGroupId = R.ReportGroupId inner join [Reports] RS on RGR.ReportId = RS.ReportId Where RS.[DatabaseType] = @DatabaseType ORDER BY R.[ReportGroupName]", prm);
			}
			finally
			{
				sqlConn.Close();
			}
		}

        public static bool CompanyReportExists(string companyId, string reportName)
        {
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(companyId);
                prm[1] = new SqlParameter("@ReportName", SqlDbType.VarChar, 256);
                prm[1].Value = reportName;
                prm[2] = new SqlParameter("@DatabaseType", SqlDbType.Int);
                prm[2].Value = (int)Modules.GetDataBaseType(companyId);
                prm[3] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "CompanyReports_IsCompanyInReport", prm);
                if (Convert.ToInt32(prm[3].Value) == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static bool ToggleCompanyReport(string companyId, string reportName)
        {
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(companyId);
                prm[1] = new SqlParameter("@ReportName", SqlDbType.VarChar, 256);
                prm[1].Value = reportName;
                prm[2] = new SqlParameter("@DatabaseType", SqlDbType.Int);
                prm[2].Value = (int)Modules.GetDataBaseType(companyId);
                prm[3] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;
                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "CompanyReports_ToggleCompanyReport", prm);
                if (Convert.ToInt32(prm[3].Value) == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static bool ToggleAllCompanyReports(string companyId, bool toggleOn)
        {
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(companyId);
                prm[1] = new SqlParameter("@ToggleOn", SqlDbType.Bit);
                prm[1].Value = toggleOn;
                prm[2] = new SqlParameter("@DatabaseType", SqlDbType.Int);
                prm[2].Value = (int)Modules.GetDataBaseType(companyId);
                prm[3] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;
                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "CompanyReports_ToggleAllCompanyReports", prm);
                if (Convert.ToInt32(prm[3].Value) == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }


      
    }
}
