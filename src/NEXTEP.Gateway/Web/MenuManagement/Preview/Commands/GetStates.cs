using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class GetStates : XmlRequestCommand
    {
        public GetStates(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "GETSTATES"; }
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
                        writer.WriteAttributeString("success", "true");

                        writer.WriteStartElement("STATE");
                        writer.WriteAttributeString("state", "MI");
                        writer.WriteAttributeString("name", "Michigan");
                        writer.WriteEndElement();

                        writer.WriteStartElement("AUTHENTICATION");
                        writer.WriteAttributeString("oopasswordstrength", "Weak");
                        writer.WriteAttributeString("oopasswordminlength", "6");
                        writer.WriteAttributeString("oopasswordmaxlength", "32");
                        writer.WriteEndElement();

                        writer.WriteStartElement("SSO");
                        writer.WriteAttributeString("enabled", "false");
                        writer.WriteEndElement();

                        writer.WriteStartElement("DISPLAYADDRESS");
                        writer.WriteAttributeString("enabled", "false");
                        writer.WriteEndElement();

                        writer.WriteStartElement("DISPLAYCREATEACCOUNT");
                        writer.WriteAttributeString("enabled", "false");
                        writer.WriteEndElement();

                        writer.WriteStartElement("PRIVACYPOLICY");
                        writer.WriteAttributeString("policyfootermessage", " | NEXTEP Dev Online Ordering Powered By NEXTEP");
                        writer.WriteEndElement();

                        writer.WriteStartElement("FRONTENDFRAMEWORKVERSION");
                        writer.WriteAttributeString("frontendframeworkversion", Utility.FrontEndFrameworkVersion());
                        writer.WriteEndElement();

                        writer.WriteEndElement();

                    }
                    result = stringWriter.ToString();
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, string.Format("GetStates Exception - {0} ", ex));
                return null;
            }
        }
    }
}