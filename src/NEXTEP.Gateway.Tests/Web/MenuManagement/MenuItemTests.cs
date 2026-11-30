using Moq;
using NEXTEP.Gateway.Web.MenuManagement;
using NEXTEP.Gateway.Web.PublishedMenuItems;
using System;
using System.Collections.Generic;
using System.Data;
using System.Xml;
using Xunit;
using static Xunit.Assert;

namespace Gateway.Web.Tests
{
	public class MenuItemTests
	{
		private MenuItem _menuItem;

		private XmlElement SetupXmlElement(string xml)
		{
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(xml);
			return doc.DocumentElement;
		}
		private DataTable SetupDataTable()
		{
			DataTable dt = new DataTable();
			dt.Columns.Add("Enabled", Type.GetType("System.String"));
			dt.Columns.Add("POSID", Type.GetType("System.String"));
			dt.Columns.Add("ButtonText", Type.GetType("System.String"));
			dt.Columns.Add("Price", Type.GetType("System.String"));
			return dt;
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
		private MenuItem SetupMenuItemFromXml(string xml)
		{
			XmlElement menuItemXml = SetupXmlElement(xml);
			XmlElement itemXml = SetupXmlElement("<ITEMS><ITEM enabled=\"TRUE\" posid=\"1\" identifier=\"1\"><DETAIL daypart=\"Always\" itemtype=\"Item\"/></ITEM></ITEMS>");
			return new MenuItem(menuItemXml, itemXml);
		}
		private MenuItem SetupMenuItemFromXml(string xml, string itemXml)
		{
			XmlElement menuItemXml = SetupXmlElement(xml);
			XmlElement itemsXml = SetupXmlElement(itemXml);
			return new MenuItem(menuItemXml, itemsXml);
		}
		private MenuItem SetupMenuItemFromXml(IMenuGenieFacade genie, string xml)
		{
			XmlElement menuItemXml = SetupXmlElement(xml);
			XmlElement itemXml = SetupXmlElement("<ITEMS><ITEM enabled=\"TRUE\" posid=\"1\" identifier=\"1\"><DETAIL daypart=\"Always\" itemtype=\"Item\"/></ITEM></ITEMS>");
			return new MenuItem(menuItemXml, itemXml, genie);
		}
		private Mock<IMenuGenieFacade> SetupMenuGenieMock(int cnt)
		{
			Mock<IMenuGenieFacade> genieMock = new Mock<IMenuGenieFacade>();
			genieMock.Setup(x => x.RunMenuGenie(It.IsAny<XmlNodeList>(), It.IsAny<string>(), It.IsAny<string>())).Returns(AddButtonRowsToNewTable(cnt));
			return genieMock;
		}

		[Fact]
		public void WhenMenuItemIsEmpty_ReturnFalseBlankOrEmptyStrings()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM></MENUITEM>");
			False(_menuItem.IsEnabled);
			False(_menuItem.HasFilter);
			Null(_menuItem.ButtonType);
			Null(_menuItem.ButtonXml);
			Equal(string.Empty, _menuItem.ItemClassID);
			Null(_menuItem.PosId);
			Null(_menuItem.PosIds);
		}

		[Theory]
		[InlineData("<MENUITEM></MENUITEM>")]
		[InlineData("<MENUITEM enabled=\"false\"></MENUITEM>")]
		public void WhenItemHasInvalidEnabledXml_ThenEnabledWillBeFalse(string input)
		{
			_menuItem = SetupMenuItemFromXml(input);
			False(_menuItem.IsEnabled);
		}
		[Fact]
		public void ItemXmlIsEnabled_IsEnabledIsTrue()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE posid=\"1\"></SELECTONE></MENUITEM>");
			True(_menuItem.IsEnabled);
		}

		[Fact]
		public void ItemHasNoButtonType_ButtonTypeAndButtonXmlWillBeEmpty()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM></MENUITEM>");
			Null(_menuItem.ButtonType);
			Null(_menuItem.ButtonXml);
		}
		[Fact]
		public void ItemContainsButtonXml_WillAlsoHaveAButtonType()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM buttontype=\"TESTTYPE\"><TESTTYPE></TESTTYPE></MENUITEM>");
			Equal("TESTTYPE", _menuItem.ButtonType);
			NotNull(_menuItem.ButtonXml);
		}
		[Fact]
		public void ButtonTypeDoesNotMatchXml_ReturnNull()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM buttontype=\"TESTTYPE\"><SELECTONE></SELECTONE></MENUITEM>");
			Equal("TESTTYPE", _menuItem.ButtonType);
			Null(_menuItem.ButtonXml);
		}

		[Theory]
		[InlineData("<MENUITEM buttontype=\"TESTTYPE\"><TESTTYPE></TESTTYPE></MENUITEM>")]
		[InlineData("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"false\" itemclassid=\"123\"></SELECTONE></MENUITEM>")]
		[InlineData("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE itemclassid=\"123\"></SELECTONE></MENUITEM>")]
		public void WhenThereIsInvalidFilterXmlOrItIsFalse_FilterWillBeFalse(string input)
		{
			_menuItem = SetupMenuItemFromXml(input);
			False(_menuItem.HasFilter);
		}

		[Theory]
		[InlineData("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"false\" itemclassid=\"123\"></SELECTONE></MENUITEM>")]
		[InlineData("<MENUITEM enabled=\"true\" buttontype=\"TESTTYPE\"><TESTTYPE filter=\"false\" itemclassid=\"123\"></TESTTYPE></MENUITEM>")]
		[InlineData("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"></MENUITEM>")]
		public void WhenButtonOrFilterIsInvalid_PosIdWillBeNull(string input)
		{
			_menuItem = SetupMenuItemFromXml(input);
			Null(_menuItem.PosId);
			Null(_menuItem.PosIds);
		}

		[Fact]
		public void ButtonHasPosId_PosIdWillNotBeNull()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"false\" posid=\"1\"></SELECTONE></MENUITEM>");
			Equal("1", _menuItem.PosId);
			Null(_menuItem.PosIds);
		}

		[Fact]
		public void ButtonHasFilterButNoClassId_ReturnEmptyList()
		{
			Mock<IMenuGenieFacade> genieMock = SetupMenuGenieMock(0);
			_menuItem = SetupMenuItemFromXml(genieMock.Object, "<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"true\"></SELECTONE></MENUITEM>");
			Empty(_menuItem.GetMenuGeniePosIds());
		}

		[Fact]
		public void ButtonIsValid_ReturnGeniePosIds()
		{
			Mock<IMenuGenieFacade> genieMock = SetupMenuGenieMock(1);
			_menuItem = SetupMenuItemFromXml(genieMock.Object, "<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"true\" itemclassid=\"123\"></SELECTONE></MENUITEM>");
			Single(_menuItem.GetMenuGeniePosIds());
		}

		[Fact]
		public void MenuItemIsMenuGenie_ReturnPosIds()
		{
			Mock<IMenuGenieFacade> genieMock = SetupMenuGenieMock(1);
			_menuItem = SetupMenuItemFromXml(genieMock.Object, "<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"true\" itemclassid=\"123\"></SELECTONE></MENUITEM>");
			Null(_menuItem.PosId);
			Single(_menuItem.PosIds);
		}

		[Fact]
		public void MenuItemDoesNotHaveNextMenuId_ReturnNullAsValue()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"false\" posid=\"1\"></SELECTONE></MENUITEM>");
			Null(_menuItem.NextMenuId);
		}

		[Fact]
		public void MenuItemHasNextMenuId_ReturnId()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"false\" posid=\"1\" nextmenu=\"2\"></SELECTONE></MENUITEM>");
			Equal("2", _menuItem.NextMenuId);
		}

		[Fact]
		public void MenuItemHasBlankDevices_ReturnEmptyList()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"false\" posid=\"1\" nextmenu=\"2\"><VISIBILITY devicenamefilter=\"\"></VISIBILITY></SELECTONE></MENUITEM>");
			Empty(_menuItem.Devices);
		}

		[Fact]
		public void MenuItemHasNoButtonXml_ReturnEmptyList()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"></MENUITEM>");
			Empty(_menuItem.Devices);
		}

		[Fact]
		public void MenuItemHasADevice_ReturnListWithDevice()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"false\" posid=\"1\"><VISIBILITY devicenamefilter=\"KIOSK1\"></VISIBILITY></SELECTONE></MENUITEM>");
			Single(_menuItem.Devices);
		}
		[Fact]
		public void MenuItemHasXDevices_ReturnListSizeOfX()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"false\" posid=\"1\"><VISIBILITY devicenamefilter=\"KIOSK1, KIOSK2, KIOSK3\"></VISIBILITY></SELECTONE></MENUITEM>");
			Equal(3, _menuItem.Devices.Count);
		}

		[Fact]
		public void MenuItemHasNoEnabledAttribute_ReturnFalse()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM></MENUITEM>");
			False(_menuItem.IsEnabled);
		}
		[Fact]
		public void MenuItemIsDisabled_ReturnFalse()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM enabled=\"false\"></MENUITEM>");
			False(_menuItem.IsEnabled);
		}
		[Fact]
		public void MenuItemIsEnabled_ReturnTrue()
		{
			_menuItem = SetupMenuItemFromXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE posid=\"1\"></SELECTONE></MENUITEM>");
			True(_menuItem.IsEnabled);
		}
		[Fact]
		public void MenuItemIsEnabled_WeHaveAPosId_PosIdIsNotInItemXml_ReturnFalse()
		{
			string menuItemXml = "<MENUITEM enabled=\"true\"><SELECTONE posid=\"1\" filter=\"false\"></SELECTONE></MENUITEM>";
			string itemsXml = "<ITEMS><ITEM posid=\"2\" enabled=\"\"></ITEM></ITEMS>";
			_menuItem = SetupMenuItemFromXml(menuItemXml, itemsXml);
			False(_menuItem.IsEnabled);
		}
		[Fact]
		public void MenuItemIsEnabled_ButtonTypeIsMenuButton_ReturnTrue()
		{
			string menuItemXml = "<MENUITEM enabled=\"true\" buttontype=\"MENUBUTTON\"><MENUBUTTON></MENUBUTTON></MENUITEM>";
			string itemsXml = "<ITEMS><ITEM posid=\"2\" enabled=\"\"></ITEM></ITEMS>";
			_menuItem = SetupMenuItemFromXml(menuItemXml, itemsXml);
			True(_menuItem.IsEnabled);
		}
		[Fact]
		public void MenuItemIsEnabled_WeHaveAPosId_PosIdIsInItemsXmlAndEnabled_ReturnTrue()
		{
			string menuItemXml = "<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE posid=\"1\" filter=\"false\"></SELECTONE></MENUITEM>";
			string itemsXml = "<ITEMS><ITEM posid=\"1\" enabled=\"TRUE\"><DETAIL daypart=\"Always\" itemtype=\"Item\" /></ITEM></ITEMS>";
			_menuItem = SetupMenuItemFromXml(menuItemXml, itemsXml);
			True(_menuItem.IsEnabled);
		}

		[Fact]
		public void MenuItemHasPosIds_NoneAreInItemsXml_ReturnsFalse()
		{
			XmlDocument itemsDoc = new XmlDocument();
			XmlDocument menuItemsDoc = new XmlDocument();
			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"0\" enabled=\"TRUE\"></ITEM></ITEMS>");
			menuItemsDoc.LoadXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"true\" itemclassid=\"123\"></SELECTONE></MENUITEM>");

			MenuItem menuItem = new MenuItem
			{
				PosIds = new List<string>() { "1", "2" },
				PosId = null
			};

			False(menuItem.ItemIsEnabled(menuItemsDoc.DocumentElement, itemsDoc.DocumentElement));
		}
		[Fact]
		public void MenuItemHasPosIds_OneIsInItemsXml_ReturnTrue()
		{
			XmlDocument itemsDoc = new XmlDocument();
			XmlDocument menuItemsDoc = new XmlDocument();
			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"1\" enabled=\"TRUE\"><DETAIL itemtype=\"Item\"/></ITEM></ITEMS>");
			menuItemsDoc.LoadXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"true\" itemclassid=\"123\"></SELECTONE></MENUITEM>");

			MenuItem menuItem = new MenuItem
			{
				PosIds = new List<string>() { "1", "2" },
				PosId = null
			};

			True(menuItem.ItemIsEnabled(menuItemsDoc.DocumentElement, itemsDoc.DocumentElement));
			Single(menuItem.PosIds);
		}
		[Fact]
		public void MenuItemHasPosIds_BothAreInItemXml_ReturnListOfOne()
		{
			XmlDocument itemsDoc = new XmlDocument();
			XmlDocument menuItemsDoc = new XmlDocument();
			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"1\" enabled=\"TRUE\"><DETAIL itemtype=\"Item\"/></ITEM><ITEM posid=\"2\" enabled=\"FALSE\"><DETAIL itemtype=\"Item\"/></ITEM></ITEMS>");
			menuItemsDoc.LoadXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"true\" itemclassid=\"123\"></SELECTONE></MENUITEM>");

			MenuItem menuItem = new MenuItem
			{
				PosIds = new List<string>() { "1", "2" },
				PosId = null
			};

			True(menuItem.ItemIsEnabled(menuItemsDoc.DocumentElement, itemsDoc.DocumentElement));
			Single(menuItem.PosIds);
		}

		[Fact(DisplayName = "Menu Item Is a Modifier. IsEnabled is FALSE")]
		public void MenuItemIsAModifier_IsEnabledWillBeFalse()
		{
			XmlDocument itemsDoc = new XmlDocument();
			XmlDocument menuItemsDoc = new XmlDocument();
			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"1\" enabled=\"TRUE\"><DETAIL itemtype=\"Modifier\"/></ITEM></ITEMS>");
			menuItemsDoc.LoadXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"false\" itemclassid=\"\"></SELECTONE></MENUITEM>");

			MenuItem menuItem = new MenuItem
			{
				PosId = "1"
			};

			False(menuItem.ItemIsEnabled(menuItemsDoc.DocumentElement, itemsDoc.DocumentElement));
		}
		[Fact(DisplayName = "Menu Item Is a Item. IsEnabled is TRUE")]
		public void MenuItemIsAItem_IsEnabledWillBeTrue()
		{
			XmlDocument itemsDoc = new XmlDocument();
			XmlDocument menuItemsDoc = new XmlDocument();
			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"1\" enabled=\"TRUE\"><DETAIL itemtype=\"Item\"/></ITEM></ITEMS>");
			menuItemsDoc.LoadXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE filter=\"false\" itemclassid=\"\"></SELECTONE></MENUITEM>");

			MenuItem menuItem = new MenuItem
			{
				PosId = "1"
			};

			True(menuItem.ItemIsEnabled(menuItemsDoc.DocumentElement, itemsDoc.DocumentElement));
		}
		[Theory(DisplayName = "Item type is not \"Item\". Returns FALSE")]
		[InlineData("")]
		[InlineData("Modifier")]
		[InlineData("Something Else")]
		public void ItemTypeIsNotItem_ReturnFalse(string itemType)
		{
			MenuItem menuItem = new MenuItem();
			XmlDocument itemsDoc = new XmlDocument();
			itemsDoc.LoadXml($"<ITEMS><ITEM posid=\"1\" enabled=\"TRUE\"><DETAIL itemtype=\"{itemType}\"/></ITEM></ITEMS>");

			False(menuItem.ItemTypeIsItem(itemsDoc.DocumentElement));
		}
		[Fact(DisplayName = "Item type is \"Item\". Returns TRUE")]
		public void ItemTypeIsItem_ReturnTrue()
		{
			MenuItem menuItem = new MenuItem();
			XmlDocument itemsDoc = new XmlDocument();
			itemsDoc.LoadXml($"<ITEM posid=\"1\" enabled=\"TRUE\"><DETAIL itemtype=\"Item\"/></ITEM>");

			True(menuItem.ItemTypeIsItem(itemsDoc.DocumentElement));
		}

		[Fact]
		public void MenuButtonHasNoDayPart_ItemHasNoDaypart_ReturnNull()
		{
			XmlDocument itemsDoc = new XmlDocument();
			XmlDocument menuItemsDoc = new XmlDocument();
			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"1\" enabled=\"TRUE\"></ITEM><ITEM posid=\"2\" enabled=\"TRUE\"></ITEM></ITEMS>");
			menuItemsDoc.LoadXml("<MENUITEM enabled=\"true\" buttontype=\"MENUBUTTON\"><MENUBUTTON posid=\"1\" filter=\"false\"></MENUBUTTON></MENUITEM>");

			MenuItem menuItem = new MenuItem(menuItemsDoc.DocumentElement, itemsDoc.DocumentElement, null);

			Null(menuItem.DayParts);
		}
		[Fact]
		public void MenuButtonHasDayPart_ItemHasNoDayPart_ReturnMenuButtonDayPartInList()
		{
			XmlDocument itemsDoc = new XmlDocument();
			XmlDocument menuItemsDoc = new XmlDocument();
			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"1\" enabled=\"TRUE\"></ITEM><ITEM posid=\"2\" enabled=\"TRUE\"></ITEM></ITEMS>");
			menuItemsDoc.LoadXml("<MENUITEM enabled=\"true\" buttontype=\"MENUBUTTON\"><MENUBUTTON posid=\"1\" daypart=\"breakfast\" filter=\"false\"></MENUBUTTON></MENUITEM>");

			MenuItem menuItem = new MenuItem(menuItemsDoc.DocumentElement, itemsDoc.DocumentElement, null);

			Single(menuItem.DayParts);
			Equal("breakfast", menuItem.DayParts[0]);
		}
		[Fact]
		public void MenuButtonHasDayPart_ItemHasDayPart_ReturnListOfTwo()
		{
			XmlDocument itemsDoc = new XmlDocument();
			XmlDocument menuItemsDoc = new XmlDocument();
			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"2\" enabled=\"TRUE\"></ITEM><ITEM posid=\"1\" enabled=\"TRUE\"><DETAIL daypart=\"Mondays\" itemtype=\"Item\"/></ITEM></ITEMS>");
			menuItemsDoc.LoadXml("<MENUITEM enabled=\"true\" buttontype=\"MENUBUTTON\"><MENUBUTTON posid=\"1\" daypart=\"breakfast\" filter=\"false\"></MENUBUTTON></MENUITEM>");

			MenuItem menuItem = new MenuItem(menuItemsDoc.DocumentElement, itemsDoc.DocumentElement, null);

			Equal(2, menuItem.DayParts.Count);
			Equal("breakfast", menuItem.DayParts[0]);
			Equal("Mondays", menuItem.DayParts[1]);
		}
		[Fact]
		public void MenuButtonHasAlwaysDayPart_ReturnNull()
		{
			XmlDocument itemsDoc = new XmlDocument();
			XmlDocument menuItemsDoc = new XmlDocument();
			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"1\" enabled=\"TRUE\"></ITEM><ITEM posid=\"2\" enabled=\"TRUE\"></ITEM></ITEMS>");
			menuItemsDoc.LoadXml("<MENUITEM enabled=\"true\" buttontype=\"MENUBUTTON\"><MENUBUTTON posid=\"1\" daypart=\"Always\" filter=\"false\"></MENUBUTTON></MENUITEM>");

			MenuItem menuItem = new MenuItem(menuItemsDoc.DocumentElement, itemsDoc.DocumentElement, null);

			Null(menuItem.DayParts);
		}
		[Fact]
		public void ItemHasAlwaysDayPart_ReturnNull()
		{
			XmlDocument itemsDoc = new XmlDocument();
			XmlDocument menuItemsDoc = new XmlDocument();
			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"1\" enabled=\"TRUE\"><DETAIL daypart=\"Always\" itemtype=\"Item\"/></ITEM><ITEM posid=\"2\" enabled=\"TRUE\"></ITEM></ITEMS>");
			menuItemsDoc.LoadXml("<MENUITEM enabled=\"true\" buttontype=\"SELECTONE\"><SELECTONE posid=\"1\" filter=\"false\"></SELECTONE></MENUITEM>");

			MenuItem menuItem = new MenuItem(menuItemsDoc.DocumentElement, itemsDoc.DocumentElement, null);

			Null(menuItem.DayParts);
		}

		[Fact(DisplayName = "PrevOrdersPublishedItems: Item has no posid. Menu has daypart of always. Return null.")]
		public void ItemXmlHasNoPosId_MenuXmlHasDaypartAlways_ReturnNull()
		{
			XmlDocument itemsDoc = new XmlDocument();
			XmlDocument menuItemsDoc = new XmlDocument();
			itemsDoc.LoadXml("<ITEMS><ITEM posid=\"\" enabled=\"TRUE\"><DETAIL daypart=\"Lunch\" itemtype=\"Item\"/></ITEM></ITEMS>");
			menuItemsDoc.LoadXml("<MENUITEM enabled=\"true\" daypart=\"Always\" buttontype=\"SELECTONE\"><SELECTONE posid=\"\" filter=\"true\"></SELECTONE></MENUITEM>");

			MenuItem menuitem = new MenuItem();
			menuitem.ButtonXml = menuitem.GetButtonXml(menuItemsDoc.DocumentElement);

			Null(menuitem.GetMenuItemDaypart(menuItemsDoc.DocumentElement, itemsDoc.DocumentElement));
		}
	}
}
