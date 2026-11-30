using System.Web.Mvc;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates
{
    public class SoftwareUpdatesAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "SoftwareUpdates";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.Routes.MapMvcAttributeRoutes();

            context.MapRoute(
                "SoftwareUpdates_default",
                "SoftwareUpdates/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}