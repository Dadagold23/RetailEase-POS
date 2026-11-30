using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class CustomerTheme
    {
        public int CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public int CustomerThemeId { get; set; }
        public string Theme { get; set; }
        public int ThreadId { get; set; }
        public string ThreadName { get; set; }
    }
}
