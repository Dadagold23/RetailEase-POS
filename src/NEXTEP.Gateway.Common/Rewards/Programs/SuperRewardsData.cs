using System;
using System.Xml;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    public class SuperRewardsData
    {
        public int GuestAccountLocalId { get; set; }
        public int OrderIntId { get; set; }
        public Guid OrderTenderId { get; set; }
        public XmlElement OrderXml { get; set; }
        public XmlElement TenderXml { get; set; }
        public bool IsReversal { get; set; }
        public bool CommitAccrual { get; set; }
        public XElement ProgramSettingsXml { get; set; }
        public string CompanyCode { get; set; }
        public SuperRewardsData(int guestAcctLocalId, int orderIntId, Guid orderTenderId, XmlElement orderXml, XmlElement tenderXml, bool isReversal, bool commitAccrual, XElement programSettingsXml, string companyCode)
        {
            GuestAccountLocalId = guestAcctLocalId;
            OrderIntId = orderIntId;
            OrderTenderId = orderTenderId;
            OrderXml = orderXml;
            TenderXml = tenderXml;
            IsReversal = isReversal;
            CommitAccrual = commitAccrual;
            ProgramSettingsXml = programSettingsXml;
            CompanyCode = companyCode;
        }
    }
}