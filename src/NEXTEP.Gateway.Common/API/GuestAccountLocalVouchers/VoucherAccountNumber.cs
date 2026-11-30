namespace NEXTEP.Gateway.Common.API.GuestAccountLocalVouchers
{
	public class VoucherAccountNumber
	{
		private GuestAccountLocalVoucherRepo _repo;
		private string _accountNumberPrefix;

		private string GetAcctNumberPrefix(string accountNumber)
		{
			return accountNumber.Substring(0, accountNumber.LastIndexOf("-") + 1);
		}
		private string GetAcctNumberIndex(string accountNumber)
		{
			return accountNumber.Substring(accountNumber.LastIndexOf("-") + 1, accountNumber.Length - (accountNumber.LastIndexOf("-") + 1));
		}
		private string GenerateAnonymousAccountNumber(string companyCode, int accountType)
		{
			if (accountType < 0)
			{
				return null;
			}

			int nextAccountNumber = _repo.GetLastAssignedAccountNumber(companyCode, accountType, _accountNumberPrefix);
			if (nextAccountNumber == -1)
			{
				return $"{_accountNumberPrefix}-1000";
			}
			else
			{
				return $"{_accountNumberPrefix}-{(nextAccountNumber + 1).ToString()}";
			}
		}

		public VoucherAccountNumber()
		{
			_repo = new GuestAccountLocalVoucherRepo();
		}

		public string GetAccountNumber(string companyCode, int accountType)
		{
			_accountNumberPrefix = accountType.ToString();
			return GenerateAnonymousAccountNumber(companyCode, accountType);
		}

		public string GetAccountNumberWithCustomPrefix(string companyCode, int accountType, string prefix)
		{
			_accountNumberPrefix = prefix;
			return GenerateAnonymousAccountNumber(companyCode, accountType);
		}

		public string IncrementAccountNumber(string accountNumber)
		{
			int result;
			if (int.TryParse(GetAcctNumberIndex(accountNumber), out result))
			{
				return GetAcctNumberPrefix(accountNumber) + (result + 1).ToString();
			}

			return accountNumber;
		}
		public void SetRepo(GuestAccountLocalVoucherRepo repo)
		{
			_repo = repo;
		}

	}
}
