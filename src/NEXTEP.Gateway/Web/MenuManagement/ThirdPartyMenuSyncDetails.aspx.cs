using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class ThirdPartyMenuSyncDetails : BasePage
    {
        protected override Permissions RequiredPermissionForView => Permissions.MenuManagement_ThirdPartyMenuSync;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                labelStartDate.Text = Request.QueryString["startDate"];

                string source = Request.QueryString["source"];
                string user = Request.QueryString["userId"];
                
                if (!String.IsNullOrEmpty(user))
                {
                    labelSource.Text = $"{source} by {user}";
                } else
                {
                    labelSource.Text = source;
                }
            }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
            if (rights != PermissionRights.Full && rights != PermissionRights.ReadOnly)
            {
                pnlSyncHistoryDetails.Visible = false;
            }
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/MenuManagement/ThirdPartyMenuSyncHistory.aspx");
        }

        protected void grdSyncHistoryDetails_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                DataTable syncHistoryDetails = GetDataTable();

                DataView historyView = syncHistoryDetails.DefaultView;

                auditDetailsGrid.DataSource = historyView;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private DataTable GetDataTable()
        {
            DataTable syncHistoryDetails = new DataTable();
            Common.API.ThirdPartyMenuSync.ThirdPartyMenuSyncRun runDetails = new Common.API.ThirdPartyMenuSync.ThirdPartyMenuSyncRun(CompanyId);
            int runId = int.Parse(Request.QueryString["runId"]);
            syncHistoryDetails = runDetails.GetHistoryDetails(runId);
            return syncHistoryDetails;
        }

    }
}