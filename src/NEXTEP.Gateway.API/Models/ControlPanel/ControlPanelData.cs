namespace NEXTEP.Gateway.API.Models.ControlPanel
{
    /// <summary>
    /// Class used to store control panel data.
    /// </summary>
    public class ControlPanelData
    {
        /// <summary>
        /// Name of the Device.
        /// </summary>
        public string Device { get; set; }
        /// <summary>
        /// Status of the Device.
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// Type of the device. Kiosk, POS, OMS, OSM, DMD, etc.
        /// </summary>
        public string StatusType { get; set; }
        /// <summary>
        /// Is the device currently enabled?
        /// </summary>
        public bool IsEnabled { get; set; }
        /// <summary>
        /// Color to display for the status
        /// </summary>
        public string StatusColor { get; set; }
    }
}