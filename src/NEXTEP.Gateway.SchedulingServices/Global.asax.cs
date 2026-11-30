using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using NEXTEP.Log;
using System.Configuration;
using NEXTEP.Gateway.Common.Process;

namespace NEXTEP.Gateway.SchedulingServices
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            // Forcing SSL/TLS v1.2
            Logger.Publish(LogLevel.Informational, "TLS 1.2 has to be set");
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            if (!PreloadClient.IsLoaded)
            {
                PreloadClient.Load();
            }

            NEXTEP.Gateway.Common.API.Global.Cache = this.Context.Cache;
        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {
            Logger.Publish(LogLevel.Informational, "Scheduling Services Has Stopped");
        }
    }
}