using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class WriteImpressions : BaseCommand
    {
        public override void Parse()
        {
            NEXTEP.Gateway.Common.API.Impression.WriteImpressions(CompanyIdentifier, LocationIdentifier, CommandXml.DocumentElement.FirstChild.OuterXml);
        }
    }
}
