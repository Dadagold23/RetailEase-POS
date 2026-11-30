using Swashbuckle.Swagger;
using System.Collections.Generic;
using System.Web.Http.Description;

namespace NEXTEP.Gateway.API.Filters
{
    /// <summary>
    /// Add an authorization header field in the swagger ui
    /// </summary>
    public class AddAuthorizationHeaderParameter : IOperationFilter
    {
        /// <summary>
        /// Applies the filter
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="schemaRegistry"></param>
        /// <param name="apiDescription"></param>
        public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
        {
            //The login message does not take a bearer token, so we don't want to show it in Swagger.
            //Because the user can't login, the password reset message will not have a bearer token.
            if (operation.operationId != "Login_Login" && 
                operation.operationId != "Accounts_PostPasswordReset" &&
                operation.operationId != "RefreshToken_Refresh")
            {
                if (operation.parameters == null)
                {
                    operation.parameters = new List<Parameter>();
                }

                operation.parameters.Add(new Parameter
                {
                    name = "Authorization",
                    @in = "header",
                    type = "string",
                    description = "Access token",
                    required = false,
                    @default = "Bearer "
                });
            }
        }
    }
}