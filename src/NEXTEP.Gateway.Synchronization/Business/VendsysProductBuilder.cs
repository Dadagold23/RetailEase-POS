using NEXTEP.Gateway.Synchronization.Model;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to construct list of SynchronizationItems from an XDocument.
    /// </summary>
    public class VendsysProductBuilder
    {
        /// <summary>
        /// Build list of SynchronizationItems from XDocument for the provided marketId.
        /// </summary>
        /// <param name="productItems"></param>
        /// <param name="marketId"></param>
        /// <returns></returns>
        public List<SynchronizationItem> Build(XDocument productItems, string marketId)
        {
            List<SynchronizationItem> synchronizationItems = new List<SynchronizationItem>(); 
            XElement market = productItems.Descendants("Market").Where(x => x.Attribute("MarketID").Value == marketId).FirstOrDefault();
            List<XElement> products = market?.Descendants("Product").ToList();

            if (products != null)
            {
                SynchronizationItem synchronizationItem;
                foreach (XElement product in products)
                {
                    synchronizationItem = new SynchronizationItem
                    {
                        Text = product.Attribute("ProductName").Value,
                        POSID = product.Attribute("ProductID").Value,
                        IsEnabled = true
                    };
                    if (decimal.TryParse(product.Attribute("Price").Value, out decimal result))
                    {
                        synchronizationItem.Price = result;
                    }

                    var codes = product.Descendants("Code").ToList();
                    var upcs = codes.Select(x => x.Value).ToList();
                    synchronizationItem.UPC = string.Join("|", upcs);

                    //Currently no match for Fees, Taxes section of xml
                    //<Taxes>
                    //  <Tax ID="600" Name="6.00 % tax" Rate="0.06000" IncludedInPrice="1" />
                    //</Taxes>

                    //<Fees>
                    //  <Fee ID="1000" Name="$0.1 bottle deposit" Value="0.1" IsTaxable="false" />
                    //</Fees>
                    synchronizationItems.Add(synchronizationItem);
                }
            }
            
            return synchronizationItems;
        }
    }
}