using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    public class CommandResult
    {
        public string Result = string.Empty;
        public bool Success;
        public int ErrorCode;
        public string ExceptionMessage;
        public object ResponseObject;
    }
}
