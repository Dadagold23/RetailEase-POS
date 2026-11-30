using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class Release
    {
        public int ReleaseId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Version { get; set; }
        public ReleaseStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public int PreReleaseThreadId { get; set; }
        public List<ReleaseThread> ReleaseThreads { get; set; }
        public string LastChangeUserEmail { get; set; }
    }
}
