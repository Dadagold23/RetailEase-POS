using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.Web.MenuManagement.Preview;
using Microsoft.AspNet.SignalR;
using System.Xml;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Services;
using System.Web.Script.Services;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class Menu : BasePage
    {

        public override Common.API.CompanyNotes.CompanyNotesApplicationType DefaultCompanyNotesType
        {
            get
            {
                return Common.API.CompanyNotes.CompanyNotesApplicationType.MenuManagement;
            }
        }


        public override bool ShowWarningOnLocationChange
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
                return true;
            }
        }

        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

        public override void CompanyChanged()
        {
            CurrentMenuValues.ClearCurrentMenus();
            //DoLoadLocation();
        }

        public override void LocationChanged()
        {
            CurrentMenuValues.ClearCurrentMenus();
            LoadLocation();
            if (_afterPreRender)
            {
                DoLoadLocation();
            }
        }

        private bool _loadLocation = false;

        private void LoadLocation()
        {
            _loadLocation = true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    LoadLocation();
                    Common.Enumerations.PermissionRights rights_ImportItems = Common.Enumerations.PermissionRights.None;
                    rights_ImportItems = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_ImportItems);
                    if (rights_ImportItems != Common.Enumerations.PermissionRights.None)
                    {
                        divImport.Visible = true;
                    }
                    else
                    {
                        divImport.Visible = false;

                    }

                    Common.API.Users.SetLastModule(User.Identity.Name, "MenuManagement");
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private bool ShouldShowSplashButton()
        {
            //check for splash Layouts (splash = true) if none then hide 
            bool shouldShowSplashButton = false;
            if (Session["LoadedDDMDTemplatesXml"] != null)
            {
                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(Session["LoadedDDMDTemplatesXml"].ToString());
                XmlNodeList layoutsList = xDoc.DocumentElement.SelectNodes("/LAYOUTS/LAYOUT");
                foreach (XmlNode n in layoutsList)
                {
                    if (n.Attributes["splash"]!=null&&n.Attributes["splash"].Value.ToLower() == "true")
                    {
                        shouldShowSplashButton = true;
                        break;
                    }
                }
            }
            return shouldShowSplashButton;
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            HttpContext.Current.Session["ItemDataSource"] = null;

            if (_loadLocation)
            {
                DoLoadLocation();
            }

            _afterPreRender = true;

            if (HttpContext.Current.Session["CurrentMenuName"] == null)
            {
                HttpContext.Current.Session["CurrentMenuName"] = "Default";
            }
        }


        protected void Page_PreRenderComplete(object sender, EventArgs e)
        {
            Common.Enumerations.PermissionRights menuRights = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_Access);
            Common.Enumerations.PermissionRights priceManRights = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_PriceManagement);
            Common.Enumerations.PermissionRights thirdPartySyncRights = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_ThirdPartyMenuSync);

            if (menuRights == Common.Enumerations.PermissionRights.None)
            {
                divDayparts.Visible = false;
                divDDMD.Visible = false;
                divEOS.Visible = false;
                divImport.Visible = false;
                divItems.Visible = false;
                divThirdPartyMenuSync.Visible = false;
                divKiosk.Visible = false;
                divMenuBoard.Visible = false;
                divOrderInfo.Visible = false;
                divPreview.Visible = false;
            }

            if (CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_ComboManagement) != Common.Enumerations.PermissionRights.Full)
            {
                divComboManagement.Visible = false;
            }

            if (thirdPartySyncRights == Common.Enumerations.PermissionRights.None)
            {
                divThirdPartyMenuSync.Visible = false;
            }

            if (priceManRights == Common.Enumerations.PermissionRights.None)
            {
                divPriceMan.Visible = false;
            }
        }

        private bool _afterPreRender = false;

        private void DoLoadLocation()
        {
            if (CurrentCompany.CompanyIdentifier != CurrentLocation.CompanyIdentifier)
            {
                CurrentMenuValues.ClearCurrentMenus();
                SetMenuTitle();
                return;
            }

            string loadUpLocationMenuId = null;
            if (Session["LoadUpLocationMenuId"] != null)
            {
                loadUpLocationMenuId = Session["LoadUpLocationMenuId"].ToString();
            }
            Session["LoadUpLocationMenuId"] = null;

            ViewState["CurrentLocationId"] = CurrentLocation.LocationId;
            ViewState["CurrentCompanyId"] = CurrentCompany.CompanyId;
            ViewState["CurrentUserName"] = CurrentUser.UserName;

            _loadLocation = false;
            Locking menuLock = null;

            try
            {
                Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

                if (CurrentLocation.IsPreview && CurrentUser.Company.CompanyIdentifier != "NEX")
                {
                    //don't allow edit on preview locations for nex customers
                    AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, Resources.NotificationMessages.Location_NA_LocationIsPreview);
                    pnlMenu.Visible = false;
                    pnlBtnMenu.Visible = false;
                }
                else
                {
                    //if this location is not allowed then show error
                    if (status.IsWaiting )
                    {
                        AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, Resources.NotificationMessages.Location_NA_MenuPublishWaiting, false);
                        pnlMenu.Visible = false;
                        pnlBtnMenu.Visible = false;

                    }
                    else
                    {
                        bool bForceLock = false;

                        if (status.IsLocked)
                        {
                            menuLock = Locking.GetLockByLocationId(LocationId);

                            if (menuLock != null)
                            {
                                if (menuLock.LockedByUser != new Guid(UserId)
                                    && DateTime.Now > menuLock.LockedDate)
                                {
                                    var claimLockUser = Locking.GetClaimLockUser(menuLock.LockingId);
                                    string message = claimLockUser != null
                                        ? string.Format(Resources.NotificationMessages.Location_NA_MenuLockedAndClaimed, menuLock.lockedByUserName, claimLockUser.UserName)
                                        : string.Format(Resources.NotificationMessages.Location_NA_MenuLockedWaiting, menuLock.lockedByUserName);

                                    AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, message, status.IsLocked);

                                    pnlMenu.Visible = false;
                                    pnlBtnMenu.Visible = false;

                                    bForceLock = true;
                                }
                                else if (menuLock.LockedByUser != new Guid(UserId))
                                {
                                    // We need to notify the user that there is a lock in progress
                                    NEXTEP.Gateway.Web.SignalR.LockOutHub.NotifyUserAboutLockout(CurrentUser.UserName, menuLock);
                                }
                            }
                            else
                            {
                                AddNotificationError(Resources.ErrorMessages.Locking_FailedToGetLock);
                            }
                        }

                        if (!bForceLock)
                        {
                            pnlMenu.Visible = true;
                            pnlBtnMenu.Visible = true;

                            if (Request.QueryString["needRefresh"] != null && Request.QueryString["needRefresh"] == "1")
                            {
                                string eosTemplateFile = $"{Server.MapPath("~")}\\{Templates.EOSTEMPLATEFILE}";
                                CurrentMenuValues.LoadUpMenu(CurrentCompany, CurrentLocation.LocationId, loadUpLocationMenuId, false, status.MenuSaveExists, eosTemplateFile);
                                HttpContext.Current.Session["PreviewCurrentlyPreviewing"] = null;
                            }
                            else
                            {
                                //don't load up if already loaded....
                                if (CurrentMenuValues.LocationId != null && CurrentMenuValues.LocationId == LocationId && Request.UrlReferrer != null
                                && (Request.UrlReferrer.ToString().Contains("MenuManagement") || Request.UrlReferrer.ToString().Contains("Audit.aspx") || Request.UrlReferrer.ToString().Contains("PriceManagement"))
                                && CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.LocalItemEdit && !Request.UrlReferrer.ToString().Contains("Publish"))
                                {
                                    //don't load up since they are already loaded...
                                }
                                else
                                {
                                    string eosTemplateFile = $"{Server.MapPath("~")}\\{Templates.EOSTEMPLATEFILE}";
                                    CurrentMenuValues.LoadUpMenu(CurrentCompany, CurrentLocation.LocationId, loadUpLocationMenuId, false, status.MenuSaveExists, eosTemplateFile);
                                    HttpContext.Current.Session["PreviewCurrentlyPreviewing"] = null;
                                }
                            }
                        }
                    }
                }

                if (pnlMenu.Visible)
                {
                    bool visible = false;
                    btnLockOut.Enabled = true;

                    if (Session["LoadedTemplatesXml"] != null && Session["LoadedTemplatesXml"].ToString().Length > 0)
                    {
                        divKiosk.Visible = true;
                        visible = true;
                    }
                    else
                    {
                        divKiosk.Visible = false;
                    }


                    if (Session["LoadedMenuBoardTemplatesXml"] != null && Session["LoadedMenuBoardTemplatesXml"].ToString().Length > 0)
                    {
                        divMenuBoard.Visible = true;
                        visible = true;
                    }
                    else
                    {
                        divMenuBoard.Visible = false;
                    }

                    //no EOS if template does not exist.
                    if (Session["LoadedEOSTemplatesXml"] != null && Session["LoadedEOSTemplatesXml"].ToString().Length > 0)
                    {
                        divEOS.Visible = true;
                        visible = true;
                    }
                    else
                    {
                        divEOS.Visible = false;
                    }

                    // enable / disable third party sync menu option
                    Common.Enumerations.PermissionRights menuSyncRights = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_ThirdPartyMenuSync);
                    ThirdPartyMenuSyncSettings syncSettings = new ThirdPartyMenuSyncSettings(CurrentLocation.Company.CompanyId, CurrentLocation.LocationId);

                    if ((menuSyncRights == Common.Enumerations.PermissionRights.Full || menuSyncRights == Common.Enumerations.PermissionRights.ReadOnly) 
                        && Session["LoadedSystemXml"] != null && Session["LoadedSystemXml"].ToString().Length > 0)
                    {
                        try
                        {  
                            if (syncSettings.SyncIsEnabled)
                            {
                                divThirdPartyMenuSync.Visible = true;

                                SynchronizationType syncType = (SynchronizationType)Enum.Parse(typeof(SynchronizationType), syncSettings.SyncType.ToString());
                                
                                string thirdPartySyncName = ThirdPartyMenuSyncSettings.GetThirdPartyIntegrationName(syncType);
                                string thirdPartySyncDescription = $"Configure Menu Integration Settings to {thirdPartySyncName}";

                                lblThirdPartyMenuSync.Text = thirdPartySyncDescription;
                            }
                            else
                            {
                                
                                divThirdPartyMenuSync.Visible = false;
                            }

                            Session["ThirdPartySyncSettings"] = syncSettings; //store sync settings in session to be used across different pages
                        }
                        catch (Exception ex)
                        {
                            Logger.Publish(ex);
                            divThirdPartyMenuSync.Visible = false;
                        }
                    }
                    else
                    {
                        divThirdPartyMenuSync.Visible = false;
                        Session["ThirdPartySyncSettings"] = syncSettings;
                    }

                    ThirdPartyMenuSyncRun thirdPartyMenuSyncRun = new ThirdPartyMenuSyncRun(CurrentCompany.CompanyId);

                    // Check if sync is already running
                    if (thirdPartyMenuSyncRun.IsRunning(new Guid(CurrentLocation.LocationId)))
                    {
                        base.AddNotificationMsg("Third Party Menu Sync Status", "Sync process is running. The page will be automatically refreshed and the user will be returned to the main page after the sync is complete. See History page for details.");
                    }

                    SignalR.LockOutHub.CheckIfToNotifyUserAboutRefresh(CurrentUser.UserName, CurrentLocation.LocationId);

                    if (Session["LoadedDDMDTemplatesXml"] != null && Session["LoadedDDMDTemplatesXml"].ToString().Length > 0)
                    {
                        divDDMD.Visible = true;
                        visible = true;
                    }
                    else
                    {
                        divDDMD.Visible = false;
                    }

                    if (ShouldShowSplashButton())
                    {
                        divSplash.Visible = true;
                        visible = true;
                    }
                    else
                    {
                        divSplash.Visible = false;
                    }


                    divPreview.Visible = CurrentMenuValues.IsPreviewAvailable;

                    if (!visible)
                    {
                        pnlMenu.Visible = false;
                        pnlBtnMenu.Visible = false;

                        base.AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, Resources.NotificationMessages.Location_NA_NoTemplates);
                    }
                    else
                    {
                        pnlMenu.Visible = true;
                        pnlBtnMenu.Visible = true;

                        bool canLockMenus = false;

                        canLockMenus = CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_MenuLocking) == Common.Enumerations.PermissionRights.Full;

                        if (canLockMenus)
                        {
                            btnLockOut.Visible = true;

                            if (status.IsLocked)
                            {
                                if (menuLock != null && menuLock.LockedByUser == new Guid(UserId) && DateTime.Now <= menuLock.LockedDate)
                                {
                                    btnLockOut.Text = "Lock Out";
                                    btnLockOut.Enabled = false;
                                }
                                else
                                {
                                    btnLockOut.Text = "Unlock";
                                }
                            }
                            else
                            {
                                btnLockOut.Text = "Lock Out";
                            }
                        }
                    }

                    if (CurrentUser.HasCustomerMaintenanceAccess())
                    {
                        divAudit.Visible = true;
                    }


                    //reset preview values when the location changes
                    if (HttpContext.Current.Session["PreviewCurrentlyPreviewing"] == null)
                    {
                        Common.API.Locations loc = Common.API.Locations.GetLocation(LocationId);
                        if (divKiosk.Visible)
                        {
                            NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing = Preview.Utility.CurrentPreviewTypes.KioskUX;
                        }
                        else if (divEOS.Visible)
                        {
                            NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing = Preview.Utility.CurrentPreviewTypes.EOS;
                        }
                        else if (divMenuBoard.Visible)
                        {
                            NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.CurrentlyPreviewing = Preview.Utility.CurrentPreviewTypes.MenuBoard;
                        }

                        NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.SetCurrentPreviewSettings(loc.CompanyIdentifier, loc.Theme.ThemeName, loc.LocationIdentifier);
                    }

                }
            }
            catch (Exception ex)
            {
                HandleException(ex);

                pnlMenu.Visible = false;
                pnlBtnMenu.Visible = false;
            }

            currentMenuName.Visible = false;
            if (HttpContext.Current.Session["CurrentMenuName"] == null)
            {
                HttpContext.Current.Session["CurrentMenuName"] = "Default";
            }

            currentMenuName.Text = HttpContext.Current.Session["CurrentMenuName"].ToString();
            currentMenuName.Visible = true;

            SetMenuTitle();

            //reset the price management order process in case of location change
            Session["PriceManagement_OP"] = null;
        }

        private void SetMenuTitle()
        {
            try
            {
                base.MasterPage.SetCurrentSiteMapNodeTitle("Menus - " + HttpContext.Current.Session["CurrentMenuName"].ToString());
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public  enum MenuManagementArea
        {
            Menus = 0,
            Items = 1,
            DayParts = 2,
            ImportUtility = 3,
            MenuBoards = 4,
            DDMD = 5,
            EOSMenus = 6,
            Audit = 7,
            OrderInfo = 8,
            PriceManagement = 9,
            SavedMenus = 10,
            Languages = 11,
            ComboManagement = 12,
            LockMenu = 13,
            PreviewerDownload = 14,
            Splash = 15,
            ThirdPartyMenuSync = 20
        }

        private void Navigate(MenuManagementArea area)
        {
            SetMenuTitle();

            switch (area)
            {
                case MenuManagementArea.Menus:
                    Response.Redirect("~/Web/MenuManagement/Menus.aspx");
                    break;
                case MenuManagementArea.Items:
                    Response.Redirect("~/Web/MenuManagement/Items.aspx");
                    break;
                case MenuManagementArea.DayParts:
                    Response.Redirect("~/Web/MenuManagement/DayParts.aspx");
                    break;
                case MenuManagementArea.ThirdPartyMenuSync:
                    Response.Redirect("~/Web/MenuManagement/ThirdPartyMenuSyncSetup.aspx");
                    break;
                case MenuManagementArea.ImportUtility:
                    Response.Redirect("~/Web/MenuManagement/ImportUtility.aspx");
                    break;
                case MenuManagementArea.MenuBoards:
                    Response.Redirect("~/Web/MenuManagement/MenuBoards.aspx");
                    break;
                case MenuManagementArea.DDMD:
                    Response.Redirect("~/Web/MenuManagement/DMD.aspx");
                    break;
                case MenuManagementArea.Splash:
                    Response.Redirect("~/Web/MenuManagement/DMD.aspx?splash=true");
                    break;
                case MenuManagementArea.EOSMenus:
                    Response.Redirect("~/Web/MenuManagement/EOSMenus.aspx");
                    break;
                case MenuManagementArea.Audit:
                    Response.Redirect("~/Web/CustomerMaintenance/Audit.aspx?tableKey=" + CurrentLocation.LocationId + "&tableName=LocationMenus&pageTitle=Audit%20History");
                    break;
                case MenuManagementArea.OrderInfo:
                    Response.Redirect("~/Web/MenuManagement/OrderInfo.aspx");
                    break;
                case MenuManagementArea.PriceManagement:
                    Response.Redirect("~/Web/PriceManagement/Items.aspx?tableName=LocationMenus");
                    break;
                case MenuManagementArea.SavedMenus:
                    Response.Redirect("~/Web/MenuManagement/SavedMenus.aspx");
                    break;
                case MenuManagementArea.Languages:
                    Response.Redirect("~/Web/MenuManagement/Languages.aspx");
                    break;
                case MenuManagementArea.ComboManagement:
                    Response.Redirect("~/Web/MenuManagement/ComboManagement.aspx");
                    break;
                case MenuManagementArea.LockMenu:
                    Response.Redirect("~/Web/MenuManagement/LockMenu.aspx");
                    break;
            }
        }

        protected void NavigationButton_Click(Object sender, EventArgs e)
        {
            MenuManagementArea targetLocation;
            string commandArgument = GetCommandArgumentFromSender(sender);
            Enum.TryParse(commandArgument, out targetLocation);    
            if(Enum.IsDefined(typeof(MenuManagementArea), targetLocation))
                Navigate(targetLocation);
        }

        private string GetCommandArgumentFromSender(object sender)
        {
            string commandArgument = string.Empty;
            switch (sender.GetType().Name)
            {
                case "LinkButton":
                    LinkButton lb = (LinkButton)sender;
                    commandArgument = lb.CommandArgument;
                    break;
                case "ImageButton":
                    ImageButton ib = (ImageButton)sender;
                    commandArgument = ib.CommandArgument;
                    break;
            }
            return commandArgument;
        }        

        protected void btnPreview_Click(object sender, ImageClickEventArgs e)
        {
            ShowPreview();
        }

        protected void lnkPreview_Click(object sender, EventArgs e)
        {
            ShowPreview();
        }

        private void ShowPreview()
        {

            Common.API.Locations loc = Common.API.Locations.GetLocation(Session["LocationId"].ToString());
            NEXTEP.Gateway.Web.MenuManagement.Preview.Utility.SetCurrentPreviewSettings(loc.CompanyIdentifier, loc.Theme.ThemeName, loc.LocationIdentifier);
            ClientScript.RegisterStartupScript(this.GetType(), "ShowPreview", "PreviewMenu();", true);
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get
            {
                //this doesn't matter because AllPermissionForView is being returned
                return Common.Enumerations.Permissions.MenuManagement_Access;
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {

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

        protected void btnOrderInfo_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(MenuManagementArea.OrderInfo);
        }

        protected void lnkOrderInfo_Click(object sender, EventArgs e)
        {
            Navigate(MenuManagementArea.OrderInfo);
        }

        protected void btnPriceMan_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(MenuManagementArea.PriceManagement);
        }

        protected void lnkPriceMan_Click(object sender, EventArgs e)
        {
            Navigate(MenuManagementArea.PriceManagement);
        }


        protected void saveAs_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Session["CurrentMenuName"] = menuName.Value;
            string name = menuName.Value;
            string newLocationMenuId = String.Empty;

            if (!String.IsNullOrWhiteSpace(name))
            {
                bool DoesExist = Common.API.MenuManagement.CheckIfNameAlreadyExist(CurrentCompany, CurrentLocation.LocationId, name);

                if (!DoesExist)
                { // saves new Menu to the database, the second parameter is passed as true for Save as option
                    CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true, true);

                }

                else
                {
                    string script = "alert('A menu with this name already exists for this location, Please enter a new name.');";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ServerControlScript", script, true);
                }
            }
            else
            {
                string script = "alert('Please enter a valid name.');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ServerControlScript", script, true);
            }


        }


        protected void btnLoadMenu_Click(object sender, EventArgs e)
        {
            Navigate(MenuManagementArea.SavedMenus);
        }

        protected void btnLockMenu_Click(object sender, EventArgs e)
        {
            Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

            if (!status.IsLocked)
            {
                Navigate(MenuManagementArea.LockMenu);
            }
            else if(btnLockOut.Text == "Lock Out")
            {
                var menuLock = Locking.GetLockByLocationId(LocationId);
                if (menuLock.LockedByUser != new Guid(UserId))
                {
                   var currentUser =  ViewState["CurrentUserName"] != null ? ViewState["CurrentUserName"].ToString() : string.Empty;
                    SignalR.LockOutHub.NotifyUserErrorMessageOnReload(currentUser, $"{menuLock.lockedByUserName} has requested to lock out the menu. Please try again later.");
                }
            }
        }

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;
            
            Session["SourcePage"] = "MenuManagement";
            CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true, false);
            Response.Redirect("~/Web/MenuManagement/Publish.aspx");
            
        }

        protected void btnComboManagement_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(MenuManagementArea.ComboManagement);
        }

        protected void lnkComboManagement_Click(object sender, EventArgs e)
        {
            Navigate(MenuManagementArea.ComboManagement);
        }

        [WebMethod(true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string UnlockMenus(string locationId, string currentUser, string companyId)
        {
            var menuLock = Locking.GetLockByLocationId(locationId);
            if (menuLock != null)
            {
                if (LockingUnlockRequest.AddUnlockRequest(new Guid(locationId), currentUser, out string unlockUser))
                {
                    Task.Delay(10 * 1000).ContinueWith(t =>
                    {
                        LockingUnlockRequest.DeleteUnlockRequest(new Guid(locationId));
                    });
                }
                else
                {
                    if (unlockUser != null)
                    {
                        SignalR.LockOutHub.NotifyUserErrorMessage(currentUser, $"{unlockUser} has requested to unlock the menu, please try again later.");
                    }
                    return string.Empty;
                }
            }
            else
            {
                return string.Empty;
            }

            string result = string.Empty;
            Locations currentLocation = null;

            if (!string.IsNullOrWhiteSpace(locationId))
            {
                currentLocation = new Locations(locationId.ToString());
            }

            Common.API.Locations.LocationMenuStatus status = currentLocation.GetLocationMenuStatus();

            if (status.IsLocked)
            {
                Locking myLock = Locking.GetLockByLocationId(locationId);

                if (myLock != null)
                {
                    if (!myLock.Unlock())
                    {
                        result = Resources.ErrorMessages.Locking_FailedToUnlock;
                    }
                    else
                    {
                        SignalR.LockOutHub.UnLockMenus(currentUser, companyId,
                            locationId, "MenuManagement", myLock);
                        var claimLockUser = Locking.GetClaimLockUser(myLock.LockingId);
                        result = LockoutForClaimLockUser(myLock, claimLockUser, locationId, companyId);
                    }
                }
                else
                {
                    result = Resources.ErrorMessages.Locking_FailedToGetLock;
                }
            }
            return result;
        }

        private static string LockoutForClaimLockUser(Locking oldLocking, ClaimLockUser claimLockUser,
            string locationId, string companyId)
        {
            int delay = 0;
            if (claimLockUser == null)
            {
                return string.Empty;
            }

            Locking myLock = new Locking("MyMenus", delay, new Guid(locationId), claimLockUser.UserId);

            if (oldLocking != null)
            {
                myLock.IsStolen = true;
                myLock.StolenLockingId = oldLocking.LockingId;
            }

            List<UserPageActivityUsers> affectedUsers = UserPageActivity.GetFolderActivity(companyId, locationId, "MenuManagement");

            if (affectedUsers.Count > 0)
            {
                foreach (UserPageActivityUsers lu in affectedUsers)
                {
                    if (lu.UserId != claimLockUser.UserId)
                    {
                        myLock.AddAffectedUser(lu.UserId);
                    }
                }
            }

            if (!myLock.Create())
            {
                return Resources.ErrorMessages.Locking_FailedToCreate;
            }
            else
            {
                Locking.DeleteClaimLockUser(oldLocking.LockingId);
                SignalR.LockOutHub.NotifyUserSuccessMessageOnReload(claimLockUser.UserName, "The Menus are now locked.");
                SignalR.LockOutHub.LockOutLocations(claimLockUser.UserName, companyId, locationId,
                    "MenuManagement", delay, false, true);
                return string.Empty;
            }
        }
    }
}
