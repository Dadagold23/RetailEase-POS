using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    public class LocationSpecificRewards
    {
        public int GuestAccountLocalId { get; set; }
        public List<XElement> PointsEarnedSettings { get; set; }
        public string LocationId { get; set; }
        public LocationSpecificRewards() { }
        public LocationSpecificRewards(int guestAccountLocalId, List<XElement> pointsEarnedSettings, string locationId)
        {
            GuestAccountLocalId = guestAccountLocalId;
            PointsEarnedSettings = pointsEarnedSettings;
            LocationId = locationId;
        }
        public decimal LocationPointsPerDollar()
        {
            decimal pointsPerDollar = 0;
            decimal points = 0;
            decimal dollars = 0;
            //look for any setting where the location is explicitly called out
            XElement explicitIncludePointOffer = PointsEarnedSettings.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Includes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == LocationId) > 0).FirstOrDefault();
            List<XElement> explicitExcludePointOffers = PointsEarnedSettings.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Excludes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == LocationId) == 0).ToList();
            XElement nonExplicitPointOffer = PointsEarnedSettings.FirstOrDefault(x => !x.HasElements);
            if (explicitIncludePointOffer != null)
            {
                //LOCATION Element
                points = decimal.Parse(explicitIncludePointOffer.Attribute("points")?.Value);
                dollars = decimal.Parse(explicitIncludePointOffer.Attribute("dollars")?.Value);
                pointsPerDollar = points / dollars;
            }
            else if (explicitExcludePointOffers != null && explicitExcludePointOffers.Count() > 0)
            {
                //SETTING Elements
                foreach (XElement pointOffer in explicitExcludePointOffers)
                {
                    if (pointOffer.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == LocationId) == 0)
                    {
                        points = decimal.Parse(pointOffer.Attribute("points")?.Value);
                        dollars = decimal.Parse(pointOffer.Attribute("dollars")?.Value);
                        pointsPerDollar = points / dollars;
                        break;
                    }
                }
            }
            else if (nonExplicitPointOffer != null)
            {
                //SETTING Element
                points = decimal.Parse(nonExplicitPointOffer.Attribute("points")?.Value);
                dollars = decimal.Parse(nonExplicitPointOffer.Attribute("dollars")?.Value);
                pointsPerDollar = points / dollars;
            }

            return pointsPerDollar;
        }

        public decimal LocationMultiplierForOrderTime(List<XElement> multiplierTimeSettings, DateTime orderTime)
        {
            decimal multiplier = 1;
            int beginHour = 0;
            int endHour = 0;
            int orderDateTime = int.Parse(orderTime.ToString("HHmm"));
            if (multiplierTimeSettings != null && multiplierTimeSettings.Count > 0)
            {
                //get only the location multipliers by time
                List<XElement> timeMultipliers = multiplierTimeSettings.Where(setting => string.IsNullOrEmpty(setting.Attribute("id")?.Value)).ToList();
                List<XElement> explicitIncludeTimeMultipliers = timeMultipliers.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Includes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == LocationId) > 0).ToList();
                List<XElement> explicitExcludeTimeMultipliers = timeMultipliers.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Excludes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == LocationId) == 0).ToList();
                List<XElement> nonExplicitTimeMultipliers = timeMultipliers.Where(x => x.Attribute("location-type")?.Value == ((int)RewardsLocationType.All).ToString()).ToList();

                if (explicitIncludeTimeMultipliers != null && explicitIncludeTimeMultipliers.Count > 0)
                {
                    foreach (XElement includeMultiplier in explicitIncludeTimeMultipliers)
                    {
                        //LOCATION Element
                        int.TryParse(includeMultiplier.Attribute("begin-hour")?.Value, out beginHour);
                        int.TryParse(includeMultiplier.Attribute("end-hour")?.Value, out endHour);

                        if ((orderDateTime >= beginHour && orderDateTime <= endHour) || (beginHour == 0 && endHour == 0))
                        {
                            multiplier = decimal.Parse(includeMultiplier.Attribute("points-multiplier")?.Value);
                            break;
                        }
                    }
                }

                if (explicitExcludeTimeMultipliers != null && explicitExcludeTimeMultipliers.Count > 0 && multiplier == 1)
                {
                    foreach (XElement excludeMultiplier in explicitExcludeTimeMultipliers)
                    {
                        if (excludeMultiplier.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == LocationId) == 0)
                        {
                            //SETTING Element
                            int.TryParse(excludeMultiplier.Attribute("begin-hour")?.Value, out beginHour);
                            int.TryParse(excludeMultiplier.Attribute("end-hour")?.Value, out endHour);

                            if ((orderDateTime >= beginHour && orderDateTime <= endHour) || (beginHour == 0 && endHour == 0))
                            {
                                multiplier = decimal.Parse(excludeMultiplier.Attribute("points-multiplier")?.Value);
                                break;
                            }
                        }
                    }
                }

                if (nonExplicitTimeMultipliers != null && multiplier == 1)
                {
                    foreach (XElement includeOffer in nonExplicitTimeMultipliers)
                    {
                        //SETTING Element
                        int.TryParse(includeOffer.Attribute("begin-hour")?.Value, out beginHour);
                        int.TryParse(includeOffer.Attribute("end-hour")?.Value, out endHour);

                        if ((orderDateTime >= beginHour && orderDateTime <= endHour) || (beginHour == 0 && endHour == 0))
                        {
                            multiplier = decimal.Parse(includeOffer.Attribute("points-multiplier")?.Value);
                            break;
                        }
                    }
                }
            }

            Log.Logger.Publish(Log.LogLevel.Informational, $"Super Rewards Program - Guest account local ID: " + GuestAccountLocalId + " LocationID: " + LocationId + " Location points multiplier: " + multiplier);
            return multiplier;
        }

        public decimal LocationDollarsPerPoint(List<XElement> pointsUsedSettings, string locationId, out decimal minDollarUse)
        {
            decimal dollarsPerPoint = 0;
            decimal points = 0;
            decimal dollars = 0;
            minDollarUse = 1;
            //look for any setting where the location is explicitly called out
            XElement explicitIncludePointOffer = pointsUsedSettings.Descendants("LOCATION").FirstOrDefault(loc => loc.Attribute("id")?.Value == locationId && loc.Parent.Attribute("location-type")?.Value == ((int)RewardsLocationType.Includes).ToString());
            List<XElement> explicitExcludePointOffers = pointsUsedSettings.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Excludes).ToString()).ToList();
            XElement nonExplicitPointOffer = pointsUsedSettings.FirstOrDefault(x => !x.HasElements);
            if (explicitIncludePointOffer != null)
            {
                //when youre including locations
                //LOCATION Element
                points = decimal.Parse(explicitIncludePointOffer.Parent.Attribute("points")?.Value);
                dollars = decimal.Parse(explicitIncludePointOffer.Parent.Attribute("dollars")?.Value);
                minDollarUse = decimal.Parse(explicitIncludePointOffer.Parent.Attribute("minRedeemDollars")?.Value);
                dollarsPerPoint = dollars / points;
            }
            else if (explicitExcludePointOffers != null && explicitExcludePointOffers.Count() > 0)
            {
                //SETTING Elements
                //when you explicitly set excluding locations
                foreach (XElement pointOffer in explicitExcludePointOffers)
                {
                    if (pointOffer.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0)
                    {
                        points = decimal.Parse(pointOffer.Attribute("points")?.Value);
                        dollars = decimal.Parse(pointOffer.Attribute("dollars")?.Value);
                        minDollarUse = decimal.Parse(pointOffer.Attribute("minRedeemDollars")?.Value);
                        dollarsPerPoint = dollars / points;
                        break;
                    }
                }
            }
            else if (nonExplicitPointOffer != null)
            {
                //SETTING Element
                //no include/exclude rules - applies to all locations
                points = decimal.Parse(nonExplicitPointOffer.Attribute("points")?.Value);
                dollars = decimal.Parse(nonExplicitPointOffer.Attribute("dollars")?.Value);
                minDollarUse = decimal.Parse(nonExplicitPointOffer.Attribute("minRedeemDollars")?.Value);
                dollarsPerPoint = dollars / points;
            }

            Log.Logger.Publish(Log.LogLevel.Informational, $"Super Rewards Program - LocationID: " + locationId + " Points per dollar: " + dollarsPerPoint);
            return dollarsPerPoint;
        }
    }
}
