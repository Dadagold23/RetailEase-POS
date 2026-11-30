using NEXTEP.Gateway.API.Models.Orders;
using System.Collections.Generic;

namespace NEXTEP.Gateway.API.Interfaces
{
    /// <summary>
    /// Interface for public methods of CompleteOrder object.
    /// </summary>
    public interface ICompleteOrder
    {
        /// <summary>
        /// Get list of payments from complete order xml.
        /// </summary>
        /// <returns></returns>
        List<OrderPayment> GetOrderPayments();

        /// <summary>
        /// Get list of discounts from complete order xml.
        /// </summary>
        /// <returns></returns>
        List<OrderDiscount> GetDiscounts();
    }
}
