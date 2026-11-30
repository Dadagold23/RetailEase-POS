using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;
using System.Data;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Web.LaborManagement
{
	public partial class Positions : BasePage
	{
		private GridSortCommandEventArgs _sort = null;

		#region Event Handlers

		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				// Load employee list.
				if (!IsPostBack)
				{
					BindPositions();
				}
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				HandleException(ex);
			}
		}

		protected void btnSearch_Click(object sender, EventArgs e)
		{
			BindPositions();
		}

		protected void btnAddPosition_Click(object sender, EventArgs e)
		{
			// New position.
			ShowEditor(null);
		}

		protected void dgPositions_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			string positionId = e.CommandArgument.ToString();

			switch (e.CommandName)
			{
				case "EnablePosition":
					EditPositionEnabled(positionId);
					break;
				case "ShowPosition":
					ShowEditor(positionId);
					break;
				case "DeletePosition":
					Delete(positionId);
					break;
			}
		}

		protected void dgPositions_PreRender(object sender, EventArgs e)
		{
			foreach (GridDataItem row in ((RadGrid)sender).Items)
			{
				if (row.ItemType == GridItemType.AlternatingItem || row.ItemType == GridItemType.Item)
				{
					ImageButton oImageButton = (ImageButton)row.Cells[0].FindControl("ibnEnable");
					
					if (oImageButton.AlternateText == "True")
					{
						oImageButton.ImageUrl = "~/Images/enable.png";
					}
					else
					{
						oImageButton.ImageUrl = "~/Images/Disable.png";
					}
				}
			}
		}
		
		protected void btnSavePosition_Click(object sender, EventArgs e)
		{
			if (SavePosition())
			{
				ShowList();
			}
		}

		protected void btnCancelPosition_Click(object sender, EventArgs e)
		{
			ShowList();
		}

		#endregion

		#region BasePage Methods Implementation

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
            get { return Common.Enumerations.Permissions.LaborManagement_Positions; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
			if (rights == Common.Enumerations.PermissionRights.ReadOnly)
			{
				btnAddPosition.Visible = false;
				btnSavePosition.Visible = false;
			}
		}

		#endregion

		private void BindPositions()
		{
			((Parameter)PositionsDataSource.SelectParameters["locationIdentifier"]).DefaultValue = CurrentLocation.LocationIdentifier;
			PositionsDataSource.DataBind();
			dgPositions2.DataBind();
		}

		private void EditPositionEnabled(string positionId)
		{
			NEXTEP.Gateway.Common.API.Positions position = new NEXTEP.Gateway.Common.API.Positions(new Guid(positionId), base.CompanyId);
			position.Enabled = !position.Enabled;
			if (position.Save() == Common.API.Positions.SQLResults.Success)
			{
				BindPositions();
			}
		}

		private void ShowEditor(string positionId)
		{
			pnlList.Visible = false;
			pnlEdit.Visible = true;

			// Start fresh.
			ClearEditor();

			if (positionId == null)
			{
				lblTitle.Text = "Add Position";
			}
			else
			{
				ViewState["PositionId"] = positionId;
				lblTitle.Text = "Edit Position";

				// Load the position data.
				NEXTEP.Gateway.Common.API.Positions position = new NEXTEP.Gateway.Common.API.Positions(new Guid(positionId), base.CompanyId);
				txtPositionName.Text = position.PositionName;
				txtPositionCode.Text = position.PositionCode;
				chkEnabled.Checked = position.Enabled;
				colorPicker.SelectedColor = System.Drawing.Color.FromArgb(position.Color);
				chkIsTimeOff.Checked = position.IsTimeOff;
                chkIsDriver.Checked = position.IsDriver;

                DataSet ds1 = Common.API.Positions.GetPositionDefaultHourlyRates(position.PositionId.ToString(), CurrentCompany.CompanyId);
                DataSet ds2 = Common.API.Positions.GetPositionDefaultOverTimeRates(position.PositionId.ToString(), CurrentCompany.CompanyId);
                string defaultHoyrlyRate = ds1.Tables[0].Rows[0][0].ToString();
                string defaultOverTimeeRate = ds2.Tables[0].Rows[0][0].ToString();

                if (!(String.IsNullOrEmpty(defaultHoyrlyRate) || String.IsNullOrEmpty(defaultOverTimeeRate)))
                {
                    rcDefaultHourlyRate.Text = ds1.Tables[0].Rows[0][0].ToString();
                    rcDefaultOvertimeRate.Text = ds2.Tables[0].Rows[0][0].ToString();
                }
                else
                {
                    rcDefaultHourlyRate.DataSource = EmployeePosition.GetEmployeePositionRegularRates(position.PositionId.ToString(), CurrentCompany.CompanyId);
                    rcDefaultHourlyRate.DataBind();
                    rcDefaultOvertimeRate.DataSource = EmployeePosition.GetEmployeePositionOvertimeRates(position.PositionId.ToString(), CurrentCompany.CompanyId);
                    rcDefaultOvertimeRate.DataBind();
                }
            }
        }

		private void ClearEditor()
		{
			txtPositionName.Text = string.Empty;
			txtPositionCode.Text = string.Empty;
			chkEnabled.Checked = true;
            chkIsTimeOff.Checked = false;
            chkIsDriver.Checked = false;

		}

		private void Delete(string positionId)
		{
			if (IsReadOnly)
			{
				return;
			}
			try
			{
				NEXTEP.Gateway.Common.API.Positions.SQLResults result =
					NEXTEP.Gateway.Common.API.Positions.Delete(new Guid(positionId), base.CompanyId, base.CurrentLocation.LocationIdentifier);
				if (result == NEXTEP.Gateway.Common.API.Positions.SQLResults.DeleteFail_PositionTiedToSomething)
				{
					AddNotificationError("This Position is used on one or more Employee Positions. You can rename this Position or stop using it, but for historical reasons it cannot be deleted.");
				}
				BindPositions();
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				HandleException(ex);
			}
		}

		private bool SavePosition()
		{
			// Sanity check to prevent inappropriate save.
			if (IsReadOnly)
			{
				return false;
			}

			try
			{
				Page.Validate();
				if (!Page.IsValid)
				{
					return false;
				}

				NEXTEP.Gateway.Common.API.Positions position = null;
				if (ViewState["PositionId"] == null)
				{
					// Add.
					position = new NEXTEP.Gateway.Common.API.Positions(base.CompanyId, base.CurrentLocation.LocationIdentifier);
				}
				else
				{
					// Update.
					position = new NEXTEP.Gateway.Common.API.Positions(new Guid(ViewState["PositionId"].ToString()), base.CompanyId);
				}

				position.PositionName = txtPositionName.Text;
				position.PositionCode = txtPositionCode.Text;
				position.Enabled = chkEnabled.Checked;
				position.Color = colorPicker.SelectedColor.ToArgb();
                position.IsTimeOff = chkIsTimeOff.Checked;
                position.IsDriver = chkIsDriver.Checked;
                position.DefaultHourlyRate = rcDefaultHourlyRate.Text;
                position.DefaultOverTimeRate = rcDefaultOvertimeRate.Text;
				NEXTEP.Gateway.Common.API.Positions.SQLResults result = position.Save();

				if (result == NEXTEP.Gateway.Common.API.Positions.SQLResults.SaveFail_DuplicatePositionCode)
				{
					AddNotificationError("The position code entered is already assigned to aother position");
					return false;
				}
				else if (result == NEXTEP.Gateway.Common.API.Positions.SQLResults.Fail_Other)
				{
					AddNotificationError("Error On Save");
					return false;
				}
				else
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				AddNotificationError("Error On Save");
				HandleException(ex);
			}
			return false;
		}

		private void ShowList()
		{
			ViewState["PositionId"] = null;
			pnlList.Visible = true;
			pnlEdit.Visible = false;

			BindPositions();
		}

		protected void gdPositions2_ItemCommand(object sender, GridCommandEventArgs e)
		{
			string positionId = e.CommandArgument.ToString();

			switch (e.CommandName)
			{
				case "EnablePosition":
					EditPositionEnabled(positionId);
					break;
				case "ShowPosition":
					ShowEditor(positionId);
					break;
				case "DeletePosition":
					Delete(positionId);
					break;
			}
		}

		protected void gdPositions2_SortCommand(object sender, GridSortCommandEventArgs e)
		{
			_sort = e;
		}

     }
}
