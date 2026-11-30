using NEXTEP.Gateway.API.Attributes;
using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Token;
using NEXTEP.Gateway.Common.API;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Controller for Refresh Tokens
    /// </summary>
    [RequireHttps]
    [Logging]
    public class RefreshTokenController : ApiController
    {
        /// <summary>
        /// Refresh token to avoid having to login after JWT expires.
        /// </summary>
        /// <param name="tokenModel"></param>
        /// <returns></returns>
        [Route("api/Refresh")]
        public IHttpActionResult Refresh([FromBody]TokenModel tokenModel)
        {
            try
            {
                if (tokenModel is null || string.IsNullOrEmpty(tokenModel.AccessToken) || string.IsNullOrEmpty(tokenModel.RefreshToken))
                {
                    return BadRequest("Invalid token model.");
                }

                JwtManager jwtManager = new JwtManager();
                JwtSecret jwtSecret = new JwtSecret();

                Claim claim = jwtManager.GetUserClaimFromExpiredToken(tokenModel.AccessToken, jwtSecret.GetSecretKey());
                if (claim == null)
                {
                    return BadRequest("Invalid access token claims.");
                }
                
                Users user = new Users(claim.Value);
                if (user == null)
                {
                    return BadRequest("Invalid user in claim.");
                }

                RefreshToken refreshToken = new RefreshToken();
                UserRefreshToken userRefreshToken = refreshToken.GetUserRefreshToken(user.UserId);

                if (userRefreshToken == null ||
                    userRefreshToken.RefreshToken != tokenModel.RefreshToken ||
                    userRefreshToken.RefreshTokenExpiration <= DateTime.Now)
                {
                    return BadRequest("Invalid access token or refresh token.");
                }
      
                PermissionsBuilder permissionsBuilder = new PermissionsBuilder(new Permission());
                string newAccessToken = jwtManager.GenerateToken(user.UserName, jwtSecret.GetSecretKey(), true, permissionsBuilder.Get(user));
                string newRefreshToken = refreshToken.GenerateRefreshToken();

                userRefreshToken.RefreshToken = newRefreshToken;
                //The refresh token will stay active for 7 days.
                userRefreshToken.RefreshTokenExpiration = DateTime.Now.AddDays(7);
                refreshToken.SaveUserRefreshToken(userRefreshToken);

                TokenModel updatedToken = new TokenModel { AccessToken = newAccessToken, RefreshToken = newRefreshToken };

                return Ok(updatedToken);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return InternalServerError();
            }
        }

        /// <summary>
        /// Revoke refresh token. This will force the user to log in if the JWT expires.
        /// </summary>
        /// <returns></returns>
        [ValidateAccessTokenWithMultiFactor]
        [Route("api/Revoke")]
        public IHttpActionResult Revoke()
        {
            try
            {
                ClaimsPrincipal principal = (ClaimsPrincipal)Thread.CurrentPrincipal;
                Claim userClaim = principal.Claims.Where(x => x.Type == ClaimTypes.UserData).FirstOrDefault();
                if (userClaim != null)
                {
                    Users user = new Users(userClaim.Value);
                    RefreshToken refreshToken = new RefreshToken();
                    refreshToken.SaveUserRefreshToken(new UserRefreshToken
                    {
                        UserId = user.UserId,
                        RefreshToken = null,
                        RefreshTokenExpiration = null
                    });
                    return Ok("Refresh token revoked.");
                }
                else
                {
                    return BadRequest("Invalid access token.");
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return InternalServerError();
            }
        }
    }
}