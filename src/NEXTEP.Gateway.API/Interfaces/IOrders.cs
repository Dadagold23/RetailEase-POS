using NEXTEP.Gateway.API.Models.Orders;
using System;
using System.Collections.Generic;

namespace NEXTEP.Gateway.API.Interfaces
{
    interface IOrders
    {
        List<OrderSummary> GetOrders(OrderSearchCriteria searchCriteria);

        OrderDetail GetOrderDetail(string companyId, string orderId);
    }
}
