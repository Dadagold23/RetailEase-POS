using System;
using System.Collections.Generic;

namespace NEXTEP.Gateway.API.Models.Orders
{
    /// <summary>
    /// Store details about the order.
    /// </summary>
    public class OrderHistoryData
    {
        /// <summary>
        /// Date time of the order.
        /// </summary>
        public string OrderDateTime { get; set; }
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
        /// Items on the order.
        /// </summary>
        public List<OrderItem> Items { get; set; }
    }
}