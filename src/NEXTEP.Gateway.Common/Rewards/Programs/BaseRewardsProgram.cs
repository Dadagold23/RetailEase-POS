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
    public abstract class BaseRewardsProgram
    {

        public RewardsProgramType Program { get; set; }

        public XElement ProgramSettingsXml { get; set; }

        public string CompanyCode { get; set; }

        public void LoadProgram(RewardsProgramType program, XElement programSettingsXml, string companyCode)
        {
            try
            {
                Program = program;
                ProgramSettingsXml = programSettingsXml;
                CompanyCode = companyCode;
                LoadProgramInternal();
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }

        /// <summary>
        /// will write all offers found to the XML. XML will suitable for the TM/clients to use
        /// </summary>
        /// <param name="guestAccountLocalId"></param>
        /// <param name="writer"></param>
        public bool WriteOffersToXml(int guestAccountLocalId, System.Xml.XmlWriter writer, XmlElement orderXml, string locationIdentifier)
        {
            try
            {
                if (guestAccountLocalId > 0 && writer != null)
                {
                    return WriteOffersToXmlInternal(guestAccountLocalId, writer, orderXml, locationIdentifier);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            return false;
        }

        public decimal GetPendingPointsForOrder(int guetAccountLocalId, XmlElement orderXml, string locaitonIdentifier)
        {
            try
            {
                return GetPendingPointsForOrderInternal(guetAccountLocalId, orderXml, locaitonIdentifier);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            return 0m;
        }

        protected abstract decimal GetPendingPointsForOrderInternal(int guestAccountLocalId, XmlElement orderXml, string locaitonIdentifier);

        /// <summary>
        /// process any accrual for the current account and order
        /// accrual logic is custom by rewards program
        /// </summary>
        public void Accrual(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            try
            {
                if (guestAccountLocalId > 0 && orderIntId > 0)
                {
                    AccrualInternal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"Exception doing accrual for guestaccountlocal: { guestAccountLocalId }, orderintid: { orderIntId }, ordertenderid: {orderTenderId}");
                Log.Logger.Publish(ex);
            }
        }


        public void AccrualReversal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            try
            {
                if (guestAccountLocalId > 0 && orderIntId > 0)
                {
                    AccrualReversalInternal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"Exception doing accrual for guestaccountlocal: { guestAccountLocalId }, orderintid: { orderIntId }, ordertenderid: {orderTenderId}");
                Log.Logger.Publish(ex);
            }
        }

        /// <summary>
        /// process any redemptions for the current account and order
        /// redemption logic is custom by rewards program
        /// </summary>
        public void Redemption(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            try
            {
                if (guestAccountLocalId > 0 && orderIntId > 0)
                {
                    RedemptionInternal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"Exception doing Redemption for guestaccountlocal: { guestAccountLocalId }, orderintid: { orderIntId }, ordertenderid: {orderTenderId}");
                Log.Logger.Publish(ex);
            }
        }

        /// <summary>
        /// reverse any accrual/redemption of offers tied the this rewards program
        /// </summary>
        public void RedemptionReversal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            try
            {
                if (guestAccountLocalId > 0 && orderIntId > 0)
                {
                    RedemptionReversalInternal(guestAccountLocalId, orderIntId, orderTenderId, orderXml, tenderXml);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, $"Exception doing Reversal for guestaccountlocal: { guestAccountLocalId }, orderintid: { orderIntId }, ordertenderid: {orderTenderId}");
                Log.Logger.Publish(ex);
            }
        }

        public virtual decimal GetPoints(int guestAccountLocalId)
        {
            decimal result = 0;
            result = RewardsProgramManager.RewardsPoints(CompanyCode, guestAccountLocalId);
            return result;
        }

        public abstract void LoadProgramInternal();


        /// <summary>
        /// call to trigger the default activation logic along with any rewards program specific activation
        /// </summary>
        public virtual void Activation(int? orderIndId, XmlElement orderXml,  XmlElement activationXml)
        {
            ActivationInternal(orderIndId, orderXml, activationXml);
        }

        /// <summary>
        /// write all available offers to the XML
        /// return true if at least one offer was written
        /// </summary>
        protected abstract bool WriteOffersToXmlInternal(int guestAccountLocalId, System.Xml.XmlWriter writer, XmlElement orderXml, string locationIdentifier);

        protected abstract void AccrualInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml);

        protected abstract void AccrualReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml);

        protected abstract void RedemptionInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml);
        protected abstract void RedemptionReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml);

        /// <summary>
        /// override in child class if any special logic needs to execute the first time an account is activated
        /// By default nothing happens when an account is activated other than the normal point accrual (which happens right after this call) 
        /// </summary>
        /// <param name="orderIndId"></param>
        /// <param name="orderXml"></param>
        /// <param name="activationXml"></param>
        protected virtual void ActivationInternal(int? orderIndId, XmlElement orderXml, XmlElement activationXml)
        {

        }

        public decimal PointsToNextReward(int guestAccountLocalId)
        {
            decimal points = 0m;
            try
            {
                points = PointsToNextRewardsInternal(guestAccountLocalId);
                if (points < 0)
                {
                    points = 0m;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            return points;
        }

        protected virtual decimal PointsToNextRewardsInternal(int guestAccountLocalId)
        {
            return 0m;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="points"></param>
        /// <param name="pointsValue"></param>
        /// <returns>returns reward dollars</returns>
        public virtual decimal GetRewardsValue(decimal points, out decimal pointsValue)
        {
            pointsValue = 0;
            decimal? minimumDollarRedemption = decimal.Parse(ProgramSettingsXml.Attribute("minimumredemption")?.Value);
            decimal? dollarPerPoints = decimal.Parse(ProgramSettingsXml.Attribute("dollarperpoints")?.Value);

            if (dollarPerPoints==null||dollarPerPoints==0 || minimumDollarRedemption == null || minimumDollarRedemption == 0)
            {
                return 0;
            }

            pointsValue = 1 / dollarPerPoints.Value;

            if (points * pointsValue < minimumDollarRedemption)
            {
                return 0;
            }
            else
            {
                return points * pointsValue;
            }
        }
    }
}
