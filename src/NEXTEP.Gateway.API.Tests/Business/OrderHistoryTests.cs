using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Orders;
using System;
using System.Data;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.API.Tests
{
    public class OrderHistoryTests
    {
        [Fact]
        public void GenerateOrderHistory_PopulatedOrderData_PopulatesOrderHistoryData()
        {
            //Arrange
            DataTable orderData = BuildOrderDataTable();
            
            DataRow orderDataRow = orderData.NewRow();
            orderDataRow["OrderTotal"] = "100.00";
            orderDataRow["OrderDateTime"] = new DateTime(2022, 1, 15, 3, 5, 50).ToString();
            orderDataRow["SubTotal"] = "50.00";
            orderDataRow["SalesTax"] = "4.00";
            orderDataRow["SalesTax2"] = "5.00";
            orderDataRow["SalesTax3"] = "6.00";
            orderDataRow["SalesTax4"] = "7.00";
            orderData.Rows.Add(orderDataRow);

            DataTable itemData = BuildItemDataTable();
            
            //Add two items, one modifier one not
            DataRow item = itemData.NewRow();
            item["ItemType"] = "item";
            item["OrderItemId"] = "111";
            item["ItemText"] = "Hamburger";
            item["ItemQuantity"] = "1";
            item["ItemPrice"] = "10.00";
            itemData.Rows.Add(item);

            DataRow modifier = itemData.NewRow();
            modifier["ItemType"] = "modifier";
            modifier["OrderItemId"] = "222";
            modifier["ItemText"] = "Add Cheese";
            modifier["ItemQuantity"] = "1";
            modifier["ItemPrice"] = "3.00";
            modifier["ParentOrderItemId"] = "111";
            itemData.Rows.Add(modifier);

            DataTable tenderData = BuildTenderDataTable();

            //add two tenders, once with type of 9
            DataRow normalTender = tenderData.NewRow();
            normalTender["PaymentTypeId"] = "1";
            normalTender["Amount"] = "5.00";
            tenderData.Rows.Add(normalTender);

            DataRow reducingTender = tenderData.NewRow();
            normalTender["PaymentTypeId"] = "9";
            normalTender["Amount"] = "10.00";
            tenderData.Rows.Add(reducingTender);

            //Act
            OrderHistory orderHistory = new OrderHistory();
            OrderHistoryData orderHistoryData = orderHistory.GenerateOrderHistoryData(orderData, itemData, tenderData, false);

            //Assert
            True(orderHistoryData.OrderDateTime == "2022-01-15 03:05:50");
            True(orderHistoryData.Subtotal == "$50.00");
            True(orderHistoryData.Tax == "$4.00");
            True(orderHistoryData.Tax2 == "$5.00");
            True(orderHistoryData.Tax3 == "$6.00");
            True(orderHistoryData.Tax4 == "$7.00");
            //This is less than 100 because we have a tender that reduces the total.
            True(orderHistoryData.Total == "$90.00");
            True(orderHistoryData.Items.Count == 1);

            OrderItem orderItem = orderHistoryData.Items[0];
            True(orderItem.Name == "Hamburger");
            True(orderItem.OrderItemId == "111");
            True(orderItem.Price == "$10.00");
            True(orderItem.Quantity == "1");

            True(orderItem.Modifiers.Count == 1);
            ModifierItem modifierItem = orderItem.Modifiers[0];
            True(modifierItem.Name == "Add Cheese");
            True(modifierItem.Price == "$3.00");
            True(modifierItem.Quantity == "1");
        }

        private DataTable BuildOrderDataTable()
        {
            DataTable orderData = new DataTable();
            orderData.Columns.Add(new DataColumn("OrderTotal"));
            orderData.Columns.Add(new DataColumn("OrderDateTime"));
            orderData.Columns.Add(new DataColumn("SubTotal"));
            orderData.Columns.Add(new DataColumn("SalesTax"));
            orderData.Columns.Add(new DataColumn("SalesTax2"));
            orderData.Columns.Add(new DataColumn("SalesTax3"));
            orderData.Columns.Add(new DataColumn("SalesTax4"));
            orderData.Columns.Add(new DataColumn("OrderType"));
            return orderData;
        }

        private DataTable BuildTenderDataTable()
        {
            DataTable tenderData = new DataTable();
            tenderData.Columns.Add(new DataColumn("PaymentTypeId"));
            tenderData.Columns.Add(new DataColumn("Amount"));
            return tenderData;
        }

        private DataTable BuildItemDataTable()
        {
            DataTable itemData = new DataTable();
            itemData.Columns.Add(new DataColumn("ItemType"));
            itemData.Columns.Add(new DataColumn("OrderItemId"));
            itemData.Columns.Add(new DataColumn("ItemText"));
            itemData.Columns.Add(new DataColumn("ItemQuantity"));
            itemData.Columns.Add(new DataColumn("ItemPrice"));
            itemData.Columns.Add(new DataColumn("ParentOrderItemId"));
            return itemData;
        }
    }
}
