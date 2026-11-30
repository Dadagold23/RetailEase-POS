using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    public class BaseConfigurableAccrualRewardsProgram : BaseRewardsProgram
    {
        internal enum SettingType
        {
            PointsEarned = 1,
            PointsMultiplier = 2,
            Offers = 3
        }

        internal enum LocationType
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
            DoAccrualOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, false, true);
        }

        private decimal LocationPointsPerDollar(List<XElement> pointsEarnedSettings, string locationId)
        {
            decimal pointsPerDollar = 0;
            decimal points = 0;
            decimal dollars = 0;
            //look for any setting where the location is explicitly called out
            XElement explicitIncludePointOffer = pointsEarnedSettings.Where(setting => setting.Attribute("location-type")?.Value == ((int)LocationType.Includes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) > 0).FirstOrDefault();
            List<XElement> explicitExcludePointOffers = pointsEarnedSettings.Where(setting => setting.Attribute("location-type")?.Value == ((int)LocationType.Excludes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0).ToList();
            XElement nonExplicitPointOffer = pointsEarnedSettings.FirstOrDefault(x => !x.HasElements);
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
                    if (pointOffer.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0)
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
            Log.Logger.Publish(Log.LogLevel.Informational, $"points per dollar {pointsPerDollar}");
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
                List<XElement> timeMultipliers = multiplierTimeSettings.Where(setting => string.IsNullOrEmpty(setting.Attribute("id")?.Value)).ToList();
                List<XElement> explicitIncludeTimeMultipliers = timeMultipliers.Where(setting => setting.Attribute("location-type")?.Value == ((int)LocationType.Includes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) > 0).ToList();
                List<XElement> explicitExcludeTimeMultipliers = timeMultipliers.Where(setting => setting.Attribute("location-type")?.Value == ((int)LocationType.Excludes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0).ToList();
                List<XElement> nonExplicitTimeMultipliers = timeMultipliers.Where(x => x.Attribute("location-type")?.Value == ((int)LocationType.All).ToString()).ToList();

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
                        if (excludeMultiplier.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0)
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
            Log.Logger.Publish(Log.LogLevel.Informational, $"multiplier {multiplier}");
            return multiplier;
        }

        private decimal ItemMultiplier(List<XElement> multiplierItemSettings, XElement item, string locationId, DateTime orderTime)
        {
            decimal multiplier = 1;
            int beginHour = 0;
            int endHour = 0;
            int orderDateTime = int.Parse(orderTime.ToString("HHmm"));
            if (multiplierItemSettings != null && multiplierItemSettings.Count > 0)
            {
                List<XElement> itemMultipliers = multiplierItemSettings.Where(setting => !string.IsNullOrEmpty(setting.Attribute("id")?.Value)).ToList();
                List<XElement> explicitIncludeLocationItemMultipliers = itemMultipliers.Where(setting => setting.Attribute("location-type")?.Value == ((int)LocationType.Includes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) > 0).ToList();
                List<XElement> explicitExcludeLocationItemMultipliers = itemMultipliers.Where(setting => setting.Attribute("location-type")?.Value == ((int)LocationType.Excludes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0).ToList();
                List<XElement> nonExplicitItemMultipliers = itemMultipliers.Where(x => x.Attribute("location-type")?.Value == ((int)LocationType.All).ToString()).ToList();

                if (explicitIncludeLocationItemMultipliers != null && explicitIncludeLocationItemMultipliers.Count > 0)
                {
                    //LOCATION Element
                    foreach (XElement multiplierSetting in explicitIncludeLocationItemMultipliers)
                    {
                        string id = multiplierSetting.Attribute("id")?.Value;
                        XElement attribute = item.Descendants("ATTRIBUTE").FirstOrDefault(attr => attr.Attribute("name")?.Value == id || attr.Attribute("value")?.Value == id);
                        Log.Logger.Publish(Log.LogLevel.Debug, $"Attribute {id} was found on item {item.Attribute("posid")?.Value} : {attribute != null}");
                        if (attribute != null || string.IsNullOrEmpty(id))
                        {
                            int.TryParse(multiplierSetting.Attribute("begin-hour")?.Value, out beginHour);
                            int.TryParse(multiplierSetting.Attribute("end-hour")?.Value, out endHour);
                            Log.Logger.Publish(Log.LogLevel.Debug, $"Setting has begin-hour = {beginHour} and end-hour = {endHour}");
                            if ((orderDateTime >= beginHour && orderDateTime <= endHour) || (beginHour == 0 && endHour == 0))
                            {
                                multiplier = decimal.Parse(multiplierSetting.Attribute("points-multiplier")?.Value);
                                Log.Logger.Publish(Log.LogLevel.Debug, $"Setting multiplier to {multiplier}");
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
                            Log.Logger.Publish(Log.LogLevel.Debug, $"Attribute {id} was found on item {item.Attribute("posid")?.Value} : {attribute != null}");
                            if (attribute != null || string.IsNullOrEmpty(id))
                            {
                                int.TryParse(excludeMultiplier.Attribute("begin-hour")?.Value, out beginHour);
                                int.TryParse(excludeMultiplier.Attribute("end-hour")?.Value, out endHour);
                                Log.Logger.Publish(Log.LogLevel.Debug, $"Setting has begin-hour = {beginHour} and end-hour = {endHour}");
                                if ((orderDateTime >= beginHour && orderDateTime <= endHour) || (beginHour == 0 && endHour == 0))
                                {
                                    multiplier = decimal.Parse(excludeMultiplier.Attribute("points-multiplier")?.Value);
                                    Log.Logger.Publish(Log.LogLevel.Debug, $"Setting multiplier to {multiplier}");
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
                        Log.Logger.Publish(Log.LogLevel.Debug, $"Attribute {id} was found on item {item.Attribute("posid")?.Value} : {attribute != null}");
                        if (attribute != null || string.IsNullOrEmpty(id))
                        {
                            int.TryParse(multiplierSetting.Attribute("begin-hour")?.Value, out beginHour);
                            int.TryParse(multiplierSetting.Attribute("end-hour")?.Value, out endHour);
                            Log.Logger.Publish(Log.LogLevel.Debug, $"Setting has begin-hour = {beginHour} and end-hour = {endHour}");
                            if ((orderDateTime >= beginHour && orderDateTime <= endHour) || (beginHour == 0 && endHour == 0))
                            {
                                multiplier = decimal.Parse(multiplierSetting.Attribute("points-multiplier")?.Value);
                                Log.Logger.Publish(Log.LogLevel.Debug, $"Setting multiplier to {multiplier}");
                            }

                            break;
                        }
                    }
                }
            }

            return multiplier;
        }

        protected override void AccrualReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoAccrualOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, true, true);
        }

        protected override void RedemptionInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            //Method should override this class
        }

        protected override void RedemptionReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            //Method should override this class
        }

        protected override bool WriteOffersToXmlInternal(int guestAccountLocalId, XmlWriter writer, XmlElement orderXml, string locationIdentifier)
        {
            //Method should override this class
            return true;
        }

        /// <summary>
        /// Helper Method to save and calculate the reversal or redemption amount. 
        /// </summary>
        /// <param name="guestAccountLocalId"></param>
        /// <param name="orderIntId"></param>
        /// <param name="orderTenderId"></param>
        /// <param name="orderXml"></param>
        /// <param name="tenderXml"></param>
        protected decimal DoAccrualOrReversal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml, bool isReversal, bool commitAccrual)
        {
            decimal accruedPoints = 0;
            List<XElement> pointOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)SettingType.PointsEarned).ToString()).ToList();
            List<XElement> multiplierOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)SettingType.PointsMultiplier).ToString()).ToList();

            Log.Logger.Publish(Log.LogLevel.Debug, orderXml.OuterXml);
            XmlElement completeOrderXml = orderXml.SelectSingleNode("COMPLETEORDER") as XmlElement;
            if (completeOrderXml == null)
            {
                completeOrderXml = orderXml;
            }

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
                string orderXML = OrderManagement.GetCompleteOrderXml(CompanyCode, originalOrderId);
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
            decimal locationMultiplier = LocationMultiplierForOrderTime(multiplierOffers, locationId, orderDateTime); //only will return if there is not an ID on the setting.
            XmlNodeList orderItems;
            if (isReversal)
            {
                orderItems = orderXml.SelectNodes("ORDERITEM");
            }
            else
            {
                if (completeOrderXml.Name == "ORDER")
                {
                    orderItems = orderXml.SelectNodes("./ITEM");
                }
                else
                {
                    orderItems = orderXml.SelectNodes("COMPLETEORDER/ORDER/ITEM");
                }

            }

            if (pointsPerDollar > 0)
            {
                foreach (XmlElement orderItem in orderItems)
                {
                    decimal itemPoints = 0;
                    int roundedItemPrice = 0;
                    decimal itemMultiplier = ItemMultiplier(multiplierOffers, XElement.Parse(orderItem.OuterXml), locationId, orderDateTime); //only will return if there is an ID on the setting.  end and start are not necessary but will be taken into consideration if they are available.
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
                    itemPoints = roundedItemPrice * pointsPerDollar * effectiveMultiplier * quantity;
                    accruedPoints += itemPoints;
                }
            }
            Log.Logger.Publish(Log.LogLevel.Informational, $"{accruedPoints}");
            if (accruedPoints > 0)
            {
                if (isReversal)
                {
                    accruedPoints = accruedPoints * -1;
                }


                if (commitAccrual)
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"falling into commit accrual");
                    RewardsProgramManager.AdjustRewardsPoints(CompanyCode, guestAccountLocalId, orderTenderId, accruedPoints);
                }
            }
            else
            {
                accruedPoints = 0;
            }


            return accruedPoints;
        }

        protected override decimal GetPendingPointsForOrderInternal(int guestAccountLocalId, XmlElement orderXml, string locaitonIdentifier)
        {
            return DoAccrualOrReversal(guestAccountLocalId, 0, Guid.Empty, orderXml, null, false, false);
        }

    }
}
