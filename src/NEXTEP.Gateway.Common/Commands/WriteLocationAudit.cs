using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class WriteLocationAudit : BaseCommand 
    {

        public override void Parse()
        {
            bool success = NEXTEP.Gateway.Common.API.AdminTool.AddAuditsFromXml(CompanyIdentifier, CommandXml.DocumentElement.FirstChild.OuterXml);
            ResultString = success.ToString(); //just return a true/false string
        }
    }
}
