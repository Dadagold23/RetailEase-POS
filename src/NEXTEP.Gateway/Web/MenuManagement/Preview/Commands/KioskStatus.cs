using System.Xml;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class KioskStatus : XmlRequestCommand
    {
        public KioskStatus(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "KIOSKSTATUS"; }
        }

        protected override string Parse()
        {
            return SetServiceMode();
        }

        private string SetServiceMode()
        {
            // resultXml = "<SETSERVICEMODE pcid = \"BONAPPKIOSK\" setstatus = \"Idle\" setvolume = \"10\" >< HEALTH status = \"Good\" message = \"All Systems OK\" unloggedorders = \"0\"></ SETSERVICEMODE >";

            if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.KioskUX)
            {
                // Make up some XML. This test data should be good.
                XElement setservicemodeElement = new XElement("SETSERVICEMODE");
                setservicemodeElement.SetAttributeValue("pcid", "demo");
                setservicemodeElement.SetAttributeValue("setstatus", "Idle");
                setservicemodeElement.SetAttributeValue("setvolume", "10");

                XElement healthElement = new XElement("HEALTH");
                healthElement.SetAttributeValue("status", "Good");
                healthElement.SetAttributeValue("message", "All Systems OK");
                healthElement.SetAttributeValue("unloggedorders", "0");

                setservicemodeElement.Add(healthElement);

                string result = setservicemodeElement.ToString();
                return result;
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
