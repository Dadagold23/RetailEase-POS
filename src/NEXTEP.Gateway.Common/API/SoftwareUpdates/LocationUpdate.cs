using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class LocationUpdate
    {
        public int LocationUpdateId { get; set; }
        public string LocationId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public int ThreadId { get; set; }
        public string ThreadName { get; set; }
        public string LastChangeUserEmail { get; set; }
        public DateTime LastchangeDate { get; set; }
    }
}
