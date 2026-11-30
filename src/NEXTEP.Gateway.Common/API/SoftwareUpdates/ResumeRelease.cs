using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class ResumeRelease
    {
        public int ReleaseId { get; set; }
        public DateTime ResumeDate { get; set; }
        public string LastChangeUserEmail { get; set; }
    }
}
