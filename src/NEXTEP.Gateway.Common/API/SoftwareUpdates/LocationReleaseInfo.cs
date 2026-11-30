using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class LocationReleaseInfo
    {
        public string CurrentProductName { get; set; }
        public string CurrentVersion { get; set; }
        public DateTime CurrentDeploymentDate { get; set; }
        public ReleaseStatus CurrentReleaseStatus { get; set; }
        public ReleaseThreadStatus CurrentReleaseThreadStatus { get; set; }
        public string NextProductName { get; set; }
        public string NextVersion { get; set; }
        public DateTime NextDeploymentDate { get; set; }
        public ReleaseStatus NextReleaseStatus { get; set; }
        public ReleaseThreadStatus NextReleaseThreadStatus { get; set; }
        public bool LocationUpdateExists { get; set; }
    }
}
