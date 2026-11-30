using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using System.Data;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    public class SuperRewardsProgram : BaseRewardsProgram
    {
        public int SignOnBonus { get; set; }
        public override void LoadProgramInternal()
        {
        }

        protected override void AccrualInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoAccrualOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, false, true);
        }     

        private List<XElement> LocationFilterList(int guestAccountLocalId, List<XElement> offers, string locationId)
        {
            List<XElement> returnList = new List<XElement>();
            //look for any setting where the location is explicitly called out 
            List<XElement> explicitIncludeOffers = offers.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Includes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) > 0).ToList();
            List<XElement> explicitExcludeOffers = offers.Where(setting => setting.Attribute("location-type")?.Value == ((int)RewardsLocationType.Excludes).ToString() && setting.Descendants("LOCATION").Count(loc => loc.Attribute("id")?.Value == locationId) == 0).ToList();
            List<XElement> nonExplicitOffers = offers.Where(x => x.Attribute("location-type")?.Value == ((int)RewardsLocationType.All).ToString()).ToList();

            if (explicitIncludeOffers != null && explicitIncludeOffers.Count() > 0)
            {
                returnList = explicitIncludeOffers;
            }
            else if (explicitExcludeOffers != null && explicitExcludeOffers.Count() > 0)
            {
                returnList = explicitExcludeOffers;
            }
            else if (nonExplicitOffers != null && nonExplicitOffers.Count() > 0)
            {
                returnList = nonExplicitOffers;
            }

            return returnList;
        }

        protected override void AccrualReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoAccrualOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, true, true);
        }

        protected override void RedemptionInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoRedemptionOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, false);
        }

        protected override void RedemptionReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoRedemptionOrReversal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, true);
        }

        protected override bool WriteOffersToXmlInternal(int guestAccountLocalId, XmlWriter writer, XmlElement orderXml, string locationIdentifier)
        {
            bool hasOffers = false;
            //Get the current points a customer has.
            decimal currentPoints = RewardsProgramManager.RewardsPoints(CompanyCode, guestAccountLocalId);
            //Get the list of offers from the Rewards ProgramSettingsXML that are of type=SettingType.Offers and redeem-points <= current points
            List<XElement> pointOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.CashOffers).ToString()).ToList();
            List<XElement> earnedOffers = ProgramSettingsXml.Elements("SETTING")
                .Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.ItemOffers).ToString() && int.Parse(x.Attribute("redeem-points").Value) <= currentPoints).ToList();
            List<string> rewardsIDsAddedToOffers = new List<string>();
            List<XElement> multiPurchaseSettings = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.MultiItemPurchase).ToString()).ToList();
            List<XElement> pointRedemptionByItemOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.PointsByItemRedemption).ToString()).ToList();
            GuestAccountLocal gal = GuestAccountLocal.GetById(CompanyCode, guestAccountLocalId);
            GuestAccountLocalType galt = GuestAccountLocalType.GetById(CompanyCode, gal.LocalTypeId);
            BaseRewardsProgram rewardsProgram = galt.GetRewardsProgram();
            //Offers are based on a location.  If there is no location, I cannot tell which offers are available.  Trying to determine which offers to show could be more confusing than not showing any at all.

            if (orderXml != null)
            {
                string isMobileAttr = orderXml.GetAttribute("ismobile");
                bool fromMobile = isMobileAttr != string.Empty;
                Log.Logger.Publish(Log.LogLevel.Informational, $"Super Rewards Program - Guest account local ID: " + guestAccountLocalId + " LocationID: " + locationIdentifier + " Is Mobile From XML: " + isMobileAttr + " From Mobile Bool: " + fromMobile.ToString());
                if (pointOffers.Count > 0)
                {
                    decimal minimumDollarValue = 0;
                    LocationSpecificRewards locationRewards = new LocationSpecificRewards();
                    decimal dollarToPoint = locationRewards.LocationDollarsPerPoint(pointOffers, locationIdentifier, out minimumDollarValue);
                    decimal currentMaxRedemptionDollarValue = currentPoints * dollarToPoint;
                    string dollarValue = currentMaxRedemptionDollarValue.ToString("C");
                    //The redemption amount much exceed the minimum. If its does return the offer. 
                    if (currentMaxRedemptionDollarValue >= minimumDollarValue)
                    {
                        writer.WriteStartElement("OFFER");
                        writer.WriteAttributeString("id", "0");
                        writer.WriteAttributeString("istaxexempt", "true");
                        writer.WriteAttributeString("name", $"Current Value");
                        writer.WriteAttributeString("value", currentMaxRedemptionDollarValue.ToString("0.00"));
                        writer.WriteAttributeString("dollarvalue", dollarValue);
                        writer.WriteAttributeString("points", currentPoints.ToString("0.00"));
                        writer.WriteAttributeString("type", "3");
                        writer.WriteEndElement();
                        hasOffers = true;
                    }
                }

                if(earnedOffers.Count > 0 && !fromMobile)
                {
                    List<XElement> locationFilteredEarnedOffers = LocationFilterList(guestAccountLocalId, earnedOffers, locationIdentifier);
                    foreach (XmlElement item in orderXml.SelectNodes("ITEM/child::ATTRIBUTE[@name='RewardsID']"))
                    {
                        //string itemRewardsID = item.GetAttribute("value");
                        string[] itemRewardsIdArray = item.GetAttribute("value").Split(',');
                        foreach (string rewardId in itemRewardsIdArray)
                        {
                            if (!rewardsIDsAddedToOffers.Contains(rewardId))
                            {
                                XElement applicableOffer = locationFilteredEarnedOffers.FirstOrDefault(u => u.Attribute("id").Value == rewardId);
                                if (applicableOffer != null)
                                {
                                    rewardsIDsAddedToOffers.Add(rewardId);
                                    writer.WriteStartElement("OFFER");
                                    writer.WriteAttributeString("id", applicableOffer.Attribute("id").Value);
                                    writer.WriteAttributeString("istaxexempt", "true");
                                    writer.WriteAttributeString("name", $"{applicableOffer.Attribute("title").Value}");
                                    writer.WriteAttributeString("value", item.ParentNode.Attributes["price"].Value);
                                    writer.WriteAttributeString("dollarvalue", string.Format("C", item.ParentNode.Attributes["price"].Value));
                                    writer.WriteAttributeString("points", applicableOffer.Attribute("redeem-points").Value);
                                    writer.WriteAttributeString("pointgroup", "1");
                                    writer.WriteAttributeString("totalpoints", currentPoints.ToString());
                                    writer.WriteAttributeString("type", "6");
                                    writer.WriteEndElement();
                                    hasOffers = true;
                                }
                            }
                        }
                    }
                }

                if(multiPurchaseSettings.Count > 0 && !fromMobile)
                {
                    List<XElement> locationFilteredMultiPurchaseSettings = LocationFilterList(guestAccountLocalId, multiPurchaseSettings, locationIdentifier);

                    foreach (XmlElement item in orderXml.SelectNodes("ITEM/child::ATTRIBUTE[@name='RewardsID']"))
                    {
                        //string itemRewardsID = item.GetAttribute("value");
                        string[] itemRewardsIdArray = item.GetAttribute("value").Split(',');
                        foreach (string rewardId in itemRewardsIdArray)
                        {
                            if (!rewardsIDsAddedToOffers.Contains(rewardId))
                            {
                                XElement applicableOffer = locationFilteredMultiPurchaseSettings.FirstOrDefault(u => u.Attribute("id").Value == rewardId);
                                if (applicableOffer != null)
                                {
                                    rewardsIDsAddedToOffers.Add(rewardId);
                                    int quantityThreshold = int.Parse(applicableOffer.Attribute("multi-purchase-quantity")?.Value);
                                    string specifiedId = applicableOffer.Attribute("id").Value;
                                    DateTime startDate = DateTime.Parse(applicableOffer.Attribute("multi-purchase-start-date")?.Value);

                                    DataTable dt = GuestAccountLocalItemActivity.GetRedeemableItem(CompanyCode, guestAccountLocalId, specifiedId, quantityThreshold, startDate);

                                    if (dt.Rows.Count == 1)
                                    {
                                        DataRow dr = dt.Rows[0];

                                        writer.WriteStartElement("OFFER");
                                        writer.WriteAttributeString("id", rewardId);
                                        writer.WriteAttributeString("istaxexempt", "true");
                                        writer.WriteAttributeString("name", $"{applicableOffer.Attribute("title").Value}");
                                        writer.WriteAttributeString("value", item.ParentNode.Attributes["price"].Value);
                                        writer.WriteAttributeString("dollarvalue", string.Format("C", item.ParentNode.Attributes["price"].Value));
                                        writer.WriteAttributeString("type", "5");
                                        writer.WriteAttributeString("points", "0");
                                        writer.WriteAttributeString("quantity", quantityThreshold.ToString());
                                        writer.WriteAttributeString("multi-purchase-start-date", startDate.ToShortDateString());
                                        writer.WriteEndElement();
                                        hasOffers = true;
                                    }
                                }
                            }
                        }
                    }
                }
                if (pointRedemptionByItemOffers.Count > 0)
                {
                    //Min Dollars
                    decimal minimumDollarValue = 0;
                    LocationSpecificRewards locationRewards = new LocationSpecificRewards();
                    decimal dollarToPoint = locationRewards.LocationDollarsPerPoint(pointRedemptionByItemOffers, locationIdentifier, out minimumDollarValue);

                    //Max Dollars
                    decimal currentMaxRedemptionDollarValue = currentPoints * dollarToPoint;

                    //does the minimum get met?
                    bool minimumMet = false;
                    bool missingRewardId = false;
                    if (currentMaxRedemptionDollarValue >= minimumDollarValue)
                    {
                        minimumMet = true;
                    }

                    //Calculate item value
                    decimal itemTotal = 0.0m;
                    if (minimumMet)
                    {                        
                        string rewardId = pointRedemptionByItemOffers.Attributes("id").FirstOrDefault().Value;
                        if (!string.IsNullOrWhiteSpace(rewardId))
                        {
                            foreach (XmlElement item in orderXml.SelectNodes("ITEM/child::ATTRIBUTE[@name='RewardsID']"))
                            {
                                string[] itemRewardsIdArray = item.GetAttribute("value")?.Split(',');
                                foreach (string itemRewardId in itemRewardsIdArray)
                                {
                                    if (rewardId == itemRewardId)
                                    {
                                        string price = item.ParentNode.Attributes["amountdue"].Value;
                                        decimal dPrice = decimal.Parse(price);
                                        itemTotal += dPrice;
                                        foreach (XmlElement itemMod in item.ParentNode.SelectNodes("ITEM"))
                                        {
                                            string modPrice = itemMod.Attributes["amountdue"].Value;
                                            decimal modDPrice = decimal.Parse(modPrice);
                                            itemTotal += modDPrice;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            missingRewardId = true;
                            Log.Logger.Publish(Log.LogLevel.Informational, $"Missing Reward Id for Super Rewards. Aborting.");
                        }
                    }

                    //if min item is not met then 0 dollars. 
                    if(itemTotal < minimumDollarValue)
                    {
                        itemTotal = 0;
                    }

                    //if you have more dollars then items then set it to the item total. 
                    if(currentMaxRedemptionDollarValue != itemTotal && currentMaxRedemptionDollarValue > itemTotal)
                    {
                        currentMaxRedemptionDollarValue = itemTotal;
                    }

                    //check again if you meet the minimum
                    if (currentMaxRedemptionDollarValue >= minimumDollarValue)
                    {
                        minimumMet = true;
                    }
                    else
                    {
                        minimumMet = false;
                    }

                    string dollarValue = currentMaxRedemptionDollarValue.ToString("C");
                    //The redemption amount much exceed the minimum. If its does return the offer. 
                    if(minimumMet && !missingRewardId)
                    {
                        writer.WriteStartElement("OFFER");
                        writer.WriteAttributeString("id", "0");
                        writer.WriteAttributeString("istaxexempt", "true");
                        writer.WriteAttributeString("name", $"{pointRedemptionByItemOffers.Attributes("title").FirstOrDefault().Value}");
                        writer.WriteAttributeString("value", currentMaxRedemptionDollarValue.ToString("0.00"));
                        writer.WriteAttributeString("dollarvalue", dollarValue);
                        writer.WriteAttributeString("points", currentPoints.ToString("0.00"));
                        writer.WriteAttributeString("type", "8");
                        writer.WriteEndElement();
                        hasOffers = true;
                    }
                }
            }
            else
            {
                if (pointOffers.Count > 0)
                {
                    writer.WriteStartElement("OFFER");
                    writer.WriteAttributeString("guestAccountLocalId", guestAccountLocalId.ToString());
                    writer.WriteAttributeString("id", "0");
                    writer.WriteAttributeString("istaxexempt", "true");
                    writer.WriteAttributeString("name", $"{pointOffers.Attributes("title").FirstOrDefault().Value}");
                    writer.WriteAttributeString("value", "Value Varies by Location");
                    writer.WriteAttributeString("dollarvalue", "");
                    writer.WriteAttributeString("points", currentPoints.ToString("0.00"));
                    writer.WriteAttributeString("type", "0");
                    writer.WriteEndElement();
                    hasOffers = true;
                }
                if(earnedOffers.Count > 0)
                {
                    foreach (XElement offer in earnedOffers)
                    {
                        writer.WriteStartElement("OFFER");
                        writer.WriteAttributeString("guestAccountLocalId", guestAccountLocalId.ToString());
                        writer.WriteAttributeString("id", offer.Attribute("id").Value);
                        writer.WriteAttributeString("istaxexempt", "true");
                        writer.WriteAttributeString("name", $"{offer.Attribute("title").Value}");
                        writer.WriteAttributeString("value", "Value Varies by Location");
                        writer.WriteAttributeString("points", offer.Attribute("redeem-points").Value);
                        writer.WriteAttributeString("pointgroup", "1");
                        writer.WriteAttributeString("totalpoints", currentPoints.ToString());
                        writer.WriteAttributeString("type", offer.Attribute("type").Value);
                        writer.WriteEndElement();
                        hasOffers = true;
                    }
                }
                try
                {
                    if (multiPurchaseSettings!= null && multiPurchaseSettings.Count > 0)
                    {
                        try
                        {
                            foreach (XElement setting in multiPurchaseSettings)
                            {

                                int quantityThreshold = int.Parse(setting.Attribute("multi-purchase-quantity")?.Value);
                                string specifiedId = setting.Attribute("id").Value;
                                DateTime startDate = DateTime.Parse(setting.Attribute("multi-purchase-start-date")?.Value);
                                DataTable dt = GuestAccountLocalItemActivity.GetRedeemableItem(CompanyCode, guestAccountLocalId, specifiedId, quantityThreshold, startDate);
                                if (dt != null && dt.Rows.Count == 1)
                                {
                                    DataRow dr = dt.Rows[0];
                                    writer.WriteStartElement("OFFER");
                                    writer.WriteAttributeString("guestAccountLocalId", guestAccountLocalId.ToString());
                                    writer.WriteAttributeString("id", "0");
                                    writer.WriteAttributeString("istaxexempt", "true");
                                    writer.WriteAttributeString("name", setting.Attribute("title").Value);
                                    writer.WriteAttributeString("value", "Value Varies by Location");
                                    writer.WriteAttributeString("dollarvalue", "");
                                    writer.WriteAttributeString("points", "Free " + specifiedId);
                                    writer.WriteAttributeString("type", "0");
                                    writer.WriteAttributeString("multi-purchase-start-date", "0");
                                    writer.WriteEndElement();
                                    hasOffers = true;
                                }
                            }
                        }
                        catch(Exception ex)
                        {
                            Log.Logger.Publish(ex);
                        }
                    }
                    if (pointRedemptionByItemOffers != null && pointRedemptionByItemOffers.Count  > 0)
                    {
                        writer.WriteStartElement("OFFER");
                        writer.WriteAttributeString("guestAccountLocalId", guestAccountLocalId.ToString());
                        writer.WriteAttributeString("id", "0");
                        writer.WriteAttributeString("istaxexempt", "true");
                        writer.WriteAttributeString("name", $"{pointRedemptionByItemOffers?.Attributes("title")?.FirstOrDefault().Value}");
                        writer.WriteAttributeString("value", "Value Varies by Location");
                        writer.WriteAttributeString("dollarvalue", "");
                        writer.WriteAttributeString("points", currentPoints.ToString("0.00"));
                        writer.WriteAttributeString("type", "0");
                        writer.WriteEndElement();
                        hasOffers = true;
                    }
                } catch( Exception ex)
                {
                    Log.Logger.Publish(ex);
                }
            }
            return hasOffers;
        }

        public void WriteRewardOffersToXml(XmlWriter writer, decimal currentPoints, List<RewardOfferData> rewardOfferList)
        {
            foreach(RewardOfferData offer in rewardOfferList)
            {

            }
        }

        public void ProcessOrderItemData(XmlWriter writer, bool hasOffers, decimal currentPoints, List<RewardOfferData> rewardOfferList, List<OrderItemData> orderItemList)
        {
            foreach (OrderItemData item in orderItemList)
            {
                ProcessRewardIdListsData(writer, hasOffers, currentPoints, rewardOfferList, item);
            }
        }

        private void ProcessRewardIdListsData(XmlWriter writer, bool hasOffers, decimal currentPoints, List<RewardOfferData> rewardOfferList, OrderItemData item)
        {
            foreach (string rewardId in item.rewardIdList)
            {
                ProcessRewardOfferData(writer, hasOffers, currentPoints, rewardOfferList, item, rewardId);
            }
        }

        private void ProcessRewardOfferData(XmlWriter writer, bool hasOffers, decimal currentPoints, List<RewardOfferData> rewardOfferList, OrderItemData item, string rewardId)
        {
            foreach (RewardOfferData rewardOffer in rewardOfferList)
            {
                GenerateOfferOnMatchingRewardId(writer, hasOffers, currentPoints, item, rewardId, rewardOffer);
            }
        }

        private void GenerateOfferOnMatchingRewardId(XmlWriter writer, bool hasOffers, decimal currentPoints, OrderItemData item, string rewardId, RewardOfferData rewardOffer)
        {
            if (rewardId == rewardOffer.id)
            {
                if (currentPoints >= GetRequiredPointValue(rewardOffer.points, rewardOffer.dollars, item.price))
                {
                    CreatePointRedemptionByItemOfferXml(item.price, rewardOffer, currentPoints, writer);
                    hasOffers = true;
                }
            }
        }

        public decimal GetRequiredPointValue(decimal rewardPoints, decimal rewardDollars, decimal itemPrice)
        {
            if (rewardPoints == 0 || rewardDollars == 0 || itemPrice == 0)
            {
                return 0;
            }
            return (rewardPoints / rewardDollars) * itemPrice;
        }

        public class RewardOfferData
        {
            public string id { get; set; }
            public decimal points { get; set; }
            public decimal dollars { get; set; }
            public string title { get; set; }
            public int type { get; set; }
        }
        public class OrderItemData
        {
            public decimal price { get; set; }
            public List<string> rewardIdList { get; set; }
        }
        public List<RewardOfferData> CreateRewardOfferList(List<XElement>pointRedemptionByItemOffers)
        {
            List<RewardOfferData> rewardOfferList = new List<RewardOfferData>();
            foreach (XElement redemptionOffer in pointRedemptionByItemOffers)
            {
                decimal points = decimal.TryParse(redemptionOffer.Attribute("points").Value, out points) ? points : 0m;
                decimal dollars = decimal.TryParse(redemptionOffer.Attribute("dollars").Value, out dollars) ? dollars : 0m;
                int offerType = int.TryParse(redemptionOffer.Attribute("type").Value, out offerType) ? offerType : 0;
                RewardOfferData rewardOffer = new RewardOfferData();
                rewardOffer.id = redemptionOffer.Attribute("id").Value;
                rewardOffer.points = points;
                rewardOffer.dollars = dollars;
                rewardOffer.title = redemptionOffer.Attribute("title").Value;
                rewardOffer.type = offerType;
                rewardOfferList.Add(rewardOffer);
            }
            return rewardOfferList;
        }
        public List<OrderItemData> CreateOrderItemList(XmlNodeList orderItems)
        {
            decimal itemPrice;
            List<OrderItemData> orderItemList = new List<OrderItemData>();
            foreach (XmlNode item in orderItems)
            {
                List<string> j = new List<string>();
                foreach (XmlNode attrNode in item.SelectNodes("ATTRIBUTE"))
                {
                    if (!string.IsNullOrEmpty(attrNode.Attributes["name"].Value) && attrNode.Attributes["name"].Value == "RewardsID")
                    {
                        if (!string.IsNullOrEmpty(attrNode.Attributes["value"].Value))
                        {
                            string[] rewardIds = attrNode.Attributes["value"].Value.Split(',');
                            foreach (string id in rewardIds)
                            {
                                j.Add(id);
                            }
                        }
                    }
                }
                OrderItemData orderItem = new OrderItemData();
                orderItem.price = decimal.TryParse(item.Attributes["price"].Value, out itemPrice) ? itemPrice : 0.00m;
                orderItem.rewardIdList = j;
                orderItemList.Add(orderItem);
            }
            return orderItemList;
        }

        public List<OrderItemData> CreateOrderItemList(XmlNodeList orderItems, string rewardsID)
        {
            decimal itemPrice;
            List<OrderItemData> orderItemList = new List<OrderItemData>();
            foreach (XmlNode item in orderItems)
            {
                List<string> j = new List<string>();
                foreach (XmlNode attrNode in item.SelectNodes("ATTRIBUTE"))
                {
                    if (!string.IsNullOrEmpty(attrNode.Attributes["name"].Value) && attrNode.Attributes["name"].Value == "RewardsID")
                    {
                        if (!string.IsNullOrEmpty(attrNode.Attributes["value"].Value))
                        {
                            string[] rewardIds = attrNode.Attributes["value"].Value.Split(',');
                            foreach (string id in rewardIds)
                            {
                                j.Add(id);
                            }
                        }
                    }
                }
                OrderItemData orderItem = new OrderItemData();
                orderItem.price = decimal.TryParse(item.Attributes["price"].Value, out itemPrice) ? itemPrice : 0.00m;
                orderItem.rewardIdList = j;
                orderItemList.Add(orderItem);
            }
            return orderItemList;
        }

        public void CreatePointRedemptionByItemOfferXml(decimal itemPrice, RewardOfferData rewardOffer, decimal currentPoints, XmlWriter writer)
        {
            writer.WriteStartElement("OFFER");
            writer.WriteAttributeString("id", rewardOffer.id);
            writer.WriteAttributeString("istaxexempt", "true");
            writer.WriteAttributeString("name", rewardOffer.title);
            writer.WriteAttributeString("value", itemPrice.ToString("0.00"));
            writer.WriteAttributeString("dollarvalue", "");
            writer.WriteAttributeString("points", currentPoints.ToString("0.00"));
            writer.WriteAttributeString("type", rewardOffer.type.ToString());
            writer.WriteEndElement();
        }

        protected decimal DoAccrualOrReversal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml, bool isReversal, bool commitAccrual)
        {
            SuperRewardAccrual accrual = new SuperRewardAccrual(new SuperRewardsData(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, isReversal, commitAccrual, ProgramSettingsXml, CompanyCode));
           
            return accrual.CalculateAccruedPoints();
        }
        protected override decimal GetPendingPointsForOrderInternal(int guestAccountLocalId, XmlElement orderXml, string locaitonIdentifier)
        {
            return DoAccrualOrReversal(guestAccountLocalId, 0, Guid.Empty, orderXml, null, false, false);
        }
        protected void DoRedemptionOrReversal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml, bool isReversal)
        {
            SuperRewardRedemption redemption = new SuperRewardRedemption();
            redemption.CalculateRedemption(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, isReversal, ProgramSettingsXml, CompanyCode);
        }
        public decimal[] GetRewardsValueRange(decimal points, string locationId, out decimal pointsValue)
        {
            decimal[] ary = new decimal[4] { 0, 0, 0, 0 };
            pointsValue = 0;
            if (points == 0)
            {
                return ary;
            }
            decimal cashRedemptionRewardsValue = 0;
            decimal minCashRedemptionDollarUse = 0;
            decimal minCashPointsRedemption = 0;
            decimal minItemDollarValue = 0;
            decimal maxItemDollarValue = 0;
            //Get the conversion setting from xml
            List<XElement> cashOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.CashOffers).ToString()).ToList();
            List<XElement> itemOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.ItemOffers).ToString() && x.Attribute("redeem-points")?.Value != null).ToList();
            LocationSpecificRewards locationRewards = new LocationSpecificRewards();
            decimal perDollar = locationRewards.LocationDollarsPerPoint(cashOffers, locationId, out minCashRedemptionDollarUse);
            decimal rewardsValue = points * perDollar;
            pointsValue = perDollar;
            if (rewardsValue > minCashRedemptionDollarUse)
            {
                cashRedemptionRewardsValue = rewardsValue;
            }
            minCashPointsRedemption = minCashRedemptionDollarUse * perDollar;
            Guid locationGuid = Guid.Parse(locationId);
            Locations location = Locations.GetLocation(locationId);
            string menuId = Common.API.MenuManagement.FindActiveLocationMenuId(location.Company, locationId);
            OrderProcess.OrderProcess orderProcess = new NEXTEP.Gateway.OrderProcess.OrderProcess(location.Company, locationGuid, menuId, false, true);
            OrderProcess.Item.ItemCollection items = orderProcess.Items; 
            //check all the items
            foreach (XElement pointOffer in itemOffers)
            {
                string rewardsId = pointOffer.Attribute("id").Value;
                decimal? redemptionPoints = 0;
                redemptionPoints = decimal.Parse(pointOffer.Attribute("redeem-points")?.Value);
                int numberOfTheseAbleToRedeem = (int)(points / redemptionPoints);
                if (redemptionPoints != null && redemptionPoints != 0)
                {
                    if (items.Any(x => x.Value.Attributes.Any(y => y.Key.ToLower() == "rewardsid")))
                    {
                        List<OrderProcess.Item.Item> itemList = items.Where(i => i.Value.Attributes.Any(a => a.Key.ToLower() == "rewardsid" && a.Value.Value.ToLower() == rewardsId.ToLower())).Select(u => u.Value).ToList();
                        foreach (OrderProcess.Item.Item item in itemList)
                        {
                            decimal? itemPrice = item.GetFirstPrice().ItemPrice;
                            if (itemPrice.HasValue)
                            {
                                decimal howMuchICanAffordWithPoints = itemPrice.Value * numberOfTheseAbleToRedeem;

                                if ((howMuchICanAffordWithPoints < minItemDollarValue) || minItemDollarValue == 0)
                                {
                                    minItemDollarValue = howMuchICanAffordWithPoints;
                                }

                                if ((howMuchICanAffordWithPoints > maxItemDollarValue) || maxItemDollarValue == 0)
                                {
                                    maxItemDollarValue = howMuchICanAffordWithPoints;
                                }
                            }
                        }
                    }
                }
            }
            ary[2] = minItemDollarValue <= cashRedemptionRewardsValue || minItemDollarValue == 0 ? minItemDollarValue : cashRedemptionRewardsValue;
            ary[3] = (maxItemDollarValue >= cashRedemptionRewardsValue ? maxItemDollarValue : cashRedemptionRewardsValue);
            ary[0] = (ary[2]) / ((decimal)points);
            ary[1] =(ary[3]) / ((decimal)points); 
            return ary;
        }
        protected override void ActivationInternal(int? orderIndId, XmlElement orderXml, XmlElement activationXml)
        {
        }
    }
}