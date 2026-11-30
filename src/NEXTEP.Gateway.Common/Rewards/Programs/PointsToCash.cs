using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    class PointsToCash : BaseRewardsProgram
    {
        //Settings:
        //perdollar is the points conversion rate from dollars. 
        //dollarperpoints is the dollar conversion rate for points.
        //minimumredemption is the minimum dollar amount before a reward will be shown. 

        public override void LoadProgramInternal()
        {

        }

        protected override void AccrualInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoAccrual(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, false, true);
        }

        protected override void AccrualReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            DoAccrual(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml, true, true);
        }

        private decimal DoAccrual(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml, bool isReversal, bool commitAccrual)
        {
            //Get the conversion setting from xml
            decimal perDollar = Decimal.Parse(ProgramSettingsXml.Attribute("perdollar").Value);
            decimal orderSubTotal;
            if (!decimal.TryParse(orderXml.GetAttribute("subtotal"), out orderSubTotal))
            {
                if (!decimal.TryParse(orderXml.GetAttribute("ordertotal"), out orderSubTotal))
                {
                    orderSubTotal = 0;
                }
            }

            //Calculate the conversion.
            decimal pointValue = perDollar * orderSubTotal;

            if (isReversal && pointValue > 0)
            {
                pointValue = pointValue * -1.0m;
            }

            if (commitAccrual)
            {
                //Save the points to the correct transaction. 
                RewardsProgramManager.AdjustRewardsPoints(CompanyCode, guestAccountLocalId, orderTenderId, pointValue);
            }

            return pointValue;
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
            //Get the current points a customer has.
            decimal currentPoints = RewardsProgramManager.RewardsPoints(CompanyCode, guestAccountLocalId);          
            //get the minimum value before rewards will show.
            decimal minimumDollarValue = Decimal.Parse(ProgramSettingsXml.Attribute("minimumredemption").Value);
            //get the conversion rate
            decimal dollarToPoint = Decimal.Parse(ProgramSettingsXml.Attribute("dollarperpoints").Value);
            //Calcuate the redemption amount.
            decimal currentMaxRedemptionDollarValue = currentPoints / dollarToPoint;
            currentMaxRedemptionDollarValue = Math.Floor(currentMaxRedemptionDollarValue * 100m) / 100;
            string dollarValue = currentMaxRedemptionDollarValue.ToString("C");
            GuestAccountLocal gal = GuestAccountLocal.GetById(CompanyCode, guestAccountLocalId);
            GuestAccountLocalType galt = GuestAccountLocalType.GetById(CompanyCode, gal.LocalTypeId);
            //The redemption amount much exceed the minimum. If its does return the offer. 
            if (currentMaxRedemptionDollarValue > minimumDollarValue || orderXml == null)
            {               
                writer.WriteStartElement("OFFER");
                writer.WriteAttributeString("id", "0");
                writer.WriteAttributeString("guestAccountLocalId", guestAccountLocalId.ToString());
                writer.WriteAttributeString("istaxexempt", "true");
                writer.WriteAttributeString("name", $"Points Redemption");
                writer.WriteAttributeString("value", currentMaxRedemptionDollarValue.ToString("0.00"));
                writer.WriteAttributeString("dollarvalue", dollarValue);
                writer.WriteAttributeString("points", currentPoints.ToString("0"));
                writer.WriteAttributeString("type", "0");
                
                writer.WriteEndElement();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Helper Method to save and calculate the reversal or redemption amount. 
        /// </summary>
        /// <param name="guestAccountLocalId"></param>
        /// <param name="orderIntId"></param>
        /// <param name="orderTenderId"></param>
        /// <param name="orderXml"></param>
        /// <param name="tenderXml"></param>
        protected void DoRedemptionOrReversal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml, bool isReversal)
        {
            //Get the amount that was redeemed.
            decimal tenderAmount = Decimal.Parse(tenderXml.GetAttribute("amount"));
            //get the conversion variable.
            decimal dollarToPoint = Decimal.Parse(ProgramSettingsXml.Attribute("dollarperpoints").Value);
            //calcualate the redemption value. Amount Comes in Positve
            decimal pointValue = tenderAmount * dollarToPoint * -1;
            //save the redemption value.
            RewardsProgramManager.AdjustRewardsPoints(CompanyCode, guestAccountLocalId, orderTenderId, pointValue);
        }

        /// <summary>
        /// Points needed before a reward is available. will return 0 if a reward is already available
        /// </summary>
        protected override decimal PointsToNextRewardsInternal(int guestAccountLocalId)
        {
            //get point required for first reward
            decimal minimumDollarValue = Decimal.Parse(ProgramSettingsXml.Attribute("minimumredemption").Value);
            decimal dollarToPoint = Decimal.Parse(ProgramSettingsXml.Attribute("dollarperpoints").Value);
            decimal pointsNeededForReward = minimumDollarValue * dollarToPoint;

            //get current points
            decimal currentPoints = RewardsProgramManager.RewardsPoints(CompanyCode, guestAccountLocalId);

            if (currentPoints > pointsNeededForReward)
            {
                //already has enough rewards for a redemption, so return 0
                return 0m;
            }
            else
            {
                //not enough rewards so points need to hit it. 
                return pointsNeededForReward - currentPoints;
            }
        }

        protected override decimal GetPendingPointsForOrderInternal(int guestAccountLocalId, XmlElement orderXml, string locaitonIdentifier)
        {
            return DoAccrual(guestAccountLocalId, 0, Guid.Empty, orderXml, null, false, false);
        }
    }
}
