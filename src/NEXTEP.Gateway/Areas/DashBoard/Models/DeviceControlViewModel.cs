using System.Collections.Generic;
using System.Web.Mvc;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class DeviceControlViewModel
    {
        public const string ACTION_NOTES = "notes"; // notes at the device level
        public const string ACTION_LOCATION_NOTES = "locationnotes"; // notes at the location level
        public const string ACTION_RESTART = "restart";
        public const string ACTION_LOCATION = "location";
        public string GetTitle()
        {
            string result = "";
            if (Action == ACTION_LOCATION_NOTES)
            {
                result = Location;
            }
            else if (Action == ACTION_LOCATION)
            {
                result = "Force Software Update";
            } else
            {
                result = "Device";
            }
            return result;
        }
        public IEnumerable<SelectListItem> DevicesSelectList { get; set; }
        public string Device { get; set; }
        public string Location { get; set; }
        public string StatusType { get; set; }
        public string DeviceStatusColor { get; set; }
        public string Action { get; set; }
        public string IframeUrl { get; set; }



        public string LicenseKey { get; set; }
        public RestartTypes RestartType { get; set; }
        public enum RestartTypes
        {
            InitialRestartType,
            UserInterfaceOnly,
            ClientAndUserInterface,
            Device,
            PrintQueue
        }
        public IEnumerable<string> Reasons { get; set; }
        public IEnumerable<string> Devices { get; set; }
        public bool StartRemote { get; set; }
        public bool ResetLicenseKey { get; set; }
    }
}