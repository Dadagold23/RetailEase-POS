using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class WriteLocationEvents : BaseCommand
    {
        public override void Parse()
        {
            //first child should be the events xml
            NEXTEP.Gateway.Common.API.LocationEvents.WriteFromXml(CompanyIdentifier, LocationIdentifier, CommandXml.DocumentElement.FirstChild.OuterXml);
        }
    }
}
