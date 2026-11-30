using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountPreviousOrderItem
    {
        private bool IsItemWeighted(XmlElement element)
        {
            return !string.IsNullOrWhiteSpace((string)XmlUtility.GetXMLPropertyValue("altuom", element)) ? true : false;
        }
        private bool IsOpenItem(XmlElement element)
        {
            XmlNodeList attributesList = element.GetElementsByTagName("ATTRIBUTE");
            foreach(XmlElement attributeXml in attributesList)
            {
                string name = (string)XmlUtility.GetXMLPropertyValue("name", attributeXml);
                string value = (string)XmlUtility.GetXMLPropertyValue("value", attributeXml);

                if (!string.IsNullOrWhiteSpace(name) && name.ToLower() == "openitem" && !string.IsNullOrWhiteSpace(value) && (value.ToLower() == "true" || value.ToLower() == "yes"))
                {
                    return true;
                }
            }
            return false;
        }
        private string GetItemDayPart(XmlElement element)
        {
            if (element != null)
            {
                XmlElement ItemDetailXml = (XmlElement)element.SelectSingleNode("./DETAIL");
                if (ItemDetailXml != null)
                {
                    return (string)XmlUtility.GetXMLPropertyValue("daypart", ItemDetailXml);
                }
            }
            return string.Empty;
        }
        private int GetMenuId(XmlElement element)
        {
            int retVal = 0;
            int.TryParse((string)XmlUtility.GetXMLPropertyValue("menuid", element), out retVal);
            return retVal;
        }
        private string GetPOSId(XmlElement element)
        {
            return (string)XmlUtility.GetXMLPropertyValue("posid", element);
        }

        public bool IsScanned { get; set; }
        public bool IsWeighted { get; set; }
        public bool IsAnOpenItem { get; set; }
        public string POSId { get; set; }
        public int MenuId { get; set; }
        public string DayPart { get; set; }
        public XmlElement ItemXml { get; set; }

        public GuestAccountPreviousOrderItem() { }
        public GuestAccountPreviousOrderItem(XmlElement element)
        {
            IsScanned = Convert.ToBoolean(XmlUtility.GetXMLPropertyValue("isscanned", element));
            IsWeighted = IsItemWeighted(element);
            IsAnOpenItem = IsOpenItem(element);
            POSId = GetPOSId(element);
            MenuId = GetMenuId(element);
            DayPart = GetItemDayPart(element);
            ItemXml = element;
        }
        public override bool Equals(object obj)
        {
            GuestAccountPreviousOrderItem item = (GuestAccountPreviousOrderItem)obj;

            bool isEqual = false;

            if (POSId == item.POSId)
            {
                isEqual = true;
            }

            return isEqual;
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}