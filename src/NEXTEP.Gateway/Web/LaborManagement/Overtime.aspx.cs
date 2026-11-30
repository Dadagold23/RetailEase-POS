using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using System.Data;

namespace NEXTEP.Gateway.Web.LaborManagement
{
	public partial class Overtime : BasePage
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			dpEffectiveDate.MinDate = DateTime.Now.AddDays(1);
			if (!IsPostBack)
			{

			}
		}

		protected void Page_PreRender(object sender, EventArgs e)
		{

		}
		
		protected void btnBack_Click(object sender, EventArgs e)
		{
			Response.Redirect("~/Web/LaborManagement/Menu.aspx");
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
            get { return Common.Enumerations.Permissions.LaborManagement_OvertimeRules; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
			
		}

		protected void rgRules_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
		{
			DataTable dt = OvertimeRules.GetLocationOvertimeRulesTable(CurrentLocation.LocationId);

            // If there is a rule that hasn't been implemented yet [EffectiveDate > today], the user must delete that pending rule before they can create a new one
			if (dt.Rows.Count > 0)
			{
				foreach (DataRow row in dt.Rows)
				{
					if (!row.Field<bool>("OvertimeRuleIsUsed"))
					{
						newRulePnl.Visible = false;
                        lblPendingRule.Visible = true;
                        lblPendingRule2.Visible = true;
					}
				}
			}
			else
			{
				newRulePnl.Visible = true;
			}

			rgRules.DataSource = dt;
		}

		protected void rgDeleteRule_Click(object sender, EventArgs e)
		{
			string ruleId = ((Button)sender).CommandArgument;
			OvertimeRules.DeleteLocationRule(CurrentLocation.LocationId, ruleId);
			rgRules.Rebind();

            lblPendingRule.Visible = false;
            lblPendingRule2.Visible = false;
			newRulePnl.Visible = true;
		}

		protected void cbDailyOvertime_CheckedChanged(object sender, EventArgs e)
		{
			
		}

		protected void cbWeeklyOvertime_CheckedChanged(object sender, EventArgs e)
		{

		}

		protected void cbPayPeriodOvertime_CheckedChanged(object sender, EventArgs e)
		{

		}

		protected void cbBiMonthlyOvertime_CheckedChanged(object sender, EventArgs e)
		{

		}

		protected void addNewBtn_Click(object sender, EventArgs e)
		{
			if (Page.IsValid)
			{
				try
				{
					OvertimeRules rules = new OvertimeRules();

					rules.LocationId = CurrentLocation.LocationId;
					rules.DailyOvertime = cbDailyOvertime.Checked;
					rules.WeeklyOvertime = cbWeeklyOvertime.Checked;
					rules.DailyThreshold = cbDailyOvertime.Checked ? Int16.Parse(txtDailyThreshold.Text) : (Int16) (0);
					rules.WeeklyThreshold = cbWeeklyOvertime.Checked ? Int16.Parse(txtWeeklyThreshold.Text) : (Int16)(0);
					rules.WeekStartDay = Int16.Parse(ddWeekStartDay.SelectedValue);
					rules.EffectiveDate = dpEffectiveDate.DateInput.SelectedDate.Value;
					rules.UpdateDateTime = DateTime.Now;

					OvertimeRules.AddLocationOvertimeRule(CurrentLocation.LocationId, rules);
					rgRules.Rebind();


                    cbDailyOvertime.Checked = false;
                    cbWeeklyOvertime.Checked = false;
                    cbDailyOvertime.Checked = false;
                    cbWeeklyOvertime.Checked = false;
                    ddWeekStartDay.ClearSelection();
                    dpEffectiveDate.Clear();
				}
				catch (Exception ex)
				{
					HandleException(ex);
				}
			}
			else
			{
				AddNotificationError("Page not Valid, can't save.");
			}
		}
	}
}