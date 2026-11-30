using System;
using System.Xml;
using NEXTEP.Common.Print;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.OrderManagement
{
    /// <summary>
    /// This page is triggered from trying to 'Print' a receipt. 
    /// It should bring up a print dialogue with the related content.
    /// If there is no receipt to print, or some other issue, it will alert the user.
    /// </summary>
    public partial class PrintReceipt : BasePage
    {
        #region Display messages
        
        // Various messages to display to the user are set as constants here for easy modification if needed.
        // They could be moved to a settings file.

        // This page assumes the order id is specified in the query string. If it is missing, alert the user.
        private const string _NO_ORDER_ID_MESSAGE = "No order specified.";

        // This page requires that the company id be stored in the session.
        private const string _NO_COMPANY_MESSAGE = "No company specified.";

        // It could be that there are no receipts on this order at all.
        private const string _NO_RECEIPT_MESSAGE = "There are no receipts on this order.";

        // The receipt might not necessarily print in the kitchen, for example.
        private const string _NO_KITCHEN_RECEIPT_MESSAGE = "There are no kitchen receipts for this order.";

        // Some orders do not have customer receipts. Message to display if they try to view the customer receipt, and it does not exist.
        private const string _NO_CUSTOMER_RECEIPT_MESSAGE = "There are no customer receipts for this order.";

         // Fallback message to display to the user if something goes wrong.
        private const string _PRINT_EXCEPTION_MESSAGE = "There was an unexpected exception retrieving the receipt data.";
        
        #endregion

        #region Page_load
        
        /// <summary>
        /// When the page loads, show the order receipt if we can; otherwise, let the user know why we were unable to.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // Try to get the appropriate text to display the user.
                // It would typically be the receipt text, but if the receipt text were missing (for example),
                // we would want to let the user know.
                // Note: InnerHtml is used because sometimes we want to include things like line breaks (break tags <br />).
                divReceiptText.InnerHtml = GetDisplayHtml();

                // Use JavaScript to open the print dialog.
                ClientScript.RegisterStartupScript(GetType(), "print", "window.print();", true);

            }
            catch (Exception ex)
            {
                // If there is an exception, display a message to the user letting them know an exception has occurred.
                divReceiptText.InnerHtml = _PRINT_EXCEPTION_MESSAGE;

                // Also handle the exception appropriately (log it where needed).
                Logger.Publish(ex);
            }
        }

        #endregion

        #region Helper methods

        /// <summary>
        /// Get what to display to the user.
        /// </summary>
        /// <returns>The receipt text or an alternative appropriate message.</returns>
        private string GetDisplayHtml()
        {
            // Default the result to empty string.
            string result = string.Empty;

            // Get the order id from the query string.
            string orderId = GetOrderId();

            // Get the company id from the session.
            string companyId = GetCompanyId();
            
            // Check whether or not we are showing the customer version of the receipt.
            // The default behavior is to show the kitchen receipt.
            // This is overridden when we want to show the customer receipt instead.
            bool showCustomerReceipt = ShowCustomerReceipt();

            // Return what to display to the user.
            if (String.IsNullOrEmpty(orderId))
            {
                result = _NO_ORDER_ID_MESSAGE;
            }
            else if (String.IsNullOrEmpty(companyId))
            {
                result = _NO_COMPANY_MESSAGE;
            } 
            else 
            {
                result = GetReceiptText(companyId, orderId, showCustomerReceipt);
            }
            return result;
        }

        /// <summary>
        /// Helper method to check the query string for orderid. 
        /// </summary>
        /// <returns>Returns the order id specified in the query string or empty string.</returns>
        private string GetOrderId()
        {
            string result = string.Empty;
            if (Request.QueryString["orderid"] != null)
            {
                result = Request.QueryString["orderid"];
            }
            return result;
        }

        /// <summary>
        /// Helper method to check the session for the company id.
        /// </summary>
        /// <returns>Returns the companyt id specified in the session or empty string.</returns>
        private string GetCompanyId()
        {
            string result = string.Empty;
            if (Session["CompanyId"] != null)
            {
                result = Session["CompanyId"].ToString();
            }
            return result;
        }

        /// <summary>
        /// Helper method to return the text on the receipt.
        /// </summary>
        /// <returns>If there is no receipt, returns a message indicating this;
        /// otherwise, returns the text on the receipt. 
        /// </returns>
        private string GetReceiptText(string companyId, string orderId, bool customerReceipt)
        {
            // Retrieve the order.
            Common.API.OrderManagement order = new Common.API.OrderManagement(companyId, orderId);

            // Get the receipt text and use the receipt utility to remove unwanted tags, add line breaks, etc.
            string receiptText = GetReceiptText(order, customerReceipt);
            receiptText = ReceiptUtility.GetRawReceiptText(receiptText, "<BR />", "&nbsp;");
            return receiptText;
        }

        /// <summary>
        /// Returns true if we are going to be showing the customer receipt.
        /// Checks the query string for receipttype=customer (so the URL would have PrintReceipt?receipttype=customer).
        /// </summary>
        /// <returns></returns>
        private bool ShowCustomerReceipt()
        {
            bool result = false;
            if (Request.QueryString["receipttype"] != null)
            {
                if (String.Equals(Request.QueryString["receipttype"], "customer", StringComparison.OrdinalIgnoreCase))
                {
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Helper method to simply return the text on the receipt.
        /// </summary>
        /// <param name="order">The order the receipt is on.</param>
        /// <param name="showCustomerReceipt">Set to true to show the customer version of the receipt;
        /// otherwise, the kitchen text is returned.</param>
        /// <returns>The text on the receipt if it exists; otherwise, a message to let the user know
        /// there was no receipt.</returns>
        private string GetReceiptText(Common.API.OrderManagement order, bool showCustomerReceipt)
        {
            string receiptText = "";

            if (!order.Receipt.Contains("<PRINTRECEIPT"))
            {
                receiptText = _NO_RECEIPT_MESSAGE;
            } 
            else  
            {
                // This older XML style manipulation goes back to the older checkins of PrintReceipt.
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(order.Receipt);
                XmlNode node = doc.SelectSingleNode("./PRINTRECEIPT");
                if (node != null)
                {
                    if (showCustomerReceipt)
                    {
                        receiptText = GetCustomerReceiptText(node, _NO_CUSTOMER_RECEIPT_MESSAGE);
                    }
                    else
                    {
                        receiptText = GetKitchenReceiptText(node, _NO_KITCHEN_RECEIPT_MESSAGE);
                    }
                }
            }

            return receiptText;
        }

        /// <summary>
        /// Returns the kitchen receipt text from the XML or the missing text given if there is no such receipt.
        /// </summary>
        /// <returns></returns>
        private string GetKitchenReceiptText(XmlNode node, string missingText)
        {
            string receiptText = "";
            if (node.Attributes != null)
            {
                receiptText = node.Attributes["kitchentext"].Value;
                if (String.IsNullOrEmpty(receiptText))
                {
                    receiptText = missingText;
                }
            }
            return receiptText;
        }

        /// <summary>
        /// Returns the customer receipt text from the XML or the missing text given if there is no such receipt.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="missingText"></param>
        /// <returns></returns>
        private string GetCustomerReceiptText(XmlNode node, string missingText)
        {
            string receiptText = "";
            if (node.Attributes != null)
            {
                receiptText = node.Attributes["receipttext"].Value;
                if (String.IsNullOrEmpty(receiptText))
                {
                    receiptText = missingText;
                }
            }
            return receiptText;
        }

        #endregion

        #region Permissions

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.OrderManagement_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }

        #endregion
    }
}
