using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.Repository.DataTransferObjects
{
    public class DeviceControlDto
    {
        public IEnumerable<string> Reasons { get; set; }
        public IEnumerable<string> Devices { get; set; }
        public string LicenseKey { get; set; }
    }
}