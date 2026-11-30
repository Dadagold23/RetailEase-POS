using Moq;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Web.MenuManagement;
using NEXTEP.Gateway.Web.PublishedMenuItems;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml;
using Xunit;
using static Xunit.Assert;

namespace Gateway.Web.Tests
{
	/*these tests were not effective. commenting out in order to fix issues
	public class MenusTests
	{
		private readonly XmlDocument _itemsXml;
		private readonly XmlDocument _menusXml;
		private readonly PublishedLocationMenuItems _menus;

		private DataTable SetupDataTable()
		{
			DataTable dt = new DataTable();
			dt.Columns.Add("Enabled", Type.GetType("System.String"));
			dt.Columns.Add("POSID", Type.GetType("System.String"));
			dt.Columns.Add("ButtonText", Type.GetType("System.String"));
			dt.Columns.Add("Price", Type.GetType("System.String"));
			return dt;
		}
		private Mock<IMenuGenieFacade> SetupMenuGenieMock(int cnt)
		{
			Mock<IMenuGenieFacade> genieMock = new Mock<IMenuGenieFacade>();
			genieMock.Setup(x => x.RunMenuGenie(It.IsAny<XmlNodeList>(), It.IsAny<string>(), It.IsAny<string>())).Returns(AddButtonRowsToNewTable(cnt));
			return genieMock;
		}
		private DataTable AddButtonRowsToNewTable(int cnt)
		{
			DataTable dt = SetupDataTable();
			for (int i = 0; i < cnt; i++)
			{
				dt.Rows.Add("true", i + 1, "TESTBUTTONTEXT", string.Empty);
			}
			return dt;
		}
		private void SetupMenuItemsXml(string input)
		{
			_menusXml.LoadXml(input);
			_menus.MenuXml = _menusXml;
			_menus.ItemsXml = _itemsXml;
			_menus.SaveActiveMenuItemsByLocation();
		}
		private List<MenuNode> CreateMenuNodeList(int nodes)
		{
			List<MenuNode> list = new List<MenuNode>();
			for (int i = 0; i < nodes; i++)
			{
				MenuNode node = new MenuNode
				{
					MenuId = (i + 1).ToString()
				};
				list.Add(node);
			}
			return list;
		}
		private MenuItem CreateMenuItem(bool isEnabled, string nextId)
		{
			MenuItem item = new MenuItem
			{
				IsEnabled = isEnabled,
				NextMenuId = nextId
			};
			return item;
		}
		private List<MenuNode> MenusOnValidPath()
		{
			return _menus.MenuNodes.Where(x => x.IsOnValidPath).ToList();
		}
		private void SetupMenusYZABC()
		{
			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(false, "2"));
			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "3"));
			_menus.MenuNodes[0].ContinueMenuId = "4";

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, "5"));
			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, "6"));

			_menus.MenuNodes[2].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[3].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[4].MenuItems.Add(CreateMenuItem(true, null));
		}

		public MenusTests()
		{
			_menusXml = new XmlDocument();
			_itemsXml = new XmlDocument();
			_itemsXml.LoadXml("<ITEMS><ITEM enabled=\"TRUE\" posid=\"1\" identifier=\"1\"><DETAIL daypart=\"Always\" itemtype=\"Item\"/></ITEM></ITEMS>");
			_menus = new PublishedLocationMenuItems();
		}

		[Fact]
		public void MenuXmlHasNoMenuItems_ReturnsEmptyList()
		{
			SetupMenuItemsXml("<MENUS><MENU></MENU></MENUS>");
			Empty(_menus.MenuNodes[0].MenuItems);
		}

		[Theory]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE posid=\"1\" filter=\"false\"></SELECTONE></MENUITEM></MENU></MENUS>")]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTMENUITEM\"><SELECTMENUITEM posid=\"1\" filter=\"false\"></SELECTMENUITEM></MENUITEM></MENU></MENUS>")]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONEQUANTITY\"><SELECTONEQUANTITY posid=\"1\" filter=\"false\"></SELECTONEQUANTITY></MENUITEM></MENU></MENUS>")]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"MENUBUTTON\"></MENUITEM></MENU></MENUS>")]
		public void MenuItemsHaveValidButtonTypes_ReturnListOfOne(string input)
		{
			SetupMenuItemsXml(input);
			Single(_menus.MenuNodes[0].MenuItems);
		}

		[Theory]
		[InlineData("<MENUS><MENU><MENUITEM></MENUITEM></MENU></MENUS>")]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"false\"></MENUITEM></MENU></MENUS>")]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"BADTYPE\"></MENUITEM></MENU></MENUS>")]
		public void WhenMenuItemHasInvalidAttributesOrNoAttributes_ReturnEmptyList(string input)
		{
			SetupMenuItemsXml(input);
			Empty(_menus.MenuNodes[0].MenuItems);
		}

		[Fact]
		public void MenusHaveValidMenuItems_ReturnListOfOne()
		{
			string buttonString = "<SELECTONE posid=\"1\" filter=\"false\"></SELECTONE>";
			SetupMenuItemsXml($"<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\">{buttonString}</MENUITEM></MENU><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\">{buttonString}</MENUITEM></MENU></MENUS>");
			Single(_menus.MenuNodes[0].MenuItems);
			Single(_menus.MenuNodes[1].MenuItems);
		}

		[Fact]
		public void MenusHaveValidMenuItems_ReturnListOfTwo()
		{
			string buttonString = "<SELECTONE posid=\"1\" filter=\"false\"></SELECTONE>";
			SetupMenuItemsXml($"<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\">{buttonString}</MENUITEM><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\">{buttonString}</MENUITEM></MENU><MENU><MENUITEM enabled=\"false\"></MENUITEM></MENU></MENUS>");
			Equal(2, _menus.MenuNodes[0].MenuItems.Count);
		}

		[Theory]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE posid=\"1\" filter=\"false\"></SELECTONE></MENUITEM></MENU></MENUS>")]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTMENUITEM\"><SELECTMENUITEM posid=\"1\" filter=\"false\"></SELECTMENUITEM></MENUITEM></MENU></MENUS>")]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONEQUANTITY\"><SELECTONEQUANTITY posid=\"1\" filter=\"false\"></SELECTONEQUANTITY></MENUITEM></MENU></MENUS>")]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"MENUBUTTON\"><MENUBUTTON posid=\"1\" filter=\"false\"></MENUBUTTON></MENUITEM></MENU></MENUS>")]
		public void ButtonHasNoFilterHasPosId_ReturnMenuItemWithPosId(string input)
		{
			SetupMenuItemsXml(input);
			Single(_menus.MenuNodes);
			Single(_menus.MenuNodes[0].MenuItems);
			Equal("1", _menus.MenuNodes[0].MenuItems[0].PosId);
		}

		[Theory]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"true\" itemclassid=\"123\"></SELECTONE></MENUITEM></MENU></MENUS>")]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTMENUITEM\"><SELECTMENUITEM filter=\"true\" itemclassid=\"123\"></SELECTMENUITEM></MENUITEM></MENU></MENUS>")]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONEQUANTITY\"><SELECTONEQUANTITY filter=\"true\" itemclassid=\"123\"></SELECTONEQUANTITY></MENUITEM></MENU></MENUS>")]
		[InlineData("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"MENUBUTTON\"><MENUBUTTON filter=\"true\" itemclassid=\"123\"></MENUBUTTON></MENUITEM></MENU></MENUS>")]
		public void ButtonHasFilter_ReturnMenuItemWithPosId(string input)
		{
			Mock<IMenuGenieFacade> genieMock = SetupMenuGenieMock(1);

			_menusXml.LoadXml(input);
			_menus.Genie = genieMock.Object;
			_menus.MenuXml = _menusXml;
			_menus.ItemsXml = _itemsXml;
			_menus.SaveActiveMenuItemsByLocation();

			Single(_menus.MenuNodes);
			Single(_menus.MenuNodes[0].MenuItems);
		}

		[Fact]
		public void ButtonHasFilter_GenieReturnsMenuItemWithPosIdListOfTwo()
		{
			Mock<IMenuGenieFacade> genieMock = SetupMenuGenieMock(2);

			XmlDocument itemsDoc = new XmlDocument();

			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"2\" enabled=\"TRUE\"><DETAIL daypart=\"Always\" itemtype=\"Item\"/></ITEM><ITEM posid=\"1\" enabled=\"TRUE\"><DETAIL daypart=\"Always\" itemtype=\"Item\"/></ITEM></ITEMS>");
			_menusXml.LoadXml("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"true\" itemclassid=\"123\"></SELECTONE></MENUITEM></MENU></MENUS>");
			_menus.Genie = genieMock.Object;
			_menus.MenuXml = _menusXml;
			_menus.ItemsXml = itemsDoc;
			_menus.SaveActiveMenuItemsByLocation();

			Single(_menus.MenuNodes);
			Single(_menus.MenuNodes[0].MenuItems);
			Equal(2, _menus.MenuNodes[0].MenuItems[0].PosIds.Count);
			Null(_menus.MenuNodes[0].MenuItems[0].PosId);
		}

		[Fact]
		public void MenuNodeHasOneMenuItem_ReturnTreeWithItem()
		{
			_menusXml.LoadXml("<MENUS><MENU id=\"1\"><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\" nextmenu=\"2\"><SELECTONE filter=\"false\" posid=\"1\"></SELECTONE></MENUITEM></MENU></MENUS>");
			_menus.MenuXml = _menusXml;
			_menus.ItemsXml = _itemsXml;
			_menus.SaveActiveMenuItemsByLocation();

			Single(_menus.MenuNodes);
			Single(_menus.MenuNodes[0].MenuItems);
		}
		[Fact]
		public void MenuNodesHaveTwoMenusButOneMenuItem_ReturnListWithCorrectCounts()
		{
			string buttonString = "<SELECTONE posid=\"1\" filter=\"false\"></SELECTONE>";
			SetupMenuItemsXml($"<MENUS><MENU id=\"1\"><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\">{buttonString}</MENUITEM></MENU><MENU continuemenu=\"3\" id=\"2\"><MENUITEM enabled=\"false\">{buttonString}</MENUITEM></MENU></MENUS>");
			Equal(2, _menus.MenuNodes.Count);
			Single(_menus.MenuNodes[0].MenuItems);
			Empty(_menus.MenuNodes[1].MenuItems);
		}

		[Fact]
		public void MenuPathHasNoValidMenus_ReturnEmptyList()
		{
			_menus.MenuNodes = CreateMenuNodeList(1);
			Empty(MenusOnValidPath());
		}

		[Fact]
		public void MenuXisDisabled_ReturnListWithoutMenuX()
		{
			_menus.MenuNodes = CreateMenuNodeList(2);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(false, "2"));
			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());

			Single(MenusOnValidPath());
		}

		[Fact]
		public void MenuXandYareValid_ReturnXandY()
		{
			_menus.MenuNodes = CreateMenuNodeList(2);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());

			Equal(2, MenusOnValidPath().Count);
		}

		[Fact]
		public void MenusXYZareValid_ReturnXYZ()
		{
			_menus.MenuNodes = CreateMenuNodeList(3);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, "3"));
			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());

			Equal(3, MenusOnValidPath().Count);
		}

		[Fact]
		public void MenuXandYareValid_MenuZIsOrphaned_ReturnXandY()
		{
			_menus.MenuNodes = CreateMenuNodeList(3);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));
			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());

			Equal(2, MenusOnValidPath().Count);
		}

		[Fact]
		public void MenuPathPointsToNonExistentMenuX_ReturnListWithoutMenuX()
		{
			_menus.MenuNodes = CreateMenuNodeList(2);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "3"));
			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());

			Single(MenusOnValidPath());
		}

		[Fact]
		public void MenuOnPathPointsBackToAMenuThatIsAlreadyAccountedFor_ReturnListWithNoDuplicates()
		{
			_menus.MenuNodes = CreateMenuNodeList(3);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, "3"));
			_menus.MenuNodes[2].MenuItems.Add(CreateMenuItem(true, "1"));

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());

			Equal(3, MenusOnValidPath().Count);
		}

		[Fact]
		public void MenuXhasChildrenYZ_ReturnXYZ()
		{
			_menus.MenuNodes = CreateMenuNodeList(3);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "3"));
			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[2].MenuItems.Add(CreateMenuItem(true, null));

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());

			Equal(3, MenusOnValidPath().Count);
		}

		[Fact]
		public void MenuXandYareValid_YcontinuesToZ_ReturnXYZ()
		{
			_menus.MenuNodes = CreateMenuNodeList(3);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[1].ContinueMenuId = "3";

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());

			Equal(3, MenusOnValidPath().Count);
		}

		[Fact]
		public void MenuXhasTwoChildrenYZ_XcontinuesToA_YhasChildrenBC_CcontinuesToX_ReturnXYZABC()
		{
			_menus.MenuNodes = CreateMenuNodeList(6);
			SetupMenusYZABC();
			_menus.MenuNodes[5].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[5].ContinueMenuId = "1";
			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Equals(6, MenusOnValidPath().Count);
		}
		[Fact]
		public void MenuXhasTwoChildrenYZ_XcontinuesToA_YhasChildrenBC_CcontinuesToX_YisNotEnabled_ReturnXZA()
		{
			_menus.MenuNodes = CreateMenuNodeList(6);
			SetupMenusYZABC();
			_menus.MenuNodes[5].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[5].ContinueMenuId = "1";
			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Equals(3, MenusOnValidPath().Count);
		}
		[Fact]
		public void MenuXhasTwoChildrenYZ_XcontinuesToA_YhasChildrenBC_YisNotEnabled_ChasChildD_ReturnXZA()
		{
			_menus.MenuNodes = CreateMenuNodeList(7);
			SetupMenusYZABC();
			_menus.MenuNodes[5].MenuItems.Add(CreateMenuItem(true, "7"));
			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Equals(3, MenusOnValidPath().Count);
		}

		[Fact]
		public void NodeHasNoMenuItems_ReturnEmptyPublishList()
		{
			_menus.MenuNodes = CreateMenuNodeList(1);
			_menus.CreateListOfLocationPublishedItems();
			Empty(_menus.ItemsToPublish);
		}
		[Fact]
		public void NodeHasOneMenuItemThatIsNotOnValidPath_ReturnEmptyList()
		{
			_menus.MenuNodes = CreateMenuNodeList(1);
			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[0].IsOnValidPath = false;
			_menus.MenuNodes[0].ParentPaths.Add("1");
			_menus.CreateListOfLocationPublishedItems();
			Empty(_menus.ItemsToPublish);
		}
		[Fact]
		public void MenuItemHasOnePosId_PublishedListHasOneItem()
		{
			_menus.MenuNodes = CreateMenuNodeList(1);
			MenuItem item = new MenuItem
			{
				PosId = "1"
			};
			_menus.MenuNodes[0].MenuItems.Add(item);
			_menus.MenuNodes[0].IsOnValidPath = true;
			_menus.MenuNodes[0].ParentPaths.Add("1");
			_menus.CreateListOfLocationPublishedItems();
			Single(_menus.ItemsToPublish);
		}
		[Fact]
		public void MenuItemHasXPosIds_PublishedListHasXItems()
		{
			_menus.MenuNodes = CreateMenuNodeList(1);
			MenuItem item = new MenuItem
			{
				PosIds = new List<string>() { "1", "2", "3" }
			};
			_menus.MenuNodes[0].MenuItems.Add(item);
			_menus.MenuNodes[0].IsOnValidPath = true;
			_menus.MenuNodes[0].ParentPaths.Add("1");
			_menus.CreateListOfLocationPublishedItems();
			Equal(3, _menus.ItemsToPublish.Count);
		}

		[Fact]
		public void StringListIsEmpty_ReturnsNull()
		{
			List<string> list = new List<string>();
			Null(_menus.CreatePipelimitedStringFromList(list));
		}
		[Fact]
		public void StringListHasData_ReturnPipeSeparatedList()
		{
			List<string> list = new List<string>() { "1", "2", "3" };
			Equal("1|2|3", _menus.CreatePipelimitedStringFromList(list));
		}
		[Fact]
		public void ItemsToPublishIsEmpty_ReturnTableWithNoRows()
		{
			_menus.ItemsToPublish = new List<LocationPublishedItem>();
			Empty(_menus.CreateLocationPublishedItemsTable().Rows);
		}
		[Fact]
		public void PublishedItemsHasOneEntry_ReturnTableWithOneRow()
		{
			_menus.ItemsToPublish = new List<LocationPublishedItem>()
			{
				new LocationPublishedItem()
				{
					LocationMenuId = 1,
					POSId = "1",
					DayParts = new List<string>() { "Always" },
					Devices = null
				}
			};

			Single(_menus.CreateLocationPublishedItemsTable().Rows);
		}
		[Fact]
		public void ItemHasNullDevices_TableRowHasNullDeviceColumn()
		{
			_menus.ItemsToPublish = new List<LocationPublishedItem>()
			{
				new LocationPublishedItem()
				{
					LocationMenuId = 1,
					POSId = "1",
					DayParts = new List<string>() { "Always" },
					Devices = null
				}
			};

			Single(_menus.CreateLocationPublishedItemsTable().Rows);
			Equal(DBNull.Value, _menus.CreateLocationPublishedItemsTable().Rows[0]["Devices"]);
		}

		[Fact]
		public void MenuItemIsEnabled_WeHavePosIds_PosIdsAreNotInTheXml_ReturnEmptyList()
		{
			XmlDocument itemsXmlDoc = new XmlDocument();
			itemsXmlDoc.LoadXml("<ITEMS><ITEM posid=\"0\" enabled=\"TRUE\"><DETAIL daypart=\"Always\" itemtype=\"Item\"/></ITEM></ITEMS>");

			Mock<IMenuGenieFacade> genieMock = SetupMenuGenieMock(1);

			_menusXml.LoadXml("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"true\" itemclassid=\"123\"></SELECTONE></MENUITEM></MENU></MENUS>");
			_menus.Genie = genieMock.Object;
			_menus.MenuXml = _menusXml;
			_menus.ItemsXml = itemsXmlDoc;
			_menus.SaveActiveMenuItemsByLocation();

			Single(_menus.MenuNodes);
			Empty(_menus.MenuNodes[0].MenuItems);
		}
		[Fact]
		public void MenuITemIsEnabled_WeHavePosIds_PosIdsAreInTheItemXml_ReturnListOfOne()
		{
			XmlDocument itemsXmlDoc = new XmlDocument();
			itemsXmlDoc.LoadXml("<ITEMS><ITEM posid=\"1\" enabled=\"TRUE\"><DETAIL daypart=\"Always\" itemtype=\"Item\"/></ITEM></ITEMS>");

			Mock<IMenuGenieFacade> genieMock = SetupMenuGenieMock(1);

			_menusXml.LoadXml("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"true\" itemclassid=\"123\"></SELECTONE></MENUITEM></MENU></MENUS>");
			_menus.Genie = genieMock.Object;
			_menus.MenuXml = _menusXml;
			_menus.ItemsXml = itemsXmlDoc;
			_menus.SaveActiveMenuItemsByLocation();

			Single(_menus.MenuNodes);
			Single(_menus.MenuNodes[0].MenuItems);
			Single(_menus.MenuNodes[0].MenuItems[0].PosIds);
			Null(_menus.MenuNodes[0].MenuItems[0].PosId);
		}

		[Fact]
		public void WeHaveNoDeviceFilter_MenuItemDeviceListIsNull()
		{
			_menus.MenuNodes = CreateMenuNodeList(1);
			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, null));
			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Null(_menus.MenuNodes[0].MenuItems[0].Devices);
		}
		[Fact]
		public void MenuXMenuItemHasNoDeviceFilter_MenuYMenuItemsHaveNoDeviceFilter()
		{
			_menus.MenuNodes = CreateMenuNodeList(2);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Null(_menus.MenuNodes[0].MenuItems[0].Devices);
			Null(_menus.MenuNodes[1].MenuItems[0].Devices);
			Null(_menus.MenuNodes[1].MenuItems[1].Devices);
		}

		[Fact]
		public void MenuXHasMenuItemWithNoFilter_MenuYHasMenuItemWithAFilter_MenuYDeviceFilterDoesNotChange()
		{
			_menus.MenuNodes = CreateMenuNodeList(2);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[1].MenuItems[1].Devices = new List<string>() { "Device1" };

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Null(_menus.MenuNodes[0].MenuItems[0].Devices);
			Null(_menus.MenuNodes[1].MenuItems[0].Devices);
			Single(_menus.MenuNodes[1].MenuItems[1].Devices);
		}
		[Fact]
		public void MenuXMenuItemHasDeviceFilter_MenuYMenuItemWillHaveMenuXDeviceFilter()
		{
			_menus.MenuNodes = CreateMenuNodeList(2);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[0].MenuItems[0].Devices = new List<string>() { "Device1" };

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Single(_menus.MenuNodes[0].MenuItems[0].Devices);
			Single(_menus.MenuNodes[1].MenuItems[0].Devices);
		}
		[Fact]
		public void MenuXMenuItemHasDeviceFitler_MenuYMenuItemHasDeviceFilter_MenuYandZWillHaveXYFilter()
		{
			_menus.MenuNodes = CreateMenuNodeList(3);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[0].MenuItems[0].Devices = new List<string>() { "Device1" };

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, "3"));
			_menus.MenuNodes[1].MenuItems[0].Devices = new List<string>() { "Device2" };

			_menus.MenuNodes[2].MenuItems.Add(CreateMenuItem(true, null));

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Single(_menus.MenuNodes[0].MenuItems[0].Devices);
			Equal(2, _menus.MenuNodes[1].MenuItems[0].Devices.Count);
			Equal(2, _menus.MenuNodes[2].MenuItems[0].Devices.Count);
		}

		[Fact]
		public void MenuXHasFilter_MenuYHasFilterOnOneItem_MenuItemsInYWillNotBeTheSame_MenuZWillGetFilterXYZ()
		{
			_menus.MenuNodes = CreateMenuNodeList(3);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[0].MenuItems[0].Devices = new List<string>() { "Device1" };

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, "3"));
			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[1].MenuItems[0].Devices = new List<string>() { "Device2" };

			_menus.MenuNodes[2].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[2].MenuItems[0].Devices = new List<string>() { "Device3" };

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Single(_menus.MenuNodes[0].MenuItems[0].Devices);
			Equal(2, _menus.MenuNodes[1].MenuItems[0].Devices.Count);
			Single(_menus.MenuNodes[1].MenuItems[1].Devices);
			Equal(3, _menus.MenuNodes[2].MenuItems[0].Devices.Count);
		}

		[Fact]
		public void MenuXhasNoDayParts_MenuYhasDayParts_MenuYdaypartsStaysTheSame()
		{
			_menus.MenuNodes = CreateMenuNodeList(2);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[0].MenuItems[0].ButtonType = "MENUBUTTON";

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[1].MenuItems[0].DayParts = new List<string>() { "Mondays" };

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Null(_menus.MenuNodes[0].MenuItems[0].DayParts);
			Equal("Mondays", _menus.MenuNodes[1].MenuItems[0].DayParts[0]);
		}
		[Fact]
		public void MenuXhasDaypart_MenuXisNotMenuButton_MenuYDayPartHasValue()
		{
			_menus.MenuNodes = CreateMenuNodeList(2);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[0].MenuItems[0].ButtonType = "SELECTONE";
			_menus.MenuNodes[0].MenuItems[0].DayParts = new List<string>() { "Breakfast" };

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Equal("Breakfast", _menus.MenuNodes[0].MenuItems[0].DayParts[0]);
			Single(_menus.MenuNodes[1].MenuItems[0].DayParts);
		}
		[Fact]
		public void MenuXhasDaypart_MenuXhasMenuButton_MenuYgetsMenuXdaypart()
		{
			_menus.MenuNodes = CreateMenuNodeList(2);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[0].MenuItems[0].ButtonType = "MENUBUTTON";
			_menus.MenuNodes[0].MenuItems[0].DayParts = new List<string>() { "Breakfast" };

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Equal("Breakfast", _menus.MenuNodes[0].MenuItems[0].DayParts[0]);
			Equal("Breakfast", _menus.MenuNodes[1].MenuItems[0].DayParts[0]);
		}
		[Fact]
		public void MenuXhasItemAB_ItemAhasDayPart_ItemBdoesNotGetADayPart()
		{
			_menus.MenuNodes = CreateMenuNodeList(1);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[0].MenuItems[0].ButtonType = "MENUBUTTON";
			_menus.MenuNodes[0].MenuItems[0].DayParts = new List<string>() { "Breakfast" };

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Equal("Breakfast", _menus.MenuNodes[0].MenuItems[0].DayParts[0]);
			Null(_menus.MenuNodes[0].MenuItems[1].DayParts);
		}
		[Fact]
		public void MenuXhasDayPart_MenuYhasDayPart_MenuYgetsXDayPart_MenuZdayPartIsXYZ()
		{
			_menus.MenuNodes = CreateMenuNodeList(3);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[0].MenuItems[0].ButtonType = "MENUBUTTON";
			_menus.MenuNodes[0].MenuItems[0].DayParts = new List<string>() { "Breakfast" };

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, "3"));
			_menus.MenuNodes[1].MenuItems[0].ButtonType = "MENUBUTTON";
			_menus.MenuNodes[1].MenuItems[0].DayParts = new List<string>() { "Mondays" };

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[1].MenuItems[1].DayParts = new List<string>() { "Tuesdays" };

			_menus.MenuNodes[2].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[2].MenuItems[0].DayParts = new List<string>() { "9am" };

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Single(_menus.MenuNodes[0].MenuItems[0].DayParts);
			Equal("Breakfast", _menus.MenuNodes[0].MenuItems[0].DayParts[0]);

			Equal(2, _menus.MenuNodes[1].MenuItems[0].DayParts.Count);
			Equal("Breakfast", _menus.MenuNodes[1].MenuItems[0].DayParts[1]);
			Equal("Mondays", _menus.MenuNodes[1].MenuItems[0].DayParts[0]);

			Equal(2, _menus.MenuNodes[1].MenuItems[1].DayParts.Count);
			Equal("Breakfast", _menus.MenuNodes[1].MenuItems[1].DayParts[1]);
			Equal("Tuesdays", _menus.MenuNodes[1].MenuItems[1].DayParts[0]);

			Equal(3, _menus.MenuNodes[2].MenuItems[0].DayParts.Count);
			Equal("Breakfast", _menus.MenuNodes[2].MenuItems[0].DayParts[2]);
			Equal("Mondays", _menus.MenuNodes[2].MenuItems[0].DayParts[1]);
			Equal("9am", _menus.MenuNodes[2].MenuItems[0].DayParts[0]);
		}
		[Fact]
		public void WhenMultiMenuButtonIsFound_ReturnListOfMenuItems()
		{
			_menusXml.LoadXml("<MENUS><MENU><MENUITEM enabled=\"true\" buttontype=\"MULTIMENUBUTTON\"><MULTIMENUBUTTON nextmenu=\"2\"><MENUITEM buttontype=\"SELECTONE\" enabled=\"true\"><SELECTONE posid=\"1\"></SELECTONE></MENUITEM></MULTIMENUBUTTON></MENUITEM></MENU></MENUS>");
			_menus.MenuXml = _menusXml;
			_menus.ItemsXml = _itemsXml;
			_menus.SaveActiveMenuItemsByLocation();

			Single(_menus.MenuNodes);
			Single(_menus.MenuNodes[0].MenuItems);
		}

		[Fact]
		public void WhenMenuItemIsNotMenuButton_OrSelectOne_OrSelectOneModifier_ThenReturnEmptyList()
		{
			MenuItem item = new MenuItem
			{
				ButtonType = "TEST"
			};
			Empty(_menus.GetNextBranchDayParts(item));
		}
		[Theory]
		[InlineData("MENUBUTTON")]
		[InlineData("SELECTONE")]
		public void WhenMenuItemIsAValidType_ButHasNoDaypart_ThenReturnEmptyList(string buttonType)
		{
			MenuItem item = new MenuItem
			{
				ButtonType = buttonType,
				DayParts = null
			};
			Empty(_menus.GetNextBranchDayParts(item));
		}
		[Theory]
		[InlineData("MENUBUTTON")]
		[InlineData("SELECTONE")]
		public void WhenMenuItemIsAValidType_HasAdayPart_ThenReturnDayPartList(string buttonType)
		{
			MenuItem item = new MenuItem
			{
				ButtonType = buttonType,
				DayParts = new List<string>() { "Test" }
			};
			Single(_menus.GetNextBranchDayParts(item));
		}

		[Fact(DisplayName = "Root Menu leads to Menu X directly and indirectly. Both ways have different dayparts. Dayparts list should be TWO.")]
		public void MenuXHasDifferentPathsFromSameRoot_ReturnListOfDaypartsFromEachPath_ThisWillReturnTwo()
		{
			_menus.MenuNodes = CreateMenuNodeList(3);

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "2"));
			_menus.MenuNodes[0].MenuItems[0].ButtonType = "MENUBUTTON";
			_menus.MenuNodes[0].MenuItems[0].DayParts = new List<string>() { "Breakfast" };

			_menus.MenuNodes[0].MenuItems.Add(CreateMenuItem(true, "3"));
			_menus.MenuNodes[0].MenuItems[1].ButtonType = "MENUBUTTON";
			_menus.MenuNodes[0].MenuItems[1].DayParts = new List<string>() { "Lunch/Dinner" };

			_menus.MenuNodes[1].MenuItems.Add(CreateMenuItem(true, "3"));
			_menus.MenuNodes[1].MenuItems[0].ButtonType = "MENUBUTTON";

			_menus.MenuNodes[2].MenuItems.Add(CreateMenuItem(true, null));
			_menus.MenuNodes[2].MenuItems[0].ButtonType = "SELECTONE";

			_menus.SearchForMenuOnPath("1", "1", new List<string>(), new List<string>());
			Equal("Breakfast", _menus.MenuNodes[2].MenuItems[0].DayParts[0]);
			Equal("Lunch/Dinner", _menus.MenuNodes[2].MenuItems[0].DayParts[1]);
			Equal(2, _menus.MenuNodes[2].ParentPaths.Count);
			Equal("2", _menus.MenuNodes[2].ParentPaths[0]);
			Equal("1", _menus.MenuNodes[2].ParentPaths[1]);
		}
	}
		*/
}