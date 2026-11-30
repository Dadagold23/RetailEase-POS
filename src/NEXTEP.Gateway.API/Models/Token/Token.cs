namespace NEXTEP.Gateway.API.Models.Token
{
    /// <summary>
    /// Return result containing JWT access token and refresh token.
    /// </summary>
    public class TokenModel
    {
        /// <summary>
        /// JWT access token.
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        /// Refresh token.
        /// </summary>
        public string RefreshToken { get; set; }
    }
}