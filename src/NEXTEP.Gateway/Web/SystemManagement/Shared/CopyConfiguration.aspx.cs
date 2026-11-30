using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common;
using NEXTEP.Gateway;
using NEXTEP.Gateway.Common.API;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.SystemManagement.Shared
{
	public partial class CopyConfiguration : BasePage
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				currentLocationLbl.Text = CurrentLocation.Name;

				BindCurrentLocationConfigs();

				DataSet CompanyLocationsDs = Locations.GetAllLocations(CurrentCompany.CompanyId, false);
				FromLocationSelect.DataSource = CompanyLocationsDs;
				FromLocationSelect.DataTextField = "Name";
				FromLocationSelect.DataValueField = "LocationId";
				FromLocationSelect.DataBind();
				FromLocationSelect.Items.FindItemByValue(CurrentLocation.LocationId).Remove();
				FromLocationSelect.Items.Insert(0, new RadComboBoxItem());
			}
		}

		private void BindCurrentLocationConfigs()
		{
			DataTable CurrentConfigsDt = Common.API.Configuration.GetConfigurationFilesForLocation(CurrentLocation.LocationId);
			if (CurrentConfigsDt != null)
			{
				CurrentLocationConfigFilesListBox.DataSource = CurrentConfigsDt;
				CurrentLocationConfigFilesListBox.DataTextField = "FileType";
				CurrentLocationConfigFilesListBox.DataValueField = "ConfigurationId";
                CurrentLocationConfigFilesListBox.DataBind();
                
            }
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get {
				return Common.Enumerations.Permissions.SystemManagement_Access;
			}
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{
			
		}

		protected void FromLocationSelect_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!String.IsNullOrWhiteSpace(FromLocationSelect.SelectedValue))
			{
				if (FromLocationSelect.SelectedValue == CurrentLocation.LocationId)
				{
					return;
				}

				DataTable FromConfigsDt = Common.API.Configuration.GetConfigurationFilesForLocation(FromLocationSelect.SelectedValue);
				if (FromLocationSelect != null)
				{
					FromConfigFileListBox.DataSource = FromConfigsDt;
					FromConfigFileListBox.DataTextField = "FileType";
					FromConfigFileListBox.DataValueField = "ConfigurationId";
					FromConfigFileListBox.DataBind();

                    FilterFromConfig(false);
				}

                bool showDiscountsDisclaimer = false;
                foreach(DataRow dr in FromConfigsDt.Rows)
                {
                    if(dr["FileType"].ToString().ToLower() == "discounts")
                    {
                        showDiscountsDisclaimer = true;
                        break;
                    }
                }

                pDiscountsWarning.Visible = showDiscountsDisclaimer;
			}
			else
			{
				FromConfigFileListBox.Items.Clear();
                pDiscountsWarning.Visible = false;

            }
		}

        private void FilterFromConfig(bool newOnly)
        {
            foreach (RadListBoxItem rlbi in FromConfigFileListBox.Items)
            {
                if (rlbi.Text.ToLower() == "profile" && !chkNewTM.Checked)
                {
                    rlbi.Checked = false;
                    rlbi.Enabled = false;
                }
                else if (!newOnly)
                {
                    rlbi.Enabled = true;
                    rlbi.Checked = true;
                }
                else
                {
                    rlbi.Enabled = true;
                }
            }
        }

		protected void Copy_Click(object sender, EventArgs e)
		{
			string successMessage = "";

			Locations fromLoc = Locations.GetLocation(FromLocationSelect.SelectedValue);

			if(FromConfigFileListBox.CheckedItems.Count == FromConfigFileListBox.Items.Count)
			{
				try
				{

					if (Common.API.Configuration.CopyAllConfigurationFiles(FromLocationSelect.SelectedValue, CurrentLocation.LocationId))
					{
						successMessage = string.Concat(successMessage, "<li>All Configuration Files Copied Successfully.</li>");

						Audit copyAudit = new Audit(CurrentCompany.CompanyId, Audit.AuditAction.Update, "ConfigurationXml", new Guid(CurrentLocation.LocationId), "Copy All configuration files from location: " + fromLoc.LocationIdentifier);
						foreach (RadListBoxItem configFile in FromConfigFileListBox.Items)
						{
							copyAudit.AddDetail(Audit.AuditAction.Update, "Configuration", string.Format("Copy {0} from location: {1}", configFile.Text, fromLoc.LocationIdentifier));
						}
						
						copyAudit.Save();
					}
					else
					{
						AddNotificationError("Failed to Copy Configuration Files.");
					}
				}
				catch (Exception ex)
				{
					Logger.Publish(ex);
					AddNotificationError("An Error Occurred Copying Configuration Files.");
				}
			}
			else
			{
				Audit copyAudit = new Audit(CurrentCompany.CompanyId, Audit.AuditAction.Update, "ConfigurationXml", new Guid(CurrentLocation.LocationId), "Copy configuration files from location: " + fromLoc.LocationIdentifier);
				
				foreach (RadListBoxItem rlbi in FromConfigFileListBox.CheckedItems)
				{
					string toConfigId = null;
					foreach (ListItem x in CurrentLocationConfigFilesListBox.Items)
					{
						if (x.Text == rlbi.Text)
						{
							toConfigId = x.Value;
						}
					}

					try
					{

						if(Common.API.Configuration.CopySingleConfigurationFile(FromLocationSelect.SelectedValue, rlbi.Value, CurrentLocation.LocationId, toConfigId))
						{
							successMessage = string.Concat(successMessage, "<li>Configuration File: ", rlbi.Text, " Copied Successfully.</li>");
							copyAudit.AddDetail(Audit.AuditAction.Update, "Configuration", string.Format("Copy {0} from location: {1}", rlbi.Text, fromLoc.LocationIdentifier));
						}
						else
						{
							AddNotificationError("Failed to Copy Configuration File: " + rlbi.Text);
							copyAudit.AddDetail(Audit.AuditAction.Update, "Configuration", string.Format("FAIL: Copy {0} from location: {1}", rlbi.Text, fromLoc.LocationIdentifier));
						}

					}
					catch (Exception ex)
					{
						Logger.Publish(ex);
						AddNotificationError("An Error Occurred Copying Configuration File: " + rlbi.Text);
					}
				}

				copyAudit.Save();
			}

			if(successMessage.Length > 0){
				AddNotificationMsg("Success", "<ul>" + successMessage + "</ul>");
			}

			BindCurrentLocationConfigs();
		}

		protected void Cancel_Click(object sender, EventArgs e)
		{
			Response.Redirect("~/Web/SystemManagement/Menu.aspx");
		}

        protected void chkNewTM_CheckedChanged(object sender, EventArgs e)
        {
            FilterFromConfig(true);
        }
    }
}