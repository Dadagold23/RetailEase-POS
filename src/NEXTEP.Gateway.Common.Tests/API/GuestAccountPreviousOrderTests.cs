using NEXTEP.Gateway.Common.API.GuestAccounts;
using System.Collections.Generic;
using Xunit;
using static Xunit.Assert;

namespace Common.API.Tests
{
	public class GuestAccountPreviousOrderTests
	{
		private readonly GuestAccountPreviousOrder _gapo;
		private readonly List<LocationPublishedItem> _list;
		private readonly string _defaultItemXml = "<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Always\" /></ITEM>";

		private string FakeCompleteOrder(string itemXmlString)
		{
			return $"<COMPLETEORDER><TENDER><LOYALTY><LOYALTYRESPONSE/></LOYALTY></TENDER><ORDER>{itemXmlString}</ORDER></COMPLETEORDER>";
		}

		public GuestAccountPreviousOrderTests()
		{
			_gapo = new GuestAccountPreviousOrder();
			_list = new List<LocationPublishedItem>()
			{
				new LocationPublishedItem(1, "1", new List<string>() { "Dinner" })
			};
		}
		[Fact]
		public void WhenCreatingNewGAPO_ItemsListIsNull()
		{
			Null(_gapo.GuestAccountPreviousOrderItems);
		}
		[Fact]
		public void OrderHasNoItems_ReturnEmptyList()
		{
			_gapo.CompleteOrder = FakeCompleteOrder("");
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>());
			Empty(_gapo.GuestAccountPreviousOrderItems);
		}
		[Fact]
		public void ItemHasNoDetail_ReturnEmptyList()
		{
			_gapo.CompleteOrder = FakeCompleteOrder("<ITEM></ITEM>");
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>());
			Empty(_gapo.GuestAccountPreviousOrderItems);
		}
		[Fact]
		public void WhenOrderHasOneItem_ReturnOrderWithOneItem()
		{
			_gapo.CompleteOrder = FakeCompleteOrder(_defaultItemXml);
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>() { "Dinner" });
			Single(_gapo.GuestAccountPreviousOrderItems);
		}
		[Theory]
		[InlineData("<ITEM posid=\"1\" menuid=\"1\" isscanned=\"true\"><DETAIL daypart=\"Dinner\"/></ITEM>")]
		[InlineData("<ITEM posid=\"1\" menuid=\"1\" altuom=\"0\"><DETAIL daypart=\"Dinner\"/></ITEM>")]
		[InlineData("<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Dinner\"/><ATTRIBUTE name=\"OpenItem\" value=\"TRUE\"/></ITEM>")]
		public void WhenItemXIsInvalid_ReturnListWithoutX(string input)
		{
			_gapo.CompleteOrder = FakeCompleteOrder(input);
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>() { "Dinner" });
			Empty(_gapo.GuestAccountPreviousOrderItems);
		}
		[Fact]
		public void WhenThereAreTwoItems_ReturnAListWithTwoItems()
		{
			_gapo.CompleteOrder = FakeCompleteOrder(_defaultItemXml + _defaultItemXml);
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>() { "Dinner" });
			Equal(2, _gapo.GuestAccountPreviousOrderItems.Count);
		}
		[Fact]
		public void WhenThereAreTwoItemsAndOneShouldBeFilteredOut_ReturnListOfSizeOne()
		{
			_gapo.CompleteOrder = FakeCompleteOrder(_defaultItemXml + "<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Dinner\"/><ATTRIBUTE name=\"OpenItem\" value=\"TRUE\"/></ITEM>");
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>() { "Dinner" });
			Single(_gapo.GuestAccountPreviousOrderItems);
		}
		[Theory]
		[InlineData("<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"breakfast\"/></ITEM>")]
		[InlineData("<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Always\"/></ITEM>")]
		public void WhenCurrentDayPartsAreEmpty_ReturnListBasedOnRestOfFilters(string input)
		{
			_gapo.CompleteOrder = FakeCompleteOrder(input);
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>());
			Single(_gapo.GuestAccountPreviousOrderItems);
		}
		[Fact]
		public void WhenItemXHasBeenRemoved_CompleteOrderXmlDoesNotHaveItemX()
		{
			_gapo.CompleteOrder = FakeCompleteOrder(_defaultItemXml + "<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Dinner\"/><ATTRIBUTE name=\"OpenItem\" value=\"TRUE\"/></ITEM>");
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>() { "Dinner" });
			Single(_gapo.GuestAccountPreviousOrderItems);
			_gapo.UpdateCompleteOrderXml();
			Single(_gapo.CompleteOrderXml.SelectNodes("//ITEM"));
		}

		[Fact]
		public void WhenAllItemsHaveBeenRemoved_CompleteOrderXmlIsNull()
		{
			_gapo.CompleteOrder = FakeCompleteOrder("<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Dinner\"/><ATTRIBUTE name=\"OpenItem\" value=\"TRUE\"/></ITEM>");
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>() { "Dinner" });
			Empty(_gapo.GuestAccountPreviousOrderItems);
			_gapo.UpdateCompleteOrderXml();
			Null(_gapo.CompleteOrderXml);
		}

		[Fact]
		public void OrderHasTwoItems_CompleteOrderXmlHasTwoItems()
		{
			_gapo.CompleteOrder = FakeCompleteOrder(_defaultItemXml + _defaultItemXml);
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>() { "Dinner" });
			Equal(2, _gapo.GuestAccountPreviousOrderItems.Count);
			_gapo.UpdateCompleteOrderXml();
			Equal(2, _gapo.CompleteOrderXml.SelectNodes("//ITEM").Count);
		}
		[Fact]
		public void PreviousOrderHasNoDeviceFilter_ReturnPreviousOrder()
		{
			_gapo.CompleteOrder = FakeCompleteOrder("<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Always\"/></ITEM>");
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>() { "Dinner" });
			Single(_gapo.GuestAccountPreviousOrderItems);
		}
		[Fact]
		public void PreviousOrderIsNotOnDeviceList_ReturnEmptyList()
		{
			_list[0].Devices = new List<string>() { "KIOSK1", "KIOSK2", "KIOSK3" };
			_gapo.CompleteOrder = FakeCompleteOrder("<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Always\"/></ITEM>");
			_gapo.GetFilteredPreviousOrder(_list, "TESTKIOSK", new List<string>());
			Empty(_gapo.GuestAccountPreviousOrderItems);
		}
		[Fact]
		public void PreviousOrderIsOnDeviceList_ReturnListOfOne()
		{
			_list[0].Devices = new List<string>() { "KIOSK1", "KIOSK2", "KIOSK3" };
			_gapo.CompleteOrder = FakeCompleteOrder("<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Always\"/></ITEM>");
			_gapo.GetFilteredPreviousOrder(_list, "KIOSK1", new List<string>() { "Dinner" });
			Single(_gapo.GuestAccountPreviousOrderItems);
		}

		[Fact]
		public void PreviousOrderItemHasMatchInDB_CurrentDayPartsDoNotMatch_ReturnEmptyList()
		{
			_gapo.CompleteOrder = FakeCompleteOrder("<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Always\"/></ITEM>");
			_gapo.GetFilteredPreviousOrder(_list, "KIOSK1", new List<string>() { "Always" });
			Empty(_gapo.GuestAccountPreviousOrderItems);
		}
		[Fact]
		public void PreviousOrderItemHasManyDayparts_HasMatchOnCurrentDayparts_Returns()
		{
			List<LocationPublishedItem> list = new List<LocationPublishedItem>()
			{
				new LocationPublishedItem(1, "1", new List<string>() { "Dinner", "Mondays" })
			};

			_gapo.CompleteOrder = FakeCompleteOrder("<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Always\"/></ITEM>");
			_gapo.GetFilteredPreviousOrder(list, "KIOSK1", new List<string>() { "Always", "Dinner", "Mondays" });
			Single(_gapo.GuestAccountPreviousOrderItems);
		}

		[Fact]
		public void PreviousOrderHasWeightedItemX_AndNonWeightedItemY_ReturnUpdatedXmlWithOnlyItemY()
		{
			List<LocationPublishedItem> list = new List<LocationPublishedItem>()
			{
				new LocationPublishedItem(1, "1", new List<string>() { "Always" }),
				new LocationPublishedItem(15, "2", new List<string>() { "Always" })
			};

			_gapo.CompleteOrder = FakeCompleteOrder("<ITEM posid=\"1\" altuom=\"0\"><DETAIL daypart=\"Always\"/><ITEM posid=\"3\"><DETAIL daypart=\"Always\"/></ITEM><ITEM posid=\"4\"><DETAIL daypart=\"Always\"/></ITEM><ITEM posid=\"5\"><DETAIL daypart=\"Always\"/></ITEM></ITEM><ITEM posid=\"2\"><DETAIL daypart=\"Always\"/></ITEM>");
			_gapo.GetFilteredPreviousOrder(list, "JSB-KIOSK", new List<string>() { "Always" });
			Single(_gapo.GuestAccountPreviousOrderItems);
			Single(_gapo.CompleteOrderXml.GetElementsByTagName("ITEM"));
		}
	}
}
