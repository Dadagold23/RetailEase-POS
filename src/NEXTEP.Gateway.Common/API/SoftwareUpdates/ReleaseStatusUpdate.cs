using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class ReleaseStatusUpdate
    {
        public int ReleaseId { get; set; }
        public ReleaseStatus Status { get; set; }
        public string Reason { get; set; }
        public string UserEmail { get; set; }
    }
}
