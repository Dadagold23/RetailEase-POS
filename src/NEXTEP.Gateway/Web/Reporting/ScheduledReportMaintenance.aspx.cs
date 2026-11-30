using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Enumerations;
using Telerik.Web.UI;
using System.Collections.Generic;
using System.Linq;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.Scheduling.Jobs;
using NEXTEP.Gateway.Common.API.Scheduling;

namespace NEXTEP.Gateway.Web.Reporting
{
	public partial class ScheduledReportMaintenance : BasePage
	{

		public Dictionary<string, List<string>> Filters
		{
			get { return (Dictionary<string, List<string>>)Session["gridFilters"]; }
			set { Session["gridFilters"] = value; }
		}
		public DataTable ReportsUsers
		{
			get { return (DataTable)Session["ReportsUsers"]; }
			set { Session["ReportsUsers"] = value; }
		}

		public DataTable ReportEmails
		{
			get { return (DataTable)Session["ReportEmails"]; }
			set { Session["ReportEmails"] = value; }
		}
		protected void Page_Load(object sender, EventArgs e)
		{


			if (!IsPostBack)
			{
				lblError.Visible = false;
				if (!base.IsReadOnly)
				{
					GridButtonColumn DeleteColumn = new GridButtonColumn();
					grid_ScheduledReports.Columns.Add(DeleteColumn);
					DeleteColumn.ButtonType = GridButtonColumnType.ImageButton;
					DeleteColumn.Text = "Delete";
					DeleteColumn.ImageUrl = "~/Images/delete.png";
					DeleteColumn.CommandName = "Delete";
					DeleteColumn.ConfirmDialogType = GridConfirmDialogType.RadWindow;
					DeleteColumn.ConfirmTitle = "Delete";
					DeleteColumn.ConfirmText = "Delete this scheduled report?";
					DeleteColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
				}
				else
				{
					RadComboBoxUserID.Enabled = false;
					RadComboBoxEmail.Enabled = false;
					buttonDeleteAllSelected.Enabled = false;
					runAllSelectedReports.Enabled = false;
					bDeleteAllScheduledReportsForUser.Enabled = false;
					bRemoveAllScheduledReportsRecipientsByEmail.Enabled = false;
				}

				Session["gridFilters"] = null;
				Filters = new Dictionary<string, List<string>>();
				grid_ScheduledReports.DataBind();

                PopulateUserIdSearchBox();
                PopulateEmailSearchBox();
            }
		}
		private ReportsScheduler GetSchedulerInstance()
		{

			DataTable tempTable = new DataTable();
			tempTable.Columns.Add("CompanyId");
			tempTable.Columns.Add("JobType");
			tempTable.Columns.Add("SchedulerId");

			DataRow datarowDummy = tempTable.Rows.Add();
			datarowDummy["CompanyId"] = DBNull.Value;//FORCE TO MYNEXTEP
			datarowDummy["JobType"] = 1;
			datarowDummy["SchedulerId"] = 0;
			return  new ReportsScheduler(datarowDummy);

		}
		private void PopulateUserIdSearchBox()
		{
			ReportsUsers= Common.API.Reports.GetAllScheduledReportsUsers(new Guid(CompanyId));
			RadComboBoxUserID.DataSource = ReportsUsers;
			RadComboBoxUserID.DataTextField = "Username";
			RadComboBoxUserID.DataValueField = "UserId";
			RadComboBoxUserID.DataBind();
			RadComboBoxUserID.Enabled = !base.IsReadOnly;
		}

		private void PopulateEmailSearchBox()
		{
			ReportEmails= Common.API.Reports.GetAllScheduledReportsEmails(new Guid(CompanyId));
			RadComboBoxEmail.DataSource = ReportEmails;
			RadComboBoxEmail.DataTextField = "Email";
			RadComboBoxEmail.DataValueField = "Email";
			RadComboBoxEmail.DataBind();
			RadComboBoxEmail.Enabled = !base.IsReadOnly;
		}




		private bool IsScheduledReportsMaintenanceEmailSelected
		{
			get
			{
				return Session["IsScheduledReportsMaintenanceEmailSelected"] == null ? false : (bool)Session["IsScheduledReportsMaintenanceEmailSelected"];
			}
			set
			{
				Session["IsScheduledReportsMaintenanceEmailSelected"] = value;
			}
		}

		private Guid? ScheduledReportsMaintenanceUserId
		{
			get
			{
				return (Guid?)Session["ScheduledReportsMaintenanceUserId"];
			}
			set
			{
				Session["ScheduledReportsMaintenanceUserId"] = value;
			}
		}



		protected void bDeleteAllScheduledReportsForUser_Click(object sender, EventArgs e)
		{
            string sUserId = RadComboBoxUserID.SelectedValue;
            string sUserName = RadComboBoxUserID.Text.Trim();

            if (string.IsNullOrEmpty(sUserName))
            {
                lblError.Text = @"Please select a user.";
                lblError.Visible = true;

                return;
            }
            else if (string.IsNullOrEmpty(sUserId))
            {
                lblError.Text = @"Error selecting user.";
                lblError.Visible = true;

                return;
            }

			Common.API.Reports.DeleteAllScheduledReportsByUser(new Guid(sUserId));

			ScheduledReportsMaintenanceUserId = null;

            RadComboBoxUserID.Text = string.Empty;

            ResetGrid();

        }

		protected void rsbUserId_OnSearch(object sender, SearchBoxEventArgs e)
		{
			ScheduledReportsMaintenanceUserId = new Guid(e.Value);

			lblError.Text = string.Empty;
			lblError.Visible = false;
		}
		protected void rsbEmail_OnSearch(object sender, SearchBoxEventArgs e)
		{
			IsScheduledReportsMaintenanceEmailSelected = true;

			lblError.Text = string.Empty;
			lblError.Visible = false;
		}
		protected void bRemoveAllScheduledReportsRecipientsByEmail_Click(object sender, EventArgs e)
		{
			if (RadComboBoxEmail.Text.Trim().Length == 0)
			{
				lblError.Text = @"Please select an email.";
				lblError.Visible = true;

				return;
			}

			Common.API.Reports.RemoveAllScheduledReportsRecipientsByEmail(new Guid(CompanyId), RadComboBoxEmail.Text.Trim());

			IsScheduledReportsMaintenanceEmailSelected = false;

			RadComboBoxEmail.Text = string.Empty;

            ResetGrid();
        }



		#region Overrides
		public override bool AllowCompanyChange => true;

		public override bool ShowCompanyChange => true;

		public override bool AllowLocationChange => false;

		public override bool ShowLocationChange => false;

		protected override Permissions RequiredPermissionForView => Permissions.CustomerMaintenance_Access;
		protected override void SetControlsForPageRights(PermissionRights rights)
		{
			//unnecessary
		}
		#endregion

		protected void grid_ScheduledReports_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			grid_ScheduledReports.AutoGenerateColumns = false;
			grid_ScheduledReports.DataSource = GetSchedulerInstance().GetAllReportJobsForCompany(new Guid(CompanyId));
			runAllSelectedReports.Enabled = true;

		}

		protected void grid_ScheduledReports_ItemCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				if (e.CommandName == RadGrid.FilterCommandName)
				{
					Pair filter = (Pair)e.CommandArgument;
					GridColumn updatingColumn = grid_ScheduledReports.MasterTableView.Columns.FindByUniqueName(filter.Second.ToString());
					string newFilterValue = updatingColumn.CurrentFilterValue;
					e.Canceled = true;
					foreach (var column in grid_ScheduledReports.MasterTableView.RenderColumns)
					{
						column.ResetCurrentFilterValue();
					}
					grid_ScheduledReports.MasterTableView.FilterExpression = "";
					if (newFilterValue == "All") newFilterValue = string.Empty;
					updatingColumn.CurrentFilterValue = newFilterValue;


					Dictionary<string, List<string>> FiltertoUse = Filters;

					FiltertoUse.Remove(filter.Second.ToString());
					if (newFilterValue != string.Empty)
					{
						FiltertoUse.Add(filter.Second.ToString(), new List<string> { filter.First.ToString(), filter.Second.ToString(), newFilterValue });
					}
					Filters = FiltertoUse;

					foreach (KeyValuePair<string, List<string>> filterPair in FiltertoUse)
					{
						string filterValue = filterPair.Value[2];
						//
						string newFilter = "(([" + filterPair.Key + "] ='" + filterValue + "'))";

						if (grid_ScheduledReports.MasterTableView.FilterExpression == "")
						{
							grid_ScheduledReports.MasterTableView.FilterExpression = newFilter;
						}
						else
						{
							grid_ScheduledReports.MasterTableView.FilterExpression = "((" + grid_ScheduledReports.MasterTableView.FilterExpression + ") AND (" + newFilter + "))";
						}
						//}
					}

					grid_ScheduledReports.Rebind();

				}
				if (e.CommandName == "Delete")
				{
					GridDataItem item = e.Item as GridDataItem;
					string userId = item["UserId"].Text; //where dataItem is object of type GridDataItem
					string reportName = item["ReportName"].Text;
					string scheduleName = item["Name"].Text;
					Common.API.Reports.DeleteScheduledReport(new Guid(userId), scheduleName, reportName, new Guid(CompanyId));
					grid_ScheduledReports.Rebind();
				}

				if (e.CommandName == "Sort")
				{
					grid_ScheduledReports.Rebind();
				}

			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}



		protected void grid_ScheduledReports_ItemDataBound(object sender, GridItemEventArgs e)
		{
			try
			{
				if (e.Item.ItemType == GridItemType.FilteringItem)
				{
					GridFilteringItem filterItem = (GridFilteringItem)e.Item;
					RadComboBox cbcombobox = filterItem.FindControl("RadComboBoxUserName") as RadComboBox;
					if (cbcombobox != null)
					{
						if (cbcombobox.DataSource == null)
						{
							//cbcombobox.Items.Clear();
							cbcombobox.DataSource = Common.API.Reports.GetAllScheduledReportsUsers(new Guid(CompanyId));
							cbcombobox.DataTextField = "Username";
							cbcombobox.DataValueField = "UserId";
							cbcombobox.DataBind();
							GridColumn updatingColumn = grid_ScheduledReports.MasterTableView.Columns.FindByUniqueName("UserName");
							foreach (RadComboBoxItem comboItem in cbcombobox.Items)
							{
								if (comboItem.Text.ToUpper() == updatingColumn.CurrentFilterValue.ToUpper())
								{
									cbcombobox.SelectedValue = comboItem.Value;
								}


							}



						}
					}
				}
				else
				{

				}
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		protected void selectChkbox_CheckedChanged(object sender, EventArgs e)
		{

		}

		protected void headerChkbox_CheckedChanged(object sender, EventArgs e)
		{
			CheckBox headerChkbox = (CheckBox)sender;
			foreach (GridDataItem rowInfo in grid_ScheduledReports.MasterTableView.Items)
			{
				rowInfo.Selected = headerChkbox.Checked;
				TableCell cell = rowInfo["selectOrder"];
				CheckBox selectCheck = cell.FindControl("selectChkbox") as CheckBox;
				selectCheck.Checked= headerChkbox.Checked;
			}
		}

		private void DeleteSelected(GridDataItem item)
		{
			TableCell cell = item["selectOrder"];
			CheckBox selectCheck = cell.FindControl("selectChkbox") as CheckBox;
			if (selectCheck.Checked)
			{

				string userId = item["UserId"].Text; //where dataItem is object of type GridDataItem
				string reportName = item["ReportName"].Text;
				string scheduleName = item["Name"].Text;
				Common.API.Reports.DeleteScheduledReport(new Guid(userId), scheduleName, reportName, new Guid(CompanyId));

			}
		}

		public override void CompanyChanged()
		{
			lblError.Visible = false;
			Session["gridFilters"] = null;
			Filters = new Dictionary<string, List<string>>();
			grid_ScheduledReports.DataSource = null;
			grid_ScheduledReports.Rebind();
		}






		protected void buttonDeleteAllSelected_Click(object sender, EventArgs e)
		{
			foreach (GridDataItem item in grid_ScheduledReports.MasterTableView.Items)
			{

				TableCell cell = item["selectOrder"];
				CheckBox selectCheck = cell.FindControl("selectChkbox") as CheckBox;
				if (selectCheck.Checked)
				{

					string userId = item["UserId"].Text; //where dataItem is object of type GridDataItem
					string reportName = item["ReportName"].Text;
					string scheduleName = item["Name"].Text;
					Common.API.Reports.DeleteScheduledReport(new Guid(userId), scheduleName, reportName, new Guid(CompanyId));

				}
			}
			lblError.Visible = false;
			grid_ScheduledReports.Rebind();
		}

		protected void runAllSelectedReports_Click(object sender, EventArgs e)
		{
			if (timepickStartDate.IsEmpty)
			{
				lblError.Text = @"Please select a starting date.";
				lblError.Visible = true;
				return;
			}
			List<ScheduledReportJob> AllJobs= GetSchedulerInstance().GetAllReportJobsForCompany(new Guid(CompanyId));
			List<ScheduleJob> jobstoRun = new List<ScheduleJob>();
			foreach (GridDataItem item in grid_ScheduledReports.MasterTableView.Items)
			{
				TableCell cellSelectOrder = item["selectOrder"];
				CheckBox selectCheck = cellSelectOrder.FindControl("selectChkbox") as CheckBox;
				if (!selectCheck.Checked)
				{
					continue;
				}
				var di = item.DataItem;
				string userId = item["UserId"].Text;
				string userName = item["UserName"].Text;
				string eMails = item["Emails"].Text;
				string frequency = item["Frequency"].Text.ToUpper();
				DateTime startDate;
				if (!DateTime.TryParse(timepickStartDate.SelectedDate.ToString(),out startDate))
				{
					startDate = DateTime.Now;
				}
				DateTime EndDate=DateTime.Today;
				TableCell cell = item["Settings"];
				if (!String.IsNullOrEmpty(cell.Text))
				{
					ReportSettings settings = new ReportSettings();
					settings.FromXml(cell.Text);
					settings.UserId = new Guid(userId);
					settings.ForceDateTime = true;
					settings.StartDate = startDate.ToShortDateString();

					settings.UserName = userName;
					settings.ForScheduler = false;
					FrequencyType reportFreqency = FrequencyType.Weekly;
					switch (frequency)
					{
						case "DAILY":
							EndDate = startDate;
							settings.EndDate = startDate.ToShortDateString();
							reportFreqency = FrequencyType.Daily;
							break;
						case "WEEKLY":
							EndDate = startDate.AddDays(6);
							reportFreqency = FrequencyType.Weekly;
							break;
						case "MONTHLY":
							EndDate = new DateTime(startDate.Year, startDate.Month, startDate.Day).AddMonths(1);
							reportFreqency = FrequencyType.Monthly;
							break;
					}
					settings.EndDate = EndDate.ToShortDateString();
					Common.API.Scheduling.Jobs.ScheduledReportJob scheduledReport = AllJobs.Where(job => job.ScheduleJobId.ToString() == item["ScheduleJobId"].Text).FirstOrDefault();
					scheduledReport.Settings = settings.ToXml();
					scheduledReport.DayOfMonth = startDate.Day;
					scheduledReport.StartDate =startDate;
					scheduledReport.EndDate = EndDate;
					jobstoRun.Add(scheduledReport);
				}

			}
			lblError.Visible = false;
			GetSchedulerInstance().ForceProcessJobs(jobstoRun);
			grid_ScheduledReports.Rebind();
		}

        private void ResetGrid()
        {
            PopulateEmailSearchBox();
            PopulateUserIdSearchBox();

            grid_ScheduledReports.Rebind();
            lblError.Visible = false;
        }
	}
}
