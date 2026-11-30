using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Log;
using System.Xml;
using System.Text;
using System.IO;
using NEXTEP.Common.Ordering;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    /// <summary>
    /// Summary description for WriteToLog
    /// </summary>
    public class CalculateTotal : XmlRequestCommand
    {
        public CalculateTotal(XmlDocument xml)
            : base(xml)
        { }

        public override string Name
        {
            get
            {
                return "CALCULATETOTAL";
            }
        }


        protected override string Parse()
        {
            //send back an ORDERTOTAL faked message
            StringBuilder response = new StringBuilder();
            XmlTextWriter writer = new XmlTextWriter(new StringWriter(response));

            if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.MobileApp)
            {
                Order order = Utility.CurrentOrder;

                writer.WriteStartElement("RESPONSE");
                writer.WriteAttributeString("success", "true");

                writer.WriteStartElement("ORDERTOTAL");
                writer.WriteAttributeString("subtotal", order.SubTotal.ToString("0.00"));
                writer.WriteAttributeString("salestax", "0.00");
                writer.WriteAttributeString("salestax2", "0.00");
                writer.WriteAttributeString("salestax3", "0.00");
                writer.WriteAttributeString("salestax4", "0.00");
                writer.WriteAttributeString("amountdue", order.TotalAmountDue.ToString("0.00"));
                writer.WriteAttributeString("discount", "0.00");
                writer.WriteAttributeString("gratuity", "0.00");
                writer.WriteAttributeString("preptimeenabled", "false");
                writer.WriteAttributeString("preptime", "10");
                writer.WriteAttributeString("discountableamount", order.SubTotal.ToString("0.00"));
                writer.WriteAttributeString("deliveryfee", "0.00");
                writer.WriteAttributeString("notes", "");
                writer.WriteEndElement();

                writer.WriteEndElement();
            }
            else
            {
                writer.WriteStartElement("ORDERTOTAL");

                decimal salesTaxRate = 0m;
                if (!decimal.TryParse(_xml.DocumentElement.GetAttribute("salestaxrate"), out salesTaxRate))
                {
                    salesTaxRate = 0m;
                }

                decimal subTotal = decimal.Parse(_xml.DocumentElement.GetAttribute("subtotal"));

                decimal total = subTotal + (subTotal * salesTaxRate);

                writer.WriteAttributeString("subtotal", _xml.DocumentElement.GetAttribute("subtotal"));
                writer.WriteAttributeString("salestax", (subTotal * salesTaxRate).ToString("0.00"));
                writer.WriteAttributeString("salestax2", "0.00");
                writer.WriteAttributeString("salestax3", "0.00");
                writer.WriteAttributeString("salestax4", "0.00");
                writer.WriteAttributeString("amountdue", total.ToString("0.00"));
                writer.WriteAttributeString("discount", "0.00");
                writer.WriteAttributeString("gratuity", "0.00");
                writer.WriteAttributeString("preptimeenabled", "false");
                writer.WriteAttributeString("preptime", "10");
                writer.WriteAttributeString("discountableamount", _xml.DocumentElement.GetAttribute("subtotal"));
                writer.WriteAttributeString("deliveryfee", "0.00");
                writer.WriteAttributeString("notes", "");

                writer.WriteEndElement();
            }
            writer.Close();

            string responseString = response.ToString();
            return responseString;
        }
    }
}
