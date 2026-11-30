using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using System.Data;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview
{   
	public partial class PreviewLocations : BasePage
	{

		public override bool AllowCompanyChange
		{
			get
			{
				return true;
			}
		}

		public override bool AllowLocationChange
		{
			get
			{
				return false;
			}
		}

		protected void Page_Load(object sender, EventArgs e)
		{
			if (!Page.IsPostBack)
			{
				//set the data source based on security
				if (CurrentUser.HasCustomerMaintenanceAccess())
				{
                    dgLocations2.DataSource = GetLocationForUser(CurrentUser, CurrentCompany);
				}
				else
				{
					dgLocations2.DataSourceID = "LocationsDataSourceUser";
				}

				Common.API.Users.SetLastModule(User.Identity.Name, "ComingSoon");

				InitControls();
			}
		}

        public static List<DataRow> GetLocationForUser(Users currentUser, Company currentCompany)
        {
            List<DataRow> previewLocations = new List<DataRow>();
            DataSet locations = UserLocations.GetLocationsForUserAndCompany(currentUser.UserName, currentCompany);
            if (locations.Tables[0] != null)
            {
                foreach (DataRow dr in locations.Tables[0].Rows)
                {
                    Locations loc = Locations.GetLocation(dr["LocationId"].ToString());
                    if (loc.IsPreview)
                        previewLocations.Add(dr);
                }
            }
            return previewLocations;
        }

		public override void CompanyChanged()
		{
			InitControls();
		}

		private void InitControls()
		{
			ViewState["SearchFor"] = null;
			txtSearch.Text = "";
			BindLocations();
		}


		protected void LocationsDataSource_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
		{
			if (ViewState["SearchFor"] != null) { }
				//LocationsDataSource.FilterExpression = "(Name Like '%" + ViewState["SearchFor"].ToString() + "%' OR LocationIdentifier Like '%" + ViewState["SearchFor"].ToString() + "%')";
		}

		protected void LocationsDataSourceUser_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
		{
            if (ViewState["SearchFor"] != null)
                LocationsDataSourceUser.FilterExpression = "(Name Like '%" + ViewState["SearchFor"].ToString() + "%' OR LocationIdentifier Like '%" + ViewState["SearchFor"].ToString() + "%')";
        }

        protected void btnSearch_Click(object sender, EventArgs e)
		{
			ViewState["SearchFor"] = txtSearch.Text.Replace("'", "''");
			if (dgLocations2.DataSourceID == "LocationsDataSourceUser")
			{
                LocationsDataSourceUser.FilterExpression = "(Name Like '%" + ViewState["SearchFor"].ToString() + "%' OR LocationIdentifier Like '%" + ViewState["SearchFor"].ToString() + "%')";
                LocationsDataSourceUser.DataBind();
            }
			else
			{
                List<DataRow> locationList = GetLocationForUser(CurrentUser, CurrentCompany);
                List<DataRow> filteredLocationList = new List<DataRow>();
                foreach (DataRow dr in locationList)
                {
                    if (dr["Name"].ToString().ToLower().Contains(ViewState["SearchFor"].ToString().ToLower()))
                        filteredLocationList.Add(dr);
                }
                dgLocations2.DataSource = filteredLocationList;
                dgLocations2.DataBind();
            }
		}

		private void BindLocations()
		{
			if (dgLocations2.DataSourceID == "LocationsDataSourceUser")
			{
				dgLocations2.DataSource = GetLocationForUser(CurrentUser, CurrentCompany);
            }
			else
			{
				LocationsDataSourceUser.DataBind();
			}
			dgLocations2.DataBind();
		}


		private void ShowPreview(string locationId)
		{
			string id = locationId;

			CurrentMenuValues.OrderProcessId = "";

			Common.API.Locations loc = Locations.GetLocation(id);
			Common.API.Themes theme = loc.Theme;

			CurrentMenuValues.ThemeName = theme.ThemeName;
			CurrentMenuValues.ItemEditMode = CurrentMenuValues.ItemEditModeEnum.LocalItemEdit;
            CurrentUser.SetLastLocationId(id);
			Session["LocationId"] = id;
			
			CurrentMenuValues.LocationId = id;
			CurrentMenuValues.IsPreviewAvailable = true;

            string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, locationId);

            Common.API.MenuManagement menu = new Common.API.MenuManagement(CurrentCompany, id, locationMenuId, Common.API.MenuManagement.MenuManagementSource.LastPublished);
			Session["LoadedUDFXml"] = menu.UDFXml;
            Session["LoadedSystemXml"] = Common.API.MenuManagement.GetSystemXml(CurrentMenuValues.LocationId);
            Session["LoadedTemplatesXml"] = menu.TemplatesXml;
			Session["SavedDayPartsXml"] = menu.DayPartsXml;
			Session["LoadedDayPartsXml"] = menu.DayPartsXml;
			Session["SavedItemsXml"] = menu.ItemsXml;
            Session["LoadedItemsXml"] = menu.ItemsXml;
            Session["LoadedItemsXml_Doc"] = null;
            Session["SavedMenusXml"] = menu.MenusXml;
			Session["LoadedMenusXml"] = menu.MenusXml;
            Session["LoadedMenusXml_Doc"] = null;
            Session["SavedMenuBoardsXml"] = menu.MenuBoardsXml;
			Session["LoadedMenuBoardsXml"] = menu.MenuBoardsXml;
            
            Session["SavedMenuBoardTemplatesXml"] = menu.MenuBoardTemplatesXml;
			Session["LoadedMenuBoardTemplatesXml"] = menu.MenuBoardTemplatesXml;
			Session["LoadedPriceLevelsXml"] = menu.PriceLevelsXml;
			Session["SavedEOSMenusXml"] = menu.EOSMenusXml;
			Session["LoadedEOSMenusXml"] = menu.EOSMenusXml;
            Session["LoadedEOSMenusXml_Doc"] = null;
            Session["LoadedEOSTemplatesXml"] = menu.EOSTemplatesXml;
			Session["SavedDDMDXml"] = menu.DDMDXml;
			Session["LoadedDDMDXml"] = menu.DDMDXml;
			Session["LoadedDDMDTemplatesXml"] = menu.DDMDTemplates;
			   
			//CurrentMenuValues.LoadOrderProcess(true);
			CurrentMenuValues.IsPreviewMode = true;
            
            HttpContext.Current.Session["LocationMenuId"] = locationMenuId;

		   
		   // Common.API.Locations loc = Common.API.Locations.GetLocation(locationId);
			NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.SetCurrentPreviewSettings(loc.CompanyIdentifier, loc.Theme.ThemeName, loc.LocationIdentifier);
			ClientScript.RegisterStartupScript(this.GetType(), "ShowPreview", "PreviewMenu();", true);
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.Previews_Access; }
		}

		protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
		{

		}

		protected void dgLocations2_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
		{
			try
			{
				switch (e.CommandName)
				{
					case "Sort":
					case "Page":
						BindLocations();
						break;
					case "SelectLocation":
						ShowPreview(e.CommandArgument.ToString());
						break;
				}
			}
			catch (System.Threading.ThreadAbortException)
			{
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}
	}
}