using System;
using System.Collections.Generic;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
	public class GuestAccountStub : GuestAccount
	{
		private string _completeOrder = $"<COMPLETEORDER><ORDER previousorderid=\"-1\"><ITEM enabled=\"TRUE\" posid=\"1\" identifier=\"1\" price=\"10.00\" lookuponly=\"false\" quantity=\"1\" amountdue=\"10.00\" orderingid=\"1111\" menuid=\"1\" uniqueorderitemid=\"2222\" createdate=\"{DateTime.Now}\"><DETAIL buildgroup=\"1\" daypart=\"Always\"/><TEXT><BUTTONTEXT languageid=\"English\" buttontext=\"Item Text\" /><POSTEXT languageid=\"English\" postext=\"Item Text\"/><RECEIPTTEXT languageid=\"English\" receipttext=\"Item Text\"/><KITCHENTEXT languageid=\"English\" kitchentext=\"Item Text\"/><DESCRIPTIONTEXT languageid=\"English\" descriptiontext=\"Item Text\"/><MENUBOARDDESCRIPTION languageid=\"English\" menuboarddescription=\"Item Text\"/><MENUBOARDTEXT languageid=\"English\" menuboardtext=\"Item Text\"/></TEXT></ITEM></ORDER></COMPLETEORDER>";

		private XmlDocument CreateCompleteOrderXml()
		{
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(_completeOrder);
			return doc;
		}

		private GuestAccountPreviousOrder CreateFakeGuestAccountPreviousOrder()
		{
			GuestAccountPreviousOrder prevOrder = new GuestAccountPreviousOrder
			{
				OrderId = "1",
				OrderIntId = 1,
				OrderNumber = "99",
				OrderDateTime = DateTime.Now,
				CompleteOrderXml = CreateCompleteOrderXml()
			};

			return prevOrder;
		}

		public override GuestAccount CallGetById(string companyCode, string id, int previousOrdersCount, bool returnFace, bool returnLocalAccounts,
			bool returnLocations, string emailOrUserName, string locationId, string currentDevice = null, List<string> dayparts = null)
		{
			GuestAccount stubGuestAccount = new GuestAccount
			{
				GuestAccountId = id == null ? 1 : int.Parse(id),
				FirstName = "FName",
				LastName = "LName",
				Email = "FName.LName@NotARealEmail.com",
				PreviousOrders = new List<GuestAccountPreviousOrder>() { CreateFakeGuestAccountPreviousOrder() }
			};

			return stubGuestAccount;
		}
	}
}
