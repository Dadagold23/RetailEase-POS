using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class SetAsDefault
    {
        public int ThreadId { get; set; }
        public ProductType ProductTypeId { get; set; }
        public string LastChangeUserEmail { get; set; }
    }
}
