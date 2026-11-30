using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using System.Collections.Generic;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Synchronization.Tests
{
    public class ItemSynchronizationTests
    {
        private ItemSynchronization _itemSynchronization = new ItemSynchronization();
        private string _POSID = "12345";
        private decimal _price = 123.19m;
        private string _itemText = "ItemText";
        private string _itemDescription = "ItemDescription";
        private string _language = "English";
        private string _upcValue = "123456789";
        private string _upcName = "upc";

        [Fact]
        public void BuildNewItem_Price_ReturnsExpectedPrice()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Prices.GetFirstPrice().ItemPrice.Value == _price);
        }

        [Fact]
        public void BuildNewItem_POSID_ReturnsExpectedPOSID()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.POSId == _POSID);
        }

        [Fact]
        public void BuildNewItem_Enabled_ReturnsEnabled()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.IsEnabled == true);
        }

        [Fact]
        public void BuildNewItem_Disabled_ReturnsDisabled()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            synchronizationItem.IsEnabled = false;

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.IsEnabled == false);
        }

        [Fact]
        public void BuildNewItem_EmptyItemText_ReturnsNull()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            synchronizationItem.Text = string.Empty;

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item == null);
        }

        [Fact]
        public void BuildNewItem_Identifier_ReturnsExpectedIdentifier()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Identifier == _POSID);
        }

        [Fact]
        public void BuildNewItem_DayPart_ReturnsAlways()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.DayPart == "Always");
        }

        [Fact]
        public void BuildNewItem_ItemText_ReturnsExpectedItemTextsCount()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Texts.Count == 7);
        }

        [Fact]
        public void BuildNewItem_ItemText_ReturnsExpectedButtonText()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Texts[Text.TextType.ButtonText][_language].ItemText == _itemText);
        }

        [Fact]
        public void BuildNewItem_DescriptionSet_ReturnsExpectedDescription()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            synchronizationItem.Description = _itemDescription;

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Texts[Text.TextType.Description][_language].ItemText == _itemDescription);
        }

        [Fact]
        public void BuildNewItem_DescriptionNotSet_ReturnsExpectedDescription()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            
            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Texts[Text.TextType.Description][_language].ItemText == _itemText);
        }

        [Fact]
        public void BuildNewItem_ItemText_ReturnsExpectedKitchenDescription()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Texts[Text.TextType.KitchenText][_language].ItemText == _itemText);
        }

        [Fact]
        public void BuildNewItem_ItemText_ReturnsExpectedMenuBoardDescription()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Texts[Text.TextType.MenuBoardDescription][_language].ItemText == _itemText);
        }

        [Fact]
        public void BuildNewItem_ItemText_ReturnsExpectedMenuBoardText()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Texts[Text.TextType.MenuBoardText][_language].ItemText == _itemText);
        }

        [Fact]
        public void BuildNewItem_ItemText_ReturnsExpectedPOSText()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Texts[Text.TextType.POSText][_language].ItemText == _itemText);
        }

        [Fact]
        public void BuildNewItem_ItemText_ReturnsExpectedReceiptText()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Texts[Text.TextType.ReceiptText][_language].ItemText == _itemText);
        }

        [Fact]
        public void BuildNewItem_ItemTypeItem_ReturnsExpectedItemType()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Type == Item.ItemType.Item);
        }

        [Fact]
        public void BuildNewItem_ItemTypeModifier_ReturnsExpectedItemType()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            synchronizationItem.Type = Item.ItemType.Modifier;

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Type == Item.ItemType.Modifier);
        }

        [Fact]
        public void BuildNewItem_ItemTypeNoSet_ReturnsItemTypeItem()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            synchronizationItem.Type = null;

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Type == Item.ItemType.Item);
        }

        [Fact]
        public void BuildNewItem_NoUPC_ReturnsNoUPC()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            synchronizationItem.UPC = string.Empty;

            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(!item.Attributes.ContainsKey(_upcName));
        }

        [Fact]
        public void BuildNewItem_UPC_ReturnsUPC()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            
            Item item = _itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);
            True(item.Attributes.ContainsKey(_upcName));
            True(item.Attributes[_upcName].Value == _upcValue);
        }

        [Fact]
        public void UpdateItem_ItemTextWithoutItemTextSync_ReturnsExpectedButtonText()
        {
            string expectedItemText = "Don't Change";

            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            Item item = new Item(orderProcess);

            SetupTextOnItem(item, orderProcess, Text.TextType.ButtonText, expectedItemText);

            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings
            {
                SyncText = false
            };

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);
            True(item.Texts[Text.TextType.ButtonText][_language].ItemText == expectedItemText);
        }

        [Fact]
        public void UpdateItem_ItemTextWithoutItemTextSync_ReturnsExpectedReceiptText()
        {
            string expectedItemText = "Don't Change";

            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            Item item = new Item(orderProcess);
            SetupTextOnItem(item, orderProcess, Text.TextType.ReceiptText, expectedItemText);

            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings
            {
                SyncText = false
            };

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);
            True(item.Texts[Text.TextType.ReceiptText][_language].ItemText == expectedItemText);
        }

        [Fact]
        public void UpdateItem_ItemWithoutDayPartSync_ReturnsExpectedDayPart()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            Item item = new Item(orderProcess)
            {
                DayPart = string.Empty
            };

            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings();

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);
            True(item.DayPart == "Always");
        }

        [Fact]
        public void UpdateItem_ItemTextWithoutItemTextSync_ReturnsExpectedPOSText()
        {
            string expectedItemText = "Don't Change";

            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            Item item = new Item(orderProcess);
            SetupTextOnItem(item, orderProcess, Text.TextType.POSText, expectedItemText);

            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings
            {
                SyncText = false
            };

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);
            True(item.Texts[Text.TextType.POSText][_language].ItemText == expectedItemText);
        }

        [Fact]
        public void UpdateItem_DescriptionWithoutItemTextSync_ReturnsExpectedDescriptions()
        {
            string expectedItemText = "Don't Change";

            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            Item item = new Item(orderProcess);
            SetupTextOnItem(item, orderProcess, Text.TextType.Description, expectedItemText);
            SetupTextOnItem(item, orderProcess, Text.TextType.MenuBoardDescription, expectedItemText);

            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings
            {
                SyncText = false
            };

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);
            True(item.Texts[Text.TextType.Description][_language].ItemText == expectedItemText);
            True(item.Texts[Text.TextType.MenuBoardDescription][_language].ItemText == expectedItemText);
        }

        [Fact]
        public void UpdateItem_ItemTextWithItemTextSync_ReturnsExpectedTexts()
        {
            string expectedItemText = "Should Change";

            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            Item item = new Item(orderProcess);
            SetupTextOnItem(item, orderProcess, Text.TextType.POSText, expectedItemText);
            SetupTextOnItem(item, orderProcess, Text.TextType.ButtonText, expectedItemText);
            SetupTextOnItem(item, orderProcess, Text.TextType.ReceiptText, expectedItemText);

            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings
            {
                SyncText = true
            };

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);
            True(item.Texts[Text.TextType.POSText][_language].ItemText == _itemText);
            True(item.Texts[Text.TextType.ButtonText][_language].ItemText == _itemText);
            True(item.Texts[Text.TextType.ReceiptText][_language].ItemText == _itemText);
        }

        [Fact]
        public void UpdateItem_DescriptionWithItemTextSync_ReturnsExpectedDescriptions()
        {
            string expectedItemText = "Should Change";

            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            synchronizationItem.Description = _itemDescription;

            Item item = new Item(orderProcess);
            SetupTextOnItem(item, orderProcess, Text.TextType.Description, expectedItemText);
            SetupTextOnItem(item, orderProcess, Text.TextType.MenuBoardDescription, expectedItemText);

            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings
            {
                SyncText = true
            };

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);
            True(item.Texts[Text.TextType.Description][_language].ItemText == _itemDescription);
            True(item.Texts[Text.TextType.MenuBoardDescription][_language].ItemText == _itemDescription);
        }

        [Fact]
        public void UpdateItem_EnabledUpdated_ReturnsEnabled()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            Item item = new Item(orderProcess)
            {
                IsEnabled = false
            };

            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings { SyncItemOnOff = true };

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);
            
            //Assert the item was updated to use the value from the synchronization item.
            True(item.IsEnabled == true);
        }

        [Fact]
        public void UpdateItem_SyncPricesFalse_DoesNotUpdatePrice()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            Item item = new Item(orderProcess);
            item.GetFirstPrice().ItemPrice = 7.50m;

            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings
            {
                SyncPrices = false
            };

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);

            //Assert the item was updated to use the value from the synchronization item.
            True(item.GetFirstPrice().ItemPrice == 7.50m);
        }

        [Fact]
        public void UpdateItem_SyncPricesTrue_UpdatesPrice()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            Item item = new Item(orderProcess);
            item.GetFirstPrice().ItemPrice = 7.50m;

            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings
            {
                SyncPrices = true
            };

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);

            //Assert the item was updated to use the value from the synchronization item.
            True(item.GetFirstPrice().ItemPrice == _price);
        }

        [Fact]
        public void UpdateItem_NoUPC_DoesNotUpdateUPC()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            Item item = new Item(orderProcess);

            Attribute attribute = new Attribute(orderProcess, item)
            {
                Value = _upcValue
            };

            item.Attributes.Add(_upcName, attribute);

            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            synchronizationItem.UPC = string.Empty;

            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings();

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);

            //Assert that the item's UPC was not removed when the sync item does not have a UPC value.
            True(item.Attributes[_upcName].Value == _upcValue);
        }

        [Fact]
        public void UpdateItem_UPC_ReplacesUPC()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            Item item = new Item(orderProcess);

            Attribute attribute = new Attribute(orderProcess, item)
            {
                Value = _upcValue
            };

            item.Attributes.Add(_upcName, attribute);

            SynchronizationItem synchronizationItem = BuildSynchronizationItem();
            synchronizationItem.UPC = "556677";

            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings();

            _itemSynchronization.UpdateItem(synchronizationItem, item, thirdPartyMenuSyncSettings);

            //Assert that the item's UPC was replaced with the synchronization value.
            True(item.Attributes[_upcName].Value == synchronizationItem.UPC);
        }

        private SynchronizationItem BuildSynchronizationItem()
        {
            return new SynchronizationItem
            {
                POSID = _POSID,
                Price = _price,
                IsEnabled = true,
                Text = "ItemText",
                Type = Item.ItemType.Item,
                UPC = _upcValue
            };
        }

        private void SetupTextOnItem(Item item, OrderProcess.OrderProcess orderProcess, Text.TextType textType, string itemTextValue)
        {
            Text text = new Text(orderProcess)
            {
                Type = textType
            };
            SortedDictionary<string, Text> textLang = new SortedDictionary<string, Text>
            {
                { _language, text }
            };
            item.Texts.Add(text.Type, textLang);
            item.Texts[textType][_language].ItemText = itemTextValue;
        }
    }
}
