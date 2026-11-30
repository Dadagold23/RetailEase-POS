namespace NEXTEP.Gateway.API.Enumerations
{
    /// <summary>
    /// Enumeration containing result of Login.
    /// </summary>
    public enum LoginResultValue
    {
        /// <summary>
        /// The user is authorized. 
        /// </summary>
        Authorized,
        /// <summary>
        /// The provided user name and password were valid, but 2FA is required.
        /// </summary>
        TwoFactorAuthorizationRequired,
        /// <summary>
        /// The provided user name and password were not valid.
        /// </summary>
        InvalidUserNamePassword
    }
}