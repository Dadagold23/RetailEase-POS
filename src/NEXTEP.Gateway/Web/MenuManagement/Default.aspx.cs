using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class Default : BasePage
    {
        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }
        public override Common.API.CompanyNotes.CompanyNotesApplicationType DefaultCompanyNotesType
        {
            get
            {
                return CompanyNotes.CompanyNotesApplicationType.MenuManagement;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            dsThemes.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            //dsCorporateItems.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

            if (!Page.IsPostBack)
            {
                Common.API.Users.SetLastModule(User.Identity.Name, "MenuManagement");
                dsThemes.DataBind();
                ddlThemes.DataBind();
                BindCorporate();

                Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

                if (status.IsLocked)
                {
                    NEXTEP.Gateway.Common.API.Locking menuLock = NEXTEP.Gateway.Common.API.Locking.GetLockByLocationId(LocationId);

                    if (menuLock != null)
                    {
                        if (menuLock.LockedByUser != new Guid(UserId)
                            && DateTime.Now > menuLock.LockedDate)
                        {
                            string message = String.Format(Resources.NotificationMessages.Location_NA_MenuLockedWaiting, menuLock.lockedByUserName);

                            AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, message, status.IsLocked);

                            pnlSearch.Visible = false;
                            pnlCorporateList.Visible = false;
                        }
                    }
                    else
                    {
                        AddNotificationError(Resources.ErrorMessages.Locking_FailedToGetLock);
                    }
                }
            }
        }

        protected void ddlThemes_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindCorporate();
        }

        private void BindCorporate()
        {
            Guid? themeId = null;
            if (ddlThemes.SelectedValue.Length > 0)
            {
                themeId = new Guid(ddlThemes.SelectedValue);
            }
            dgCorporateItemLists.DataSource = NEXTEP.Gateway.OrderProcess.OrderProcess.GetOrderProcessByCompany(CurrentCompany, themeId, CurrentUser);
            dgCorporateItemLists.DataBind();
        }

        public override void CompanyChanged()
        {
            BindCorporate();
        }

        protected void ddlThemes_OnDataBound(object sender, EventArgs e)
        {
            if (ddlThemes.Items.Count > 0 && Session["MM_ThemeId"] != null && Session["MM_ThemeId"].ToString().Length > 0)
            {
                ListItem item = ddlThemes.Items.FindByValue(Session["MM_ThemeId"].ToString());
                if (item != null)
                {
                    ddlThemes.SelectedValue = item.Value;
                }
            }
        }

        private void LoadAssets(string id, bool loadSave)
        {
            try
            {
                CurrentMenuValues.LoadUpMenu(CurrentCompany, id, null, true, loadSave);
                Response.Redirect("~/Web/MenuManagement/Items.aspx?corp=true", false);
                //Response.Redirect("~/Web/MenuManagement/ItemsCorp.aspx", false);
            }
            catch (Exception ex)
            {
                AddNotificationError("Unable to load corporate items.");
                Common.API.Logger.Publish(ex);
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.MenuManagement_CorporateItems; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {

        }

        protected void dgCorporateItemLists_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case "Sort":
                        BindCorporate();
                        break;
                    case "SelectCorp":
                        LoadAssets(e.CommandArgument.ToString(), false);
                        break;
                    case "SavedCopy":
                        LoadAssets(e.CommandArgument.ToString(), true);
                        break;
                    case "DeleteSavedCopy":
                        OrderProcess.OrderProcess.DeleteOrderProces(NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepSqlConnection(), new Guid(e.CommandArgument.ToString()));
                        BindCorporate();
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

        protected void dgCorporateItemLists_PageIndexChanged(object sender, Telerik.Web.UI.GridPageChangedEventArgs e)
        {
            BindCorporate();
        }

        protected void dgCorporateItemLists_PageSizeChanged(object sender, Telerik.Web.UI.GridPageSizeChangedEventArgs e)
        {
            BindCorporate();
        }
    }
}
