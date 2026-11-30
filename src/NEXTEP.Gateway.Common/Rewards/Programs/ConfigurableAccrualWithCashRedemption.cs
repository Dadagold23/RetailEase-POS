using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    public class ConfigurableAccrualWithCashRedemption : BaseConfigurableAccrualRewardsProgram
    {
        private decimal LocationDollarsPerPoint(List<XElement> pointsUsedSettings, string locationId, out decimal minDollarUse)
        {
            decimal dollarsPerPoint = 0;
            decimal points = 0;
            decimal dollars = 0;
            minDollarUse = 1;
            //look for any setting where the location is explicitly called out
            XElement explicitIncludePointOffer = pointsUsedSettings.Descendants("LOCATION").FirstOrDefault(loc => loc.Attribute("id")?.Value == locationId && loc.Parent.Attribute("location-type")?.Value == ((int)LocationType.Includes).ToString());
            List<XElement> explicitExcludePointOffers = pointsUsedSettings.Where(setting => setting.Attribute("location-type")?.Value == ((int)LocationType.Excludes).ToString()).ToList();
            XElement nonExplicitPointOffer = pointsUsedSettings.FirstOrDefault(x => !x.HasElements);
            if (explicitIncludePointOffer != null)
            {
                //when youre including locations
                //LOCATION Element
                points = decimal.Parse(explicitIncludePointOffer.Parent.Attribute("points")?.Value);
                dollars = decimal.Parse(explicitIncludePointOffer.Parent.Attribute("dollars")?.Value);
                minDollarUse = decimal.Parse(explicitIncludePointOffer.Attribute("minRedeemDollars")?.Value);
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
            Log.Logger.Publish(Log.LogLevel.Debug, $"Dollars per point:{dollarsPerPoint} -- Minimum Redeem Dollars:{minDollarUse}");
            return dollarsPerPoint;
        }

        protected override void RedemptionInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoRedemptionOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, false);
        }

        protected override void RedemptionReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoRedemptionOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, true);
        }

        //private static bool IsLocationAbleToUsePoints(string locationIdentifier, List<XElement> pointOffers)
        //{

        //}

        protected override bool WriteOffersToXmlInternal(int guestAccountLocalId, XmlWriter writer, XmlElement orderXml, string locationIdentifier)
        {
            //Get the current points a customer has.
            decimal currentPoints = RewardsProgramManager.RewardsPoints(CompanyCode, guestAccountLocalId);
            //Get the list of offers from the Rewards ProgramSettingsXML that are of type=SettingType.Offers and redeem-points <= current points
            List<XElement> pointOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)SettingType.Offers).ToString()).ToList();
            //bool canUsePoints = IsLocationAbleToUsePoints(locationIdentifier, pointOffers);
            //Offers are based on a location.  If there is no location, I cannot tell which offers are available.  Trying to determine which offers to show could be more confusing than not showing any at all.
            GuestAccountLocal gal = GuestAccountLocal.GetById(CompanyCode, guestAccountLocalId);
            GuestAccountLocalType galt = GuestAccountLocalType.GetById(CompanyCode, gal.LocalTypeId);
            if (orderXml != null)
            {
                decimal minimumDollarValue = 0;
                decimal dollarToPoint = LocationDollarsPerPoint(pointOffers, locationIdentifier, out minimumDollarValue);

                decimal currentMaxRedemptionDollarValue = currentPoints * dollarToPoint;
                string dollarValue = currentMaxRedemptionDollarValue.ToString("C");
                Log.Logger.Publish(Log.LogLevel.Debug, $"Current Points :{currentPoints} -- Dollars To Point:{dollarToPoint} -- Dollar Value:{dollarValue}");
                //The redemption amount much exceed the minimum. If its does return the offer. 
                if (currentMaxRedemptionDollarValue >= minimumDollarValue)
                {
                    writer.WriteStartElement("OFFER");
                    writer.WriteAttributeString("id", "0");
                    writer.WriteAttributeString("guestAccountLocalId", guestAccountLocalId.ToString());
                    writer.WriteAttributeString("istaxexempt", "true");
                    writer.WriteAttributeString("name", $"Current Value");
                    writer.WriteAttributeString("value", currentMaxRedemptionDollarValue.ToString("0.00"));
                    writer.WriteAttributeString("dollarvalue", dollarValue);
                    writer.WriteAttributeString("points", currentPoints.ToString("0.00"));
                    writer.WriteAttributeString("type", "0");
                    writer.WriteEndElement();
                    return true;
                }
            }
            else
            {
                writer.WriteStartElement("OFFER");
                writer.WriteAttributeString("id", "0");
                writer.WriteAttributeString("program", galt.Name);
                writer.WriteAttributeString("istaxexempt", "true");
                writer.WriteAttributeString("name", $"Current Value");
                writer.WriteAttributeString("value", "Value Varies by Location");
                writer.WriteAttributeString("dollarvalue", "");
                writer.WriteAttributeString("points", currentPoints.ToString("0.00"));
                writer.WriteAttributeString("type", "0");
                writer.WriteEndElement();
                return true;
            }

            return false;
        }

        protected void DoRedemptionOrReversal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml, bool isReversal)
        {
            //Get the amount that was redeemed.
            decimal tenderAmount = Decimal.Parse(tenderXml.GetAttribute("amount"));

            List<XElement> pointOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)SettingType.Offers).ToString()).ToList();

            string orderLocationId = "";

            if (!isReversal)
            {
                XmlElement completeOrderXML = orderXml.SelectSingleNode("//COMPLETEORDER") as XmlElement;
                orderLocationId = completeOrderXML.GetAttribute("locationid");
            }
            else
            {
                XmlElement printReceiptXml = orderXml.SelectSingleNode("//PRINTRECEIPT") as XmlElement;
                orderLocationId = printReceiptXml.GetAttribute("locationid");
            }

            decimal minimumDollarValue = 0;
            decimal dollarToPoint = LocationDollarsPerPoint(pointOffers, orderLocationId, out minimumDollarValue);

            //calcualate the redemption value. Amount Comes in Positve
            decimal pointValue = (tenderAmount / dollarToPoint) * -1;
            //save the redemption value.
            RewardsProgramManager.AdjustRewardsPoints(CompanyCode, guestAccountLocalId, orderTenderId, pointValue);
        }

        /// <summary>
        /// Points needed before a reward is available. will return 0 if a reward is already available
        /// </summary>
        protected override decimal PointsToNextRewardsInternal(int guestAccountLocalId)
        {
            List<XElement> pointsUsedSettings = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)SettingType.Offers).ToString()).ToList();
            //get current points
            decimal currentPoints = RewardsProgramManager.RewardsPoints(CompanyCode, guestAccountLocalId);
            //get point required for first reward
            decimal minimumDollarValue = 0.0m;

            return PointsToNextReward(pointsUsedSettings, currentPoints, out minimumDollarValue);
        }

        private decimal PointsToNextReward(List<XElement> pointsUsedSettings, decimal currentPoints, out decimal minimumDollarValue)
        {
            List<PointSetting> values = new List<PointSetting>();
            minimumDollarValue = 0.0m;
            decimal dollars = 0.0m;
            decimal points = 0.0m;
            decimal minRedeem = 1;
            foreach (XElement setting in pointsUsedSettings)
            {
                decimal.TryParse(setting.Attribute("dollars")?.Value, out dollars);
                decimal.TryParse(setting.Attribute("points")?.Value, out points);
                decimal.TryParse(setting.Attribute("minRedeemDollars")?.Value, out minRedeem);
                if (points > 0)
                {
                    values.Add(new PointSetting(points, dollars, minRedeem, currentPoints));
                }
            }

            PointSetting optimalPointSetting = values.OrderBy(p => p.PointsToNextReward).FirstOrDefault();
            if (optimalPointSetting != null)
            {
                minimumDollarValue = optimalPointSetting.MinimumUsage;
                return optimalPointSetting.PointsToNextReward;
            }

            minimumDollarValue = 0.0m;
            return 0.0m;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="points"></param>
        /// <param name="locationId"></param>
        /// <param name="pointsValue"></param>
        /// <returns>rewards in dollars</returns>
        public decimal GetRewardsValue(decimal points, string locationId, out decimal pointsValue)
        {
            decimal minDollarUse = 0;
            //Get the conversion setting from xml
            List<XElement> pointOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)SettingType.Offers).ToString()).ToList();
            decimal perDollar = this.LocationDollarsPerPoint(pointOffers, locationId, out minDollarUse);
            decimal rewardsValue = points * perDollar;
            pointsValue = perDollar;
            if (rewardsValue > minDollarUse)
            {
                return rewardsValue;
            }
            else
            {
                return 0;
            }
        }
    }

    public class PointSetting
    {
        public PointSetting(decimal points, decimal dollars, decimal minUsage, decimal currentPoints)
        {
            this.Points = points;
            this.Dollars = dollars;
            this.MinimumUsage = minUsage;
            this.CurrentPoints = currentPoints;
        }

        public decimal Points { get; set; }
        public decimal Dollars { get; set; }
        public decimal DollarsPerPoint
        {
            get
            {
                if (Points != 0)
                {
                    return Dollars / Points;
                }

                return 0.0m;
            }
        }
        public decimal MinimumUsage { get; set; }
        public decimal PointsToNextReward
        {
            get
            {
                if (this.DollarsPerPoint == 0)
                {
                    return 0;
                }
                else
                {
                    if (this.CurrentPoints > (this.MinimumUsage * this.DollarsPerPoint))
                    {
                        //already has enough rewards for a redemption, so return 0
                        return 0m;
                    }
                    else
                    {
                        //not enough rewards so points need to hit it. 
                        return (this.MinimumUsage * this.DollarsPerPoint) - this.CurrentPoints;
                    }
                }
            }
        }

        public decimal CurrentPoints { get; set; }


    }
}
