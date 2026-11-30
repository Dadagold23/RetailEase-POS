using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public static class MenuGenie
    {
        public static DataTable RunMenuGenie(XmlNodeList attributesList, string priceLevel, string sortAttribute = "", IList<string> itemClassIds = null, bool? isItem = null)
        {
            DataTable dt = new DataTable("Items");
            dt.Columns.Add("Enabled", Type.GetType("System.String"));
            dt.Columns.Add("POSID", Type.GetType("System.String"));
            dt.Columns.Add("ButtonText", Type.GetType("System.String"));
            dt.Columns.Add("Price", Type.GetType("System.String"));
            if (sortAttribute != "")
            {
                dt.Columns.Add("SortAttribute", Type.GetType("System.String"));
            }

            XmlDocument items = CurrentMenuValues.GetLoadedItemsXml();
           
            //filter by item class only
            if (itemClassIds != null && itemClassIds.Any() && attributesList?.Count == 0)
            {
                dt = FilterByItemClass(itemClassIds, dt, items);
            }

            if (attributesList?.Count > 0)
            {
                //filter on the first attribute...
                // MM Added the functionality of Not Equal operator for Test in MenuGenie Editor for POS, Kiosk and MenuBoards
                XmlElement attNode = (XmlElement)attributesList[0];
                string name = attNode.GetAttribute("name");
                string value = attNode.GetAttribute("value");
                string operand = (attNode.GetAttribute("operator") != null) ? (attNode.GetAttribute("operator")) : "Equals";
                XmlNodeList itemList = null;

                if (operand == "Not Equal")
                {

                    itemList = items.DocumentElement.SelectNodes(string.Format("./ITEM/ATTRIBUTE[@name = '{0}' and @value != '{1}']", name, value));
                }
                else
                {
                    itemList = items.DocumentElement.SelectNodes(string.Format("./ITEM/ATTRIBUTE[@name = '{0}' and @value = '{1}']", name, value));
                }

                XmlNode item = null;
                XmlNode priceLevelNode = null;
                string price = null;
                string sortAttributeValue = null;

                //for each item found, filter on the rest of the attributes
                foreach (XmlNode foundAttribute in itemList)
                {
                    bool containsAllFilters = true;
                    item = foundAttribute.ParentNode;

                    if (sortAttribute != "")
                    {
                        XmlElement tempSortNode = (XmlElement)item.SelectSingleNode(string.Format("./ATTRIBUTE[@name = '{0}']", sortAttribute));
                        if (tempSortNode != null)
                        {
                            sortAttributeValue = tempSortNode.GetAttribute("value").ToLower();
                        }
                        else
                        {
                            sortAttributeValue = "zzzzzzzzzz"; //If it doesn't have the attribute we want to sort by, we want it to go to the bottom... sadly "" comes before anything else, so we insert 10 z's here to push this result to the bottom.
                        }
                    }


                    //jah - 12/11/12 - Joe said this can be removed to fix a bug.
                    ////make sure the itemtype matches the itemtype of the button
                    //if (item.SelectSingleNode("./DETAIL").Attributes["itemtype"].Value.ToLower() != itemtype.ToLower())
                    //{
                    //    containsAllFilters = false;
                    //}

                    //loop through all filters or until a filter is not found for this item.

                    for (int i = 1; i < attributesList.Count && containsAllFilters; i++)
                    {
                        name = attributesList[i].Attributes["name"].Value;
                        value = attributesList[i].Attributes["value"].Value;
                        // MM Adding the functionality of Not Equal operator for Test in MenuGenie Editor for POS, Kiosk and MenuBoards
                        if (attributesList[i].Attributes["operator"] != null)
                        {
                            operand = (attributesList[i].Attributes["operator"].Value != null) ? (attributesList[i].Attributes["operator"].Value) : "Equals";
                        }
                        if (operand == "Not Equal")
                        {
                            if (item.SelectNodes(string.Format("./ATTRIBUTE[@name = '{0}' and @value != '{1}']", name, value)).Count < 1)
                            {
                                containsAllFilters = false;
                            }
                        }
                        else
                        {
                            if (item.SelectNodes(string.Format("./ATTRIBUTE[@name = '{0}' and @value = '{1}']", name, value)).Count < 1)
                            {
                                containsAllFilters = false;
                            }
                        }

                    }

                    if (containsAllFilters && priceLevel != null && priceLevel != string.Empty)
                    {
                        priceLevelNode = item.SelectSingleNode(string.Format("./PRICELEVEL[@name = '{0}']", priceLevel));
                        if (priceLevelNode == null)
                        {
                            containsAllFilters = false;
                        }
                        else
                        {
                            price = priceLevelNode.Attributes["price"].Value;
                        }
                    }
                    else
                    {
                        price = item.Attributes["price"].Value;
                    }



                    if (containsAllFilters)
                    {
                        string enabled = item.Attributes["enabled"].Value;
                        string posId = item.Attributes["posid"].Value;
                        string buttonText = item.SelectSingleNode("./TEXT/BUTTONTEXT")?.Attributes["buttontext"].Value;
                        string itemClassId = item.Attributes["itemclassid"].Value;
                        string parentItemClassId = item.Attributes["parentitemclassid"].Value;

                        string itemType = string.Empty;
                        if (GetIsItemValue(isItem))
                        {
                            itemType = item.SelectSingleNode("./DETAIL")?.Attributes["itemtype"].Value;
                        }

                        bool itemHasItemClassId = false;
                        bool itemHasMatchingClassId = false;

                        //if (!string.IsNullOrWhiteSpace(itemClassId) || !string.IsNullOrWhiteSpace(parentItemClassId))
                        if (itemClassIds != null && itemClassIds.Any())
                        {
                            itemHasItemClassId = true;
                            if (itemClassIds != null && enabled.ToLower() == "true")
                            {
                                itemHasMatchingClassId = GetItemAttribute(item, itemClassIds);
                            }
                        }

                        //add item the the datatable.  Do not add if item class ids do not match (if any)
                        if (!itemHasItemClassId || itemHasMatchingClassId)
                        {
                            if (isItem == null || (GetIsItemValue(isItem) && itemType == "Item"))
                            {
                                if (sortAttribute == "")
                                {
                                    dt.Rows.Add(enabled, posId, buttonText, price);
                                }
                                else
                                {
                                    dt.Rows.Add(enabled, posId, buttonText, price, sortAttributeValue);
                                }
                            }
                        }
                    }

                }
            }

            return dt;
        }

        private static DataTable FilterByItemClass(IList<string> itemClassIds, DataTable dt, XmlDocument items, bool? isItem = null)
        {
            XmlNodeList itemList = items.DocumentElement.SelectNodes("ITEM");
            foreach (XmlNode item in itemList)
            {
                string enabled = item.Attributes["enabled"].Value;
                if (enabled.ToLower() == "true")
                {
                    string posId = item.Attributes["posid"].Value;
                    string itemClassId = item.Attributes["itemclassid"].Value;
                    string parentItemClassId = item.Attributes["parentitemclassid"].Value;
                    string buttonText = item.SelectSingleNode("./TEXT/BUTTONTEXT").Attributes["buttontext"].Value;

                    string itemType = string.Empty;
                    if (GetIsItemValue(isItem))
                    {
                        itemType = item.Attributes["itemtype"].Value;
                    }

                    if (itemClassIds.Any(i => i == itemClassId || i == parentItemClassId))
                    {
                        if (isItem == null || (GetIsItemValue(isItem) && itemType == "Item"))
                        {
                            dt.Rows.Add(enabled, posId, buttonText, string.Empty);
                        }
                    }
                }
                
            }

            return dt;
        }

        private static bool GetItemAttribute(XmlNode item, IList<string> itemClassIds)
        {
            string itemClassId = item.Attributes["itemclassid"].Value;
            string parentItemClassId = item.Attributes["parentitemclassid"].Value;

            if (itemClassIds.Any(x => x == itemClassId || x == parentItemClassId))
            {
                return true;
            }

            return false;
        }

        private static bool GetIsItemValue(bool? isItem)
        {
            if (isItem == null)
                return false;
            else
                return (bool)isItem;
        }
    }

    public class MenuGenieFacade : IMenuGenieFacade
    {
        public virtual DataTable RunMenuGenie(XmlNodeList buttonAttributes, string sortAttribute, string itemClassId)
        {
            List<string> itemClassIds = null;
            if (!string.IsNullOrWhiteSpace(itemClassId))
            {
                itemClassIds = new List<string>();
                itemClassIds.Add(itemClassId);
            }
            return MenuGenie.RunMenuGenie(buttonAttributes, string.Empty, sortAttribute, itemClassIds, true);
        }
    }

    public interface IMenuGenieFacade
    {
        DataTable RunMenuGenie(XmlNodeList buttonAttributes, string sortAttribute, string itemClassId);
    }
}