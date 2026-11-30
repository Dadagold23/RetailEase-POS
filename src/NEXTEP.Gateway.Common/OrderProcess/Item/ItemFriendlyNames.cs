using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Gateway.OrderProcess.Item;

namespace NEXTEP.Gateway.Common
{
    public static class ItemFriendlyNames
    {
        public enum ItemField
        {
            Unknown,
            HideThisField,
            ParentItemClassId,
            ItemClassId,
            Price,
            Image,
            MenuBoardImage,
            UpsellFlag,
            Resolved,
            IsLookupOnly,
            POSId,
            ItemId,
            Identifier,
            MultiPriced,
            Prices,
            Category,
            SubCategory,
            Menuboardimage,
            ItemOrModifier,
            Daypart,
            Alcoholflag,
            Buildgroup,
            PrepTime,
            Upsellflag,
            Pound,
            Slice,
            Container,
            Quantity,
            Saleflag,
            Newflag,
            LookupOnly,
            UnitFlag,
            EmployeeOnlyFlag,
            DiscountFlag,
            ButtonText,
            POSText,
            ReceiptText,
            KitchenText,
            MenuBoardText,
            DescriptionText,
            RecipePosId,
            RecipeIdentifier,
            Item_Id,
            AttributeName,
            AttributeValue,
            Name,
            Value,
            UpsellPosId,
            SuggestedPosId,
            ClassId,
            UseQuantity,
            MenuBoardDescription,
            ItemType,
            Coupon,
            UPC
        }

        public enum FieldCategoryType
        {
            Unknown,
            Recipe,
            Attribute,
            Upsell,
            Suggested,
            Inventory,
        }

        enum TabType
        {
            Unknown,
            Detail,
            Recipe,
            Attribute,
            Text,
            Item,
            Inventory
        }

        public static string GetItemFriendlyName(string name, string fieldCategory)
        {
            ItemField itemField = GetItemField(name, fieldCategory);
            string friendlyName = name;

            switch (itemField)
            {
                case ItemField.Resolved:
                    break;
                case ItemField.ParentItemClassId:
                    friendlyName = "Category";
                    break;
                case ItemField.ItemClassId:
                    friendlyName = "Sub Category";
                    break;
                case ItemField.Price:
                    break;
                case ItemField.Image:
                    break;
                case ItemField.MenuBoardImage:
                    friendlyName = "Menu Board Image";
                    break;
                case ItemField.UpsellFlag:
                    friendlyName = "Upsell Item";
                    break;
                case ItemField.Buildgroup:
                    friendlyName = "Build Group";
                    break;
                case ItemField.Daypart:
                    friendlyName = "Day Part";
                    break;
                case ItemField.PrepTime:
                    friendlyName = "Prep Time";
                    break;
                case ItemField.LookupOnly:
                case ItemField.IsLookupOnly:
                    friendlyName = "Lookup Only";
                    break;
                case ItemField.Alcoholflag:
                    friendlyName = "Alcohol Flag";
                    break;
                case ItemField.Saleflag:
                    break;
                case ItemField.Newflag:
                    break;
                case ItemField.UnitFlag:
                    friendlyName = "Is Unit";
                    break;
                case ItemField.EmployeeOnlyFlag:
                    friendlyName = "Employee Only";
                    break;
                case ItemField.DiscountFlag:
                    friendlyName = "Discount Flag";
                    break;
                case ItemField.ButtonText:
                    friendlyName = "Button Text";
                    break;
                case ItemField.POSText:
                    friendlyName = "POS Text";
                    break;
                case ItemField.ReceiptText:
                    friendlyName = "Receipt Text";
                    break;
                case ItemField.KitchenText:
                    friendlyName = "Kitchen Text";
                    break;
                case ItemField.MenuBoardText:
                    friendlyName = "Menu Board Text";
                    break;
                case ItemField.DescriptionText:
                    friendlyName = "Description Text";
                    break;
                case ItemField.RecipePosId:
                    friendlyName = "Recipe Item POS Id";
                    break;
                case ItemField.RecipeIdentifier:
                    friendlyName = "Recipe Item Identifier";
                    break;
                case ItemField.AttributeName:
                    friendlyName = "Attribute Name";
                    break;
                case ItemField.AttributeValue:
                    friendlyName = "Attribute Value";
                    break;
                case ItemField.ClassId:
                    friendlyName = "Inventory Class Id.";
                    break;
                case ItemField.POSId:
                    friendlyName = "POSID";
                    break;
                case ItemField.Item_Id:
                    friendlyName = "Item Identifier";
                    break;
                case ItemField.UseQuantity:
                    friendlyName = "Use Quantity";
                    break;
                case ItemField.MenuBoardDescription:
                    friendlyName = "Menu Board Description";
                    break;
                case ItemField.ItemType:
                    friendlyName = "Item Type";
                    break;
                case ItemField.Coupon:
                    friendlyName = "Coupon";
                    break;
                case ItemField.HideThisField:
                    friendlyName = string.Empty;
                    break;
            }

            return friendlyName;
        }

        public static ItemField GetItemField(string name, string fieldCategory)
        {
            ItemField itemField;
            Enum.TryParse(name, true, out itemField);
            FieldCategoryType fieldCategoryType;
            Enum.TryParse(fieldCategory, true, out fieldCategoryType);

            itemField = fieldCategoryType == FieldCategoryType.Unknown
                ? itemField
                : ModifyItemFieldByCategory(itemField, fieldCategoryType);
            return itemField;
        }

        /// <summary>
        /// Return tab name that field belongs to
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="valueLocal"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string GetTabName(string tableName, string valueLocal, string name, bool nutrition = false, string friendlyName = null)
        {
            ItemField itemField;
            Enum.TryParse(name, true, out itemField);
            TabType tabType;

            Text.TextType textType;
            bool isTextType = Enum.TryParse(tableName, true, out textType);
            if (isTextType)
            {
                tabType = TabType.Text;
            }
            else
            {
                Enum.TryParse(tableName, true, out tabType);
            }

            string tabFriendlyName = tableName;

            switch (tabType)
            {
                case TabType.Detail:
                    tabFriendlyName = "DETAILS";
                    break;
                case TabType.Text:
                    tabFriendlyName = "TEXT";
                    break;
                case TabType.Recipe:
                    tabFriendlyName = tabType.ToString();
                    break;
                case TabType.Attribute:
                    string tempValueLocal = valueLocal.ToLower();
                    if (tempValueLocal.Contains("imageoverlay")) tempValueLocal = "imageOverlay";
                    switch (tempValueLocal)
                    {
                        case "automodifiers":
                            tabFriendlyName = "AUTO MODIFIERS";
                            break;
                        case "imageOverlay":
                            tabFriendlyName = "OVERLAYS";
                            break;
                        default:
                            //tab name will be displayed in attribute name field
                            tabFriendlyName = itemField == ItemField.Value ? string.Empty : "ATTRIBUTES";

                            break;
                    }
                    break;
                case TabType.Item:
                    if (itemField == ItemField.IsLookupOnly || itemField == ItemField.LookupOnly || itemField == ItemField.Price)
                    {
                        tabFriendlyName = "DETAILS";
                    }
                    else
                    {
                        tabFriendlyName = "INVENTORY";

                    }
                    break;
                case TabType.Inventory:
                    if (itemField == ItemField.ParentItemClassId || itemField == ItemField.ItemClassId)
                    {
                        tabFriendlyName = "DETAILS";
                    }
                    else
                    {
                        tabFriendlyName = "INVENTORY";
                    }
                    break;
            }

            if (nutrition)
            {
                tabFriendlyName = "NUTRITION";
            }

            if(itemField == ItemField.UPC)
            {
                tabFriendlyName = "UPC";
            }

            if(name == "AutoModifiers")
            {
                tabFriendlyName = "AUTOMODIFIERS";
            }

            if (name.Contains("imageoverlay"))
            {
                tabFriendlyName = "OVERLAY";
            }

            if (tableName == "PRICELEVEL" || tableName == "PRICETEXT")
            {
                tabFriendlyName = "DETAILS - Price Level";
            }

            if (friendlyName == "Category" || friendlyName == "Sub Category")
            {
                tabFriendlyName = "DETAILS";
            }
            
            return tabFriendlyName;
        }

        private static ItemField ModifyItemFieldByCategory(ItemField itemField, FieldCategoryType fieldCategoryType)
        {
            ItemField resolvedItemField = ItemField.Unknown;

            switch (fieldCategoryType)
            {
                case FieldCategoryType.Recipe:
                case FieldCategoryType.Upsell:
                case FieldCategoryType.Suggested:
                    {
                        if (itemField == ItemField.POSId) resolvedItemField = ItemField.POSId;
                        if (itemField == ItemField.Identifier) resolvedItemField = ItemField.HideThisField;
                        if (itemField == ItemField.Item_Id) resolvedItemField = ItemField.HideThisField;
                        break;
                    }
                case FieldCategoryType.Inventory:
                {
                        if (itemField == ItemField.ClassId) resolvedItemField = ItemField.ClassId;
                        if (itemField == ItemField.Item_Id) resolvedItemField = ItemField.HideThisField;
                        break;
                }
                case FieldCategoryType.Attribute:
                {
                    if (itemField == ItemField.Name) resolvedItemField = ItemField.AttributeName;
                    if (itemField == ItemField.Value) resolvedItemField = ItemField.AttributeValue;
                    if (itemField == ItemField.Item_Id) resolvedItemField = ItemField.HideThisField;
                    break;
                }
                default:
                    resolvedItemField = itemField;
                    break;
            }

            return resolvedItemField;
        }
    }
}
