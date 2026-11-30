using System;
using System.Data;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Web.Reporting
{
	public partial class ReportUsageDetails : BasePage
	{
		private string ReportId
		{
			get
			{
				return ViewState["ReportId"]?.ToString();
			}
			set
			{
				ViewState["ReportId"] = value;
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

		protected override Permissions RequiredPermissionForView => Permissions.CustomerMaintenance_Access;

		protected override void SetControlsForPageRights(PermissionRights rights)
		{
			//unnecessary
		}

		private string GridViewSortExpression
		{
			get
			{
				return ViewState["gvReportUsageDetailsSortExpression"].ToString();
			}
			set
			{
				if(ViewState["gvReportUsageDetailsSortExpression"] != null && ViewState["gvReportUsageDetailsSortExpression"].ToString() != value)
				{
					GridViewSortDirection = SortDirection.Ascending;
				}

				ViewState["gvReportUsageDetailsSortExpression"] = value;
			}
		}

		private SortDirection GridViewSortDirection
		{
			get
			{
				return (SortDirection)ViewState["gvReportUsageDetailsSortDirection"];
			}
			set
			{
				ViewState["gvReportUsageDetailsSortDirection"] = value;
			}
		}

		protected void Page_Load(object sender, EventArgs e)
		{
			if(!IsPostBack)
			{
				ReportId = Request["ReportId"];
				ReportName = Request["ReportName"];

				Page.Header.Title = string.Format("{0} Details", ReportName);

				lblReportName.Text = ReportName;

				GridViewSortExpression = "ExecuteDateTime";
				GridViewSortDirection = SortDirection.Descending;

				PopulateReportUsageDetailsGrid(string.Empty);
			}
		}

		protected void gvReportUsageDetails_Sorting(object sender, GridViewSortEventArgs e)
		{
			GridViewSortDirection = GridViewSortDirection == SortDirection.Ascending ? SortDirection.Descending : SortDirection.Ascending;

			GridViewSortExpression = e.SortExpression;

			string sort = string.Format(GridViewSortDirection == SortDirection.Ascending ? "{0} ASC" : "{0} DESC", GridViewSortExpression);

			PopulateReportUsageDetailsGrid(sort);
		}

		protected void btnFilter_Click(object sender, EventArgs e)
		{
			PopulateReportUsageDetailsGrid(string.Empty);
		}

		private void PopulateReportUsageDetailsGrid(string sort)
		{
			DataTable reportUsageDetailsData = Common.API.Reports.GetReportUsageDetails(new Guid(ReportId), new Guid(CompanyId), string.IsNullOrEmpty(tbUsername.Text.Trim()) ? null : tbUsername.Text.Trim(), dpStartDate.SelectedDate, dpEndDate.SelectedDate);

			sort = string.IsNullOrEmpty(sort) ? reportUsageDetailsData.DefaultView.Sort : sort;

			reportUsageDetailsData.DefaultView.Sort = sort;

			gvReportUsageDetails.DataSource = reportUsageDetailsData.DefaultView;
			gvReportUsageDetails.DataBind();
		}

		protected void gvReportUsageDetails_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
		{
			gvReportUsageDetails.PageIndex = e.NewPageIndex;
			PopulateReportUsageDetailsGrid(string.Empty);
		}

		//protected void gvReportUsageDetails_OnRowCreated(object sender, GridViewRowEventArgs e)
		//{
		//	if(e.Row.RowType == DataControlRowType.Header)
		//	{
		//		foreach(TableCell cell in e.Row.Cells)
		//		{
		//			LinkButton sortButton = (LinkButton)cell.Controls[0];

		//			if(sortButton.CommandArgument == GridViewSortExpression)
		//			{
		//				string sortImageUrl = GridViewSortDirection == SortDirection.Ascending ? "~/Images/arrow-desc.png" : "~/Images/arrow-asc.png";

		//				Image sortImage = new Image() { ImageUrl = sortImageUrl, Height = 15, Width = 15 };

		//				LiteralControl sortSpace = new LiteralControl() { Text = "&nbsp;" };

		//				cell.Controls.Add(sortSpace);

		//				cell.Controls.Add(sortImage);

		//				return;
		//			}
		//		}
		//	}
		//}
	}
}