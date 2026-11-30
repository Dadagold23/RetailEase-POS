using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Synchronization.Tests
{
    public class MenuSyncRunResultsTests
    {
        MenuSyncRunResults _menuSyncRunResult = new MenuSyncRunResults();
        private readonly string _POSId = "123";
        private readonly decimal _price = 12.50m;
        private readonly string _language = "English";
        private readonly string _buttonTextValue = "ButtonTextValue";
        private readonly string _receiptTextValue = "ReceiptTextValue";
        private readonly string _posTextValue = "POSTextValue";
        private readonly string _kitchenTextValue = "KitchenTextValue";
        private readonly string _menuBoardDescriptionTextValue = "MenuBoardDescriptionTextValue";
        private readonly string _menuBoardTextValue = "MenuBoardTextValue";
        private readonly string _descriptionTextValue = "DescriptionTextValue";
        private readonly string _servingSizeValue = "10";
        private readonly string _caloriesPerServingValue = "20";
        private readonly string _totalFatValue = "30";
        private readonly string _sodiumValue = "40";
        private readonly string _totalCarbohydratesValue = "50";
        private readonly string _sugarValue = "60";
        private readonly string _proteinValue = "70";
        private readonly string _saturatedFatValue = "80";
        private readonly string _transFatValue = "90";
        private readonly string _cholesterolValue = "100";
        private readonly string _fiberValue = "1110";
        private readonly string _wellnessValue = "120";

        [Fact]
        public void Build_NoItemChangesMade_ReturnsNoChanges()
        {
            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();
            synchronizedItems.Add(synchronizedItem);

            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItems.Add(originalItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            True(menuSyncRunResults.Count == 0);
        }

        [Fact]
        public void Build_PriceChangeMade_ReturnsPriceChange()
        {
            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItems.Add(originalItem);

            decimal newPrice = 1.99m;
            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();

            //Make change from original to trigger result to be built.
            synchronizedItem.GetFirstPrice().ItemPrice = newPrice;
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            True(menuSyncRunResults.Count == 1);
            True(menuSyncRunResults[0].POSID == _POSId);
            True(menuSyncRunResults[0].Type == Enumerations.FieldType.ItemPrice);
            True(menuSyncRunResults[0].NewValue == newPrice.ToString());
            True(menuSyncRunResults[0].OriginalValue == _price.ToString());
        }

        [Fact]
        public void Build_IsEnabledChangeMade_ReturnsIsEnabledChange()
        {
            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItems.Add(originalItem);

            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();
            
            //Make change from original to trigger result to be built.
            synchronizedItem.IsEnabled = false;
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            True(menuSyncRunResults.Count == 1);
            True(menuSyncRunResults[0].POSID == _POSId);
            True(menuSyncRunResults[0].Type == Enumerations.FieldType.IsEnabled);
            True(menuSyncRunResults[0].NewValue == "False");
            True(menuSyncRunResults[0].OriginalValue == "True");
        }

        [Fact]
        public void Build_ButtonTextChangeMade_ReturnsButtonTextChange()
        {
            string newButtonText = "NewButtonText";
            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItems.Add(originalItem);

            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();

            //Make change from original to trigger result to be built.
            synchronizedItem.Texts[Text.TextType.ButtonText][_language].ItemText = newButtonText;
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            True(menuSyncRunResults.Count == 1);
            True(menuSyncRunResults[0].POSID == _POSId);
            True(menuSyncRunResults[0].Type == Enumerations.FieldType.ButtonText);
            True(menuSyncRunResults[0].NewValue == newButtonText);
            True(menuSyncRunResults[0].OriginalValue == _buttonTextValue);
        }

        [Fact]
        public void Build_ReceiptTextChangeMade_ReturnsReceiptTextChange()
        {
            string newReceiptText = "NewReceiptText";
            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItems.Add(originalItem);

            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();

            //Make change from original to trigger result to be built.
            synchronizedItem.Texts[Text.TextType.ReceiptText][_language].ItemText = newReceiptText;
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            True(menuSyncRunResults.Count == 1);
            True(menuSyncRunResults[0].POSID == _POSId);
            True(menuSyncRunResults[0].Type == Enumerations.FieldType.ReceiptText);
            True(menuSyncRunResults[0].NewValue == newReceiptText);
            True(menuSyncRunResults[0].OriginalValue == _receiptTextValue);
        }

        [Fact]
        public void Build_POSTextChangeMade_ReturnsPOSTextChange()
        {
            string newPOSText = "NewPOSText";
            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItems.Add(originalItem);

            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();

            //Make change from original to trigger result to be built.
            synchronizedItem.Texts[Text.TextType.POSText][_language].ItemText = newPOSText;
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            True(menuSyncRunResults.Count == 1);
            True(menuSyncRunResults[0].POSID == _POSId);
            True(menuSyncRunResults[0].Type == Enumerations.FieldType.POSText);
            True(menuSyncRunResults[0].NewValue == newPOSText);
            True(menuSyncRunResults[0].OriginalValue == _posTextValue);
        }

        [Fact]
        public void Build_DescriptionChangeMade_ReturnsDescriptionChange()
        {
            string newDescriptionText = "NewDescription";
            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItems.Add(originalItem);

            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();

            //Make change from original to trigger result to be built.
            synchronizedItem.Texts[Text.TextType.Description][_language].ItemText = newDescriptionText;
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            True(menuSyncRunResults.Count == 1);
            True(menuSyncRunResults[0].POSID == _POSId);
            True(menuSyncRunResults[0].Type == Enumerations.FieldType.Description);
            True(menuSyncRunResults[0].NewValue == newDescriptionText);
            True(menuSyncRunResults[0].OriginalValue == _descriptionTextValue);
        }

        [Fact]
        public void Build_MenuBoardDescriptionChangeMade_ReturnsMenuBoardDescriptionChange()
        {
            string newDescriptionText = "NewDescription";
            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItems.Add(originalItem);

            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();

            //Make change from original to trigger result to be built.
            synchronizedItem.Texts[Text.TextType.MenuBoardDescription][_language].ItemText = newDescriptionText;
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            True(menuSyncRunResults.Count == 1);
            True(menuSyncRunResults[0].POSID == _POSId);
            True(menuSyncRunResults[0].Type == Enumerations.FieldType.MenuBoardDescription);
            True(menuSyncRunResults[0].NewValue == newDescriptionText);
            True(menuSyncRunResults[0].OriginalValue == _menuBoardDescriptionTextValue);
        }

        [Fact]
        public void Build_TypeChangeMade_ReturnsItem()
        {
            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItems.Add(originalItem);

            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();

            //Make change from original to trigger result to be built.
            synchronizedItem.Type = Item.ItemType.Modifier;
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            True(menuSyncRunResults.Count == 1);
            True(menuSyncRunResults[0].POSID == _POSId);
            True(menuSyncRunResults[0].Type == Enumerations.FieldType.ItemType);
            True(menuSyncRunResults[0].NewValue == "Modifier");
            True(menuSyncRunResults[0].OriginalValue == "Item");
        }

        [Fact]
        public void Build_TypeChangeMade_ReturnsModifier()
        {
            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItem.Type = Item.ItemType.Modifier;
            originalItems.Add(originalItem);

            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();

            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            True(menuSyncRunResults.Count == 1);
            True(menuSyncRunResults[0].POSID == _POSId);
            True(menuSyncRunResults[0].Type == Enumerations.FieldType.ItemType);
            True(menuSyncRunResults[0].NewValue == "Item");
            True(menuSyncRunResults[0].OriginalValue == "Modifier");
        }

        [Fact]
        public void Build_TypeNotDefined_ReturnsItem()
        {
            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItem.Type = Item.ItemType.Modifier;
            originalItems.Add(originalItem);

            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();
            synchronizedItem.Type = null;

            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            True(menuSyncRunResults.Count == 1);
            True(menuSyncRunResults[0].POSID == _POSId);
            True(menuSyncRunResults[0].Type == Enumerations.FieldType.ItemType);
            True(menuSyncRunResults[0].NewValue == "Item");
            True(menuSyncRunResults[0].OriginalValue == "Modifier");
        }

        [Fact]
        public void Build_AllUpdateChangesMade_ReturnsCorrectChangesCount()
        {
            List<OriginalItem> originalItems = new List<OriginalItem>();
            OriginalItem originalItem = BuildUpdateOriginalItem();
            originalItems.Add(originalItem);

            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardUpdateItem();

            //Make change from original to trigger result to be built.
            synchronizedItem.Texts[Text.TextType.POSText][_language].ItemText = Guid.NewGuid().ToString();
            synchronizedItem.Texts[Text.TextType.ReceiptText][_language].ItemText = Guid.NewGuid().ToString();
            synchronizedItem.Texts[Text.TextType.ButtonText][_language].ItemText = Guid.NewGuid().ToString();
            synchronizedItem.IsEnabled = false;
            synchronizedItem.GetFirstPrice().ItemPrice = 1.99m;
            synchronizedItem.Type = Item.ItemType.Modifier;
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());

            //All of the items settings for an update should show as changed
            //IsEnabled, ItemPrice, POSText, ReceiptText, ButtonText
            True(menuSyncRunResults.Count == 6);
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsCorrectChangesCount()
        {
            List<OriginalItem> originalItems = new List<OriginalItem>();
            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardNewItem();
            AddAllNutritionToItem(synchronizedItem);
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());

            //All of the item settings should show as changed because it is a new item.
            //IsEnabled, ItemPrice, ButtonText, Description, KitchenText, MenuBoardDescription, MenuBoardText, POSText, ReceiptText
            True(menuSyncRunResults.Count == 22);
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsIsEnabledChange()
        {
            List<OriginalItem> originalItems = new List<OriginalItem>();
            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardNewItem();
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            List<MenuSyncRunResult> menuSyncRunResultsEnabled = menuSyncRunResults.Where(x => x.Type == Enumerations.FieldType.IsEnabled).ToList();
            //Verify only one run result for FieldType.IsEnable was found and verify that the original and new values show as expected.
            True(menuSyncRunResultsEnabled.Count == 1);
            True(menuSyncRunResultsEnabled[0].NewValue == "True");
            True(menuSyncRunResultsEnabled[0].OriginalValue == string.Empty);
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsServingSizeChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.ServingSize, _servingSizeValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsCaloriesPerServingChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.CaloriesPerServing, _caloriesPerServingValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsTotalFatChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.TotalFat, _totalFatValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsSodiumChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.Sodium, _sodiumValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsTotalCarbohydratesChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.TotalCarbohydrates, _totalCarbohydratesValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsSugarChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.Sugar, _sugarValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsProteinChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.Protein, _proteinValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsSaturatedFatChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.SaturatedFat, _saturatedFatValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsTransFatChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.TransFat, _transFatValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsCholesterolChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.Cholesterol, _cholesterolValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsFiberChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.Fiber, _fiberValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsWellnessChange()
        {
            True(VerifyValueForNewItem(Enumerations.FieldType.Wellness, _wellnessValue, string.Empty));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsItemPriceChange()
        {
            List<OriginalItem> originalItems = new List<OriginalItem>();
            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardNewItem();
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            List<MenuSyncRunResult> menuSyncRunResultsEnabled = menuSyncRunResults.Where(x => x.Type == Enumerations.FieldType.ItemPrice).ToList();
            //Verify only one run result for FieldType.ItemPrice was found and verify that the original and new values show as expected.
            True(menuSyncRunResultsEnabled.Count == 1);
            True(menuSyncRunResultsEnabled[0].NewValue == _price.ToString());
            True(menuSyncRunResultsEnabled[0].OriginalValue == string.Empty);
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsButtonTextChange()
        {
            List<MenuSyncRunResult> menuSyncRunResults = BuildRunResultsForNewItem();
            True(VerifyNewTextValue(Enumerations.FieldType.ButtonText, _buttonTextValue, menuSyncRunResults));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsDescriptionTextChange()
        {
            List<MenuSyncRunResult> menuSyncRunResults = BuildRunResultsForNewItem();
            True(VerifyNewTextValue(Enumerations.FieldType.Description, _descriptionTextValue, menuSyncRunResults));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsKitchenTextChange()
        {
            List<MenuSyncRunResult> menuSyncRunResults = BuildRunResultsForNewItem();
            True(VerifyNewTextValue(Enumerations.FieldType.KitchenText, _kitchenTextValue, menuSyncRunResults));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsMenuBoardDescriptionChange()
        {
            List<MenuSyncRunResult> menuSyncRunResults = BuildRunResultsForNewItem();
            True(VerifyNewTextValue(Enumerations.FieldType.MenuBoardDescription, _menuBoardDescriptionTextValue, menuSyncRunResults));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsMenuBoardTextChange()
        {
            List<MenuSyncRunResult> menuSyncRunResults = BuildRunResultsForNewItem();
            True(VerifyNewTextValue(Enumerations.FieldType.MenuBoardText, _menuBoardTextValue, menuSyncRunResults));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsPOSTextChange()
        {
            List<MenuSyncRunResult> menuSyncRunResults = BuildRunResultsForNewItem();
            True(VerifyNewTextValue(Enumerations.FieldType.POSText, _posTextValue, menuSyncRunResults));
        }

        [Fact]
        public void Build_InsertNewItem_ReturnsReceiptTextChange()
        {
            List<MenuSyncRunResult> menuSyncRunResults = BuildRunResultsForNewItem();
            True(VerifyNewTextValue(Enumerations.FieldType.ReceiptText, _receiptTextValue, menuSyncRunResults));
        }

        private bool VerifyValueForNewItem(Enumerations.FieldType fieldType, string expectedNewValue, string expectedOriginalValue)
        {
            List<OriginalItem> originalItems = new List<OriginalItem>();
            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardNewItem();
            AddAllNutritionToItem(synchronizedItem);
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            List<MenuSyncRunResult> menuSyncRunResultsEnabled = menuSyncRunResults.Where(x => x.Type == fieldType).ToList();
            //Verify only one run result for the field type was found and verify that the original and new values show as expected.

            return 
                menuSyncRunResultsEnabled.Count == 1 && 
                menuSyncRunResultsEnabled[0].NewValue == expectedNewValue && 
                menuSyncRunResultsEnabled[0].OriginalValue == expectedOriginalValue;
        }

        private bool VerifyNewTextValue(Enumerations.FieldType fieldType, string expectedValue, List<MenuSyncRunResult> menuSyncRunResults)
        {
            List<MenuSyncRunResult> menuSyncRunResultsForScenario = menuSyncRunResults.Where(x => x.Type == fieldType).ToList();
            return 
                menuSyncRunResultsForScenario.Count == 1 && 
                menuSyncRunResultsForScenario[0].NewValue == expectedValue.ToString() &&
                menuSyncRunResultsForScenario[0].OriginalValue == string.Empty;
        }

        private List<MenuSyncRunResult> BuildRunResultsForNewItem()
        {
            List<OriginalItem> originalItems = new List<OriginalItem>();
            List<Item> synchronizedItems = new List<Item>();
            Item synchronizedItem = BuildStandardNewItem();
            synchronizedItems.Add(synchronizedItem);

            List<MenuSyncRunResult> menuSyncRunResults = _menuSyncRunResult.Build(synchronizedItems, originalItems, new List<SynchronizationItem>());
            return menuSyncRunResults;
        }

        private Item BuildStandardUpdateItem()
        {
            OrderProcess.OrderProcess orderProcess = new OrderProcess.OrderProcess();
            
            Price price = new Price(orderProcess)
            {
                ItemPrice = _price,
                Name = "Default"
            };

            PriceCollection priceCollection = new PriceCollection(orderProcess);
            priceCollection.AddPrice(price);
            
            Item item = new Item(orderProcess);
            SetupTextOnItem(item, orderProcess, Text.TextType.ButtonText, _buttonTextValue);
            SetupTextOnItem(item, orderProcess, Text.TextType.ReceiptText, _receiptTextValue);
            SetupTextOnItem(item, orderProcess, Text.TextType.POSText, _posTextValue);
            SetupTextOnItem(item, orderProcess, Text.TextType.Description, _descriptionTextValue);
            SetupTextOnItem(item, orderProcess, Text.TextType.MenuBoardDescription, _menuBoardDescriptionTextValue);

            item.POSId = _POSId;
            item.IsEnabled = true;
            item.Prices = priceCollection;
            item.Type = Item.ItemType.Item;

            return item;
        }

        private Item BuildStandardNewItem()
        {
            Item item = BuildStandardUpdateItem();
            SetupTextOnItem(item, item.ContainingOrderProcess, Text.TextType.KitchenText, _kitchenTextValue);
            SetupTextOnItem(item, item.ContainingOrderProcess, Text.TextType.MenuBoardText, _menuBoardTextValue);

            return item;
        }

        private void AddAllNutritionToItem(Item item)
        {
            AddNutritionAttribute(item, NutritionalInfoType.ServingSize, _servingSizeValue);
            AddNutritionAttribute(item, NutritionalInfoType.CaloriesPerServing, _caloriesPerServingValue);
            AddNutritionAttribute(item, NutritionalInfoType.TotalFat, _totalFatValue);
            AddNutritionAttribute(item, NutritionalInfoType.Sodium, _sodiumValue);
            AddNutritionAttribute(item, NutritionalInfoType.TotalCarbohydrates, _totalCarbohydratesValue);
            AddNutritionAttribute(item, NutritionalInfoType.Sugar, _sugarValue);
            AddNutritionAttribute(item, NutritionalInfoType.Protein, _proteinValue);
            AddNutritionAttribute(item, NutritionalInfoType.SaturatedFat, _saturatedFatValue);
            AddNutritionAttribute(item, NutritionalInfoType.TransFat, _transFatValue);
            AddNutritionAttribute(item, NutritionalInfoType.Cholesterol, _cholesterolValue);
            AddNutritionAttribute(item, NutritionalInfoType.Fiber, _fiberValue);
            AddNutritionAttribute(item, NutritionalInfoType.Wellness, _wellnessValue);
        }

        private void AddNutritionAttribute(Item item, NutritionalInfoType nutritionalInfoType, string value)
        {
            OrderProcess.Item.Attribute attribute = new OrderProcess.Item.Attribute(item.ContainingOrderProcess, item)
            {
                Value = value
            };
            string key = Enum.GetName(typeof(NutritionalInfoType), nutritionalInfoType);
            item.Attributes.Add(key, attribute);
        }

        private OriginalItem BuildUpdateOriginalItem()
        {
            Dictionary<Text.TextType, string> texts = new Dictionary<Text.TextType, string>
            {
                { Text.TextType.ButtonText, _buttonTextValue },
                { Text.TextType.ReceiptText, _receiptTextValue },
                { Text.TextType.POSText, _posTextValue },
                { Text.TextType.Description, _descriptionTextValue },
                { Text.TextType.MenuBoardDescription, _menuBoardDescriptionTextValue }
            };

            OriginalItem originalItem = new OriginalItem
            {
                IsEnabled = true,
                Price = _price,
                POSId = _POSId,
                Texts = texts,
                Type = Item.ItemType.Item
            };
            return originalItem;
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
