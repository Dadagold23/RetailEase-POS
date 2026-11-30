using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class UpdateQuantity : XmlRequestCommand
    {
        public UpdateQuantity(XmlDocument xml)
            : base(xml)
        {
        }
    

        public override string Name
        {
            get
            {
                return "UPDATEQUANTITY";
            }
        }

        protected override string Parse()
        {
            try
            {
                Order order = Utility.CurrentOrder;

                if (order != null)
                {
                    // get the item being added to the order
                    string itemIndex = _xml.DocumentElement.GetAttribute("index");
                    string delta = _xml.DocumentElement.GetAttribute("delta");
                    bool isModifier = (_xml.DocumentElement.GetAttribute("ismodifier").ToLower() == "true");
                    string posid = _xml.DocumentElement.GetAttribute("modposid"); // required when isModifier is true

                    if (itemIndex.Length > 0)
                    {
                        if (isModifier)
                        {
                            XElement mod = order.GetCurrentItemModifierByPosid(posid);
                            order.UpdateModifierQuantity(posid, int.Parse(delta));
                        }
                        else
                        {
                            order.UpdateQuantity(int.Parse(itemIndex), int.Parse(delta));
                        }
                    }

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
                                writer.WriteAttributeString("success", "true");
                                order.Write(writer);
                                writer.WriteEndElement();
                            }
                            else
                            {
                                writer.WriteStartElement("UPDATEQUANTITYRESPONSE");
                                order.Write(writer);
                            }

                        }
                        result = stringWriter.ToString();
                    }


                    return result;
                }
                else
                {
                    Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "UpdateQuantity.Parse - An order does not exist to be updated."); // this should not happen
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            return "<UPDATEQUANTITYRESPONSE><ORDER subtotal = \"0.00\" remainingbalance = \"0\" childarray = \"true\" /></UPDATEQUANTITYRESPONSE>";
        }
    }
}
