using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class RequestLoyaltySettings : XmlRequestCommand
    {
        public RequestLoyaltySettings(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "REQUESTLOYALTYSETTINGS"; }
        }

        protected override string Parse()
        {
            try
            {
                string result = "";
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                settings.ConformanceLevel = ConformanceLevel.Fragment;
                settings.CloseOutput = false;
                using (System.IO.StringWriter stringWriter = new System.IO.StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(stringWriter, settings))
                    {
                        writer.WriteStartElement("RESPONSE");
                        writer.WriteAttributeString("success", "false");
                        writer.WriteEndElement();

                    }
                    result = stringWriter.ToString();
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, string.Format("RequestLoyaltySettings Exception - {0} ", ex));
                return null;
            }
        }
    }
}