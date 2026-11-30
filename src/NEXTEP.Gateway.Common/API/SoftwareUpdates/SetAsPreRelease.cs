using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class SetAsPreRelease
    {
        public int ThreadId { get; set; }
        public bool PreReleaseThread { get; set; }
        public string LastChangeUserEmail { get; set; }
    }
}
