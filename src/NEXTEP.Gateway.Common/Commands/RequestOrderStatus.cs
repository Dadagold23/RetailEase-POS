using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;


namespace NEXTEP.Gateway.Common.Commands
{
    public class RequestOrderStatus : BaseCommand
    {
        public override void Parse()
        {
            try
            {
                //pull the order status from the db
                Guid orderID = Guid.Empty;
                if (Guid.TryParse(CommandXml.DocumentElement.GetAttribute("orderid"), out orderID))
                {
                    //on success write this:
                    //  <ORDERSTATUS orderid="2796D201-51E3-44CF-B35F-DA5CF195F26F" locationorderid="529" status="Open" />
                    API.OrderManagement om = new API.OrderManagement(this.Company.CompanyId, orderID.ToString());
                    this.ResultsWriter.WriteStartElement("ORDERSTATUS");
                    ResultsWriter.WriteAttributeString("orderid", om.OrderId);
                    ResultsWriter.WriteAttributeString("locationorderid", om.LocationOrderId);
                    ResultsWriter.WriteAttributeString("status", om.Status.ToString());
                    ResultsWriter.WriteEndElement();
                }
                else
                {
                    SetErrorResult(2, "Invalid orderid");
                }
            }
            catch (Exceptions.BusinessRuleException)
            {
                SetErrorResult(1, "Order not found");
            }
        }
    }
}
