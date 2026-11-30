using NEXTEP.Gateway.Common.API.TimeSlots;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.API;
using System.Xml;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.Commands
{
    class TimeSlotLookup : BaseCommand
    {
        public override void Parse()
        {
            try
            {
                string tmTimeArg = CommandXml.DocumentElement.GetAttribute("tmtime");
                DateTime tmTime;
                if (!DateTime.TryParse(tmTimeArg, out tmTime))
                {
                    tmTime = DateTime.Now;
                }

                XmlElement orderTypesXml = (XmlElement)CommandXml.DocumentElement.SelectSingleNode("ORDERTYPE");
                XmlElement systemXml = (XmlElement)CommandXml.DocumentElement.SelectSingleNode("SYSTEM");

                List<string> allOrderTypes = new List<string>();
                foreach (XmlAttribute attr in orderTypesXml.Attributes)
                {
                    if (attr.LocalName.EndsWith("flag") && attr.Value.ToLower().Equals("true"))
                    {
                        allOrderTypes.Add(attr.LocalName.Substring(0, attr.LocalName.Length - 4));
                    }
                }

                XmlNodeList cnodes = orderTypesXml.SelectNodes("CUSTOM");
                foreach (XmlNode cnode in cnodes)
                {
                    XmlElement el = (XmlElement)cnode;
                    string enabled = el.GetAttribute("enabled");
                    if (enabled == "true")
                    {
                        allOrderTypes.Add(el.GetAttribute("ordertype"));
                    }
                }

                ResultsWriter.WriteStartElement("TIMESLOTS");
                foreach (string orderTypeStr in allOrderTypes)
                {
                    NEXTEPOrderType? orderType = GetOrderType(orderTypeStr);

                    ResultsWriter.WriteStartElement("ORDERTYPE");
                    ResultsWriter.WriteAttributeString("type", orderTypeStr);

                    List<TimeSlot> timeSlots = TimeSlots.GetAllAvailableTimeSlots(Database.GetTransDBConnectionString(Company.CompanyId), Location.LocationIdentifier,
                       tmTime, tmTime, orderType, systemXml, true);

                    string currDate = "";
                    foreach (TimeSlot ts in timeSlots)
                    {
                        string timeSlotDateStr = ts.TimeSlotDay.ToString("ddd MM/dd/yyyy");
                        string timeSlotTimeStr = ts.ToDate().ToString("h:mm tt").ToLower();
                        string isFull = ts.IsFull.ToString().ToLower();

                        if (currDate != timeSlotDateStr)
                        {
                            if (currDate != "")
                            {
                                ResultsWriter.WriteEndElement();
                            }
                            currDate = timeSlotDateStr;
                            ResultsWriter.WriteStartElement("DATE");
                            ResultsWriter.WriteAttributeString("date", currDate);
                        }

                        ResultsWriter.WriteStartElement("TIMESLOT");
                        ResultsWriter.WriteAttributeString("time", timeSlotTimeStr);
                        ResultsWriter.WriteAttributeString("full", isFull);
                        ResultsWriter.WriteEndElement(); //TIMESLOT
                    }

                    if (currDate != "")
                    {
                        ResultsWriter.WriteEndElement(); //DATE
                    }

                    ResultsWriter.WriteEndElement(); //ORDERTYPE

                }
                ResultsWriter.WriteEndElement(); //TIMESLOTS

            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }

        }

        private NEXTEPOrderType? GetOrderType(string name)
        {

            NEXTEPOrderType? ret = null;

            switch (name.ToLower())
            {
                case "dinein":
                    ret = NEXTEPOrderType.DineIn;
                    break;
                case "takeout":
                    ret = NEXTEPOrderType.TakeOut;
                    break;
                case "pickup":
                    ret = NEXTEPOrderType.Pickup;
                    break;
                case "delivery":
                    ret = NEXTEPOrderType.Delivery;
                    break;
                case "drivethru":
                    ret = NEXTEPOrderType.DriveThru;
                    break;
                case "customtype1":
                    ret = NEXTEPOrderType.CustomType1;
                    break;
                case "customtype2":
                    ret = NEXTEPOrderType.CustomType2;
                    break;
                case "customtype3":
                    ret = NEXTEPOrderType.CustomType3;
                    break;
                case "customtype4":
                    ret = NEXTEPOrderType.CustomType4;
                    break;
                case "customtype5":
                    ret = NEXTEPOrderType.CustomType5;
                    break;
                case "customtype6":
                    ret = NEXTEPOrderType.CustomType6;
                    break;
                case "customtype7":
                    ret = NEXTEPOrderType.CustomType7;
                    break;
                case "customtype8":
                    ret = NEXTEPOrderType.CustomType8;
                    break;
                case "customtype9":
                    ret = NEXTEPOrderType.CustomType9;
                    break;
                case "customtype10":
                    ret = NEXTEPOrderType.CustomType10;
                    break;
            }

            return ret;
        }
    }
}
