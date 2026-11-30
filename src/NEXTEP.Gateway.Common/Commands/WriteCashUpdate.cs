using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class WriteCashUpdate : BaseCommand
    {
        public override void Parse()
        {
            NEXTEP.Gateway.Common.API.LocationCash.CASH_UPDATE_RETURN_CODE result = NEXTEP.Gateway.Common.API.LocationCash.CashUpdate(CompanyIdentifier, LocationIdentifier, CommandXml.DocumentElement.FirstChild.OuterXml);
            ResultString = result.ToString();
        }
    }
}
