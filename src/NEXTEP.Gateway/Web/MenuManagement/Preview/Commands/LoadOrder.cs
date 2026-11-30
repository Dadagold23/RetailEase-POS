using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Common.Extensions;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Log;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class LoadOrder : XmlRequestCommand
    {
        public LoadOrder(XmlDocument xml) : base(xml)
        {
        }

        public override string Name
        {
            get
            {
                return "LOADORDER";
            }
        }

        private XDocument GetItemsXml()
        {
            return XDocument.Parse(Utility.GetItemXml());
        }

        private XDocument GetSystemXml()
        {
            return XDocument.Parse(Utility.GetSystemXml(Utility.CurrentPreviewTypes.KioskUX));
        }

        private XDocument GetPaymentProfileXml()
        {
            return XDocument.Parse(Utility.GetPaymentProfile());
        }

        protected override string Parse()
        {
            Utility.CurrentOrder = new NEXTEP.Common.Ordering.Order(GetItemsXml(), GetSystemXml(), GetPaymentProfileXml(), NEXTEP.Common.Enumerations.KioskType.Kiosk, "mynextep", NEXTEP.Common.Enumerations.OrderOriginType.Kiosk);
            XmlNodeList items = _xml.DocumentElement.SelectNodes("ITEM");
            foreach(XmlElement itemXml in items)
            {
                AddItemToOrder(itemXml);

                // add modifiers to the order
                XmlNodeList mods = itemXml.SelectNodes("./ITEM");
                foreach (XmlElement mod in mods)
                {
                    AddItemToOrder(mod);
                }
            }

            StringBuilder response = new StringBuilder();
            XmlTextWriter writer = new XmlTextWriter(new StringWriter(response));
            writer.WriteStartElement("LOADORDERRESPONSE");
            //writer.WriteStartElement("ORDER");
            Utility.CurrentOrder.WriteOrderXml(writer);
            //writer.WriteEndElement();//ORDER
            writer.WriteEndElement();//LOADORDERRESPONSE

            return response.ToString();
        }

        private void AddItemToOrder(XmlElement orderItem)
        {
            if (orderItem != null)
            {
                string quantityString = orderItem.GetAttribute("quantity");
                int quantityInt;
                if (Int32.TryParse(quantityString, out quantityInt))
                {
                    string posid = orderItem.GetAttribute("posid");
                    string priceLevel = orderItem.GetAttribute("pricelevel");
                    string quantity = orderItem.GetAttribute("quantity");
                    string modquantity = orderItem.GetAttribute("modquantity");
                    string menuId = orderItem.GetAttribute("menuid");
                    string menuStackIndex = orderItem.GetAttribute("menustackindex");
                    bool upsell = (orderItem.GetAttribute("upsell").ToLower() == "true");
                    string pricedBy = orderItem.GetAttribute("pricedby");
                    XmlElement detail = (XmlElement)orderItem.SelectSingleNode("./DETAIL");
                    string itemType = detail.GetAttribute("itemtype");

                    int menuStackIndexInt;
                    if (!Int32.TryParse(menuStackIndex, out menuStackIndexInt))
                    {
                        menuStackIndexInt = -1;
                    }

                    int modQuantityInt;
                    if (!Int32.TryParse(modquantity, out modQuantityInt))
                    {
                        modQuantityInt = 1;
                    }

                    XElement itemCopy = (from x in GetItemsXml().Elements("ITEMS").Elements("ITEM")
                                         where (string)x.GetAttribute("posid") == posid
                                         select x).FirstOrDefault();
                    if (itemCopy != null)
                    {
                        Utility.CurrentOrder.AddToOrder(new XElement(itemCopy), int.Parse(quantity), menuStackIndexInt, priceLevel, menuId, upsell, pricedBy, (itemType.ToString().ToLower() == "item"), modQuantityInt, false, false); // pass "menu" to prevent the pricelevels from changing
                    }

                }
            }
            else
            {
                Log.Logger.Publish(LogLevel.Informational, "LoadOrder.AddItemToOrder - Item Xml or Order could not be loaded");
            }
        }
    }
}