using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Model;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to log synchronization data
    /// </summary>
    public class SynchronizationLogger
    {
        /// <summary>
        /// Log the items we found that need to be processed.
        /// </summary>
        /// <param name="thirdPartyMenuSyncRunId"></param>
        /// <param name="synchronizationItems"></param>
        public void LogItemsToProcess(int thirdPartyMenuSyncRunId, List<SynchronizationItem> synchronizationItems)
        { 
            //call stored procedure to log to ThirdPartyMenuSyncRunRetrievedItems
            //This will be implemented in a future story
        }

        /// <summary>
        /// Log the synchronized items.
        /// </summary>
        /// <param name="synchronizedItems"></param>
        /// <param name="itemsBeforeSynchronization"></param>
        /// <param name="thirdPartyMenuSyncRun"></param>
        /// <param name="thirdPartyMenuSyncRunId"></param>
        /// <param name="synchronizationItemsDisabledDueToSync"></param>
        public void LogSynchronizedItems(List<Item> synchronizedItems, List<OriginalItem> itemsBeforeSynchronization, ThirdPartyMenuSyncRun thirdPartyMenuSyncRun, int thirdPartyMenuSyncRunId, List<SynchronizationItem> synchronizationItemsDisabledDueToSync)
        {
            MenuSyncRunResults menuSyncRunResults = new MenuSyncRunResults();
            List<MenuSyncRunResult> results = menuSyncRunResults.Build(synchronizedItems, itemsBeforeSynchronization, synchronizationItemsDisabledDueToSync);
            thirdPartyMenuSyncRun.SaveRunResults(thirdPartyMenuSyncRunId, results);
        }
    }
}