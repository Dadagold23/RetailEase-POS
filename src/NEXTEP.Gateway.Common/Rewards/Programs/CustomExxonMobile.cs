using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    class CustomExxonMobile : BaseRewardsProgram
    {
        private enum SettingType
        {
            PointsEarned = 1,
            PointsMultiplier = 2,
            Offers = 3
        }

        private enum LocationType
        {
            All = 1,
            Includes = 2,
            Excludes = 3
        }

        public override void LoadProgramInternal()
        {
        }

        protected override void AccrualInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoAccrualOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, false);
        }

        private decimal LocationPointsPerDollar(List<XElement> pointsEarnedSettings, string locationId)
        {
            decimal pointsPerDollar = 0;
            decimal points = 0;
            decimal dollars = 0;
            //look for any setting where the location is explicitly called out
            XElement explicitIncludePointOffer = pointsEarnedSettings.Descendants("LOCATION").FirstOrDefault(loc => loc.Attribute("id")?.Value == locationId && loc.Parent.Attribute("location-type")?.Value == ((int)LocationType.Includes).ToString());
            List<XElement> explicitExcludePointOffers = pointsEarnedSettings.Where(setting => setting.Attribute("location-type")?.Value == ((int)LocationType.Excludes).ToString()).ToList();
            XElement nonExplicitPointOffer = pointsEarnedSettings.FirstOrDefault(x => !x.HasElements);
            if (explicitIncludePointOffer != null)
            {
                //LOCATION Element
                points = decimal.Parse(explicitIncludePointOffer.Parent.Attribute("points")?.Value);
                dollars = decimal.Parse(explicitIncludePointOffer.Parent.Attribute("dollars")?.Value);
                pointsPerDollar = points / dollars;
            }
            else if (explicitExcludePointOffers != null && explicitExcludePointOffers.Count() > 0)
            {
                //SETTING Elements
                foreach (XElement pointOffer in explicitExcludePointOffers)
                {
                    if (pointOffer.Descendants("location").Count(loc => loc.Attribute("id")?.Value == locationId) == 0)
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

        private decimal LocationMultiplierForOrderTime(List<XElement> multiplierTimeSettings, string locationId, DateTime orderTime)
        {
            decimal multiplier = 1;
            int beginHour = 0;
            int endHour = 0;
            int orderDateTime = int.Parse(orderTime.ToString("HHmm"));
            if (multiplierTimeSettings != null && multiplierTimeSettings.Count > 0)
            {
                //get only the location multipliers by time
                List<XElement> timeMultipliers = multiplierTimeSettings.Where(setting => setting.Attribute("begin-hour") != null).ToList();
                List<XElement> explicitIncludeTimeMultipliers = timeMultipliers.Descendants("LOCATION").Where(loc => loc.Attribute("id")?.Value == locationId).ToList();
                List<XElement> explicitExcludeTimeMultipliers = timeMultipliers.Where(setting => setting.Attribute("location-type")?.Value == ((int)LocationType.Excludes).ToString()).ToList();
                List<XElement> nonExplicitTimeMultipliers = timeMultipliers.Where(x => !x.HasElements).ToList();

                if (explicitIncludeTimeMultipliers != null && explicitIncludeTimeMultipliers.Count > 0)
                {
                    foreach (XElement includeMultiplier in explicitIncludeTimeMultipliers)
                    {
                        //LOCATION Element
                        beginHour = int.Parse(includeMultiplier.Parent.Attribute("begin-hour")?.Value);
                        endHour = int.Parse(includeMultiplier.Parent.Attribute("end-hour")?.Value);

                        if (orderDateTime >= beginHour && orderDateTime <= endHour)
                        {
                            multiplier = decimal.Parse(includeMultiplier.Parent.Attribute("points-multiplier")?.Value);
                            break;
                        }
                    }
                }

                if (explicitExcludeTimeMultipliers != null && explicitExcludeTimeMultipliers.Count > 0 && multiplier == 1)
                {
                    foreach (XElement excludeMultiplier in explicitExcludeTimeMultipliers)
                    {
                        if (excludeMultiplier.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0)
                        {
                            //SETTING Element
                            beginHour = int.Parse(excludeMultiplier.Attribute("begin-hour")?.Value);
                            endHour = int.Parse(excludeMultiplier.Attribute("end-hour")?.Value);

                            if (orderDateTime >= beginHour && orderDateTime <= endHour)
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
                        beginHour = int.Parse(includeOffer.Attribute("begin-hour")?.Value);
                        endHour = int.Parse(includeOffer.Attribute("end-hour")?.Value);

                        if (orderDateTime >= beginHour && orderDateTime <= endHour)
                        {
                            multiplier = decimal.Parse(includeOffer.Attribute("points-multiplier")?.Value);
                            break;
                        }
                    }
                }
            }

            return multiplier;
        }

        private decimal ItemMultiplier(List<XElement> multiplierItemSettings, XElement item, string locationId)
        {
            decimal multiplier = 1;
            if (multiplierItemSettings != null && multiplierItemSettings.Count > 0)
            {
                List<XElement> itemMultipliers = multiplierItemSettings.Where(setting => setting.Attribute("begin-hour") == null).ToList();
                List<XElement> explicitIncludeLocationItemMultipliers = itemMultipliers.Descendants("LOCATION").Where(loc => loc.Attribute("id")?.Value == locationId).ToList();
                List<XElement> explicitExcludeLocationItemMultipliers = itemMultipliers.Where(setting => setting.Attribute("location-type")?.Value == ((int)LocationType.Excludes).ToString()).ToList();
                List<XElement> nonExplicitItemMultipliers = itemMultipliers.Where(x => !x.HasElements).ToList();

                if (explicitIncludeLocationItemMultipliers != null && explicitIncludeLocationItemMultipliers.Count > 0)
                {
                    //LOCATION Element
                    foreach (XElement multiplierSetting in explicitIncludeLocationItemMultipliers)
                    {
                        string id = multiplierSetting.Attribute("id")?.Value;
                        XElement attribute = item.Descendants("ATTRIBUTE").FirstOrDefault(attr => attr.Attribute("name")?.Value == id || attr.Attribute("value")?.Value == id);
                        if (attribute != null)
                        {
                            multiplier = decimal.Parse(multiplierSetting.Parent.Attribute("points-multiplier")?.Value);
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
                            if (attribute != null)
                            {
                                multiplier = decimal.Parse(excludeMultiplier.Attribute("points-multiplier")?.Value);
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
                        if (attribute != null)
                        {
                            multiplier = decimal.Parse(multiplierSetting.Attribute("points-multiplier")?.Value);
                            break;
                        }
                    }
                }
            }

            return multiplier;
        }

        protected override void AccrualReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoAccrualOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, true);
        }

        protected override void RedemptionInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoRedemptionOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, false);
        }

        protected override void RedemptionReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoRedemptionOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, true);
        }

        protected override bool WriteOffersToXmlInternal(int guestAccountLocalId, XmlWriter writer, XmlElement orderXml)
        {
            bool hasOffers = false;
            //Get the current points a customer has.
            decimal currentPoints = RewardsProgramManager.RewardsPoints(CompanyCode, guestAccountLocalId);
            //Get the list of offers from the Rewards ProgramSettingsXML that are of type=SettingType.Offers and redeem-points <= current points
            List<XElement> earnedOffers = ProgramSettingsXml.Elements("SETTING")
                .Where(x => x.Attribute("type")?.Value == ((int)SettingType.Offers).ToString() && int.Parse(x.Attribute("redeem-points").Value) <= currentPoints).ToList();
            List<string> rewardsIDsAddedToOffers = new List<string>();
            if (orderXml != null)
            {
                foreach (XmlElement item in orderXml.SelectNodes("ITEM/child::ATTRIBUTE[@name='RewardsID']"))
                {
                    string itemRewardsID = item.GetAttribute("value");
                    if (!rewardsIDsAddedToOffers.Contains(itemRewardsID))
                    {
                        rewardsIDsAddedToOffers.Add(itemRewardsID);
                        XElement applicableOffer = earnedOffers.FirstOrDefault(u => u.Attribute("id").Value == itemRewardsID);
                        if (applicableOffer != null)
                        {
                            writer.WriteStartElement("OFFER");
                            writer.WriteAttributeString("id", applicableOffer.Attribute("id").Value);
                            writer.WriteAttributeString("istaxexempt", "true");
                            writer.WriteAttributeString("name", $"{applicableOffer.Attribute("title").Value}");
                            writer.WriteAttributeString("value", item.ParentNode.Attributes["price"].Value);
                            writer.WriteAttributeString("points", applicableOffer.Attribute("redeem-points").Value);
                            writer.WriteAttributeString("pointgroup", "1");
                            writer.WriteAttributeString("totalpoints", currentPoints.ToString());
                            writer.WriteAttributeString("type", "0");
                            writer.WriteEndElement();
                            hasOffers = true;
                        }
                    }
                }
            }
            else
            {
                foreach (XElement offer in earnedOffers)
                {
                    writer.WriteStartElement("OFFER");
                    writer.WriteAttributeString("id", offer.Attribute("id").Value);
                    writer.WriteAttributeString("istaxexempt", "true");
                    writer.WriteAttributeString("name", $"{offer.Attribute("title").Value}");
                    writer.WriteAttributeString("value", "0");
                    writer.WriteAttributeString("points", offer.Attribute("redeem-points").Value);
                    writer.WriteAttributeString("pointgroup", "1");
                    writer.WriteAttributeString("totalpoints", currentPoints.ToString());
                    writer.WriteAttributeString("type", "0");
                    writer.WriteEndElement();
                }
            }

            return hasOffers;
        }

        protected void DoRedemptionOrReversal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml, bool isReversal)
        {
            decimal pointValue = 0;
            XmlNodeList redeemedOffers;
            if (isReversal)
            {
                redeemedOffers = orderXml.SelectNodes("TENDER/GENERIC/OFFER");
            }
            else
            {
                redeemedOffers = orderXml.SelectNodes("COMPLETEORDER/TENDER/GENERIC/OFFER");
            }

            foreach (XmlNode redeemedOffer in redeemedOffers)
            {
                decimal redeemedOfferPoints = decimal.Parse(redeemedOffer.Attributes["points"].Value);
                pointValue += redeemedOfferPoints;
            }

            if (pointValue > 0)
            {
                if (!isReversal)
                {
                    pointValue = pointValue * -1;
                }

                RewardsProgramManager.AdjustRewardsPoints(CompanyCode, guestAccountLocalId, Guid.Parse(orderTenderId.ToString().ToUpper()), pointValue);
            }
        }

        protected void DoAccrualOrReversal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml, bool isReversal)
        {
            Company comp = Company.GetCompanyFromCompanyIdentifier(CompanyCode);
            decimal accruedPoints = 0;
            List<XElement> pointOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)SettingType.PointsEarned).ToString()).ToList();
            List<XElement> multiplierOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)SettingType.PointsMultiplier).ToString()).ToList();

            Log.Logger.Publish(Log.LogLevel.Debug, orderXml.OuterXml);
            XmlElement completeOrderXml = orderXml.SelectSingleNode("COMPLETEORDER") as XmlElement;
            string locationId = string.Empty;
            DateTime orderDateTime;

            if (isReversal)
            {
                string originalOrderId = string.Empty;
                if (orderXml.Attributes["refund-order-id"] != null)
                {
                    originalOrderId = orderXml.Attributes["refund-order-id"].Value;
                }
                else
                {
                    originalOrderId = orderXml.Attributes["void-order-id"].Value;
                }


                //Get original Order from DB and get OrderDateTime.  orderXml only has dateTime of refund order, and not the order being refunded.
                string orderXML = OrderManagement.GetCompleteOrder(comp.CompanyId, originalOrderId);
                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(orderXML);
                locationId = xDoc.DocumentElement.GetAttribute("locationid");
                orderDateTime = DateTime.Parse(xDoc.DocumentElement.SelectSingleNode("ORDER/ITEM").Attributes["createdate"].Value);
            }
            else
            {
                locationId = completeOrderXml.GetAttribute("locationid");
                orderDateTime = DateTime.Parse(orderXml.GetAttribute("order-datetime").ToString());
            }

            decimal pointsPerDollar = LocationPointsPerDollar(pointOffers, locationId);
            decimal locationMultiplier = LocationMultiplierForOrderTime(multiplierOffers, locationId, orderDateTime);
            XmlNodeList orderItems;
            if (isReversal)
            {
                orderItems = orderXml.SelectNodes("ORDERITEM");
            }
            else
            {
                orderItems = orderXml.SelectNodes("COMPLETEORDER/ORDER/ITEM");
            }

            foreach (XmlElement orderItem in orderItems)
            {
                decimal itemPoints = 0;
                int roundedItemPrice = 0;
                decimal itemMultiplier = ItemMultiplier(multiplierOffers, XElement.Parse(orderItem.OuterXml), locationId);
                decimal effectiveMultiplier = itemMultiplier * locationMultiplier;
                decimal itemPrice = isReversal ? decimal.Parse(orderItem.GetAttribute("item-price")) : decimal.Parse(orderItem.GetAttribute("price"));
                decimal quantity = isReversal ? decimal.Parse(orderItem.GetAttribute("item-quantity")) : decimal.Parse(orderItem.GetAttribute("quantity"));
                foreach (XmlElement modifier in orderItem.SelectNodes("ITEM"))
                {
                    decimal modifierPrice = decimal.Parse(modifier.GetAttribute("price"));
                    decimal modifierQuantity = decimal.Parse(modifier.GetAttribute("quantity"));
                    itemPrice += (modifierPrice * modifierQuantity);
                }

                roundedItemPrice = (int)Math.Round(itemPrice, 0, MidpointRounding.AwayFromZero);
                itemPoints = roundedItemPrice * effectiveMultiplier * quantity;
                accruedPoints += itemPoints;
            }

            if (accruedPoints > 0)
            {
                if (isReversal)
                {
                    accruedPoints = accruedPoints * -1;
                }

                RewardsProgramManager.AdjustRewardsPoints(comp.CompanyIdentifier, guestAccountLocalId, orderTenderId, accruedPoints);
            }

        }
    }
}
