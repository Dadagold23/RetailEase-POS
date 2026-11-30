using NEXTEP.Gateway.API.Models.FactorModels;
using System.Collections.Generic;

namespace NEXTEP.Gateway.API.Models.Token
{
    /// <summary>
    /// The Token response
    /// </summary>
    public class TokenResponse
    {
        /// <summary>
        /// The access token to be used for calling API commands
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// If user logging in is enrolled in MFA, this list will contain their available factors.
        /// </summary>
        public List<FactorModel> MFAFactors { get; set; }
        /// <summary>
        /// If User is locked out, true. Otherwise, false.
        /// </summary>
        public bool? IsLockedOut { get; set; }
        /// <summary>
        /// If User is locked out, number of minutes they are locked out. 
        /// </summary>
        public int? LockoutMinutes { get; set; }
        /// <summary>
        /// How many more attempts are allowed for this user before the account is locked.
        /// </summary>
        public int? RemainingPasswordAttempts { get; set; }
        /// <summary>
        /// Refresh token for this user.
        /// </summary>
        public string RefreshToken { get; set; }
    }
}