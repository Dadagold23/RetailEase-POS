using NEXTEP.Gateway.API.Models.FactorModels;
using NEXTEP.Gateway.API.Models.Users;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class to retrieve user information.
    /// </summary>
    public class UserInformation
    {
        /// <summary>
        /// Retrieve user account information.
        /// </summary>
        /// <returns>ControlPanelData object</returns>
        public UserDetail Get(Users user)
        {
            UserDetail userDetail = new UserDetail();

            try
            {
                userDetail.AddressLine1 = user.AddressLine1;
                userDetail.AddressLine2 = user.AddressLine2;
                userDetail.City = user.City;
                userDetail.State = user.State;
                userDetail.PostalCode = user.PostalCode;
                userDetail.Email = user.UserName;
                userDetail.FirstName = user.FirstName;
                userDetail.LastName = user.LastName;
                userDetail.Phone = user.Phone;

                AuthenticationType authenticationType = user.PasswordPolicy.PasswordProvider.Authentication;
                bool multiFactorAuthorizationRequired = MultiFactorAuthorizationRequired(authenticationType);

                if (multiFactorAuthorizationRequired)
                {
                    LoginManager loginManager = new LoginManager();
                    userDetail.FactorModels = loginManager.GetFactorsForUser(user);
                }
                else
                {
                    userDetail.FactorModels = new List<FactorModel>();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return userDetail;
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
    }
}