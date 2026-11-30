using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class AssignThread
    {
        public int ThreadId { get; set; }
        public int CustomerId { get; set; }
        public int CustomerThemeId { get; set; }
        public string LastChangeUserEmail { get; set; }
    }
}
