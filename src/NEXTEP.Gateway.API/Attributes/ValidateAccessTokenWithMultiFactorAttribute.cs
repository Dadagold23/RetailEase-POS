using NEXTEP.Gateway.API.Business;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace NEXTEP.Gateway.API.Attributes
{
    /// <summary>
    /// Validate the access token in the authorization header
    /// </summary>
    public class ValidateAccessTokenWithMultiFactorAttribute : AuthorizationFilterAttribute
    {
        /// <summary>
        /// Before the action is executed, validate the access token is present, valid, and MFA has completed.
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            if (actionContext.Request.Headers.Contains("Authorization"))
            {
                AuthenticationHeaderValue authorizationHeader = actionContext.Request.Headers.Authorization;

                // Check that the Authorization header is present in the HTTP request and that it is in the
                // format of "Authorization: Bearer <token>"
                if ((authorizationHeader == null) || (authorizationHeader.Scheme.CompareTo("Bearer") != 0) || string.IsNullOrEmpty(authorizationHeader.Parameter))
                {
                    actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid authorization header.");
                }

                if (!ValidateToken(authorizationHeader.Parameter))
                {
                    actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Access token is not valid.");
                }
            }
            else
            {
                actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Access token is required.");
            }
        }

        private bool ValidateToken(string token)
        {
            bool validated = false;
            if (!string.IsNullOrEmpty(token))
            {
                JwtManager jwt = new JwtManager();
                JwtSecret secret = new JwtSecret();
                KeyValuePair<ClaimsPrincipal, bool> tokenClaim;
                tokenClaim = jwt.ValidateToken(token, secret.GetSecretKey());
                if (tokenClaim.Value && jwt.MultiFactorAuthorized(token))
                {
                    validated = true;
                    SetPrincipal(tokenClaim.Key);
                }
            }
            return validated;
        }

        private void SetPrincipal(ClaimsPrincipal claimsPrincipal)
        {
            HttpContext.Current.User = claimsPrincipal;
            Thread.CurrentPrincipal = claimsPrincipal;
        }
    }
}