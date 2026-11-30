using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class ReleaseAction
    {
        public int ReleaseActionId { get; set; }
        public string Action { get; set; }
        public string ActionDate { get; set; }
        public string ActionReason { get; set; }
        public string UserName { get; set; }
    }
}
