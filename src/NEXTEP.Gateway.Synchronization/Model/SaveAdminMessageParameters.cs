namespace NEXTEP.Gateway.Synchronization.Model
{
    /// <summary>
    /// Input to SaveAdminMessage builder.
    /// </summary>
    public class SaveAdminMessageParameters
    {
        /// <summary>
        /// Items in the message.
        /// </summary>
        public string Items { get; set; }
        /// <summary>
        /// Menu boards in the message.
        /// </summary>
        public string MenuBoards { get; set; }
        /// <summary>
        /// Menus in the message.
        /// </summary>
        public string Menus { get; set; }
        /// <summary>
        /// EOSMenus in the message.
        /// </summary>
        public string EosMenus { get; set; }
        /// <summary>
        /// ItemClasses in the message.
        /// </summary>
        public string ItemClasses { get; set; }
        /// <summary>
        /// LocationIdentifier in the message.
        /// </summary>
        public string LocationIdentifier { get; set; }
        /// <summary>
        /// LocationMenuId in the message.
        /// </summary>
        public string LocationMenuId { get; set; }
        /// <summary>
        /// Source in the message.
        /// </summary>
        public string Source { get; set; }
        /// <summary>
        /// SourceText in the message.
        /// </summary>
        public string SourceText { get; set; }
    }
}