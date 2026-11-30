using System.Collections.Generic;

namespace NEXTEP.Gateway.API.Models.Orders
{
    /// <summary>
    /// Order item
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Name of order item.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Price of the item.
        /// </summary>
        public string Price { get; set; }
        /// <summary>
        /// Quantity of the item.
        /// </summary>
        public string Quantity { get; set; }
        /// <summary>
        /// Identifier of the order.
        /// </summary>
        public string OrderItemId { get; set; }
        /// <summary>
        /// List of modifiers for the item.
        /// </summary>
        public List<ModifierItem> Modifiers { get; set; }
    }
}