using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Model;
using System.Collections.Generic;
using System.Linq;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to build/update items for synchronization.
    /// </summary>
    public class ItemsBeforeSynchronization
    {
        private readonly string language = "English";

        /// <summary>
        /// Build collection of item before sync run to allow logging of sync run results.
        /// </summary>
        /// <param name="orderProcessBeforeSynchronization"></param>
        /// <param name="synchronizationItems"></param>
        /// <returns></returns>
        public List<OriginalItem> Build(OrderProcess.OrderProcess orderProcessBeforeSynchronization, List<SynchronizationItem> synchronizationItems)
        {
            List<OriginalItem> itemsBeforeSynchronization = new List<OriginalItem>();

            foreach (SynchronizationItem synchronizationItem in synchronizationItems)
            {
                if (string.IsNullOrEmpty(synchronizationItem.POSID))
                {
                    continue;
                }

                Item itemBeforeChanges = orderProcessBeforeSynchronization.Items.FindItemRecursive(synchronizationItem.POSID);

                if (itemBeforeChanges != null)
                {
                    Dictionary<Text.TextType, string> texts = new Dictionary<Text.TextType, string>();
                    texts.Add(Text.TextType.ButtonText, GetTextValue(itemBeforeChanges, Text.TextType.ButtonText));
                    texts.Add(Text.TextType.Description, GetTextValue(itemBeforeChanges, Text.TextType.Description));
                    texts.Add(Text.TextType.KitchenText, GetTextValue(itemBeforeChanges, Text.TextType.KitchenText));
                    texts.Add(Text.TextType.MenuBoardDescription, GetTextValue(itemBeforeChanges, Text.TextType.MenuBoardDescription));
                    texts.Add(Text.TextType.MenuBoardText, GetTextValue(itemBeforeChanges, Text.TextType.MenuBoardText));
                    texts.Add(Text.TextType.POSText, GetTextValue(itemBeforeChanges, Text.TextType.POSText));
                    texts.Add(Text.TextType.ReceiptText, GetTextValue(itemBeforeChanges, Text.TextType.ReceiptText));

                    OriginalItem originalItem = new OriginalItem
                    {
                        POSId = itemBeforeChanges.POSId,
                        Price = itemBeforeChanges.GetFirstPrice().ItemPrice,
                        Texts = texts,
                        IsEnabled = itemBeforeChanges.IsEnabled,
                        Type = itemBeforeChanges.Type,
                        Nutrition = itemBeforeChanges.Attributes.Where(x => IsNutritionAttribute(x.Value.Name))
                                                                .Select(o => new KeyValuePair<string, string>(o.Key, o.Value.Value)).ToList() 
                                                                ?? new List<KeyValuePair<string, string>>(),
                        ButtonImageFilename = ItemImageFilename.Get(itemBeforeChanges, Media.MediaType.ButtonImage)
                    };

                    string val = itemBeforeChanges.GetValueForAttribute("UPC");
                    if (!string.IsNullOrEmpty(val))
                    {
                        originalItem.UPC = val;
                    }
                    
                    SortedDictionary<string, Recipe> originalRecipe = itemBeforeChanges.Recipies;
                    if (originalRecipe.Count > 0)
                    {
                        originalItem.RecipeItems = new List<string>();
                        foreach (KeyValuePair<string, Recipe> recipeItem in originalRecipe)
                        {
                            originalItem.RecipeItems.Add(recipeItem.Key);
                        }
                    }
                     
                    itemsBeforeSynchronization.Add(originalItem);
                }
            }

            return itemsBeforeSynchronization;
        }

        private bool IsNutritionAttribute(string attributeName)
        {
            return attributeName == "CaloriesPerServing" || attributeName == "Cholesterol" || attributeName == "Fiber" || attributeName == "Protein" ||
                   attributeName == "SaturatedFat" || attributeName == "ServingSize" || attributeName == "Sodium" || attributeName == "Sugar" ||
                   attributeName == "TotalCarbohydrates" || attributeName == "TotalFat" || attributeName == "TransFat" || attributeName == "Wellness";
            }

        private string GetTextValue(Item itemBeforeChanges, Text.TextType textType)
        {
            string value = string.Empty;
            if (itemBeforeChanges != null && itemBeforeChanges.Texts.ContainsKey(textType) && itemBeforeChanges.Texts[textType].ContainsKey(language))
            {
                value = itemBeforeChanges.Texts[textType][language].ItemText;
            }
            return value;
        }
        
}
}