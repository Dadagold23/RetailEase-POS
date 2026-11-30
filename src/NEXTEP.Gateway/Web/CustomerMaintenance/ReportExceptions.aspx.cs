using System;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml;
using System.Linq;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class ReportExceptions : BaseCompanyMaintPage
    {
        public struct ReportExceptionNode
        {
            public Guid ID { get; set; }
            public String Text { get; set; }
            public Guid ReportId { get; set; }
        };

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
                param[0].Value = new Guid(Session["CustomerMaintenance_SecurityProfileId"].ToString());
                param[1] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                param[1].Value = new Guid(CompanyId);
                DataSet ds = NEXTEP.Gateway.Common.Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "SecurityProfile_GetValidReports", param); //modify the SP used

                txtExemptReportValue.DataSource = ds;
                txtExemptReportValue.DataValueField = "ReportId";
                txtExemptReportValue.DataTextField = "ReportName";
                txtExemptReportValue.DataBind();
            }
        }

        protected void ExemptReportGrid_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            //load from the table
            ExemptReportGrid.DataSource = GetSecirutyProfileExemptions();

        }

        protected void ExemptReportGrid_DeleteCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            string SecurityProfile = string.Empty;
            string ReportId = string.Empty;
            try
            {
                SecurityProfile = (e.Item as GridDataItem).GetDataKeyValue("ID").ToString();
                ReportId = (e.Item as GridDataItem).GetDataKeyValue("ReportId").ToString();
                SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
                param[0].Value = new Guid(SecurityProfile);
                param[1] = new SqlParameter("@ReportId", SqlDbType.UniqueIdentifier);
                param[1].Value = new Guid(ReportId);
                DataSet ds = NEXTEP.Gateway.Common.Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "SecurityProfile_ClearException", param); //modify the SP used
               
                ExemptReportGrid.Rebind();
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }

        }

        public List<ReportExceptionNode> GetSecirutyProfileExemptions()
        {
            List<ReportExceptionNode> returnList = new List<ReportExceptionNode>();
            string CompanyId = CurrentCompany.CompanyId;
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                
                SqlParameter[] param  = new SqlParameter[1];
                param[0] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
                param[0].Value = new Guid(Session["CustomerMaintenance_SecurityProfileId"].ToString());
                DataSet ds = NEXTEP.Gateway.Common.Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "SecurityProfile_GetExceptions", param); //modify the SP used
                if (ds.Tables.Count != 0)
                {
                    ReportExceptionNode tempNode;
                    DataTable dt = ds.Tables[0];
                    foreach (DataRow row in dt.Rows)
                    {
                        tempNode = new ReportExceptionNode();
                        tempNode.ID = new Guid(row[0].ToString());
                        tempNode.Text = row[4].ToString();
                        tempNode.ReportId = new Guid(row[5].ToString());
                        returnList.Add(tempNode);
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }
            return returnList;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string SecurityProfile = string.Empty;
            string ReportId = string.Empty;
            try
            {
                SecurityProfile = Session["CustomerMaintenance_SecurityProfileId"].ToString();
                ReportId = txtExemptReportValue.SelectedItem.Value;
                SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection();
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
                param[0].Value = new Guid(SecurityProfile);
                param[1] = new SqlParameter("@ReportId", SqlDbType.UniqueIdentifier);
                param[1].Value = new Guid(ReportId);
                param[2] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                param[2].Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId();
                DataSet ds = NEXTEP.Gateway.Common.Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "SecurityProfile_AddException", param); //modify the SP used

                ExemptReportGrid.Rebind();
            }
            catch (Exception ex)
            {
                AddNotificationError(ex.ToString());
            }

        }
        protected void ExemptReportGrid_InsertCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
           
        }


        protected void ExemptReportGrid_CancelCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //??
        }
    }
}