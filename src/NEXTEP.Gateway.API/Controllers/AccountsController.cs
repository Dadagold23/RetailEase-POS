using NEXTEP.Gateway.API.Attributes;
using NEXTEP.Gateway.Common.API;
using System;
using System.Web;
using System.Web.Http;
using System.Web.Security;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Controller for Accounts 
    /// </summary>
    [RequireHttps]
    [Logging]
    public class AccountsController : ApiController
    {
        /// <summary>
        /// Resets password for account email provided
        /// </summary>
        /// <param name="accountEmail">User Account to which the password reset applies</param>
        /// <returns></returns>
        public IHttpActionResult PostPasswordReset(string accountEmail)
        {
            try
            {
                string responseText = string.Empty;

                // find appropriate user
                Common.API.Users user = new Common.API.Users(accountEmail);

                if (user != null)
                {
                    if (user.PasswordPolicy.PasswordProvider.AllowPasswordChange)
                    {
                        string firstName = user.FirstName;

                        // send password reset request
                        string password = (Membership.Provider as Common.Provider.NextepMembershipProvider).ResetPassword(user, null);
                        user.ChangePasswordOnNextLogin = true;
                        user.WriteToGlobalLog("MMA API Password Reset Requested");
                        user.Save();
                        
                        // Log user password reset request
                        Common.API.Users.LogUserResetPassword(user, HttpContext.Current, Common.API.Users.LoginSource.Mobile);

                        // email on completion
                        Common.Utilities.Email.EmailPassword(user.UserName, password);
                        responseText = "Password reset request has been submitted";
                    }
                    else
                    {
                        responseText = "Could not submit password reset request";
                    }

                    user.Dispose();
                }
                else
                {
                    responseText = $"No user account found with id {accountEmail}";
                }

                return Ok(responseText);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return BadRequest("An error has occurred");
            }
        }

    }
}