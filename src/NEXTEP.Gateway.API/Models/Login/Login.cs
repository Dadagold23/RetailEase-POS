namespace NEXTEP.Gateway.API.Models.Login
{
    /// <summary>
    /// Login information
    /// </summary>
    public class Login
    {
        /// <summary>
        /// myNextep user to login with.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Password for myNextep user.
        /// </summary>
        public string Password { get; set; }
    }
}