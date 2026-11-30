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

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    /// <summary>
    /// Summary description for WriteToLog
    /// </summary>
    public class CompleteOrder : XmlRequestCommand
    {
        public CompleteOrder(XmlDocument xml)
            : base(xml)
        { }

        public override string Name
        {
            get
            {
                return "COMPLETEORDER";
            }
        }


        protected override string Parse()
        {
            //send back an ORDERTOTAL faked message
            StringBuilder response = new StringBuilder();
            XmlTextWriter writer = new XmlTextWriter(new StringWriter(response));

            writer.WriteStartElement("ORDERPROCESSED");

            writer.WriteAttributeString("orderstatus", "success");
            writer.WriteAttributeString("orderid", "123");
            writer.WriteAttributeString("ordernumber", "123");
            writer.WriteAttributeString("delay", "0");
            writer.WriteAttributeString("paymentstatus", "Paid");
            writer.WriteAttributeString("guestaccountid", "");
            writer.WriteAttributeString("email", "guest@nextepsystems.com");
          

            writer.WriteEndElement();
            /*
             * writer.WriteAttributeString("togo", OrderManager.Manager.CurrentOrder.IsToGo.ToString());
            writer.WriteAttributeString("subtotal", OrderManager.Manager.CurrentOrder.OrderTotal.ToString());
            writer.WriteAttributeString("istaxexempt", OrderManager.Manager.CurrentOrder.IsTaxExempt.ToString().ToLower());
            writer.WriteAttributeString("driverfee", OrderManager.Manager.CurrentOrder.DriverFee.ToString("0.00"));
            writer.WriteAttributeString("deliveryfee", OrderManager.Manager.CurrentOrder.DeliveryFee.ToString("0.00"));
            writer.WriteAttributeString("takeoutfee", OrderManager.Manager.CurrentOrder.TakeOutFee.ToString("0.00"));
            writer.WriteAttributeString("dineinfee", OrderManager.Manager.CurrentOrder.DineInFee.ToString("0.00"));
            */


            writer.Close();

            string responseString = response.ToString();
            return responseString;
        }
    }
}
