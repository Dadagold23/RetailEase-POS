using NEXTEP.Gateway.Common.API.GuestAccountLocalVouchers;
using Xunit;
using static Xunit.Assert;
namespace Gateway.Common.Tests.API.GuestAccountLocalVouchers
{

	public class VoucherAccountNumberTests
	{
		private VoucherAccountNumber _van;
		private GuestAccountLocalVoucherRepoStub _repoStub;

		public VoucherAccountNumberTests()
		{
			_van = new VoucherAccountNumber();
			_repoStub = new GuestAccountLocalVoucherRepoStub();
			_van.SetRepo(_repoStub);
		}

		[Fact(DisplayName = "GetAccountNumber(): We have an anonymous guest and an invalid local type. Return null.")]
		public void GivenWeHaveAnonGuest_GivenWeHaveNoType_ReturnNull()
		{
			_van.SetRepo(new GuestAccountLocalVoucherRepoNullStub());
			Null(_van.GetAccountNumber("NDV", -1));
		}

		[Fact(DisplayName = "GetAccountNumber(): We have a valid local type, anonymous guest, and a new list that will start at 1000. Return prefix-1000.")]
		public void GivenAnonGuest_NewListOfAnonAccounts_ReturnPrefixValueStartingAt1000()
		{
			_van.SetRepo(new GuestAccountLocalVoucherRepoNullStub());
			Equal("987654-1000", _van.GetAccountNumber("NDV", 987654));
		}

		[Fact(DisplayName = "GetAccountNumber(): When we have anon guest and we know the account type. Return Voucher Account Number.")]
		public void GivenWeHaveAnonGuest_GivenWeHaveAType_ReturnLastAssignedAcctNumPlusOne()
		{
			Equal("1-1001", _van.GetAccountNumber("NDV", 1));
		}

		[Fact(DisplayName = "GetAccountNumberWithCustomPrefix(): When we have a custom prefix and we have an anonymous user and we now the account type. Return the Acct Num with custom prefix.")]
		public void GivenCustomPrefix_GivenNextAcctNum_GivenAnonUser_ReturnAccountNumberWithCustomPrefix()
		{
			Equal("CUSTOM-1001", _van.GetAccountNumberWithCustomPrefix("NDV", 1, "CUSTOM"));
		}

		[Fact(DisplayName = "IncrementAccountNumber(): Given we don't have an account number. Return what was passed in.")]
		public void GivenNoAccountNumberToIncrement_ReturnInput()
		{
			string input = "";
			Equal(input, _van.IncrementAccountNumber(input));
		}
		[Fact(DisplayName = "IncrementAccountNumber(): Given an invalid account number. Return what was passed in.")]
		public void GivenInvalidAccountNumber_ReturnInput()
		{
			string input = "invalid";
			Equal(input, _van.IncrementAccountNumber(input));
		}
		[Fact(DisplayName = "IncrementAccountNumber(): Given a valid account number. Return the value plus one.")]
		public void GivenAValidAccountNumber_ReturnTheValuePlusOne()
		{
			Equal("test-1001", _van.IncrementAccountNumber("test-1000"));
		}

	}

	public class GuestAccountLocalVoucherRepoStub : GuestAccountLocalVoucherRepo
	{
		public override int GetLastAssignedAccountNumber(string companyId, int accountType, string accountPrefix)
		{
			return 1000;
		}
	}
	public class GuestAccountLocalVoucherRepoNullStub : GuestAccountLocalVoucherRepo
	{
		public override int GetLastAssignedAccountNumber(string companyId, int accountType, string accountPrefix)
		{
			return -1;
		}
	}

}
