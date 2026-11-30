using NEXTEP.Common.MFA;
using NEXTEP.Common.MFA.Models;
using NEXTEP.Gateway.API.Models.FactorModels;
using NEXTEP.Gateway.API.Models.Token;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.Provider;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class to process login logic when using NEXTEP.Gateway.API.
    /// </summary>
    public class LoginManager
    {
        private const string _oktaLockedOut = "Okta Error Info: LOCKED_OUT";
        private const string _oktaSmsFactorName = "sms";
        
        /// <summary>
        /// Process login for NEXTEP.Gateway.API. 
        /// </summary>
        /// <param name="userName">The userName of the user logging in.</param>
        /// <param name="password">The password of the user logging in.</param>
        /// <returns>If login valid and 2FA is not enabled, return authorized. 
        /// If login valid and 2FA is enabled, return 2FA authorization required. 
        /// If login not valid, return invalid username and password.</returns>
        public LoginResult Process(string userName, string password)
        {
            NextepMembershipProvider nextepMembershipProvider = new NextepMembershipProvider();
            JwtSecret secret = new JwtSecret();
            LoginResult result = new LoginResult();
            JwtManager jwtManager = new JwtManager();

            if (nextepMembershipProvider.ValidateUser(userName, password))
            {
                Users user = new Users(userName);
                AuthenticationType authenticationType = user.PasswordPolicy.PasswordProvider.Authentication;
                
                bool multiFactorAuthorizationRequired = MultiFactorAuthorizationRequired(authenticationType);
                string secretKey = secret.GetSecretKey();

                if (multiFactorAuthorizationRequired)
                {
                    result.LoginResultValue = Enumerations.LoginResultValue.TwoFactorAuthorizationRequired;
                    result.Token = jwtManager.GenerateToken(user.UserName, secretKey, false);
                    result.IsLockedOut = false;
                    result.LockoutMinutes = 0;
                    result.Factors = GetFactorsForUser(user);
                    result.RefreshToken = null;
                }
                else
                {
                    result.LoginResultValue = Enumerations.LoginResultValue.Authorized;
                    PermissionsBuilder builder = new PermissionsBuilder(new Permission());
                    result.Token = jwtManager.GenerateToken(user.UserName, secretKey, true, builder.Get(user));
                    //The user was validated, and they are not using MFA.
                    result.IsLockedOut = false;
                    result.LockoutMinutes = 0;
                    result.Factors = null;
                    RefreshToken refreshToken = new RefreshToken();
                    result.RefreshToken = refreshToken.GenerateRefreshToken();

                    refreshToken.SaveUserRefreshToken(new UserRefreshToken
                    {
                        UserId = user.UserId,
                        RefreshToken = result.RefreshToken,
                        RefreshTokenExpiration = DateTime.Now.AddDays(7)
                    });
                }
                //Since the password was validated, they still have the maximum number of attempts remaining.
                //This value is not really needed because the password was correct, but passing back for completeness.
                result.RemainingPasswordAttempts = user.Company.CompanyPasswordPolicy.MaxAttempts;
            }
            else
            {
                InvalidUsernamePasswordResult invalidUsernamePasswordResult = new InvalidUsernamePasswordResult();
                invalidUsernamePasswordResult.Build(userName, result);
            }

            return result;
        }

        /// <summary>
        /// Get list of MFA factors for user
        /// </summary>
        /// <param name="user"></param>
        /// <returns>List of FactorModels.</returns>
        public List<FactorModel> GetFactorsForUser(Users user)
        {
            List<FactorModel> factors = new List<FactorModel>();
            try
            {
                string oktaUrl = GetOktaUrl(user);
                Okta.ApigeeAuthToken = GetApigeeAuthToken(user);

                Tuple<HttpStatusCode, string> oktaUser = Okta.LookupOktaUserByEmail(user.UserName, oktaUrl);

                if (oktaUser.Item1 == HttpStatusCode.Unauthorized)
                {
                    Logger.Publish(Log.LogLevel.Informational, $"Unauthorized looking up okta user {user.UserName}");
                    return factors;
                }

                List<OktaFactorModel> oktaFactorModels = Okta.GetFactorsForUser(oktaUser.Item2, oktaUrl).Item2;
                factors = BuildFactorModels(oktaFactorModels);
                
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return factors;
        }

        private List<FactorModel> BuildFactorModels(List<OktaFactorModel> oktaFactorModels)
        {
            List<FactorModel> factors = new List<FactorModel>();
            foreach (OktaFactorModel oktaFactorModel in oktaFactorModels)
            {
                FactorModel factorModel = new FactorModel
                {
                    Type = oktaFactorModel.factorType
                };

                if (oktaFactorModel.factorType == _oktaSmsFactorName)
                {
                    //okta returns in the format of +12485551212
                    factorModel.Value = oktaFactorModel.profile?.phonenumber.Replace("+", "");
                }
                else
                {
                    factorModel.Value = oktaFactorModel.profile.email;
                }
                factors.Add(factorModel);
            }
            return factors;
        }

        private string GetApigeeAuthToken(Users user)
        {
            string apigeeUrl = GetApigeeUrl(user);
            Apigee apigee = new Apigee(ConfigurationManager.AppSettings["apigeeId"], Database.GetMyNextepConnectionSring(), apigeeUrl);
            return apigee.CallApigeeApi();
        }

        /// <summary>
        /// Validate the 2FA provided based on the user.
        /// </summary>
        /// <param name="token">The JWT on the request.</param>
        /// <param name="mfaSecret">The MFA secret provided to the user.</param>
        /// <param name="factorType">The type of the factor the MFA secret was sent to.</param>
        /// <returns></returns>
        public MultiFactorAuthorizationResult ValidateMultiFactorAuthorization(string token, string mfaSecret, string factorType)
        {
            MultiFactorAuthorizationResult result = new MultiFactorAuthorizationResult();

            Users user = new Users(GetUserFromClaim(token));

            switch (user.PasswordPolicy.PasswordProvider.Authentication)
            {
                case AuthenticationType.FormsPlusDuo:
                    result = new MultiFactorAuthorizationResult { Authorized = false, Token = null, Error = "FormsPlusDuo 2FA is not supported." };
                    break;
                case AuthenticationType.ActiveDirectoryAndOkta:
                case AuthenticationType.FormsAndOkta:
                    result = ValidateOkta(user, mfaSecret, factorType);
                    break;
                default:
                    result = new MultiFactorAuthorizationResult { Authorized = false, Token = null, Error = "Unsupported 2FA type for user." };
                    break;
            }

            return result;
        }

        /// <summary>
        /// Trigger Okta to send MFA code to selected factorId.
        /// </summary>
        /// <param name="token">The JWT used to request challenge.</param>
        /// <param name="factorType">The okta factor type to use to send the challenge.</param>
        public HttpStatusCode RequestMultiFactorChallenge(string token, string factorType)
        {
            try
            {
                string userName = GetUserFromClaim(token);
                Users user = new Users(userName);
                string oktaUrl = GetOktaUrl(user);
                Okta.ApigeeAuthToken = GetApigeeAuthToken(user);

                Tuple<HttpStatusCode, string> oktaUser = Okta.LookupOktaUserByEmail(userName, oktaUrl);
                if (oktaUser.Item1 == HttpStatusCode.Unauthorized)
                {
                    Logger.Publish(Log.LogLevel.Informational, $"Unauthorized status when looking up okta user {user.UserName} by email. Okta error: {oktaUser.Item2}");
                    return HttpStatusCode.Unauthorized;
                }

                List<OktaFactorModel> oktaFactorModels = Okta.GetFactorsForUser(oktaUser.Item2, oktaUrl).Item2;
                OktaFactorModel factorToUse = oktaFactorModels.Where(x => x.factorType == factorType).FirstOrDefault();
                if (factorToUse != null)
                {
                    Tuple<HttpStatusCode, string> oktaResponse = Okta.RequestFactorChallenge(oktaUser.Item2, factorToUse.id, oktaUrl);
                    return oktaResponse.Item1;
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, $"Could not locate requested factorType for userName {userName}");
                    return HttpStatusCode.BadRequest;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return HttpStatusCode.InternalServerError;
            }
        }

        private MultiFactorAuthorizationResult ValidateOkta(Users user, string mfaSecret, string factorType)
        {
            string userName = user.UserName;
            MultiFactorAuthorizationResult result = new MultiFactorAuthorizationResult();

            string oktaUrl = GetOktaUrl(user);
            Okta.ApigeeAuthToken = GetApigeeAuthToken(user);

            Tuple<HttpStatusCode, string> oktaUser = Okta.LookupOktaUserByEmail(userName, oktaUrl);
            if (oktaUser.Item1 != HttpStatusCode.OK)
            {
                result.Authorized = false;
                result.Token = string.Empty;
                result.Error = oktaUser.Item2;
                result.IsLockedOut = IsLockedOut(oktaUser.Item2);
                result.RefreshToken = string.Empty;
                return result;
            }

            Tuple<HttpStatusCode, List<OktaFactorModel>> factorResponse = Okta.GetFactorsForUser(oktaUser.Item2, oktaUrl);
            if (factorResponse.Item1 != HttpStatusCode.OK)
            {
                result.Authorized = false;
                result.Token = string.Empty;
                result.Error = $"Error getting factors for user {userName}";
                result.IsLockedOut = IsLockedOut(oktaUser.Item2);
                result.RefreshToken = string.Empty;
                return result;
            }

            string factorId;
            OktaFactorModel factor = factorResponse.Item2.Where(x => x.factorType == factorType).FirstOrDefault();
            if (factor == null)
            {
                result.Authorized = false;
                result.Token = string.Empty;
                result.Error = $"Factor type provided does not exist for user: {userName}";
                result.IsLockedOut = IsLockedOut(oktaUser.Item2);
                result.RefreshToken = string.Empty;
                return result;
            }

            factorId = factor.id;
            Tuple<HttpStatusCode, string> verifyChallengeResponse = Okta.VerifyFactorChallenge(oktaUser.Item2, mfaSecret, factorId, oktaUrl);
            if (verifyChallengeResponse.Item1 == HttpStatusCode.OK)
            {
                result.Authorized = true;
                PermissionsBuilder builder = new PermissionsBuilder(new Permission());
                JwtSecret secret = new JwtSecret();
                JwtManager jwtManager = new JwtManager();
                result.Token = jwtManager.GenerateToken(user.UserName, secret.GetSecretKey(), true, builder.Get(user));
                result.IsLockedOut = false;

                RefreshToken refreshToken = new RefreshToken();
                result.RefreshToken = refreshToken.GenerateRefreshToken();

                refreshToken.SaveUserRefreshToken(new UserRefreshToken
                {
                    UserId = user.UserId,
                    RefreshToken = result.RefreshToken,
                    RefreshTokenExpiration = DateTime.Now.AddDays(7)
                });
            }
            else if (verifyChallengeResponse.Item1 == HttpStatusCode.Forbidden)
            {
                result.Authorized = false;
                result.Token = string.Empty;
                result.Error = verifyChallengeResponse.Item2;
                //Typically, once okta is locked out the error will be returned when looking up the okta user previously
                //in this function. However, also setting here for consistency's sake.
                result.IsLockedOut = IsLockedOut(verifyChallengeResponse.Item2);
                result.RefreshToken = string.Empty;
            }
            else if (verifyChallengeResponse.Item1 == HttpStatusCode.NotFound)
            {
                result.Authorized = false;
                result.Token = string.Empty;
                result.Error = "Unable to locate user in Okta.";
                result.IsLockedOut = false;
                result.RefreshToken = string.Empty;
            }

            return result;
        }

        private bool IsLockedOut(string oktaResult)
        {
            return oktaResult.Contains(_oktaLockedOut);
        }

        private string GetUserFromClaim(string token)
        {
            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
            JwtSecurityToken securityToken = handler.ReadJwtToken(token);

            return securityToken.Claims.First(claim => claim.Type == ClaimTypes.UserData).Value;
        }

        private bool MultiFactorAuthorizationRequired(AuthenticationType authenticationType)
        {
            switch (authenticationType)
            {
                case AuthenticationType.FormsPlusDuo:
                case AuthenticationType.ActiveDirectoryAndOkta:
                case AuthenticationType.FormsAndOkta:
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Retrieve okta url from user's password provider.
        /// </summary>
        /// <param name="user"></param>
        /// <returns>OktaUrl string</returns>
        private string GetOktaUrl(Users user)
        {
            AuthenticationType authenticationType = user.PasswordPolicy.PasswordProvider.Authentication;
            string oktaUrl = string.Empty;

            if (authenticationType == AuthenticationType.ActiveDirectoryAndOkta)
            {
                oktaUrl = ((Common.Provider.PasswordProviders.ActiveDirectoryAndOkta)user.PasswordPolicy.PasswordProvider).OktaUrl;
            }
            else if (authenticationType == AuthenticationType.FormsAndOkta)
            {
                oktaUrl = ((Common.Provider.PasswordProviders.FormsAndOkta)user.PasswordPolicy.PasswordProvider).OktaUrl;
            }

            if (oktaUrl.Length == 0)
            {
                Logger.Publish(Log.LogLevel.Informational,
                    $"OktaUrl value is not defined for user {user.UserName} and authentication type {authenticationType}");
            }

            return oktaUrl;
        }

        /// <summary>
        /// Get Apigee url from user's password provider.
        /// </summary>
        /// <param name="user"></param>
        /// <returns>ApigeeUrl string</returns>
        private string GetApigeeUrl(Users user)
        {
            AuthenticationType authenticationType = user.PasswordPolicy.PasswordProvider.Authentication;
            string apigeeUrl = string.Empty;
            if (authenticationType == AuthenticationType.ActiveDirectoryAndOkta)
            {
                apigeeUrl = ((Common.Provider.PasswordProviders.ActiveDirectoryAndOkta)user.PasswordPolicy.PasswordProvider).ApigeeUrl;
            }
            else if (authenticationType == AuthenticationType.FormsAndOkta)
            {
                apigeeUrl = ((Common.Provider.PasswordProviders.FormsAndOkta)user.PasswordPolicy.PasswordProvider).ApigeeUrl;
            }

            if (apigeeUrl.Length == 0)
            {
                Logger.Publish(Log.LogLevel.Informational,
                    $"ApigeeUrl value is not defined for user {user.UserName} and authentication type {authenticationType}");
            }

            return apigeeUrl;
        }
    }
}