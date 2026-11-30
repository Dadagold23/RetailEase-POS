using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.OrderProcess;

namespace NEXTEP.Gateway.Common.Commands
{
    /// <summary>
    /// public api method to return a xml string for an item export. 
    /// will return xml that matches exactlty the xml that the importitems command accepts
    /// </summary>
    public class GetItems : BaseCommand
    {

        public override void Parse()
        {
            try
            {


                API.Logger.Publish(Log.LogLevel.Debug, "GetItems.Parse() - exporting items for " + base.CompanyIdentifier + " - " + base.LocationIdentifier);

                //pull out any filters on this 
                XmlElement filterXml = (XmlElement)CommandXml.DocumentElement.SelectSingleNode("./FILTER");
                Guid? itemClassId = null;
                API.ItemClass filterItemClass = null;

                if (filterXml != null)
                {
                    XmlElement categoryXml = (XmlElement)filterXml.SelectSingleNode("./CATEGORY");

                    if (categoryXml != null)
                    {
                        string[] category = categoryXml.GetAttribute("name").Split('|');
                        filterItemClass = API.ItemClass.GetItemClassFromStrings(Company.CompanyId, LocationIdentifier, category);
                        if (filterItemClass != null)
                        {
                            itemClassId = filterItemClass.ItemClassId;
                        }
                    }
                }

                //get the items from the db  
                string locationMenuId = API.MenuManagement.FindActiveLocationMenuId(Location.Company, Location.LocationId);
                OrderProcess.OrderProcess op = new OrderProcess.OrderProcess(Location.Company, new Guid(base.Location.LocationId), locationMenuId, false, true);
                if (op == null)
                {
                    API.Logger.Publish(Log.LogLevel.Informational, "GetItems.Parse() - unable to find order process for request: " + base.CommandXmlString);
                    ResultString = "<ITEMS />"; //no items found :( 
                    return;
                }

                //beging writing out the item to the xml 
                ResultsWriter.WriteStartElement("ITEMS");
                foreach (OrderProcess.Item.Item item in op.GetItemsAsList(true))
                {
                        //check the filter for item class (category) if passed in.
                        if (itemClassId == null || item.ItemClassId == itemClassId || item.ParentItemClassId == itemClassId)
                        {
                            ResultsWriter.WriteStartElement("ITEM");
                            ResultsWriter.WriteAttributeString("posid", item.POSId);
                            ResultsWriter.WriteAttributeString("itemtype", item.Type.Value.ToString());
                            if (item.GetFirstPrice() != null && item.GetFirstPrice().ItemPrice != null)
                            {
                                ResultsWriter.WriteAttributeString("price", item.GetFirstPrice().ItemPrice.Value.ToString("0.00"));
                            }
                            else
                            {
                                ResultsWriter.WriteAttributeString("price", "0.00");
                            }

                            if (item.IsAlcohol != null)
                            {
                                ResultsWriter.WriteAttributeString("alcohol", item.IsAlcohol.ToString().ToLower());
                            }
                            else
                            {
                                ResultsWriter.WriteAttributeString("alcohol", "false");
                            }

                            if (item.IsEnabled != null)
                            {
                                ResultsWriter.WriteAttributeString("enabled", item.IsEnabled.ToString().ToLower());
                            }
                            else
                            {
                                ResultsWriter.WriteAttributeString("enabled", "false");
                            }

                            string cat = string.Empty;
                            string subcat = string.Empty;

                            if (item.ItemClassId != null && item.ItemClassId != Guid.Empty)
                            {
                                API.ItemClass ic = null;
                                if (filterItemClass != null && item.ItemClassId == filterItemClass.ItemClassId)
                                {
                                    ic = filterItemClass;
                                }
                                else if (filterItemClass != null && item.ParentItemClassId == filterItemClass.ParentItemClassId)
                                {
                                    ic = filterItemClass.ParentItemClass;
                                }
                                else
                                {
                                    try
                                    {
                                        ic = new API.ItemClass(item.ItemClassId.Value, Company.CompanyId, LocationIdentifier);
                                    }
                                    catch
                                    {
                                        API.Logger.Publish(Log.LogLevel.Informational, "ItemClassId does not exist for location: " + LocationIdentifier + " and item: " + item.POSId);
                                    }
                                }

                                if (ic != null)
                                {
                                    if (ic.ParentItemClassId == Guid.Empty)
                                    {
                                        cat = ic.Name;
                                    }
                                    else
                                    {
                                        cat = ic.ParentItemClass.Name;
                                        subcat = ic.Name;

                                    }
                                }
                            }

                            ResultsWriter.WriteAttributeString("category", cat);
                            ResultsWriter.WriteAttributeString("subcategory", subcat);

                            try
                            {
                                List<string> langs = new List<string>();

                                foreach (SortedDictionary<string, Text> texts in item.Texts.Values)
                                {
                                    foreach (string lang in texts.Keys)
                                    {
                                        if (!langs.Contains(lang))
                                        {
                                            langs.Add(lang);
                                        }
                                    }
                                }

                                foreach (string lang in langs)
                                {
                                    ResultsWriter.WriteStartElement("TEXT");
                                    ResultsWriter.WriteAttributeString("languageid", lang);
                                    if (item.Texts.ContainsKey(Text.TextType.ButtonText) && item.Texts[Text.TextType.ButtonText].ContainsKey(lang))
                                    {
                                        ResultsWriter.WriteAttributeString("button", item.Texts[Text.TextType.ButtonText][lang].ItemText);
                                    }
                                    else
                                    {
                                        ResultsWriter.WriteAttributeString("button", string.Empty);
                                    }
                                    if (item.Texts.ContainsKey(Text.TextType.POSText) && item.Texts[Text.TextType.POSText].ContainsKey(lang))
                                    {
                                        ResultsWriter.WriteAttributeString("pos", item.Texts[Text.TextType.POSText][lang].ItemText);
                                    }
                                    else
                                    {
                                        ResultsWriter.WriteAttributeString("pos", string.Empty);
                                    }

                                    if (item.Texts.ContainsKey(Text.TextType.ReceiptText) && item.Texts[Text.TextType.ReceiptText].ContainsKey(lang))
                                    {
                                        ResultsWriter.WriteAttributeString("receipt", item.Texts[Text.TextType.ReceiptText][lang].ItemText);
                                    }
                                    else
                                    {
                                        ResultsWriter.WriteAttributeString("receipt", string.Empty);
                                    }

                                    if (item.Texts.ContainsKey(Text.TextType.KitchenText) && item.Texts[Text.TextType.KitchenText].ContainsKey(lang))
                                    {
                                        ResultsWriter.WriteAttributeString("kitchen", item.Texts[Text.TextType.KitchenText][lang].ItemText);
                                    }
                                    else
                                    {
                                        ResultsWriter.WriteAttributeString("kitchen", string.Empty);
                                    }

                                    if (item.Texts.ContainsKey(Text.TextType.MenuBoardText) && item.Texts[Text.TextType.MenuBoardText].ContainsKey(lang))
                                    {
                                        ResultsWriter.WriteAttributeString("menuboard", item.Texts[Text.TextType.MenuBoardText][lang].ItemText);
                                    }
                                    else
                                    {
                                        ResultsWriter.WriteAttributeString("menuboard", string.Empty);
                                    }

                                    if (item.Texts.ContainsKey(Text.TextType.MenuBoardDescription) && item.Texts[Text.TextType.MenuBoardDescription].ContainsKey(lang))
                                    {
                                        ResultsWriter.WriteAttributeString("menuboarddescription", item.Texts[Text.TextType.MenuBoardDescription][lang].ItemText);
                                    }
                                    else
                                    {
                                        ResultsWriter.WriteAttributeString("menuboarddescription", string.Empty);
                                    }

                                    if (item.Texts.ContainsKey(Text.TextType.LTOText) && item.Texts[Text.TextType.LTOText].ContainsKey(lang))
                                    {
                                        ResultsWriter.WriteAttributeString("ltoText", item.Texts[Text.TextType.LTOText][lang].ItemText);
                                    }
                                    else
                                    {
                                        ResultsWriter.WriteAttributeString("ltoText", string.Empty);
                                    }

                                ResultsWriter.WriteEndElement();
                                }
                                //write out the price levels
                                ResultsWriter.WriteStartElement("PRICELEVELS");
                                foreach (OrderProcess.Item.Price price in item.Prices.Values)
                                {
                                    ResultsWriter.WriteStartElement("PRICELEVEL");
                                    ResultsWriter.WriteAttributeString("name", price.Name);
                                    ResultsWriter.WriteAttributeString("price", $"{price.ItemPrice.Value}");
                                    ResultsWriter.WriteEndElement();
                                }
                                ResultsWriter.WriteEndElement();
                            }
                            catch
                            {
                            }
                        
                            //write out the attributes
                            foreach (NEXTEP.Gateway.OrderProcess.Item.Attribute attribute in item.GetAttributes().Values)
                            {
                                ResultsWriter.WriteStartElement("ATTRIBUTE");
                                ResultsWriter.WriteAttributeString("name", attribute.Name);
                                ResultsWriter.WriteAttributeString("value", attribute.Value);
                                ResultsWriter.WriteEndElement();
                            }

                            foreach (NEXTEP.Gateway.OrderProcess.Item.Recipe recipe in item.GetRecipes().Values)
                            {
                                ResultsWriter.WriteStartElement("RECIPE");
                                ResultsWriter.WriteAttributeString("posid", recipe.ItemIdentifier);
                                ResultsWriter.WriteEndElement();
                            }

                            ResultsWriter.WriteEndElement(); //end the ITEM node
                        }
                }

                ResultsWriter.WriteEndElement(); //end the ITEMS node
            }
            catch (Exception ex)
            {
                SetErrorResult(1, "Unable to get items");
                API.Logger.Publish(ex);
            }
        }
    }
}
