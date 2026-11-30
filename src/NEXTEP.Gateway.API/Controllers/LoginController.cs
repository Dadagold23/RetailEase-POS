using NEXTEP.Gateway.API.Attributes;
using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Login;
using NEXTEP.Gateway.API.Models.Token;
using NEXTEP.Gateway.Common.API;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Login
    /// </summary>
    [RequireHttps]
    public class LoginController : ApiController
    {
        /// <summary>
        /// Login and generate a new access token
        /// </summary>
        /// <param name="login">Object containing username and password.</param>
        public HttpResponseMessage Login([FromBody]Login login)
        {
            try
            {
                if (login == null || string.IsNullOrEmpty(login.Username) || string.IsNullOrEmpty(login.Password))
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Login information is required.");
                }
                
                LoginManager loginManager = new LoginManager();
                LoginResult loginResult = loginManager.Process(login.Username, login.Password);
                HttpResponseMessage response = new HttpResponseMessage();

                TokenResponse tokenResponse = BuildTokenResponse(loginResult);

                switch (loginResult.LoginResultValue)
                {
                    case Enumerations.LoginResultValue.Authorized:
                        response = Request.CreateResponse(HttpStatusCode.OK, tokenResponse);
                        break;
                    case Enumerations.LoginResultValue.TwoFactorAuthorizationRequired:
                        response = Request.CreateResponse(HttpStatusCode.Unauthorized, tokenResponse);
                        break;
                    case Enumerations.LoginResultValue.InvalidUserNamePassword:
                        response = Request.CreateResponse(HttpStatusCode.Unauthorized, tokenResponse);
                        break;
                }

                return response;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error logging in.");
            }
        }

        private TokenResponse BuildTokenResponse(LoginResult loginResult)
        {
            TokenResponse tokenResponse = new TokenResponse
            {
                AccessToken = loginResult.Token,
                IsLockedOut = loginResult.IsLockedOut,
                LockoutMinutes = loginResult.LockoutMinutes,
                MFAFactors = loginResult.Factors,
                RemainingPasswordAttempts = loginResult.RemainingPasswordAttempts,
                RefreshToken = loginResult.RefreshToken
            };

            return tokenResponse;
        }
    }
}