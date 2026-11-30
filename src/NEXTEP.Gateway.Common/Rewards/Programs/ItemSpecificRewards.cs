using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    public class ItemSpecificRewards
    {
        public decimal ItemSpecificPoints(int guestAccountLocalId, List<XElement> pointsItemSettings, XElement item, string locationId, DateTime orderTime)
        {
            decimal specificPoints = 0;
            string id = "";
            int orderDateTime = int.Parse(orderTime.ToString("HHmm"));
            //foreach(string id in idArray)
            if (pointsItemSettings != null && pointsItemSettings.Count > 0)
            {
                List<XElement> itemPoints = pointsItemSettings.Where(setting => !string.IsNullOrEmpty(setting.Attribute("id")?.Value)).ToList();
                List<XElement> explicitIncludeLocationItemPoints = itemPoints.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Includes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) > 0).ToList();
                List<XElement> explicitExcludeLocationItemPoints = itemPoints.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Excludes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0).ToList();
                List<XElement> nonExplicitItemPoints = itemPoints.Where(x => x.Attribute("location-type")?.Value == ((int)RewardsLocationType.All).ToString()).ToList();

                if (explicitIncludeLocationItemPoints != null && explicitIncludeLocationItemPoints.Count > 0)
                {
                    CalculateSpecificPointValue(item, ref specificPoints, ref id, nonExplicitItemPoints);
                }

                if (explicitExcludeLocationItemPoints != null && explicitExcludeLocationItemPoints.Count > 0 && specificPoints == 0)
                {
                    CalculateSpecificPointValue(item, ref specificPoints, ref id, nonExplicitItemPoints);
                }

                if (nonExplicitItemPoints != null && specificPoints == 0)
                {
                    CalculateSpecificPointValue(item, ref specificPoints, ref id, nonExplicitItemPoints);
                }
            }

            Log.Logger.Publish(Log.LogLevel.Informational, $"Super Rewards Program - Guest account local ID: {guestAccountLocalId} LocationID: {locationId} Item specific points: {specificPoints} Rewards ID: {id}");
            return specificPoints;
        }

        public decimal ItemMultiplier(int guestAccountLocalId, List<XElement> multiplierItemSettings, XElement item, string locationId, DateTime orderTime)
        {
            decimal multiplier = 1;
            int beginHour = 0;
            int endHour = 0;
            int orderDateTime = int.Parse(orderTime.ToString("HHmm"));
            if (multiplierItemSettings != null && multiplierItemSettings.Count > 0)
            {
                List<XElement> itemMultipliers = multiplierItemSettings.Where(setting => !string.IsNullOrEmpty(setting.Attribute("id")?.Value)).ToList();
                List<XElement> explicitIncludeLocationItemMultipliers = itemMultipliers.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Includes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) > 0).ToList();
                List<XElement> explicitExcludeLocationItemMultipliers = itemMultipliers.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Excludes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0).ToList();
                List<XElement> nonExplicitItemMultipliers = itemMultipliers.Where(x => x.Attribute("location-type")?.Value == ((int)RewardsLocationType.All).ToString()).ToList();

                if (explicitIncludeLocationItemMultipliers != null && explicitIncludeLocationItemMultipliers.Count > 0)
                {
                    //LOCATION Element
                    foreach (XElement multiplierSetting in explicitIncludeLocationItemMultipliers)
                    {
                        string id = multiplierSetting.Attribute("id")?.Value;
                        XElement attribute = item.Descendants("ATTRIBUTE").FirstOrDefault(attr => attr.Attribute("name")?.Value == id || attr.Attribute("value")?.Value == id);
                        if (attribute != null || string.IsNullOrEmpty(id))
                        {
                            int.TryParse(multiplierSetting.Attribute("begin-hour")?.Value, out beginHour);
                            int.TryParse(multiplierSetting.Attribute("end-hour")?.Value, out endHour);
                            if ((orderDateTime >= beginHour && orderDateTime <= endHour) || (beginHour == 0 && endHour == 0))
                            {
                                multiplier = decimal.Parse(multiplierSetting.Attribute("points-multiplier")?.Value);
                            }

                            break;
                        }
                    }
                }

                if (explicitExcludeLocationItemMultipliers != null && explicitExcludeLocationItemMultipliers.Count > 0 && multiplier == 1)
                {
                    //SETTING Element
                    foreach (XElement excludeMultiplier in explicitExcludeLocationItemMultipliers)
                    {
                        if (excludeMultiplier.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0)
                        {
                            string id = excludeMultiplier.Attribute("id")?.Value;
                            XElement attribute = item.Descendants("ATTRIBUTE").FirstOrDefault(attr => attr.Attribute("name")?.Value == id || attr.Attribute("value")?.Value == id);
                            if (attribute != null || string.IsNullOrEmpty(id))
                            {
                                int.TryParse(excludeMultiplier.Attribute("begin-hour")?.Value, out beginHour);
                                int.TryParse(excludeMultiplier.Attribute("end-hour")?.Value, out endHour);
                                if ((orderDateTime >= beginHour && orderDateTime <= endHour) || (beginHour == 0 && endHour == 0))
                                {
                                    multiplier = decimal.Parse(excludeMultiplier.Attribute("points-multiplier")?.Value);
                                }

                                break;
                            }
                        }
                    }
                }

                if (nonExplicitItemMultipliers != null && multiplier == 1)
                {
                    //SETTING Element
                    foreach (XElement multiplierSetting in nonExplicitItemMultipliers)
                    {
                        string id = multiplierSetting.Attribute("id")?.Value;
                        XElement attribute = item.Descendants("ATTRIBUTE").FirstOrDefault(attr => attr.Attribute("name")?.Value == id || attr.Attribute("value")?.Value == id);
                        if (attribute != null || string.IsNullOrEmpty(id))
                        {
                            int.TryParse(multiplierSetting.Attribute("begin-hour")?.Value, out beginHour);
                            int.TryParse(multiplierSetting.Attribute("end-hour")?.Value, out endHour);
                            if ((orderDateTime >= beginHour && orderDateTime <= endHour) || (beginHour == 0 && endHour == 0))
                            {
                                multiplier = decimal.Parse(multiplierSetting.Attribute("points-multiplier")?.Value);
                            }

                            break;
                        }
                    }
                }
            }

            Log.Logger.Publish(Log.LogLevel.Informational, $"Super Rewards Program - Guest account local ID: " + guestAccountLocalId + " LocationID: " + locationId + " Item points multiplier: " + multiplier);
            return multiplier;
        }

        private void CalculateSpecificPointValue(XElement item, ref decimal specificPoints, ref string id, List<XElement> nonExplicitItemPoints)
        {
            foreach (XElement pointSetting in nonExplicitItemPoints)
            {
                id = pointSetting.Attribute("id")?.Value;
                List<XElement> attrList = item.Descendants("ATTRIBUTE").ToList();
                foreach (XElement attr in attrList)
                {
                    if (AttributeContainsPointSettingId(id, attr))
                    {
                        specificPoints = decimal.Parse(pointSetting.Attribute("points")?.Value);
                    }
                }
            }
        }

        private bool AttributeContainsPointSettingId(string id, XElement attr)
        {
            if ((attr.Attribute("name") != null && attr.Attribute("name").Value.Contains(id)) ||
                attr.Attribute("value") != null && attr.Attribute("value").Value.Contains(id))
            {
                return true;
            }
            return false;
        }
    }
}
