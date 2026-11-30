using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    class ConfigurableAccrualWithItemRedemption : BaseConfigurableAccrualRewardsProgram
    {
        public override void LoadProgramInternal()
        {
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
            List<XElement> earnedOffers = ProgramSettingsXml.Elements("SETTING")
                .Where(x => x.Attribute("type")?.Value == ((int)SettingType.Offers).ToString() && int.Parse(x.Attribute("redeem-points").Value) <= currentPoints).ToList();
            List<string> rewardsIDsAddedToOffers = new List<string>();
            GuestAccountLocal gal = GuestAccountLocal.GetById(CompanyCode, guestAccountLocalId);
            GuestAccountLocalType galt = GuestAccountLocalType.GetById(CompanyCode, gal.LocalTypeId);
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
                            writer.WriteAttributeString("guestAccountLocalId", guestAccountLocalId.ToString());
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
                    writer.WriteAttributeString("program", galt.Name);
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="points"></param>
        /// <param name="locationId"></param>
        /// <param name="pointsValue"></param>
        /// <returns>index 0,1 min max points, 2,3 min max dollars</returns>
        public decimal[] GetRewardsValueRange(decimal points, string locationId, out decimal pointsValue)
        {
            decimal[] ary = new decimal[4] { 0, 0 ,0,0};
            pointsValue = 0;

            if ( points==0)
            {
                return ary;
            }

            List<XElement> pointOffers = ProgramSettingsXml.Elements("SETTING").Where(x => x.Attribute("type")?.Value == ((int)SettingType.Offers).ToString() ||
                                                                                x.Attribute("type")?.Value == "6")
                                                                               .Where(x => x.Attribute("redeem-points")?.Value != null)
                                                                                .ToList();


            Guid locationGuid = Guid.Parse(locationId);
            Locations location = Locations.GetLocation(locationId);

            string menuId = Common.API.MenuManagement.FindActiveLocationMenuId(location.Company, locationId);
            OrderProcess.OrderProcess orderProcess = new NEXTEP.Gateway.OrderProcess.OrderProcess(location.Company, locationGuid, menuId, false, true);
            OrderProcess.Item.ItemCollection items = orderProcess.Items;

            decimal minDollarRedemptionValue = 0.0m;
            decimal maxDollarRedemptionValue = 0.0m;
            //check all the items
            foreach (XElement pointOffer in pointOffers)
            {
                string rewardsId = pointOffer.Attribute("id").Value;

                decimal? redemptionPoints = 0;
                redemptionPoints = decimal.Parse(pointOffer.Attribute("redeem-points")?.Value);

                int numberOfTheseAbleToRedeem = (int)(points / redemptionPoints);

                //decimal pointsPerDollar = 1;


                if (redemptionPoints != null && redemptionPoints != 0)
                {
                    if (items.Any(x => x.Value.Attributes.Any(y => y.Key.ToLower() == "rewardsid")))
                    {
                        List<OrderProcess.Item.Item> itemList = items.Where(i => i.Value.Attributes.Any(a => a.Key.ToLower() =="rewardsid" && a.Value.Value.ToLower() == rewardsId.ToLower())).Select(u => u.Value).ToList();//items.FirstOrDefault(x => x.Key.ToLower() == "rewardsid" && x.Value. ==).Value;

                        foreach (OrderProcess.Item.Item item in itemList)
                        {
                            decimal? itemPrice = item.GetFirstPrice().ItemPrice;
                            if (itemPrice.HasValue)
                            {
                                decimal howMuchICanAffordWithPoints = itemPrice.Value * numberOfTheseAbleToRedeem;

                                if ((howMuchICanAffordWithPoints < minDollarRedemptionValue) || minDollarRedemptionValue == 0)
                                {
                                    minDollarRedemptionValue = howMuchICanAffordWithPoints;
                                }

                                if ((howMuchICanAffordWithPoints > maxDollarRedemptionValue) || maxDollarRedemptionValue == 0)
                                {
                                    maxDollarRedemptionValue = howMuchICanAffordWithPoints;
                                }
                            }
                        }
                    }
                }
            }



            ary[2] = minDollarRedemptionValue;
            ary[3] = maxDollarRedemptionValue;
            ary[0] = (ary[2]) / ((decimal)points);
            ary[1] = (ary[3]) / ((decimal)points);

            return ary;
        }
    }
}
