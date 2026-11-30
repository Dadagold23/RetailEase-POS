using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
	public partial class Settings : BaseCompanyMaintPage
	{



		protected void Page_Load(object sender, EventArgs e)
		{
            SettingsDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

            if (!Page.IsPostBack)
			{
				BindSettings();
				HandlePanel(pnlList);
			}
		}

		private void BindSettings()
		{
			SettingsDataSource.FilterExpression = "CompanyId = '" + Session["CustomerMaintenance_CompanyId"].ToString() + "'";
			SettingsDataSource.DataBind();
		}

		private void DeleteSetting()
		{
			if (IsReadOnly)
			{
				return;
			}

			Common.API.Modules setting = new Common.API.Modules(ViewState["settingId"].ToString());
			setting.Delete();
			BindSettings();
		}

		protected void HandlePanel(Panel showPanel)
		{
			pnlEdit.Visible = false;
			pnlList.Visible = false;

			showPanel.Visible = true;
		}

		protected void LoadForm()
		{
			if (ViewState["settingId"] == null)
			{
				lblTitle.Text = "Add New Setting";
				ddlModule.SelectedIndex = 0;
				txtSetting.Text = String.Empty;
				ddlModule.Enabled = true;
			}
			else
			{
				ddlModule.Enabled = false;
				Common.API.Modules setting = new Common.API.Modules(ViewState["settingId"].ToString());
				lblTitle.Text = "Edit " + setting.Name;
				ddlModule.SelectedValue = setting.Name;
				txtSetting.Text = setting.Setting;
	            
                // Populate custom controls if it's one of those setting types
                switch (ddlModule.SelectedValue)
                {
			        case "DatabaseType":
    					ddlDatabaseType.SelectedValue = setting.Setting;
                        break;

                    case "ReportingOnTenderDateStart":
                        txtReportingCutoffDate.Text = setting.Setting;
                        break;

                    default:
                        break;
			    }

				setting.Dispose();
			}

			ShowSettingControls();
		}

		protected void SaveSetting()
		{
			if (IsReadOnly)
			{
				return;
			}

			// Save.
			Common.API.Modules setting = new Common.API.Modules();
			setting.CompanyId = Session["CustomerMaintenance_CompanyId"].ToString();
			setting.Name = ddlModule.SelectedValue;

	        // Get setting value from custom control if it's one of those setting types
            switch (ddlModule.SelectedValue)
            {
			    case "DatabaseType":
    				setting.Setting = ddlDatabaseType.SelectedValue;
                    setting.CanBeDeleted = true;
                    break;

                case "ReportingOnTenderDateStart":
                    setting.Setting = txtReportingCutoffDate.Text;
                    setting.CanBeDeleted = false;
                    break;

                default:
    				setting.Setting = txtSetting.Text;
                    setting.CanBeDeleted = true;
                    break;
			}


			if (ViewState["settingId"] == null)
			{
				switch (setting.Create())
				{
					case 0:
						lblError.Text = String.Empty;
						BindSettings();
						HandlePanel(pnlList);
						break;
					case 1:
						lblError.Text = "Settings record could not be saved.";
						break;
				}
			}
			else
			{
				setting.ModuleId = ViewState["settingId"].ToString();
				switch (setting.Update())
				{
					case 0:
						lblError.Text = String.Empty;
						BindSettings();
						HandlePanel(pnlList);
						break;
					case 1:
						lblError.Text = "Settings record could not be saved.";
						break;
				}
			}
			setting.Dispose();
		}

		protected void btnSearch_Click(object sender, EventArgs e)
		{
			ViewState["SearchFor"] = txtSearch.Text.Replace("'", "''");
			SettingsDataSource.FilterExpression = "Name Like '%" + ViewState["SearchFor"].ToString() + "%' AND CompanyId = '" + Session["CustomerMaintenance_CompanyId"].ToString() + "'";
			SettingsDataSource.DataBind();
		}

		protected void btnAddSetting_Click(object sender, EventArgs e)
		{
			if (!base.IsReadOnly)
			{
				ViewState["settingId"] = null;
				LoadForm();
				HandlePanel(pnlEdit);
			}
		}

		#region \\\\\ BTNCANCEL: CLICK \\\\\
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			HandlePanel(pnlList);
		}
		#endregion

		protected void dgSettings_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			switch (e.CommandName)
			{
				case "Sort":
				case "Page":
					BindSettings();
					break;
				case "EditSetting":
					this.ViewState["settingId"] = e.CommandArgument.ToString();
					LoadForm();
					HandlePanel(pnlEdit);
					break;
				case "DeleteSetting":
					this.ViewState["settingId"] = e.CommandArgument.ToString();
					DeleteSetting();
					break;
			}
		}

		protected void SettingsDataSource_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
		{
			if (ViewState["SearchFor"] != null)
				SettingsDataSource.FilterExpression = "Name Like '%" + ViewState["SearchFor"].ToString() + "%' AND CompanyId = '" + Session["CustomerMaintenance_CompanyId"].ToString() + "'";
		}

		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (Page.IsValid && !IsReadOnly && CheckBusinessRules())
			{
				SaveSetting();
			}
		}

		private bool CheckBusinessRules()
		{
			bool initialCatalogFound = false;
			
			if (ddlModule.SelectedValue == "ReportDatabase")
			{ 
				string[] dataConnectionParts = txtSetting.Text.Split(';');
				foreach (string part in dataConnectionParts)
				{ 
					if(part.ToLower().IndexOf("initial catalog") == 0)
					{
						initialCatalogFound = true;
						//Check for a catalog being entered.
						if (part.IndexOf("=") == -1 || part.Trim().IndexOf("=") == (part.Trim().Length - 1))
						{
							initialCatalogFound = false;
						}
						else
						{
							initialCatalogFound = true;
						}
						break;
					}
				}
				if (!initialCatalogFound)
				{
					base.AddNotificationError("Please enter an initial catalog.");
					return false;
				}
			}
			return true;
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			btnAddSetting.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnSave.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
		}

		protected string GetModuleDescription(object moduleName, object setting)
		{
			if (moduleName == null || moduleName == DBNull.Value || setting == null || setting == DBNull.Value)
			{
				return "";
			}

			if (moduleName.ToString() == "DatabaseType")
			{
				switch (setting.ToString())
				{
					case "0":
						return "Self Order";
					case "1":
						return "Deli 1-2-3";
				}
			}

			return setting.ToString();
		}

		protected void ddlModule_SelectedIndexChanged(object sender, EventArgs e)
		{
			txtSetting.Text = "";
			ddlDatabaseType.SelectedIndex = 0;
            Common.API.Company comp = Common.API.Company.GetCompany(Session["CustomerMaintenance_CompanyId"].ToString());
            switch (ddlModule.SelectedValue)
            {
			    case "TransactionDatabase":
                case "ReportDatabase":
                    txtSetting.Text = "Server=tcp:nextepsystems-prod-sql01.database.windows.net,1433;Initial Catalog=" + comp.CompanyIdentifier.ToLower() + "orders;Persist Security Info=False;User ID={Username};Password={Password};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
                    break;
			}
			ShowSettingControls();
		}

		private void ShowSettingControls()
		{
            switch (ddlModule.SelectedValue)
            {
			    case "DatabaseType":
				    txtSetting.Visible = false;

                    txtReportingCutoffDate.Visible = false;
                    imgCalendar.Visible = false;
                    CutoffDateEditWarning.Visible = false;
                    requiredCutoffDate.Enabled = false;
                    validCutoffDate.Enabled = false;
                    vceCutoffDate.Enabled = false;
                    ceReportingCutoffDate.Enabled = false;

				    ddlDatabaseType.Visible = true;
                    break;

                case "ReportingOnTenderDateStart":
				    txtSetting.Visible = false;
				    ddlDatabaseType.Visible = false;

                    txtReportingCutoffDate.Visible = true;
                    imgCalendar.Visible = true;
                    CutoffDateEditWarning.Visible = true;
                    requiredCutoffDate.Enabled = true;
                    validCutoffDate.Enabled = true;
                    vceCutoffDate.Enabled = true;
                    ceReportingCutoffDate.Enabled = true;
                    break;

                default:
	    			ddlDatabaseType.Visible = false;

                    txtReportingCutoffDate.Visible = false;
                    imgCalendar.Visible = false;
                    CutoffDateEditWarning.Visible = false;
                    requiredCutoffDate.Enabled = false;
                    validCutoffDate.Enabled = false;
                    vceCutoffDate.Enabled = false;
                    ceReportingCutoffDate.Enabled = false;

    				txtSetting.Visible = true;
                    break;
			}
		}

		protected void dgsettings2_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
		{
			switch (e.CommandName)
			{
				case "Sort":
				case "Page":
					BindSettings();
					break;
				case "EditSetting":
					this.ViewState["settingId"] = e.CommandArgument.ToString();
					LoadForm();
					HandlePanel(pnlEdit);
					break;
				case "DeleteSetting":
					this.ViewState["settingId"] = e.CommandArgument.ToString();
					DeleteSetting();
					break;
			}
		}

		protected bool DeleteButtonVisible(object CanBeDeleted)
		{
            return ((int)CanBeDeleted == 0 ? false : true);
	    }
	}
}
