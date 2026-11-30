using NEXTEP.Gateway.API.Attributes;
using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.Common.API;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Request MFA challenge for user.
    /// </summary>
    [RequireHttps]
    [ValidateAccessToken]
    public class MultiFactorAuthenticationChallengeController : ApiController
    {
        /// <summary>
        /// Request MFA challenge be sent to the selected factor id.
        /// </summary>
        /// <param name="factorType">The okta factor type to use to send the challenge.</param>
        public HttpResponseMessage RequestFactorChallenge(string factorType)
        {
            try
            {
                HttpResponseMessage httpResponseMessage = new HttpResponseMessage();
                AuthenticationHeaderValue authorizationHeader = Request.Headers.Authorization;
                
                LoginManager loginManager = new LoginManager();
                HttpStatusCode statusCode = loginManager.RequestMultiFactorChallenge(authorizationHeader.Parameter, factorType);

                if (statusCode == HttpStatusCode.OK)
                {
                    httpResponseMessage = Request.CreateResponse(HttpStatusCode.OK, 
                        "Multifactor challenge request submitted.");
                }
                else
                {
                    httpResponseMessage = Request.CreateResponse(statusCode,
                        $"Multifactor challenge request failed. Okta returned status code {statusCode}");
                }
                
                return httpResponseMessage;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error requesting factor challenge.");
            }
        }
    }
}