using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class ReleaseOverview : Release
    {
        public int LastDeploymentThreadId { get; set; }
        public string LastDeploymentThreadName { get; set; }
        public DateTime LastDeploymentDate { get; set; }
        public int NextDeploymentThreadId { get; set; }
        public string NextDeploymentThreadName { get; set; }
        public DateTime NextDeploymentDate { get; set; }
    }
}
