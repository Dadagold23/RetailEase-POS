using System.Collections.Generic;

namespace NEXTEP.Gateway.API.Models.Orders
{
    /// <summary>
    /// Modifier item details
    /// </summary>
    public class ModifierItem
    {
        /// <summary>
        /// Name of modifier
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Price of modifier
        /// </summary>
        public string Price { get; set; }
        /// <summary>
        /// Quantity of modifier
        /// </summary>
        public string Quantity { get; set; }
    }
}