using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Common.Extensions;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    class DemoRewards : BaseRewardsProgram
    {
        public override void LoadProgramInternal()
        {
         
        }

        protected override void AccrualInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            Log.Logger.Publish(Log.LogLevel.Informational, $"DemoRewards AccrualInternal for guestAcountLocalId: { guestAccountLocalId }, orderIntId: { orderIntId }, orderTEnderId: { orderTenderId }");
        }

        protected override void AccrualReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            Log.Logger.Publish(Log.LogLevel.Informational, $"DemoRewards AccrualReversalInternal for guestAcountLocalId: { guestAccountLocalId }, orderIntId: { orderIntId }, orderTEnderId: { orderTenderId }");
        }


        protected override void RedemptionInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            Log.Logger.Publish(Log.LogLevel.Informational, $"DemoRewards RedemptionInternal for guestAcountLocalId: { guestAccountLocalId }, orderIntId: { orderIntId }, orderTEnderId: { orderTenderId }");
        }

        protected override void RedemptionReversalInternal(int guestAccountLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml)
        {
            Log.Logger.Publish(Log.LogLevel.Informational, $"DemoRewards ReversalInternal for guestAcountLocalId: { guestAccountLocalId }, orderIntId: { orderIntId }, orderTEnderId: { orderTenderId }");
        }

        protected override bool WriteOffersToXmlInternal(int guestAccountLocalId, XmlWriter writer, XmlElement orderXml, string locationIdentifier)
        {
            //Log.Logger.Publish(Log.LogLevel.Informational, $"DemoRewards ReversalInternal for guestAcountLocalId: { guestAccountLocalId }, orderIntId: { orderIntId }, orderTEnderId: { orderTenderId }");

            bool offerWritten = false;
            foreach (XElement offer in this.ProgramSettingsXml.Elements("OFFER"))
            {
                writer.WriteRaw(offer.ToString());
                offerWritten = true;
            }
            return offerWritten;
        }

        protected override decimal GetPendingPointsForOrderInternal(int guestAccountLocalId, XmlElement orderXml, string locaitonIdentifier)
        {
            if (ProgramSettingsXml.GetAttribute("pendingpoints") != string.Empty)
            {
                return int.Parse(ProgramSettingsXml.GetAttribute("pendingpoints"));
            }
            return 10;
        }
    }
}
