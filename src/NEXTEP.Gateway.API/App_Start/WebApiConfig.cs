using NEXTEP.Gateway.API.Attributes;
using System.Web.Http;

namespace NEXTEP.Gateway.API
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
                name: "Login",
                routeTemplate: "api/Login",
                defaults: new { controller = "Login" }
            );

            config.Routes.MapHttpRoute(
                name: "VerifyMultiFactorAuthentication",
                routeTemplate: "api/VerifyMultiFactorAuthentication/{mfaSecret}",
                defaults: new { controller = "MultiFactorAuthentication" }
            );

            config.Routes.MapHttpRoute(
                name: "GetOrders",
                routeTemplate: "api/Orders",
                defaults: new { controller = "Order" }
            );

            config.Routes.MapHttpRoute(
                name: "GetOrderDetails",
                routeTemplate: "api/OrderDetail/{companyIdentifier}/{orderId}",
                defaults: new { controller = "OrderDetail" }
            );

            config.Routes.MapHttpRoute(
                name: "PostVoidOrder",
                routeTemplate: "api/VoidOrder/{companyIdentifier}/{locationIdentifier}/{OrderId}",
                defaults: new { controller = "VoidOrder" }
            );

            config.Routes.MapHttpRoute(
                name: "GetCustomers",
                routeTemplate: "api/Customers",
                defaults: new { controller = "Customers" }
            );

            config.Routes.MapHttpRoute(
                name: "GetLocations",
                routeTemplate: "api/Locations/{customerIdentifier}",
                defaults: new { controller = "Locations" }
            );

            config.Routes.MapHttpRoute(
                name: "GetPerformanceData",
                routeTemplate: "api/Performance/{companyIdentifier}/{locationIdentifier}",
                defaults: new { controller = "Performance" }
            );

            config.Routes.MapHttpRoute(
                name: "GetItems",
                routeTemplate: "api/Items/{companyIdentifier}/{locationIdentifier}",
                defaults: new { controller = "Item" }
            );

            config.Routes.MapHttpRoute(
                name: "PostItemEdit",
                routeTemplate: "api/Items/{companyIdentifier}/{locationIdentifier}/{posid}/{price}/{enabled}",
                defaults: new { controller = "Item" }
            );

            config.Routes.MapHttpRoute(
                name: "GetControlPanel",
                routeTemplate: "api/ControlPanel/{companyIdentifier}/{locationIdentifier}",
                defaults: new { controller = "ControlPanel" }
            );

            config.Routes.MapHttpRoute(
                name: "UpdateDeviceStatus",
                routeTemplate: "api/ControlPanel",
                defaults: new { controller = "Device" }
            );

            config.Routes.MapHttpRoute(
                name: "PasswordReset",
                routeTemplate: "api/Accounts/PasswordReset/{accountEmail}",
                defaults: new { controller = "Accounts" }
            );

            config.Routes.MapHttpRoute(
                name: "RequestOktaChallenge",
                routeTemplate: "api/RequestOktaChallenge/{factorType}",
                defaults: new { controller = "MultiFactorAuthenticationChallenge" }
            );

            config.Routes.MapHttpRoute(
                name: "GetUserDetail",
                routeTemplate: "api/UserInformation",
                defaults: new { controller = "User" }
            );

            config.Routes.MapHttpRoute(
                name: "Refresh",
                routeTemplate: "api/Refresh",
                defaults: new { controller = "RefreshToken" }
            );

            config.Routes.MapHttpRoute(
                name: "Revoke",
                routeTemplate: "api/Revoke",
                defaults: new { controller = "RefreshToken" }
            );

            config.Filters.Add(new RequireHttpsAttribute());
        }
    }
}
