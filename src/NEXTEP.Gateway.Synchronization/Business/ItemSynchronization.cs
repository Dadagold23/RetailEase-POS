using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Model;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to build/update items for synchronization.
    /// </summary>
    public class ItemSynchronization
    {
        /// <summary>
        /// Build new item using synchronizationItem.
        /// 
        /// For add, we will set all texts to be the synchronization item text.
        /// </summary>
        /// <param name="synchronizationItem"></param>
        /// <param name="orderProcess"></param>
        /// <returns></returns>
        public Item BuildNewItem(SynchronizationItem synchronizationItem, OrderProcess.OrderProcess orderProcess)
        {
            Item item = null;
            
            //An item has to have text, otherwise it is not a valid item.
            if (!string.IsNullOrEmpty(synchronizationItem.Text))
            {
                item = new Item(orderProcess)
                {
                    POSId = synchronizationItem.POSID,
                    IsEnabled = synchronizationItem.IsEnabled,
                    Identifier = synchronizationItem.POSID,
                    Type = synchronizationItem.Type ?? Item.ItemType.Item,
                    DayPart = "Always" //default for new items
                };

                item.GetFirstPrice().ItemPrice = synchronizationItem.Price;

                AddTextToItem(synchronizationItem.Text, item, Text.TextType.ButtonText);
                AddTextToItem(synchronizationItem.Text, item, Text.TextType.KitchenText);
                
                AddTextToItem(synchronizationItem.Text, item, Text.TextType.MenuBoardText);
                AddTextToItem(synchronizationItem.Text, item, Text.TextType.POSText);
                AddTextToItem(synchronizationItem.Text, item, Text.TextType.ReceiptText);

                if (!string.IsNullOrEmpty(synchronizationItem.Description))
                {
                    AddTextToItem(synchronizationItem.Description, item, Text.TextType.Description);
                    AddTextToItem(synchronizationItem.Description, item, Text.TextType.MenuBoardDescription);
                }
                else
                {
                    AddTextToItem(synchronizationItem.Text, item, Text.TextType.Description);
                    AddTextToItem(synchronizationItem.Text, item, Text.TextType.MenuBoardDescription);
                }

                AddNutritionToItem(synchronizationItem, item);

                SaveUPCOnItem(synchronizationItem, item);

                AddRecipeToItem(synchronizationItem, item);

                //1. Add image to the theme
                //2. Add image to the item
            }
            
            return item;
        }

        /// <summary>
        /// Update item with settings from synchronization item.
        /// 
        /// For updates, we will update the ButtonText, ReceiptText, and POSText.
        /// If the description is set, we will set the Description and MenuBoardDescription to the value.
        /// </summary>
        /// <param name="synchronizationItem"></param>
        /// <param name="item"></param>
        /// <param name="thirdPartyMenuSyncSettings"></param>
        public void UpdateItem(SynchronizationItem synchronizationItem, Item item, ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings)
        {
            if (!synchronizationItem.DisabledDueToSync)
            {
                if (thirdPartyMenuSyncSettings.SyncText)
                {
                    if (!string.IsNullOrEmpty(synchronizationItem.Text))
                    {
                        SetTextsForItem(item, synchronizationItem.Text, Text.TextType.ButtonText);
                        SetTextsForItem(item, synchronizationItem.Text, Text.TextType.ReceiptText);
                        SetTextsForItem(item, synchronizationItem.Text, Text.TextType.POSText);
                    }

                    if (!string.IsNullOrEmpty(synchronizationItem.Description))
                    {
                        SetTextsForItem(item, synchronizationItem.Description, Text.TextType.Description);
                        SetTextsForItem(item, synchronizationItem.Description, Text.TextType.MenuBoardDescription);
                    }
                }
                if (thirdPartyMenuSyncSettings.SyncItemOnOff)
                {
                    item.IsEnabled = synchronizationItem.IsEnabled;
                }
                if (thirdPartyMenuSyncSettings.SyncPrices)
                {
                    item.GetFirstPrice().ItemPrice = synchronizationItem.Price;
                }
                if (thirdPartyMenuSyncSettings.SyncNutrition)
                {
                    UpdateNutritionOnItem(synchronizationItem, item);
                }

                SaveUPCOnItem(synchronizationItem, item);

                if (string.IsNullOrEmpty(item.DayPart))
                {
                    item.DayPart = "Always";
                }

                //If synchronizationItem.Type is not supplied, default to be ItemType.Item
                item.Type = synchronizationItem.Type ?? Item.ItemType.Item;

                UpdateRecipeOnItem(synchronizationItem, item);
            }
            else
            {
                //If this item is being disabled due to the ShouldDisableItemsNotProvidedBySync setting, the
                //only thing we want to change on the item is it's enabled value.
                item.IsEnabled = false;
            }
        }

        private void SaveUPCOnItem(SynchronizationItem synchronizationItem, Item item)
        {
            string upcAlias = "upc";

            if (!string.IsNullOrEmpty(synchronizationItem.UPC))
            {
                if (item.Attributes != null && item.Attributes.ContainsKey(upcAlias))
                {
                    //the UPC attribute exists. We will replace the existing value with the
                    //synchronization item's UPC value.
                    item.UpdateAttribute(upcAlias, synchronizationItem.UPC);
                }
                else
                {
                    //the UPC attribute did not exist. We are adding a new UPC Attribute.
                    Attribute attribute = new Attribute(item.ContainingOrderProcess, item)
                    {
                        Value = synchronizationItem.UPC,
                        Name = upcAlias.ToUpper()
                    };
                    item.Attributes.Add(upcAlias, attribute);
                }
            }
        }

        private void UpdateNutritionOnItem(SynchronizationItem synchronizationItem, Item item)
        {
            if (synchronizationItem.Nutrition != null)
            {
                foreach (KeyValuePair<NutritionalInfoType, string> nutritionEntry in synchronizationItem.Nutrition)
                {
                    if (item.Attributes.ContainsKey(nutritionEntry.Key.ToString().ToLower()))
                    {
                        Attribute attribute = item.GetAttribute(GetNutritionNameFromType(nutritionEntry.Key));
                        attribute.Value = nutritionEntry.Value;
                    }
                    else
                    {
                        Attribute attribute = new Attribute(item.ContainingOrderProcess, item)
                        {
                            Name = GetNutritionNameFromType(nutritionEntry.Key),
                            Value = nutritionEntry.Value,
                            NutritionalInfoId = (int)nutritionEntry.Key
                        };
                        item.Attributes.Add(attribute.Name, attribute);
                    }
                }
            }
        }

        private void AddNutritionToItem(SynchronizationItem synchronizationItem, Item item)
        {
            if (synchronizationItem.Nutrition != null)
            {
                foreach (KeyValuePair<NutritionalInfoType, string> nutritionEntry in synchronizationItem.Nutrition)
                {
                    Attribute attribute = new Attribute(item.ContainingOrderProcess, item)
                    {
                        Name = GetNutritionNameFromType(nutritionEntry.Key),
                        Value = nutritionEntry.Value,
                        NutritionalInfoId = (int)nutritionEntry.Key
                    };
                    item.Attributes.Add(attribute.Name, attribute);
                }
            }
        }

        private string GetNutritionNameFromType(NutritionalInfoType nutritionalInfoType)
        {
            string nutritionName = string.Empty;

            switch (nutritionalInfoType)
            {
                case NutritionalInfoType.CaloriesPerServing:
                    nutritionName = "CaloriesPerServing";
                    break;
                case NutritionalInfoType.Cholesterol:
                    nutritionName = "Cholesterol";
                    break;
                case NutritionalInfoType.Fiber:
                    nutritionName = "Fiber";
                    break;
                case NutritionalInfoType.Protein:
                    nutritionName = "Protein";
                    break;
                case NutritionalInfoType.SaturatedFat:
                    nutritionName = "SaturatedFat";
                    break;
                case NutritionalInfoType.ServingSize:
                    nutritionName = "ServingSize";
                    break;
                case NutritionalInfoType.Sodium:
                    nutritionName = "Sodium";
                    break;
                case NutritionalInfoType.Sugar:
                    nutritionName = "Sugar";
                    break;
                case NutritionalInfoType.TotalCarbohydrates:
                    nutritionName = "TotalCarbohydrates";
                    break;
                case NutritionalInfoType.TotalFat:
                    nutritionName = "TotalFat";
                    break;
                case NutritionalInfoType.TransFat:
                    nutritionName = "TransFat";
                    break;
                case NutritionalInfoType.Wellness:
                    nutritionName = "Wellness";
                    break;
            }
            return nutritionName;
        }

        private void AddTextToItem(string textValue, Item item, Text.TextType textType)
        {
            string languageId = "English";
            SortedDictionary<string, Text> textLang = new SortedDictionary<string, Text>();
            item.Texts.Add(textType, textLang);
            textLang = item.Texts[textType];

            Text text = new Text(item.ContainingOrderProcess)
            {
                Type = textType,
                LanguageId = languageId,
                ItemText = textValue
            };
            textLang.Add(languageId, text);
        }

        //For the initial implementation, we are only updating English language text.
        private void SetTextsForItem(Item item, string textValue, Text.TextType textType)
        {
            string language = "English";

            if (item.Texts.ContainsKey(textType) && item.Texts[textType].ContainsKey(language))
            {
                item.Texts[textType][language].ItemText = textValue;
            }
        }

        private void AddRecipeToItem(SynchronizationItem synchronizationItem, Item item)
        {
            if (synchronizationItem.Recipe != null)
            {
                foreach (string recipeItem in synchronizationItem.Recipe)
                {
                    Recipe recipe = new Recipe(item.ContainingOrderProcess, item)
                    {
                        ItemIdentifier = recipeItem
                    };
                    item.Recipies.Add(recipe.ItemIdentifier, recipe);
                }
            }
        }

        private void UpdateRecipeOnItem(SynchronizationItem synchronizationItem, Item item)
        {
            if (synchronizationItem.Recipe != null)
            {
                List<string> syncedRecipeItems = new List<string>();
                foreach (string recipeItem in synchronizationItem.Recipe)
                {
                    if (!item.Recipies.ContainsKey(recipeItem))
                    {
                        Recipe recipe = new Recipe(item.ContainingOrderProcess, item)
                        {
                            ItemIdentifier = recipeItem
                        };
                        item.Recipies.Add(recipe.ItemIdentifier, recipe);
                    }
                    // track the recipe items added from sync
                    syncedRecipeItems.Add(recipeItem);
                }

                if (syncedRecipeItems.Count > 0)
                {
                    // existing items could have outdated recipe items, clear recipe items that were not contained in synced item recipe
                    ClearExistingItemRecipe(item, syncedRecipeItems);
                }
            }
        }

        /// <summary>
        /// Clear out pre-existing recipe items, if a new recipe is being synced. Only do this for sync items that include a recipe 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="syncedRecipeItems"></param>
        private void ClearExistingItemRecipe(Item item, List<string> syncedRecipeItems)
        {
            List<string> currentRecipeItems = new List<string>();
            SortedDictionary<string, Recipe> currentRecipe = item.Recipies;
            // add the current recipe items to a List. removing the old recipe items using the KeyValuePair will cause an enumeration error
            foreach (KeyValuePair<string, Recipe> recipeItem in currentRecipe)
            {
                currentRecipeItems.Add(recipeItem.Key);
            }

            foreach (string recipeItem in currentRecipeItems)
            {
                // remove the recipe item if it does not exist in the synced recipe list
                if (!syncedRecipeItems.Contains(recipeItem))
                {
                    item.RemoveRecipe(recipeItem);
                }
            }
        }
    }
}