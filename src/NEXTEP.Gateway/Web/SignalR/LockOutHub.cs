using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using System.Data;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.SignalR
{
    public class LockOutHub : Hub
    {
        private readonly static ConnectionMapping<string> _connections = new ConnectionMapping<string>();
        private static Dictionary<string, Locking> _NeedsBroadcastMessage = new Dictionary<string, Locking>();
        private static Dictionary<string, int> _NeedsBroadcastMessageForOwner = new Dictionary<string, int>();
        private static Dictionary<string, string> _NeedsBroadcastSuccessMessageOnReload = new Dictionary<string, string>();
        private static Dictionary<string, string> _NeedsBroadcastErrorMessageOnReload = new Dictionary<string, string>();
        private static Dictionary<string, string> _NeedsBroadcastWarningMessageOnReload = new Dictionary<string, string>();
        private static Dictionary<string, BroadcastMessage> _NeedsRefreshMenusLocationsOnReload = new Dictionary<string, BroadcastMessage>();
        private static Dictionary<string, BroadcastMessage> _NeedsRefreshMenusUsersOnReload = new Dictionary<string, BroadcastMessage>();

        private static string _LockingMessage = "{0} has requested to lock the menus in {1} minute(s) starting at {2}. Please save your changes and exit the menus";
        private static string _LockingMessageForClaimLock = "{0} has requested to lock the menus starting at {1}.";
        private static string _LockingUpdateMessage = "{0} has requested to lock this menu. The lock will be put in place in {1}. Please save your changes and exit the menus";
        private static string _LockingInProgressMessage = "The menu lock has been requested. Please wait for user to be locked out. This page will be refreshed shortly to provide latest updates.";
        private static string _LockingPublishStartedMessage = "{0} has started the menu publish process.";
        private static string _LockingPublishFinishedMessage = "{0} has finished the menu publish process.";

        public override Task OnConnected()
        {
            string userName = Context.User.Identity.Name;

            if (userName.Length > 0)
            {
                if (!_connections.GetConnections(userName).Contains(Context.ConnectionId))
                {
                    _connections.Add(userName, Context.ConnectionId);
                }

                CheckUsersNeedingMessages(userName, Context.ConnectionId);
            }

            return base.OnConnected();
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            string userName = Context.User.Identity.Name;

            if (userName.Length > 0)
            {
                _connections.Remove(userName, Context.ConnectionId);
            }

            return base.OnDisconnected(stopCalled);
        }

        public override Task OnReconnected()
        {
            string userName = Context.User.Identity.Name;

            if (userName != null)
            {
                if (!_connections.GetConnections(userName).Contains(Context.ConnectionId))
                {
                    _connections.Add(userName, Context.ConnectionId);
                }
            }

            return base.OnReconnected();
        }

        public static void UnLockMenus(string currentUser, string companyId, string locationId, string folder, Locking myLock = null)
        {
            IHubContext _hubContext = GlobalHost.ConnectionManager.GetHubContext<NEXTEP.Gateway.Web.SignalR.LockOutHub>();

            if (_hubContext == null)
            {
                return;
            }

            List<string> lstAffectedUsers = new List<string>();

            Dictionary<string, HashSet<string>> dicUsers = _connections.GetAllConnections();

            List<UserPageActivityUsers> pageaffectedUsers = UserPageActivity.GetFolderActivity(companyId, locationId, folder);

            foreach (UserPageActivityUsers upaUser in pageaffectedUsers)
            {
                string userEmail = upaUser.UserEmail;

                foreach (string username in dicUsers.Keys)
                {
                    if (username == userEmail)
                    {
                        if (!lstAffectedUsers.Contains(username))
                        {
                            lstAffectedUsers.Add(username);
                        }
                    }
                }
            }

            if (lstAffectedUsers.Count > 0)
            {
                var claimLockUser = myLock == null ? null : Locking.GetClaimLockUser(myLock.LockingId);
                foreach (string user in lstAffectedUsers)
                {
                    string message = string.Format("Menu has been unlocked.");

                    foreach (string connectionId in _connections.GetConnections(user))
                    {
                        if (claimLockUser == null || claimLockUser.UserName == user)
                        {
                            _hubContext.Clients.Client(connectionId).BroadcastUnLockMessage(currentUser, message, 1);
                        }
                        else
                        {
                            _hubContext.Clients.Client(connectionId).broadcastSuccessMessage(message);
                        }
                    }
                }
            }
        }

        public static void LockOutLocations(string currentUser, string companyId, string locationId, string folder,
            int delay, bool notifyOwner = true, bool isLockOutForClaimLock = false)
        {
            IHubContext _hubContext = GlobalHost.ConnectionManager.GetHubContext<NEXTEP.Gateway.Web.SignalR.LockOutHub>();

            if (_hubContext == null)
            {
                return;
            }

            List<string> lstAffectedUsers = new List<string>();

            Dictionary<string, HashSet<string>> dicUsers = _connections.GetAllConnections();

            List<UserPageActivityUsers> pageaffectedUsers = UserPageActivity.GetFolderActivity(companyId, locationId, folder);

            pageaffectedUsers = pageaffectedUsers.Where(u => u.UserName != currentUser).ToList<UserPageActivityUsers>();

            foreach (UserPageActivityUsers upaUser in pageaffectedUsers)
            {
                string userEmail = upaUser.UserEmail;

                if (userEmail != currentUser)
                {
                    foreach (string userName in dicUsers.Keys)
                    {
                        if (userName == userEmail)
                        {
                            if (!lstAffectedUsers.Contains(userName))
                            {
                                lstAffectedUsers.Add(userName);
                            }
                        }
                    }
                }
            }

            if (lstAffectedUsers.Count > 0)
            {
                foreach (string userName in lstAffectedUsers)
                {
                    string message = isLockOutForClaimLock
                        ? string.Format(_LockingMessageForClaimLock, currentUser, DateTime.Now.ToString("h:mm:ss tt"))
                        : string.Format(_LockingMessage, currentUser, delay, DateTime.Now.ToString("h:mm:ss tt"));

                    foreach (string connectionId in _connections.GetConnections(userName))
                    {
                        _hubContext.Clients.Client(connectionId).broadcastLockoutMessage(currentUser, message, delay, false);
                    }
                }
            }

            if (notifyOwner)
            {
                NotifyOwnerAboutLockout(currentUser, delay);
            }
        }

        public static void NotifyUserAboutLockout(string currentUser, Locking lLock)
        {
            if (_NeedsBroadcastMessage.ContainsKey(currentUser))
            {
                _NeedsBroadcastMessage.Remove(currentUser);
            }

            _NeedsBroadcastMessage.Add(currentUser, lLock);
        }

        public static void NotifyOwnerAboutLockout(string currentUser, int nDelay)
        {
            if (_NeedsBroadcastMessageForOwner.ContainsKey(currentUser))
            {
                _NeedsBroadcastMessageForOwner.Remove(currentUser);
            }

            _NeedsBroadcastMessageForOwner.Add(currentUser, nDelay);
        }

        public static void NotifyUserAboutPublish(Locking lLock, string sPublishUserName, bool bIsFinished)
        {
            IHubContext _hubContext = GlobalHost.ConnectionManager.GetHubContext<NEXTEP.Gateway.Web.SignalR.LockOutHub>();

            if (_hubContext == null)
            {
                return;
            }

            Dictionary<string, HashSet<string>> dicUsers = _connections.GetAllConnections();

            if (sPublishUserName != lLock.lockedByUserName)
            {
                foreach (string userName in dicUsers.Keys)
                {
                    if (userName == lLock.lockedByUserName)
                    {
                        foreach (string connectionId in _connections.GetConnections(lLock.lockedByUserName))
                        {
                            if (bIsFinished)
                            {
                                _hubContext.Clients.Client(connectionId).broadcastLockoutPublishMessage(lLock.lockedByUserName, string.Format(_LockingPublishFinishedMessage, sPublishUserName));
                            }
                            else
                            {
                                _hubContext.Clients.Client(connectionId).broadcastLockoutPublishMessage(lLock.lockedByUserName, string.Format(_LockingPublishStartedMessage, sPublishUserName));
                            }
                        }
                    }
                }
            }
        }

        public static void NotifyUserWarningMessage(string userName, string message)
        {
            IHubContext _hubContext = GlobalHost.ConnectionManager.GetHubContext<LockOutHub>();

            if (_hubContext == null)
            {
                return;
            }

            foreach (string connectionId in _connections.GetConnections(userName))
            {
                _hubContext.Clients.Client(connectionId).broadcastWarningMessage(message);
            }
        }

        public static void NotifyUserSuccessMessage(string userName, string message)
        {
            IHubContext _hubContext = GlobalHost.ConnectionManager.GetHubContext<LockOutHub>();

            if (_hubContext == null)
            {
                return;
            }

            foreach (string connectionId in _connections.GetConnections(userName))
            {
                _hubContext.Clients.Client(connectionId).broadcastSuccessMessage(message);
            }
        }

        public static void NotifyUserErrorMessage(string userName, string message)
        {
            IHubContext _hubContext = GlobalHost.ConnectionManager.GetHubContext<LockOutHub>();

            if (_hubContext == null)
            {
                return;
            }

            foreach (string connectionId in _connections.GetConnections(userName))
            {
                _hubContext.Clients.Client(connectionId).broadcastErrorMessage(message);
            }
        }

        public static void NotifyUserSuccessMessageOnReload(string userName, string message)
        {
            if (_NeedsBroadcastSuccessMessageOnReload.ContainsKey(userName))
            {
                _NeedsBroadcastSuccessMessageOnReload.Remove(userName);
            }

            _NeedsBroadcastSuccessMessageOnReload.Add(userName, message);
        }

        public static void NotifyUserErrorMessageOnReload(string userName, string message)
        {
            if (_NeedsBroadcastErrorMessageOnReload.ContainsKey(userName))
            {
                _NeedsBroadcastErrorMessageOnReload.Remove(userName);
            }

            _NeedsBroadcastErrorMessageOnReload.Add(userName, message);
        }

        public static void NotifyUserWarningMessageOnReload(string userName, string message)
        {
            if (_NeedsBroadcastWarningMessageOnReload.ContainsKey(userName))
            {
                _NeedsBroadcastWarningMessageOnReload.Remove(userName);
            }

            _NeedsBroadcastWarningMessageOnReload.Add(userName, message);
        }

        public static void NotifyUsersRefreshSystemManagement(string companyId, string locationId, string scheduledUser)
        {
            IHubContext _hubContext = GlobalHost.ConnectionManager.GetHubContext<LockOutHub>();

            if (_hubContext == null)
            {
                return;
            }

            string folder = "SystemManagement";
            List<string> lstAffectedUsers = new List<string>();
            Dictionary<string, HashSet<string>> dicUsers = _connections.GetAllConnections();

            List<UserPageActivityUsers> pageAffectedUsers = UserPageActivity.GetFolderActivity(companyId, locationId, folder);
            lstAffectedUsers = pageAffectedUsers
                .Where(x => !string.IsNullOrWhiteSpace(x.UserEmail) && dicUsers.Keys.Contains(x.UserEmail))
                .Select(x => x.UserEmail).ToList();

            string message = $"System Setting updates by {scheduledUser} has been completed.";

            if (lstAffectedUsers.Count > 0)
            {
                foreach (string userName in lstAffectedUsers)
                {
                    foreach (string connectionId in _connections.GetConnections(userName))
                    {
                        _hubContext.Clients.Client(connectionId).refreshSystemManagement(message);
                    }
                }
            }
        }

        public static void NotifyAllUserRefreshMenusMessage(string companyId, string locationId, string folder)
        {
            IHubContext _hubContext = GlobalHost.ConnectionManager.GetHubContext<LockOutHub>();

            if (_hubContext == null)
            {
                return;
            }

            List<string> lstAffectedUsers = new List<string>();
            Dictionary<string, HashSet<string>> dicUsers = _connections.GetAllConnections();

            List<UserPageActivityUsers> pageAffectedUsers = UserPageActivity.GetFolderActivity(companyId, locationId, folder);
            lstAffectedUsers = pageAffectedUsers
                .Where(x => !string.IsNullOrWhiteSpace(x.UserEmail) && dicUsers.Keys.Contains(x.UserEmail))
                .Select(x => x.UserEmail).ToList();

            DateTime currentTime = DateTime.Now;
            string message = $"The page will be refreshed automatically and return to the main page in 1 minute starting at {currentTime.ToString("h:mm:ss tt")} due to menu sync updates. Please save your changes.";
            BroadcastMessage broadcastMessage = new BroadcastMessage { StartTime = currentTime, Message = message, Delay = 60 };

            if (lstAffectedUsers.Count > 0)
            {
                foreach (string userName in lstAffectedUsers)
                {
                    foreach (string connectionId in _connections.GetConnections(userName))
                    {
                        _hubContext.Clients.Client(connectionId).refreshMenus(message, 60);
                    }
                }
            }

            _NeedsRefreshMenusLocationsOnReload.Clear();
            _NeedsRefreshMenusLocationsOnReload.Add(locationId, broadcastMessage);
        }

        public static void CheckIfToNotifyUserAboutRefresh(string currentUser, string locationId)
        {
            try
            {
                if (_NeedsRefreshMenusLocationsOnReload.ContainsKey(locationId))
                {
                    var broadcastMessage = _NeedsRefreshMenusLocationsOnReload[locationId];
                    if (broadcastMessage.StartTime.AddSeconds(broadcastMessage.Delay) > DateTime.Now)
                    {
                        NotifyUserRefreshMenusOnReload(currentUser, broadcastMessage);
                    }
                    else
                    {
                        _NeedsRefreshMenusLocationsOnReload.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private static void NotifyUserRefreshMenusOnReload(string currentUser, BroadcastMessage broadcastMessage)
        {
            if (_NeedsRefreshMenusUsersOnReload.ContainsKey(currentUser))
            {
                _NeedsRefreshMenusUsersOnReload.Remove(currentUser);
            }
            _NeedsRefreshMenusUsersOnReload.Add(currentUser, broadcastMessage);
        }

        private static void CheckUsersNeedingMessages(string userToCheck, string sConnectionId)
        {
            int nMinutes = 0;

            double dSeconds = 0.0;
            double dTotalSeconds = 0.0;

            string sMessage = "";
            string sTimeLeft = "";

            Dictionary<string, HashSet<string>> dicUsers = _connections.GetAllConnections();
            IHubContext _hubContext = GlobalHost.ConnectionManager.GetHubContext<NEXTEP.Gateway.Web.SignalR.LockOutHub>();

            if (_hubContext == null)
            {
                return;
            }

            if (_NeedsBroadcastMessage.Keys.Contains(userToCheck))
            {
                Locking lLock = _NeedsBroadcastMessage[userToCheck];

                dTotalSeconds = (lLock.LockedDate - DateTime.Now).TotalSeconds;

                nMinutes = (int)(dTotalSeconds / 60);
                dSeconds = (dTotalSeconds % 60);

                if (nMinutes > 0)
                {
                    sTimeLeft = string.Format("{0} minutes and {1} seconds", nMinutes, dSeconds.ToString("N0"));
                }
                else
                {
                    sTimeLeft = string.Format("{0} seconds", dSeconds.ToString("N0"));
                }

                sMessage = string.Format(_LockingUpdateMessage, lLock.lockedByUserName, sTimeLeft);

                _hubContext.Clients.Client(sConnectionId).broadcastLockoutMessage(lLock.lockedByUserName, sMessage, dTotalSeconds, true);

                _NeedsBroadcastMessage.Remove(userToCheck);
            }

            if (_NeedsBroadcastMessageForOwner.Keys.Contains(userToCheck))
            {
                int nDelay = _NeedsBroadcastMessageForOwner[userToCheck];

                _hubContext.Clients.Client(sConnectionId).broadcastLockoutMessageForOwner(userToCheck, _LockingInProgressMessage, nDelay);

                _NeedsBroadcastMessageForOwner.Remove(userToCheck);
            }

            if (_NeedsBroadcastSuccessMessageOnReload.ContainsKey(userToCheck))
            {
                var message = _NeedsBroadcastSuccessMessageOnReload[userToCheck];
                _hubContext.Clients.Client(sConnectionId).broadcastSuccessMessage(message);

                _NeedsBroadcastSuccessMessageOnReload.Remove(userToCheck);
            }

            if (_NeedsBroadcastErrorMessageOnReload.ContainsKey(userToCheck))
            {
                var message = _NeedsBroadcastErrorMessageOnReload[userToCheck];
                _hubContext.Clients.Client(sConnectionId).broadcastErrorMessage(message);

                _NeedsBroadcastErrorMessageOnReload.Remove(userToCheck);
            }

            if (_NeedsBroadcastWarningMessageOnReload.ContainsKey(userToCheck))
            {
                var message = _NeedsBroadcastWarningMessageOnReload[userToCheck];
                _hubContext.Clients.Client(sConnectionId).broadcastWarningMessage(message);

                _NeedsBroadcastWarningMessageOnReload.Remove(userToCheck);
            }

            if (_NeedsRefreshMenusUsersOnReload.ContainsKey(userToCheck))
            {
                var broadcastMessage = _NeedsRefreshMenusUsersOnReload[userToCheck];
                var totalLeftSeconds = 60 - (DateTime.Now - broadcastMessage.StartTime).TotalSeconds;
                if (totalLeftSeconds < 0)
                {
                    totalLeftSeconds = 0;
                }
                _hubContext.Clients.Client(sConnectionId).refreshMenus(broadcastMessage.Message, totalLeftSeconds);

                _NeedsRefreshMenusUsersOnReload.Remove(userToCheck);
            }
        }
    }

    public class BroadcastMessage
    {
        public string Message { set; get; }
        public DateTime StartTime { set; get; }
        public int Delay { set; get; }
    }
}
