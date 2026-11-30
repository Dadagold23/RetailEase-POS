using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.OrderProcess.Item;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Model
{
    /// <summary>
    /// Represents an item to be synchronized
    /// </summary>
    public class SynchronizationItem
    {
        /// <summary>
        /// POSID of the item.
        /// </summary>
        public string POSID { get; set; }
        /// <summary>
        /// IsEnabled of the item.
        /// </summary>
        public bool IsEnabled { get; set; }
        /// <summary>
        /// Price of the item.
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// Text for the item
        /// </summary>
        public string Text { get; set; }
        /// <summary>
        /// Item or modifier
        /// </summary>
        public Item.ItemType? Type { get; set; }
        /// <summary>
        /// Nutritional information for item
        /// </summary>
        public Dictionary<NutritionalInfoType, string> Nutrition { get; set; }
        /// <summary>
        /// This is a pipe delimited string of UPCs for the item.
        /// </summary>
        public string UPC { get; set; }
        /// <summary>
        /// The image to be synchronized for this item.
        /// </summary>
        public SynchronizationImage SynchronizationItemImage  { get; set;}
        /// <summary>
        /// True if this item is being disabled because it was originally returned but is no longer active
        /// </summary>
        public bool DisabledDueToSync { get; set; }
        /// <summary>
        /// Description to use when syncing
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// Recipe information for item
        /// </summary>
        public List<string> Recipe { get; set; }
    }
}