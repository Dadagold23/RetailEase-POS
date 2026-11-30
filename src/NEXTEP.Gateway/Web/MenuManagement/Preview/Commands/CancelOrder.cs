using NEXTEP.Common.Ordering;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class CancelOrder : XmlRequestCommand
    {
        public CancelOrder(XmlDocument xml) : base(xml)
        {
        }

        public override string Name
        {
            get
            {
                return "CANCELORDER";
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
                order.RemoveItemsAndSubtotal();
                writer.WriteStartElement("RESPONSE");
                writer.WriteAttributeString("success", "true");
                writer.WriteEndElement();
            }
            else
            {
                writer.WriteStartElement("CANCELORDERRESPONSE");
                writer.WriteEndElement();
            }

            writer.Close();

            string responseString = response.ToString();
            return responseString;
        }
    }
}