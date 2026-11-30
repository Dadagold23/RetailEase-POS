namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class to store result of multi factor authorization.
    /// </summary>
    public class MultiFactorAuthorizationResult
    {
        /// <summary>
        /// If authorized, return true otherwise false.
        /// </summary>
        public bool Authorized { get; set; }

        /// <summary>
        /// Token containing authorization result. Can be null.
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// Used to report errors on the multi factor authorization result.
        /// </summary>
        public string Error { get; set; }

        /// <summary>
        /// Is the user locked out?
        /// </summary>
        public bool IsLockedOut { get; set; }

        /// <summary>
        /// JWT refresh token
        /// </summary>
        public string RefreshToken { get; set; }
    }
}