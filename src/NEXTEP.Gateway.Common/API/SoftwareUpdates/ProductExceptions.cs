using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class ProductException
    {
        public ProductExceptionType ExceptionType { get; set; }
        public string Message { get; set; }
    }
}
