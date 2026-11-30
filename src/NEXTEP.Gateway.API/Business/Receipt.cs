using NEXTEP.Gateway.Common.API;
using System;
using System.Linq;
using System.Xml.Linq;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class to parse data from the receipt xml.
    /// </summary>
    public class Receipt
    {
        private readonly XDocument receipt;

        /// <summary>
        /// Receipt helper class constructor.
        /// </summary>
        /// <param name="receiptXml"></param>
        public Receipt(string receiptXml)
        {
            receipt = XDocument.Parse(receiptXml);
        }

        /// <summary>
        /// Get ordertype from complete order xml.
        /// </summary>
        /// <returns></returns>
        public string GetOrderType()
        {
            string orderType = string.Empty;
            try
            {
                //parse the order type from the receipt.
                string receiptText = receipt.Root.Attribute("receipttext").ToString();

                if (!string.IsNullOrEmpty(receiptText))
                {
                    string[] parsedReceiptText = receiptText.Split('~');
                    for (int i = 0; i < parsedReceiptText.Count(); i++)
                    {
                        //order type is the entry after the order time
                        if (parsedReceiptText[i].Contains("TIME:"))
                        {
                            orderType = parsedReceiptText[i + 1].Trim();
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return orderType;
        }
    }
}