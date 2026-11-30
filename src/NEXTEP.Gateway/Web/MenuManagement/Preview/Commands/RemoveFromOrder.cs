using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class RemoveFromOrder : XmlRequestCommand
    {
        public RemoveFromOrder(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "REMOVEFROMORDERS"; }
        }

        protected override string Parse()
        {
            try
            {
                Order order = Utility.CurrentOrder;

                XmlNodeList posids = _xml.DocumentElement.SelectNodes("POSIDS");
                foreach (XmlNode posid in posids)
                {
                    order.RemoveFromOrder(((XmlElement)posid).GetAttribute("id"));
                }

                string result = "";
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                settings.ConformanceLevel = ConformanceLevel.Fragment;
                settings.CloseOutput = false;
                using (System.IO.StringWriter stringWriter = new System.IO.StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(stringWriter, settings))
                    {
                        writer.WriteStartElement("REMOVEFROMORDERRESPONSE");
                        order.Write(writer);

                    }
                    result = stringWriter.ToString();
                }


                return result;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, string.Format("AddToOrder Exception - {0} ", ex));
            }
            return "<REMOVEFROMORDERRESPONSE><ORDER subtotal = \"0.00\" remainingbalance = \"0\" childarray = \"true\" /></REMOVEFROMORDERRESPONSE>";
        }


    }
}
