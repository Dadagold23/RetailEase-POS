using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class CopyRelease
    {
        public int PreviousReleaseId { get; set; }
        public string Version { get; set; }
        public DateTime StartDate { get; set; }
        public string LastChangeUserEmail { get; set; }
    }
}
