using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Provider;
using System;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class to build invalid username and password result.
    /// </summary>
    public class InvalidUsernamePasswordResult
    {
        /// <summary>
        /// Populate result with values for invalid result.
        /// </summary>
        /// <param name="userName">Username attempting to login.</param>
        /// <param name="result">LoginResult to update.</param>
        public void Build(string userName, LoginResult result)
        {
            try
            {
                UserPasswordDetails details = NextepMembershipProvider.GetPasswordDetails(userName, false);
                Users user = new Users(userName);

                result.LoginResultValue = Enumerations.LoginResultValue.InvalidUserNamePassword;
                result.Token = null;
                result.Factors = null;
                result.RemainingPasswordAttempts = RemainingPasswordAttempts(user.Company.CompanyPasswordPolicy.MaxAttempts, details.FailedPasswordAttemptCount);
                result.IsLockedOut = user.IsLockedOut;
                result.LockoutMinutes = details.LockOutMinutes;
            }
            catch (Exception ex)
            {
                //We may error either because of an unexpected error, or if the username itself is invalid.
                Logger.Publish(ex);
                result.LoginResultValue = Enumerations.LoginResultValue.InvalidUserNamePassword;
                result.Token = null;
                result.Factors = null;
                result.RemainingPasswordAttempts = null;
                result.LockoutMinutes = null;
            }
        }

        private int RemainingPasswordAttempts(int allowedPasswordAttempts, int failedPasswordAttemptCount)
        {
            int remainingPasswordAttempts = allowedPasswordAttempts - failedPasswordAttemptCount;
            //In case they have continued to try after maximum attempts, return 0.
            if (remainingPasswordAttempts < 0)
            {
                remainingPasswordAttempts = 0;
            }
            return remainingPasswordAttempts;
        }
    }
}