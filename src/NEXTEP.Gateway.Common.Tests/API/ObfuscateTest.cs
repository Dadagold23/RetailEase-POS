
using NEXTEP.Gateway.Common;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using System;
using System.Collections.Generic;
using Xunit;
using static Xunit.Assert;

namespace Common.API.Tests.API
{
    public class ObfuscateTest
    {
        private class ObfuscateTestSubClass : Obfuscate
        {
            public ObfuscateTestSubClass(GuestAccount guestAccount, string companyId, List<GuestAccountPhone> phoneNumbersOnAccount, string guestAccountLocalId) 
            {
                GuestAccount = guestAccount;
                CompanyId = companyId;
                PhoneNumbersOnAccount = phoneNumbersOnAccount;
                GuestAccountLocalId = int.TryParse(guestAccountLocalId, out GuestAccountLocalId) ? GuestAccountLocalId : 0;
            }

            public override GuestAccount ObfuscateGuestAccountData()
            {
                GuestAccount.Company = "*********";
                GuestAccount.FirstName = "*********";
                GuestAccount.LastName = "*********";
                GuestAccount.Email = null;
                GuestAccount.Notes = "*********";
                GuestAccount.Gender = GenderType.Unknown;
                GuestAccount.Status = StatusType.Archived;
                return GuestAccount;
            }
        }

        private GuestAccount CreateTestGuestAccount()
        {
            GuestAccount testGuestAccount = new GuestAccount();
            testGuestAccount.Company = "Test Company";
            testGuestAccount.FirstName = "Test First Name";
            testGuestAccount.LastName = "Test Last Name";
            testGuestAccount.Email = "TestEmail@test.com";
            testGuestAccount.Notes = "Test Notes";
            testGuestAccount.Gender = GenderType.Female;
            testGuestAccount.Status = StatusType.Active;
            return testGuestAccount;
        }

        private List<GuestAccountPhone> CreateTestAccountPhoneList()
        {
            List<GuestAccountPhone> gapList = new List<GuestAccountPhone>();
            for(int i=0;i<3; i++)
            {
                GuestAccountPhone gap = new GuestAccountPhone($"586555121{i}", PhoneType.Mobile, string.Empty);
                gapList.Add(gap);
            }
            return gapList;
        }

        [Fact(DisplayName = "ObfuscateGuestAccountData(): Returns obfuscated guest account object")]
        public void WhenAGuestAccountIsObfuscated_ReturnbfsucatedGuestAccount()
        {
            GuestAccount ga = CreateTestGuestAccount();
            ObfuscateTestSubClass obf = new ObfuscateTestSubClass(ga, "TCC", CreateTestAccountPhoneList(), "111");
            obf.ObfuscateGuestAccountData();
            Equal("*********", ga.Company);
            Equal("*********", ga.FirstName);
            Equal("*********", ga.LastName);
            Null(ga.Email);
            Equal("*********", ga.Notes);
            Equal(GenderType.Unknown, ga.Gender);
            Equal(StatusType.Archived, ga.Status);
        }
    }
}
