using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    public class SpecialsInquiry : BaseCommand
    {
        public override void Parse()
        {
            try
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "In SpecialsInquiry.Parse");
                string cardHash = base.CommandXml.DocumentElement.GetAttribute("cardhash");
                Log.Logger.Publish(Log.LogLevel.Informational, "card hash: " + cardHash);

                int couponValue = API.OrderManagement.GetSpecialOrdersCount(base.Company.CompanyId, cardHash);
                
                ResultsWriter.WriteStartElement("SPECIALSINQUIRY");
                ResultsWriter.WriteAttributeString("ordercount", couponValue.ToString());
                ResultsWriter.WriteEndElement();
                
            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }
        }
    }
}
