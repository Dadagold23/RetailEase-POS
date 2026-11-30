using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class AddTender : XmlRequestCommand
    {
        public AddTender(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "ADDTENDER"; }
        }

        protected override string Parse()
        {
            string pcid = _xml.DocumentElement.GetAttribute("pcid");
            string type = _xml.DocumentElement.GetAttribute("type");
            string result = "";
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            settings.ConformanceLevel = ConformanceLevel.Fragment;
            settings.CloseOutput = false;
            using (System.IO.StringWriter stringWriter = new System.IO.StringWriter())
            {
                using (XmlWriter writer = XmlWriter.Create(stringWriter, settings))
                {
                    writer.WriteStartElement("TENDERADDED");
                    writer.WriteAttributeString("pcid", pcid);

                        writer.WriteAttributeString("paymentstatus", "Success");
                        writer.WriteAttributeString("ispartialauth", "false");
                        writer.WriteAttributeString("partialauthamount", "0.00");
                        writer.WriteAttributeString("promptforoffline", "false");
                    writer.WriteEndElement();
                }

                result = stringWriter.ToString();
            }

            return result;
        }
    }
}
