using NEXTEP.Gateway.API.Enumerations;
using NEXTEP.Gateway.API.Models.FactorModels;
using System.Collections.Generic;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Process result of a login using myNextep username and password.
    /// </summary>
    public class LoginResult
    {
        /// <summary>
        /// Was the login authorized, unauthorized, or is MFA required?
        /// </summary>
        public LoginResultValue LoginResultValue { get; set; }
        /// <summary>
        /// The JWT
        /// </summary>
        public string Token { get; set; }
        /// <summary>
        /// The list of MFA factors for this user (can be empty)
        /// </summary>
        public List<FactorModel> Factors { get; set; }
        /// <summary>
        /// Is the user locked out in myNextep?
        /// </summary>
        public bool? IsLockedOut { get; set; }
        /// <summary>
        /// Number of minutes locked out, reported by myNextep
        /// </summary>
        public int? LockoutMinutes { get; set; }
        /// <summary>
        /// How many remaining attempts before the user is locked out.
        /// Marked as nullable in the situation where the username is not
        /// found in the system.
        /// </summary>
        public int? RemainingPasswordAttempts { get; set; }
        /// <summary>
        /// JWT refresh token
        /// </summary>
        public string RefreshToken { get; set; }
    }
}