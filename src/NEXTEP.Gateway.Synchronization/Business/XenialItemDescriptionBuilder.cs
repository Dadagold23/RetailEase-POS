using NEXTEP.Gateway.Synchronization.Enumerations;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to retrieve the correct value to use for item description.
    /// </summary>
    public static class XenialItemDescriptionBuilder
    {
        /// <summary>
        /// Retrieve the correct value for the item description.
        /// </summary>
        /// <param name="itemTextOptionArr"></param>
        /// <param name="itemDescriptionSyncOption"></param>
        /// <returns></returns>
        public static string ParseItemDescription(string[] itemTextOptionArr, ItemDescriptionSync itemDescriptionSyncOption)
        {
            string itemDescription = string.Empty;

            // default to the "name", if applicable
            if (!string.IsNullOrEmpty(itemTextOptionArr[0]))
            {
                // Option 1: Formal Name; default text
                itemDescription = itemTextOptionArr[0];
            }

            switch (itemDescriptionSyncOption)
            {
                case ItemDescriptionSync.FormalName:
                    //no action needed, itemName is already set above
                    break;
                case ItemDescriptionSync.ItemDescription:
                    itemDescription = (!string.IsNullOrEmpty(itemTextOptionArr[2])) ? itemTextOptionArr[2] : itemDescription; // description
                    break;
                case ItemDescriptionSync.MenuCaption:
                    itemDescription = (!string.IsNullOrEmpty(itemTextOptionArr[1])) ? itemTextOptionArr[1] : itemDescription; // caption
                    break;
                case ItemDescriptionSync.ShortDescription:
                    itemDescription = (!string.IsNullOrEmpty(itemTextOptionArr[3])) ? itemTextOptionArr[3] : itemDescription; // item_description_short
                    break;
                default:
                    //since by default we should use formal name, it will already be set above
                    break;
            }
            return itemDescription;
        }
    }
}