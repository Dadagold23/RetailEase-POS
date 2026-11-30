using NEXTEP.Common;
using NEXTEP.Log;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Xml;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class Nutrition : IWriteToDatabase
    {
        private bool _weHaveDataToSave;
        private List<NutritionData> _nutritionDatas;
        private string _transDbConnectionString;

        private void ParseCompleteOrderXml(XmlElement completeOrderXml)
        {
            XmlElement customerXml = (XmlElement)completeOrderXml.SelectSingleNode("//CUSTOMER");
            XmlElement orderXml = (XmlElement)completeOrderXml.SelectSingleNode("//ORDER");
            XmlNodeList itemXmlList = completeOrderXml.SelectNodes("//ITEM");

            foreach (XmlElement item in itemXmlList)
            {
                NutritionData nd = new NutritionData();
                //get guestAccountId
                int gaid;
                nd.GuestAccountId = int.TryParse(customerXml.GetAttribute("guestaccountid"), out gaid) ? gaid : -1;
                //Get orderId
                nd.OrderId = Guid.Parse(orderXml.GetAttribute("unique-id"));
                if (item.GetAttribute("uniqueorderitemid").Length > 0)
                {
                    nd.OrderItemId = Guid.Parse(item.Attributes["uniqueorderitemid"].Value);
                    XmlNodeList attributeList = item.SelectNodes("./ATTRIBUTE");
                    foreach (XmlNode attribute in attributeList)
                    {
                        switch (attribute.Attributes["name"].Value)
                        {
                            case "Serving Size":
                                nd.ServingSize = ParseAttributeXml(attribute);
                                break;
                            case "Calories Per Serving":
                                nd.Calories = ParseAttributeXml(attribute);
                                break;
                            case "Total Fat":
                                nd.TotalFat = ParseAttributeXml(attribute);
                                break;
                            case "Sodium":
                                nd.Sodium = ParseAttributeXml(attribute);
                                break;
                            case "Total Carbohydrates":
                                nd.TotalCarbohydrates = ParseAttributeXml(attribute);
                                break;
                            case "Sugar":
                                nd.Sugar = ParseAttributeXml(attribute);
                                break;
                            case "Protein":
                                nd.Protein = ParseAttributeXml(attribute);
                                break;
                            case "Saturated Fat":
                                nd.SaturatedFat = ParseAttributeXml(attribute);
                                break;
                            case "Trans Fat":
                                nd.TransFat = ParseAttributeXml(attribute);
                                break;
                            case "Cholesterol":
                                nd.Cholesterol = ParseAttributeXml(attribute);
                                break;
                            case "Fiber":
                                nd.Fiber = ParseAttributeXml(attribute);
                                break;
                            default:
                                break;
                        }
                    }
                    _nutritionDatas.Add(nd);
                }
            }
        }

        private decimal? ParseAttributeXml(XmlNode attribute)
        {
            if(attribute.Attributes["value"].Value.Contains("-"))
            {
                return ProcessAttributeRange(attribute);
            }
            else
            {
                return ProcessAttributeValue(attribute);
            }
            
        }

        private decimal? ProcessAttributeRange(XmlNode attribute)
        {
            List<string> v = attribute.Attributes["value"].Value.Split('-').ToList();
            List<decimal?> rangeValues = new List<decimal?>();
            foreach (string value in v)
            {
                decimal result;
                if (!decimal.TryParse(value, out result))
                {
                    return null;
                }
                else
                {
                    _weHaveDataToSave = true;
                    rangeValues.Add(result);
                }
            }
            return rangeValues.Max();
        }

        private decimal? ProcessAttributeValue(XmlNode attribute)
        {
            decimal attributeValue;
            if (decimal.TryParse(attribute.Attributes["value"].Value, out attributeValue))
            {
                _weHaveDataToSave = true;
                return attributeValue;
            }
            else
            {
                return null;
            }
        }

        private bool ItemHasNutritionInformation(NutritionData nd)
        {
            foreach (FieldInfo fi in nd.GetType().GetFields())
            {
                if (fi.FieldType == typeof(decimal?))
                {
                    decimal? value = (decimal?)fi.GetValue(nd);
                    if (value != null) { return true; }
                }
            }
            return false;
        }

        public Nutrition(XmlElement completeOrderXml, string companyId)
        {
            _weHaveDataToSave = false;
            _transDbConnectionString = Database.GetTransDBConnectionString(companyId);
            _nutritionDatas = new List<NutritionData>();
            ParseCompleteOrderXml(completeOrderXml);
        }

        public void Save()
        {
            try
            {
                if (_weHaveDataToSave)
                {
                    foreach (NutritionData nd in _nutritionDatas)
                    {
                        if (ItemHasNutritionInformation(nd))
                        {
                            using (SqlConnection conn = new SqlConnection(_transDbConnectionString))
                            using (SqlCommand cmd = new SqlCommand("OrderItemNutrition_Insert", conn) { CommandType = CommandType.StoredProcedure })
                            {
                                cmd.Parameters.AddWithValue("@OrderItemId", nd.OrderItemId);
                                cmd.Parameters.AddWithValue("@OrderId", nd.OrderId);
                                cmd.Parameters.AddWithValue("@GuestAccountId", nd.GuestAccountId);
                                cmd.Parameters.AddWithValue("@Calories", nd.Calories);
                                cmd.Parameters.AddWithValue("@TotalFat", nd.TotalFat);
                                cmd.Parameters.AddWithValue("@Sodium", nd.Sodium);
                                cmd.Parameters.AddWithValue("@TotalCarb", nd.TotalCarbohydrates);
                                cmd.Parameters.AddWithValue("@Fiber", nd.Fiber);
                                cmd.Parameters.AddWithValue("@Sugar", nd.Sugar);
                                cmd.Parameters.AddWithValue("@Protein", nd.Protein);
                                cmd.Parameters.AddWithValue("@SaturatedFat", nd.SaturatedFat);
                                cmd.Parameters.AddWithValue("@TransFat", nd.TransFat);
                                cmd.Parameters.AddWithValue("@Cholesterol", nd.Cholesterol);
                                cmd.Parameters.AddWithValue("@ServingSize", nd.ServingSize);
                                conn.Open();
                                cmd.ExecuteScalar();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(LogLevel.Informational, $"Nurtition.Save(): Failed to write to database.");
                Logger.Publish(ex);
            }
        }

        private class NutritionData
        {
            public decimal? ServingSize;
            public decimal? Calories;
            public decimal? TotalFat;
            public decimal? Sodium;
            public decimal? TotalCarbohydrates;
            public decimal? Sugar;
            public decimal? Protein;
            public decimal? SaturatedFat;
            public decimal? TransFat;
            public decimal? Cholesterol;
            public decimal? Fiber;
            public int GuestAccountId;
            public Guid OrderItemId;
            public Guid OrderId;
        }
    }
}
