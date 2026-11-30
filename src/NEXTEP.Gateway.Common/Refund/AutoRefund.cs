using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace NEXTEP.Gateway.Common.Refund
{
	public class AutoRefund
	{
		private void GroupRefundsByGalId()
		{
			IEnumerable<IGrouping<int, TransactionData>> galIds = TrxData.OrderBy(t => t.GalID)
																		 .GroupBy(t => t.GalID);
			List<TransactionData> list = new List<TransactionData>();
			foreach (IGrouping<int, TransactionData> trxGroup in galIds)
			{
				list = new List<TransactionData>();

				int id = trxGroup.Key;
				decimal currentBalance = GuestAccountLocal.CallGetCurrentDecliningBalanceUsage(CustomerId, id);
				GALTransaction galTrx = new GALTransaction(trxGroup.Key, currentBalance);

				DetermineRefundAmounts(list, trxGroup, currentBalance);
				AddTransactionsToGroup(list, galTrx);
				GALTransactions.Add(galTrx);
			}

			TrxData = list.Where(x => x.ReturnAmount > 0.0m).ToList();
		}
		private void AddTransactionsToGroup(List<TransactionData> trxDataList, GALTransaction galTrx)
		{
			foreach (TransactionData transaction in trxDataList)
			{
				if (transaction.ReturnAmount > 0.0m)
				{
					galTrx.Transactions.Add(transaction);
				}
			}
		}
		private void DetermineRefundAmounts(List<TransactionData> trxDataList, IGrouping<int, TransactionData> trxGroup, decimal currentBalance)
		{
			foreach (TransactionData transaction in trxGroup)
			{
				CalculateReturnAmount(currentBalance, transaction);
				currentBalance -= transaction.ReturnAmount;
				trxDataList.Add(transaction);
			}
		}
		private void CalculateReturnAmount(decimal currentBalance, TransactionData transaction)
		{
			if (currentBalance < transaction.Amount)
			{
				transaction.ReturnAmount = currentBalance;
			}
			else
			{
				transaction.ReturnAmount = transaction.Amount;
			}
		}

		protected IGuestAccountLocal GuestAccountLocal;
		protected virtual List<TransactionData> GetDataForLast24Hours()
		{
			List<TransactionData> list = new List<TransactionData>();

			try
			{
				using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(CustomerId))
				using (SqlCommand cmd = new SqlCommand("GetPrevious24HourAccountClosures", conn) { CommandType = System.Data.CommandType.StoredProcedure })
				{
					conn.Open();
					using (SqlDataReader reader = cmd.ExecuteReader())
					{
						if (reader.HasRows)
						{
							while (reader.Read())
							{
								TransactionData trx = new TransactionData()
								{
									Id = Convert.ToString(reader["TransactionId"]),
									GalID = Convert.ToInt32(reader["GuestAccountLocalId"]),
									LocalTypeId = Convert.ToInt32(reader["LocalTypeId"]),
									LocationId = new Guid(Convert.ToString(reader["LocationId"])),
									LocationNumber = Convert.ToString(reader["LocationNumber"]),
									Amount = Convert.ToDecimal(reader["SystemAmount"]),
									TransactionType = Convert.ToString(reader["TransactionType"]),
									CardType = Convert.ToString(reader["CardType"]),
									CardNumber = Convert.ToString(reader["CardNumber"]),
									MerchantId = Convert.ToString(reader["MerchantId"]),
									LocationInsertDate = Convert.ToDateTime(reader["LocationInsertDate"]),
									CreditCardLogId = new Guid(Convert.ToString(reader["CreditCardLogId"])),
									SystemLogTime = Convert.ToDateTime(reader["LogTime"]),
									LastResetAmount = Convert.ToDecimal(reader["LastResetAmount"])

								};
								list.Add(trx);
							}
						}
					}
				}
			}
			catch(Exception ex)
			{
				ErrorMessage = $"Customer [{CustomerId}]'s database is not fully set up to process the Auto-Refund job. " +
							   $"{ex.Message.Replace("\n", "").Replace("\r", "")}";
				return list;
			}

			return list;
		}

		public List<GALTransaction> GALTransactions { get; set; }
		public string CustomerId { get; set; }
		public string Message { get; set; }
		public string ErrorMessage { get; set; }
		public List<TransactionData> TrxData { get; set; }

		public AutoRefund(string customerId, IGuestAccountLocal gal)
		{
			CustomerId = customerId;
			GuestAccountLocal = gal;
			GALTransactions = new List<GALTransaction>();
		}

		public void CollectCloseAcctTrxData()
		{
			TrxData = GetDataForLast24Hours();

			if (TrxData.Count <= 0)
			{
				Message += " Processed 0 records.";
			}
			else
			{
				GroupRefundsByGalId();
				
				Message += $" Processed {TrxData.Count} records.";
			}
		}
	}

}
