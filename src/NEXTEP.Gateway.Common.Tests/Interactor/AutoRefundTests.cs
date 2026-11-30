using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Refund;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using static Xunit.Assert;
namespace Gateway.Common.Tests.Interactor
{
	public class BasicAutoRefundSetup : IDisposable
	{
		private GuestAccountLocal _guestAccountLocal;
		public AutoRefundSubclass DefaultRefund;
		public AutoRefundSubclass SimpleRefund;

		private List<TransactionData> CreateTransactions(int trxCnt, decimal trxAmt)
		{
			List<TransactionData> list = new List<TransactionData>();
			for (int i = 0; i < trxCnt; i++)
			{
				TransactionData transaction = new TransactionData()
				{
					GalID = 1000 + i + 1,
					Amount = trxAmt
				};
				list.Add(transaction);
			}

			return list;
		}

		public BasicAutoRefundSetup()
		{
			_guestAccountLocal = new GuestAccountLocalSubClass(0.0m);
			DefaultRefund = new AutoRefundSubclass();
			SimpleRefund = new AutoRefundSubclass(_guestAccountLocal)
			{
				TRXs = CreateTransactions(1, 0.0m)
			};
		}

		public void Dispose()
		{
			_guestAccountLocal = null;
			DefaultRefund = null;
			SimpleRefund = null;
		}
	}
	public class BasicAutoRefundTests : IClassFixture<BasicAutoRefundSetup>
	{
		private readonly BasicAutoRefundSetup _setup;
		public BasicAutoRefundTests(BasicAutoRefundSetup setup)
		{
			_setup = setup;
		}

		[Fact(DisplayName = "There are no account closures.")]
		public void WhenThereAreNoAccountClosures_ThenReturnNothing()
		{
			_setup.DefaultRefund.CollectCloseAcctTrxData();
			Empty(_setup.DefaultRefund.GALTransactions);
			Equal(" Processed 0 records.", _setup.DefaultRefund.Message);
		}
		[Fact(DisplayName = "Given a single trx with a 0 dollar charged amount, GalId 1001 not have any trx's to refund")]
		public void GivenASingleTRX_GivenTrxIsZero_RefundListIsNull()
		{
			_setup.SimpleRefund.CollectCloseAcctTrxData();

			TransactionData transaction = _setup.SimpleRefund.TrxData.Find(x => x.GalID == 1001);
			GALTransaction refund = _setup.SimpleRefund.GALTransactions.Find(x => x.GalId == 1001);

			Equal($" Processed {_setup.SimpleRefund.TrxData.Count} records.", _setup.SimpleRefund.Message);
			Equal(1001, refund.GalId);
			Equal(0.0m, refund.CurrentBalance);
			Empty(refund.Transactions);
			Null(transaction);
		}
	}
	public class AutoRefundTests
	{
		private AutoRefundSubclass _refund;
		private const int NUM_ACCOUNTS = 50;
		private const int FIFTY_DOLLARS = 50;
		private const short RANDOM = -1;
		private const short ZERO_DOLLARS = 0;
		private const short ONE_HUNDRED = 100;

		private void CreateTrxListForGal(GuestAccountLocalSubClass gal, int numOfAccts, bool forceSameTrxCnt = false)
		{
			_refund = new AutoRefundSubclass(gal)
			{
				TRXs = CreateRandomTransactions(numOfAccts, forceSameTrxCnt)
			};
		}
		private List<TransactionData> CreateRandomTransactions(int numOfAccts, bool forceSameTrxCnt)
		{
			List<TransactionData> list = new List<TransactionData>();
			Random rando = new Random();
			for (int i = 0; i < numOfAccts; i++)
			{
				int trxCnt = !forceSameTrxCnt ? rando.Next(1, 15) : numOfAccts;
				for (int j = 0; j < trxCnt; j++)
				{
					TransactionData trx = new TransactionData
					{
						GalID = 1000 + i + 1,
						Amount = Math.Round((decimal)rando.NextDouble() * 15, 2)
					};
					list.Add(trx);
				}
			}
			return list;
		}
		private void CreateSpecificTrxsForGal(GuestAccountLocalSubClass gal, int trxCnt, decimal trxAmt)
		{
			_refund = new AutoRefundSubclass(gal)
			{
				TRXs = CreateTransactions(trxCnt, trxAmt)
			};
		}
		private List<TransactionData> CreateTransactions(int trxCnt, decimal trxAmt)
		{
			List<TransactionData> list = new List<TransactionData>();
			for (int i = 0; i < trxCnt; i++)
			{
				TransactionData transaction = new TransactionData()
				{
					GalID = 1000 + i + 1,
					Amount = trxAmt
				};
				list.Add(transaction);
			}

			return list;
		}
		private decimal GetTotalRefundAmt()
		{
			return _refund.TrxData.Where(x => x.ReturnAmount > 0.0m).Sum(x => x.ReturnAmount);
		}


		[Fact(DisplayName = "Given a single trx with a $0 charged amount, Given GalId 1001 has a 50 dollar current balance, GalId 1001 will not have any trx's to refund")]
		public void GivenASingleTRX_GivenZeroForCurrentBal_RefundListIsNull()
		{
			GuestAccountLocalSubClass gal = new GuestAccountLocalSubClass(ZERO_DOLLARS);
			CreateSpecificTrxsForGal(gal, 1, FIFTY_DOLLARS);
			_refund.CollectCloseAcctTrxData();
			
			TransactionData transaction = _refund.TrxData.Find(x => x.GalID == 1001);
			GALTransaction refund = _refund.GALTransactions.Find(x => x.GalId == 1001);

			Equal($" Processed {_refund.TrxData.Count} records.", _refund.Message);
			Equal(ZERO_DOLLARS, refund.CurrentBalance);
			Empty(refund.Transactions);
			Null(transaction);
		}

		[Fact(DisplayName = "Given two GALIds, both with one transaction each. Each list of transactions to refund is only one.")]
		public void GivenTwoAccounts_GivenOneTrxEach_ReturnARefundListSizeOfOne()
		{
			CreateTrxListForGal(new GuestAccountLocalSubClass(RANDOM), 2, true);
			_refund.CollectCloseAcctTrxData();

			Equal($" Processed {_refund.TrxData.Count} records.", _refund.Message);
			Equal(2, _refund.GALTransactions.Count);
			Equal(2, _refund.GALTransactions[0].Transactions.Count);
			Equal(2, _refund.GALTransactions[1].Transactions.Count);
		}

		[Theory(DisplayName = "Given one account with one transaction to refund. Set return amount to that value.")]
		[InlineData(100.0, 100.0, 100.0)]
		[InlineData(39.0, 50.0, 39.0)]
		[InlineData(0.15, 23.50, 0.15)]
		public void GivenOneTransactionToRefund_ReturnAmtThatCurrentBalanceCanCover(decimal current, decimal trxAmt, decimal expectedRetAmt)
		{
			CreateSpecificTrxsForGal(new GuestAccountLocalSubClass(current), 1, trxAmt);
			_refund.CollectCloseAcctTrxData();

			TransactionData transaction = _refund.TrxData.Find(x => x.GalID == 1001);
			GALTransaction refund = _refund.GALTransactions.Find(x => x.GalId == 1001);

			Equal($" Processed {_refund.TrxData.Count} records.", _refund.Message);
			Equal(current, refund.CurrentBalance);
			Single(refund.Transactions);
			Equal(trxAmt, refund.Transactions[0].Amount);
			Equal(expectedRetAmt, refund.Transactions[0].ReturnAmount);
			Equal(expectedRetAmt, transaction.ReturnAmount);
		}

		[Fact(DisplayName = "Given an account with many trx's. Return full or partial amounts adding up to <= the current balance.")]		
		public void GivenManyTRX_ReturnTotalLessThanEqualToCurrentBalance()
		{
			GuestAccountLocalSubClass gal = new GuestAccountLocalSubClass(RANDOM);
			CreateTrxListForGal(gal, 1);

			_refund.CollectCloseAcctTrxData();
			decimal totalReturned = GetTotalRefundAmt();
			decimal totalRefundForGAL = _refund.GALTransactions[0].Transactions.Sum(x => x.ReturnAmount);

			Equal($" Processed {_refund.TrxData.Count} records.", _refund.Message);
			Single(_refund.GALTransactions);
			True(totalRefundForGAL > ZERO_DOLLARS && totalRefundForGAL <= _refund.GALTransactions[0].CurrentBalance);
			True(totalReturned > 0 && totalReturned <= gal.CurrentBalance);
		}

		[Fact(DisplayName = "Given an account with many trx's. Ensure no transactions are <= 0.")]
		public void GivenManyTRXs_CannotRefundAll_ReturnATrxListWithGreaterThanZeroValue()
		{
			CreateTrxListForGal(new GuestAccountLocalSubClass(RANDOM), NUM_ACCOUNTS);
			_refund.CollectCloseAcctTrxData();

			Equal($" Processed {_refund.TrxData.Count} records.", _refund.Message);
			Equal(NUM_ACCOUNTS, _refund.GALTransactions.Count);
			Empty(_refund.TrxData.Where(x => x.ReturnAmount <= 0.0m).ToList());
		}

		[Theory(DisplayName = "Given one account. Given trx's don't fully refund. Account is partial refund.")]
		[InlineData(100, 0)]
		[InlineData(100, 99.9)]
		public void GivenOneAcct_GivenTRXsDoNotFullyFund_AccntIsPartialFund(decimal current, decimal trxAmt)
		{
			CreateSpecificTrxsForGal(new GuestAccountLocalSubClass(current), 1, trxAmt);

			_refund.CollectCloseAcctTrxData();
			
			Equal($" Processed {_refund.TrxData.Count} records.", _refund.Message);
			Single(_refund.GALTransactions);
			False(_refund.GALTransactions[0].IsFullyRefunded);
		}

		[Theory(DisplayName = "Given one account. Given trx's add up to current balance or more. Account is fully refunded. Refund amt is curr bal.")]
		[InlineData(50)]
		[InlineData(150)]
		public void GivenOneAcct_GivenTRXSumLargerThanCurrBal_ReturnIsFullyFundedAndRefundAmtEqualsCurrBal(decimal trxAmt)
		{
			CreateSpecificTrxsForGal(new GuestAccountLocalSubClass(FIFTY_DOLLARS), 1, trxAmt);

			_refund.CollectCloseAcctTrxData();
			
			Equal($" Processed {_refund.TrxData.Count} records.", _refund.Message);
			Single(_refund.GALTransactions);
			Single(_refund.GALTransactions[0].Transactions);
			Equal(_refund.GALTransactions[0].CurrentBalance, _refund.GALTransactions[0].Transactions[0].ReturnAmount);
			True(_refund.GALTransactions[0].IsFullyRefunded);
		}

	}
	public class AutoRefundSubclass : AutoRefund
	{
		public List<TransactionData> TRXs { get; set; }
		public decimal TrxOverride { get; set; }
		public AutoRefundSubclass(IGuestAccountLocal gal) : base("NDV", gal)
		{
			TRXs = new List<TransactionData>();
		}

		public AutoRefundSubclass() : base("NDV", new GuestAccountLocal())
		{
			TRXs = new List<TransactionData>();
		}

		protected override List<TransactionData> GetDataForLast24Hours()
		{
			return TRXs;
		}
	}
	public class GuestAccountLocalSubClass : GuestAccountLocal
	{
		public decimal CurrentBalance { get; set; }
		public GuestAccountLocalSubClass() : base() { }
		public GuestAccountLocalSubClass(decimal currentBalance) : base()
		{
			CurrentBalance = currentBalance;
		}

		public override decimal CallGetCurrentDecliningBalanceUsage(string companyCode, int guestAccountLocalId)
		{
			if (CurrentBalance < 0)
			{
				CurrentBalance = Math.Round((decimal)new Random().NextDouble() * 100, 2);

			}
			return CurrentBalance;
		}
	}
}
