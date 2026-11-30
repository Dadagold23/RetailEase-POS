using Newtonsoft.Json.Linq;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Log;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
	/// <summary>
	/// public api method to return an xml string that 
	/// contains the enabled order types for a given rev center
	/// </summary>
	public class GetOrderTypes : BaseCommand
    {
        public override void Parse()
        {
            string companyId = CompanyIdentifier;
            string locationId = LocationIdentifier;
            string paymentProfileXml = GetPaymentProfileXml();
            try
            {               
                WriteReturnXml(paymentProfileXml);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(LogLevel.Informational, $"Error calling Get Order Types Command for location {locationId}");
                Log.Logger.Publish(ex);
            }
        }

        private string GetPaymentProfileXml()
        {
            API.Configuration c = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, Location);
            XmlDocument configXml = new XmlDocument();
            string xmlString = c.GetConfiguration();
            string paymentProfile = "";
            if (string.IsNullOrEmpty(xmlString))
            {
                configXml.LoadXml("<EMPTY />"); // no tm profile
                paymentProfile = configXml.ToString();
            }
            else
            {
                configXml.LoadXml(xmlString);
                XmlElement webPaymentProfile = (XmlElement)configXml.DocumentElement.SelectSingleNode($"./FILE[@name='payment-profiles.xml']/PAYMENTPROFILES/PAYMENTPROFILE[@name='API']/ORDERTYPE");
                if (webPaymentProfile == null)
                {
                    webPaymentProfile = (XmlElement)configXml.DocumentElement.SelectSingleNode($"./FILE[@name='payment-profiles.xml']/PAYMENTPROFILES/PAYMENTPROFILE[@name='Web']/ORDERTYPE");
                }
                paymentProfile = $"{webPaymentProfile.OuterXml}";
            }
            return paymentProfile;
        }

        private void WriteReturnXml(string paymentProfileXml)
        {
            XmlDocument paymentProfile = new XmlDocument();
            paymentProfile.LoadXml(paymentProfileXml);
            ResultsWriter.WriteStartElement("ORDERTYPES");
			XmlAttributeCollection regOrderTypes = paymentProfile.SelectSingleNode("ORDERTYPE").Attributes;
            if (regOrderTypes.Count > 0)
            {
                WriteNormalOrderTypeToResult(regOrderTypes);
            }
			XmlNodeList customOrderTypes = paymentProfile.SelectNodes("ORDERTYPE/CUSTOM");
            if (customOrderTypes.Count > 0)
            {
                WriteCustomOrderTypesToResult(customOrderTypes);
            }
            ResultsWriter.WriteEndElement();//end ORDERTYPES
        }

        private void WriteCustomOrderTypesToResult(XmlNodeList customOrderTypes)
        {
            foreach(XmlNode customOrderType in customOrderTypes)
            {
                if(customOrderType.Attributes["enabled"].Value == "true")
                {
                    WriteOrderTypeToResult(customOrderType.Attributes["ordertype"].Value, customOrderType.Attributes["name"].Value, GetOrderTypeValue(customOrderType.Attributes["ordertype"].Value));
                }
            }
        }

        private int GetOrderTypeValue (string name)
        {
            int id = -1;

            switch (name.ToLower())
            {
                case "dinein":
                    id = 0;
                    break;
                case "takeout":
                    id = 1;
                    break;
                case "pickup":
                    id = 1;
                    break;
                case "delivery":
                    id = 2;
                    break;
                case "drivethru":
                    id = 3;
                    break;
                case "customtype1":
                    id = 101;
                    break;
                case "customtype2":
                    id = 102;
                    break;
                case "customtype3":
                    id = 103;
                    break;
                case "customtype4":
                    id = 104;
                    break;
                case "customtype5":
                    id = 105;
                    break;
                case "customtype6":
                    id = 106;
                    break;
                case "customtype7":
                    id = 108;
                    break;
                case "customtype8":
                    id = 108;
                    break;
                case "customtype9":
                    id = 109;
                    break;
                case "customtype10":
                    id = 110;
                    break;
            }

            return id;
        }

        private void WriteNormalOrderTypeToResult(XmlAttributeCollection normalOrderTypes)
        {
            Dictionary<string, string> enabledNormalOrderTypes = GetEnabledNormalOrderTypes(normalOrderTypes);
            foreach(KeyValuePair<string, string> normalOrderType in enabledNormalOrderTypes)
            {
                WriteOrderTypeToResult(normalOrderType.Key, normalOrderType.Value, GetOrderTypeValue(normalOrderType.Key));
            }
        }

        private void WriteOrderTypeToResult(string type, string name, int id)
        {
            ResultsWriter.WriteStartElement("ORDERTYPE");
            ResultsWriter.WriteAttributeString("type", type);
            ResultsWriter.WriteAttributeString("name", name);
            ResultsWriter.WriteAttributeString("ordertype", id.ToString());
            ResultsWriter.WriteEndElement();//END ORDERTYPE
        }

        private Dictionary<string, string> GetEnabledNormalOrderTypes(XmlAttributeCollection normalOrderTypes)
        {
            Dictionary<string, string> normalOrderTypeDict = new Dictionary<string, string>();
            foreach (XmlAttribute attr in normalOrderTypes)
            {
                KeyValuePair<string, string> xmlValues = GetReturnXmlValues(attr.Name, attr.Value);
                if (xmlValues.Key.Length > 0 && xmlValues.Value.Length > 0)
                {
                    normalOrderTypeDict.Add(xmlValues.Key, xmlValues.Value);
                }
            }
            return normalOrderTypeDict;
        }

        private KeyValuePair<string, string> GetReturnXmlValues(string name, string value)
        {
            string orderType = "";
            string orderName = "";
            if (value == "true")
            {                
                switch (name)
                {
                    case "takeoutflag":
                        orderType = "takeout";
                        orderName = "Take Out";
                        break;
                    case "dineinflag":
                        orderType = "dinein";
                        orderName = "Dine In";
                        break;
                    case "deliveryflag":
                        orderType = "delivery";
                        orderName = "Delivery";
                        break;
                    case "drivethruflag":
                        orderType = "drivethru";
                        orderName = "Drive Thru";
                        break;
                    default:
                        break;
                }
            }

            return new KeyValuePair<string, string>(orderType, orderName);
        }

        private string GetCustomOrderTypesForLocation(string companyId, string locationIdentifier)
        {
            try
            {
                List<OrderType> orderTypes = OrderType.GetAllGenericOrderTypes(companyId, locationIdentifier);
                JArray ja = new JArray();
                foreach (OrderType ot in orderTypes)
                {
					JObject jo = new JObject
					{
						{ "ordertype", ot.OrderTypeId.ToString().ToLower() },
						{ "enabled", "false" },
						{ "name", ot.Description }
					};
					StringBuilder sb = new StringBuilder(ot.OrderTypeId.ToString().ToLower());
                    sb.Replace("custom", "Custom ");
                    sb.Replace("type", "Type ");
                    jo.Add("ordertypedisplay", sb.ToString());
                    if (sb.ToString().Equals(ot.Description))
                    {
                        jo.Add("visible", false);
                    }
                    else
                    {
                        jo.Add("visible", true);
                    }
                    ja.Add(jo);
                }
                return ja.ToString();
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Service: {0}\nMethod: {1}\nCustomer: {2}", "Lookup", "getOrderTypes", companyId));
                Log.Logger.Publish(ex);
                throw;
            }
        }
    }
}
