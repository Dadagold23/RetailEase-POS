using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Model;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Sync.Business
{
    /// <summary>
    /// Nextep synchronization
    /// </summary>
    public class NextepSynchronization : BaseSync
    {
        /// <summary>
        /// Retrieve items to synchronize
        /// </summary>
        /// <returns>List of items to synchronize</returns>
        protected override List<SynchronizationItem> GetItemsToProcess()
        {
            SynchronizationItem synchronizationItem = new SynchronizationItem
            {
                POSID = "312157571",
                IsEnabled = true,
                Price = 9.99m,
                Text = "Spicy Chicken " + System.DateTime.Now,
                Type = Item.ItemType.Item
            };

            synchronizationItem.Nutrition = new Dictionary<NutritionalInfoType, string>
            {
                { NutritionalInfoType.CaloriesPerServing, "418" },
                { NutritionalInfoType.Cholesterol, "46" },
                { NutritionalInfoType.Fiber, "79" },
                { NutritionalInfoType.Protein, "2" },
                { NutritionalInfoType.SaturatedFat, "3" },
                { NutritionalInfoType.ServingSize, "4" },
                { NutritionalInfoType.Sodium, "5" },
                { NutritionalInfoType.Sugar, "6" },
                { NutritionalInfoType.TotalCarbohydrates, "7" },
                { NutritionalInfoType.TotalFat, "8" },
                { NutritionalInfoType.TransFat, "9" },
                { NutritionalInfoType.Wellness, "10" }
            };

            synchronizationItem.UPC = "12345678910|987654320";

            return new List<SynchronizationItem> {
                synchronizationItem
            };
        }
    }
}