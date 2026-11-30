namespace NEXTEP.Gateway.API.Models.Token
{
    /// <summary>
    /// The Token response
    /// </summary>
    public class MultiFactorAuthenticationTokenResponse
    {
        /// <summary>
        /// The access token to be used for calling API commands
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        /// If User is locked out, true. Otherwise, false.
        /// </summary>
        public bool IsLockedOut { get; set; }
        /// <summary>
        /// Used to report errors during multifactor authentication.
        /// </summary>
        public string Error { get; set; }
        /// <summary>
        /// Refresh token to avoid user having to login after JWT expires.
        /// </summary>
        public string RefreshToken { get; set; }
    }
}