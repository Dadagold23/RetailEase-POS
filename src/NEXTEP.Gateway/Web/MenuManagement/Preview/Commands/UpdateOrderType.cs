using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class UpdateOrderType : XmlRequestCommand
    {
        public UpdateOrderType(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "UPDATEORDERTYPE"; }
        }

        protected override string Parse()
        {
            try
            {
                string result = "";
                Order order = Utility.CurrentOrder;
                order.OrderType = NEXTEP.Common.Enumerations.NEXTEPOrderType.TakeOut;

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

                        writer.WriteStartElement("ORDERTOTAL");
                        writer.WriteAttributeString("subtotal", order.SubTotal.ToString("##0.00"));
                        writer.WriteAttributeString("salestax", order.SalesTax.ToString("##0.00"));
                        writer.WriteAttributeString("salestax2", order.SalesTax2.ToString("##0.00"));
                        writer.WriteAttributeString("salestax3", order.SalesTax3.ToString("##0.00"));
                        writer.WriteAttributeString("salestax4", order.SalesTax4.ToString("##0.00"));
                        writer.WriteAttributeString("totalamountdue", order.TotalAmountDue.ToString("##0.00"));
                        writer.WriteAttributeString("deliveryfee", "0.00");
                        writer.WriteAttributeString("roundupcharity", order.RoundUpCharity.ToString("##0.00"));
                        writer.WriteEndElement();

                        writer.WriteEndElement();
                    }
                    result = stringWriter.ToString();
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, string.Format("UpdateOrderType Exception - {0} ", ex));
                return null;
            }
        }
    }
}