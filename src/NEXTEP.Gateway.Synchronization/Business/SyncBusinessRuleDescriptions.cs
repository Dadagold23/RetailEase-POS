namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Error messages for synchronization business rule checks.
    /// </summary>
    public struct SyncBusinessRuleDescriptions
    {
        /// <summary>
        /// Error message when company id was not supplied or is not a valid Guid.
        /// </summary>
        public const string InvalidCompanyId = "Invalid company id.";
        /// <summary>
        /// Error message when location id was not supplied or is not a valid Guid.
        /// </summary>
        public const string InvalidLocationId = "Invalid location id.";
        /// <summary>
        /// Error message when user id is not a guid.
        /// </summary>
        public const string InvalidUserId = "Invalid user id.";
        /// <summary>
        /// Error message when synchronization source is not supplied.
        /// </summary>
        public const string InvalidSyncSource = "Invalid synchronization source.";
    }
}