namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
	public class GuestAccountLocalTypeStub : GuestAccountLocalType
	{
		public override GuestAccountLocalType CallGetById(string companyCode, int localTypeId)
		{
			GuestAccountLocalType stubGuestAccountLocalType = new GuestAccountLocalType
			{
				LocalTypeId = LocalTypeId,
				DailyUsageAmount = 100,
				Name = "StubLocalTypeName"
			};
			return stubGuestAccountLocalType;
		}

	}
}
