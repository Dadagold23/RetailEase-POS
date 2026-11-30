using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class SubstituteModifier : XmlRequestCommand
    {
        public SubstituteModifier(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "SUBSTITUTEMODIFIER"; }
        }


        protected override string Parse()
        {
            string result = "";
            try
            {
                Order order = Utility.CurrentOrder;
                // get the item being added to the order
                string posid = _xml.DocumentElement.GetAttribute("posid");
                string priceLevel = _xml.DocumentElement.GetAttribute("pricelevel");
                string removePosid = _xml.DocumentElement.GetAttribute("removeposid");
                string removePriceLevel = _xml.DocumentElement.GetAttribute("removepricelevel");
                string quantity = _xml.DocumentElement.GetAttribute("quantity");
                string menuId = _xml.DocumentElement.GetAttribute("menuid");
                string menuStackIndex = _xml.DocumentElement.GetAttribute("menustackindex");
                bool upsell = (_xml.DocumentElement.GetAttribute("upsell").ToLower() == "true");
                string pricedBy = _xml.DocumentElement.GetAttribute("pricedby");
                string buttonIndex = _xml.DocumentElement.GetAttribute("buttonindex");
                XmlElement buttonInfo = (XmlElement)_xml.DocumentElement.SelectSingleNode("./BUTTONINFO");

                if (removePosid.Length > 0)
                {
                    XElement item = (from x in order.Items.Elements("ITEMS").Elements("ITEM")
                                     where (string)x.GetAttribute("posid") == removePosid
                                     select x).FirstOrDefault();

                    if (item != null)
                    {
                        XElement itemClone = new XElement(item);

                        // add button info
                        if (buttonInfo != null)
                        {
                            itemClone.Add(XElement.Parse(buttonInfo.OuterXml));
                        }
                        itemClone.SetAttribute("menustackindex", menuStackIndex);

                        order.AddToOrder(itemClone, int.Parse(quantity), int.Parse(menuStackIndex), removePriceLevel, menuId, upsell, pricedBy);
                    }
                }

                if (posid.Length > 0)
                {
                    XElement item = (from x in order.Items.Elements("ITEMS").Elements("ITEM")
                                     where (string)x.GetAttribute("posid") == posid
                                     select x).FirstOrDefault();
                    if (item != null)
                    {
                        XElement itemClone = new XElement(item);

                        // add button info
                        if (buttonInfo != null)
                        {
                            itemClone.Add(XElement.Parse(buttonInfo.OuterXml));
                        }
                        itemClone.SetAttribute("menustackindex", menuStackIndex);
                        itemClone.SetAttribute("buttonindex", buttonIndex);

                        order.AddToOrder(itemClone, int.Parse(quantity), int.Parse(menuStackIndex), priceLevel, menuId, upsell, pricedBy);
                    }
                }

                XmlElement menu = (XmlElement)_xml.DocumentElement.SelectSingleNode("./MENU");
                XmlElement template = (XmlElement)_xml.DocumentElement.SelectSingleNode("./TEMPLATE");
                if ((menu != null) && (template != null))
                {
                    order.CalculatePricing(XElement.Parse(menu.OuterXml), XElement.Parse(template.OuterXml));
                }

                // Update other devices if applicable.
                //SubmitAndPrintOrder(_client);
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                settings.ConformanceLevel = ConformanceLevel.Fragment;
                settings.CloseOutput = false;
                using (System.IO.StringWriter stringWriter = new System.IO.StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(stringWriter, settings))
                    {
                        if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.MobileApp)
                        {
                            writer.WriteStartElement("RESPONSE");
                            writer.WriteAttributeString("success", "true");
                            order.Write(writer);
                            writer.WriteEndElement();
                        }
                        else
                        {
                            writer.WriteStartElement("ADDTOORDERRESPONSE");
                            order.Write(writer);
                        }

                    }
                    result = stringWriter.ToString();
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                result = "<ADDTOORDERRESPONSE added = \"true\" ><ORDER subtotal = \"0.00\" remainingbalance = \"0\" childarray = \"true\" /></ADDTOORDERRESPONSE>";
            }

            return result;
        }
    }
}
