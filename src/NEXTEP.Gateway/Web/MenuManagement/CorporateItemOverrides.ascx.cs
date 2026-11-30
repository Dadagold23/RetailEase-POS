using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common;
using NEXTEP.Gateway.OrderProcess.Item;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class CorporateItemOverrides : UserControl
    {
        public event EventHandler TriggerRefresh;

        //called from delete button
        protected void dgCorpItemDiffs_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.ToLower() == "deletecorpoverride")
            {
                string[] commandArgs = e.CommandArgument.ToString().Split(new string[] { "|@|" }, StringSplitOptions.None);
                string columnName = commandArgs[0];
                string tableName = commandArgs[1];
                string parentValue = commandArgs[2];
                string thisValue = commandArgs[3];
                string fieldFriendlyName = commandArgs[4];
                string languageId = commandArgs[5];
                string thisHiddenValue = commandArgs[6];
                string parentHiddenValue = commandArgs[7];
                DeleteCorporateItemField(columnName.ToLower(), tableName.ToLower(), parentValue, thisValue, fieldFriendlyName, languageId, thisHiddenValue, parentHiddenValue);
            }
        }

        private void DeleteCorporateItemField(string columnName, string tableName, string parentValue, string thisValue, string fieldFriendlyName, string languageId, string thisHiddenValue, string parentHiddenValue)
        {
            Item item = GetCurrentItem();
            switch (tableName)
            {
                case "item":
                case "detail":
                    UpdateItemDetail(item, columnName, tableName, parentValue, thisValue, fieldFriendlyName, languageId, thisHiddenValue, parentHiddenValue);
                    break;
                case "text":
                    break;
                case "buttontext":
                case "menuboardtext":
                case "menuboarddescription":
                case "postext":
                case "receipttext":
                case "kitchentext":
                case "description":
                    Text.TextType textType = GetTextType(tableName);
                    item.Texts[textType][languageId].ItemText = item.Parent.Texts[textType][languageId].ItemText;
                    break;
                case "automodifiers":
                    item.RemoveAutoModifier(thisValue);
                    break;
                case "suggested":
                    item.RemoveSuggestedMod(thisValue);
                    break;
                case "attribute":
                    //This Also Deletes Nutrition
                    item.RemoveAttribute(fieldFriendlyName);
                    break;
                case "recipe":
                    item.RemoveRecipe(fieldFriendlyName);
                    break;
                case "upsell":
                    item.RemoveUpsell(fieldFriendlyName);
                    break;
                case "pricelevel":
                    Price price = item.Prices[fieldFriendlyName]; 
                    price.ClearAllOverrides();
                    break;
                case "pricetext":
                    Price priceText = item.Prices[fieldFriendlyName];
                    priceText.SetText(languageId, string.Empty);
                    break;
                case "inventory":
                    Guid? inventoryClassId = null;
                    if (!string.IsNullOrWhiteSpace(parentHiddenValue))
                    {
                        inventoryClassId = new Guid(parentHiddenValue);
                    }
                    item.InventoryClassId = inventoryClassId;
                    break;
            }

            ////refresh ui after delete
            RadGrid rgItems = Parent.FindControl("rgItems") as RadGrid;
            rgItems?.Rebind();
            TriggerRefresh?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateItemDetail(Item item, string columnName, string tableName, string parentValue, string thisValue, string fieldFriendlyName, string languageId, string thisHiddenValue, string parentHiddenValue)
        {
            switch (columnName)
            {
                case "price":                    
                    PriceCollection prices = item.Prices;
                    Price price = prices.GetFirstPrice();
                    decimal? itemPrice = null;
                    if (!string.IsNullOrWhiteSpace(parentValue))
                    {
                        itemPrice = decimal.Parse(parentValue);
                    }
                    price.ItemPrice = itemPrice;
                    break;
                case "image":
                    item.Media[Media.MediaType.ButtonImage].FileName = parentValue;
                    break;
                case "menuboardimage":
                    item.Media[Media.MediaType.MenuBoardImage].FileName = parentValue;
                    break;
                case "coupon":
                    item.Media[Media.MediaType.CouponImage].FileName = parentValue;
                    break;
                case "itemtype":
                    Item.ItemType itemType = GetItemType(columnName);
                    item.Type = itemType;
                    break;
                case "buildgroup":
                    item.BuildGroup = parentValue;
                    break;
                case "daypart":
                    item.DayPart = parentValue;
                    break;
                case "islookuponly":
                    item.IsLookupOnly = bool.Parse(parentValue);
                    break;
                case "preptime":
                    int? prep = null;
                    if (!string.IsNullOrWhiteSpace(parentValue))
                    {
                        prep = int.Parse(parentValue);
                    }
                    item.PrepTime = prep;
                    break;
                case "alcoholflag":
                    item.IsAlcohol = bool.Parse(parentValue);
                    break;
                case "employeeonlyflag":
                    item.IsEmployeeOnly = bool.Parse(parentValue);
                    break;
                case "discountflag":
                    item.IsDiscount = bool.Parse(parentValue);                    
                    break;
                case "itemclassid":                
                    Guid? itemClassId = null;
                    if (!string.IsNullOrWhiteSpace(parentHiddenValue))
                    {
                        itemClassId = new Guid(parentHiddenValue);
                    }
                    item.ItemClassId = itemClassId;
                    break;
                case "parentitemclassid":
                    Guid? itemParentClassId = null;
                    if (!string.IsNullOrWhiteSpace(parentHiddenValue))
                    {
                        itemParentClassId = new Guid(parentHiddenValue);
                    }
                    item.ParentItemClassId = itemParentClassId;
                    item.ItemClassId = itemParentClassId;
                    break;
                case "usequantity":
                    PriceCollection pricesQty = item.Prices;
                    Price priceQty = pricesQty.GetFirstPrice();
                    decimal? useQuantity = null;
                    if (!string.IsNullOrWhiteSpace(parentValue))
                    {
                        useQuantity = decimal.Parse(parentValue);
                    }
                    priceQty.UseQuantity = useQuantity;
                    break;
                case "enabled":
                    item.IsEnabled = bool.Parse(parentValue);
                    break;

            }
        }

        private static Text.TextType GetTextType(string type)
        {
            Text.TextType textType;
            bool parse = Enum.TryParse<Text.TextType>(type, true, out textType);
            if (!parse)
            {
                if(type.ToLower() == Text.TextType.ButtonText.ToString().ToLower())
                {
                    textType = Text.TextType.ButtonText;
                }
                else if (type.ToLower() == Text.TextType.POSText.ToString().ToLower())
                {
                    textType = Text.TextType.POSText;
                }
                else if (type.ToLower() == Text.TextType.Description.ToString().ToLower())
                {
                    textType = Text.TextType.Description;
                }
                else if (type.ToLower() == Text.TextType.KitchenText.ToString().ToLower())
                {
                    textType = Text.TextType.KitchenText;
                }
                else if (type.ToLower() == Text.TextType.MenuBoardDescription.ToString().ToLower())
                {
                    textType = Text.TextType.MenuBoardDescription;
                }
                else if (type.ToLower() == Text.TextType.MenuBoardText.ToString().ToLower())
                {
                    textType = Text.TextType.MenuBoardText;
                }
                else if (type.ToLower() == Text.TextType.ReceiptText.ToString().ToLower())
                {
                    textType = Text.TextType.ReceiptText;
                }
            }
            return textType;
        }

        private static Item.ItemType GetItemType(string type)
        {
            Item.ItemType itemType;
            bool parse = Enum.TryParse<Item.ItemType>(type, true, out itemType);
            if (!parse)
            {
                if (type.ToLower() == Item.ItemType.Item.ToString().ToLower())
                {
                    itemType = Item.ItemType.Item;
                }
                else if (type.ToLower() == Item.ItemType.Modifier.ToString().ToLower())
                {
                    itemType = Item.ItemType.Modifier;
                }
            }
            return itemType;
        }

        private Item GetCurrentItem()
        {
            HiddenField hdnCurrentMenuItemIdentifier = FindControl("hdnCurrentMenuItemIdentifier") as HiddenField;
            // Get item and create copy of item if this version isn't currently a copy.
            Item oldItem = CurrentMenuValues.CurrentOrderProcess.Items.FindItemRecursive(hdnCurrentMenuItemIdentifier.Value);
            //  Here is the exception
            if (!oldItem.ContainingOrderProcess.IsSavedCopy)
            {
                // Return a clone that is saved copy version.
                Item newItem = oldItem.Clone(CurrentMenuValues.CurrentOrderProcess);
                hdnCurrentMenuItemIdentifier.Value = newItem.Identifier;
                return newItem;
            }

            return oldItem;
        }

        protected void dgCorpItemDiffs_OnPreRender(object sender, EventArgs e)
        {
            GridView dgCorpItemDiffs = (GridView)sender;
            if (dgCorpItemDiffs != null) dgCorpItemDiffs.AllowPaging = false;
        }

        //hide any fields not needed to be displayed
        //do not display delete buttom for attribute values
        protected void dgCorpItemDiffs_OnDataBound(object sender, EventArgs e)
        {
            GridView dgCorpItemDiffs = (GridView)sender;

            foreach (GridViewRow row in dgCorpItemDiffs.Rows)
            {
                string rowVisible = ((HiddenField)row.FindControl("hdnVisible")).Value;
                bool visible;
                bool.TryParse(rowVisible, out visible);
                row.Visible = visible;
                string rowCanBeDeleted = ((HiddenField)row.FindControl("hdnRowCanBeDeleted")).Value;
                bool buttonVisible;
                bool.TryParse(rowCanBeDeleted, out buttonVisible);
                row.FindControl("lnkDeleteCorpOverride").Visible = buttonVisible;
            }
        }
    }
}