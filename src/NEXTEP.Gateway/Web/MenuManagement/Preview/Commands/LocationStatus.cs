using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class LocationStatus : XmlRequestCommand
    {
        public LocationStatus(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "LOCATIONSTATUS"; }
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
                        writer.WriteAttributeString("status", "0");
                        writer.WriteAttributeString("statusmessage", "Location Active");

                        writer.WriteStartElement("LOCATION");
                        writer.WriteAttributeString("name", Utility.SelectedLocation.Name);
                        writer.WriteAttributeString("address1", "3331 W. Big Beaver Rd.");
                        writer.WriteAttributeString("address2", "Suite 111");
                        writer.WriteAttributeString("city", "Troy");
                        writer.WriteAttributeString("state", "MI");
                        writer.WriteAttributeString("zip", "48084");
                        writer.WriteAttributeString("phone", "(866) 654-8730");
                        writer.WriteAttributeString("fax", "");
                        writer.WriteAttributeString("isopen", "true");
                        writer.WriteAttributeString("futureorderdays", "0");
                        writer.WriteAttributeString("nexrewardslocaltypeid", "-1");
                        for (int x = 0; x < 7; x++)
                        {
                            writer.WriteRaw(@"<HOURS enabled=""true"" day=""" + x + @""" open=""0000"" close=""2359""/>");
                        }
                        writer.WriteEndElement();

                        writer.WriteEndElement();

                    }
                    result = stringWriter.ToString();
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, string.Format("LocationStatus Exception - {0} ", ex));
                return null;
            }
        }
    }
}