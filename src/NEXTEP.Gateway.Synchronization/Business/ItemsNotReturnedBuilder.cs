using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Model;
using System.Collections.Generic;
using System.Linq;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to build list of items to disable due to item not being returned to be synced.
    /// </summary>
    public class ItemsNotReturnedBuilder
    {
        /// <summary>
        /// Build list of synchronization items to disable if they are in the list of original items, but not
        /// in the list of items to synchronize.
        /// </summary>
        /// <param name="originalItems"></param>
        /// <param name="itemsReturnedToSynchronize"></param>
        /// <returns></returns>
        public List<SynchronizationItem> Build(List<Item> originalItems, List<SynchronizationItem> itemsReturnedToSynchronize)
        {
            List<SynchronizationItem> itemsToDisable = new List<SynchronizationItem>();
            List<Item> originalItemsNotInSyncList = originalItems.Where(x => itemsReturnedToSynchronize.All(p => p.POSID != x.POSId)).ToList();

            originalItemsNotInSyncList.ForEach(x =>
            {
                SynchronizationItem itemToDisable = new SynchronizationItem
                {
                    POSID = x.POSId,
                    DisabledDueToSync = true
                };
                itemsToDisable.Add(itemToDisable);
            });

            return itemsToDisable;
        }
    }
}