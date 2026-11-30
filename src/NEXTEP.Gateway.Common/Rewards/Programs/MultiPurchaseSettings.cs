using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    public class MultiPurchaseSettings
    {
        public bool exclude { get; set; }
        public DateTime startDate { get; set; }

        public MultiPurchaseSettings GetMultiItemPurchaseExlusion(int guestAccountLocalId, List<XElement> multiItemPurchaseSettings, XElement item, string locationId, DateTime orderTime)
        {
            bool excludeFromPoints = false;
            DateTime startDate = DateTime.Now;
            string id = "";
            int orderDateTime = int.Parse(orderTime.ToString("HHmm"));
            if (multiItemPurchaseSettings != null && multiItemPurchaseSettings.Count > 0)
            {
                List<XElement> multiItems = multiItemPurchaseSettings.Where(setting => !string.IsNullOrEmpty(setting.Attribute("id")?.Value)).ToList();
                List<XElement> explicitIncludeLocationMultiItems = multiItems.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Includes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) > 0).ToList();
                List<XElement> explicitExcludeLocationMultiItems = multiItems.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Excludes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0).ToList();
                List<XElement> nonExplicitMultiItems = multiItems.Where(x => x.Attribute("location-type")?.Value == ((int)RewardsLocationType.All).ToString()).ToList();

                if (explicitIncludeLocationMultiItems != null && explicitIncludeLocationMultiItems.Count > 0)
                {
                    //LOCATION Element
                    foreach (XElement multiItemSetting in explicitIncludeLocationMultiItems)
                    {
                        id = multiItemSetting.Attribute("id")?.Value;
                        XElement attribute = item.Descendants("ATTRIBUTE").FirstOrDefault(attr => attr.Attribute("name")?.Value == id || attr.Attribute("value")?.Value == id);
                        if (attribute != null || string.IsNullOrEmpty(id))
                        {
                            excludeFromPoints = multiItemSetting.Attribute("exclude-from-points")?.Value.ToLower() == "true";
                            startDate = DateTime.Parse(multiItemSetting.Attribute("multi-purchase-start-date")?.Value);
                            break;
                        }
                    }
                }
                if (explicitExcludeLocationMultiItems != null && explicitExcludeLocationMultiItems.Count > 0 && !excludeFromPoints)
                {
                    //SETTING Element
                    foreach (XElement multiItemSetting in explicitExcludeLocationMultiItems)
                    {
                        if (multiItemSetting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0)
                        {
                            id = multiItemSetting.Attribute("id")?.Value;
                            XElement attribute = item.Descendants("ATTRIBUTE").FirstOrDefault(attr => attr.Attribute("name")?.Value == id || attr.Attribute("value")?.Value == id);
                            if (attribute != null || string.IsNullOrEmpty(id))
                            {
                                excludeFromPoints = multiItemSetting.Attribute("exclude-from-points")?.Value.ToLower() == "true";
                                startDate = DateTime.Parse(multiItemSetting.Attribute("multi-purchase-start-date")?.Value);
                                break;
                            }
                        }
                    }
                }

                if (nonExplicitMultiItems != null && !excludeFromPoints)
                {
                    //SETTING Element
                    foreach (XElement multiItemSetting in nonExplicitMultiItems)
                    {
                        id = multiItemSetting.Attribute("id")?.Value;
                        XElement attribute = item.Descendants("ATTRIBUTE").FirstOrDefault(attr => attr.Attribute("name")?.Value == id || attr.Attribute("value")?.Value == id);
                        if (attribute != null || string.IsNullOrEmpty(id))
                        {
                            excludeFromPoints = multiItemSetting.Attribute("exclude-from-points")?.Value.ToLower() == "true";
                            startDate = DateTime.Parse(multiItemSetting.Attribute("multi-purchase-start-date")?.Value);
                            break;
                        }
                    }
                }
            }

            Log.Logger.Publish(Log.LogLevel.Informational, $"Super Rewards Program - Guest account local ID: " + guestAccountLocalId + " LocationID: " + locationId + " exclude Multi Item from Points: " + excludeFromPoints + " Rewards ID: " + id);
            MultiPurchaseSettings settings = new MultiPurchaseSettings();
            settings.exclude = excludeFromPoints;
            settings.startDate = startDate;
            return settings;
        }
    }
}
