namespace NEXTEP.Gateway.API.Models.ControlPanel
{
    /// <summary>
    /// Update device status
    /// </summary>
    public class DeviceStatusUpdate
    {
        /// <summary>
        /// Three character identifier of the company
        /// </summary>
        public string CompanyIdentifier { get; set; }
        /// <summary>
        /// Eight character identifier of the location
        /// </summary>
        public string LocationIdentifier { get; set; }
        /// <summary>
        /// Name of device
        /// </summary>
        public string Device { get; set; }
        /// <summary>
        /// Type of the device. Kiosk, EOS, DMD, etc.
        /// </summary>
        public string StatusType { get; set; }
        /// <summary>
        /// The State to change to
        /// </summary>
        public bool State { get; set; }
    }
}