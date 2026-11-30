using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using System.Collections.Generic;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Synchronization.Tests
{
    public class ItemsNotReturnedBuilderTests
    {
        [Fact]
        public void Build_OneItemNotInList_OneItemReturned()
        {
            List<Item> originalItems = new List<Item>();
            Item originalItemInSyncList = new Item
            {
                POSId = "12345",
                IsEnabled = true
            };

            Item originalItemNotInSyncList = new Item
            {
                POSId = "56789",
                IsEnabled = true
            };

            originalItems.Add(originalItemNotInSyncList);
            originalItems.Add(originalItemInSyncList);

            List<SynchronizationItem> synchronizationItems = new List<SynchronizationItem>();
            SynchronizationItem synchronizationItem = new SynchronizationItem
            {
                POSID = "12345",
                IsEnabled = true
            };
            synchronizationItems.Add(synchronizationItem);

            ItemsNotReturnedBuilder itemsNotReturnedBuilder = new ItemsNotReturnedBuilder();
            List<SynchronizationItem> expectedSynchronizationItems = itemsNotReturnedBuilder.Build(originalItems, synchronizationItems);

            True(expectedSynchronizationItems.Count == 1);
            True(expectedSynchronizationItems[0].POSID == "56789");
            True(expectedSynchronizationItems[0].DisabledDueToSync == true);
        }

        [Fact]
        public void Build_NoItemsNotInList_NoItemsReturned()
        {
            List<Item> originalItems = new List<Item>();
            Item originalItemInSyncList = new Item
            {
                POSId = "12345",
                IsEnabled = true
            };

            originalItems.Add(originalItemInSyncList);

            List<SynchronizationItem> synchronizationItems = new List<SynchronizationItem>();
            SynchronizationItem synchronizationItem = new SynchronizationItem
            {
                POSID = "12345",
                IsEnabled = true
            };
            synchronizationItems.Add(synchronizationItem);

            ItemsNotReturnedBuilder itemsNotReturnedBuilder = new ItemsNotReturnedBuilder();
            List<SynchronizationItem> expectedSynchronizationItems = itemsNotReturnedBuilder.Build(originalItems, synchronizationItems);

            True(expectedSynchronizationItems.Count == 0);
        }
    }
}
