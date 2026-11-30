using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Enumerations;
using NEXTEP.Gateway.Synchronization.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to construct list of menu sync run results.
    /// </summary>
    public class MenuSyncRunResults
    {
        private readonly string language = "English";
        private string upc = "upc";

        /// <summary>
        /// Helper method to construct list of differences between existing and new item.
        /// </summary>
        /// <param name="synchronizedItems"></param>
        /// <param name="itemsBeforeSynchronization"></param>
        /// <param name="synchronizationItemsDisabledDueToSync"></param>
        /// <returns></returns>
        public List<MenuSyncRunResult> Build(List<Item> synchronizedItems, List<OriginalItem> itemsBeforeSynchronization, List<SynchronizationItem> synchronizationItemsDisabledDueToSync)
        {
            List<MenuSyncRunResult> menuSyncRunResults = new List<MenuSyncRunResult>();
            foreach (Item synchronizedItem in synchronizedItems)
            {
                OriginalItem originalItem = itemsBeforeSynchronization.Where(x => x.POSId == synchronizedItem.POSId).FirstOrDefault();

                if (originalItem != null)
                {
                    SynchronizationItem synchronizationItem = synchronizationItemsDisabledDueToSync.Where(x => x.POSID == originalItem.POSId).FirstOrDefault();
                    BuildResultsForUpdate(menuSyncRunResults, synchronizedItem, originalItem, synchronizationItem);
                }
                else
                {
                    BuildResultsForAdd(menuSyncRunResults, synchronizedItem);
                }
            }

            return menuSyncRunResults;
        }

        private void BuildResultsForUpdate(List<MenuSyncRunResult> menuSyncRunResults, Item synchronizedItem, OriginalItem originalItem, SynchronizationItem synchronizationItem)
        {
            if (synchronizationItem != null && synchronizationItem.DisabledDueToSync)
            {
                MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                {
                    POSID = originalItem.POSId,
                    Type = FieldType.IsEnabled,
                    OriginalValue = originalItem.IsEnabled.ToString(),
                    NewValue = false.ToString()
                };
                menuSyncRunResults.Add(menuSyncRunResult);
            }
            else
            {
                //this was an update
                //log differences between: IsEnabled, Price, ButtonText, ReceiptText, POSText, Nutrition
                if (originalItem.IsEnabled != synchronizedItem.IsEnabled)
                {
                    MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                    {
                        POSID = originalItem.POSId,
                        Type = FieldType.IsEnabled,
                        OriginalValue = originalItem.IsEnabled.ToString(),
                        NewValue = synchronizedItem.IsEnabled.ToString()
                    };
                    menuSyncRunResults.Add(menuSyncRunResult);
                }

                if (originalItem.Price != synchronizedItem.GetFirstPrice().ItemPrice)
                {
                    MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                    {
                        POSID = originalItem.POSId,
                        Type = FieldType.ItemPrice,
                        OriginalValue = originalItem.Price.HasValue ? originalItem.Price.Value.ToString() : string.Empty,
                        NewValue = synchronizedItem.Prices.GetFirstPrice().ItemPrice.HasValue ? synchronizedItem.Prices.GetFirstPrice().ItemPrice.ToString() : string.Empty
                    };
                    menuSyncRunResults.Add(menuSyncRunResult);
                }

                if (originalItem.Type != synchronizedItem.Type)
                {
                    MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                    {
                        POSID = originalItem.POSId,
                        Type = FieldType.ItemType,
                        OriginalValue = GetType(originalItem.Type),
                        //We have a business rule to default ItemType to be Item if no ItemType is provided. If for unexpected reason it is not defined,
                        //show an empty string for the new value.
                        NewValue = GetType(synchronizedItem.Type)
                    };
                    menuSyncRunResults.Add(menuSyncRunResult);
                }

                CompareValue(Text.TextType.ButtonText, originalItem, synchronizedItem, menuSyncRunResults);
                CompareValue(Text.TextType.ReceiptText, originalItem, synchronizedItem, menuSyncRunResults);
                CompareValue(Text.TextType.POSText, originalItem, synchronizedItem, menuSyncRunResults);
                CompareValue(Text.TextType.Description, originalItem, synchronizedItem, menuSyncRunResults);
                CompareValue(Text.TextType.MenuBoardDescription, originalItem, synchronizedItem, menuSyncRunResults);

                CompareNutrition(originalItem, synchronizedItem, menuSyncRunResults);

                CompareUPC(originalItem, synchronizedItem, menuSyncRunResults);
                CompareButtonImage(originalItem, synchronizedItem, menuSyncRunResults);
                CompareRecipe(originalItem, synchronizedItem, menuSyncRunResults);
            }
        }

        private void CompareRecipe(OriginalItem originalItem, Item synchronizedItem, List<MenuSyncRunResult> menuSyncRunResults)
        {
            // check for newly synced recipe items
            foreach (KeyValuePair<string, Recipe> recipeItemId in synchronizedItem.Recipies)
            {
                if (originalItem.RecipeItems == null || !originalItem.RecipeItems.Contains(recipeItemId.Key))
                {
                    MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                    {
                        POSID = originalItem.POSId,
                        Type = FieldType.RecipeItemId,
                        OriginalValue = string.Empty,
                        NewValue = recipeItemId.Key
                    };
                    menuSyncRunResults.Add(menuSyncRunResult);
                }
            }

            // check for original recipe items that were removed
            if (originalItem.RecipeItems != null && originalItem.RecipeItems.Count > 0)
            {
                foreach (string originalRecipeItem in originalItem.RecipeItems)
                {
                    if (!synchronizedItem.Recipies.ContainsKey(originalRecipeItem))
                    {
                        MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                        {
                            POSID = originalItem.POSId,
                            Type = FieldType.RecipeItemId,
                            OriginalValue = originalRecipeItem,
                            NewValue = string.Empty
                        };
                        menuSyncRunResults.Add(menuSyncRunResult);
                    }
                }
            }
        }

        private void CompareButtonImage(OriginalItem originalItem, Item synchronizedItem, List<MenuSyncRunResult> menuSyncRunResults)
        {
            string originalButtonImageFilename = string.IsNullOrEmpty(originalItem.ButtonImageFilename) ? string.Empty : originalItem.ButtonImageFilename;
            string synchronizedButtonImageFilename = ItemImageFilename.Get(synchronizedItem, Media.MediaType.ButtonImage);
            if (originalButtonImageFilename != synchronizedButtonImageFilename)
            {
                MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                {
                    POSID = originalItem.POSId,
                    Type = FieldType.ButtonImage,
                    OriginalValue = originalButtonImageFilename,
                    NewValue = synchronizedButtonImageFilename
                };
                menuSyncRunResults.Add(menuSyncRunResult);
            }
        }

        private void CompareUPC(OriginalItem originalItem, Item synchronizedItem, List<MenuSyncRunResult> menuSyncRunResults)
        {
            string upcAttributeValue = string.Empty;
            if (synchronizedItem.Attributes.ContainsKey(upc))
            {
                upcAttributeValue = synchronizedItem.Attributes[upc].Value;
            }
            if (!string.IsNullOrEmpty(upcAttributeValue) && originalItem.UPC != upcAttributeValue)
            {
                MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                {
                    POSID = originalItem.POSId,
                    Type = FieldType.UPC,
                    OriginalValue = originalItem.UPC,
                    NewValue = synchronizedItem.Attributes[upc].Value
                };
                menuSyncRunResults.Add(menuSyncRunResult);
            }
        }

        private void CompareNutrition(OriginalItem originalItem, Item synchronizedItem, List<MenuSyncRunResult> menuSyncRunResults)
        {
            foreach (string name in Enum.GetNames(typeof(NutritionalInfoType)))
            {
                KeyValuePair<string, string>? original = originalItem.Nutrition?.Where(x => x.Key == name.ToLower()).FirstOrDefault();

                KeyValuePair<string, OrderProcess.Item.Attribute> afterChanges = synchronizedItem.Attributes.Where(x => x.Key == name.ToLower()).FirstOrDefault();

                if (original?.Value != afterChanges.Value?.Value)
                {
                    MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                    {
                        POSID = originalItem.POSId,
                        Type = GetNutritionFieldType(name),
                        OriginalValue = original?.Value ?? string.Empty,
                        NewValue = afterChanges.Value?.Value ?? string.Empty
                    };
                    menuSyncRunResults.Add(menuSyncRunResult);
                }
            }
        }

        private FieldType GetNutritionFieldType(string name)
        {
            //TODO check if name is not found
            FieldType fieldType = (FieldType)Enum.Parse(typeof(FieldType), name);
            return fieldType;
        }

        private void BuildResultsForAdd(List<MenuSyncRunResult> menuSyncRunResults, Item synchronizedItem)
        {
            //This is an add. All fields will show as changed.
            MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
            {
                POSID = synchronizedItem.POSId,
                Type = FieldType.IsEnabled,
                OriginalValue = string.Empty,
                NewValue = synchronizedItem.IsEnabled.ToString()
            };
            menuSyncRunResults.Add(menuSyncRunResult);

            menuSyncRunResult = new MenuSyncRunResult
            {
                POSID = synchronizedItem.POSId,
                Type = FieldType.ItemPrice,
                OriginalValue = string.Empty,
                NewValue = synchronizedItem.Prices.GetFirstPrice().ItemPrice.ToString()
            };
            menuSyncRunResults.Add(menuSyncRunResult);

            menuSyncRunResult = new MenuSyncRunResult
            {
                POSID = synchronizedItem.POSId,
                Type = FieldType.ItemType,
                OriginalValue = string.Empty,
                //We have a business rule to default ItemType to be Item if no ItemType is provided. If for unexpected reason it is not defined,
                //show an empty string for the new value.
                NewValue = GetType(synchronizedItem.Type)
            };
            menuSyncRunResults.Add(menuSyncRunResult);

            menuSyncRunResults.Add(GetMenuSyncRunResultForNewText(Text.TextType.ButtonText, synchronizedItem));
            menuSyncRunResults.Add(GetMenuSyncRunResultForNewText(Text.TextType.Description, synchronizedItem));
            menuSyncRunResults.Add(GetMenuSyncRunResultForNewText(Text.TextType.KitchenText, synchronizedItem));
            menuSyncRunResults.Add(GetMenuSyncRunResultForNewText(Text.TextType.MenuBoardDescription, synchronizedItem));
            menuSyncRunResults.Add(GetMenuSyncRunResultForNewText(Text.TextType.MenuBoardText, synchronizedItem));
            menuSyncRunResults.Add(GetMenuSyncRunResultForNewText(Text.TextType.POSText, synchronizedItem));
            menuSyncRunResults.Add(GetMenuSyncRunResultForNewText(Text.TextType.ReceiptText, synchronizedItem));

            BuildSyncResultsForNutritionAdd(synchronizedItem, menuSyncRunResults);

            BuildSyncResultsForUPCAdd(synchronizedItem, menuSyncRunResults);
            BuildSyncResultsForImageAdd(synchronizedItem, menuSyncRunResults, Media.MediaType.ButtonImage);
            BuildSyncResultsForRecipe(synchronizedItem, menuSyncRunResults);
        }

        private void BuildSyncResultsForRecipe(Item synchronizedItem, List<MenuSyncRunResult> menuSyncRunResults)
        {
            // check for newly synced recipe items
            foreach (KeyValuePair<string, Recipe> recipeItemId in synchronizedItem.Recipies)
            {
                    MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                    {
                        POSID = synchronizedItem.POSId,
                        Type = FieldType.RecipeItemId,
                        OriginalValue = string.Empty,
                        NewValue = recipeItemId.Key
                    };
                    menuSyncRunResults.Add(menuSyncRunResult);
            }
        }

        private void BuildSyncResultsForImageAdd(Item synchronizedItem, List<MenuSyncRunResult> menuSyncRunResults, Media.MediaType mediaType)
        {
            string buttonImageFilename = ItemImageFilename.Get(synchronizedItem, mediaType);
            if (!string.IsNullOrEmpty(buttonImageFilename))
            {
                MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                {
                    POSID = synchronizedItem.POSId,
                    Type = FieldType.ButtonImage,
                    OriginalValue = string.Empty,
                    NewValue = buttonImageFilename
                };
                menuSyncRunResults.Add(menuSyncRunResult);
            }
        }

        private void BuildSyncResultsForUPCAdd(Item synchronizedItem, List<MenuSyncRunResult> menuSyncRunResults)
        {
            if (synchronizedItem.Attributes.ContainsKey(upc))
            {
                OrderProcess.Item.Attribute afterChanges = synchronizedItem.Attributes[upc];
                MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                {
                    POSID = synchronizedItem.POSId,
                    Type = FieldType.UPC,
                    OriginalValue = string.Empty,
                    NewValue = afterChanges.Value
                };
                menuSyncRunResults.Add(menuSyncRunResult);
            }
        }

        private void BuildSyncResultsForNutritionAdd(Item synchronizedItem, List<MenuSyncRunResult> menuSyncRunResults)
        {
            foreach (string name in Enum.GetNames(typeof(NutritionalInfoType)))
            {
                if (synchronizedItem.Attributes.ContainsKey(name))
                {
                    OrderProcess.Item.Attribute afterChanges = synchronizedItem.Attributes[name];
                    MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
                    {
                        POSID = synchronizedItem.POSId,
                        Type = GetNutritionFieldType(name),
                        OriginalValue = string.Empty,
                        NewValue = afterChanges.Value
                    };
                    menuSyncRunResults.Add(menuSyncRunResult);
                }
            }
        }

        private MenuSyncRunResult GetMenuSyncRunResultForNewText(Text.TextType textType, Item synchronizedItem)
        {
            string newValue = string.Empty;
            
            //Because this is called for a new item, the synchronized item should always contain the textType. Checking
            //to avoid unexpected issue.
            if (synchronizedItem.Texts.ContainsKey(textType) && synchronizedItem.Texts[textType].ContainsKey(language))
            {
                newValue = synchronizedItem.Texts[textType][language].ItemText;
            }

            MenuSyncRunResult menuSyncRunResult = new MenuSyncRunResult
            {
                POSID = synchronizedItem.POSId,
                Type = GetFieldTypeFromTextType(textType),
                OriginalValue = string.Empty,
                NewValue = newValue
            };
            return menuSyncRunResult;
        }

        private void CompareValue(Text.TextType textType, OriginalItem originalItem, Item synchronizedItem, List<MenuSyncRunResult> menuSyncRunResults)
        {

            MenuSyncRunResult? menuSyncRunResult = null;

            string originalItemText = GetOriginalItemText(textType, originalItem);
            string syncItemText = GetSynchronizedItemText(textType, synchronizedItem);
            if (originalItemText != syncItemText)
            {
                menuSyncRunResult = new MenuSyncRunResult
                {
                    POSID = originalItem.POSId,
                    Type = GetFieldTypeFromTextType(textType),
                    OriginalValue = originalItemText,
                    NewValue = syncItemText
                };
            }

            if (menuSyncRunResult.HasValue)
            {
                menuSyncRunResults.Add(menuSyncRunResult.Value);
            }
        }

        private string GetType(Item.ItemType? itemType)
        {
            return itemType.HasValue ? Enum.GetName(typeof(Item.ItemType), itemType.Value) : string.Empty;
        }

        private string GetOriginalItemText(Text.TextType textType, OriginalItem originalItem)
        {
            string originalTextValue = string.Empty;
            if(originalItem.Texts.ContainsKey(textType))
            {
                originalTextValue = originalItem.Texts[textType];
            }
            return originalTextValue;
        }

        private string GetSynchronizedItemText(Text.TextType textType, Item synchronizedItem)
        {
            string syncTextValue = string.Empty;
            if (synchronizedItem.Texts.ContainsKey(textType) && synchronizedItem.Texts[textType].ContainsKey(language))
            {
                syncTextValue = synchronizedItem.Texts[textType][language].ItemText;
            }
            return syncTextValue;
        }

        private FieldType GetFieldTypeFromTextType(Text.TextType textType)
        {
            FieldType fieldType;
            switch (textType)
            {
                case Text.TextType.ButtonText:
                    fieldType = FieldType.ButtonText;
                    break;
                case Text.TextType.Description:
                    fieldType = FieldType.Description;
                    break;
                case Text.TextType.KitchenText:
                    fieldType = FieldType.KitchenText;
                    break;
                case Text.TextType.MenuBoardDescription:
                    fieldType = FieldType.MenuBoardDescription;
                    break;
                case Text.TextType.MenuBoardText:
                    fieldType = FieldType.MenuBoardText;
                    break;
                case Text.TextType.POSText:
                    fieldType = FieldType.POSText;
                    break;
                case Text.TextType.ReceiptText:
                    fieldType = FieldType.ReceiptText;
                    break;
                default:
                    fieldType = FieldType.Undefined;
                    break;
            }

            return fieldType;
        }
    }
}