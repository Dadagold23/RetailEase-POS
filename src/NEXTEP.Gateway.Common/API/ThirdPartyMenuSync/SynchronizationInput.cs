namespace NEXTEP.Gateway.Common.API.ThirdPartyMenuSync
{
    /// <summary>
    /// Input to synchronization POST.
    /// </summary>
    public class SynchronizationInput
    {
        /// <summary>
        /// Company Id being synchronized.
        /// </summary>
        public string CompanyId { get; set; }
        /// <summary>
        /// Location Id being synchronized.
        /// </summary>
        public string LocationId { get; set; }
        /// <summary>
        /// User Id of the person running the synchronization. Optional.
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// Source of the synchronization. Run Now, Scheduled, etc. Maps to SynchronizationSource.
        /// </summary>
        public string Source { get; set; }
        /// <summary>
        /// Optional data that can be passed to the synchronization.
        /// </summary>
        public string OptionalData { get; set; }
    }
}