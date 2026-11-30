namespace NEXTEP.Gateway.Synchronization.Enumerations
{
    /// <summary>
    /// Enumeration to control Item Description Sync for Xenial
    /// </summary>
    public enum ItemDescriptionSync
    {
        /// <summary>
        /// Use formal name during sync
        /// </summary>
        FormalName = 1,
        /// <summary>
        /// use menu caption during sync
        /// </summary>
        MenuCaption = 2,
        /// <summary>
        /// use item description during sync
        /// </summary>
        ItemDescription = 3,
        /// <summary>
        /// use short description during sync
        /// </summary>
        ShortDescription = 4
    }
}