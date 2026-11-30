using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class LocationTheme : XmlRequestCommand
    {
        public LocationTheme(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "LOCATIONTHEME"; }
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
                        writer.WriteAttributeString("themeid", Utility.SelectedLocation.Theme.ThemeName);
                        writer.WriteEndElement();

                    }
                    result = stringWriter.ToString();
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, string.Format("LocationTheme Exception - {0} ", ex));
                return null;
            }
        }
    }
}