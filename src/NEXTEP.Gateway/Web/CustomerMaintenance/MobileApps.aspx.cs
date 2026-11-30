using Newtonsoft.Json;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.OnlineOrderingManagement;
using NEXTEP.Licensing.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.IO;
using System.Web;
using System.Xml;

namespace NEXTEP.Gateway.Web.CustomerMaintenance.MobileApp
{
    public partial class MobileApps : BaseCompanyMaintPage
	{
		protected string MobileAppId
		{
			get
			{
				if (ViewState["MobileAppId"] != null)
					return ViewState["MobileAppId"].ToString();
				else
					return string.Empty;
			}
			set
			{
				ViewState["MobileAppId"] = value;
			}
		}

		protected string MobileAppThemeId
		{
			get
			{
				if (ViewState["MobileAppThemeId"] != null)
					return ViewState["MobileAppThemeId"].ToString();
				else
					return string.Empty;
			}
			set
			{
				ViewState["MobileAppThemeId"] = value;
			}
		}

		protected string MobileAppLocationId
		{
			get
			{
				if (ViewState["MobileAppLocationId"] != null)
					return ViewState["MobileAppLocationId"].ToString();
				else
					return string.Empty;
			}
			set
			{
				ViewState["MobileAppLocationId"] = value;
			}
		}

		public string MobileappThemeMediaPath
		{
			get
			{
				if (ViewState["MobileappThemeMediaPath"] != null)
					return ViewState["MobileappThemeMediaPath"].ToString();
				else
					return string.Empty;
			}
			set
			{
				ViewState["MobileappThemeMediaPath"] = value;
			}
		}

		public string MobileappBaseThemeFolder
		{
			get
			{
				if (ViewState["MobileappBaseThemeFolder"] != null)
					return ViewState["MobileappBaseThemeFolder"].ToString();
				else
					return string.Empty;
			}
			set
			{
				ViewState["MobileappBaseThemeFolder"] = value;
			}
		}
		

		public string MobileAppThemeName
		{
			get
			{
				if (ViewState["MobileAppThemeName"] != null)
					return ViewState["MobileAppThemeName"].ToString();
				else
					return string.Empty;
			}
			set
			{
				ViewState["MobileAppThemeName"] = value;
			}
		}

		public string MobileThemePath { get; set; }

		public string ProductThemeName { get; set; }

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.None; }
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			
		}

        protected void Page_Load(object sender, EventArgs e)
        {
			if (!Page.IsPostBack)
			{
				if (MobileAppLocationId != string.Empty)
				{
					LoadMobileAppLocationDetails(MobileAppLocationId);
				}
				else if (MobileAppThemeId != string.Empty)
				{
					LoadMobileAppThemeDetails(MobileAppThemeId);
				}
				else if (MobileAppId != string.Empty)
				{
					LoadMobileAppDetails(MobileAppId);
				}
				else
				{
					LoadMobileApps();
				}
			}
        }
		#region MobileAppList
		protected void LoadMobileApps()
		{
			try
			{
				ShowPanel(pnlMobileAppList);
				grdMobileApps.Rebind();
				btnAddMobileApp.Visible = CheckUserPermission(Permissions.MobileApp_AppAdd);
			}
				catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdMobileApps_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			try
			{
				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

				Management mgt = new Management	{ Url = serviceUrl };
				DataTable mobileApps = JsonConvert.DeserializeObject<DataTable>(mgt.GetMobileApps(""));
				mobileApps.AcceptChanges();
				foreach (DataRow r in mobileApps.Rows)
				{
					string custCode = r["CustomerCode"].ToString();
					if (custCode != SelectedCompanyIdentifier && custCode != "" && custCode != null)
					{
						r.Delete();
					}
				}
				mobileApps.AcceptChanges();
				grdMobileApps.DataSource = mobileApps;
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void lnkEditMobileApp_Click(object sender, EventArgs e)
		{
			try
			{
				LinkButton link = sender as LinkButton;
				MobileAppId = link.CommandArgument.ToString();
				LoadMobileAppDetails(link.CommandArgument.ToString());
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnDeleteMobileApp_Click(object sender, EventArgs e)
		{
			try
			{
				ImageButton button = sender as ImageButton;
				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

				Management mgt = new Management { Url = serviceUrl };
				mgt.DeleteMobileApp(button.CommandArgument.ToString());
				grdMobileApps.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnAddMobileApp_Click(object sender, EventArgs e)
		{
			try
			{
				MobileAppId = null;
				LoadMobileAppDetails();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
		#endregion

		#region MobileAppDetails
		protected void LoadMobileAppDetails(string mobileAppId = "")
		{
			try
			{
				ShowPanel(pnlMobileAppDetails);
				if (string.IsNullOrEmpty(mobileAppId))
				{
					hdnMobileAppDetailsId.Value = string.Empty;
					txtMobileAppDetailsName.Text = string.Empty;
					hdnMobileAppDetailsName.Value = string.Empty;
					txtMobileAppDetailsDescription.Text = string.Empty;
					hdnMobileAppDetailsDescription.Value = string.Empty;
					chkNutritionEnabled.Checked = false;
					grdMobileAppDetailsThemes.Visible = false;

					btnMobileAppDetailsAddTheme.Visible = false;
					btnMobileAppDetailsSave.Visible = CheckUserPermission(Permissions.MobileApp_AppAdd);
				}
				else
				{
					string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
					Management mgt = new Management	{ Url = serviceUrl };
					DataTable mobileApps = JsonConvert.DeserializeObject<DataTable>(mgt.GetMobileApps(mobileAppId));
					DataRow dr = (mobileApps.Select($"mobileAppId = '{mobileAppId}'"))[0];
					hdnMobileAppDetailsId.Value = mobileAppId;
					txtMobileAppDetailsName.Text = dr["AppName"].ToString();
					hdnMobileAppDetailsName.Value = dr["AppName"].ToString();
					txtMobileAppDetailsDescription.Text = dr["AppDescription"].ToString();
					hdnMobileAppDetailsDescription.Value = dr["AppDescription"].ToString();
					// = dr["MfaEnabled"].ToString(); // MFA currently not set up to config here, placeholder for datarow name
					chkNutritionEnabled.Checked = dr["NutritionEnabled"].ToString().ToLower() == "true";
					grdMobileAppDetailsThemes.Visible = true;
					grdMobileAppDetailsThemes.Rebind();


					btnMobileAppDetailsAddTheme.Visible = CheckUserPermission(Permissions.MobileApp_ThemeAdd);
					btnMobileAppDetailsSave.Visible = CheckUserPermission(Permissions.MobileApp_AppEdit);
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdMobileAppDetailsThemes_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			try
			{
				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
				Management mgt = new Management	{ Url = serviceUrl };
				DataTable mobileAppThemes = JsonConvert.DeserializeObject<DataTable>(mgt.GetMobileAppThemes(SelectedCompanyIdentifier, MobileAppId, ""));
				grdMobileAppDetailsThemes.DataSource = mobileAppThemes;
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void lnkEditMobileAppTheme_Click(object sender, EventArgs e)
		{
			try
			{
				LinkButton link = sender as LinkButton;
				MobileAppThemeName = link.Text;
				MobileAppThemeId = link.CommandArgument.ToString();
				LoadMobileAppThemeDetails(link.CommandArgument.ToString());
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnDeleteMobileAppTheme_Click(object sender, EventArgs e)
		{
			try
			{
				ImageButton button = sender as ImageButton;
				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

				Management mgt = new Management { Url = serviceUrl };
				mgt.DeleteMobileAppTheme(button.CommandArgument.ToString());
				grdMobileAppDetailsThemes.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
		protected void btnMobileAppDetailsAddTheme_Click(object sender, EventArgs e)
		{
			try
			{
				MobileAppThemeId = null;
				LoadMobileAppThemeDetails();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnMobileAppDetailsSave_Click(object sender, EventArgs e)
		{
			try
			{
				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

				Management mgt = new Management	{ Url = serviceUrl };
				bool mfaSetting = false; //temporary as we're not saving this here, service doesn't actually pull this value.
				mgt.SaveMobileApp(
					hdnMobileAppDetailsId.Value,
					txtMobileAppDetailsName.Text,
					txtMobileAppDetailsDescription.Text,
					mfaSetting,
					mfaSetting,
					chkNutritionEnabled.Checked);

				MobileAppId = null;
				LoadMobileApps();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
		protected void btnMobileAppDetailsCancel_Click(object sender, EventArgs e)
		{
			try
			{
				LoadMobileApps();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}		
		#endregion

		#region MobileAppThemeDetails
		protected void LoadMobileAppThemeDetails(string mobileAppThemeId = "")
		{
			try
			{
				ShowPanel(pnlMobileAppThemeDetails);
				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
				Management mgt = new Management { Url = serviceUrl };
				
				DataTable themeAccessCodes = JsonConvert.DeserializeObject<DataTable>(mgt.GetMobileAppThemeAccessCodes(SelectedCompanyIdentifier));
				ddlMobileAppThemeDetailsTheme.Items.Clear();
				ddlMobileAppThemeDetailsTheme.Items.Add(new ListItem());
				foreach (DataRow dr in themeAccessCodes.Rows)
                {
					ddlMobileAppThemeDetailsTheme.Items.Add(new ListItem($"{dr["ThemeId"]} - {dr["ClientUri"]}", dr["AccessCode"].ToString()));
                }

				if (string.IsNullOrEmpty(mobileAppThemeId))
				{
					hdnMobileAppThemeId.Value = string.Empty;
					ddlMobileAppThemeDetailsTheme.SelectedIndex = 0;
					ddlMobileAppThemeDetailsTheme.Enabled = true;
					hdnMobileAppThemeDetailsTheme.Value = string.Empty;
					txtMobileAppThemeDetailsThemeMediaPath.Text = string.Empty;
					hdnMobileAppThemeDetailsThemeMediaPath.Value = string.Empty;
					txtMobileAppThemeDetailsBaseThemeFolder.Text = string.Empty;
					hdnMobileAppThemeDetailsBaseThemeFolder.Value = string.Empty;
					grdMobileAppThemeDetailsLocations.Visible = false;
					

					btnMobileAppThemeDetailsAddLocation.Visible = false;
					btnMobileAppThemeDetailsSave.Visible = CheckUserPermission(Permissions.MobileApp_ThemeAdd);
				}
				else
				{
					DataTable mobileApps = JsonConvert.DeserializeObject<DataTable>(mgt.GetMobileAppThemes(SelectedCompanyIdentifier, MobileAppId, mobileAppThemeId));
					DataRow dr = (mobileApps.Select($"MobileAppThemeId = '{mobileAppThemeId}'"))[0];

					hdnMobileAppThemeId.Value = mobileAppThemeId;
					ddlMobileAppThemeDetailsTheme.SelectedValue = dr["AccessCode"].ToString();
					ddlMobileAppThemeDetailsTheme.Enabled = false;
					hdnMobileAppThemeDetailsTheme.Value = dr["AccessCode"].ToString();
					txtMobileAppThemeDetailsThemeMediaPath.Text = dr["ThemeMediaPath"].ToString();
					hdnMobileAppThemeDetailsThemeMediaPath.Value = dr["ThemeMediaPath"].ToString();
					txtMobileAppThemeDetailsBaseThemeFolder.Text = dr["BaseThemeFolder"].ToString();
					hdnMobileAppThemeDetailsBaseThemeFolder.Value = dr["BaseThemeFolder"].ToString();
					grdMobileAppThemeDetailsLocations.Visible = true;
					MobileappThemeMediaPath = dr["ThemeMediaPath"].ToString();
					MobileappBaseThemeFolder = dr["BaseThemeFolder"].ToString();
					grdMobileAppThemeDetailsLocations.Rebind();

					btnMobileAppThemeDetailsAddLocation.Visible = CheckUserPermission(Permissions.MobileApp_RevenueCenterAdd);
					btnMobileAppThemeDetailsSave.Visible = CheckUserPermission(Permissions.MobileApp_ThemeEdit);
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
		protected void grdMobileAppThemeDetailsLocations_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			try
			{
				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
				Management mgt = new Management { Url = serviceUrl };
				DataTable mobileAppLocations = JsonConvert.DeserializeObject<DataTable>(mgt.GetMobileAppLocations(SelectedCompanyIdentifier, MobileAppThemeId, ""));
				grdMobileAppThemeDetailsLocations.DataSource = mobileAppLocations;
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void lnkEditMobileAppLocation_Click(object sender, EventArgs e)
		{
			try
			{
				LinkButton link = sender as LinkButton;
				MobileAppLocationId = link.CommandArgument.ToString();
				LoadMobileAppLocationDetails(link.CommandArgument.ToString());
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
		protected void btnMobileAppThemeDetailsAddLocation_Click(object sender, EventArgs e)
		{
			try
			{
				MobileAppLocationId = null;
				LoadMobileAppLocationDetails();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnDeleteMobileAppLocation_Click(object sender, EventArgs e)
		{
			try
			{
				ImageButton button = sender as ImageButton;
				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

				Management mgt = new Management { Url = serviceUrl };
				mgt.DeleteMobileAppLocation(button.CommandArgument.ToString());
				grdMobileAppThemeDetailsLocations.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnMobileAppThemeDetailsSave_Click(object sender, EventArgs e)
		{
			try
			{

				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
				Management mgt = new Management	{ Url = serviceUrl };
				mgt.SaveMobileAppTheme(
					hdnMobileAppThemeId.Value,
					MobileAppId,
					ddlMobileAppThemeDetailsTheme.SelectedValue,
					txtMobileAppThemeDetailsThemeMediaPath.Text,
					txtMobileAppThemeDetailsBaseThemeFolder.Text);

				MobileAppThemeId = null;
				LoadMobileAppDetails(MobileAppId);
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
		protected void btnMobileAppThemeDetailsCancel_Click(object sender, EventArgs e)
		{
			try
			{
				MobileAppThemeId = null;
				LoadMobileAppDetails(MobileAppId);
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
		#endregion

		#region MobileAppLocationDetails
		protected void LoadMobileAppLocationDetails(string mobileAppLocationId = "")
		{
			try
			{
				ShowPanel(pnlMobileAppLocationDetails);
				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
				Management mgt = new Management { Url = serviceUrl };

                System.Collections.Generic.List<Common.API.Locations> lsLocations = Common.API.Locations.GetAllLocationsForCompany(SelectedCompany);
				ddlMobileAppLocationDetailsLocation.Items.Clear();
				ddlMobileAppLocationDetailsLocation.Items.Add(new ListItem());
				List<ListItem> sortedLsLocations = new List<ListItem>();
				foreach (Common.API.Locations location in lsLocations)
				{
					sortedLsLocations.Add(new ListItem(location.Name, location.LocationIdentifier));
				}
				sortedLsLocations.Sort((ListItem a, ListItem b) => a.Text.CompareTo(b.Text));
				ddlMobileAppLocationDetailsLocation.Items.AddRange(sortedLsLocations.ToArray());
				DataTable registrationCodes = JsonConvert.DeserializeObject<DataTable>(mgt.GetMobileAppRegistrationCodes(SelectedCompanyIdentifier));
				ddlMobileAppLocationDetailsRegistrationCode.Items.Clear();
				ddlMobileAppLocationDetailsRegistrationCode.Items.Add(new ListItem());
				foreach(DataRow dr in registrationCodes.Rows)
                {
					ddlMobileAppLocationDetailsRegistrationCode.Items.Add(new ListItem(dr["RegCode"].ToString(), dr["RegCodeId"].ToString()));
				}
				grdMobileAppLocationDetailsRegistrationCodes.DataSource = registrationCodes;
				grdMobileAppLocationDetailsRegistrationCodes.Rebind();

				if (string.IsNullOrEmpty(mobileAppLocationId))
				{
					hdnMobileAppLocationDetailsId.Value = mobileAppLocationId;
					ddlMobileAppLocationDetailsLocation.SelectedIndex = 0;
					ddlMobileAppLocationDetailsLocation.Enabled = true;
					hdnMobileAppLocationDetailsLocation.Value = string.Empty;
					txtMobileAppLocationDetailsDisplayName.Text = string.Empty;
					hdnMobileAppLocationDetailsDisplayName.Value = string.Empty;
					ddlMobileAppLocationDetailsRegistrationCode.SelectedIndex = 0;
					txtMobileAppLocationDetailsDefaultColor.Text = string.Empty;
					hdnMobileAppLocationDetailsDefaultColor.Value = string.Empty;
					cbxMobileAppLocationDetailsLocationEnabled.Checked = false;
					hdnMobileAppLocationDetailsLocationEnabled.Value = "false";
					cbxMobileAppLocationDetailsActive.Checked = true;
					hdnMobileAppLocationDetailsActive.Value = "true";

					btnMobileAppLocationDetailsSave.Visible = CheckUserPermission(Permissions.MobileApp_RevenueCenterAdd);
				}
				else
				{
					DataTable mobileAppLocations = JsonConvert.DeserializeObject<DataTable>(mgt.GetMobileAppLocations(SelectedCompanyIdentifier, MobileAppThemeId, mobileAppLocationId));
					DataRow dr = (mobileAppLocations.Select($"MobileLocationId = '{mobileAppLocationId}'"))[0];

					hdnMobileAppLocationDetailsId.Value = mobileAppLocationId;
					ddlMobileAppLocationDetailsLocation.SelectedValue = dr["LocationId"].ToString();
					ddlMobileAppLocationDetailsLocation.Enabled = false;
					hdnMobileAppLocationDetailsLocation.Value = dr["LocationId"].ToString();
					txtMobileAppLocationDetailsDisplayName.Text = dr["Title"].ToString();
					hdnMobileAppLocationDetailsDisplayName.Value = dr["Title"].ToString();
					ddlMobileAppLocationDetailsRegistrationCode.SelectedValue = dr["RegCodeId"].ToString();
					hdnMobileAppLocationDetailsRegistrationCode.Value = dr["RegCodeId"].ToString();
					txtMobileAppLocationDetailsDefaultColor.Text = dr["DefaultColor"].ToString();
					hdnMobileAppLocationDetailsDefaultColor.Value = dr["DefaultColor"].ToString();
					cbxMobileAppLocationDetailsLocationEnabled.Checked = (bool)dr["LocationEnabled"];
					hdnMobileAppLocationDetailsLocationEnabled.Value = dr["LocationEnabled"].ToString();
					cbxMobileAppLocationDetailsActive.Checked = (bool)dr["Active"];
					hdnMobileAppLocationDetailsActive.Value = dr["Active"].ToString();

					btnMobileAppLocationDetailsSave.Visible = CheckUserPermission(Permissions.MobileApp_RevenueCenterEdit);
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnMobileAppLocationDetailsSaveRegistrationCode_Click(object sender, EventArgs e)
		{
			try
			{
				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
				Management mgt = new Management { Url = serviceUrl };
				mgt.SaveMobileAppRegistrationCode(txtMobileAppLocationDetailsAddRegistrationCodeNew.Text, SelectedCompanyIdentifier);
				txtMobileAppLocationDetailsAddRegistrationCodeNew.Text = string.Empty;

				// reload the registration codes
				string currentRegistrationCode = ddlMobileAppLocationDetailsRegistrationCode.SelectedValue;
				DataTable registrationCodes = JsonConvert.DeserializeObject<DataTable>(mgt.GetMobileAppRegistrationCodes(SelectedCompanyIdentifier));
				ddlMobileAppLocationDetailsRegistrationCode.Items.Clear();
				ddlMobileAppLocationDetailsRegistrationCode.Items.Add(new ListItem());
				foreach (DataRow dr in registrationCodes.Rows)
				{
					ddlMobileAppLocationDetailsRegistrationCode.Items.Add(new ListItem(dr["RegCode"].ToString(), dr["RegCodeId"].ToString()));
				}
				ddlMobileAppLocationDetailsRegistrationCode.SelectedValue = currentRegistrationCode;
				grdMobileAppLocationDetailsRegistrationCodes.DataSource = registrationCodes;
				grdMobileAppLocationDetailsRegistrationCodes.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnMobileAppLocationDetailsSave_Click(object sender, EventArgs e)
		{
			try
			{
				string serviceUrl = NEXTEP.Gateway.Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
				Management mgt = new Management
				{
					Url = serviceUrl
				};
				int registrationCodeId = 0;
				string CssVersion = FrontEndFrameworkVersion();
				int.TryParse(ddlMobileAppLocationDetailsRegistrationCode.SelectedValue, out registrationCodeId);
				mgt.SaveMobileAppLocation(
					hdnMobileAppLocationDetailsId.Value,
					txtMobileAppLocationDetailsDisplayName.Text,
					ddlMobileAppLocationDetailsLocation.SelectedValue,
					string.Empty, //locationState,
					cbxMobileAppLocationDetailsLocationEnabled.Checked,
					true, //locationEnabledSpecified,
					cbxMobileAppLocationDetailsActive.Checked,
					true, //activeSpecified
					MobileAppThemeId,
					registrationCodeId,
					true, // regCodeIdSpecified
					txtMobileAppLocationDetailsDefaultColor.Text,
					CssVersion.Contains("5.2")); 

				MobileAppLocationId = null;
				LoadMobileAppThemeDetails(MobileAppThemeId);
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
		
		protected void btnMobileAppLocationDetailsCancel_Click(object sender, EventArgs e)
		{
			try
			{
				MobileAppLocationId = null;
				LoadMobileAppThemeDetails(MobileAppThemeId);
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
		#endregion

		public void ShowPanel(Control showPanel)
		{
			try
			{
				MobileAppProgBar.AssociatedUpdatePanelID = showPanel.ID;

				pnlMobileAppList.Visible = false;
				pnlMobileAppDetails.Visible = false;
				pnlMobileAppThemeDetails.Visible = false;
				pnlMobileAppLocationDetails.Visible = false;

				showPanel.Visible = true;
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		private bool CheckUserPermission(Permissions permissionName)
        {
            if (CurrentUser.IsSuperUser)
            {
                return true;
            }
            else
            {
                return CurrentUser.GetRights(permissionName) == PermissionRights.Full;
            }
        }

		public string MediaTempPath
		{
			get
			{
				if (HttpContext.Current.Session["Mobilemediatemppath"] == null)
				{
					string mediaGuid = HttpContext.Current.Session.SessionID;

					string path = Path.Combine(Common.Utilities.WebFilePathUtility.MediaTempPath, (mediaGuid + "_" + "_" + SelectedCompanyIdentifier + "_" + MobileAppThemeName + "_media_"));
					HttpContext.Current.Session["Mobilemediatemppath"] = path;
				}


				return HttpContext.Current.Session["Mobilemediatemppath"].ToString();
			}
			set
			{
				HttpContext.Current.Session["Mobilemediatemppath"] = value;
			}
		}

        
       
		private string  FrontEndFrameworkVersion()
        {
			bool isProductTheme = false;
			string frontEndFrameworkVersion = "3.4.1";
			DataRow dr = Common.API.Themes.GetThemeByThemeName(MobileAppThemeName, SelectedCompanyId.ToString());
			if (dr != null)
			{
				ProductThemeName = dr["ProductThemeName"].ToString();
				isProductTheme = !(string.IsNullOrEmpty(ProductThemeName));
			}
		
			string themeConfigFile = LoadMediaFile("Media", "themeconfig.xml", isProductTheme);

			Logger.Publish(Log.LogLevel.Informational, $"isProductTheme {isProductTheme} themeConfigFile {themeConfigFile}");
			if (File.Exists(themeConfigFile))
            {
                XmlDocument themeConfig = new XmlDocument();
                themeConfig.Load(themeConfigFile);
				if (themeConfig.DocumentElement.HasAttribute("frontendframeworkversion"))
                {
					frontEndFrameworkVersion = themeConfig.DocumentElement.GetAttribute("frontendframeworkversion");
				}
            }
			return frontEndFrameworkVersion;
		}
        private string LoadMediaFile(string mediaFolder, string mediaFile, bool isProductTheme = false)
        {

            string fullPath = "";
            if (isProductTheme && !Directory.Exists(mediaFolder))
            {
				//we can put here 'MobileThemes' instead 'ProductThemes if we have assurance that 'MobileThemes' folder will exist on server;
				return Path.Combine(HttpContext.Current.Server.MapPath("~\\ProductThemes"), ProductThemeName, mediaFolder, mediaFile);
            }
            else
            {
                fullPath = MediaTempPath + "_" + mediaFolder.Replace("\\", "_") + "_" + mediaFile;
            }

                if (!File.Exists(fullPath))
                {
                    Common.Licensing.PublishSoftwareUpdate.FileTransferStream fts = null;
                    Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse update = new Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse();
					//file doesn't exist. need to pull from licensing.
					fts = update.DownloadFile(SelectedCompanyIdentifier, MobileAppThemeName, Common.Licensing.PublishSoftwareUpdate.FileType.Media,"", mediaFile);
                    if (fts == null)
                    {
                       
                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Mobileapp.LoadMediaFile() - unable to load themeconfig for mobileapp. Licensing returned null for Company: " + SelectedCompanyIdentifier + ", Theme: " + MobileAppThemeName + ", MediaFolder: " + "" + ", MediaFile: " + mediaFile);
                        
                    }
                    else 
                    {
                        File.WriteAllBytes(fullPath, fts.fileData);
                    }

				}

            return fullPath;
        }
    }
}