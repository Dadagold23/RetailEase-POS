using System.Data;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalStub : GuestAccountLocal
    {
        private XmlElement _commandXml;
        private GuestAccountLocal CreateNewGuestAccountLocalFromDataRow()
        {
            bool noDefaultLimit = _commandXml?.GetAttribute("nodefaultlimit") == null ? false : bool.Parse(_commandXml.GetAttribute("nodefaultlimit"));
            GuestAccountLocal stubAccount = new GuestAccountLocal
            {
                GuestAccountId = 1,
                GuestAccountLocalId = _commandXml?.GetAttribute("guestaccountlocalid") == null ? 1 : int.Parse(_commandXml.GetAttribute("guestaccountlocalid")),
                LocalTypeId = _commandXml?.GetAttribute("localtypeid") == null ? 1 : int.Parse(_commandXml.GetAttribute("localtypeid")),
                Pin = "0000",
                UsageAmount = noDefaultLimit ? 10000 : 100,
                UsageType = _commandXml?.GetAttribute("mocktype") == null ? GuestAccountLocalUsageType.Open : (GuestAccountLocalUsageType)int.Parse(_commandXml.GetAttribute("mocktype")),
                TypeName = "StubAccountType",
                TypeUsageAmount = noDefaultLimit ? 10000 : 100,
                Status = StatusType.Active,
                AutoFundEnabled = true,
                NoDefaultLimit = noDefaultLimit
            };

            return stubAccount;
        }

        public GuestAccountLocalStub(XmlElement commandXml)
        {
            _commandXml = commandXml;
        }

        public override GuestAccountLocal CallGetById(string companyCode, int guestAccountLocalId)
        {
            return CreateNewGuestAccountLocalFromDataRow();
        }        

        public override GuestAccountLocal CallGetByAccountTypeAndPhone(string companyCode, int localTypeId, string phone)
        {
            return CreateNewGuestAccountLocalFromDataRow();
        }

        internal override bool CallLockAccount(string companyCode, int guestAccountLocalId, string locationId, string pcid)
        {
            return true;
        }

        internal override void CallUnlockAccount(string companyCode, int guestAccountLocalId)
        {
            // do nothing
        }
    }
}
