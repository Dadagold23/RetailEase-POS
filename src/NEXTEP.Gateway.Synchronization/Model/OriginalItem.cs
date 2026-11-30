using NEXTEP.Gateway.OrderProcess.Item;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Model
{
    /// <summary>
    /// Represents an item's values before synchronization takes place.
    /// </summary>
    public class OriginalItem
    {
        /// <summary>
        /// POSId of the item.
        /// </summary>
        public string POSId { get; set; }
        /// <summary>
        /// IsEnabled of the item.
        /// </summary>
        public bool? IsEnabled { get; set; }
        /// <summary>
        /// Price of the item.
        /// </summary>
        public decimal? Price { get; set; }
        /// <summary>
        /// Dictionary of text values for the original item.
        /// </summary>
        public Dictionary<Text.TextType, string> Texts { get; set; }
        /// <summary>
        /// Is item's ItemType an item or a modifier?
        /// </summary>
        public Item.ItemType? Type { get; set; }
        /// <summary>
        /// Nutrition attributes for Item.
        /// </summary>
        public List<KeyValuePair<string, string>> Nutrition { get; set; }

        /// <summary>
        /// This is a pipe-delimited string containing the UPCs for the item.
        /// </summary>
        public string UPC { get; set; }
        /// <summary>
        /// Name of the file associated with the button image (if applicable)
        /// </summary>
        public string ButtonImageFilename { get; set; }
        /// <summary>
        /// List of recipe item ids currently on the item
        /// </summary>
        public List<string> RecipeItems { get; set; }
    }
}