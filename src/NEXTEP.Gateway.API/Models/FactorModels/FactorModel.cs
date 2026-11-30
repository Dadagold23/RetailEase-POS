namespace NEXTEP.Gateway.API.Models.FactorModels
{
    /// <summary>
    /// MFA Factor - type and value
    /// </summary>
    public class FactorModel
    {
        /// <summary>
        /// Can be either sms or email
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// Will either be email address or sms number
        /// </summary>
        public string Value { get; set; }
    }
}