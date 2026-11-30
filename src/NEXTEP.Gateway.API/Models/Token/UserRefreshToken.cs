using System;

namespace NEXTEP.Gateway.API.Models.Token
{
    /// <summary>
    /// Model containing user, refresh token, and refresh token expiration.
    /// </summary>
    public class UserRefreshToken
    {
        /// <summary>
        /// The user id of the refresh token record.
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// The refresh token for the user.
        /// </summary>
        public string RefreshToken { get; set; }      
        /// <summary>
        /// The expiration of the refresh token.
        /// </summary>
        public DateTime? RefreshTokenExpiration { get; set; }
    }
}