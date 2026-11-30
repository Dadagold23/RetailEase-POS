using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class WriteLocationUsers : BaseCommand 
    {
        public override void Parse()
        {
            Common.API.SystemManagement.WriteUsers(CompanyIdentifier, LocationIdentifier, CommandXml.DocumentElement.FirstChild.OuterXml);
        }
    }
}
