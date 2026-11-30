using System.Collections.Generic;

namespace NEXTEP.Gateway.API.Models.Orders
{
    /// <summary>
    /// Order detail
    /// </summary>
    public class OrderDetail
    {
        /// <summary>
        /// The identifier of the order record.
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// Number of the order
        /// </summary>
        public string OrderNumber { get; set; }
        /// <summary>
        /// When the order was placed.
        /// </summary>
        public string OrderDateTime { get; set; }
        /// <summary>
        /// The type of order - Dine In, Carry Out, etc.
        /// </summary>
        public string OrderType { get; set; }
        /// <summary>
        /// The name of the location where order was placed.
        /// </summary>
        public string LocationName { get; set; }
        /// <summary>
        /// The address line for the location
        /// </summary>
        public string LocationAddressLine1 { get; set; }
        /// <summary>
        /// The second line of the location address.
        /// </summary>
        public string LocationAddressLine2 { get; set; }
        /// <summary>
        /// The city of the location.
        /// </summary>
        public string LocationAddressCity { get; set; }
        /// <summary>
        /// The state of the location.
        /// </summary>
        public string LocationAddressState { get; set; }
        /// <summary>
        /// The postal code of the location.
        /// </summary>
        public string LocationAddressPostalCode { get; set; }
        /// <summary>
        /// List of items on the order.
        /// </summary>
        public List<OrderItem> Items { get; set; }
        /// <summary>
        /// List of tenders on the order.
        /// </summary>
        public List<OrderPayment> Payments { get; set; }
        /// <summary>
        /// List of discounts on the order.
        /// </summary>
        public List<OrderDiscount> Discounts { get; set; }
        /// <summary>
        /// Subtotal of the order.
        /// </summary>
        public string Subtotal { get; set; }
        /// <summary>
        /// Tax of the order.
        /// </summary>
        public string Tax { get; set; }
        /// <summary>
        /// Tax2 of the order.
        /// </summary>
        public string Tax2 { get; set; }
        /// <summary>
        /// Tax3 of the order.
        /// </summary>
        public string Tax3 { get; set; }
        /// <summary>
        /// Tax4 of the order.
        /// </summary>
        public string Tax4 { get; set; }
        /// <summary>
        /// Total of the order.
        /// </summary>
        public string Total { get; set; }
        /// <summary>
        /// Name of person placing the order.
        /// </summary>
        public string PersonName { get; set; }

        /// <summary>
        /// Flag indicating whether or not an order can be voided
        /// </summary>
        public bool? IsVoidable { get; set; }
        /// <summary>
        /// Location identifier of the order.
        /// </summary>
        public string LocationIdentifier { get; set; }
    }
}