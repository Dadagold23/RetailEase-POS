using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Net;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;


namespace NEXTEP.Gateway.WebServices
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "mynextep web services are now running");

            // Forcing SSL/TLS v1.2
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.SetAppPath(Server.MapPath("~"));

            //load up any caches
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Loading Caches");

            NEXTEP.Gateway.Common.API.Global.Cache = this.Context.Cache;
            Common.API.Locations.LoadLocationsCache();
            Common.API.Company.LoadCompanyCache();
            
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Caches Loaded");
        }

        protected void Application_End(object sender, EventArgs e)
        {
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "mynextep web services are stopped");
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            try
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "An unhandled application error has occurred and was caught in the Global.asax");
                Common.API.Logger.Publish(Server.GetLastError());
            }
            catch (Exception ex)
            {
                string x = ex.Message;
            }
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            if (User.Identity.IsAuthenticated)
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "New Session started. User is Authenticated as: " + User.Identity.Name);
            }
            else
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "New Session started. User is not authenticated");
            }
        }

        protected void Session_End(object sender, EventArgs e)
        {
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Session has ended. Sessionid:" + Session.SessionID);
        }
    }
}