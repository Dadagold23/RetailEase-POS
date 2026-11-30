using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    public class SuperRewardRedemption
    {
        public void CalculateRedemption(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml, bool isReversal, XElement programSettingsXml, string companyCode)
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
                int offerType = int.Parse(redeemedOffer.Attributes["type"].Value);
                //3 is Cash Redemption
                if (offerType == 3)
                {
                    decimal tenderAmount = Decimal.Parse(tenderXml.GetAttribute("amount"));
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
                    List<XElement> pointOffers = programSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.CashOffers).ToString()).ToList();
                    decimal minimumDollarValue = 0;
                    LocationSpecificRewards locationRewards = new LocationSpecificRewards();
                    decimal dollarToPoint = locationRewards.LocationDollarsPerPoint(pointOffers, orderLocationId, out minimumDollarValue);
                    //calcualate the redemption value. Amount Comes in Positve
                    pointValue += (tenderAmount / dollarToPoint) * (isReversal ? -1 : 1);
                }
                //6 is item redemption
                if (offerType == 6)
                {
                    decimal redeemedOfferPoints = decimal.Parse(redeemedOffer.Attributes["points"].Value);
                    pointValue += redeemedOfferPoints;
                }
                //Multi-Purchase Item
                if (offerType == 5)
                {
                    string rewardsItemId = redeemedOffer.Attributes["id"].Value;
                    int quantity = int.Parse(redeemedOffer.Attributes["quantity"].Value);
                    DateTime startDate = DateTime.Parse(redeemedOffer.Attributes["multi-purchase-start-date"]?.Value);

                    GuestAccountLocalItemActivity.RedeemItemActivityReward(companyCode, guestAccountLocalId, rewardsItemId, quantity, startDate);
                }
                //point redemption by item
                if(offerType == 8)
                {
                    List<XElement> pointByItemOffers = programSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.PointsByItemRedemption).ToString()).ToList();
                    //foreach(XElement itemOffer in pointByItemOffers)
                    //{
                    //    if(itemOffer.Attribute("id").Value == redeemedOffer.Attributes["id"].Value)
                    //    {
                    //        decimal points = decimal.TryParse(itemOffer.Attribute("points").Value, out points) ? points:0m;
                    //        decimal dollars = decimal.TryParse(itemOffer.Attribute("dollars").Value, out dollars) ? points : 0m;
                    //        decimal pointsPerDollar = 0;
                    //        if (dollars > 0)
                    //        {
                    //            pointsPerDollar = points / dollars;
                    //        }
                    //        decimal itemPrice = decimal.TryParse(redeemedOffer.Attributes["value"].Value, out itemPrice)?itemPrice: 0m;
                    //        decimal requiredPoints = pointsPerDollar * itemPrice;
                    //        decimal acctTotalPoints = decimal.TryParse(redeemedOffer.Attributes["points"].Value, out acctTotalPoints)?acctTotalPoints: 0m;
                    //        if(acctTotalPoints >= requiredPoints)
                    //        {
                    //            pointValue += requiredPoints;
                    //        }
                    //    }
                    //}
                    decimal tenderAmount = Decimal.Parse(tenderXml.GetAttribute("amount"));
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
                    List<XElement> pointOffers = programSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)RewardsSettingType.PointsByItemRedemption).ToString()).ToList();
                    decimal minimumDollarValue = 0;
                    LocationSpecificRewards locationRewards = new LocationSpecificRewards();
                    decimal dollarToPoint = locationRewards.LocationDollarsPerPoint(pointOffers, orderLocationId, out minimumDollarValue);
                    //calcualate the redemption value. Amount Comes in Positve
                    pointValue += (tenderAmount / dollarToPoint) * (isReversal ? -1 : 1);

                }
            }
            if (pointValue != 0)
            {
                if (!isReversal)
                {
                    pointValue = pointValue * -1;
                }
                RewardsProgramManager.AdjustRewardsPoints(companyCode, guestAccountLocalId, Guid.Parse(orderTenderId.ToString().ToUpper()), pointValue);
            }
        }
    }
}
