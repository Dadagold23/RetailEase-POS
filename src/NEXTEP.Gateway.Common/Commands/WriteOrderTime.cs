using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class WriteOrderTime : BaseCommand
    {
        public override void Parse()
        {
            //first child of the command hold the order time xml
            NEXTEP.Gateway.Common.API.OrderManagement.WriteOrderTime(CompanyIdentifier, LocationIdentifier, CommandXml.DocumentElement.FirstChild.OuterXml);
        }
    }
}
