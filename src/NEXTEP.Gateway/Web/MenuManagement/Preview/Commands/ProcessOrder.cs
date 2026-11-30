using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;
using System.Text;
using NEXTEP.Common.Ordering.Tenders;
using NEXTEP.Common.Transactions.Types;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class ProcessOrder : XmlRequestCommand
    {
        public ProcessOrder(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "PROCESSORDER"; }
        }

        protected override string Parse()
        {
            NEXTEP.Common.Ordering.Order order = Utility.CurrentOrder;
            bool success = true;
            string pcid = _xml.DocumentElement.GetAttribute("pcid");
            if (_xml.DocumentElement.SelectSingleNode("FINALTENDER/COUNTER") == null)
            {
                string nameOnCard = _xml.DocumentElement.SelectSingleNode("FINALTENDER/CREDITCARD").Attributes["NameOnCard"].Value.ToString();
                success = nameOnCard.Equals("John Success");
            }

            StringBuilder xmlData = new StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlWriter.Create(xmlData, settings);
            writer.WriteStartElement("ORDERPROCESSED");

            writer.WriteAttributeString("orderstatus", success ? "Success" : "Failure"); // send "Failure" if it is not to process order.
            writer.WriteAttributeString("orderid", order.OrderId.ToString("00000#"));
            writer.WriteAttributeString("ordernumber", order.OrderNumber.ToString("00000#"));
            writer.WriteAttributeString("delay", "0");
            writer.WriteAttributeString("paymentstatus", success ? PaymentStatus.Paid.ToString() : PaymentStatus.NoPayment.ToString()); //set to NotPaid if it is not to process order.
            writer.WriteAttributeString("childarray", "true");

            writer.WriteEndElement();
            writer.Close();

            return xmlData.ToString();
        }
    }
}