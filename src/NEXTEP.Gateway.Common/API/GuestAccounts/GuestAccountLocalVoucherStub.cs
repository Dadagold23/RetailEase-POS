using NEXTEP.Gateway.Common.API.GuestAccountLocalVouchers;
using System;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
	public class GuestAccountLocalVoucherRepoStub : GuestAccountLocalVoucherRepo
	{
		public override List<GuestAccountLocalVoucher> GetGuestAccountLocalVouchersByGuestAccountLocal(GuestAccountLocal guestAccountLocal, DateTime? tmDate, string locationId, string companyIdentifier, bool includeFuture)
		{
			GuestAccountLocalVoucher stubVoucher = new GuestAccountLocalVoucher
			{
				VoucherId = 1,
				GuestAccountLocalId = guestAccountLocal.GuestAccountLocalId,
				StartDate = DateTime.Today,
				ExpirationDate = DateTime.Today.AddDays(1).AddMinutes(-1),
				Value = 20,
				Status = VoucherStatus.Active,
				ReasonCodeId = 1
			};
			return new List<GuestAccountLocalVoucher>() { stubVoucher };
		}
	}
}
