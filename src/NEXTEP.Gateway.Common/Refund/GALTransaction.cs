using System.Collections.Generic;
using System.Linq;

namespace NEXTEP.Gateway.Common.Refund
{
	public class GALTransaction
	{
		public GALTransaction(int key, decimal currentBalance)
		{
			GalId = key;
			CurrentBalance = currentBalance;
			Transactions = new List<TransactionData>();
		}

		public int GalId { get; set; }
		public decimal CurrentBalance { get; set; }
		public List<TransactionData> Transactions { get; set; }
		public bool IsFullyRefunded
		{
			get
			{
				return Transactions.Sum(trx => trx.ReturnAmount) == CurrentBalance;
			}
			set
			{
				IsFullyRefunded = value;
			}
		}
		public bool AllSucessfulTrx 
		{ 
			get
			{
				return Transactions.Count(trx => trx.SuccessfulTrx.Item1 == true) == Transactions.Count;
			}
		}

		public bool AllFailedTrx 
		{
			get
			{
				return Transactions.Count(trx => trx.SuccessfulTrx.Item1 == true) == 0;
			}
		}
	}
}
