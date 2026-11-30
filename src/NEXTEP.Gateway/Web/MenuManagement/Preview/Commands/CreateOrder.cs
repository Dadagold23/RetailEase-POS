using System.Xml;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class CreateOrder : XmlRequestCommand
    {
        public CreateOrder(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "CREATEORDER"; }
        }

        private XDocument GetItemsXml()
        {
            return XDocument.Parse(Utility.GetItemXml());
        }

        private XDocument GetSystemXml()
        {
            return XDocument.Parse(Utility.GetSystemXml(Utility.CurrentPreviewTypes.KioskUX));
        }

        private XDocument GetPaymentProfileXml()
        {
            return XDocument.Parse(Utility.GetPaymentProfile());
        }

        protected override string Parse()
        {
            Utility.CurrentOrder = null;

            XElement responseElement = new XElement("CREATEORDERRESPONSE");
            string result = responseElement.ToString();
            return result;
        }

    }
}
