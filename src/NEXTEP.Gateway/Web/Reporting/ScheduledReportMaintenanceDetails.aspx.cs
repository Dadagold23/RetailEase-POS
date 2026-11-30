using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Web.Reporting
{
	public partial class ScheduledReportMaintenanceDetails : BasePage
	{
		private Guid ScheduledReportUserId
		{
			get
			{
				return (Guid)ViewState["ScheduledReportUserId"];
			}
			set
			{
				ViewState["ScheduledReportUserId"] = value;
			}
		}

		private string ScheduleName
		{
			get
			{
				return ViewState["ScheduleName"]?.ToString();
			}
			set
			{
				ViewState["ScheduleName"] = value;
			}
		}

		private string ReportName
		{
			get
			{
				return ViewState["ReportName"]?.ToString();
			}
			set
			{
				ViewState["ReportName"] = value;
			}
		}

		protected void Page_Load(object sender, EventArgs e)
		{
			if(!IsPostBack)
			{
				ScheduledReportUserId = new Guid(Request["UserId"]);
				ScheduleName = Request["ScheduleName"];
				ReportName = Request["ReportName"];

				Page.Header.Title = string.Format("Scheduled Report: {0}", ScheduleName);

				PopulateScheduledReportMaintenanceDetailsGrid();
			}
		}

		private void PopulateScheduledReportMaintenanceDetailsGrid()
		{
			DataTable scheduledReportData = Common.API.Reports.GetScheduledReportRecipients(new Guid(CompanyId), ScheduledReportUserId, ScheduleName, ReportName);

			gvScheduledReportMaintenanceDetails.DataSource = scheduledReportData;
			gvScheduledReportMaintenanceDetails.DataBind();
		}

  

        protected void gvScheduledReportMaintenanceDetails_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
		{
			string recipientEmailToDelete = e.Values["Email"].ToString();

			Common.API.Reports.RemoveScheduledReportRecipientByEmail(new Guid(CompanyId), ScheduledReportUserId, ScheduleName, ReportName, recipientEmailToDelete);

			PopulateScheduledReportMaintenanceDetailsGrid();
            
			if(gvScheduledReportMaintenanceDetails.Rows.Count == 0)
			{
				ScriptManager.RegisterStartupScript(this, this.GetType(), "RefreshParentPage", "refreshParentPage();", true);
			}

        }

         protected void gvScheduledReportMaintenance_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }


        protected override Permissions RequiredPermissionForView => Permissions.CustomerMaintenance_Access;

		protected override void SetControlsForPageRights(PermissionRights rights)
		{
			//unnecessary
		}

		
	}
}