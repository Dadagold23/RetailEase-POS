using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    public class RequestLocationLicense : BaseCommand
    {

        public override void Parse()
        {
            ResultsWriter.WriteStartElement("LOCATIONLICENSE");
            Location.WriteLicensingAttrbutes(ResultsWriter);
            ResultsWriter.WriteEndElement();
        }
    }
}
