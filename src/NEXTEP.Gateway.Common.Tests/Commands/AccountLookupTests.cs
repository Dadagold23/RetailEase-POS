using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Commands;
using System.Xml;
using Xunit;
using static Xunit.Assert;
namespace Gateway.Common.Tests.Commands
{
	public class AccountLookupTests
	{
        private AccountLookup _lookupCommand;

        private XmlDocument SetupXmlDocument(string xmlString)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlString);
            return doc;
        }

        private GuestAccountLocal GenerateLocalStubAccount(string noDefaultLimit)
        {
            _lookupCommand.CommandXml = SetupXmlDocument($"<ACCOUNTLOOKUP mocktype=\"1\" nodefaultlimit=\"{noDefaultLimit}\" guestaccountlocalid=\"42\" localtypeid=\"24\"></ACCOUNTLOOKUP>");
            GuestAccountLocalStub galStub = new GuestAccountLocalStub(_lookupCommand.CommandXml.DocumentElement);
            GuestAccountLocal stubAccount = galStub.CallGetById("test", 1);
            return stubAccount;
        }

        public AccountLookupTests()
        {
            _lookupCommand = new AccountLookup();
        }

        [Fact(DisplayName = "IsAMock(): When we don't have a attribute for a mock. Return false.")]
        public void GivenCommandHasNoMockAttribute_ReturnFalse()
        {
            _lookupCommand.CommandXml = SetupXmlDocument("<ACCOUNTLOOKUP></ACCOUNTLOOKUP>");
            False(_lookupCommand.IsAMock());
        }

        [Fact(DisplayName = "IsAMock(): We hav an attribute for a mock. Return True.")]
        public void GiveCommandHasAMockAttribute_ReturnTrue()
        {
            _lookupCommand.CommandXml = SetupXmlDocument("<ACCOUNTLOOKUP mocktype=\"Something\"></ACCOUNTLOOKUP>");
            True(_lookupCommand.IsAMock());
        }

        [Fact(DisplayName = "IsNoLimitAccount(): We do not have the attribute nodefaultlimit. Return False")]
        public void WhenAccountDoesNotHaveNDFAttribute_ReturnFalse()
        {
            _lookupCommand.CommandXml = SetupXmlDocument("<ACCOUNTLOOKUP mocktype=\"Something\"></ACCOUNTLOOKUP>");
            False(_lookupCommand.IsANoLimitAccount());
        }

        [Fact(DisplayName = "IsNoLimitAccount(): We have a true value for nodefaultlimit. Return True")]
        public void WhenAccountIsNoDefaultLimit_ReturnTrue()
        {
            _lookupCommand.CommandXml = SetupXmlDocument("<ACCOUNTLOOKUP mocktype=\"Something\" nodefaultlimit=\"true\"></ACCOUNTLOOKUP>");
            True(_lookupCommand.IsANoLimitAccount());
        }

        [Fact(DisplayName = "IsNoLimitAccount(): We have a false value for nodefaultlimit. Return False")]
        public void WhenAccountIsNotNoDefaultLimit_ReturnFalse()
        {
            _lookupCommand.CommandXml = SetupXmlDocument("<ACCOUNTLOOKUP mocktype=\"Something\" nodefaultlimit=\"false\"></ACCOUNTLOOKUP>");
            False(_lookupCommand.IsANoLimitAccount());
        }

        [Fact(DisplayName = "Parse(): Guest account is no limit. Default Limit is 10000.00")]
        public void GuestAccountIsNoLimit_Return10000()
        {
            GuestAccountLocal stubAccount = GenerateLocalStubAccount("true");
            Equal(10000, stubAccount.UsageAmount);
            Equal(10000, stubAccount.TypeUsageAmount);
        }

        [Fact(DisplayName = "Parse(): Guest account is not no limit. Default Limit is 100.00")]
        public void WhenAccountIsNotNoLimit_Return100()
        {
            GuestAccountLocal stubAccount = GenerateLocalStubAccount("false");
            Equal(100, stubAccount.UsageAmount);
            Equal(100, stubAccount.TypeUsageAmount);
        }
    }
}
