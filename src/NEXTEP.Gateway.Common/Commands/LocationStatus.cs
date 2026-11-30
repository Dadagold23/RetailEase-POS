using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    public class LocationStatus : BaseCommand
    {
        public override void Parse()
        {
            //Log.Logger.Publish(Log.LogLevel.Informational, "LocationStatus.Parse - {0}/{1}", CompanyIdentifier, LocationIdentifier);
            //example xml:
            //<LOCATIONSTATUS><location><devices><device id="NEXTEP-JMM-ZOU"><status type="EOS" value="Unknown" preferred-status="Idle" /></device></devices><performance><system total="1" in-use="0" /><sales total-sales="$0.00" voids="$0.00" upsell="$0.00" transaction-count="0" void-count="0" units-sold="0" items-sold="0" avg-check="$0.00" avg-transaction-time="0" /></performance></location></LOCATIONSTATUS>

            try
            {
                string statusXml = CommandXml.DocumentElement.InnerXml;
                NEXTEP.Gateway.Common.API.LocationStatus.Write(CompanyIdentifier, LocationIdentifier, statusXml, true);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }
    }
}
