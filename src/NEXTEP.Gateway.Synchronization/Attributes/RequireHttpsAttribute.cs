using System;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace NEXTEP.Gateway.Synchronization.Attributes
{
    /// <summary>
    /// Attribute used to require HTTPS.
    /// </summary>
    public class RequireHttpsAttribute : AuthorizationFilterAttribute
    {
        /// <summary>
        /// Upon authorization, verify that HTTPS was used.
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            if (actionContext.Request.RequestUri.Scheme != Uri.UriSchemeHttps)
            {
                actionContext.Response = new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.Forbidden)
                {
                    ReasonPhrase = "HTTPS Required for this call."
                };
            }
            else
            {
                base.OnAuthorization(actionContext);
            }
        }
    }
}