using System;

namespace NEXTEP.Gateway.API.Models.Orders
{
    /// <summary>
    /// Order summary
    /// </summary>
    public class OrderSummary
    {
        /// <summary>
        /// Id of the order
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// Number of the order
        /// </summary>
        public string OrderNumber { get; set; }
        /// <summary>
        /// Fulfillment date of the order
        /// </summary>
        public DateTime? FulfillmentDate { get; set; }
        /// <summary>
        /// Total of the order
        /// </summary>
        public decimal? OrderTotal { get; set; }
        /// <summary>
        /// Location order id
        /// </summary>
        public string LocationOrderId { get; set; }
        /// <summary>
        /// Will be Mobile, Kiosk, Online, or POS
        /// </summary>
        public string Origin { get; set; }
    }
}