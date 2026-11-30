using Moq;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using System.Collections.Generic;
using System.Data;
using System.Xml;
using System.Linq;
using Xunit;
using static Xunit.Assert;

namespace Common.API.Tests
{
    public class GuestAccountTests
    {
        private Mock<GuestAccount> _mockGA;
        private XmlElement _itemXml;

        private XmlElement SetupXmlElement(string xmlString)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlString);
            return doc.DocumentElement;
        }
        private DataTable BuildCustomOrderTable(string itemXML)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("GuestAccountId");
            dt.Columns.Add("OrderId");
            dt.Columns.Add("OrderIntId");
            dt.Columns.Add("CompleteOrder");
            dt.Columns.Add("OrderDateTime");

            dt.Rows.Add(new object[]
            {
                "5707",
                "0644455F-0A3D-438D-B008-C23E2153F8A9",
                "290558",
                FakeCompleteOrder(itemXML),
                "2019-07-12 10:55:19.000"
            });

            return dt;
        }
        private DataTable BuildFakeDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("GuestAccountId");
            dt.Columns.Add("OrderId");
            dt.Columns.Add("OrderIntId");
            dt.Columns.Add("CompleteOrder");
            dt.Columns.Add("OrderDateTime");

            dt.Rows.Add(new object[]
            {
                "5707",
                "0644455F-0A3D-438D-B008-C23E2153F8A9",
                "290558",
                "<COMPLETEORDER pcid=\"BWHBONAP-POS\" locationid=\"BWHBONAP\" finalizecredit=\"true\" partialorder=\"false\" orderingstart=\"2019-07-12 10:55:05.776\" reopenedorder=\"False\" holdorderaction=\"0\" holdorder=\"false\" orderwasonhold=\"false\" discount=\"0.0\" status=\"0\" amountdue=\"10.60\" itemswereremoved=\"false\" activelanguage=\"English\" defaultlanguage=\"English\" cashierid=\"c7b7d260-a693-4f02-bff5-88d9f00d08d1\" cashierfirstname=\"Person\" cashierlastname=\"Cashier\" cashiernumber=\"\" origin=\"5\" smsnumber=\"\" togo=\"False\" ordertype=\"0\" subtotal=\"10.00\" salestax=\"0.60\" salestax2=\"0.00\" deliveryfee=\"0.0\" roundupcharity=\"0.0\" driverfee=\"0.0\" takeoutfee=\"0.0\" dineinfee=\"0\" gratuity=\"0.0\" credittips=\"0\" seatcount=\"0\" orderInfo=\"\" nodrawerassignment=\"false\" lastclosedby=\"BWHBONAP-POS\" name=\"Brandon Holbert\"><CUSTOMER guestaccountid=\"5707\" name=\"Brandon Holbert\" firstname=\"Brandon\" lastname=\"Holbert\" /><TENDER type=\"55\" tenderdiscount=\"0.0\" istaxexempt=\"false\" opendrawer=\"true\" taxamount=\"0.00\" taxamount2=\"0.00\" isnonpaymenttender=\"false\" manualentry=\"false\" voidlinkedtenders=\"false\" linkedtenderid=\"\" origin=\"5\" pcid=\"BWHBONAP-POS\" authorized=\"true\" processed=\"true\" ordertenderid=\"0e087d4b-8a7b-4a55-a884-de03f0342ff5\"><GENERIC totalamount=\"10.60\" paymenttypeid=\"55\" name=\"Bonap-Dec\" guestaccountid=\"5707\" guestaccountlocalid=\"49576\" accountname=\"Brandon Holbert\" accountnumber=\"9999\" usage=\"2\" pricelevel=\"\" discountid=\"\" rc=\"1\" rcid=\"35\" guestqty=\"2\"><GENERICINQUIRYRESPONSE offline=\"false\" guestaccountlocaltypeid=\"55\" alreadyinuse=\"false\" groupid=\"\" success=\"true\" guestaccountid=\"5707\" name=\"Brandon Holbert\" email=\"bholbert@umich.edu\" guestaccountlocalid=\"49576\" maxallowablebalance=\"200.0000\" usage=\"2\" rewardsid=\"\" pricelevel=\"\" discountid=\"\" usagebalance=\"33.40\" usagelimit=\"33.40\" accounttype=\"Bonap Declining\" accountnumber=\"9999\" pendingpoints=\"\" rewardspoints=\"\" totalmax=\"33.40\" maxcharge=\"10.60\"><A id=\"5707\" status=\"0\" name=\"Brandon Holbert\" company=\"\" email=\"bholbert@umich.edu\"><CA num=\"12345\" type=\"32\" id=\"4321\" name=\"Rewards Points Declining\" usage=\"2\" status=\"0\" amount=\"5646513.00\" /><CA num=\"9999\" type=\"56\" id=\"5244\" name=\"Bonap Inclining\" usage=\"1\" status=\"5\" pin=\"9999\" /><CA num=\"8888\" type=\"55\" id=\"5245\" name=\"Bonap Declining\" usage=\"2\" status=\"4\" pin=\"8888\" /><CA num=\"123456\" type=\"32\" id=\"43984\" name=\"Rewards Points Declining\" usage=\"2\" status=\"0\" pin=\"123456\" /><CA num=\"9999\" type=\"55\" id=\"49576\" name=\"Bonap Declining\" usage=\"2\" status=\"0\" /><CA num=\"123456\" type=\"55\" id=\"49596\" name=\"Bonap Declining\" usage=\"2\" status=\"0\" /><CA num=\"5555\" type=\"77\" id=\"49597\" name=\"Price Level Testing\" usage=\"2\" status=\"0\" /></A></GENERICINQUIRYRESPONSE></GENERIC></TENDER><ORDER previousorderid=\"-1\"><ITEM enabled=\"TRUE\" posid=\"000010\" identifier=\"000010\" price=\"10.00\" usequantity=\"0.00\" category1=\"\" category2=\"\" itemclassid=\"\" parentitemclassid=\"\" lookuponly=\"false\" IsLookupOnly=\"false\" canmodify=\"true\" quantity=\"1\" amountdue=\"10.00\" orderingid=\"57567b8e-a6bd-43bc-93b7-4d167d640db9\" menusahead=\"\" menuid=\"1\" menuoriginid=\"1\" menustackindex=\"0\" menustackreset=\"false\" autoclose=\"false\" uniqueorderitemid=\"4209ca55-adb5-486e-90c6-01f432e6e6ac\" createdate=\"2019-07-12 10:55:19\"><DETAIL buildgroup=\"1\" unitflag=\"false\" upsellflag=\"false\" image=\"egg_scrambled.png\" itemtype=\"Item\" daypart=\"Always\" preptime=\"\" alcoholflag=\"false\" employeeonlyflag=\"false\" coupon=\"\" menuboardimage=\"saladAntipastoSmall.png\" saleflag=\"false\" newflag=\"false\" samplesliceflag=\"false\" discountflag=\"false\" /><TEXT><BUTTONTEXT languageid=\"English\" buttontext=\"Bonapp Food Item 10\" /><POSTEXT languageid=\"English\" postext=\"Bonapp Food Item 10\" /><RECEIPTTEXT languageid=\"English\" receipttext=\"Bonapp Food Item 10\" /><KITCHENTEXT languageid=\"English\" kitchentext=\"Bonapp Food Item 10\" /><DESCRIPTION languageid=\"English\" descriptiontext=\"Bonapp Food Item 10\" /><MENUBOARDDESCRIPTION languageid=\"English\" menuboarddescription=\"Bonapp Food Item 10\" /><MENUBOARDTEXT languageid=\"English\" menuboardtext=\"Bonapp Food Item 10\" /></TEXT></ITEM></ORDER><TENDERRESULT ordertenderid=\"0e087d4b-8a7b-4a55-a884-de03f0342ff5\" tendertype=\"generictender5\" posorderid=\"\" posordernumber=\"0\" istaxexempt=\"False\" taxamount=\"0.00\" taxamount2=\"0.00\" chargableamount=\"10.60\" paymenttypeid=\"55\" name=\"Bonap-Dec\" usage=\"2\" guestaccountid=\"5707\" guestaccountlocalid=\"49576\" accountnumber=\"9999\" accountname=\"Brandon Holbert\" rc=\"1\" rcid=\"35\" guestqty=\"2\" remaining=\"22.80\" /><ROUTEDTO pcid=\"BWHBONAP-OMS\" posids=\"\" timestamp=\"2019-07-12 10:55:19.98\" /></COMPLETEORDER>",
                "2019-07-12 10:55:19.000"
            });

            dt.Rows.Add(new object[]
            {
                "5707",
                "C5AF8917-8C0B-4D9A-BCA9-255CB4F6E171",
                "290552",
                "<COMPLETEORDER pcid=\"BWHBONAP-POS\" locationid=\"BWHBONAP\" finalizecredit=\"true\" partialorder=\"false\" orderingstart=\"2019-07-12 08:01:15.413\" reopenedorder=\"False\" holdorderaction=\"0\" holdorder=\"false\" orderwasonhold=\"false\" discount=\"0.0\" status=\"0\" amountdue=\"106.00\" itemswereremoved=\"false\" activelanguage=\"English\" defaultlanguage=\"English\" cashierid=\"c7b7d260-a693-4f02-bff5-88d9f00d08d1\" cashierfirstname=\"Person\" cashierlastname=\"Cashier\" cashiernumber=\"\" origin=\"5\" smsnumber=\"\" togo=\"False\" ordertype=\"0\" subtotal=\"100.00\" salestax=\"6.00\" salestax2=\"0.00\" deliveryfee=\"0.0\" roundupcharity=\"0.0\" driverfee=\"0.0\" takeoutfee=\"0.0\" dineinfee=\"0\" gratuity=\"0.0\" credittips=\"0\" seatcount=\"0\" orderInfo=\"\" nodrawerassignment=\"false\" lastclosedby=\"BWHBONAP-POS\" name=\"Brandon Holbert\"><CUSTOMER guestaccountid=\"5707\" name=\"Brandon Holbert\" firstname=\"Brandon\" lastname=\"Holbert\" /><TENDER type=\"55\" tenderdiscount=\"0.0\" istaxexempt=\"false\" opendrawer=\"true\" taxamount=\"0.00\" taxamount2=\"0.00\" isnonpaymenttender=\"false\" manualentry=\"false\" voidlinkedtenders=\"false\" linkedtenderid=\"\" origin=\"5\" pcid=\"BWHBONAP-POS\" authorized=\"true\" processed=\"true\" ordertenderid=\"a260d04c-a97c-4828-97f9-39ec0a009703\"><GENERIC totalamount=\"106.00\" paymenttypeid=\"55\" name=\"Bonap-Dec\" guestaccountid=\"5707\" guestaccountlocalid=\"49576\" accountname=\"Brandon Holbert\" accountnumber=\"9999\" usage=\"2\" pricelevel=\"\" discountid=\"\" rc=\"1\" rcid=\"35\"><GENERICINQUIRYRESPONSE offline=\"false\" guestaccountlocaltypeid=\"55\" alreadyinuse=\"false\" groupid=\"\" success=\"true\" guestaccountid=\"5707\" name=\"Brandon Holbert\" email=\"bholbert@umich.edu\" guestaccountlocalid=\"49576\" maxallowablebalance=\"200.0000\" usage=\"2\" rewardsid=\"\" pricelevel=\"\" discountid=\"\" usagebalance=\"150.00\" usagelimit=\"150.00\" accounttype=\"Bonap Declining\" accountnumber=\"9999\" pendingpoints=\"\" rewardspoints=\"\" totalmax=\"150.00\" maxcharge=\"106.00\"><A id=\"5707\" status=\"0\" name=\"Brandon Holbert\" company=\"\" email=\"bholbert@umich.edu\"><CA num=\"12345\" type=\"32\" id=\"4321\" name=\"Rewards Points Declining\" usage=\"2\" status=\"0\" amount=\"5646513.00\" /><CA num=\"9999\" type=\"56\" id=\"5244\" name=\"Bonap Inclining\" usage=\"1\" status=\"5\" pin=\"9999\" /><CA num=\"8888\" type=\"55\" id=\"5245\" name=\"Bonap Declining\" usage=\"2\" status=\"4\" pin=\"8888\" /><CA num=\"123456\" type=\"32\" id=\"43984\" name=\"Rewards Points Declining\" usage=\"2\" status=\"0\" pin=\"123456\" /><CA num=\"9999\" type=\"55\" id=\"49576\" name=\"Bonap Declining\" usage=\"2\" status=\"0\" /><CA num=\"123456\" type=\"55\" id=\"49596\" name=\"Bonap Declining\" usage=\"2\" status=\"0\" /><CA num=\"5555\" type=\"77\" id=\"49597\" name=\"Price Level Testing\" usage=\"2\" status=\"0\" /></A></GENERICINQUIRYRESPONSE></GENERIC></TENDER><ORDER previousorderid=\"-1\"><ITEM enabled=\"TRUE\" posid=\"000010\" identifier=\"000010\" price=\"10.00\" usequantity=\"0.00\" category1=\"\" category2=\"\" itemclassid=\"\" parentitemclassid=\"\" lookuponly=\"false\" IsLookupOnly=\"false\" canmodify=\"true\" quantity=\"10\" amountdue=\"100.00\" orderingid=\"d157695f-bf2b-432e-aa60-81baf1689ac3\" menusahead=\"\" menuid=\"1\" menuoriginid=\"1\" menustackindex=\"0\" menustackreset=\"false\" isstarted=\"false\" isfulfilled=\"false\" starttime=\"\" fulfillmenttime=\"\" autoclose=\"false\" uniqueorderitemid=\"4b5a79c8-ecc8-4115-b9b6-91408c047180\" createdate=\"2019-07-12 08:02:05\"><DETAIL buildgroup=\"1\" unitflag=\"false\" upsellflag=\"false\" image=\"egg_scrambled.png\" itemtype=\"Item\" daypart=\"Always\" preptime=\"\" alcoholflag=\"false\" employeeonlyflag=\"false\" coupon=\"\" menuboardimage=\"saladAntipastoSmall.png\" saleflag=\"false\" newflag=\"false\" samplesliceflag=\"false\" discountflag=\"false\" /><TEXT><BUTTONTEXT languageid=\"English\" buttontext=\"Bonapp Food Item 10\" /><POSTEXT languageid=\"English\" postext=\"Bonapp Food Item 10\" /><RECEIPTTEXT languageid=\"English\" receipttext=\"Bonapp Food Item 10\" /><KITCHENTEXT languageid=\"English\" kitchentext=\"Bonapp Food Item 10\" /><DESCRIPTION languageid=\"English\" descriptiontext=\"Bonapp Food Item 10\" /><MENUBOARDDESCRIPTION languageid=\"English\" menuboarddescription=\"Bonapp Food Item 10\" /><MENUBOARDTEXT languageid=\"English\" menuboardtext=\"Bonapp Food Item 10\" /></TEXT></ITEM></ORDER><TENDERRESULT ordertenderid=\"a260d04c-a97c-4828-97f9-39ec0a009703\" tendertype=\"generictender5\" posorderid=\"\" posordernumber=\"0\" istaxexempt=\"False\" taxamount=\"0.00\" taxamount2=\"0.00\" chargableamount=\"106.00\" paymenttypeid=\"55\" name=\"Bonap-Dec\" usage=\"2\" guestaccountid=\"5707\" guestaccountlocalid=\"49576\" accountnumber=\"9999\" accountname=\"Brandon Holbert\" rc=\"1\" rcid=\"35\" remaining=\"44.00\" /><ROUTEDTO pcid=\"BWHBONAP-OMS\" posids=\"\" timestamp=\"2019-07-12 08:02:05.63\" /></COMPLETEORDER>",
                "2019-07-12 08:02:05.000"
            });

            return dt;
        }
        private DataTable BuildFakeDataTable_SingleRow()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("GuestAccountId");
            dt.Columns.Add("OrderId");
            dt.Columns.Add("OrderIntId");
            dt.Columns.Add("CompleteOrder");
            dt.Columns.Add("OrderDateTime");

            dt.Rows.Add(new object[]
            {
                "5707",
                "0644455F-0A3D-438D-B008-C23E2153F8A9",
                "290558",
                "<COMPLETEORDER pcid=\"BWHBONAP-POS\" locationid=\"BWHBONAP\" finalizecredit=\"true\" partialorder=\"false\" orderingstart=\"2019-07-12 10:55:05.776\" reopenedorder=\"False\" holdorderaction=\"0\" holdorder=\"false\" orderwasonhold=\"false\" discount=\"0.0\" status=\"0\" amountdue=\"10.60\" itemswereremoved=\"false\" activelanguage=\"English\" defaultlanguage=\"English\" cashierid=\"c7b7d260-a693-4f02-bff5-88d9f00d08d1\" cashierfirstname=\"Person\" cashierlastname=\"Cashier\" cashiernumber=\"\" origin=\"5\" smsnumber=\"\" togo=\"False\" ordertype=\"0\" subtotal=\"10.00\" salestax=\"0.60\" salestax2=\"0.00\" deliveryfee=\"0.0\" roundupcharity=\"0.0\" driverfee=\"0.0\" takeoutfee=\"0.0\" dineinfee=\"0\" gratuity=\"0.0\" credittips=\"0\" seatcount=\"0\" orderInfo=\"\" nodrawerassignment=\"false\" lastclosedby=\"BWHBONAP-POS\" name=\"Brandon Holbert\"><CUSTOMER guestaccountid=\"5707\" name=\"Brandon Holbert\" firstname=\"Brandon\" lastname=\"Holbert\" /><TENDER type=\"55\" tenderdiscount=\"0.0\" istaxexempt=\"false\" opendrawer=\"true\" taxamount=\"0.00\" taxamount2=\"0.00\" isnonpaymenttender=\"false\" manualentry=\"false\" voidlinkedtenders=\"false\" linkedtenderid=\"\" origin=\"5\" pcid=\"BWHBONAP-POS\" authorized=\"true\" processed=\"true\" ordertenderid=\"0e087d4b-8a7b-4a55-a884-de03f0342ff5\"><GENERIC totalamount=\"10.60\" paymenttypeid=\"55\" name=\"Bonap-Dec\" guestaccountid=\"5707\" guestaccountlocalid=\"49576\" accountname=\"Brandon Holbert\" accountnumber=\"9999\" usage=\"2\" pricelevel=\"\" discountid=\"\" rc=\"1\" rcid=\"35\" guestqty=\"2\"><GENERICINQUIRYRESPONSE offline=\"false\" guestaccountlocaltypeid=\"55\" alreadyinuse=\"false\" groupid=\"\" success=\"true\" guestaccountid=\"5707\" name=\"Brandon Holbert\" email=\"bholbert@umich.edu\" guestaccountlocalid=\"49576\" maxallowablebalance=\"200.0000\" usage=\"2\" rewardsid=\"\" pricelevel=\"\" discountid=\"\" usagebalance=\"33.40\" usagelimit=\"33.40\" accounttype=\"Bonap Declining\" accountnumber=\"9999\" pendingpoints=\"\" rewardspoints=\"\" totalmax=\"33.40\" maxcharge=\"10.60\"><A id=\"5707\" status=\"0\" name=\"Brandon Holbert\" company=\"\" email=\"bholbert@umich.edu\"><CA num=\"12345\" type=\"32\" id=\"4321\" name=\"Rewards Points Declining\" usage=\"2\" status=\"0\" amount=\"5646513.00\" /><CA num=\"9999\" type=\"56\" id=\"5244\" name=\"Bonap Inclining\" usage=\"1\" status=\"5\" pin=\"9999\" /><CA num=\"8888\" type=\"55\" id=\"5245\" name=\"Bonap Declining\" usage=\"2\" status=\"4\" pin=\"8888\" /><CA num=\"123456\" type=\"32\" id=\"43984\" name=\"Rewards Points Declining\" usage=\"2\" status=\"0\" pin=\"123456\" /><CA num=\"9999\" type=\"55\" id=\"49576\" name=\"Bonap Declining\" usage=\"2\" status=\"0\" /><CA num=\"123456\" type=\"55\" id=\"49596\" name=\"Bonap Declining\" usage=\"2\" status=\"0\" /><CA num=\"5555\" type=\"77\" id=\"49597\" name=\"Price Level Testing\" usage=\"2\" status=\"0\" /></A></GENERICINQUIRYRESPONSE></GENERIC></TENDER><ORDER previousorderid=\"-1\"><ITEM enabled=\"TRUE\" posid=\"000010\" identifier=\"000010\" price=\"10.00\" usequantity=\"0.00\" category1=\"\" category2=\"\" itemclassid=\"\" parentitemclassid=\"\" lookuponly=\"false\" IsLookupOnly=\"false\" canmodify=\"true\" quantity=\"1\" amountdue=\"10.00\" orderingid=\"57567b8e-a6bd-43bc-93b7-4d167d640db9\" menusahead=\"\" menuid=\"1\" menuoriginid=\"1\" menustackindex=\"0\" menustackreset=\"false\" autoclose=\"false\" uniqueorderitemid=\"4209ca55-adb5-486e-90c6-01f432e6e6ac\" createdate=\"2019-07-12 10:55:19\"><DETAIL buildgroup=\"1\" unitflag=\"false\" upsellflag=\"false\" image=\"egg_scrambled.png\" itemtype=\"Item\" daypart=\"Always\" preptime=\"\" alcoholflag=\"false\" employeeonlyflag=\"false\" coupon=\"\" menuboardimage=\"saladAntipastoSmall.png\" saleflag=\"false\" newflag=\"false\" samplesliceflag=\"false\" discountflag=\"false\" /><TEXT><BUTTONTEXT languageid=\"English\" buttontext=\"Bonapp Food Item 10\" /><POSTEXT languageid=\"English\" postext=\"Bonapp Food Item 10\" /><RECEIPTTEXT languageid=\"English\" receipttext=\"Bonapp Food Item 10\" /><KITCHENTEXT languageid=\"English\" kitchentext=\"Bonapp Food Item 10\" /><DESCRIPTION languageid=\"English\" descriptiontext=\"Bonapp Food Item 10\" /><MENUBOARDDESCRIPTION languageid=\"English\" menuboarddescription=\"Bonapp Food Item 10\" /><MENUBOARDTEXT languageid=\"English\" menuboardtext=\"Bonapp Food Item 10\" /></TEXT></ITEM></ORDER><TENDERRESULT ordertenderid=\"0e087d4b-8a7b-4a55-a884-de03f0342ff5\" tendertype=\"generictender5\" posorderid=\"\" posordernumber=\"0\" istaxexempt=\"False\" taxamount=\"0.00\" taxamount2=\"0.00\" chargableamount=\"10.60\" paymenttypeid=\"55\" name=\"Bonap-Dec\" usage=\"2\" guestaccountid=\"5707\" guestaccountlocalid=\"49576\" accountnumber=\"9999\" accountname=\"Brandon Holbert\" rc=\"1\" rcid=\"35\" guestqty=\"2\" remaining=\"22.80\" /><ROUTEDTO pcid=\"BWHBONAP-OMS\" posids=\"\" timestamp=\"2019-07-12 10:55:19.98\" /></COMPLETEORDER>",
                "2019-07-12 10:55:19.000"
            });

            return dt;
        }
        private string FakeCompleteOrder(string itemXmlString)
        {
            return $"<COMPLETEORDER><TENDER><LOYALTY><LOYALTYRESPONSE/></LOYALTY></TENDER><ORDER>{itemXmlString}</ORDER></COMPLETEORDER>";
        }
        private GuestAccountPreviousOrder SetupPreviousOrderWithItemList(XmlElement xml, string orderid)
        {
            return new GuestAccountPreviousOrder() { GuestAccountPreviousOrderItems = new List<GuestAccountPreviousOrderItem>() { new GuestAccountPreviousOrderItem(xml) }, OrderId = orderid };
        }
        private void SetupMockPreviousOrders(XmlElement itemXml_1, XmlElement itemXml_2)
        {
            _mockGA.Setup(x => x.PreviousOrders).Returns(new List<GuestAccountPreviousOrder>()
            {
                SetupPreviousOrderWithItemList(itemXml_1, "1"),
                SetupPreviousOrderWithItemList(itemXml_2, "2")
            });
        }
        private void SetupMockPreviousOrders(XmlElement itemXml_1)
        {
            _mockGA.Setup(x => x.PreviousOrders).Returns(new List<GuestAccountPreviousOrder>()
            {
                SetupPreviousOrderWithItemList(itemXml_1, "1")
            });
        }
        private void SetupMockLocationPublishedItems(LocationPublishedItem item)
        {
            _mockGA.Setup(x => x.GetLocationPublishedItems("5DDD504D-D8EA-43BD-A46D-E4185E2ADE49")).Returns(new List<LocationPublishedItem>() { item });
            _mockGA.Setup(x => x.LocationPublishedItems).Returns(new List<LocationPublishedItem>() { item });
        }
        private void SetupMockLocationPublishedItems()
        {
            _mockGA.Setup(x => x.GetLocationPublishedItems("5DDD504D-D8EA-43BD-A46D-E4185E2ADE49")).Returns(new List<LocationPublishedItem>());
        }

        public GuestAccountTests()
        {
            _mockGA = new Mock<GuestAccount>();
            _mockGA.Setup(x => x.GuestAccountId).Returns(5707);
            _mockGA.Setup(x => x.PreviousOrders).Returns(new List<GuestAccountPreviousOrder>());
            _mockGA.Setup(x => x.CompanyCode).Returns("NDV");
            _mockGA.Setup(x => x.CurrentLocationId).Returns("5DDD504D-D8EA-43BD-A46D-E4185E2ADE49");

            _itemXml = SetupXmlElement("<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Always\" /></ITEM>");
        }

        [Fact]
        public void NoMatchingLocationItems_ReturnEmptyOrderList()
        {
            SetupMockLocationPublishedItems();
            _mockGA.Object.FilterSavedPreviousOrders(BuildCustomOrderTable(""));
            Empty(_mockGA.Object.PreviousOrders);
        }
        [Fact]
        public void OneMatchingItemAtLocation_ReturnListWithOneOrder()
        {
            SetupMockLocationPublishedItems(new LocationPublishedItem(1, "1", new List<string>() { "Dinner" }));
            _mockGA.Setup(x => x.PreviousOrdersDisplayCount).Returns(5);
            _mockGA.Setup(x => x.CurrentMenuDayParts).Returns(new List<string>() { "Dinner" });
            _mockGA.Object.FilterSavedPreviousOrders(BuildCustomOrderTable("<ITEM posid=\"1\" menuid=\"1\"><DETAIL daypart=\"Always\" /></ITEM>"));
            Single(_mockGA.Object.PreviousOrders);
        }
        [Fact]
        public void OrderHasSameItemAsPublishedList_ReturnItemInList()
        {
            SetupMockLocationPublishedItems(new LocationPublishedItem(1, "000010", new List<string>() { "Dinner" }));
            _mockGA.Setup(x => x.PreviousOrdersDisplayCount).Returns(5);
            _mockGA.Setup(x => x.CurrentMenuDayParts).Returns(new List<string>() { "Dinner" });
            _mockGA.Object.FilterSavedPreviousOrders(BuildFakeDataTable_SingleRow());
            Single(_mockGA.Object.PreviousOrders);
        }

        [Fact]
        public void NoOrdersInList_ReturnsEmptyList()
        {
            _mockGA.Setup(x => x.PreviousOrders).Returns(new List<GuestAccountPreviousOrder>());
            _mockGA.Object.GetUniqueOrders();
            Empty(_mockGA.Object.PreviousOrders);
        }
        [Fact]
        public void OneOrderInList_ReturnsOneOrder()
        {
            SetupMockPreviousOrders(_itemXml);
            _mockGA.Object.GetUniqueOrders();
            Single(_mockGA.Object.PreviousOrders);
        }
        [Fact]
        public void TwoDuplicateOrdersInList_ReturnsOneOrder()
        {
            SetupMockPreviousOrders(_itemXml, _itemXml);
            _mockGA.Object.GetUniqueOrders();
            Single(_mockGA.Object.PreviousOrders);
        }
        [Fact]
        public void TwoUniqueOrdersInList_ReturnTwoOrdersInList()
        {
            SetupMockPreviousOrders(_itemXml, SetupXmlElement("<ITEM posid=\"2\" menuid=\"1\"><DETAIL daypart=\"Always\" /></ITEM>"));
            _mockGA.Object.GetUniqueOrders();
            Equal(2, _mockGA.Object.PreviousOrders.Count);
        }
        [Fact]
        public void DataTableHasNoRows_ReturnZero()
        {
            GuestAccount ga = new GuestAccount();
            DataTable dt = new DataTable();
            Equal(0, ga.GetNextMaxOrderIntId(dt));
        }
        [Fact]
        public void DataTableHasRowsWithOrderIntIds_ReturnMinimum()
        {
            GuestAccount ga = new GuestAccount();
            DataTable dt = new DataTable();

            dt.Columns.Add("OrderIntId");
            dt.Rows.Add(new object[] { "10" });
            dt.Rows.Add(new object[] { "8" });
            dt.Rows.Add(new object[] { "5" });
            dt.Rows.Add(new object[] { "1" });

            Equal(1, ga.GetNextMaxOrderIntId(dt));
        }

        [Fact]
        public void PublishedItemListIsNull_GetUnFilteredPreviousOrdersIsCalled()
        {
            List<LocationPublishedItem> list = null;
            DataTable dt = new DataTable();
            _mockGA.Setup(x => x.LocationPublishedItems).Returns(list);
            _mockGA.Object.LoadPreviousOrdersFromTable(dt, string.Empty);
            _mockGA.Verify(x => x.GetUnfilteredPreviousOrders(dt), Times.Once);
        }
        [Fact]
        public void PublishedItemListIsEmptyList_LoopThroughPreviousOrderBatchesIsCalled()
        {
            DataTable dt = new DataTable();
            _mockGA.Setup(x => x.LocationPublishedItems).Returns(new List<LocationPublishedItem>());
            _mockGA.Object.LoadPreviousOrdersFromTable(dt, "TEST");
            _mockGA.Verify(x => x.LoopThroughPreviousOrderBatches(dt, It.IsAny<string>()), Times.Once);
        }
        [Fact]
        public void PublishedListIsNotEmpty_LoopThroughPreviousOrderBatchesIsCalled()
        {
            List<LocationPublishedItem> list = new List<LocationPublishedItem>();
            list.Add(new LocationPublishedItem());

            DataTable dt = new DataTable();
            _mockGA.Setup(x => x.LocationPublishedItems).Returns(list);
            _mockGA.Object.LoadPreviousOrdersFromTable(dt, string.Empty);
            _mockGA.Verify(x => x.LoopThroughPreviousOrderBatches(dt, It.IsAny<string>()), Times.Once);
        }
    }
}
    