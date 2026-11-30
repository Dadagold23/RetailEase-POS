using NEXTEP.Gateway.API.Attributes;
using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Token;
using NEXTEP.Gateway.Common.API;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Verify Multi Factor Authentication in the token.
    /// </summary>
    [RequireHttps]
    [ValidateAccessToken]
    public class MultiFactorAuthenticationController : ApiController
    {
        /// <summary>
        /// Verify the MFA secret provided in the message
        /// </summary>
        /// <param name="mfaSecret">The verification code sent to the user.</param>
        /// <param name="factorType">The factor type that the verification code was sent to.</param>
        public HttpResponseMessage Verify(string mfaSecret, string factorType)
        {
            try
            {
                AuthenticationHeaderValue authorizationHeader = Request.Headers.Authorization;
                LoginManager loginManager = new LoginManager();
                
                HttpResponseMessage httpResponseMessage = new HttpResponseMessage();

                MultiFactorAuthorizationResult result = loginManager.ValidateMultiFactorAuthorization(authorizationHeader.Parameter, mfaSecret, factorType);
                if (result.Authorized)
                {
                    httpResponseMessage = Request.CreateResponse(HttpStatusCode.OK, 
                        new MultiFactorAuthenticationTokenResponse { AccessToken = result.Token, RefreshToken = result.RefreshToken });
                }
                else
                {
                    httpResponseMessage = Request.CreateResponse(HttpStatusCode.Unauthorized, 
                        new MultiFactorAuthenticationTokenResponse { AccessToken = null, IsLockedOut = result.IsLockedOut, Error = result.Error, RefreshToken = null });
                }

                return httpResponseMessage;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error verifying MFA value.");
            }
        }
    }
}