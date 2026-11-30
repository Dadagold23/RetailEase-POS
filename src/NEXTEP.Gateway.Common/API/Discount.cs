using NEXTEP.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public class Discount
    {
        public string DiscountId { get; set; }
        public string DiscountName { get; set; }
        public string DiscountType { get; set; }
        public double DiscountValue { get; set; }

        public static XmlDocument ReadDiscountXml(string locationId)
        {
            Common.API.Locations location = Common.API.Locations.GetLocation(locationId);
            Configuration config = new Configuration(ConfigurationFileType.DiscountXML, location);
            return config.Get();
        }

        public static List<Discount> GetAllDiscounts(string customerId, string locationId)
        {
            List<Discount> ret = new List<Discount>();
            try
            {
                XmlDocument doc = ReadDiscountXml(locationId);
                XmlNodeList discounts = doc.SelectNodes("/DISCOUNTS/DISCOUNT"); // You can also use XPath here
                foreach (XmlNode discount in discounts)
                {
                    Discount newDiscount = new Discount();
                    newDiscount.DiscountId = discount.Attributes["ID"].Value;
                    newDiscount.DiscountName = discount.Attributes["name"].Value;
                    newDiscount.DiscountType = discount.Attributes["type"].Value;
                    double doubleValue = double.TryParse(discount.Attributes["value"].Value, out doubleValue) ? doubleValue : 0;
                    newDiscount.DiscountValue = doubleValue;

                    ret.Add(newDiscount);
                }
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
                throw;
            }
            return ret;
        }
    }
}
