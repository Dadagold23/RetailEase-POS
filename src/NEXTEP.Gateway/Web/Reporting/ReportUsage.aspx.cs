using System;
using System.Data;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Web.Reporting
{
	public partial class ReportUsage : BasePage
	{
		public override bool AllowCompanyChange => true;

		public override bool AllowLocationChange => false;

		public override bool ShowLocationChange => false;

		public override void CompanyChanged()
		{
			base.CompanyChanged();

			PopulateReportUsageGrid(string.Empty);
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
				return ViewState["gvReportUsageSortExpression"]?.ToString();
			}
			set
			{
				if(ViewState["gvReportUsageSortExpression"] != null && ViewState["gvReportUsageSortExpression"].ToString() != value)
				{
					GridViewSortDirection = SortDirection.Ascending;
				}

				ViewState["gvReportUsageSortExpression"] = value;
			}
		}

		private SortDirection GridViewSortDirection
		{
			get
			{
				return (SortDirection)ViewState["gvReportUsageSortDirection"];
			}
			set
			{
				ViewState["gvReportUsageSortDirection"] = value;
			}
		}

		protected void Page_Load(object sender, EventArgs e)
		{
			if(!IsPostBack)
			{
				//default sort -- in the stored procedure
				GridViewSortExpression = "LastExecutionDateTime";
				GridViewSortDirection = SortDirection.Descending;

				PopulateReportUsageGrid(string.Empty);
			}
		}

		protected void gvReportUsage_Sorting(object sender, GridViewSortEventArgs e)
		{
			GridViewSortDirection = GridViewSortDirection == SortDirection.Ascending ? SortDirection.Descending : SortDirection.Ascending;

			GridViewSortExpression = e.SortExpression;

			string sort = string.Format(GridViewSortDirection == SortDirection.Ascending ? "{0} ASC" : "{0} DESC", GridViewSortExpression);

			PopulateReportUsageGrid(sort);
		}

		protected void btnFilter_Click(object sender, EventArgs e)
		{
			PopulateReportUsageGrid(string.Empty);
		}

		private void PopulateReportUsageGrid(string sort)
		{
			DataTable reportUsageData = Common.API.Reports.GetReportUsage(new Guid(CompanyId), string.IsNullOrEmpty(tbUsername.Text.Trim()) ? null : tbUsername.Text.Trim(), dpStartDate.SelectedDate, dpEndDate.SelectedDate);

			sort = string.IsNullOrEmpty(sort) ? reportUsageData.DefaultView.Sort : sort;

			reportUsageData.DefaultView.Sort = sort;

			gvReportUsage.DataSource = reportUsageData.DefaultView;
			gvReportUsage.DataBind();
		}

		protected void gvReportUsage_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
		{
			gvReportUsage.PageIndex = e.NewPageIndex;
			PopulateReportUsageGrid(string.Empty);
		}

		//protected void gvReportUsage_OnRowCreated(object sender, GridViewRowEventArgs e)
		//{
		//	if(e.Row.RowType == DataControlRowType.Header)
		//	{
		//		foreach(TableCell cell in e.Row.Cells)
		//		{
		//			HtmlGenericControl sortDiv = (HtmlGenericControl)cell.Controls[1];
					
		//			LinkButton sortButton = (LinkButton)sortDiv.Controls[0];

		//			if(sortButton.CommandArgument == GridViewSortExpression)
		//			{
		//				string sortImageUrl = GridViewSortDirection == SortDirection.Ascending ? "~/Images/arrow-desc.png" : "~/Images/arrow-asc.png";

		//				Image sortImage = new Image() { ImageUrl = sortImageUrl, Height = 15, Width = 15 };

		//				LiteralControl sortSpace = new LiteralControl() {Text = "&nbsp;"};

		//				sortDiv.Controls.Add(sortSpace);

		//				sortDiv.Controls.Add(sortImage);

		//				return;
		//			}
		//		}
		//	}
		//}
	}
}