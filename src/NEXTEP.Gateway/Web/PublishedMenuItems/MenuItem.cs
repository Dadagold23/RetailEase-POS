using NEXTEP.Gateway.Web.MenuManagement;
using System.Collections.Generic;
using System.Data;
using System.Xml;

namespace NEXTEP.Gateway.Web.PublishedMenuItems
{
    public class MenuItem
    {
        private object GetXMLPropertyValue(string property, XmlElement xml)
        {
            if (xml != null && !string.IsNullOrWhiteSpace(xml.GetAttribute(property)))
                return xml.GetAttribute(property);
            else
                return null;
        }

        private string GetButtonType(XmlElement element)
        {
            return (string)GetXMLPropertyValue("buttontype", element);
        }

        private bool GetFilter(XmlElement element)
        {
            bool hasFilter = false;
            if (IsValidButtonType())
            {
                hasFilter = (string)GetXMLPropertyValue("filter", GetButtonXml(element)) == "true" ? true : false;
            }
            return hasFilter;
        }
        public XmlElement GetButtonXml(XmlElement element)
        {
            if (ButtonType == null)
                return null;
            return (XmlElement)element.SelectSingleNode(ButtonType); ;
        }

        private string GetItemType()
        {
            if (ButtonType == "SELECTONE" || ButtonType == "SELECTONEQTY" || ButtonType == "SELECTONEQUANTITY")
                return "Item";
            else
                return "Modifier";
        }

        private string GetItemClassId(XmlElement element)
        {
            string classid = string.Empty;
            if (IsValidButtonType() && HasFilter)
            {
                classid = (string)GetXMLPropertyValue("itemclassid", ButtonXml);
            }
            return classid;
        }

        private string GetElementPosId(XmlElement element)
        {
            string posid = string.Empty;
            if (IsValidButtonType())
            {
                if (ButtonXml != null)
                {
                    if (!HasFilter)
                        posid = (string)GetXMLPropertyValue("posid", ButtonXml);
                    else
                    {
                        PosIds = new List<string>();
                        foreach (string id in GetMenuGeniePosIds())
                            PosIds.Add(id);
                    }
                }
            }
            return posid == string.Empty ? null : posid;
        }

        public List<string> GetMenuItemDaypart(XmlElement element, XmlElement itemsXml)
        {
            List<string> dayparts = new List<string>();

            string menuButtonDP = GetMenuButtonDaypart(element);
            if (!string.IsNullOrWhiteSpace(menuButtonDP))
                dayparts.Add(menuButtonDP);

            string itemDP = GetItemDaypart(itemsXml);
            if (!string.IsNullOrWhiteSpace(itemDP))
                dayparts.Add(itemDP);

            if (dayparts.Count == 0)
                return null;
            else
                return dayparts;
        }
        private string GetMenuButtonDaypart(XmlElement buttonXml)
        {
            string menuButtonDayPart = (string)GetXMLPropertyValue("daypart", buttonXml);
            if (!string.IsNullOrWhiteSpace(menuButtonDayPart) && menuButtonDayPart != "Always")
            {
                return menuButtonDayPart;
            }
            return null;
        }
        private string GetItemDaypart(XmlElement itemsXml)
        {
            if (!string.IsNullOrWhiteSpace(PosId))
            {
                string itemDaypart = GetElementFromItemsXml(itemsXml, PosId)?.SelectSingleNode("./DETAIL")?.Attributes["daypart"].Value;
                if (!string.IsNullOrWhiteSpace(itemDaypart) && itemDaypart != "Always")
                {
                    return itemDaypart;
                }
            }
            return null;
        }

        private string GetNextMenuId(XmlElement buttonXml)
        {
            if (buttonXml == null)
                return null;
            return (string)GetXMLPropertyValue("nextmenu", buttonXml);
        }
        
        private XmlElement GetElementFromItemsXml(XmlElement itemsXml, string id)
        {
            return (XmlElement)itemsXml.SelectSingleNode($"/ITEMS/ITEM[@posid = '{id}']");
        }

        private List<string> GetItemDevices(XmlElement buttonXml)
        {
            List<string> list = new List<string>();
            if (buttonXml == null)
            {
                return list;
            }
            XmlElement visibilityXml = (XmlElement)buttonXml.SelectSingleNode("./VISIBILITY");
            string deviceString = (string)GetXMLPropertyValue("devicenamefilter", visibilityXml);
            if (deviceString != null)
            {
                string[] devices = deviceString.Split(',');
                foreach (string device in devices)
                {
                    //don't add blank devices on split
                    if (!string.IsNullOrWhiteSpace(device))
                    {
                        list.Add(device);
                    }
                }
            }

            //if there is a device filter list. Add online ordering if its enabled. 
            //This is to fix a bug where device filters are on but should still show up on mobile. 
            if(list.Count > 0)
            {
                string onlineAttrbute = visibilityXml.GetAttribute("online");
                if(!string.IsNullOrWhiteSpace(onlineAttrbute))
                {
                    if(onlineAttrbute.ToLower() == "true")
                    {
                        list.Add("Web");
                    }
                }                
            }

            return list;
        }        

        private void AssignNewPosIds(List<string> newPosIdList)
        {
            PosIds.Clear();
            foreach (string id in newPosIdList)
                PosIds.Add(id);
        }

        public bool IsEnabled { get; set; }
        public string ButtonType { get; set; }
        public string PosId { get; set; }
        public bool HasFilter { get; set; }
        public string ItemClassID { get; set; }
        public XmlElement ButtonXml { get; set; }
        public XmlElement MenuItemXml { get; set; }
        public List<string> PosIds { get; set; }
        public IMenuGenieFacade Genie { get; set; }
        public string NextMenuId { get; set; }
        public List<string> DayParts { get; set; }
        public List<string> Devices { get; set; }

        public MenuItem() { }
        public MenuItem(XmlElement element, XmlElement itemsXml, IMenuGenieFacade genie = null)
        {
            Genie = genie == null ? new MenuGenieFacade() : genie;
            MenuItemXml = element;
            ButtonType = GetButtonType(element);
            ButtonXml = GetButtonXml(element);
            HasFilter = GetFilter(element);
            ItemClassID = GetItemClassId(element);
            PosId = GetElementPosId(element);
            DayParts = GetMenuItemDaypart(ButtonXml, itemsXml);
            IsEnabled = ItemIsEnabled(element, itemsXml);
            NextMenuId = GetNextMenuId(ButtonXml);
            Devices = GetItemDevices(ButtonXml);
        }

        public bool IsValidButtonType()
        {
            // These are the only buttons that we want to use when traversing the menu tree.
            return (ButtonType == "SELECTONE" || ButtonType == "SELECTMENUITEM" || ButtonType == "SELECTONEQUANTITY" || ButtonType == "MENUBUTTON" || ButtonType == "SELECTONEQTY");
        }

        public List<string> GetMenuGeniePosIds()
        {
            List<string> posIds = new List<string>();
            DataTable genieItems = GetGenieItems(ButtonXml);
            if (genieItems.Rows.Count > 0)
            {
                foreach (DataRow row in genieItems.Rows)
                {
                    posIds.Add(row["POSID"].ToString());
                }
            }
            return posIds;
        }
        private DataTable GetGenieItems(XmlElement buttonXml)
        {
            XmlNodeList attributeList = buttonXml.SelectNodes("./ATTRIBUTE");
            // get the menu genie items from the menu genie facade
            DataTable genieItems = Genie.RunMenuGenie(attributeList, GetItemType(), ItemClassID);
            return genieItems;
        }

        public bool ItemIsEnabled(XmlElement element, XmlElement itemsXml)
        {
            bool menuItemIsEnabled = (string)GetXMLPropertyValue("enabled", element) == "true";

            if (IfThisIsAsinglePosIdButton(menuItemIsEnabled))
            {
                return CheckIfItemIsEnabled(itemsXml, PosId);
            }
            else if (IfThisButtonHasManyPosIds(menuItemIsEnabled))
            {
                return CheckIfMenuGenieItemsAreEnabled(itemsXml);
            }
            else if (ButtonType == "MENUBUTTON")
            {
                return menuItemIsEnabled;
            }

            return false;
        }
        private bool IfThisIsAsinglePosIdButton(bool menuItemIsEnabled)
        {
            return menuItemIsEnabled && !string.IsNullOrWhiteSpace(PosId);
        }
        private bool CheckIfItemIsEnabled(XmlElement itemsXml, string posid)
        {
            XmlElement itemNode = GetElementFromItemsXml(itemsXml, posid);
            bool isEnabled = (string)GetXMLPropertyValue("enabled", itemNode) == "TRUE";
            bool isItem = ItemTypeIsItem(itemNode);
            return isItem && isEnabled;
        }
        private bool IfThisButtonHasManyPosIds(bool menuItemIsEnabled)
        {
            return menuItemIsEnabled && PosIds != null && PosIds.Count > 0;
        }
        private bool CheckIfMenuGenieItemsAreEnabled(XmlElement itemsXml)
        {
            List<string> newPosIdList = new List<string>();
            foreach (string id in PosIds)
            {
                if (CheckIfItemIsEnabled(itemsXml, id))
                    newPosIdList.Add(id);
            }
            AssignNewPosIds(newPosIdList);
            return PosIds.Count > 0;
        }

        public bool ItemTypeIsItem(XmlElement itemXml)
        {
            if (itemXml == null)
                return false;

            string itemType = itemXml.SelectSingleNode("./DETAIL")?.Attributes["itemtype"].Value;
            if (!string.IsNullOrWhiteSpace(itemType) && itemType.ToLower() == "item")
            {
                return true;
            }
            return false;
        }
    }
}
