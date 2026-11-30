using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Xml.XPath;
using NEXTEP.Common.Extensions;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.OrderProcess.Item;

namespace NEXTEP.Gateway.Web.MenuManagement
{
	internal static class ItemLogic
	{
		internal static bool IsItemUpcUnique(KeyValuePair<string, string> upcToCheck, OrderProcess.OrderProcess containingOrderProcess, string itemsXml, out string itemPosidUsingThisUpc, out bool isItemUsingThisUpcPendingSave)
		{
			itemPosidUsingThisUpc = string.Empty;
			isItemUsingThisUpcPendingSave = false;

			try
			{
				//Check pending changes for duplicate UPCs (not saved to the DB -- current session only):
				if(containingOrderProcess.ChangedItems != null)
				{
					foreach(Item changedItem in containingOrderProcess.ChangedItems)
					{
                        SortedDictionary<string, OrderProcess.Item.Attribute> attributes = changedItem.GetAttributes();
                        OrderProcess.Item.Attribute attribute; 
                        bool found = attributes.TryGetValue("upc", out attribute);
                        if (found)
                        {
                            string[] upcs = attribute.Value.Split('|');

                            foreach (string upc in upcs)
                            {
                                if (upc == upcToCheck.Value)
                                {
                                    if (changedItem.POSId != upcToCheck.Key)
                                    {
                                        itemPosidUsingThisUpc = changedItem.POSId;
                                        isItemUsingThisUpcPendingSave = true;

                                        return false;
                                    }
                                }
                            }
                        }
					}
				}

				//Check saved items XML for duplicate UPCs
				if(containingOrderProcess.Items != null)
				{
					XDocument items = XDocument.Parse(itemsXml);

					IEnumerable upcElementsXml = items.XPathSelectElements(@"/ITEMS/ITEM/ATTRIBUTE[@name='UPC']");

					foreach(XElement upcElement in upcElementsXml) 
					{
                        string[] upcs = upcElement.GetAttribute("value").Split('|');
                        foreach (string upc in upcs)
                        {
                            if (upc == upcToCheck.Value)
                            {
                                if (upcElement.Parent != null && containingOrderProcess.Items.ContainsKey(upcElement.Parent.GetAttribute("posid")) && upcElement.Parent.GetAttribute("posid") != upcToCheck.Key)
                                {
                                    itemPosidUsingThisUpc = upcElement.Parent.GetAttribute("posid");

                                    return false;
                                }
                            }
                        }
					}
				}

				return true;
			}
			catch(Exception ex)
			{
				Logger.Publish(ex);

				throw;
			}
		}
	}
}