using System.Web.Mvc;
using System.Web.Routing;
using Microsoft.AspNet.FriendlyUrls;

namespace NEXTEP.Gateway
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.EnableFriendlyUrls();
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            //The line below makes sure .asmx services are called:
            routes.IgnoreRoute("{*x}", new { x = @".*\.asmx(/.*)?" });
        }

    }
}