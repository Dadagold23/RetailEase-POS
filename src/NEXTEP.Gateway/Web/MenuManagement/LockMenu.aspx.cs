using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using System.Data;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class LockMenu : BasePage
    {
        private string _menuLocationToLock = "MyMenus";
        private string _affectedUsersFolder = "MenuManagement";

        protected void Page_Load(object sender, EventArgs e)
        {
            int itemIndex = 0;
            int maxLockoutTime = 10;
            int defaultLockoutTime = Properties.Settings.Default.Locking_DefaultLockTime;

            List<UserPageActivityUsers> affectedUsers = new List<UserPageActivityUsers>();
            lbllockModalUserName.Text = CurrentUser.UserName;

            lbllockModalRevenueCenterName.Text = CurrentLocation.Name;
            lbllockModalRevenueCenterCode.Text = CurrentLocation.LocationIdentifier;

            affectedUsers = GetAffectedUsers(_affectedUsersFolder);

            if (!IsPostBack)
            {
                for (int x = 0; x < maxLockoutTime; x++)
                {
                    ddlLockingDelay.Items.Add(x.ToString());
                }

                itemIndex = ddlLockingDelay.Items.IndexOf(new ListItem(defaultLockoutTime.ToString()));

                if (itemIndex != -1)
                {
                    ddlLockingDelay.SelectedIndex = itemIndex;
                }

                if (affectedUsers.Count > 0)
                {
                    rptAffectedUsers.DataSource = affectedUsers;
                    rptAffectedUsers.DataBind();
                }
            }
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

        protected void btnLockModalOk_Click(object sender, EventArgs e)
        {
            int delay = Convert.ToInt32(ddlLockingDelay.SelectedValue);

            List<UserPageActivityUsers> affectedUsers = new List<UserPageActivityUsers>();

            // We need to attempt to claim the lock.
            Locking loOld = Locking.GetLockByLocationId(CurrentLocation.LocationId);
            Locking myLock = new Locking(_menuLocationToLock, delay, new Guid(LocationId), new Guid(UserId));

            if (loOld != null)
            {
                myLock.IsStolen = true;
                myLock.StolenLockingId = loOld.LockingId;
            }

            affectedUsers = GetAffectedUsers(_affectedUsersFolder);

            if (affectedUsers.Count > 0)
            {
                foreach (UserPageActivityUsers lu in affectedUsers)
                {
                    myLock.AddAffectedUser(lu.UserId);
                }
            }

            if (!myLock.Create())
            {
                AddNotificationError(Resources.ErrorMessages.Locking_FailedToCreate);
            }
            else
            {
                NEXTEP.Gateway.Web.SignalR.LockOutHub.LockOutLocations(CurrentUser.UserName, CurrentCompany.CompanyId, CurrentLocation.LocationId, "MenuManagement", delay);
                RedirectToMyMenus();
            }
        }

        protected void btnLockModalCancel_Click(object sender, EventArgs e)
        {
            RedirectToMyMenus();
        }

        private void RedirectToMyMenus()
        {
            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }

        private List<UserPageActivityUsers> GetAffectedUsers(string folder)
        {
            Guid userId = new Guid(CurrentUser.UserId);

            List<UserPageActivityUsers> affectedUsers = UserPageActivity.GetFolderActivity(CurrentCompany.CompanyId, CurrentLocation.LocationId, folder);

            affectedUsers = affectedUsers.Where(u => u.UserId != userId).ToList<UserPageActivityUsers>();

            return affectedUsers;
        }
    }
}