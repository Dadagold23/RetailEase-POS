using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.OrderProcess;
using System.Xml;
using System.Data;

namespace NEXTEP.Gateway.Common.Commands
{
    //sample request:
    /*
     * 
     * <REQUESTITEMS corporateonly="true" includeinventory="true" includeinventoryalternates="true">
     *  <FILTER>
     *       <CATEGORY name="Soup|Spicy" />
     * </FILTER>
     * </REQUESTITEMS>
     * 
     * */
    class RequestItems: BaseCommand
    {

        public override void Parse()
        {
            bool corporateOnly = false;
            bool includeinventory = false;
            bool includeinventoryalternates = false;

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("corporateonly"), out corporateOnly))
            {
                corporateOnly = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("includeinventory"), out includeinventory))
            {
                includeinventory = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("includeinventoryalternates"), out includeinventoryalternates))
            {
                includeinventoryalternates = false;
            }

            XmlElement filterXml = (XmlElement)CommandXml.DocumentElement.SelectSingleNode("./FILTER");
            Guid? itemClassId = null;
            API.ItemClass filterItemClass = null;

            if (filterXml != null)
            {
                XmlElement categoryXml = (XmlElement)filterXml.SelectSingleNode("./CATEGORY");

                if (categoryXml != null)
                {
                    string[] category = categoryXml.GetAttribute("name").Split('|');
                    filterItemClass= API.ItemClass.GetItemClassFromStrings(Company.CompanyId, LocationIdentifier, category);
                    if (filterItemClass != null)
                    {
                        itemClassId = filterItemClass.ItemClassId;
                    }
                }
            }


            OrderProcess.OrderProcess op= null;

            if (corporateOnly)
            {
                op = NEXTEP.Gateway.OrderProcess.OrderProcess.GetAbstractOrderProcessForLocation(Location.Company, new Guid(base.Location.LocationId));
            }
            else
            {
                string locationMenuId = API.MenuManagement.FindActiveLocationMenuId(Location.Company, this.Location.LocationId);
                op = new OrderProcess.OrderProcess(Location.Company, new Guid(base.Location.LocationId), locationMenuId, false, true);
            }

            if (op == null)
            {
                API.Logger.Publish( Log.LogLevel.Informational, "RequestItems.Parse() - unable to find order process for request: " + base.CommandXmlString);
                ResultString = "<ITEMS />";
                return;
            }

            ResultsWriter.WriteStartElement("ITEMS");

            List<OrderProcess.Item.Item> items = op.GetItemsAsList();

            foreach (OrderProcess.Item.Item item in items)
            {
                if (itemClassId == null || item.ItemClassId == itemClassId || item.ParentItemClassId == itemClassId)
                {
                    ResultsWriter.WriteStartElement("ITEM");
                    ResultsWriter.WriteAttributeString("posid", item.POSId);
                    try
                    {
                        ResultsWriter.WriteAttributeString("text", item.Texts[OrderProcess.Item.Text.TextType.ButtonText]["English"].ItemText);
                        ResultsWriter.WriteAttributeString("price", item.GetFirstPrice().ItemPrice.Value.ToString("#######.00"));
                    }
                    catch
                    {
                    }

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
                            catch(Exception ex)
                            {
                                API.Logger.Publish(new Exception("ItemClassId does not exist for item: " + item.POSId, ex));
                            }
                        }

                        if (ic != null)
                        {
                            if (ic.ParentItemClassId == Guid.Empty)
                            {
                                ResultsWriter.WriteAttributeString("category", ic.Name);
                            }
                            else
                            {
                                ResultsWriter.WriteAttributeString("category", ic.ParentItemClass.Name);
                                ResultsWriter.WriteAttributeString("subcategory", ic.Name);
                            }
                        }
                    }
                    
                    if (includeinventory)
                    {
                        if (item.InventoryClassId != null && item.InventoryClassId != Guid.Empty)
                        {
                            API.InventoryClass ic = new API.InventoryClass(item.InventoryClassId.Value, Location);
                            ResultsWriter.WriteStartElement("INVENTORY");
                            ResultsWriter.WriteAttributeString("name", ic.Name);
                            ResultsWriter.WriteAttributeString("productid", ic.ProductId);
                            
                            if (includeinventoryalternates)
                            {
                                DataTable dt = API.InventoryClassAlternate.GetAllInventoryClassAlternates(ic.InventoryClassId, base.Company.CompanyId);
                                foreach (DataRow dr in dt.Rows)
                                {
                                    ResultsWriter.WriteStartElement("ALT");
                                    ResultsWriter.WriteAttributeString("description", dr["InventoryClassAlternateDescription"].ToString());
                                    ResultsWriter.WriteAttributeString("value", dr["InventoryClassAlternateValue"].ToString());
                                    ResultsWriter.WriteEndElement();
                                }
                            }

                            ResultsWriter.WriteEndElement();
                        }
                    }

                    ResultsWriter.WriteEndElement();
                }
            }

            ResultsWriter.WriteEndElement();
        }
    }
}
