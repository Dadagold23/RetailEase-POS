using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class PauseRelease
    {
        public int ReleaseId { get; set; }
        public string Reason { get; set; }
        public string LastChangeUserEmail { get; set; }
    }
}
