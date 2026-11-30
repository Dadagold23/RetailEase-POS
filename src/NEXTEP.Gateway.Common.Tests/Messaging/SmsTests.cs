using Moq;
using NEXTEP.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using static Xunit.Assert;

namespace Common.Messaging.Tests
{
	public class SmsTests
    {
        public ISmsRepository MockSmsRepository { get; private set; }

        public class SmsRow
        {
            public int SmsId { get; set; }
            public DateTime Date { get; set; }
            public string LocationId { get; set; }
            public SmsContext Context { get; set; }
            public string SentReceived { get; set; }
            public string OrderId { get; set; }

        }

        public interface ISmsRepository
        {
            IList<SmsRow> FindAll();
            bool Add(SmsRow row);
        }

        public SmsTests()
        {
            IList<SmsRow> SmsRows = new List<SmsRow> {
                new SmsRow {SmsId = 1, Date = DateTime.Now.AddDays(-3), LocationId = "Test Location one", Context = SmsContext.GreenReceipt, SentReceived = "Sent", OrderId = "11111" },
                new SmsRow {SmsId = 2, Date = DateTime.Now.AddDays(-1), LocationId = null, Context = SmsContext.LocationMessages, SentReceived = "Sent", OrderId = "11112"},
                new SmsRow {SmsId = 3, Date = DateTime.Now.AddDays(-2), LocationId = "Test Location one", Context = SmsContext.Unknown, SentReceived = "Sent", OrderId = "11113"},
                new SmsRow {SmsId = 4, Date = DateTime.Now.AddDays(-5), LocationId = "Test Location one", Context = SmsContext.RewardsSignup, SentReceived = "Sent", OrderId = null}
            };

            Mock<ISmsRepository> MockSmsRepository = new Mock<ISmsRepository>();
            MockSmsRepository.Setup(msr => msr.FindAll()).Returns(SmsRows);
            MockSmsRepository.Setup(msr => msr.Add(It.IsAny<SmsRow>())).Returns(
                (SmsRow newRow) =>
                {
                    if (newRow.SmsId.Equals(SmsRows.Count() + 1))
                    {
                        newRow.SmsId = SmsRows.Count() + 1;
                        newRow.Date = DateTime.Now;
                        newRow.LocationId = "New Location";
                        newRow.Context = SmsContext.ResendRewardRegistration;
                        newRow.SentReceived = "Sent";
                        newRow.OrderId = "11114";
                    }
                    else
                    {
                        SmsRow origRow = SmsRows.Where(j => j.SmsId.Equals(newRow.SmsId)).First();
                        if (origRow == null) { return false; }
                        origRow.Date = newRow.Date;
                        origRow.LocationId = newRow.LocationId;
                        origRow.Context = newRow.Context;
                        origRow.SentReceived = newRow.SentReceived;
                        origRow.OrderId = newRow.OrderId;
                    }
                    return true;
                });
            this.MockSmsRepository = MockSmsRepository.Object;
        }

        [Fact]
        public void AddSmsRow_Test()
        {
            //Create local data store
            IList<SmsRow> localMock = MockSmsRepository.FindAll();
            //initial count of rows should be 4
            Equal(4, localMock.Count);
            //New SMS entry
            SmsRow row = new SmsRow { SmsId = MockSmsRepository.FindAll().Count() + 1, Date = DateTime.Now, LocationId = "another location", Context = SmsContext.GreenReceipt, SentReceived = "sent", OrderId = "55555" };
            localMock.Add(row);
            //Assert new row was saved
            Equal(5, localMock.Count);
        }

        [Fact]
        private void GetAllSmsRow_Test()
        {
            IList<SmsRow> testSmsRows = MockSmsRepository.FindAll();
            NotNull(testSmsRows);
            Equal(4, testSmsRows.Count());
        }
    }
}
