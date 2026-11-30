using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class ReleaseThread
    {
        public int ReleaseThreadId { get; set; }
        public int ThreadId { get; set; }
        public string ThreadName { get; set; }
        public int ReleaseId { get; set; }
        public ReleaseThreadStatus Status { get; set; }
        public int DeploymentOffset { get; set; }
        public string DeploymentDate { get; set; }
        public string Manifest { get; set; }        
        public string LastChangeUserEmail { get; set; }
        public DateTime LastChangeDate { get; set; }
    }
}
