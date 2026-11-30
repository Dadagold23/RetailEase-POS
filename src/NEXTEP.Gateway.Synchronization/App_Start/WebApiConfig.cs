using NEXTEP.Gateway.Synchronization.Attributes;
using System.Web.Http;

namespace NEXTEP.Gateway.Synchronization
{
    /// <summary>
    /// Web API related configuration.
    /// </summary>
    public static class WebApiConfig
    {
        /// <summary>
        /// Register Web API configuration and services.
        /// </summary>
        /// <param name="config"></param>
        public static void Register(HttpConfiguration config)
        {
            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "Synchronize",
                routeTemplate: "api/Synchronize",
                defaults: new { controller = "Synchronization" }
            );

            config.Filters.Add(new RequireHttpsAttribute());
        }
    }
}
