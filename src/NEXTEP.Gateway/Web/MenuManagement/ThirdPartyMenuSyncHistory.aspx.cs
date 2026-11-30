using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class ThirdPartyMenuSyncHistory : BasePage
    {
        protected override Permissions RequiredPermissionForView => Permissions.MenuManagement_ThirdPartyMenuSync;

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/MenuManagement/ThirdPartyMenuSyncSetup.aspx");
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                LoadDataForHistoryGrid();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                // set default date values
                DateTime startDate = DateTime.Now.AddDays(-14);
                DateTime endDate = DateTime.Now.Date;

                txtStartDate.Text = startDate.ToShortDateString();
                txtEndDate.Text = endDate.ToShortDateString();
            }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
            if (rights != PermissionRights.Full && rights != PermissionRights.ReadOnly)
            {
                // hide controls
                pnlSyncHistory.Visible = false;
            }
        }

        protected void LoadDataForHistoryGrid()
        {
            DataTable syncHistory;
            syncHistory = GetDataTable();

            DataView historyView = syncHistory.DefaultView;
            historyView.Sort = "startDate DESC";

            grdSyncHistory.DataSource = historyView;
            grdSyncHistory.Rebind();
        }

        private DataTable GetDataTable()
        {
            DataTable syncHistory;

            DateTime startDate;
            DateTime endDate;

            DateTime.TryParse(txtStartDate.Text, out startDate);
            DateTime.TryParse(txtEndDate.Text, out endDate);
            endDate = endDate.Date.AddDays(1);            

            Common.API.ThirdPartyMenuSync.ThirdPartyMenuSyncRun syncRun = new Common.API.ThirdPartyMenuSync.ThirdPartyMenuSyncRun(CompanyId);
            syncHistory = syncRun.GetHistory(CompanyId, LocationId, startDate, endDate);

            return syncHistory;
        }

        protected void grdSyncHistory_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                DataTable syncHistory;
                syncHistory = GetDataTable();
       
                DataView historyView = syncHistory.DefaultView;
                historyView.Sort = "startDate DESC";

                grdSyncHistory.DataSource = historyView;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void grdSyncHistory_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridPagerItem)
            {
                GridPagerItem pager = (GridPagerItem)e.Item;
                Label lbl = (Label)pager.FindControl("ChangePageSizeLabel");
                lbl.Visible = false;

                RadComboBox combo = (RadComboBox)pager.FindControl("PageSizeComboBox");
                combo.Visible = false;
            }
        }

        protected void grdSyncHistory_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case "Sort":
                        grdSyncHistory.Rebind();
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

    }
}