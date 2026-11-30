using System;
using System.Xml;

namespace NEXTEP.Gateway.Common.Refund
{
	public class TransactionData
	{
		private void InitializeFromXml(XmlNode xml)
		{
			GalID = int.Parse(xml.Attributes["GuestAccountLocalId"].Value);
			Amount = decimal.Parse(xml.Attributes["Amount"].Value);
			ReturnAmount = decimal.Parse(xml.Attributes["ReturnAmount"].Value);
			MerchantId = xml.Attributes["MerchantId"].Value;
			LocationId = new Guid(xml.Attributes["LocationId"].Value);
			LocationNumber = xml.Attributes["LocationNumber"].Value;
			CardNumber = xml.Attributes["CardNumber"].Value;
			ExpMonth = xml.Attributes["ExpMonth"].Value;
			ExpYear = xml.Attributes["ExpYear"].Value;
			CardType = xml.Attributes["CardType"].Value;
			Id = xml.Attributes["TransactionId"].Value;
			LocalTypeId = int.Parse(xml.Attributes["LocalTypeId"].Value);
			TransactionType = xml.Attributes["TransactionType"].Value;
			CreditCardLogId = new Guid(xml.Attributes["CreditCardLogId"].Value);
			LocationInsertDate = Convert.ToDateTime(xml.Attributes["LocationInsertDate"].Value);
			SystemLogTime = Convert.ToDateTime(xml.Attributes["SystemLogTime"].Value);
			LastResetAmount = decimal.Parse(xml.Attributes["LastResetAmount"].Value);
		}

		public TransactionData()
		{
			ReturnAmount = 0.0m;
		}
		public TransactionData(XmlNode xml)
		{
			InitializeFromXml(xml);
		}

		public int GalID { get; set; }
		public decimal ReturnAmount { get; set; }
		public decimal Amount { get; set; }
		public string MerchantId { get; set; }
		public Guid LocationId { get; set; }
		public string LocationNumber { get; set; }
		public string CardNumber { get; set; }
		public string LastFour
		{
			get
			{
				return CardNumber.Substring(CardNumber.Length - 4);
			}
		}
		public string ExpMonth { get; set; }
		public string ExpYear { get; set; }
		public string CardType { get; set; }
		public string Id { get; set; }
		public int LocalTypeId { get; internal set; }
		public string TransactionType { get; internal set; }
		public Guid CreditCardLogId { get; internal set; }
		public DateTime LocationInsertDate { get; internal set; }
		public DateTime SystemLogTime { get; internal set; }
		public decimal LastResetAmount { get; internal set; }
		public Tuple<bool, string, Guid> SuccessfulTrx { get; internal set; }
	}
}
