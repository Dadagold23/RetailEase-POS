using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNet.SignalR;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.SignalR
{
    public class ImportHub : Hub
    {
        private readonly static ConnectionMapping<string> _connections = new ConnectionMapping<string>();

        public override Task OnConnected()
        {
            string userName = Context.User.Identity.Name;

            if (userName.Length > 0)
            {
                if (!_connections.GetConnections(userName).Contains(Context.ConnectionId))
                {
                    _connections.Add(userName, Context.ConnectionId);
                }                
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

        public static void InitProgress(string userName, int totalSteps)
        {
            IHubContext _hubContext = GlobalHost.ConnectionManager.GetHubContext<NEXTEP.Gateway.Web.SignalR.ImportHub>();

            if (_hubContext == null)
            {
                return;
            }

            // only send the message to the current user
            foreach (string connectionId in _connections.GetConnections(userName))
            {
                _hubContext.Clients.All.importProgressInit(totalSteps);
            }
        }

        public static void ProgressUpdate(string userName, int step, string message)
        {
            IHubContext _hubContext = GlobalHost.ConnectionManager.GetHubContext<NEXTEP.Gateway.Web.SignalR.ImportHub>();

            if (_hubContext == null)
            {
                return;
            }

            // only send the message to the current user
            foreach (string connectionId in _connections.GetConnections(userName))
            {
                _hubContext.Clients.Client(connectionId).importProgressUpdate(step, message);
            }
        }        
    }
}