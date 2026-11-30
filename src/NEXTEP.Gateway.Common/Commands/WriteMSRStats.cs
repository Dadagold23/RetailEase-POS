using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class WriteMSRStats : BaseCommand 
    {
        public override void Parse()
        {
            //msr stats xml is the first (and only) child of the command
            NEXTEP.Gateway.Common.API.LocationMSRStats.WriteFromXml(CompanyIdentifier, LocationIdentifier,CommandXml.DocumentElement.FirstChild.OuterXml);
        }
    }
}
