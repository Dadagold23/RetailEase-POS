using System.Web.Http;
using WebActivatorEx;
using NEXTEP.Gateway.API;
using Swashbuckle.Application;
using NEXTEP.Gateway.API.Filters;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace NEXTEP.Gateway.API
{
    /// <summary>
    /// Swagger Configuration
    /// </summary>
    public class SwaggerConfig
    {
        /// <summary>
        /// Register
        /// </summary>
        public static void Register()
        {
            var thisAssembly = typeof(SwaggerConfig).Assembly;

            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                    {
                        c.SingleApiVersion("v1", "NEXTEP.Gateway.API");
                        c.ApiKey("apiKey")
                            .Description("API Key Authentication")
                            .Name("apiKey")
                            .In("header");
                        c.IncludeXmlComments(GetXmlCommentsPath());
                        c.OperationFilter<AddAuthorizationHeaderParameter>();
                    })
                .EnableSwaggerUi(c =>
                    {
                        c.EnableApiKeySupport("apiKey", "header");
                    });
        }

        private static string GetXmlCommentsPath()
        {
            return System.AppDomain.CurrentDomain.BaseDirectory + @"bin\NEXTEP.Gateway.API.xml";
        }
    }
}
