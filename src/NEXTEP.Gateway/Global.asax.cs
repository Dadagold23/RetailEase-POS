using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Net;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.IO;
using System.Security.Claims;
using System.Security.Principal;
using System.ServiceModel.Activation;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using AutoMapper;
using NEXTEP.Gateway.Common.Process;
using NEXTEP.Gateway.MVC;
using NEXTEP.Gateway.Web.MediaManagement;
using NEXTEP.Gateway.WebServices;

namespace NEXTEP.Gateway
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            try
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "mynextep is now running");

                // Forcing SSL/TLS v1.2
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                NEXTEP.Gateway.Common.Utilities.WebFilePathUtility.SetAppPath(Server.MapPath("~"));

				// clear the user page activity data
				Common.API.UserPageActivity.ClearUserPageActivity();
                
                //start up any processes that need to run.
                LocationEventsAlertsDeliveryProcess.GetProcess().Start(Server.MapPath("~") + @"/WebServices/Carriers.xml");
                LocationsNotReportingEvents.GetProcess().Start();
                TempFileCleanUp.GetProcess().Start(Server.MapPath("~"));

                
                // Load up any caches.
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Loading Caches");

                NEXTEP.Gateway.Common.API.Global.Cache = this.Context.Cache;
                Common.API.Locations.LoadLocationsCache();
                Common.API.Company.LoadCompanyCache();
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Caches Loaded");
                RouteTable.Routes.Add(new ServiceRoute("mediaapi", new WebServiceHostFactory(), typeof(MediaApi)));
                AntiForgeryConfig.UniqueClaimTypeIdentifier = ClaimTypes.NameIdentifier;
                AutoMapperInitializer.Initialize();

                
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "ERROR IN APPLICATION STARTUP!");
                Log.Logger.Publish(ex);
            }
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

        }

        protected void Application_End(object sender, EventArgs e)
        {
            //stop any processes that need to run.
            LocationEventsAlertsDeliveryProcess.GetProcess().Stop();
            LocationsNotReportingEvents.GetProcess().Stop();
            TempFileCleanUp.GetProcess().Stop();
            ReportSchedule.GetProcess().Stop();

            
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "mynextep is stopped");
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
                Session.Timeout =  ((Common.API.Users)Membership.Provider.GetUser(User.Identity.Name, true)).PasswordPolicy.SessionTimeout; //set the session timeout based on the user's company
            }
            else
            {
                GenericIdentity client = new GenericIdentity(User.Identity.Name, "Forms");
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "New Session started. User is not authenticated");
            }
        }

        protected void Session_End(object sender, EventArgs e)
        {
            try
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Session has ended. Sessionid:" + Session.SessionID);

                //clean up any left over session objects...
                TempFileCleanUp.GetProcess().DeleteTempFilesForSession(Session.SessionID);

				if (Session["UserId"] != null && !string.IsNullOrEmpty(Session["UserId"].ToString()))
				{
					Common.API.UserPageActivity.RemoveUserActivity(Session["UserId"].ToString());
				}

                //attempt to wrap up the user login record based on the session
                Common.API.Users.LogUserLogout(Session.SessionID, Common.API.Users.LoginSource.Mynextep);
    
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }        
    }
}
