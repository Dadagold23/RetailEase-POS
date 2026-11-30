using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using Telerik.Web.UI;


namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class SavedMenus : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                BindGrids(CurrentLocation.LocationId);
            }

        }
            
        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            // Access to all
     
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get
            {
                //this doesn't matter because AllPermissionForView is being returned
                return Common.Enumerations.Permissions.MenuManagement_Access;
            }
        }

        protected override Common.Enumerations.Permissions[] AllPermissionForView
        {
            get
            {
                Common.Enumerations.Permissions[] perms = new Common.Enumerations.Permissions[2];
                perms[0] = Common.Enumerations.Permissions.MenuManagement_Access;
                perms[1] = Common.Enumerations.Permissions.MenuManagement_PriceManagement;
                return perms;
            }
        }


        public void BindGrids(string locationId)
        {
            DataSet ds = Common.API.MenuManagement.GetSavedMenusForLocation(CurrentCompany, locationId);
            rgSavedMenus.DataSource = ds;
            rgSavedMenus.DataBind();
        }


        protected void rgSavedMenus_ItemCommand(object sender, GridCommandEventArgs e)
        {

            GridDataItem item = (GridDataItem)e.Item;
            int id = (Int32)item.GetDataKeyValue("locationMenuId");

            switch (e.CommandName)
            {

                case "Edit":
                    //check if the menu selected is in locationmenuSaves or LocationMenus table
                    bool loaded = Common.API.MenuManagement.IsMenuLoaded(CurrentCompany, id.ToString(),CurrentLocation.LocationId);

                    if (!loaded)
                    {
                        // Get the saved menu for the selected menu-- Added a parameter to already existing method
                        CurrentMenuValues.LoadUpMenu(CurrentCompany, CurrentLocation.LocationId,  id.ToString(), false, true);
                    }
                    else
                    {  // Get the published menu for the selected menu
                        CurrentMenuValues.LoadUpMenu(CurrentCompany, CurrentLocation.LocationId, id.ToString(), false, false);
                    }

                    Response.Redirect("~/Web/MenuManagement/Menu.aspx");
                    break;


                case "DeleteMenu":

                    bool isActive = Common.API.MenuManagement.CheckIfMenuIsActive(CurrentCompany, CurrentLocation.LocationId, e.CommandArgument.ToString());
                    if (!isActive)
                    {

                        bool isDeleted = Common.API.MenuManagement.DeleteSavedMenusForLocation(CurrentCompany, CurrentLocation.LocationId, e.CommandArgument.ToString());
                        if (isDeleted)
                        {
                            BindGrids(CurrentLocation.LocationId);
                            CurrentMenuValues.ClearCurrentMenus();
                        }
                        else
                        {
                            string script = "alert('Cannot delete this menu, this is the only menu for the location.')";
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "ServerControlScript", script, true);
                        }
                    }

                    else
                    {
                        string script = "alert('Cannot delete active menu for the location')";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "ServerControlScript", script, true);
                    }
                    break;

                case "PreviewMenu":


                    loaded = Common.API.MenuManagement.IsMenuLoaded(CurrentCompany, id.ToString(), CurrentLocation.LocationId);

                    if (!loaded)
                    {
                        // Get the saved menu for the selected menu
                        CurrentMenuValues.LoadUpMenu(CurrentCompany, CurrentLocation.LocationId, id.ToString(), false, true);
                    }
                    else
                    {  // Get the loaded copy for the selected menu
                        CurrentMenuValues.LoadUpMenu(CurrentCompany, CurrentLocation.LocationId, id.ToString(), false, false);
                    }

                   Common.API.Locations loc = Common.API.Locations.GetLocation(Session["LocationId"].ToString());
                   NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.SetCurrentPreviewSettings(loc.CompanyIdentifier, loc.Theme.ThemeName, loc.LocationIdentifier);
                   ScriptManager.RegisterStartupScript(this, this.GetType(), "ServerControlScript", "PreviewMenu();", true);
                   break;

                case "RenameMenu":

                    string menuName = newMenuName.Value;
                    bool doesExist = Common.API.MenuManagement.CheckIfNameAlreadyExist(CurrentCompany, CurrentLocation.LocationId, menuName);
                    if (!doesExist && !String.IsNullOrWhiteSpace(menuName))
                    {
                        Common.API.MenuManagement.RenameExistingMenu(CurrentCompany, CurrentLocation.LocationId, e.CommandArgument.ToString(), menuName);
                    }
                    else
                    {
                        if (doesExist)
                        {
                            string script = "alert('Menu with this name already exists for the location, Please enter new name')";
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "ServerControlScript", script, true);
                        }
                        else if (String.IsNullOrWhiteSpace(menuName))
                        {
                            string script = "alert('Please enter valid name,it cannot take empty string')";
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "ServerControlScript", script, true);

                        }
                    }

                    BindGrids(CurrentLocation.LocationId);
                    break;
            }

        }

        protected void btnDone_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }
    }
}