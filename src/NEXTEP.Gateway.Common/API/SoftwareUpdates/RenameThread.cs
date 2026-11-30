using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class RenameThread
    {
        public int ThreadId { get; set; }
        public string NewName { get; set; }
        public string PreviousName { get; set; }
        public string LastChangeUserEmail { get; set; }
    }
}
