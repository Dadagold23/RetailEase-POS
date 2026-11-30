using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.WebControls
{
    /// <summary>
    /// very simple class for now:
    /// some TODOs: 
    /// 1. add a validation group display for showing all errors from page validators in a common place
    /// 2. add ability to show notifications to the user (be nice to have popup notification as well as inline)
    /// 3. possible ability to add simple prompting w/ events that can be handled at hte BasePage level
    /// </summary>
    public partial class NotificationPrompt : BaseUserControl
    {

        private List<string> _errors;
        private List<NotificationMessage> _notifications;
        protected void Page_Load(object sender, EventArgs e)
        {
            pnlClaimLock.Visible = false;
            this.Visible = true;
        }

        private const string ERROR_STRING = "<li class='errorText'>{0}</li>";

        protected void Page_PreRender(object sender, EventArgs e)
        {
            this.Visible = false;
            pnlError.Visible = false;
            pnlMsg.Visible = false;


            litError.Text = string.Empty;
            if (_errors != null && _errors.Count > 0)
            {
                this.Visible = true;
                pnlError.Visible = true;
                foreach (string error in _errors)
                {
                    litError.Text += string.Format(ERROR_STRING, error);
                }
            }

            if (_notifications != null && _notifications.Count > 0)
            {
                this.Visible = true;
                pnlMsg.Visible = true;
                foreach (NotificationMessage msg in _notifications)
                {
                    if (msg.Title == null)
                    {
                        tdTitle.Visible = false;
                        lblTitle.Visible = false;
                    }
                    else
                    {
                        tdTitle.Visible = true;
                        lblTitle.Visible = true;
                        lblTitle.Text = msg.Title;
                    }
                    lblMsg.Text = msg.Message;
                }
            }
        }


        public void AddNotificationError(string errorMessage)
        {
            if (_errors == null)
            {
                _errors = new List<string>(1);
            }

            NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, "Notification Error: " + errorMessage);
            if (!_errors.Contains(errorMessage))
            {
                _errors.Add(errorMessage);
            }
            this.Visible = true;
        }


        public void AddNotificationMsg(string title, string msg)
        {

            if (_notifications == null)
            {
                _notifications = new List<NotificationMessage>(1);
            }

            NotificationMessage nm = new NotificationMessage();
            nm.Title = title;
            nm.Message = msg;
            _notifications.Add(nm);
            this.Visible = true;
        }

        public void AddNotificationMsg(string title, string msg, bool isLocked)
        {
            bool canLockMenus = false;

            if (_notifications == null)
            {
                _notifications = new List<NotificationMessage>(1);
            }

            NotificationMessage nm = new NotificationMessage();
            nm.Title = title;
            nm.Message = msg;
            _notifications.Add(nm);

            canLockMenus = CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_MenuLocking) == Common.Enumerations.PermissionRights.Full;

            if (canLockMenus && isLocked)
            {
                pnlClaimLock.Visible = true;

                var menuLock = Locking.GetLockByLocationId(LocationId);
                if (menuLock != null)
                {
                    var claimLockUser = Locking.GetClaimLockUser(menuLock.LockingId);
                    btnClaimLock.Enabled = claimLockUser == null;
                }

                btnUnlock.Visible = menuLock != null
                    && CurrentUser != null
                    && CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_ClearPublishLocks) == Common.Enumerations.PermissionRights.Full;
            }

            this.Visible = true;
        }

        public bool HasErrors
        {
            get
            {
                return _errors != null && (_errors.Count > 0);
            }
        }

        protected void btnClaimLock_Click(object sender, EventArgs e)
        {
            var menuLock = Locking.GetLockByLocationId(LocationId);
            if (Locking.AddClaimLockUser(menuLock.LockingId, CurrentUser.UserId))
            {
                Web.SignalR.LockOutHub.NotifyUserSuccessMessageOnReload(CurrentUser.UserName, $"Your request has been sent to {menuLock.lockedByUserName}, please wait for them to unlock the menu.");
                Web.SignalR.LockOutHub.NotifyUserWarningMessage(menuLock.lockedByUserName, $"{CurrentUser.UserName} would like to lock the menu and is waiting for you to unlock.");
            }
            else
            {
                var claimLockUser = Locking.GetClaimLockUser(menuLock.LockingId);
                if(claimLockUser != null)
                {
                    Web.SignalR.LockOutHub.NotifyUserErrorMessageOnReload(CurrentUser.UserName, $"{claimLockUser.UserName} has requested a claim lock, please try again later.");
                }
            }
            btnClaimLock.Enabled = false;
            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }
    }

    public class NotificationMessage
    {
        private string _title;

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        private string _message;

        public string Message
        {
            get { return _message; }
            set { _message = value; }
        }


    }
}