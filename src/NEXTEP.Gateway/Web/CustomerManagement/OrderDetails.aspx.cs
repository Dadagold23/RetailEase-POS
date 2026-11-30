using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace NEXTEP.Gateway.Web.CustomerManagement
{
    public partial class OrderDetails : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string orderId = Request.QueryString["orderId"].ToString();
            LoadDetails(orderId);
        }

        private void LoadDetails(string orderId)
        {
            try
            {
                Common.API.OrderManagement oOrders = new Common.API.OrderManagement(Session["CompanyId"].ToString(), orderId);
                lblOrderId.Text = oOrders.OrderNumber.PadLeft(6, Convert.ToChar("0"));
                lblOrderDate.Text = oOrders.OrderDate.ToString();
                lblOrderStatus.Text = oOrders.Status;
                lblPaymentType.Text = oOrders.PaymentType;
                lblTotal.Text = oOrders.Total.ToString("C");

                XmlDocument oDoc = new XmlDocument();
                string receiptText = String.Empty;
                if ((oOrders.Receipt.ToString().Contains("<PRINTRECEIPT") == true) || (oOrders.Receipt.ToString().Contains("<PRINTADVANCEDORDER") == true))
                {
                    oDoc.LoadXml(oOrders.Receipt.ToString());
                    XmlElement oRoot = oDoc.DocumentElement;
                    XmlNode oNode;

                    oNode = oDoc.DocumentElement;

                    receiptText = NEXTEP.Common.Print.ReceiptUtility.GetRawReceiptText(oNode.Attributes["kitchentext"].Value, "<BR />", "&nbsp;");

                    btnPrint.OnClientClick = "javascript:window.open('" + Page.ResolveClientUrl("~/Web/OrderManagement/PrintReceipt.aspx") + "?orderid=" + orderId + "','Receipt','menubar=1,toolbar=0,status=0,directories=1');return false";
                }

                divReceiptText.InnerHtml = receiptText;
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.CustomerManagement_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }
    }
}