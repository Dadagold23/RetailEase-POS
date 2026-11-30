using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.API.Models.Items
{
    /// <summary>
    /// Defines individual item
    /// </summary>
    public class Item
    {
        /// <summary>
        /// Item's POSID
        /// </summary>
        public string POSID { get; set; }
        
        /// <summary>
        /// Item's Price
        /// </summary>
        public decimal Price { get; set; }
        
        /// <summary>
        /// Item's Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Item's Type
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Flag indicating whether Item Enabled or not
        /// </summary>
        public bool Enabled { get; set; }

    }
}