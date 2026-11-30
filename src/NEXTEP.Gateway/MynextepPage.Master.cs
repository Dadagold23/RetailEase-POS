using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using System.Web.Services;
using System.Web.Script.Services;
using System.Data;
using static NEXTEP.Gateway.Common.API.Locations;
using Telerik.Web.UI;
using System.Text;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Web.SystemManagement;

namespace NEXTEP.Gateway
{
    public partial class MynextepPage : BaseMaster
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                // Hides message icon if there are no new messages
                if (Int32.Parse(Common.API.MyMessage.GetMessageCount(BasePage.CurrentUser.UserId)) == 0)
                {
                    urlMyMessage.Visible = false;
                    msgCount.Visible = false;
                }
                else
                {
                    msgCount.Text = "(" + Common.API.MyMessage.GetMessageCount(BasePage.CurrentUser.UserId) + ")";
                }


                HandleMenuEvents();
                if (Session["UserFullName"] != null)
                    lblLoginName.Text = Session["UserFullName"].ToString();

                if (!Page.IsPostBack)
                {
                    //only show the NEX header to customer maintenance users
                    if (BasePage.CurrentUser != null && BasePage.CurrentUser.HasCustomerMaintenanceAccess())
                    {
                        pnlHeader.Visible = true;
                    }

                    if (BasePage.CurrentUser.IsNEXTEPUser)
                    {
                        imgAlert.Visible = false;
                        lnkSoftwareLicensing.Visible = false;
                    }
                    else
                    {
                        if (BasePage.CurrentUser != null && BasePage.CurrentUser.AreLocationsExpiring)
                        {
                            imgAlert.Visible = true;
                        }
                        else
                        {
                            imgAlert.Visible = false;
                        }
                    }

                    SetThemeLinkStatus();

                    if (!BasePage.CurrentUser.IsNEXTEPUser)
                    {
                        lnkNotifications.Visible = false;
                    }
                    else if (BasePage.CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_Notifications) == Common.Enumerations.PermissionRights.None)
                    {
                        lnkNotifications.Visible = false;
                    }

                    if (!BasePage.CurrentUser.IsNEXTEPUser)
                    {
                        lnkMessages.Visible = false;
                    }
                    else if (BasePage.CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_Messages) == Common.Enumerations.PermissionRights.None)
                    {
                        lnkMessages.Visible = false;
                    }
                    if (!BasePage.CurrentUser.IsNEXTEPUser)
                    {
                        BindCompanyDropDown();
                    }
                    else
                    {
                        HideCompanyDropDown();
                    }

                    lnkSoftwareUpdates.Visible = false;
                    if(BasePage.CurrentUser != null &&
                        BasePage.CurrentUser.IsNEXTEPUser &&
                        BasePage.CurrentUser.GetRights(Common.Enumerations.Permissions.Software_Updates_Access) != Common.Enumerations.PermissionRights.None)
                    {
                        lnkSoftwareUpdates.Visible = true;
                    }

                    TopAlerts.DataSource = Notifications.GetTopNotifications(BasePage.CurrentCompany.CompanyId);
                    TopAlerts.DataBind();
                    CustomerNotificationRepeater.DataSource = CustomerNotification.GetActiveNotificationsForRevenueCenter(loc.LocationId, BasePage.CurrentCompany.CompanyId);
                    CustomerNotificationRepeater.DataBind();

                    ShowAlertsBtn.Visible = Notifications.GetActiveNotificationCount(BasePage.CurrentCompany.CompanyId) > 0;

                    if (BasePage.CurrentUser.IsNEXTEPUser
                        && BasePage.CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_Access) != Common.Enumerations.PermissionRights.None)
                    {
                        if (!string.IsNullOrWhiteSpace(Request["comp"])
                            && !string.IsNullOrWhiteSpace(Request["loc"]))
                        {
                            Company queryComp = Company.GetCompanyFromCompanyIdentifier(Request["comp"]);
                            string locationIdentifier = Request["loc"];

                            if (queryComp != null)
                            {
                                Locations queryLoc = Locations.GetLocation(queryComp.CompanyId, locationIdentifier);

                                if (queryLoc != null)
                                {
                                    BasePage.LocationId = queryLoc.LocationId;
                                    BasePage.ChangeLocation();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                BasePage.HandleException(ex);
            }
        }



        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            try
            {
                if (!Page.IsPostBack)
                {
                    LoadMenu();

                    string clientPage = Page.ToString();
                    if (clientPage.IndexOf("web_menumanagement") != -1)
                    {
                        ShowPendingChanges("MENUS");
                    }
                    if (clientPage.IndexOf("web_systemmanagement") != -1 && clientPage.IndexOf("web_systemmanagement_publish") == -1)
                    {
                        ShowPendingChanges("SYSTEM");
                    }
                }

                //load support level
                lsl.LocationId = BasePage.LocationId;
                lsl.Visible = BasePage.ShowLocationChange;
            }
            catch (Exception ex)
            {
                BasePage.HandleException(ex);
            }
        }

        protected void lnkShowTheme_Click(object sender, EventArgs e)
        {
            try
            {
                //reverse the show company theme setting
                BasePage.ShowCompanyTheme = !BasePage.ShowCompanyTheme;
                SetThemeLinkStatus();
            }
            catch (Exception ex)
            {
                BasePage.HandleError(ex);
            }
        }

        private void SetThemeLinkStatus()
        {
            if (BasePage.CurrentUser != null && BasePage.CurrentCompany != null
                   && BasePage.CurrentUser.Company.CompanyIdentifier == "NEX"
                   && BasePage.CurrentCompany.WebsiteTheme.Length > 0)
            {
                if (lnkShowTheme != null)
                {
                    lnkShowTheme.Visible = true;
                    if (BasePage.ShowCompanyTheme)
                    {
                        lnkShowTheme.Text = Resources.NotificationMessages.Header_HideCustomTheme;
                    }
                    else
                    {
                        lnkShowTheme.Text = Resources.NotificationMessages.Header_ShowCustomTheme;
                    }
                }
            }
            else
            {
                if (lnkShowTheme != null) lnkShowTheme.Visible = false;
            }
        }

        public override ScriptManager MasterScriptManager
        {
            get
            {
                return RadScriptManager1;
            }
        }

        public override WebControls.SiteMapPath GetSiteMapPath()
        {
            return this.SiteMapPath;
        }


        protected void LoginStatus_LoggedOut(object sender, EventArgs e)
        {
            base.LogOut();
        }

        protected void ddl_UpdateCompany(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Session["CompanyId"] = cmbCompanies.SelectedValue;
            cdd_CompanySelected(cmbCompanies.SelectedValue);
        }

        protected void cdd_CompanySelected(string companyId)
        {
            try
            {
                //if company has changed and the theme is no longer correct then reload the page! 
                if (BasePage.CurrentCompany != null && BasePage.CurrentCompany.WebsiteTheme != null
                    && BasePage.CurrentCompany.WebsiteTheme.Length > 0
                    && BasePage.CurrentCompany.WebsiteTheme != Page.Theme)
                {
                    LoadMenu();
                }

                //notify the page that the company has changed...
                BasePage.ChangeCompany(companyId);
                loc.ReloadLocations();

                SetThemeLinkStatus();
            }
            catch (Exception ex)
            {
                BasePage.HandleException(ex);
            }
        }

        protected void loc_LocationSelected(string locationId)
        {
            try
            {
                //tell the page that the location changed! most likely the page will require a reload

                BasePage.ChangeLocation();
                LoadMenu();
                //Response.Redirect("~/Web/MenuManagement/Menus.aspx");

            }
            catch (Exception ex)
            {
                BasePage.HandleException(ex);
            }
        }


        /// <summary>
        /// Loads up the menue based on the sitemap while applying security
        /// </summary>
        public override void LoadMenu()
        {
            string name = string.Empty;
            menuRep.DataSource = GetMenu();
            menuRep.DataBind();


            /*
            lblCurrentMenu.Text = Session["menuname"].ToString();
            */
        }

        protected virtual DataTable GetMenu()
        {
            try
            {
                string currentMenu = null;
                string siteMapPath = Server.MapPath("~/web.sitemap");
                XmlDocument siteMapDoc = new XmlDocument();
                //saves dozens of loads from disk, 1000's of times faster performance -Trey
                if (Application["websitemap"] == null)
                {
                    string siteMapString = System.IO.File.ReadAllText(siteMapPath);
                    siteMapDoc.LoadXml(siteMapString);
                    Application["websitemap"] = siteMapDoc;
                }
                else
                {
                    siteMapDoc = (XmlDocument)Application["websitemap"];
                }
                Dictionary<string, bool> savedSecurity = new Dictionary<string, bool>();
                XmlElement siteMapParentNode = (XmlElement)siteMapDoc.DocumentElement.FirstChild;

                DataTable dt = new DataTable();
                dt.Columns.Add("url", typeof(string));
                dt.Columns.Add("title", typeof(string));
                dt.Columns.Add("isselected", typeof(string));

                for (int i = 0; i < siteMapParentNode.ChildNodes.Count; i++)
                {
                    XmlElement siteMapNode = (XmlElement)siteMapParentNode.ChildNodes[i];

                    if (siteMapNode.GetAttribute("internal") == "true")
                    {
                        continue;//skip internal roles form showing up
                    }

                    //check security for display...
                    string permString = siteMapNode.GetAttribute("permission");
                    if (permString.Length > 0)
                    {
                        if (!savedSecurity.ContainsKey(permString))
                        {
                            Common.Enumerations.Permissions perm = Common.Enumerations.Permissions.None;
                            bool isInRole = false;

                            if (permString.Contains(","))
                            {
                                string[] perms = permString.Split(',');
                                foreach (string p in perms)
                                {
                                    Enum.TryParse<Common.Enumerations.Permissions>(p, out perm);
                                    isInRole = BasePage.CurrentUser.GetRights(perm) != Common.Enumerations.PermissionRights.None;
                                    if (isInRole)
                                    {
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                Enum.TryParse<Common.Enumerations.Permissions>(permString, out perm);
                                isInRole = BasePage.CurrentUser.GetRights(perm) != Common.Enumerations.PermissionRights.None;
                            }

                            savedSecurity.Add(permString, isInRole);
                        }

                        //if no access to this role then skip node
                        if (!savedSecurity[permString])
                        {
                            continue;
                        }
                    }
                    else if (siteMapNode.GetAttribute("title") == "Approvals")
                    {
                        //myapprovals is only for approval users
                        if (!BasePage.CurrentUser.IsApprovalUser)
                        {
                            continue;
                        }
                    }
                    else
                        if (siteMapNode.GetAttribute("title") == "Messages")
                    {
                        // No permission needed for myMessages
                    }
                    else


                    {
                        continue;//no role assigned! 
                    }

                    //check for optional db type, menus options are skipped for db types that don't make sense
                    string dbType = siteMapNode.GetAttribute("databasetype");
                    if (dbType.Length > 0)
                    {
                        string compDbType = Common.API.Modules.GetDataBaseType(BasePage.CompanyId).ToString().ToLower();
                        if (dbType.ToLower().IndexOf(compDbType) < 0)
                        {
                            continue;
                        }
                    }

                    string url = siteMapNode.GetAttribute("url");
                    url = ResolveClientUrl(url);

                    string title = siteMapNode.GetAttribute("title");
                    string description = siteMapNode.GetAttribute("description");
                    string renderAction = siteMapNode.GetAttribute("renderaction");
                    bool isSelected = (Server.MapPath(siteMapNode.GetAttribute("url")) == Server.MapPath(Request.Url.AbsolutePath));
                    if (isSelected)
                    {
                        currentMenu = siteMapNode.GetAttribute("title");
                    }

                    dt.Rows.Add(url, title, isSelected.ToString().ToLower());

                    if (title == "Menus")
                    {

                        btnMenuWaiting.Visible = false;
                        btnMenuCopy.Visible = false;
                        btnMenuWaiting.Enabled = false;
                        string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(BasePage.CurrentCompany, BasePage.CurrentLocation.LocationId);
                        Common.API.Locations.LocationMenuStatus status = BasePage.CurrentLocation.GetLocationMenuStatus(locationMenuId);
                        if (status.IsWaiting)
                        {
                            if (status.PublishDate != null)
                            {
                                btnMenuWaiting.ToolTip = string.Format(Resources.NotificationMessages.Menus_WaitingOnPublishToolTip, status.PublishDate.Value.ToShortDateString());
                            }

                            btnMenuWaiting.Visible = true;
                            // if the user has the permissions set to clear the publish, then let them
                            if ((BasePage.CurrentUser != null && BasePage.CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_ClearPublishLocks) == Common.Enumerations.PermissionRights.Full)
                              || BasePage.CurrentUser.Company.GetCompanySetting("OverridePublishWait", "false").ToLower() == "true")
                            {
                                btnMenuWaiting.Enabled = true;
                                btnMenuWaiting.OnClientClick = "return OverridePublishLock(this);";
                                btnMenuWaiting.CommandArgument = string.Empty;
                                btnMenuWaiting.CommandName = "MasterPublishOverride";
                            }

                            CheckForPublishComplete();
                        }
                        else
                        {
                            //not waiting on a publish, so get the status for the loaded location menu if different than
                            //the active one
                            string loadedLocationMenuId = Common.API.MenuManagement.GetCurrentLocationMenuId();
                            if (!string.IsNullOrWhiteSpace(loadedLocationMenuId) && loadedLocationMenuId != locationMenuId)
                            {
                                status = BasePage.CurrentLocation.GetLocationMenuStatus(loadedLocationMenuId);
                            }

                            if (status.MenuSaveExists && Page.ToString().IndexOf("web_menumanagement") != -1)
                            {
                                Log.Logger.Publish(Log.LogLevel.Informational, $"MyMenus save state is: {status.MenuSaveExists.ToString()}");

                                btnMenuCopy.Visible = true;
                                btnMenuCopy.CommandName = "MasterDeleteSavedCopy";
                                btnMenuCopy.ToolTip = Resources.NotificationMessages.Menus_SaveExistsToolTip;
                                btnMenuCopy.OnClientClick = "return Revert(this);";
                                Page.ClientScript.GetPostBackClientHyperlink(btnMenuCopy, "MasterDeleteSavedCopy");
                            }
                        }
                    }

                    if(title == "System Management")
                    {
                        btnSystemManagementPublishWaiting.Visible = false;
                        SystemPublishLog systemPublishLog = SystemPublishLog.GetSystemManagementPublishLogByLocationId(BasePage.CurrentCompany.CompanyId, new Guid(BasePage.CurrentLocation.LocationId));

                        if (systemPublishLog != null && !systemPublishLog.IsPublishComplete 
                            && systemPublishLog.SchedulePublishDate.HasValue)
                        {
                            var time = systemPublishLog.SchedulePublishDate.Value.ToString("hh:mm tt");
                            var date = systemPublishLog.SchedulePublishDate.Value.ToString("MM/dd/yyyy");
                            btnSystemManagementPublishWaiting.ToolTip = $"Nextep is waiting for the confirmation response to the most recent publish effective {time} on {date}. This may take up to several minutes depending your local internet speeds.";

                            btnSystemManagementPublishWaiting.Visible = true;
                            btnSystemManagementPublishWaiting.Enabled = true;
                            btnSystemManagementPublishWaiting.OnClientClick = "return OverrideSystemManagementPublishLock(this);";
                            btnSystemManagementPublishWaiting.CommandArgument = string.Empty;
                        }
                    }

                    if (isSelected)
                    {
                        //lblCurrentMenu.Text = title;
                    }
                }//end for


                if (currentMenu != null)
                {
                    Session["menuname"] = currentMenu;
                }

                if (Session["menuname"] == null)
                {
                    Session["menuname"] = "Customer Maintenance";
                }

                if (Session["menuname"].ToString() != "Menus")
                {
                    btnMenuWaiting.Visible = false;
                    btnMenuCopy.Visible = false;
                }

                if (Session["menuname"].ToString() != "System Management")
                {
                    btnSystemManagementPublishWaiting.Visible = false;
                }

                DataView dv = dt.DefaultView;
                dv.Sort = "title";
                return  dv.ToTable();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return null;
        }

        private void CheckForPublishComplete()
        {
            //add a reference to the web service and register a script to call it. 
            RadScriptManager1.Services.Add(new ServiceReference("~/Web/MenuManagement/MenuManagement.asmx"));
            Page.ClientScript.RegisterStartupScript(this.GetType(), "MasterPage_CheckForPublishComplete", "CheckForLocationPublishWait();", true);
        }


        private void HandleMenuEvents()
        {
            try
            {
                if (Request.Form["__EVENTARGUMENT"] != null)
                {
                    switch (Request.Form["__EVENTARGUMENT"])
                    {
                        case "_MasterRevertSave":
                            Web.MenuManagement.CurrentMenuValues.ClearCurrentMenus();
                            Common.API.MenuManagement.DeleteLocationMenuSaves(BasePage.CurrentCompany, BasePage.CurrentLocation.LocationId, BasePage.CurrentUser, Common.API.MenuManagement.GetCurrentLocationMenuId());
                            Session["LoadUpLocationMenuId"] = Common.API.MenuManagement.GetCurrentLocationMenuId();
                            Log.Logger.Publish(Log.LogLevel.Informational, $"Reverting a menu save: menu id {Common.API.MenuManagement.GetCurrentLocationMenuId()}, Username: {BasePage.CurrentUser.LoweredUserName}");
                            LogMostRecentWorkingAndSavedLocationMenu();
                            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
                            break;
                        case "_MasterOverridePublish":
                            //double check that user has rights
                            if (CanOverridePublish())
                            {
                                string loationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(BasePage.CurrentCompany, BasePage.LocationId);
                                //overriding waiting for the saved copy! audit this and move along. The user is not risking losing work.
                                Common.API.MenuManagement.UpdateWaitingFlag(BasePage.CurrentLocation, loationMenuId, false, Common.API.MenuManagement.WaitingFlagSetReasons.Manual, DateTime.MinValue);
                                Log.Logger.Publish(Log.LogLevel.Informational, $"Overriding a publish: menu id {Common.API.MenuManagement.GetCurrentLocationMenuId()}, Username: {BasePage.CurrentUser.LoweredUserName}");
                                LogMostRecentWorkingAndSavedLocationMenu();
                                Response.Redirect("~/Web/MenuManagement/Menu.aspx");
                            }
                            break;
                        case "_MasterOverrideSystemManagementPublish":
                            SystemPublishLog systemPublishLog = SystemPublishLog.GetSystemManagementPublishLogByLocationId(BasePage.CurrentCompany.CompanyId, new Guid(BasePage.CurrentLocation.LocationId));

                            if (systemPublishLog != null && !systemPublishLog.IsPublishComplete)
                            {
                                SystemPublishLog.UpdateSystemManagementPublishCompleteStatus(BasePage.CurrentCompany.CompanyId, 
                                    new Guid(BasePage.CurrentLocation.LocationId), BasePage.CurrentLocation.LocationIdentifier, 
                                    true, SystemPublishLog.PublishFlagReasons.Manual);
                                Log.Logger.Publish(Log.LogLevel.Informational, $"Overriding a system management publish: location id {BasePage.CurrentLocation.LocationId}, Username: {BasePage.CurrentUser.LoweredUserName}");
                            }
                            Response.Redirect("~/Web/SystemManagement/Menu.aspx");
                            break;
                    }
                }

            }
            catch (System.Threading.ThreadAbortException)
            {
                //from redirect
            }
            catch (Exception ex)
            {
                BasePage.HandleException(ex);
            }
        }

        private bool CanOverridePublish()
        {
            return BasePage.CurrentUser.Company.CompanyIdentifier == "NEX" ||
                BasePage.CurrentUser.Company.GetCompanySetting("OverridePublishWait", "false").ToLower() == "true" ||
                (BasePage.CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_ClearPublishLocks) == Common.Enumerations.PermissionRights.Full);
        }

        private void LogMostRecentWorkingAndSavedLocationMenu()
        {
            StringBuilder whatToLog = new StringBuilder();
            string locationId = BasePage.CurrentLocation.LocationId;
            string locationMenuId = Common.API.MenuManagement.GetCurrentLocationMenuId();
            string currentUserName = BasePage.CurrentUser.LoweredUserName;
            whatToLog.Append($"{{ \"Current User Name\": \"{currentUserName}\", \"Location Menus\":[");
            whatToLog.Append(GetMenuDataFromDB(locationId, locationMenuId));
            whatToLog.Append("]}}");
            Log.Logger.Publish(Log.LogLevel.Informational, whatToLog.ToString());
        }
        private StringBuilder GetMenuDataFromDB(string locationId, string locationMenuId)
        {
            StringBuilder returnData = new StringBuilder();
            using (SqlConnection con = Database.GetTransDBSqlConnection(BasePage.CurrentCompany.CompanyId))
            using (SqlCommand command = new SqlCommand("LocationMenus_GetPublishedSavedLoggingData", con))
            {
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1] = new SqlParameter("@LocationMenuId", SqlDbType.Int);

                prm[0].Value = new Guid(locationId);
                prm[1].Value = locationMenuId;

                DataSet ds = SqlHelper.ExecuteDataset(con, command.CommandType, command.CommandText, prm);
                
                foreach(DataRow dr in ds.Tables[0].Rows)
                {
                    returnData.Append($"{{\"Menu Name\": \"{dr["Name"]}\",");
                    returnData.Append($"\"Menu Id\": \"{dr["LocationMenuId"]}\",");
                    returnData.Append($"\"Working Menu Date\": \"{dr["WorkingVersionDate"]}\",");
                    returnData.Append($"\"Saved Menu Date\": \"{dr["SavedVersionDate"]}\",");
                    returnData.Append($"\"IsSavedCopy\": \"{dr["IsSavedCopy"]}\",");
                    returnData.Append($"\"Order Process Last Save\": \"{dr["EndSave"]}\",");
                    returnData.Append($"\"Order Process Id\": \"{dr["OrderProcessId"]}\",");
                    returnData.Append($"\"Loc Menu Last Save\": \"{dr["LastSaved"]}\",");
                    returnData.Append($"\"Loc Menu Last Publish\": \"{dr["LastPublished"]}\",");
                    returnData.Append($"\"Loc Menu Working Menu Id\": \"{dr["LocationWorkingMenuId"]}\",");
                    returnData.Append($"\"Most Recent Loc Menu Backup Date\": \"{dr["MostRecentProdBackupDate"]}\",");
                    returnData.Append($"\"Has a db backup in loc menu backup\": \"{dr["HasBackup"]}\"}},");
                }
            }
            return returnData;
        }

        public override WebControls.NotificationPrompt NotificationPrompt
        {
            get { return np; }
        }

        protected override Literal DefaultScriptAndStyles
        {
            get { return defaultScriptAndStyles; }
        }

        protected void RadScriptManager1_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
        {
            Logger.Publish(Log.LogLevel.Informational, "Async Post Back Error");
            Logger.Publish(e.Exception);
        }
        public override void ShowPendingChanges(string clientPage)
        {
            btnMenuCopy.Visible = false;
            if (clientPage.Equals("MENUS"))
            {
                LocationMenuStatus status = new LocationMenuStatus(false, null, false, false);
                string loadedLocationMenuId = Common.API.MenuManagement.GetCurrentLocationMenuId();
                if (!string.IsNullOrWhiteSpace(loadedLocationMenuId))
                {
                    status = BasePage.CurrentLocation.GetLocationMenuStatus(loadedLocationMenuId);
                }

                if (status.MenuSaveExists)
                {
                    btnMenuCopy.Visible = true;
                    btnMenuCopy.ToolTip = "Menu updates pending";
                    btnMenuCopy.ImageUrl = "~/Images/Pending.png";
                }
            }
            else if (clientPage.Equals("SYSTEM"))
            {
                btnMenuCopy.Visible = Common.API.Configuration.ConfigurationFilesReadyToPublish(BasePage.CurrentLocation.LocationId) == true;
                btnMenuCopy.ImageUrl = "~/Images/PendingSys.png";
                btnMenuCopy.ToolTip = "System setting updates pending";
            }
        }

        private void BindCompanyDropDown()
        {
            try
            {
                if (BasePage.CurrentUser.CompaniesForUser == null)
                {
                    Guid userId;
                    Guid.TryParse(BasePage.CurrentUser.UserId, out userId);
                    BasePage.CurrentUser.CompaniesForUser = Company.GetCompanyForUser(userId);
                }

                if (BasePage.CurrentUser.CompaniesForUser.Rows.Count > 1 && !BasePage.CurrentUser.IsNEXTEPUser)
                {
                    cmbCompanies.DataSource = BasePage.CurrentUser.CompaniesForUser;
                    cmbCompanies.DataValueField = "CompanyId";
                    cmbCompanies.DataTextField = "CompanyName";
                    cmbCompanies.DataBind();
                    cmbCompanies.SelectedValue = (string)Session["CompanyId"];

                }
                else
                {
                    HideCompanyDropDown();
                }
            }
            catch
            {

            }

            cmbCompanies.Enabled = BasePage.AllowCompanyChange;

        }

        private void HideCompanyDropDown()
        {
            cmbCompanies.Visible = false;
            lblCompany.Visible = false;
            companydiv.Visible = false;
        }
    }
}