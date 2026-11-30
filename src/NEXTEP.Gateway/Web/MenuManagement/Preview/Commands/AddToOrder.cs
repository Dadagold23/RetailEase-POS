using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class AddToOrder : XmlRequestCommand
    {
        public AddToOrder(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "ADDTOORDER"; }
        }

        protected override string Parse()
        {
            try
            {
                Order order = Utility.CurrentOrder;

                // get the item being added to the order
                XmlNodeList posids = _xml.DocumentElement.SelectNodes("posid");
                string priceLevel = _xml.DocumentElement.GetAttribute("pricelevel");
                string quantity = _xml.DocumentElement.GetAttribute("quantity");
                string menuId = _xml.DocumentElement.GetAttribute("menuid");
                string menuStackIndex = _xml.DocumentElement.GetAttribute("menustackindex");
                bool upsell = (_xml.DocumentElement.GetAttribute("upsell").ToLower() == "true");
                string pricedBy = _xml.DocumentElement.GetAttribute("pricedby");
                XmlElement buttonInfo = (XmlElement)_xml.DocumentElement.SelectSingleNode("./BUTTONINFO");
                bool added = true;

                if (posids.Count > 0)
                {
                    foreach (XmlNode pid in posids)
                    {
                        string posid = ((XmlElement)pid).GetAttribute("id");
                        //Logger.Publish(LogLevel.Informational, "AddToOrder.Parse - posid: {0}; pricelevel: {1}", posid, priceLevel);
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

                            added = order.AddToOrder(itemClone, int.Parse(quantity), int.Parse(menuStackIndex), priceLevel, menuId, upsell, pricedBy);
                        }
                    }
                }

                // Update other devices if applicable.
                //SubmitAndPrintOrder(_client);
                string result = "";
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
                            writer.WriteAttributeString("success", added.ToString().ToLower());
                            writer.WriteAttributeString("added", added.ToString().ToLower());
                            order.Write(writer);
                            writer.WriteEndElement();
                        }
                        else
                        {
                            writer.WriteStartElement("ADDTOORDERRESPONSE");
                            writer.WriteAttributeString("added", added.ToString().ToLower());
                            order.Write(writer);
                        }
                       
                    }
                    result = stringWriter.ToString();
                }


                return result;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, string.Format("AddToOrder Exception - {0} ", ex));
            }
            return "<ADDTOORDERRESPONSE added = \"false\" ><ORDER subtotal = \"0.00\" remainingbalance = \"0\" childarray = \"true\" /></ADDTOORDERRESPONSE>";
        }


    }
}
