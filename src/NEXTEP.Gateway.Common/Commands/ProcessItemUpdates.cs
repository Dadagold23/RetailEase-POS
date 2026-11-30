using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    /// <summary>
    /// allows for updating a sub set of items in mynextep, optionally will publish item changes down.
    /// </summary>
    class ProcessItemUpdates : BaseCommand
    {

        private const string PRICE_LEVEL = "PRICELEVEL";
        private const string ATTRIBUTE = "ATTRIBUTE";


        //structure of each item is passed as: 
        /*
        <ITEM posid="123" enabled="true" daypart="always" price="0.00" >
            <PRICELEVEL name="price1" price="0.00" /> <!-- optional! -->
            <ATTRIBUTE name="attr1" value="123" /> <!-- optional -->
        </ITEM>
        */
        public override void Parse()
        {
            bool publish = false;
            if (!bool.TryParse(base.CommandXml.DocumentElement.GetAttribute("publish"), out publish))
            {
                publish = false;
            }

            //pull the live items from the database...
            string itemSource = CommandXml.DocumentElement.GetAttribute("itemsource");

            //always update the live location menu id
            string locationMenuId = API.MenuManagement.FindActiveLocationMenuId(Location.Company, this.Location.LocationId);
           
            API.Logger.Publish(Log.LogLevel.Informational, string.Format("ProcessItemUpdates received for company: {0}, location: {1}, location menuId: {2}", CompanyIdentifier, LocationIdentifier, locationMenuId));
            
            string conString = Utilities.Database.GetMyNextepConnectionSring();

             NEXTEP.Gateway.OrderProcess.OrderProcess op = new NEXTEP.Gateway.OrderProcess.OrderProcess(Company, new Guid(Location.LocationId), locationMenuId, false, true);
            //go through each passed in item and make change to the live item.
            XmlNodeList updateItems = CommandXml.DocumentElement.SelectNodes("./ITEM");
            XmlElement itemXml = null;
            XmlElement attributeXml = null;
            XmlElement priceLevelXml = null;
            //OrderProcess.Item.Attribute attribute = null;
            OrderProcess.Item.Item item = null;
            OrderProcess.Item.Price itemPrice = null;
            string posid;
            decimal price;
            bool enabled;
            string daypart;
            string priceLevelName;
            string attributeName;
            string attributeValue;

            for (int i = 0; i < updateItems.Count; i++)
            {
                itemXml = (XmlElement)updateItems[i];

                posid = itemXml.GetAttribute("posid");
                if (!string.IsNullOrWhiteSpace(itemXml.GetAttribute("identifier")))
                {
                    posid = itemXml.GetAttribute("identifier");
                }
                item = op.Items.FindItemRecursive(posid);


                if (item != null)
                {
                    //if this is not a local item then make it local
                    if (item.ContainingOrderProcess.OrderProcessId != op.OrderProcessId)
                    {
                        //item is not saved locally, clone it so it is. if it ends up matching the corp item the clone will be deleted anyways
                        API.Logger.Publish(Log.LogLevel.Informational, "ProcessItemUpdates - Company: " + this.CompanyIdentifier + ", Location: " + this.LocationIdentifier + ", cloning item: " + item.ToString());
                        item = item.Clone(op);
                    }

                    item.IsSuppressed = false;//ensure that the item is not deleted locally if doing a local update on the item
                    op.TrackChangedItem(item);

                    //start updating the item
                    if (decimal.TryParse(itemXml.GetAttribute("price"), out price))
                    {
                        item.GetFirstPrice().ItemPrice = price;
                    }

                    if (bool.TryParse(itemXml.GetAttribute("enabled"), out enabled))
                    {
                        item.IsEnabled = enabled;
                    }

                    daypart = itemXml.GetAttribute("daypart");
                    if (daypart.Length > 0)
                    {
                        item.DayPart = daypart;
                    }

                    //check for attribute and pricelevel updates..
                    foreach (XmlNode child in itemXml.ChildNodes)
                    {
                        //attribute = null;
                        itemPrice = null;

                        if (child.NodeType == XmlNodeType.Element)
                        {
                            switch (child.Name)
                            {
                                case PRICE_LEVEL:
                                    priceLevelXml = (XmlElement)child;
                                    priceLevelName = priceLevelXml.GetAttribute("name");
                                    if (decimal.TryParse(priceLevelXml.GetAttribute("price"), out price))
                                    {
                                        itemPrice = item.GetPrice(priceLevelName);
                                        if (itemPrice == null)
                                        {
                                            itemPrice = new OrderProcess.Item.Price(item.ContainingOrderProcess);
                                            itemPrice.Name = priceLevelName;
                                            itemPrice.ParentItem = item;
                                            item.AddPrice(itemPrice);
                                        }
                                        itemPrice.ItemPrice = price;
                                    }

                                    break;

                                case ATTRIBUTE:
                                    attributeXml = (XmlElement)child;
                                    attributeName = attributeXml.GetAttribute("name");
                                    
                                    if (attributeName.Length > 0)
                                    {
                                        attributeValue = attributeXml.GetAttribute("value");
                                        item.UpdateAttribute(attributeName, attributeValue);
                                    }
                                    break;
                            }
                        }
                    }
                }
                else
                {
                    API.Logger.Publish(Log.LogLevel.Informational, string.Format("ProcessItemUpdates - item does not exist for company: {0}, location: {1}, item: {2}", CompanyIdentifier, LocationIdentifier, posid));
               }
            }

            //commit changes to the live items...
            op.SaveTrackedItems();

            string itemXmlString = op.Items.Serialize();

            string text = CommandXml.DocumentElement.GetAttribute("audittext");
            if (text.Length == 0)
            {
                text = "PROCESSITEMUPDATES - Updated Item Xml for " + this.LocationIdentifier + " via PROCESSITEMUPDATES command";
            }
            else
            {
                text = "PROCESSITEMUPDATES - " + text;
            }

            Common.API.Audit audit = new Common.API.Audit(Company.CompanyId, Common.API.Audit.AuditAction.Add, "LocationMenus", new Guid(Location.LocationId), text);
            audit.AddDetail(API.Audit.AuditAction.Publish, "ItemsXml", null);
            audit.Save();
                
            //update the xml...
            API.MenuManagement.SaveLocationItemXmlToLive(Location.Company, Location.LocationId, itemXmlString, audit.AuditId, locationMenuId);

            //publish to the location directly
            if (publish)
            {
                //save the items to the database
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb, settings);

                writer.WriteStartElement("SAVEADMIN");
                writer.WriteAttributeString("locationid", LocationIdentifier);
                writer.WriteAttributeString("locationmenuid", locationMenuId);
                writer.WriteAttributeString("source", itemSource); //source 1 is from custom
                writer.WriteAttributeString("sourcetext", "PROCESSITEMUPDATES Publish");
                writer.WriteRaw(itemXmlString);

                NEXTEP.Gateway.Common.API.MenuManagement mm = new Common.API.MenuManagement(Location.Company, Location.LocationId, locationMenuId, Common.API.MenuManagement.MenuManagementSource.LastPublished);
                string tempMenuBoards = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenuBoardXML(Location.LocationId.ToString(), mm.MenuBoardsXml, itemXmlString, locationMenuId);
                if (tempMenuBoards != string.Empty)
                {
                    writer.WriteRaw(tempMenuBoards);
                }
                string tmpMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(Location.LocationId.ToString(), mm.MenusXml, itemXmlString, locationMenuId);
                if (!string.IsNullOrWhiteSpace(tmpMenus))
                {
                    writer.WriteRaw(tmpMenus);
                }

                tmpMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(Location.LocationId.ToString(), mm.EOSMenusXml, itemXmlString, locationMenuId);
                if (!string.IsNullOrWhiteSpace(tmpMenus))
                {
                    writer.WriteRaw("<EOSMENUS>" + tmpMenus + "</EOSMENUS>");
                }


                //always send the item classes down with the items to ensure that they are in sync.
                writer.WriteRaw(API.ItemClass.GetItemClassesXml(Location.CompanyId, LocationIdentifier));

                writer.WriteEndElement();
                writer.Close();
                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.LoadXml(sb.ToString());

                //send back to the location via the command processor
                Common.Utilities.LicensingUtility.SendCommand(Location, "SAVEADMIN", sb.ToString());
            }
            else
            {
                // not publishing to location (since location already has updated items)
                // instead only publish to mobile sites
                System.Text.StringBuilder sbMobile = new System.Text.StringBuilder();
                XmlWriter writerMobile = XmlTextWriter.Create(sbMobile, new XmlWriterSettings() { OmitXmlDeclaration = true });

                writerMobile.WriteStartElement("SAVEADMINMOBILE");
                writerMobile.WriteAttributeString("locationid", LocationIdentifier);
                writerMobile.WriteAttributeString("locationmenuid", locationMenuId);
                writerMobile.WriteAttributeString("source", itemSource); //source 1 is from custom
                writerMobile.WriteAttributeString("sourcetext", "PROCESSITEMUPDATES Publish");
                writerMobile.WriteRaw(itemXmlString);
                writerMobile.WriteEndElement();
                writerMobile.Close();
              
                Common.Utilities.LicensingUtility.SendCommand(Location, "SAVEADMINMOBILE", sbMobile.ToString());
            }
        }
    }
}
