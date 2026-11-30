using Microsoft.IdentityModel.Tokens;
using NEXTEP.Gateway.Common.API;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Class to generate and validate JWTs.
    /// </summary>
    public class JwtManager
    {
        private static readonly string IssuingEntity = "NEXTEP Gateway API";

        /// <summary>
        /// Generate JWT using userName and secretKey.
        /// </summary>
        /// <param name="userName">The userName for which the token is being created.</param>
        /// <param name="secretKey">The secret key to use when generating the JWT.</param>
        /// <param name="authorized">Value we should use to determine if 2FA authorized.</param>
        /// <param name="authorizedPermissions">List of permissions and rights for the user.</param>
        /// <returns></returns>
        public string GenerateToken(string userName, string secretKey, bool authorized, List<PermissionsValue> authorizedPermissions = null)
        {
            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
            byte[] key = Encoding.UTF8.GetBytes(secretKey);
            SymmetricSecurityKey securityKey = new SymmetricSecurityKey(key);

            SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] {
                    new Claim(ClaimTypes.UserData, userName),
                    new Claim("Authorized", authorized.ToString())
                }),
                Expires = DateTime.UtcNow.AddMinutes(60),
                SigningCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature),
                Issuer = IssuingEntity
            };

            JwtSecurityToken token = handler.CreateJwtSecurityToken(descriptor);

            if (authorizedPermissions != null)
            {
                token.Payload["Permissions"] = authorizedPermissions;
            }

            return handler.WriteToken(token);
        }

        /// <summary>
        /// Validate token against secret key.
        /// </summary>
        /// <param name="token">The JWT to validate.</param>
        /// <param name="secretKey">The secret key that was used to create the token.</param>
        /// <returns></returns>
        public KeyValuePair<ClaimsPrincipal, bool> ValidateToken(string token, string secretKey)
        {
            ClaimsPrincipal principal = null;
            try
            {
                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                SecurityToken validatedToken = new JwtSecurityToken();
                TokenValidationParameters validationParameters = GenerateUserTokenValidationParameters(secretKey);
                principal = tokenHandler.ValidateToken(token, validationParameters, out validatedToken);

                return new KeyValuePair<ClaimsPrincipal, bool>(principal, true);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return new KeyValuePair<ClaimsPrincipal, bool>(principal, false);
            }
        }

        /// <summary>
        /// Check if MFA has successfully passed for the token. ("Authorized" is true.)
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public bool MultiFactorAuthorized(string token)
        {
            try
            {
                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken securityToken = tokenHandler.ReadJwtToken(token);
                string authorizedValue = securityToken.Claims.First(claim => claim.Type == "Authorized").Value;
                return authorizedValue.ToLower() == "true";
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }
        }

        /// <summary>
        /// Retrieve ClaimsPrincipal from expired token. 
        /// </summary>
        /// <param name="token">JWT as string</param>
        /// <param name="secretKey">Secret key used to generate the JWT.</param>
        /// <returns></returns>
        public Claim GetUserClaimFromExpiredToken(string token, string secretKey)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ValidateLifetime = false
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

            if (!(securityToken is JwtSecurityToken jwtSecurityToken) || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid security token.");
            }

            Claim userClaim = principal.Claims.Where(x => x.Type == ClaimTypes.UserData).FirstOrDefault();
            
            return userClaim;
        }

        private TokenValidationParameters GenerateUserTokenValidationParameters(string secretKey)
        {
            byte[] key = Encoding.UTF8.GetBytes(secretKey);
            return new TokenValidationParameters()
            {
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ClockSkew = TimeSpan.Zero,
                ValidateAudience = false,
                ValidateIssuer = true,
                ValidIssuers = new List<string> { IssuingEntity }
            };
        }
    }
}