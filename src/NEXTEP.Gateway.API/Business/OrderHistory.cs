using NEXTEP.Gateway.API.Models.Orders;
using NEXTEP.Gateway.Common.API;
using System;
using System.Collections.Generic;
using System.Data;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class to build order history information - Items, Totals, Taxes, and Order date time.
    /// The logic to construct is derived from NEXTEP.iOrderFast.Common GetOrderHistoryData.
    /// </summary>
    public class OrderHistory
    {
        /// <summary>
        /// Generate order history data
        /// </summary>
        /// <param name="orderData"></param>
        /// <param name="itemData"></param>
        /// <param name="tenderData"></param>
        /// <param name="voided"></param>
        /// <returns></returns>
        public OrderHistoryData GenerateOrderHistoryData(DataTable orderData, DataTable itemData, DataTable tenderData, bool voided)
        {
            DataRow orderRow = orderData.Rows[0];
            string orderTotal = GenerateOrderTotal(orderRow["OrderTotal"].ToString(), tenderData);
            DateTime orderDateTime = DateTime.Parse(orderRow["OrderDateTime"].ToString());
            OrderHistoryData data = new OrderHistoryData
            {
                OrderDateTime = orderDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                Total = ZeroCheck(orderTotal),
                Subtotal = ZeroCheck(orderRow["SubTotal"].ToString()),
                Tax = ZeroCheck(orderRow["SalesTax"].ToString()),
                Tax2 = ZeroCheck(orderRow["SalesTax2"].ToString()),
                Tax3 = ZeroCheck(orderRow["SalesTax3"].ToString()),
                Tax4 = ZeroCheck(orderRow["SalesTax4"].ToString())
            };

            if (!voided)
            {
                data.Items = BuildItemListFromOrder(itemData);
            }
            else
            {
                data.Items = BuildItemListFromVoidedOrder(itemData);
            }
            return data;
        }

        private static string ZeroCheck(string amount)
        {
            amount = amount.Replace("$", "");
            decimal amountInt;
            decimal.TryParse(amount, out amountInt);
            return amountInt.ToString("$0.00");
        }

        // Get items and modifiers from the item table
        private static List<OrderItem> BuildItemListFromOrder(DataTable itemData)
        {
            List<OrderItem> itemList = new List<OrderItem>();
            try
            {
                // Create all the items first ...
                foreach (DataRow item in itemData.Rows)
                {
                    if (item["ItemType"].ToString().ToLower() == "item")
                    {
                        OrderItem orderItem = new OrderItem
                        {
                            OrderItemId = item["OrderItemId"].ToString(),
                            Name = item["ItemText"].ToString(),
                            Quantity = item["ItemQuantity"].ToString(),
                            Price = ZeroCheck(item["ItemPrice"].ToString()),
                            Modifiers = new List<ModifierItem>()
                        };
                        itemList.Add(orderItem);
                    }
                }

                // ... then update those items with their modifiers
                foreach (DataRow item in itemData.Rows)
                {
                    if (item["ItemType"].ToString().ToLower() == "modifier")
                    {
                        ModifierItem modifierItem = new ModifierItem
                        {
                            Name = item["ItemText"].ToString(),
                            Quantity = item["ItemQuantity"].ToString(),
                            Price = ZeroCheck(item["ItemPrice"].ToString())
                        };

                        OrderItem orderItem = itemList.Find(i => i.OrderItemId == item["ParentOrderItemId"].ToString());
                        if (orderItem != null)
                        {
                            orderItem.Modifiers.Add(modifierItem);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return itemList;
        }

        private static List<OrderItem> BuildItemListFromVoidedOrder(DataTable itemData)
        {
            List<OrderItem> itemList = new List<OrderItem>();
            try
            {
                // Create all the items first ...
                foreach (DataRow item in itemData.Rows)
                {
                    OrderItem orderItem = new OrderItem
                    {
                        OrderItemId = item["OrderItemId"].ToString(),
                        Name = item["ItemText"].ToString(),
                        Quantity = item["ItemQuantity"].ToString(),
                        Price = ZeroCheck(item["ItemPrice"].ToString()),
                        Modifiers = new List<ModifierItem>()
                    };
                    itemList.Add(orderItem);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return itemList;
        }

        private static string GenerateOrderTotal(string orderTotal, DataTable tenderData)
        {
            decimal total;
            decimal.TryParse(orderTotal, out total);

            foreach (DataRow tender in tenderData.Rows)
            {
                if (tender["PaymentTypeId"].ToString() == "9")
                {
                    decimal.TryParse(tender["Amount"].ToString(), out decimal discountAmount);
                    total -= discountAmount;
                }
            }

            return total.ToString();
        }
    }
}