using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.API.Interfaces;
using NEXTEP.Gateway.API.Models.Orders;
using NEXTEP.Gateway.Common.API;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class for order information.
    /// </summary>
    public class Orders : IOrders
    {
        private const int orderDataTableIndex = 0;
        private const int itemDataTableIndex = 1;
        private const int tenderDataTableIndex = 2;
        private const int receiptDataIndex = 3;

        /// <summary>
        /// Get top level order summaries
        /// </summary>
        /// <param name="searchCriteria"></param>
        /// <returns></returns>
        public List<OrderSummary> GetOrders(OrderSearchCriteria searchCriteria)
        {
            List<OrderSummary> orderSummaries = new List<OrderSummary>();
            try
            {
                Company company = new Company(searchCriteria.CompanyIdentifier, true);
                Common.API.Locations location = new Common.API.Locations(searchCriteria.LocationIdentifier, company.CompanyId);

                int orderNumberLength = GetOrderNumberLength(location);

                DataTable ordersTable = OrderManagement.GetOrders(
                company.CompanyId, location.LocationId, searchCriteria.StartDate,
                searchCriteria.EndDate, searchCriteria.SearchFor, searchCriteria.SearchBy,
                orderNumberLength);

                if (ordersTable != null)
                {
                    orderSummaries = ordersTable.AsEnumerable().Select(row =>
                    new OrderSummary
                    {
                        OrderId = !row.IsNull("OrderId") ? row.Field<string>("OrderId") : string.Empty,
                        OrderNumber = !row.IsNull("OrderNumber") ? row.Field<string>("OrderNumber") : string.Empty,
                        FulfillmentDate = !row.IsNull("FulfillmentDate") ? row.Field<DateTime?>("FulfillmentDate") : null,
                        OrderTotal = !row.IsNull("Total") ? row.Field<decimal?>("Total") : null,
                        LocationOrderId = !row.IsNull("LocationOrderId") ? row.Field<string>("LocationOrderId") : string.Empty,
                        Origin = !row.IsNull("Origin") ? row.Field<string>("Origin") : string.Empty
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return orderSummaries;
        }

        /// <summary>
        /// Get order detail with all items and payments
        /// </summary>
        /// <returns></returns>
        public OrderDetail GetOrderDetail(string companyIdentifier, string orderId)
        {
            OrderDetail orderDetail = new OrderDetail();

            try
            {
                DataTable orderIds = new DataTable();
                orderIds.Columns.Add("ID");
                DataRow row = orderIds.NewRow();
                row[0] = orderId;
                orderIds.Rows.Add(row);

                Company company = new Company(companyIdentifier, true);

                DataTable orderDetails = OrderManagement.GetOrderDetails(company.CompanyId, orderIds, true);

                if (orderDetails.Rows.Count > 0)
                {
                    DataRow orderDetailRow = orderDetails.Rows[0];
                    DataSet orderData = OrderManagement.GetOrderData(company.CompanyId, orderId);
                    if (orderData.Tables.Count >= 4 && orderData.Tables[receiptDataIndex].Rows.Count > 0)
                    {
                        bool voided = false;
                        //If the order is voided, CompleteOrderXml will either be null (for void) or different format (for refund)
                        if (!(bool)orderData.Tables[orderDataTableIndex].Rows[0]["IsVoid"])
                        {
                            string completeOrderXml = (string)orderDetailRow["CompleteOrder"];
                            CompleteOrder completeOrder = new CompleteOrder(completeOrderXml);

                            orderDetail.Payments = completeOrder.GetOrderPayments();
                            orderDetail.Discounts = completeOrder.GetDiscounts();
                            orderDetail.PersonName = completeOrder.GetPersonName();
                        }
                        else
                        {
                            voided = true;
                            orderDetail.Payments = new List<OrderPayment>();
                            orderDetail.Discounts = new List<OrderDiscount>();
                            orderDetail.PersonName = string.Empty;
                        }

                        string locationId = orderData.Tables[orderDataTableIndex].Rows[0]["LocationId"].ToString();
                        orderDetail.OrderId = orderId;
                        orderDetail.OrderNumber = orderDetailRow["OrderNumber"].ToString();
                        
                        Common.API.Locations orderLocation = Common.API.Locations.GetLocation(locationId);

                        orderDetail.LocationName = orderLocation.Name;
                        orderDetail.LocationAddressLine1 = orderLocation.AddressLine1;
                        orderDetail.LocationAddressLine2 = orderLocation.AddressLine2;
                        orderDetail.LocationAddressCity = orderLocation.City;
                        orderDetail.LocationAddressState = orderLocation.State;
                        orderDetail.LocationAddressPostalCode = orderLocation.PostalCode;
                        orderDetail.LocationIdentifier = orderLocation.LocationIdentifier;

                        OrderManagement om = new OrderManagement(company.CompanyId, orderId);
                        OrderRemoteVoidStatus orderRemoteVoidStatus = new OrderRemoteVoidStatus();

                        orderDetail.IsVoidable = orderRemoteVoidStatus.IsRemoteVoidable(om, Properties.Settings.Default.RemoteVoidMaxOrderAge, DateTime.Now);
                        
                        string receiptXml = (string)orderData.Tables[receiptDataIndex].Rows[0]["Receipt"];
                        Receipt receipt = new Receipt(receiptXml);
                        orderDetail.OrderType = receipt.GetOrderType();

                        OrderHistory orderHistory = new OrderHistory();
                        OrderHistoryData orderHistoryData = orderHistory.GenerateOrderHistoryData(
                            orderData.Tables[orderDataTableIndex], orderData.Tables[itemDataTableIndex], orderData.Tables[tenderDataTableIndex], voided);

                        orderDetail.Items = orderHistoryData.Items;
                        orderDetail.OrderDateTime = orderHistoryData.OrderDateTime;
                        orderDetail.Total = orderHistoryData.Total;
                        orderDetail.Subtotal = orderHistoryData.Subtotal;
                        orderDetail.Tax = orderHistoryData.Tax;
                        orderDetail.Tax2 = orderHistoryData.Tax2;
                        orderDetail.Tax3 = orderHistoryData.Tax3;
                        orderDetail.Tax4 = orderHistoryData.Tax4;
                    }
                    else
                    {
                        Logger.Publish(Log.LogLevel.Informational, "GetOrderData did not return all expected data.");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return orderDetail;
        }

        private int GetOrderNumberLength(Common.API.Locations location)
        {
            int orderNumberLengthDefault = 4;
            Configuration config = new Configuration(ConfigurationFileType.SystemXml, location);
            XDocument document = config.GetXDocument();
            string orderNumberLength = document?.Root?.Attribute("ordernumberlength").Value;
            if (int.TryParse(orderNumberLength, out int orderNumberLengthValue))
            {
                return orderNumberLengthValue;
            }

            return orderNumberLengthDefault;
        }
    }
}