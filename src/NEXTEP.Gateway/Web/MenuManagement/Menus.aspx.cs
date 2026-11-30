using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using System.Web.Services;
using System.Web.Script.Services;
using System.Xml.Linq;
using System.Linq;
using System.IO;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;

namespace NEXTEP.Gateway.Web.MenuManagement
{
	public partial class Menus : BaseMenusPage
	{
		public System.Web.UI.WebControls.ObjectDataSource LanguageDataSource;
		public System.Web.UI.WebControls.ObjectDataSource VoiceoverDataSource;
		public System.Web.UI.WebControls.ObjectDataSource AdDataSource;
		public System.Web.UI.WebControls.ObjectDataSource TemplateDataSource;
		public System.Web.UI.WebControls.ObjectDataSource MenuItemsDataSource;
		public System.Web.UI.WebControls.ObjectDataSource ButtonTypesDataSource;
		public System.Web.UI.WebControls.ObjectDataSource DayPartsDataSource;
		public System.Web.UI.WebControls.ObjectDataSource ImageDataSource;
		public System.Web.UI.WebControls.ObjectDataSource OtherDataSource;

		private const string MENU_POSTBACK_URL = "~/web/MenuManagement/Menus.aspx?";
		private const string PROMOTED_ITEMS_OVER_LIMIT_MESSAGE = "Please note only first 10 enabled items can be promoted items.";
		private const int PROMOTED_ITEMS_LIMIT = 10;

		protected List<string> _itemList;

        private bool canEditItems = false;
        private bool canEditItemPrice = false;
        private bool canEnableDisableItem = false;
        private bool canEditMenuButtons = false;

        public override bool IsEOS
        {
            get
            {
                return false;
            }
        }

        protected override string SessionNameMenuNode
        {
            get { return "menuNode"; }
        }

        protected override RadGrid MenuItemsGrid
        {
            get { return grdMenuItems; }
        }

		private void RemoveMenu(string menuId)
		{
			try
			{
				//move menu down till it is at the bottom, then remove it
				for (Int32 i = Convert.ToInt32(menuId); i < grdMenus.MasterTableView.Items.Count; i++)
				{
					MoveMenuDown(i.ToString());
				}

				XmlDocument doc  = GetLoadedMenus();

				XmlElement root = doc.DocumentElement;
				XmlNode node = root.SelectSingleNode("/MENUS/MENU[@id='" + grdMenus.MasterTableView.Items.Count.ToString() + "']");
				node.ParentNode.RemoveChild(node);
                SaveMenustoSession(doc);
			}
			catch (Exception ex)
			{
				base.HandleError(ex);
				//do nothing
			}
		}

		private void LoadEditor()
		{
			try
			{
				mdMenuDetailsMain.LoadLanguageText("English");
				mdMenuDetailsMain.LoadUpSellItem();
				mdMenuDetailsMain.LoadMenuDetails();

				SetPrevNextStateForMenus();
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
				((Menus)Page).HandlePanel(null);
			}
		}

		public void SelectItemOrEmpty(DropDownList list, ListItem item, bool useEmptyImage = true)
		{
            if (list.Items.Count == 0 || list.Items[0].Value != string.Empty)
            {
                list.Items.Insert(0, string.Empty);
            }

            ListItem temp = item;
			if (temp != null)
			{
				list.SelectedIndex = list.Items.IndexOf(item);
            }
			else
			{
                bool isSet = false;

                if (useEmptyImage)
                {
                    //this is for backwards compat with flash UIs, 
                    //the UX uis don't need an "empty" image and a blank is fine with them. 
                    isSet = SetDropDownItem(list, "Empty.swf")
                        || SetDropDownItem(list, "empty.swf");
                }

                if (!isSet)
                {
                    list.SelectedIndex = 0;
                }
            }
		}

        private bool SetDropDownItem(DropDownList list, string itemValue)
        {
            ListItem temp = list.Items.FindByValue(itemValue);
            if (temp != null)
            {
                list.SelectedIndex = list.Items.IndexOf(temp);
                return true;
            }

            return false;
        }


		private Boolean TemplatePopulated(string id, XmlDocument menusXml)
		{
			try
			{
                XmlElement root = menusXml.DocumentElement;
				XmlNode node = root.SelectSingleNode("./MENU[@id='" + id + "']");
				if (node.Attributes["template"].Value == String.Empty)
					return false;
				else
					return true;
			}
			catch
			{
				return false;
			}
		}

        protected override void LoadMenuItems()
        {
            //get default button type
            string templateDefaultButtonType = GetTemplateDefaultButtonType();

            //get max buttons for template
            int templateMaxButtons = GetTemplateMaxButtons();

            //find out how many buttons we have by looping through each row
            XmlDocument doc = GetLoadedMenus(); // new XmlDocument();

            XmlElement root = doc.DocumentElement;
            XmlElement menuXml = (XmlElement)root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
            XmlNodeList menuItemList = menuXml.SelectNodes("./MENUITEM");
            if (Modules.GetDataBaseTypeByCompanyIdentifier(CurrentCompany.CompanyIdentifier) ==  Modules.DataBaseType.Deli)
            {
               itemSortAttribute.DisableSortByDropdown(); 
            }
            itemSortAttribute.SetCurrentSortbyAttribute(menuXml.GetAttribute("sortby"));

            //if template is scrollable then show AddMenuItem button
            if (GetTemplateScrollable() && canEditItems)
            {
                btnAddMenuItem.Visible = true;
            }
            else
            {
                btnAddMenuItem.Visible = false;
            }          

            LoadContinueMenu();

            if (GetTemplateAllowsDDMD())
            {
                //show the DDMD dropdown on the page
                DDMDMenuControls.Visible = true;
                ddlBackgroundDMD.Items.Clear();
                ddlBackgroundDMD.DataTextField = "Id";
                ddlBackgroundDMD.DataValueField = "Id";
                ddlBackgroundDMD.DataSource = Common.API.Collections.DDMDXml.GetDDMD(Session["LoadedDDMDXml"].ToString(), string.Empty);
                ddlBackgroundDMD.DataBind();
                ddlBackgroundDMD.Items.Insert(0, string.Empty);
                ddlBackgroundDMD.SelectedValue = string.Empty;

                if (menuXml.GetAttribute("ddmd").Length > 0)
                {
                    ListItem dmdItem = ddlBackgroundDMD.Items.FindByValue(menuXml.GetAttribute("ddmd"));
                    if (dmdItem != null)
                    {
                        ddlBackgroundDMD.SelectedValue = dmdItem.Value;
                    }
                }
            }
            else
            {
                DDMDMenuControls.Visible = false;
			}

			//if template has a quantity limit
			if (GetTemplateIncludeQuantity())
			{
				if (menuXml.Attributes["incquantity"] != null)
				{
					txtMinQuantity.Text = menuXml.Attributes["incquantity"].Value;
				}
				else
				{
					txtMinQuantity.Text = "";
				}

				if (menuXml.Attributes["maxquantity"] != null)
				{
					txtMaxQuantity.Text = menuXml.Attributes["maxquantity"].Value;
				}
				else
				{
					txtMaxQuantity.Text = "";
				}

				EditMinMaxControls.Visible = true;
			}
			else
			{
				EditMinMaxControls.Visible = false;
			}

			//if template is enabled for bundles
			if (GetTemplateShowBundleButton())
			{
				divMenuBundle.Visible = true;
				XmlElement bundleXML = (XmlElement)menuXml.SelectSingleNode("./BUNDLE");
				if (bundleXML == null)
				{
					// MenuBundle defaults
					bundleXML = doc.CreateElement("BUNDLE");
					bundleXML.SetAttribute("enabled", "true");
					bundleXML.SetAttribute("daypart", "Always");
					bundleXML.SetAttribute("image", string.Empty);
					bundleXML.SetAttribute("alcoholflag", "false");
					menuXml.AppendChild(bundleXML);
				}

				chkMenuBundle_Enabled.Checked = bundleXML.Attributes["enabled"] != null ? bundleXML.Attributes["enabled"].Value.ToLower() == "true" : true;
				ViewState["menuBundleLanguageId"] = "English";
				LoadMenuBundleLanguageText("English");
				LoadImages(ddlMenuBundle_Image, bundleXML.Attributes["image"].Value.ToLower().StartsWith("shared\\"));
				ListItem selectedImage = ddlMenuBundle_Image.Items.FindByValue(bundleXML.Attributes["image"].Value);
				SelectItemOrEmpty(ddlMenuBundle_Image, selectedImage, false);
				chkMenuBundle_Alcohol.Checked = bundleXML.Attributes["alcoholflag"] != null ? bundleXML.Attributes["alcoholflag"].Value.ToLower() == "true" : false;
                string daypart = bundleXML.Attributes["daypart"]?.Value;
                if (string.IsNullOrWhiteSpace(daypart))
                {
                    daypart = "Always";
                }
                ddlMenuBundle_DayPart.SelectedValue = daypart;

				LoadMenuBundleItems(bundleXML);
			}
            else
            {
                divMenuBundle.Visible = false;
                rgMenuBundle_Items.DataSource = null;
            }

            //determine the highest button number
            int maxButtonNumber = 0;

            foreach (XmlNode node1 in menuItemList)
            {
                int number = Convert.ToInt32(node1.Attributes["buttonnumber"].Value);
                if (number > maxButtonNumber)
                {
                    maxButtonNumber = number;
                }
            }

            //if the template has more buttons than the menu add the buttons as empty
            if (maxButtonNumber < templateMaxButtons)
            {
                for (int i = maxButtonNumber + 1; i <= templateMaxButtons; i++)
                {
                    XmlElement menuItem = doc.CreateElement("MENUITEM");
                    menuItem.SetAttribute("buttontype", templateDefaultButtonType);
                    menuItem.SetAttribute("buttonnumber", i.ToString());
                    menuItem.SetAttribute("enabled", string.Empty);
                    menuXml.AppendChild(menuItem);
                }
            }

            SaveMenustoSession(doc);

            this.SetPrevNextStateForMenuItems();
        }

		private int GetTemplateMaxButtons()
		{
			int maxButtons = 12;
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(Session["LoadedTemplatesXml"].ToString());
			XmlElement root = doc.DocumentElement;
			XmlNode node = root.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
			if (node != null)
			{
				if (node.Attributes["maxbuttons"] != null)
				{
					maxButtons = Convert.ToInt32(node.Attributes["maxbuttons"].Value);
				}
			}
			return maxButtons;
		}

		private bool GetTemplateScrollable()
		{
			bool scrollable = false;
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(Session["LoadedTemplatesXml"].ToString());
			XmlElement root = doc.DocumentElement;
			XmlNode node = root.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
			if (node != null)
			{
				if (node.Attributes["scrollable"] != null)
				{
					scrollable = Convert.ToBoolean(node.Attributes["scrollable"].Value);
				}
			}
			return scrollable;
		}

		private bool GetTemplateContinueMenu()
		{
			bool continueMenu = false;
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(Session["LoadedTemplatesXml"].ToString());
			XmlElement root = doc.DocumentElement;
			XmlNode node = root.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
			if (node != null)
			{
				if (node.Attributes["continuemenu"] != null)
				{
					continueMenu = Convert.ToBoolean(node.Attributes["continuemenu"].Value);
				}
			}
			return continueMenu;
		}

        private bool GetTemplateMenuDiscount()
        {
            bool menuDiscount = false;
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(Session["LoadedTemplatesXml"].ToString());
            XmlElement root = doc.DocumentElement;
            XmlNode node = root.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
            if (node != null)
            {
                if (node.Attributes["showdiscount"] != null)
                {
                    menuDiscount = Convert.ToBoolean(node.Attributes["showdiscount"].Value);
                }
            }
            return menuDiscount;
		}

		private bool GetTemplateIncludeQuantity()
		{
			bool includeQuantity = false;
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(Session["LoadedTemplatesXml"].ToString());
			XmlElement root = doc.DocumentElement;
			XmlNode node = root.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
			if (node != null)
			{
				if (node.Attributes["incquantity"] != null)
				{
					includeQuantity = Convert.ToBoolean(node.Attributes["incquantity"].Value);
				}
			}
			return includeQuantity;
		}

		private bool GetTemplateShowBundleButton()
		{
			bool showBundle = false;
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(Session["LoadedTemplatesXml"].ToString());
			XmlElement root = doc.DocumentElement;
			XmlNode node = root.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
			if (node != null)
			{
				if (node.Attributes["showbundlebutton"] != null)
				{
					showBundle = Convert.ToBoolean(node.Attributes["showbundlebutton"].Value);
				}
			}
			return showBundle;
		}

		private string GetTemplateDefaultButtonType()
		{
			string defaultButtonType = String.Empty;
			XmlDocument doc = new XmlDocument();
			string test = Session["LoadedTemplatesXml"].ToString();
			doc.LoadXml(Session["LoadedTemplatesXml"].ToString());
			XmlElement root = doc.DocumentElement;
			XmlNode node = root.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
			if (node != null)
			{
				if (node.Attributes["defaultbuttontype"] != null)
				{
					defaultButtonType = node.Attributes["defaultbuttontype"].Value;
				}
			}
			return defaultButtonType;
		}

        private bool GetTemplateAllowsDDMD()
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(Session["LoadedTemplatesXml"].ToString());
            XmlElement templateXml = (XmlElement)doc.DocumentElement.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
            return (templateXml != null && templateXml.GetAttribute("allowddmd").ToLower() == "true");
        }

		private void EditMenuItemEnabled(string buttonNumber)
		{
            XmlDocument doc = GetLoadedMenus();

			XmlElement root = doc.DocumentElement;
			XmlNode oParentNode = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
			XmlNode node = oParentNode.SelectSingleNode("./MENUITEM[@buttonnumber='" + buttonNumber + "']");
			if (node != null)
			{
				if (node.Attributes["enabled"].Value == "true")
				{
					node.Attributes["enabled"].Value = "false";
				}
				else
				{
					node.Attributes["enabled"].Value = "true";
				}
			}

            SaveMenustoSession(doc);
		}

        private void MoveMenuItemUp(string id)
		{
			XmlDocument doc = GetLoadedMenus();

            string id1 = id;
			string id2 = Convert.ToString(Convert.ToInt32(id) - 1);

			XmlElement root = doc.DocumentElement;
			XmlNode node = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
			XmlNode node1 = node.SelectSingleNode("./MENUITEM[@buttonnumber='" + id1 + "']");
			XmlNode node2 = node.SelectSingleNode("./MENUITEM[@buttonnumber='" + id2 + "']");
			node.InsertBefore(node1, node2);
			//switch attribute values
			node1.Attributes["buttonnumber"].Value = id2;
			if (node2 != null)
				node2.Attributes["buttonnumber"].Value = id1;

            SaveMenustoSession(doc);
		}

		private void MoveMenuItemDown(string id)
		{
			XmlDocument doc = GetLoadedMenus();

            string id1 = id;
			string id2 = Convert.ToString(Convert.ToInt32(id) + 1);

			XmlElement root = doc.DocumentElement;
			XmlNode node = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
			XmlNode node1 = node.SelectSingleNode("./MENUITEM[@buttonnumber='" + id1 + "']");
			XmlNode node2 = node.SelectSingleNode("./MENUITEM[@buttonnumber='" + id2 + "']");
			node.InsertAfter(node1, node2);
			//switch attribute values
			node1.Attributes["buttonnumber"].Value = id2;
			if (node2 != null)
				node2.Attributes["buttonnumber"].Value = id1;

            SaveMenustoSession(doc);
		}

		private void DeleteMenuItem(string buttonNumber, int count)
		{
			try
			{
				//move button down till it is at the bottom, then remove it
				for (Int32 i = Convert.ToInt32(buttonNumber); i < count; i++)
				{
					MoveMenuItemDown(i.ToString());
				}

				XmlDocument doc = GetLoadedMenus();

                XmlElement root = doc.DocumentElement;
				XmlNode oParentNode = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
				XmlNode node = oParentNode.SelectSingleNode("./MENUITEM[@buttonnumber='" + count.ToString() + "']");
				oParentNode.RemoveChild(node);
                SaveMenustoSession(doc);
			}
			catch (Exception ex)
			{
                base.HandleError(ex);
			}
		}

        //Delete all menu items from the respective menu
        private void DeleteAllMenuItems()
        {
            try
            {
                XmlDocument doc = GetLoadedMenus();

                XmlElement root = doc.DocumentElement;
                XmlNode oParentNode = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
                // Removes each menuitem in that menu one by one
                XmlNodeList menuItems = oParentNode.SelectNodes("./MENUITEM");
                for (int i = menuItems.Count - 1; i >= 0; i--)
                {
                    oParentNode.RemoveChild(menuItems[i]);
                }

                SaveMenustoSession(doc);
                pnlItemEditor.Update();
                grdMenuItems.Rebind();

            }
            catch (Exception ex)
            {
                base.HandleError(ex);
            }
        }


		private void AddMenuItem()
		{
			try
			{
				//add menu item to bottom of the list
				int buttonNumber = grdMenuItems.MasterTableView.Items.Count + 1;

				XmlDocument doc = GetLoadedMenus();

                XmlElement root = doc.DocumentElement;
				XmlNode oParentNode = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
				XmlElement oMenuItemElem = doc.CreateElement("MENUITEM");
				XmlAttribute oButtonNumberAttr = doc.CreateAttribute("buttonnumber");
				XmlAttribute oButtonTypeAttr = doc.CreateAttribute("buttontype");
				XmlAttribute oEnabledAttr = doc.CreateAttribute("enabled");
				oButtonNumberAttr.Value = buttonNumber.ToString();
				oButtonTypeAttr.Value = GetTemplateDefaultButtonType();
				oEnabledAttr.Value = "";
				oMenuItemElem.Attributes.Append(oButtonNumberAttr);
				oMenuItemElem.Attributes.Append(oButtonTypeAttr);
				oMenuItemElem.Attributes.Append(oEnabledAttr);
				oParentNode.AppendChild(oMenuItemElem);
                SaveMenustoSession(doc);
            }
			catch (Exception ex)
			{
                base.HandleError(ex);
			}
		}

		private void PopulateMenuItemNode()
		{
			XmlDocument doc = GetLoadedMenus();
            XmlElement root = doc.DocumentElement;
			XmlNode oParentNode = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
			XmlNode node = oParentNode.SelectSingleNode("./MENUITEM[@buttonnumber='" + ViewState["menuItemId"].ToString() + "']");
			Session["menuItemNode"] = node;
		}

		private void HandleButtonType()
		{
			pnlPopupMenuContainer.Visible = false;
			Session["newPopupMenuNode"] = null;
			Session["buttonType"] = null;
			SetPrevNextStateForButtonTypes();
			string buttonType = String.Empty;
			XmlElement node = (XmlElement)Session["menuItemNode"];
			if (node != null)
			{
				buttonType = node.Attributes["buttontype"].Value;
				lblButtonEditorTitle.Text = "Edit Button - " + buttonType;
				Session["buttonType"] = buttonType;

				switch (buttonType)
				{
					case "BLANK":
						//do nothing
						ShowButtonType(null);
						break;
					case "CHECKOUT":
						LoadCheckout(node);
						break;
					case "LESSMORE":
						//display LESS MORE button editor
						ShowButtonType(btLessMore);
                        btnLessMore.LoadButton(node);
						break;
					case "MENUBUTTON":
						//display MENU BUTTON button editor
						ShowButtonType(btMenuButton);
                        if (GetTemplateMenuDiscount())
                        {
                            LoadMenuDiscounts(ddlMenuDiscount);
                        }
                        LoadMenuButton(node);
						break;
                    case "MULTIMENUBUTTON":
                        //display MULTIMENU BUTTON button editor
                        ShowButtonType(btMultiMenuButton);
                        LoadMultiMenuButton(node);
                        break;
					case "MANYITEMS":
						//display MANYITEMS button editor
						ShowButtonType(btManyItemsMenuButton);
						LoadManyItemsMenuButton(node);
						break;
					case "SELECTMODIFIERPOPUP":
						//display SELECT MODIFIER POPUP button editor
						ShowButtonType(btSelectModifierPopup);
						LoadSelectModifierPopup(node);
						break;
					case "SELECTNLN":
						//display SELECTNLN button editor
						ShowButtonType(btSelectNLN);
						LoadSelectNLN(node);
						break;
					case "SELECTNND":
						//display SELECTNLN button editor
						ShowButtonType(btSelectNND);
						LoadSelectNND(node);
						break;
					case "SELECTOTHER":
						//display SELECTOTHER button editor
						ShowButtonType(btSelectOther);
						LoadSelectOther(node);
						break;

					case "SELECTMANYITEM":
					case "SELECTMANYMODIFIER":
						//display SELECTMANYITEM button editor
						ShowButtonType(btSelectMany);
                        btnSelectMany.LoadButton(node);
						break;
					case "SELECTONE":
					case "SELECTONEMODIFIER":
					case "SELECTONEQUANTITY":
						//display SELECT ONE button editor
						ShowButtonType(btSelectOne);
						LoadSelectOne(node);
						break;
					case "SELECTNE":
						//display SELECT ONE button editor
						ShowButtonType(pnlSelectNE);
                        btnSelectNE.LoadButton(node);
						break;
					default:
						//display SELECT ONE button editor
						ShowButtonType(null);
						break;
				}
			}
		}

		private void ShowButtonType(Panel panelName)
		{
			btCheckOut.Visible = false;
			btLessMore.Visible = false;
			btMenuButton.Visible = false;
            btMultiMenuButton.Visible = false;
			btManyItemsMenuButton.Visible = false;
			btSelectModifierPopup.Visible = false;
			btSelectNLN.Visible = false;
			btSelectNND.Visible = false;
			btSelectOther.Visible = false;
			btSelectMany.Visible = false;
			btSelectOne.Visible = false;
			pnlSelectNE.Visible = false;

			if (panelName != null)
			{
				panelName.Visible = true;
			}
		}

		private bool SaveButtonType(bool navOnSave)
		{
			lblButtonEditorError.Text = String.Empty;
			string buttonType = String.Empty;

			XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];

			if (menuItemXml != null)
			{
				buttonType = menuItemXml.Attributes["buttontype"].Value;
				switch (buttonType)
				{
					case "BLANK":
						//do nothing
						break;
					case "CHECKOUT":
						SaveCheckout(menuItemXml);
						break;
					case "LESSMORE":
                        btnLessMore.SaveButtonXml(menuItemXml);
						break;
					case "MENUBUTTON":
						SaveMenuButton(menuItemXml);
						break;
                    case "MULTIMENUBUTTON":
                        SaveMultiMenuButton(menuItemXml);
                        break;
					case "MANYITEMS":
						SaveManyItemsMenuButton(menuItemXml);
						break;
					case "SELECTMODIFIERPOPUP":
						SaveSelectModifierPopup(menuItemXml);
						break;
					case "SELECTNLN":
						SaveSelectNLN(menuItemXml);
						break;
					case "SELECTNND":
						SaveSelectNND(menuItemXml);
						break;
					case "SELECTOTHER":
						SaveSelectOther(menuItemXml);
						break;
					case "SELECTMANYITEM":
					case "SELECTMANYMODIFIER":
                        btnSelectMany.SaveButtonXml(menuItemXml);
						break;
					case "SELECTONE":
					case "SELECTONEMODIFIER":
					case "SELECTONEQUANTITY":
						SaveSelectOne(menuItemXml);
						break;
					case "SELECTNE":
                        btnSelectNE.SaveButtonXml(menuItemXml);
						break;
					default:
						//do nothing
						break;
				}

				if (navOnSave && lblButtonEditorError.Text.Trim().Length == 0)
				{
				   HandlePanel(pnlItemEditor);
				}
			}

			return (lblButtonEditorError.Text.Trim().Length == 0);
		}

		private void LoadCheckout(XmlElement menuItemXml)
		{
			//display SELECT CHECK OUT button editor
			ShowButtonType(btCheckOut);
            XmlElement buttonXml = (XmlElement)menuItemXml.SelectSingleNode("./CHECKOUT");
            if (buttonXml != null)
            {
                chkCheckOut_DineIn.Checked = buttonXml.GetAttribute("dineinflag") == "true";
                chkCheckOut_DineIn.Checked = buttonXml.GetAttribute("takeoutflag") == "true";
                chkCheckOut_DineIn.Checked = buttonXml.GetAttribute("cashflag") == "true";
                chkCheckOut_DineIn.Checked = buttonXml.GetAttribute("creditflag") == "true";
                chkCheckOut_DineIn.Checked = buttonXml.GetAttribute("debitflag") == "true";
                chkCheckOut_DineIn.Checked = buttonXml.GetAttribute("couponflag") == "true";
                chkCheckOut_DineIn.Checked = buttonXml.GetAttribute("loyaltyflag") == "true";
                chkCheckOut_DineIn.Checked = buttonXml.GetAttribute("roomchargeflag") == "true";
                chkCheckOut_DineIn.Checked = buttonXml.GetAttribute("counterflag") == "true";
            }
		}

		private void LoadImages(DropDownList ddl, bool shared)
		{
			ddl.Items.Clear();
			ddl.AppendDataBoundItems = true;

			if (shared)
			{
				ddl.Items.Add(new ListItem("View " + CurrentMenuValues.ThemeName + " Images...", "-1"));
                ddl.DataSource = Common.API.MediaManagement.GetSharedMedia(CompanyId, CurrentMenuValues.ThemeName, "Images", true);
			}
			else
			{
				ddl.Items.Add(new ListItem("View Shared Images...", "-1"));
                ddl.DataSource = Common.API.MediaManagement.GetMedia(CompanyId, CurrentMenuValues.ThemeName, "Images");
			}

			ddl.DataBind();
			if (ddl.Items.Count == 1)
			{
				ddl.Items.Add("empty.swf");
			}
		}

        private void LoadMenuDiscounts(DropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = true;

            ddl.Items.Add(new ListItem("None", ""));

            NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DiscountXML, CurrentLocation);
            XmlDocument configXml = config.Get();
            if (String.IsNullOrEmpty(configXml.OuterXml))
            {
                configXml.LoadXml("<DISCOUNTS />");
            }
            XmlNodeList discountsNodeList = configXml.SelectNodes("//DISCOUNT");
			
			foreach(XmlElement discountNode in discountsNodeList)
            {
                if (discountNode.GetAttribute("value") != "")
                {
                    ListItem discountOption = new ListItem(discountNode.GetAttribute("name"), discountNode.GetAttribute("ID"));
                    ddl.Items.Add(discountOption);
                }
            }
			
			ddl.DataBind();

            ddl.SelectedValue = "";
        }

        private void LoadMenuButton(XmlNode node)
		{

			//load button text
			ViewState["menuButtonLanguageId"] = "English";
			LoadMenuButtonLanguageText("English");
            if (GetTemplateMenuDiscount())
            {
                LoadMenuDiscountLanguageText("English");
            }

            bool showVisSettings = GetTemplateShowOriginVisibility();

			//if node doesn't exist create it
			XmlElement oMenuButtonNode = (XmlElement)node.SelectSingleNode("./MENUBUTTON");
			if (oMenuButtonNode == null)
			{
				XmlDocument doc = node.OwnerDocument;
				XmlElement oMenuButtonElem = doc.CreateElement("MENUBUTTON");
				XmlAttribute oImageAttr = doc.CreateAttribute("image");
                XmlAttribute oBackgroundImageAttr = doc.CreateAttribute("bgr");
                XmlAttribute oDayPartAttr = doc.CreateAttribute("daypart");
				XmlAttribute oNextMenuAttr = doc.CreateAttribute("nextmenu");
				XmlAttribute oShowPrice1Attr = doc.CreateAttribute("showprice1flag");
				XmlAttribute oShowPrice2Attr = doc.CreateAttribute("showprice2flag");
				XmlAttribute oShowPrice3Attr = doc.CreateAttribute("showprice3flag");
				oImageAttr.Value = string.Empty;
                oBackgroundImageAttr.Value = string.Empty;
                oDayPartAttr.Value = string.Empty;
				oNextMenuAttr.Value = string.Empty;
				oShowPrice1Attr.Value = "false";
				oShowPrice2Attr.Value = "false";
				oShowPrice3Attr.Value = "false";
				oMenuButtonElem.Attributes.Append(oImageAttr);
                oMenuButtonElem.Attributes.Append(oBackgroundImageAttr);
                oMenuButtonElem.Attributes.Append(oDayPartAttr);
				oMenuButtonElem.Attributes.Append(oNextMenuAttr);
				oMenuButtonElem.Attributes.Append(oShowPrice1Attr);
				oMenuButtonElem.Attributes.Append(oShowPrice2Attr);
				oMenuButtonElem.Attributes.Append(oShowPrice3Attr);
				node.AppendChild(oMenuButtonElem);
				oMenuButtonNode = (XmlElement)node.SelectSingleNode("./MENUBUTTON");

				if (showVisSettings)
				{
					XmlElement originVisXml = GetMenuButtonVisibilityXml(oMenuButtonElem);
					originVisXml.SetAttribute("kiosk", "true");
					originVisXml.SetAttribute("online", "true");
					originVisXml.SetAttribute("mobile", "true");
					oMenuButtonElem.AppendChild(originVisXml);
				}
			}

			//load image
			string imageName = XmlUtility.GetAttributeValue(oMenuButtonNode, "image");
			LoadImages(ddlMenuButton_Image, imageName.ToLower().StartsWith("shared\\"));
			if (!imageName.Contains("."))
			{
				imageName += "_l.swf";
			}
			ListItem image = ddlMenuButton_Image.Items.FindByValue(imageName);
			SelectItemOrEmpty(ddlMenuButton_Image, image);

			if (image != null)
			{
				SetPreviewImageName(ImagePopUpPreview1, image.Value);
			}
			else
			{
				SetPreviewImageName(ImagePopUpPreview1, string.Empty);
			}

            //load background image
            string backgroundImageName = XmlUtility.GetAttributeValue(oMenuButtonNode, "bgr");

            LoadImages(menuButton_bgImageDropDown, backgroundImageName.ToLower().StartsWith("shared\\"));
            menuButton_bgImageDropDown.Items.Insert(0, string.Empty); //first option is blank
            if (!backgroundImageName.Contains("."))
            {
                backgroundImageName += "_l.png";
            }
            ListItem backgroundImage = menuButton_bgImageDropDown.Items.FindByValue(backgroundImageName);
            SelectItemOrEmpty(menuButton_bgImageDropDown, backgroundImage, false);

            if (backgroundImage != null)
            {
                SetPreviewImageName(menuButton_bgImagePopUpPreview, backgroundImage.Value);
            }
            else
            {
                SetPreviewImageName(menuButton_bgImagePopUpPreview, "empty.swf");
            }

            //load show price 1
			chkMenuButton_ShowPrice1.Checked = (XmlUtility.GetAttributeValue(oMenuButtonNode, "showprice1flag") == "true");

			//load show price 2
			chkMenuButton_ShowPrice2.Checked = (XmlUtility.GetAttributeValue(oMenuButtonNode, "showprice2flag") == "true");

			//load show price 3
			chkMenuButton_ShowPrice3.Checked = (XmlUtility.GetAttributeValue(oMenuButtonNode, "showprice3flag") == "true");

			chkMenuButton_ShowDescription.Checked = (XmlUtility.GetAttributeValue(oMenuButtonNode, "showdescription") == "true");
			
			if (Modules.GetDataBaseTypeByCompanyIdentifier(CurrentCompany.CompanyIdentifier) != Modules.DataBaseType.Deli)
			{
				trMenuButton_Highlight.Visible = true;
				chkMenuButton_Highlight.Checked = (XmlUtility.GetAttributeValue(node, "highlight") == "true");
			}

			if (XmlUtility.GetAttributeValue(oMenuButtonNode, "discountid") != "")
            {
				ddlMenuDiscount.SelectedValue = XmlUtility.GetAttributeValue(oMenuButtonNode, "discountid");	
			}
			else
            {
                ddlMenuDiscount.SelectedValue = "";
            }

			//load employee number pin
			chkMenuDiscount_EmployeeNumber.Checked = (XmlUtility.GetAttributeValue(oMenuButtonNode, "employeepin") == "true");

			//load day part
			ddlMenuButton_DayPart.DataBind();
			ListItem DayPart = ddlMenuButton_DayPart.Items.FindByValue(XmlUtility.GetAttributeValue(oMenuButtonNode, "daypart"));
			if (DayPart != null)
			{
				ddlMenuButton_DayPart.SelectedValue = DayPart.Value;
			}

            //load next menu
            ddlMenuButton_NextMenu.SelectedMenuId = XmlUtility.GetAttributeValue(oMenuButtonNode, "nextmenu");

			//if the template has actions allowed then show them on this menu button.
			mbButtonActions.Show();

			if (showVisSettings)
			{
				trMenuButton_visibility.Visible = true;
				XmlElement visXml = GetMenuButtonVisibilityXml(oMenuButtonNode);
				chkmbVisibleKiosk.Checked = (visXml.GetAttribute("kiosk").ToLower() == "true");
				chkmbVisibleMobile.Checked = (visXml.GetAttribute("mobile").ToLower() == "true");
				chkmbVisibleOnline.Checked = (visXml.GetAttribute("online").ToLower() == "true");

				if (chkmbVisibleKiosk.Checked)
				{
					tdKioskDevices.Attributes.CssStyle[HtmlTextWriterStyle.Visibility] = "visable";
				}
				else
				{
					tdKioskDevices.Attributes.CssStyle[HtmlTextWriterStyle.Visibility] = "hidden";
				}

				chblKioskDevices.Items.Clear();

				string devices = visXml.GetAttribute("devicenamefilter");

				Common.API.Locations loc = Common.API.Locations.GetLocation(Session["LocationId"].ToString());

				XmlDocument kioskDoc;
				Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DeviceXml, CurrentLocation);
				kioskDoc = config.Get();
				if (kioskDoc.ChildNodes.Count == 0)
				{
					//try to pull from licensing if failed to get from config settings.
					string oldKioskXml = Preview.Utility.GetMediaFile(string.Empty, "kiosk.xml", true);
					if (oldKioskXml.Length > 0)
					{
						kioskDoc = new XmlDocument();
						kioskDoc.LoadXml(oldKioskXml);

					}
				}


				if (kioskDoc.ChildNodes.Count > 0)
				{
                    string postFix = "";
                    if (devices.Contains(","))
                    {
                        postFix = ",";
                    }

					XmlNodeList kioskList = kioskDoc.DocumentElement.SelectNodes("kiosk");
					for (int i = 0; i < kioskList.Count; i++)
					{
						XmlNode kioskItem = kioskList.Item(i);
                        if (kioskItem.Attributes["pctype"].Value.ToLower() == "local" || kioskItem.Attributes["pctype"].Value.ToLower() == "kiosk")
                        {
                            ListItem templi = new ListItem(kioskItem.Attributes["pcid"].Value);
                            templi.Selected = devices.Contains(kioskItem.Attributes["pcid"].Value + postFix);
                            chblKioskDevices.Items.Add(templi);
                        }

					}
				}

			}
			else
			{
				trMenuButton_visibility.Visible = false;
				chkmbVisibleKiosk.Checked = false;
				chkmbVisibleMobile.Checked = false;
				chkmbVisibleOnline.Checked = false;
				chblKioskDevices.Items.Clear();
			}
        }

        private void LoadMultiMenuButton(XmlNode node)
        {
            //ddlMultiMenuButton_Image.

            ViewState["menuButtonLanguageId"] = "English";
            LoadMultiMenuButtonLanguageText("English");

            bool showVisSettings = GetTemplateShowOriginVisibility();

            //if node doesn't exist create it
            XmlElement oMultiMenuButtonNode = (XmlElement)node.SelectSingleNode("./MULTIMENUBUTTON");
            if (oMultiMenuButtonNode == null)
            {
                XmlDocument doc = node.OwnerDocument;
                XmlElement oMultiMenuButtonElem = doc.CreateElement("MULTIMENUBUTTON");
                XmlAttribute oImageAttr = doc.CreateAttribute("image");
                XmlAttribute oDayPartAttr = doc.CreateAttribute("daypart");
                XmlAttribute oNextMenuAttr = doc.CreateAttribute("nextmenu");
                XmlAttribute oShowPrice1Attr = doc.CreateAttribute("showprice1flag");
                XmlAttribute oShowPrice2Attr = doc.CreateAttribute("showprice2flag");
                XmlAttribute oShowPrice3Attr = doc.CreateAttribute("showprice3flag");
                oImageAttr.Value = String.Empty;
                oDayPartAttr.Value = String.Empty;
                oNextMenuAttr.Value = String.Empty;
                oShowPrice1Attr.Value = "false";
                oShowPrice2Attr.Value = "false";
                oShowPrice3Attr.Value = "false";
                oMultiMenuButtonElem.Attributes.Append(oImageAttr);
                oMultiMenuButtonElem.Attributes.Append(oDayPartAttr);
                oMultiMenuButtonElem.Attributes.Append(oNextMenuAttr);
                oMultiMenuButtonElem.Attributes.Append(oShowPrice1Attr);
                oMultiMenuButtonElem.Attributes.Append(oShowPrice2Attr);
                oMultiMenuButtonElem.Attributes.Append(oShowPrice3Attr);
                node.AppendChild(oMultiMenuButtonElem);
                oMultiMenuButtonNode = (XmlElement)node.SelectSingleNode("./MULTIMENUBUTTON");

                if (showVisSettings)
                {
                    XmlElement originVisXml = GetMenuButtonVisibilityXml(oMultiMenuButtonElem);
                    originVisXml.SetAttribute("kiosk", "true");
                    originVisXml.SetAttribute("online", "true");
                    originVisXml.SetAttribute("mobile", "true");
                    oMultiMenuButtonElem.AppendChild(originVisXml);
                }
            }

            //load button text
            MultiMenuSelectOneGrid.DataSource = GetMultiMenuSelectOneChildren();
            MultiMenuSelectOneGrid.DataBind();

            //load image
            string imageName = XmlUtility.GetAttributeValue(oMultiMenuButtonNode, "image");
            LoadImages(ddlMultiMenuButton_Image, imageName.ToLower().StartsWith("shared\\"));
            if (!imageName.Contains("."))
            {
                imageName += "_l.swf";
		}
            ListItem image = ddlMultiMenuButton_Image.Items.FindByValue(imageName);
            SelectItemOrEmpty(ddlMultiMenuButton_Image, image);

            if (image != null)
            {
                SetPreviewImageName(ImagePopUpPreview4, image.Value);
            }
            else
            {
                SetPreviewImageName(ImagePopUpPreview4, string.Empty);
            }


            //load show price 1
            chkMultiMenuButton_ShowPrice1.Checked = (XmlUtility.GetAttributeValue(oMultiMenuButtonNode, "showprice1flag") == "true");

            //load show price 2
		    chkMultiMenuButton_ShowPrice2.Checked = (XmlUtility.GetAttributeValue(oMultiMenuButtonNode, "showprice2flag") == "true");

            //load show price 3
            chkMultiMenuButton_ShowPrice3.Checked = (XmlUtility.GetAttributeValue(oMultiMenuButtonNode, "showprice3flag") == "true");

            chkMultiMenuButton_ShowDescription.Checked = (XmlUtility.GetAttributeValue(oMultiMenuButtonNode, "showdescription") == "true");


            //load day part
            ddlMultiMenuButton_DayPart.DataBind();
            ListItem DayPart = ddlMultiMenuButton_DayPart.Items.FindByValue(XmlUtility.GetAttributeValue(oMultiMenuButtonNode, "daypart"));
            if (DayPart != null)
            {
                ddlMultiMenuButton_DayPart.SelectedValue = DayPart.Value;
            }

            //load next menu
            ddlMultiMenuButton_NextMenu.SelectedMenuId = XmlUtility.GetAttributeValue(oMultiMenuButtonNode, "nextmenu");

            //if the template has actions allowed then show them on this menu button.
            mmbButtonActions.Show();
            MultiMenuSelectOneGrid.Visible = true;

            if (showVisSettings)
            {
                trMultiMenuButton_visibility.Visible = true;
                XmlElement visXml = GetMenuButtonVisibilityXml(oMultiMenuButtonNode);
                chkmmbVisibleKiosk.Checked = (visXml.GetAttribute("kiosk").ToLower() == "true");
                chkmmbVisibleMobile.Checked = (visXml.GetAttribute("mobile").ToLower() == "true");
                chkmmbVisibleOnline.Checked = (visXml.GetAttribute("online").ToLower() == "true");

                if (chkmbVisibleKiosk.Checked)
                {
                    tdmmKioskDevices.Attributes.CssStyle[HtmlTextWriterStyle.Visibility] = "visable";
                }
                else
                {
                    tdmmKioskDevices.Attributes.CssStyle[HtmlTextWriterStyle.Visibility] = "hidden";
                }

                chblKioskDevices.Items.Clear();

                string devices = visXml.GetAttribute("devicenamefilter");

                Common.API.Locations loc = Common.API.Locations.GetLocation(Session["LocationId"].ToString());

                XmlDocument kioskDoc;
                Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DeviceXml, CurrentLocation);
                kioskDoc = config.Get();
                if (kioskDoc.ChildNodes.Count == 0)
                {
                    //try to pull from licensing if failed to get from config settings.
                    string oldKioskXml = Preview.Utility.GetMediaFile(string.Empty, "kiosk.xml", true);
                    if (oldKioskXml.Length > 0)
                    {
                        kioskDoc = new XmlDocument();
                        kioskDoc.LoadXml(oldKioskXml);

                    }
                }

                if (kioskDoc.ChildNodes.Count > 0)
                {
                    string postFix = "";
                    if (devices.Contains(","))
                    {
                        postFix = ",";
                    }

                    XmlNodeList kioskList = kioskDoc.DocumentElement.SelectNodes("kiosk");
                    for (int i = 0; i < kioskList.Count; i++)
                    {
                        XmlNode kioskItem = kioskList.Item(i);
                        if (kioskItem.Attributes["pctype"].Value.ToLower() == "local" || kioskItem.Attributes["pctype"].Value.ToLower() == "kiosk")
                        {
                            ListItem templi = new ListItem(kioskItem.Attributes["pcid"].Value);
                            templi.Selected = devices.Contains(kioskItem.Attributes["pcid"].Value + postFix);
                            chblKioskDevices2.Items.Add(templi);
                        }

                    }
                }
            }
            else
            {
                trMultiMenuButton_visibility.Visible = false;
                chkmmbVisibleKiosk.Checked = false;
                chkmmbVisibleMobile.Checked = false;
                chkmmbVisibleOnline.Checked = false;
                chblKioskDevices2.Items.Clear();
            }
        }

		private void LoadManyItemsMenuButton(XmlNode node)
		{
			//ddlManyItemsMenuButton_Image.

			ViewState["menuButtonLanguageId"] = "English";
			LoadManyItemsMenuButtonLanguageText("English");

			bool showVisSettings = GetTemplateShowOriginVisibility();

			//if node doesn't exist create it
			XmlElement oManyItemsMenuButtonNode = (XmlElement)node.SelectSingleNode("./MANYITEMS");
			if (oManyItemsMenuButtonNode == null)
			{
				XmlDocument doc = node.OwnerDocument;
				XmlElement oManyItemsMenuButtonElem = doc.CreateElement("MANYITEMS");

				XmlAttribute oButtonDescription = doc.CreateAttribute("buttondescription");
				XmlAttribute oImageAttr = doc.CreateAttribute("image");
				XmlAttribute oButtonId = doc.CreateAttribute("buttonid");
				XmlAttribute oDayPartAttr = doc.CreateAttribute("daypart");
				oButtonDescription.Value = String.Empty;
				oImageAttr.Value = String.Empty;
				oButtonId.Value = String.Empty;
				oDayPartAttr.Value = String.Empty;
				oManyItemsMenuButtonElem.Attributes.Append(oButtonDescription);
				oManyItemsMenuButtonElem.Attributes.Append(oImageAttr);
				oManyItemsMenuButtonElem.Attributes.Append(oButtonId);
				oManyItemsMenuButtonElem.Attributes.Append(oDayPartAttr);
				node.AppendChild(oManyItemsMenuButtonElem);
				oManyItemsMenuButtonNode = (XmlElement)node.SelectSingleNode("./MANYITEMS");

				if (showVisSettings)
				{
					XmlElement originVisXml = GetMenuButtonVisibilityXml(oManyItemsMenuButtonElem);
					originVisXml.SetAttribute("kiosk", "true");
					originVisXml.SetAttribute("online", "true");
					originVisXml.SetAttribute("mobile", "true");
					oManyItemsMenuButtonElem.AppendChild(originVisXml);
				}
			}

			//load button text
			ManyItemsMenuSelectOneGrid.DataSource = GetManyItemsMenuSelectOneChildren();
			ManyItemsMenuSelectOneGrid.DataBind();

			//load image
			string imageName = XmlUtility.GetAttributeValue(oManyItemsMenuButtonNode, "image");
			LoadImages(ddlManyItemsMenuButton_Image, imageName.ToLower().StartsWith("shared\\"));
			if (!imageName.Contains("."))
			{
				imageName += "_l.swf";
			}
			ListItem image = ddlManyItemsMenuButton_Image.Items.FindByValue(imageName);
			SelectItemOrEmpty(ddlManyItemsMenuButton_Image, image);

			if (image != null)
			{
				SetPreviewImageName(ImagePopUpPreview5, image.Value);
			}
			else
			{
				SetPreviewImageName(ImagePopUpPreview5, string.Empty);
			}

			//load day part
			ddlManyItemsMenuButton_DayPart.DataBind();
			ListItem DayPart = ddlManyItemsMenuButton_DayPart.Items.FindByValue(XmlUtility.GetAttributeValue(oManyItemsMenuButtonNode, "daypart"));
			if (DayPart != null)
			{
				ddlManyItemsMenuButton_DayPart.SelectedValue = DayPart.Value;
			}

			//if the template has actions allowed then show them on this menu button.
			mibButtonActions.Show();
			ManyItemsMenuSelectOneGrid.Visible = true;

			if (showVisSettings)
			{
				trManyItemsMenuButton_visibility.Visible = true;
				XmlElement visXml = GetMenuButtonVisibilityXml(oManyItemsMenuButtonNode);
				chkmibVisibleKiosk.Checked = (visXml.GetAttribute("kiosk").ToLower() == "true");
				chkmibVisibleMobile.Checked = (visXml.GetAttribute("mobile").ToLower() == "true");
				chkmibVisibleOnline.Checked = (visXml.GetAttribute("online").ToLower() == "true");

				if (chkmibVisibleKiosk.Checked)
				{
					tdmiKioskDevices.Attributes.CssStyle[HtmlTextWriterStyle.Visibility] = "visible";
				}
				else
				{
					tdmiKioskDevices.Attributes.CssStyle[HtmlTextWriterStyle.Visibility] = "hidden";
				}

				chblKioskDevices3.Items.Clear();

				string devices = visXml.GetAttribute("devicenamefilter");

				Common.API.Locations loc = Common.API.Locations.GetLocation(Session["LocationId"].ToString());

				XmlDocument kioskDoc;
				Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DeviceXml, CurrentLocation);
				kioskDoc = config.Get();
				if (kioskDoc.ChildNodes.Count == 0)
				{
					//try to pull from licensing if failed to get from config settings.
					string oldKioskXml = Preview.Utility.GetMediaFile(string.Empty, "kiosk.xml", true);
					if (oldKioskXml.Length > 0)
					{
						kioskDoc = new XmlDocument();
						kioskDoc.LoadXml(oldKioskXml);

					}
				}

				if (kioskDoc.ChildNodes.Count > 0)
				{
					string postFix = "";
					if (devices.Contains(","))
					{
						postFix = ",";
					}

					XmlNodeList kioskList = kioskDoc.DocumentElement.SelectNodes("kiosk");
					for (int i = 0; i < kioskList.Count; i++)
					{
						XmlNode kioskItem = kioskList.Item(i);
						if (kioskItem.Attributes["pctype"].Value.ToLower() == "local" || kioskItem.Attributes["pctype"].Value.ToLower() == "kiosk")
						{
							ListItem templi = new ListItem(kioskItem.Attributes["pcid"].Value);
							templi.Selected = devices.Contains(kioskItem.Attributes["pcid"].Value + postFix);
							chblKioskDevices3.Items.Add(templi);
						}

					}
				}
			}
			else
			{
				trManyItemsMenuButton_visibility.Visible = false;
				chkmibVisibleKiosk.Checked = false;
				chkmibVisibleMobile.Checked = false;
				chkmibVisibleOnline.Checked = false;
				chblKioskDevices3.Items.Clear();
			}
		}

				/// <summary>
				/// returns a VISIBILITY xml element (or creates one) for the given multi menu button xml (MULTIMENUBUTTON)
				/// </summary>
				private XmlElement GetMenuButtonVisibilityXml(XmlElement menuButtonXml)
		{
			XmlElement originVisXml = (XmlElement)menuButtonXml.SelectSingleNode("./VISIBILITY");

			if (originVisXml == null)
			{
				originVisXml = menuButtonXml.OwnerDocument.CreateElement("VISIBILITY");
				originVisXml.SetAttribute("kiosk", "true");
				originVisXml.SetAttribute("online", "true");
				originVisXml.SetAttribute("mobile", "true");
				menuButtonXml.AppendChild(originVisXml);
			}

			return originVisXml;
		}



		/// <summary>
		/// returns true if menu button visilbity settings should be display in mynextep
		/// </summary>
		private bool GetTemplateShowOriginVisibility()
		{
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(Session["LoadedTemplatesXml"].ToString());
			XmlElement templateXml = (XmlElement)doc.DocumentElement.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
			if (templateXml != null)
			{
				return (templateXml.GetAttribute("showmenubuttonvisibility").ToLower() == "true");
            }
            else
            {
				return false;
			}

		}

		private void LoadMenuBundleItems(XmlNode bundleNode)
		{
            try
            {
				XmlDocument _itemsDoc = ItemsXml;
				XmlElement itemsEle = _itemsDoc.DocumentElement;
				
				DataTable bundleItems = new DataTable("Items");
				bundleItems.Columns.Add("posid", Type.GetType("System.String"));
				bundleItems.Columns.Add("name", Type.GetType("System.String"));

				XmlNodeList itemNodes = bundleNode.SelectNodes("./ITEM");
				foreach (XmlNode node in itemNodes)
				{
					string posId = node.Attributes["posid"].Value;
					string name = string.Empty;
					// verify the item is still valid
					XmlElement itemXml = (XmlElement)itemsEle.SelectSingleNode("./ITEM[@posid='" + posId + "']");
					// mark the invalid item if its not found in the itemsXml
                    if (itemXml != null)
                    {
                        name = GetButtonTextByPosId(posId);
					}
                    else
                    {
						name = "INVALID ITEM IN BUNDLE";
						Logger.Publish(Log.LogLevel.Informational, $"Menus.aspx.cs - LoadMenuBundleItems - This bundle is set with an item that is now invalid, POSID: {posId}, Location: {CurrentLocation.LocationIdentifier}");
					}

					bundleItems.Rows.Add(posId, name);
				}
				rgMenuBundle_Items.DataSource = bundleItems;
				rgMenuBundle_Items.DataBind();
			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		private void LoadMenuBundleLanguageText(string languageId)
		{
			XmlDocument doc = GetLoadedMenus();
			XmlNode bundleNode = doc.DocumentElement.SelectSingleNode("//MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']/BUNDLE");
			XmlNode textNode = bundleNode.SelectSingleNode("./TEXT[@languageid='" + languageId + "']");
			ddlMenuButton_Language.SelectedValue = languageId;
			txtMenuBundle_Text.Text = XmlUtility.GetAttributeValue(textNode, "text");
			txtMenuBundle_Description.Text = XmlUtility.GetAttributeValue(textNode, "description");
		}

		private void LoadMenuButtonLanguageText(string languageId)
		{
		   XmlNode node;
			node = (XmlNode)Session["menuItemNode"];
			ddlMenuButton_Language.SelectedValue = languageId;
			txtMenuButton_ButtonText.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./MENUBUTTON/BUTTONTEXT[@languageid='" + languageId + "']"), "buttontext");
            menuButton_DescriptionTextBox.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./MENUBUTTON/DESC[@languageid='" + languageId + "']"), "text");
        }

        private void LoadMenuDiscountLanguageText(string languageId)
        {
            XmlNode node;
            node = (XmlNode)Session["menuItemNode"];
            ddlMenuButton_Language.SelectedValue = languageId;
            txtMenuDiscount_DiscountText.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./MENUBUTTON/DISCOUNTTEXT[@languageid='" + languageId + "']"), "discounttext");
        }

        private void LoadMultiMenuButtonLanguageText(string languageId)
        {
            XmlNode node;
            node = (XmlNode)Session["menuItemNode"];
            ddlMultiMenuButton_Language.SelectedValue = languageId;
            txtMultiMenuButton_ButtonText.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./MULTIMENUBUTTON/BUTTONTEXT[@languageid='" + languageId + "']"), "buttontext");
        }

		private void LoadManyItemsMenuButtonLanguageText(string languageId)
		{
			XmlNode node;
			node = (XmlNode)Session["menuItemNode"];
			ddlManyItemsMenuButton_Language.SelectedValue = languageId;
			txtManyItemsMenuButton_ButtonText.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./MANYITEMS/BUTTONTEXT[@languageid='" + languageId + "']"), "buttontext");
			txtManyItemsMenuButton_ButtonDescription.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./MANYITEMS/BUTTONTEXT[@languageid='" + languageId + "']"), "buttondescription");
			txtManyItemsButtonId.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./MANYITEMS/BUTTONTEXT[@languageid='" + languageId + "']"), "buttonid");
		}

		private void LoadSelectModifierPopup(XmlNode node)
		{
			//load button text
			ViewState["selectModifierPopupLanguageId"] = "English";
			LoadSelectModifierPopupLanguageText("English");

			//if node doesn't exist create it
			XmlNode oSelectModifierPopupNode = node.SelectSingleNode("./SELECTMODIFIERPOPUP");
			if (oSelectModifierPopupNode == null)
			{
				XmlDocument doc = node.OwnerDocument;
				XmlElement oSelectModifierPopupElem = doc.CreateElement("SELECTMODIFIERPOPUP");
				XmlAttribute oImageAttr = doc.CreateAttribute("image");
				XmlAttribute oDayPartAttr = doc.CreateAttribute("daypart");
				XmlAttribute oNextMenuAttr = doc.CreateAttribute("nextmenu");
				XmlAttribute oShowPriceAttr = doc.CreateAttribute("showpriceflag");
				oImageAttr.Value = String.Empty;
				oDayPartAttr.Value = String.Empty;
				oNextMenuAttr.Value = String.Empty;
				oShowPriceAttr.Value = "false";
				oSelectModifierPopupElem.Attributes.Append(oImageAttr);
				oSelectModifierPopupElem.Attributes.Append(oDayPartAttr);
				oSelectModifierPopupElem.Attributes.Append(oNextMenuAttr);
				oSelectModifierPopupElem.Attributes.Append(oShowPriceAttr);
				node.AppendChild(oSelectModifierPopupElem);
				oSelectModifierPopupNode = node.SelectSingleNode("./SELECTMODIFIERPOPUP");
			}

			//load image
			string imageName = XmlUtility.GetAttributeValue(oSelectModifierPopupNode, "image");
			LoadImages(ddlSelectModifierPopup_Image, imageName.ToLower().StartsWith("shared\\"));
			if (!imageName.Contains("."))
			{
				imageName += "_l.swf";
			}
			ListItem image = ddlSelectModifierPopup_Image.Items.FindByValue(imageName);
			SelectItemOrEmpty(ddlSelectModifierPopup_Image, image);

			if (image != null)
			{
				SetPreviewImageName(ImagePopUpPreview3, image.Value);
			}
			else
			{
				SetPreviewImageName(ImagePopUpPreview3, string.Empty);
			}

			//load show price
			if (XmlUtility.GetAttributeValue(oSelectModifierPopupNode, "showpriceflag").ToLower() == "true")
			{
				chkSelectModifierPopup_ShowPrice.Checked = true;
			}
			else
			{
				chkSelectModifierPopup_ShowPrice.Checked = false;
			}

			//load day part
			ddlSelectModifierPopup_DayPart.DataBind();
			ListItem DayPart = ddlSelectModifierPopup_DayPart.Items.FindByValue(XmlUtility.GetAttributeValue(oSelectModifierPopupNode, "daypart"));
			if (DayPart != null)
			{
				ddlSelectModifierPopup_DayPart.SelectedValue = DayPart.Value;
			}

            //load next menu
            ddlSelectModifierPopup_NextMenu.SelectedMenuId = XmlUtility.GetAttributeValue(oSelectModifierPopupNode, "nextmenu");
		}

		private void LoadSelectModifierPopupLanguageText(string languageId)
		{
			XmlNode node;
			node = (XmlNode)Session["menuItemNode"];
			ddlSelectModifierPopup_Language.SelectedValue = languageId;
			txtSelectModifierPopup_ButtonText.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTMODIFIERPOPUP/BUTTONTEXT[@languageid='" + languageId + "']"), "buttontext");
		}

		private void LoadSelectAll(XmlNode node)
		{

		}

		private void LoadSelectNLN(XmlNode node)
		{
			//load none item
            ddlSelectNLN_NoneItem.SelectedPOSID = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNLN"), "posid1");
            LoadPiceLevel(ddlSelectNLN_NoneItem, (XmlElement)node.SelectSingleNode("./SELECTNLN"), "posid1");

			//load less item
            ddlSelectNLN_LessItem.SelectedPOSID = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNLN"), "posid2");
            LoadPiceLevel(ddlSelectNLN_LessItem, (XmlElement)node.SelectSingleNode("./SELECTNLN"), "posid2");

			//load normal item
            ddlSelectNLN_NormalItem.SelectedPOSID = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNLN"), "posid3");
            LoadPiceLevel(ddlSelectNLN_NormalItem, (XmlElement)node.SelectSingleNode("./SELECTNLN"), "posid3");


            lblSelectNLN_NoneItemButtonText.Text = GetButtonTextByPosId(XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNLN"), "posid1"));
            lblSelectNLN_LessItemButtonText.Text = GetButtonTextByPosId(XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNLN"), "posid2"));
            lblSelectNLN_NormalItemButtonText.Text = GetButtonTextByPosId(XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNLN"), "posid3"));


            //load show price
            if (XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNLN"), "showpriceflag").ToLower() == "true")
			{
				chkSelectNLN_ShowPrice.Checked = true;
			}
			else
			{
				chkSelectNLN_ShowPrice.Checked = false;
			}
		}

		private void LoadSelectNND(XmlNode node)
		{
			//load none item
            ddSelectNND_NoneItem.SelectedPOSID = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNND"), "posid1");
            LoadPiceLevel(ddSelectNND_NoneItem, (XmlElement)node.SelectSingleNode("./SELECTNND"), "posid1");

			//load less item
            ddSelectNND_NormalItem.SelectedPOSID = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNND"), "posid2");
            LoadPiceLevel(ddSelectNND_NormalItem, (XmlElement)node.SelectSingleNode("./SELECTNND"), "posid2");

            //load normal item
            ddSelectNND_DoubleItem.SelectedPOSID = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNND"), "posid3");
            LoadPiceLevel(ddSelectNND_DoubleItem, (XmlElement)node.SelectSingleNode("./SELECTNND"), "posid3");

                lbl_NND_NoneItem_ButtonText.Text = GetButtonTextByPosId(XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNND"), "posid1"));
                lbl_NND_NormalItem_ButtonText.Text = GetButtonTextByPosId(XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNND"), "posid2"));
                lbl_NND_DoubleItem_ButtonText.Text = GetButtonTextByPosId(XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNND"), "posid3"));


            //load show price
            if (XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNND"), "showpriceflag").ToLower() == "true")
			{
				chkSelectNND_ShowPrice.Checked = true;
			}
			else
			{
				chkSelectNND_ShowPrice.Checked = false;
			}

			// load portion
			ListItem Portion = ddSelectNND_Portion.Items.FindByValue(XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNND"), "portion"));
			if (Portion != null)
			{
				ddSelectNND_Portion.SelectedValue = Portion.Value;
			}
		}

		private void LoadSelectOther(XmlNode node)
		{
			//load button text
			ViewState["selectOtherLanguageId"] = "English";
			LoadSelectOtherLanguageText("English");
			LoadSelectOtherItems();

			//if node doesn't exist create it
			XmlNode oSelectOtherNode = node.SelectSingleNode("./SELECTOTHER");
			if (oSelectOtherNode == null)
			{
				XmlDocument doc = node.OwnerDocument;
				XmlElement oSelectOtherElem = doc.CreateElement("SELECTOTHER");
				XmlAttribute oImageAttr = doc.CreateAttribute("image");
				oImageAttr.Value = String.Empty;
				oSelectOtherElem.Attributes.Append(oImageAttr);
				node.AppendChild(oSelectOtherElem);
				oSelectOtherNode = node.SelectSingleNode("./SELECTOTHER");
			}

			//load image
			string imageName = XmlUtility.GetAttributeValue(oSelectOtherNode, "image");
			LoadImages(ddlSelectOther_Image, imageName.ToLower().StartsWith("shared\\"));
			if (!imageName.Contains("."))
			{
				imageName += "_l.swf";
			}
			ListItem Image = ddlSelectOther_Image.Items.FindByValue(imageName);
			SelectItemOrEmpty(ddlSelectOther_Image, Image);

			if (Image != null)
			{
				SetPreviewImageName(ImagePopUpPreview2, Image.Value);
			}
			else
			{
				SetPreviewImageName(ImagePopUpPreview2, "");
			}
		}

		private void LoadSelectOtherLanguageText(string languageId)
		{
			XmlNode node;
			node = (XmlNode)Session["menuItemNode"];
			ddlSelectOther_Language.SelectedValue = languageId;
			txtSelectOther_ButtonText.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTOTHER/BUTTONTEXT[@languageid='" + languageId + "']"), "buttontext");
		}

		private void LoadSelectOtherItems()
		{
			XmlNode oXmlNode = (XmlNode)Session["menuItemNode"];
			XmlDocument doc = oXmlNode.OwnerDocument;
			XmlElement root = doc.DocumentElement;
			XmlNodeList oList = oXmlNode.SelectNodes("./SELECTOTHER/SELECTITEM");

			XmlElement oItemsRoot = ItemsXml.DocumentElement;

			DataTable dt = new DataTable("Items");
			dt.Columns.Add("PosId", Type.GetType("System.String"));
			dt.Columns.Add("Name", Type.GetType("System.String"));

			foreach (XmlNode node in oList)
			{
				string posId = node.Attributes["posid"].Value;
				string name = XmlUtility.GetAttributeValue(oItemsRoot.SelectSingleNode("/ITEMS/ITEM[@posid='" + posId + "']").SelectSingleNode("./TEXT/BUTTONTEXT[@languageid='English']"), "buttontext");
				dt.Rows.Add(posId, name);
			}
			rgSelectOther_Items.DataSource = dt;
			rgSelectOther_Items.DataBind();
		}

		private void LoadSelectOne(XmlElement menuItemXml)
		{
			//create empty button node to the menu item if it doesn't exist
			string buttonType = menuItemXml.Attributes["buttontype"].Value;
			XmlNode buttonNode = menuItemXml.SelectSingleNode("./" + buttonType);
			if (buttonNode == null)
			{
				buttonNode = menuItemXml.OwnerDocument.CreateElement(buttonType);
				menuItemXml.AppendChild(buttonNode);
			}

			//load item
            XmlElement selectOneXml = (XmlElement)menuItemXml.FirstChild;
            ddlSelectOne_Item.SelectedPOSID = selectOneXml.GetAttribute("posid");
            LoadPiceLevel(ddlSelectOne_Item, (XmlElement)menuItemXml.FirstChild, "posid");

            lblbtSelectOneButtonText.Text = GetButtonTextByPosId(selectOneXml.GetAttribute("posid"));

            //load next menu
            ddlSelectOne_NextMenu.SelectedMenuId = selectOneXml.GetAttribute("nextmenu");

			//load show price
			if (selectOneXml.GetAttribute("showpriceflag") == "true")
			{
				chkSelectOne_ShowPrice.Checked = true;
			}
			else
			{
				chkSelectOne_ShowPrice.Checked = false;
			}

			//load select quantity
			if (selectOneXml.GetAttribute("selectquantity") == "true")
			{
				chkSelectOne_SelectQuantity.Checked = true;
			}
			else
			{
				chkSelectOne_SelectQuantity.Checked = false;
			}

			trSelectOne_AutoMod.Visible = false;
			if (Modules.GetDataBaseTypeByCompanyIdentifier(CurrentCompany.CompanyIdentifier) != Modules.DataBaseType.Deli)
			{
				trSelectOne_Highlight.Visible = true;
				chkSelectOne_Highlight.Checked = (menuItemXml.GetAttribute("highlight") == "true");

				if (buttonType == "SELECTONEMODIFIER")
				{
					trSelectOne_AutoMod.Visible = true;
					chkSelectOne_AutoMod.Checked = (menuItemXml.GetAttribute("automods").ToLower() == "true");
				}
			}
			
			if (selectOneXml.GetAttribute("filter") == "true")
			{
                selectOneFilters.Show(true, menuItemXml, selectOneXml);
                chkSelectOne_Filter.Checked = true;
                trSelectOne_SelectItem.Visible = false;

				trSelectOne_AutoMod.Visible = false;
				chkSelectOne_AutoMod.Checked = false;
			}
			else
			{
				chkSelectOne_Filter.Checked = false;
                selectOneFilters.Show(false, null, null);
                trSelectOne_SelectItem.Visible = true;

				if (Modules.GetDataBaseTypeByCompanyIdentifier(CurrentCompany.CompanyIdentifier) != Modules.DataBaseType.Deli && buttonType == "SELECTONEMODIFIER")
				{
					trSelectOne_AutoMod.Visible = true;
				}
			}

			if (buttonType == "SELECTONEQUANTITY")
			{
				trSelectOne_NextMenu.Visible = false;
                ddlSelectOne_NextMenu.SelectedMenuId = string.Empty;
			}
			else
			{
				trSelectOne_NextMenu.Visible = true;
			}
		}

		protected void btnMenuBundle_AddItem_Click(object sender, EventArgs e)
		{
			if (rgMenuBundle_Items.Items.Count >= 10)
			{
				lblMenuBundle_AddItem_Error.Text = "A maximum of 10 items are permitted in a bundle.";
			}
			else if (ddlMenuBundle_AddItem.SelectedPOSID != String.Empty)
			{
				XmlDocument doc = GetLoadedMenus();
				XmlNode bundleNode = doc.DocumentElement.SelectSingleNode("//MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']/BUNDLE");
				XmlElement SelectItemElem = doc.CreateElement("ITEM");
				XmlAttribute posid = doc.CreateAttribute("posid");

				posid.Value = ddlMenuBundle_AddItem.SelectedPOSID;
				SelectItemElem.Attributes.Append(posid);

				bundleNode.AppendChild(SelectItemElem);
					
				lblMenuBundle_AddItem_Error.Text = "";
				SaveMenustoSession(doc);
				SaveMenuBundleDetails();
				LoadMenuBundleItems(bundleNode);
			}
			else
			{
				lblMenuBundle_AddItem_Error.Text = "An item must be selected to be added.";
			}
			grdMenuItems.Rebind();
		}

		private void SaveCheckout(XmlNode node)
		{
			if (chkCheckOut_Cash.Checked != false || chkCheckOut_Credit.Checked != false || chkCheckOut_Debit.Checked != false || chkCheckOut_Coupon.Checked != false || chkCheckOut_Loyalty.Checked != false || chkCheckOut_RoomCharge.Checked != false || chkCheckOut_Counter.Checked != false)
			{
				//load xml document
				XmlDocument doc = node.OwnerDocument;

				//remove the child node if it exists
				XmlNode oChildNode = node.SelectSingleNode("./CHECKOUT");
				if (oChildNode != null)
				{
					node.RemoveChild(oChildNode);
				}

				//create child node
				XmlElement oCheckOutElem = doc.CreateElement("CHECKOUT");
				XmlAttribute oTakeOutFlagAttr = doc.CreateAttribute("takeoutflag");
				XmlAttribute oDineInFlagAttr = doc.CreateAttribute("dineinflag");
				XmlAttribute oDebitFlagAttr = doc.CreateAttribute("debitflag");
				XmlAttribute oCreditFlagAttr = doc.CreateAttribute("creditflag");
				XmlAttribute oCashFlagAttr = doc.CreateAttribute("cashflag");
				XmlAttribute oCouponFlagAttr = doc.CreateAttribute("couponflag");
				XmlAttribute oLoyaltyFlagAttr = doc.CreateAttribute("loyaltyflag");
				XmlAttribute oRoomChargeFlagAttr = doc.CreateAttribute("roomchargeflag");
				XmlAttribute oCounterFlagAttr = doc.CreateAttribute("counterflag");
				oTakeOutFlagAttr.Value = chkCheckOut_TakeOut.Checked.ToString().ToLower();
				oDineInFlagAttr.Value = chkCheckOut_DineIn.Checked.ToString().ToLower();
				oDebitFlagAttr.Value = chkCheckOut_Debit.Checked.ToString().ToLower();
				oCreditFlagAttr.Value = chkCheckOut_Credit.Checked.ToString().ToLower();
				oCashFlagAttr.Value = chkCheckOut_Cash.Checked.ToString().ToLower();
				oCouponFlagAttr.Value = chkCheckOut_Coupon.Checked.ToString().ToLower();
				oLoyaltyFlagAttr.Value = chkCheckOut_Loyalty.Checked.ToString().ToLower();
				oRoomChargeFlagAttr.Value = chkCheckOut_RoomCharge.Checked.ToString().ToLower();
				oCounterFlagAttr.Value = chkCheckOut_Counter.Checked.ToString().ToLower();
				oCheckOutElem.Attributes.Append(oTakeOutFlagAttr);
				oCheckOutElem.Attributes.Append(oDineInFlagAttr);
				oCheckOutElem.Attributes.Append(oDebitFlagAttr);
				oCheckOutElem.Attributes.Append(oCreditFlagAttr);
				oCheckOutElem.Attributes.Append(oCashFlagAttr);
				oCheckOutElem.Attributes.Append(oCouponFlagAttr);
				oCheckOutElem.Attributes.Append(oLoyaltyFlagAttr);
				oCheckOutElem.Attributes.Append(oRoomChargeFlagAttr);
				oCheckOutElem.Attributes.Append(oCounterFlagAttr);
				node.AppendChild(oCheckOutElem);

				if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
				{
					node.Attributes["enabled"].Value = "true";
				}

				Session["menuItemNode"] = node;
                SaveMenustoSession(doc);
            }
			else
			{
				lblButtonEditorError.Text = "At least 1 payment type must be selected";
			}
		}


		private void SaveMenuButton(XmlNode node)
		{
			SaveMenuButtonLanguageText(ViewState["menuButtonLanguageId"].ToString());

			//load xml document
			XmlDocument doc = node.OwnerDocument;

			//select the child node if it exists
			XmlElement oChildNode = (XmlElement)node.SelectSingleNode("./MENUBUTTON");
			oChildNode.Attributes["image"].Value = ddlMenuButton_Image.SelectedValue;
			XmlAttribute bgImageAttr = oChildNode.GetAttributeNode("bgr");
			if (bgImageAttr != null && menuButton_bgImageDropDown.SelectedValue != "-1")
			{
				bgImageAttr.Value = menuButton_bgImageDropDown.SelectedValue;
			}
			else if (menuButton_bgImageDropDown.SelectedValue != "-1" && menuButton_bgImageDropDown.SelectedValue.Length > 0)
			{
				oChildNode.SetAttribute("bgr", menuButton_bgImageDropDown.SelectedValue);
			}
			else if (bgImageAttr != null && menuButton_bgImageDropDown.SelectedValue == "-1")
			{
				oChildNode.RemoveAttribute("bgr");
			}

			oChildNode.Attributes["showprice1flag"].Value = chkMenuButton_ShowPrice1.Checked.ToString().ToLower();
			oChildNode.Attributes["showprice2flag"].Value = chkMenuButton_ShowPrice2.Checked.ToString().ToLower();
			oChildNode.Attributes["showprice3flag"].Value = chkMenuButton_ShowPrice3.Checked.ToString().ToLower();
			oChildNode.SetAttribute("showdescription", chkMenuButton_ShowDescription.Checked.ToString().ToLower());

			if (Modules.GetDataBaseTypeByCompanyIdentifier(CurrentCompany.CompanyIdentifier) != Modules.DataBaseType.Deli)
			{
				if (node.Attributes["highlight"] == null)
				{
					XmlAttribute attr = doc.CreateAttribute("highlight");
					attr.Value = chkMenuButton_Highlight.Checked.ToString().ToLower();
					doc.DocumentElement.SetAttributeNode(attr);
					node.Attributes.Append(attr);
				}
				else
				{
					node.Attributes["highlight"].Value = chkMenuButton_Highlight.Checked.ToString().ToLower();
				}
			}

			oChildNode.Attributes["daypart"].Value = ddlMenuButton_DayPart.SelectedValue;
			oChildNode.Attributes["nextmenu"].Value = ddlMenuButton_NextMenu.SelectedMenuId;

			if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
			{
				node.Attributes["enabled"].Value = "true";
			}

			if (ddlMenuDiscount.SelectedValue != "" && GetTemplateMenuDiscount())
			{
				oChildNode.SetAttribute("discountid", ddlMenuDiscount.SelectedValue);
				SaveMenuDiscountLanguageText(ViewState["menuButtonLanguageId"].ToString());
			}
			else
			{
				if (oChildNode.GetAttribute("discountid") != null)
				{
					oChildNode.RemoveAttribute("discountid");
				}
				RemoveMenuDiscountLanguageText();
			}

			if (ddlMenuDiscount.SelectedValue != "" && GetTemplateMenuDiscount() && chkMenuDiscount_EmployeeNumber.Checked)
			{
				oChildNode.SetAttribute("employeepin", chkMenuDiscount_EmployeeNumber.Checked.ToString().ToLower());
			}
            else
            {
				if (oChildNode.GetAttribute("employeepin") != null)
				{
					oChildNode.RemoveAttribute("employeepin");
				}
			}

			Session["menuItemNode"] = node;

            //save or clear any actions for this menu button
            mbButtonActions.Save();

			if (GetTemplateShowOriginVisibility())
			{
				//udpate vis settings
				XmlElement visXml = GetMenuButtonVisibilityXml(oChildNode);
				visXml.SetAttribute("kiosk", chkmbVisibleKiosk.Checked.ToString().ToLower());
				visXml.SetAttribute("mobile", chkmbVisibleMobile.Checked.ToString().ToLower());
				visXml.SetAttribute("online", chkmbVisibleOnline.Checked.ToString().ToLower());

				string devices = string.Empty;
				foreach (ListItem device in chblKioskDevices.Items)
                {
					if (device.Selected)
					{
                        devices += device.Value + ",";
					}
				}

				visXml.SetAttribute("devicenamefilter", devices);

			}
			else
			{
				//remove VISIBILITY element if it is there but the setting is not on
				XmlElement originVisXml = (XmlElement)oChildNode.SelectSingleNode("./VISIBILITY");
				if (originVisXml != null)
				{
					oChildNode.RemoveChild(originVisXml);
				}
			}

            SaveMenustoSession(doc);

        }

		private void SaveMenuButtonLanguageText(string languageId)
		{
			XmlNode node = (XmlNode)Session["menuItemNode"];

			XmlNode oChildNode = node.SelectSingleNode("./MENUBUTTON/BUTTONTEXT[@languageid='" + languageId + "']");
			if (oChildNode == null)
			{
				//if node doesn't exist create it
				XmlDocument doc = node.OwnerDocument;
				XmlElement oButtonTextElem = doc.CreateElement("BUTTONTEXT");
				XmlAttribute oLanguageIdAttr = doc.CreateAttribute("languageid");
				XmlAttribute oButtonTextAttr = doc.CreateAttribute("buttontext");
				oLanguageIdAttr.Value = languageId;
				oButtonTextAttr.Value = txtMenuButton_ButtonText.Text;
				oButtonTextElem.Attributes.Append(oLanguageIdAttr);
				oButtonTextElem.Attributes.Append(oButtonTextAttr);
				node.SelectSingleNode("./MENUBUTTON").AppendChild(oButtonTextElem);
			}
			else
			{
                //if it does exist update it
                oChildNode.Attributes["buttontext"].Value = txtMenuButton_ButtonText.Text;
			}

            XmlNode descChildNode = node.SelectSingleNode("./MENUBUTTON/DESC[@languageid='" + languageId + "']");
            if (!string.IsNullOrWhiteSpace(menuButton_DescriptionTextBox.Text))
            {
                if (descChildNode == null)
                {
                    XmlDocument doc = node.OwnerDocument;
                    XmlElement buttonDescElem = doc.CreateElement("DESC");
                    XmlAttribute descLanguageIdAttr = doc.CreateAttribute("languageid");
                    XmlAttribute descTextAttr = doc.CreateAttribute("text");
                    descLanguageIdAttr.Value = languageId;
                    descTextAttr.Value = menuButton_DescriptionTextBox.Text;
                    buttonDescElem.Attributes.Append(descLanguageIdAttr);
                    buttonDescElem.Attributes.Append(descTextAttr);
                    node.SelectSingleNode("./MENUBUTTON").AppendChild(buttonDescElem);
                }
                else
                {
                    descChildNode.Attributes["text"].Value = menuButton_DescriptionTextBox.Text;
                }
            }
            else if (descChildNode != null)
            {
                node.SelectSingleNode("./MENUBUTTON").RemoveChild(descChildNode);
            }            

            Session["menuItemNode"] = node;
		}

        private void SaveMenuDiscountLanguageText(string languageId)
        {
            XmlNode node = (XmlNode)Session["menuItemNode"];

            XmlNode oChildNode = node.SelectSingleNode("./MENUBUTTON/DISCOUNTTEXT[@languageid='" + languageId + "']");
            if (oChildNode == null && txtMenuDiscount_DiscountText.Text != "")
            {
                //if node doesn't exist create it
                XmlDocument doc = node.OwnerDocument;
                XmlElement oDiscountTextElem = doc.CreateElement("DISCOUNTTEXT");
                XmlAttribute oLanguageIdAttr = doc.CreateAttribute("languageid");
                XmlAttribute oDiscountTextAttr = doc.CreateAttribute("discounttext");
				oLanguageIdAttr.Value = languageId;
                oDiscountTextAttr.Value = txtMenuDiscount_DiscountText.Text;
                oDiscountTextElem.Attributes.Append(oLanguageIdAttr);
                oDiscountTextElem.Attributes.Append(oDiscountTextAttr);
				node.SelectSingleNode("./MENUBUTTON").AppendChild(oDiscountTextElem);
            }
            else
            {
                //if it does exist update it
                if (txtMenuDiscount_DiscountText.Text != "")
                {
                    oChildNode.Attributes["discounttext"].Value = txtMenuDiscount_DiscountText.Text;
				}
                else if(oChildNode != null)
                {
                    oChildNode.ParentNode.RemoveChild(oChildNode);
                }
            }

            Session["menuItemNode"] = node;
        }

        private void RemoveMenuDiscountLanguageText()
        {
            XmlNode node = (XmlNode)Session["menuItemNode"];

            XmlNodeList oChildNodeList = node.SelectNodes("./MENUBUTTON/DISCOUNTTEXT");

            foreach(XmlElement oChildNode in oChildNodeList)
            {
                oChildNode.ParentNode.RemoveChild(oChildNode);
            }

            Session["menuItemNode"] = node;
        }

        private void SaveMultiMenuButton(XmlNode node)
        {
            SaveMultiMenuButtonLanguageText(ViewState["menuButtonLanguageId"].ToString());

            //load xml document
            XmlDocument doc = node.OwnerDocument;

            //select the child node if it exists
            XmlElement oChildNode = (XmlElement)node.SelectSingleNode("./MULTIMENUBUTTON");
            oChildNode.Attributes["image"].Value = ddlMultiMenuButton_Image.SelectedValue;
            oChildNode.Attributes["showprice1flag"].Value = chkMultiMenuButton_ShowPrice1.Checked.ToString().ToLower();
            oChildNode.Attributes["showprice2flag"].Value = chkMultiMenuButton_ShowPrice2.Checked.ToString().ToLower();
            oChildNode.Attributes["showprice3flag"].Value = chkMultiMenuButton_ShowPrice3.Checked.ToString().ToLower();
			oChildNode.SetAttribute("showdescription", chkMultiMenuButton_ShowDescription.Checked.ToString().ToLower());
			oChildNode.Attributes["daypart"].Value = ddlMultiMenuButton_DayPart.SelectedValue;
            oChildNode.Attributes["nextmenu"].Value = ddlMultiMenuButton_NextMenu.SelectedMenuId;

            if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
            {
                node.Attributes["enabled"].Value = "true";
            }

            //Session["multiMenuItemNode"] = node;

            //save or clear any actions for this menu button
            mmbButtonActions.Save();

            if (GetTemplateShowOriginVisibility())
            {
                //udpate vis settings
                XmlElement visXml = GetMenuButtonVisibilityXml(oChildNode);
                visXml.SetAttribute("kiosk", chkmmbVisibleKiosk.Checked.ToString().ToLower());
                visXml.SetAttribute("mobile", chkmmbVisibleMobile.Checked.ToString().ToLower());
                visXml.SetAttribute("online", chkmmbVisibleOnline.Checked.ToString().ToLower());

                string devices = string.Empty;
                foreach (ListItem device in chblKioskDevices2.Items)
                {
                    if (device.Selected)
                    {
                        devices += device.Value + ",";
                    }
                }

                visXml.SetAttribute("devicenamefilter", devices);

            }
            else
            {
                //remove VISIBILITY element if it is there but the setting is not on
                XmlElement originVisXml = (XmlElement)oChildNode.SelectSingleNode("./VISIBILITY");
                if (originVisXml != null)
                {
                    oChildNode.RemoveChild(originVisXml);
                }
            }

            SaveMenustoSession(doc);

        }

        private void SaveMultiMenuButtonLanguageText(string languageId)
        {
            XmlNode node = (XmlNode)Session["menuItemNode"];

            XmlNode oChildNode = node.SelectSingleNode("./MULTIMENUBUTTON/BUTTONTEXT[@languageid='" + languageId + "']");
            if (oChildNode == null)
            {
                //if node doesn't exist create it
                XmlDocument doc = node.OwnerDocument;
                XmlElement oButtonTextElem = doc.CreateElement("BUTTONTEXT");
                XmlAttribute oLanguageIdAttr = doc.CreateAttribute("languageid");
                XmlAttribute oButtonTextAttr = doc.CreateAttribute("buttontext");
                oLanguageIdAttr.Value = languageId;
                oButtonTextAttr.Value = txtMultiMenuButton_ButtonText.Text;
                oButtonTextElem.Attributes.Append(oLanguageIdAttr);
                oButtonTextElem.Attributes.Append(oButtonTextAttr);
                node.SelectSingleNode("./MULTIMENUBUTTON").AppendChild(oButtonTextElem);
            }
            else
            {
                //if it does exist update it
                oChildNode.Attributes["buttontext"].Value = txtMultiMenuButton_ButtonText.Text;
            }

            Session["menuItemNode"] = node;
        }

		private void SaveManyItemsMenuButton(XmlNode node)
		{
			SaveManyItemsMenuButtonLanguageText(ViewState["menuButtonLanguageId"].ToString());

			//load xml document
			XmlDocument doc = node.OwnerDocument;

			//select the child node if it exists
			XmlElement oChildNode = (XmlElement)node.SelectSingleNode("./MANYITEMS");
			oChildNode.Attributes["image"].Value = ddlManyItemsMenuButton_Image.SelectedValue;
			oChildNode.SetAttribute("buttondescription", txtManyItemsMenuButton_ButtonDescription.Text);
			oChildNode.SetAttribute("buttonid", txtManyItemsButtonId.Text);
			oChildNode.Attributes["daypart"].Value = ddlManyItemsMenuButton_DayPart.SelectedValue;

			if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
			{
				node.Attributes["enabled"].Value = "true";
			}

			//Session["manyitemsMenuItemNode"] = node;

			//save or clear any actions for this menu button
			mibButtonActions.Save();

			if (GetTemplateShowOriginVisibility())
			{
				//udpate vis settings
				XmlElement visXml = GetMenuButtonVisibilityXml(oChildNode);
				visXml.SetAttribute("kiosk", chkmibVisibleKiosk.Checked.ToString().ToLower());
				visXml.SetAttribute("mobile", chkmibVisibleMobile.Checked.ToString().ToLower());
				visXml.SetAttribute("online", chkmibVisibleOnline.Checked.ToString().ToLower());

				string devices = string.Empty;
				foreach (ListItem device in chblKioskDevices3.Items)
				{
					if (device.Selected)
					{
						devices += device.Value + ",";
					}
				}

				visXml.SetAttribute("devicenamefilter", devices);

			}
			else
			{
				//remove VISIBILITY element if it is there but the setting is not on
				XmlElement originVisXml = (XmlElement)oChildNode.SelectSingleNode("./VISIBILITY");
				if (originVisXml != null)
				{
					oChildNode.RemoveChild(originVisXml);
				}
			}

			SaveMenustoSession(doc);

		}

		private void SaveManyItemsMenuButtonLanguageText(string languageId)
		{
			XmlNode node = (XmlNode)Session["menuItemNode"];

			XmlNode oChildNode = node.SelectSingleNode("./MANYITEMS/BUTTONTEXT[@languageid='" + languageId + "']");
			if (oChildNode == null)
			{
				//if node doesn't exist create it
				XmlDocument doc = node.OwnerDocument;
				XmlElement oButtonTextElem = doc.CreateElement("BUTTONTEXT");
				XmlAttribute oLanguageIdAttr = doc.CreateAttribute("languageid");
				XmlAttribute oButtonTextAttr = doc.CreateAttribute("buttontext");
				XmlAttribute oButtonDescriptionAttr = doc.CreateAttribute("buttondescription");
				XmlAttribute oButtonIdAttr = doc.CreateAttribute("buttonid");
				oLanguageIdAttr.Value = languageId;
				oButtonTextAttr.Value = txtManyItemsMenuButton_ButtonText.Text;
				oButtonDescriptionAttr.Value = txtManyItemsMenuButton_ButtonDescription.Text;
				oButtonIdAttr.Value = txtManyItemsButtonId.Text;
				oButtonTextElem.Attributes.Append(oLanguageIdAttr);
				oButtonTextElem.Attributes.Append(oButtonTextAttr);
				oButtonTextElem.Attributes.Append(oButtonDescriptionAttr);
				oButtonTextElem.Attributes.Append(oButtonIdAttr);
				node.SelectSingleNode("./MANYITEMS").AppendChild(oButtonTextElem);
			}
			else
			{
				//if it does exist update it
				oChildNode.Attributes["buttontext"].Value = txtManyItemsMenuButton_ButtonText.Text;
				oChildNode.Attributes["buttondescription"].Value = txtManyItemsMenuButton_ButtonDescription.Text;
				oChildNode.Attributes["buttonid"].Value = txtManyItemsButtonId.Text;
			}

			Session["menuItemNode"] = node;
		}

		private void SaveSelectModifierPopup(XmlNode node)
		{
			SaveSelectModifierPopupLanguageText(ViewState["selectModifierPopupLanguageId"].ToString());

			//load xml document
			XmlDocument doc = node.OwnerDocument;

			//select the child node if it exists
			XmlNode oChildNode = node.SelectSingleNode("./SELECTMODIFIERPOPUP");
			oChildNode.Attributes["image"].Value = ddlSelectModifierPopup_Image.SelectedValue;
			oChildNode.Attributes["showpriceflag"].Value = chkSelectModifierPopup_ShowPrice.Checked.ToString().ToLower();
			oChildNode.Attributes["daypart"].Value = ddlSelectModifierPopup_DayPart.SelectedValue;
			oChildNode.Attributes["nextmenu"].Value = ddlSelectModifierPopup_NextMenu.SelectedMenuId;

			if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
			{
				node.Attributes["enabled"].Value = "true";
			}

			Session["menuItemNode"] = node;
            SaveMenustoSession(doc);
        }

		private void SaveSelectModifierPopupLanguageText(string languageId)
		{
			XmlNode node = (XmlNode)Session["menuItemNode"];

			XmlNode oChildNode = node.SelectSingleNode("./SELECTMODIFIERPOPUP/BUTTONTEXT[@languageid='" + languageId + "']");
			if (oChildNode == null)
			{
				//if node doesn't exist create it
				XmlDocument doc = node.OwnerDocument;
				XmlElement oButtonTextElem = doc.CreateElement("BUTTONTEXT");
				XmlAttribute oLanguageIdAttr = doc.CreateAttribute("languageid");
				XmlAttribute oButtonTextAttr = doc.CreateAttribute("buttontext");
				oLanguageIdAttr.Value = languageId;
				oButtonTextAttr.Value = txtSelectModifierPopup_ButtonText.Text;
				oButtonTextElem.Attributes.Append(oLanguageIdAttr);
				oButtonTextElem.Attributes.Append(oButtonTextAttr);
				node.SelectSingleNode("./SELECTMODIFIERPOPUP").AppendChild(oButtonTextElem);
			}
			else
			{
				//if it does exist update it
				oChildNode.Attributes["buttontext"].Value = txtSelectModifierPopup_ButtonText.Text;
			}

			Session["menuItemNode"] = node;
		}

		private void SaveSelectAll(XmlNode node)
		{

		}

		private void SaveSelectNLN(XmlNode node)
		{
			//load xml document
			XmlDocument doc = node.OwnerDocument;

			//remove the child node if it exists
			XmlNode oChildNode = node.SelectSingleNode("./SELECTNLN");
			if (oChildNode != null)
			{
				node.RemoveChild(oChildNode);
			}

			//create child node
			XmlElement oSelectNLNElem = doc.CreateElement("SELECTNLN");
			XmlAttribute oPOSId1Attr = doc.CreateAttribute("posid1");
			XmlAttribute oPOSId2Attr = doc.CreateAttribute("posid2");
			XmlAttribute oPOSId3Attr = doc.CreateAttribute("posid3");
			XmlAttribute oShowPriceAttr = doc.CreateAttribute("showpriceflag");
			oPOSId1Attr.Value = ddlSelectNLN_NoneItem.SelectedPOSID;
			oPOSId2Attr.Value = ddlSelectNLN_LessItem.SelectedPOSID;
			oPOSId3Attr.Value = ddlSelectNLN_NormalItem.SelectedPOSID;

			XmlAttribute price1 = doc.CreateAttribute("pricelevel1");
			price1.Value = ddlSelectNLN_NoneItem_PriceLevel.SelectedValue;
			XmlAttribute price2 = doc.CreateAttribute("pricelevel2");
			price2.Value = ddlSelectNLN_LessItem_PriceLevel.SelectedValue;
			XmlAttribute price3 = doc.CreateAttribute("pricelevel3");
			price3.Value = ddlSelectNLN_NormalItem_PriceLevel.SelectedValue;

			oShowPriceAttr.Value = chkSelectNLN_ShowPrice.Checked.ToString().ToLower();

			oSelectNLNElem.Attributes.Append(oPOSId1Attr);
			oSelectNLNElem.Attributes.Append(price1);
			oSelectNLNElem.Attributes.Append(oPOSId2Attr);
			oSelectNLNElem.Attributes.Append(price2);
			oSelectNLNElem.Attributes.Append(oPOSId3Attr);
			oSelectNLNElem.Attributes.Append(price3);

			oSelectNLNElem.Attributes.Append(oShowPriceAttr);
			node.AppendChild(oSelectNLNElem);

			if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
			{
				node.Attributes["enabled"].Value = "true";
			}

			Session["menuItemNode"] = node;
            SaveMenustoSession(doc);
        }

		private void SaveSelectNND(XmlNode node)
		{
			//load xml document
			XmlDocument doc = node.OwnerDocument;

			//remove the child node if it exists
			XmlNode oChildNode = node.SelectSingleNode("./SELECTNND");
			if (oChildNode != null)
			{
				node.RemoveChild(oChildNode);
			}

			//create child node
			XmlElement oSelectNNDElem = doc.CreateElement("SELECTNND");
			XmlAttribute oPOSId1Attr = doc.CreateAttribute("posid1");
			XmlAttribute oPOSId2Attr = doc.CreateAttribute("posid2");
			XmlAttribute oPOSId3Attr = doc.CreateAttribute("posid3");
			XmlAttribute oShowPriceAttr = doc.CreateAttribute("showpriceflag");
			XmlAttribute oPortionAttr = doc.CreateAttribute("portion");
			oPOSId1Attr.Value = ddSelectNND_NoneItem.SelectedPOSID;
			oPOSId2Attr.Value = ddSelectNND_NormalItem.SelectedPOSID;
			oPOSId3Attr.Value = ddSelectNND_DoubleItem.SelectedPOSID;

			XmlAttribute price1 = doc.CreateAttribute("pricelevel1");
			price1.Value = ddSelectNND_NoneItem_PriceLevel.SelectedValue;
			XmlAttribute price2 = doc.CreateAttribute("pricelevel2");
			price2.Value = ddSelectNND_NormalItem_PriceLevel.SelectedValue;
			XmlAttribute price3 = doc.CreateAttribute("pricelevel3");
			price3.Value = ddSelectNND_DoubleItem_PriceLevel.SelectedValue;

			oShowPriceAttr.Value = chkSelectNND_ShowPrice.Checked.ToString().ToLower();
			oPortionAttr.Value = ddSelectNND_Portion.SelectedValue;

			oSelectNNDElem.Attributes.Append(oPOSId1Attr);
			oSelectNNDElem.Attributes.Append(price1);
			oSelectNNDElem.Attributes.Append(oPOSId2Attr);
			oSelectNNDElem.Attributes.Append(price2);
			oSelectNNDElem.Attributes.Append(oPOSId3Attr);
			oSelectNNDElem.Attributes.Append(price3);

			oSelectNNDElem.Attributes.Append(oShowPriceAttr);
			oSelectNNDElem.Attributes.Append(oPortionAttr);
			node.AppendChild(oSelectNNDElem);

			if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
			{
				node.Attributes["enabled"].Value = "true";
			}

			Session["menuItemNode"] = node;
            SaveMenustoSession(doc);
            HandlePanel(pnlItemEditor);
		}

		private void SaveSelectOther(XmlNode node)
		{
			SaveSelectOtherLanguageText(ddlSelectOther_Language.SelectedValue);

			//load xml document
			XmlDocument doc = node.OwnerDocument;

			//select the child node if it exists
			XmlNode oChildNode = node.SelectSingleNode("./SELECTOTHER");
			oChildNode.Attributes["image"].Value = ddlSelectOther_Image.SelectedValue;

			if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
			{
				node.Attributes["enabled"].Value = "true";
			}

			Session["menuItemNode"] = node;
            SaveMenustoSession(doc);
            ;
		}

		private void SaveSelectOtherLanguageText(string languageId)
		{
			XmlNode node = (XmlNode)Session["menuItemNode"];

			XmlNode oChildNode = node.SelectSingleNode("./SELECTOTHER/BUTTONTEXT[@languageid='" + languageId + "']");
			if (oChildNode == null)
			{
				//if node doesn't exist create it
				XmlDocument doc = node.OwnerDocument;
				XmlElement oButtonTextElem = doc.CreateElement("BUTTONTEXT");
				XmlAttribute oLanguageIdAttr = doc.CreateAttribute("languageid");
				XmlAttribute oButtonTextAttr = doc.CreateAttribute("buttontext");
				oLanguageIdAttr.Value = languageId;
				oButtonTextAttr.Value = txtSelectOther_ButtonText.Text;
				oButtonTextElem.Attributes.Append(oLanguageIdAttr);
				oButtonTextElem.Attributes.Append(oButtonTextAttr);
				node.SelectSingleNode("./SELECTOTHER").AppendChild(oButtonTextElem);
			}
			else
			{
				//if it does exist update it
				oChildNode.Attributes["buttontext"].Value = txtSelectOther_ButtonText.Text;
			}

			Session["menuItemNode"] = node;
		}

		protected void btnSelectOther_AddItem_Click(object sender, EventArgs e)
		{
			XmlNode oXmlNode;
			oXmlNode = (XmlNode)Session["menuItemNode"];
			if (ddlSelectOther_AddItem.SelectedPOSID != String.Empty)
			{
				if (!AlreadyInSelectOther(oXmlNode, ddlSelectOther_AddItem.SelectedPOSID))
				{
					XmlDocument doc = oXmlNode.OwnerDocument;
					XmlElement SelectItemElem = doc.CreateElement("SELECTITEM");
					XmlAttribute posid = doc.CreateAttribute("posid");

					posid.Value = ddlSelectOther_AddItem.SelectedPOSID;
					SelectItemElem.Attributes.Append(posid);

					XmlNode oChildNode = oXmlNode.SelectSingleNode("./SELECTOTHER");

					oChildNode.AppendChild(SelectItemElem);

					lblError.Text = "";
					Session["menuItemNode"] = oXmlNode;
					LoadSelectOtherItems();
				}
				else
				{
					lblError.Text = "The item is already included.";
				}
			}
			else
			{
				lblError.Text = "An item must be selected to be added.";
			}
		}

		private Boolean AlreadyInSelectOther(XmlNode node, string posid)
		{
			try
			{
				XmlNode oXmlNode = node.SelectSingleNode("./SELECTOTHER/SELECTITEM[@posid='" + posid + "']");
				if (oXmlNode == null)
					return false;
				else
					return true;
			}
			catch
			{
				return false;
			}
		}

		private void SaveSelectOne(XmlElement menuItemXml)
		{
			XmlDocument doc = menuItemXml.OwnerDocument;
			string nodeButtonName = menuItemXml.Attributes["buttontype"].Value;

			//remove the child node if it exists
			XmlNode childNode = menuItemXml.SelectSingleNode("./" + nodeButtonName);
			XmlNodeList attributesList = childNode.SelectNodes("./ATTRIBUTE");

			if (childNode != null)
			{
				menuItemXml.RemoveChild(childNode);
			}

			//create child node
			XmlElement selectOneXml = doc.CreateElement(nodeButtonName);

            selectOneXml.SetAttribute("posid", ddlSelectOne_Item.SelectedPOSID);
            selectOneXml.SetAttribute("pricelevel", ddlSelectOne_Item_PriceLevel.SelectedValue);

			if (chkSelectOne_Filter.Checked)
			{
             	if (attributesList.Count > 0)
				{
					foreach (XmlNode attributeNode in attributesList)
					{
						//add the attribute nodes if they exist
						selectOneXml.AppendChild(attributeNode);
					}
				}
                selectOneFilters.SetButtonFilterXml(selectOneXml);
			}
			else
			{
                selectOneFilters.ClearButtonFilterXml(selectOneXml);
			}

            selectOneXml.SetAttribute("showpriceflag", chkSelectOne_ShowPrice.Checked.ToString().ToLower());
            selectOneXml.SetAttribute("selectquantity", chkSelectOne_SelectQuantity.Checked.ToString().ToLower());
			
			if (Modules.GetDataBaseTypeByCompanyIdentifier(CurrentCompany.CompanyIdentifier) != Modules.DataBaseType.Deli)
			{
				menuItemXml.SetAttribute("highlight", chkSelectOne_Highlight.Checked.ToString().ToLower());
				if (nodeButtonName == "SELECTONEMODIFIER")
				{
					menuItemXml.SetAttribute("automods", chkSelectOne_AutoMod.Checked.ToString().ToLower());
				}
			}

			selectOneXml.SetAttribute("nextmenu", ddlSelectOne_NextMenu.SelectedMenuId);

			menuItemXml.AppendChild(selectOneXml);

			if (menuItemXml.Attributes["enabled"].Value != "true" && menuItemXml.Attributes["enabled"].Value != "false")
			{
				menuItemXml.Attributes["enabled"].Value = "true";
			}

			Session["menuItemNode"] = menuItemXml;
            SaveMenustoSession(doc);
        }

		protected void btnMenuItemsOk_Click(object sender, EventArgs e)
		{
			//remove any items that have enabled equal to an empty string
			SaveMenuBundleDetails();
			SaveMenuItems();
			HandlePanel(pnlList);
		}

        private int GetEnabledMenuItemsCount(string menuId)
        {
            XDocument menuElements = XDocument.Load(new StringReader(CurrentMenuValues.GetLoadedMenusAsString(false)));
            // Get LTO Menu
            var ltoMenu = (from m in menuElements.Descendants("MENU")
                           where (string)m.Attribute("id") == menuId
                             && m.Attribute("promoteditems") != null && (bool)m.Attribute("promoteditems") == true
                           select m
                          ).FirstOrDefault();
            if (ltoMenu == null)
            {
                return 0;
            }

            // Get menu items
            var menuItems = from menuItem in ltoMenu.Elements("MENUITEM")
                            let buttonType = (string)menuItem.Attribute("buttontype")
                            where (string)menuItem.Attribute("enabled") != "" && (bool)menuItem.Attribute("enabled") == true && buttonType.ToUpper() == "SELECTONE"
                            select new
                            {
                                PosId = (string)menuItem.Element(buttonType).Attribute("posid")
                            };
            var posids = menuItems.Select(x=>x.PosId);

            XDocument docItems = XDocument.Load(new StringReader(CurrentMenuValues.GetLoadedItemsAsString()));
            // Get items
            var itemsCount = (from item in docItems.Descendants("ITEM")
                        where posids.Contains((string)item.Attribute("posid")) && (bool)item.Attribute("enabled") == true
                        select item
                        ).Count();

            return itemsCount;
        }

        private void SaveMenuItems()
        {
            XmlDocument doc = GetLoadedMenus();
            XmlElement menuXml = (XmlElement)doc.DocumentElement.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");

            menuXml?.SetAttribute("sortby", itemSortAttribute.SortBy);
            menuXml?.SetAttribute("sortattribute", itemSortAttribute.GetCurrentAttributeName());

            if (ContinueMenuControls.Visible)
            {
                menuXml.SetAttribute("continuemenu", ddlContinueMenu.SelectedMenuId);
            }
            else
            {
                menuXml.SetAttribute("continuemenu", string.Empty);
            }

            if (panSecondaryMenu.Visible && panNoThanksMenu.Visible)
            {
                menuXml.SetAttribute("nothanksmenu", ddlNoThanksMenu.SelectedMenuId);
            }
            else
            {
                menuXml.SetAttribute("nothanksmenu", string.Empty);
            }


            if (this.GetTemplateAllowsDDMD())
            {
                menuXml.SetAttribute("ddmd", ddlBackgroundDMD.SelectedValue);
            }
            else if(menuXml.Attributes["ddmd"] != null)
            {
                menuXml.RemoveAttributeNode(menuXml.Attributes["ddmd"]);
            }

            //remove empties
            bool wasRemoved = false;
            XmlNodeList menuItemList = menuXml.SelectNodes("./MENUITEM[@enabled='']");
            for (int i = menuItemList.Count - 1; i >= 0; i--)
            {
                wasRemoved = true;
                menuItemList[i].ParentNode.RemoveChild(menuItemList[i]);
            }

            if (wasRemoved)
            {
                //renumber existing
                int count = 1;
                menuItemList = menuXml.SelectNodes("./MENUITEM");
                for (int i = 0; i < menuItemList.Count; i++)
                {
                    ((XmlElement)menuItemList[i]).SetAttribute("buttonnumber", count.ToString());
                    count++;
                }
            }


            SaveMenustoSession(doc);
		}

		protected void btnMenuItemsCancel_Click(object sender, EventArgs e)
		{
			HandlePanel(pnlList);
		}

		protected void ddlButtonType_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlButtonType = (DropDownList)sender;
			GridDataItem oRow = (GridDataItem)ddlButtonType.NamingContainer;
			string buttonNumber = oRow.GetDataKeyValue("buttonnumber").ToString();

			XmlDocument doc = GetLoadedMenus();
            XmlNode parentXml = doc.DocumentElement.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
            XmlElement buttonXml = (XmlElement)parentXml.SelectSingleNode("./MENUITEM[@buttonnumber='" + buttonNumber + "']");
            bool save = true;
            switch (ddlButtonType.SelectedValue)
			{
				case "[CLEAR MENU ITEM]":
                    buttonXml.RemoveAll();
                    buttonXml.SetAttribute("buttonnumber", buttonNumber);
                    buttonXml.SetAttribute("buttontype", GetTemplateDefaultButtonType());
                    buttonXml.SetAttribute("enabled", string.Empty);
					break;
				case "[DELETE MENU ITEM]":
					DeleteMenuItem(buttonNumber, grdMenuItems.MasterTableView.Items.Count);
                    save = false;
					break;
				case "BLANK":
                    buttonXml.RemoveAll();
                    buttonXml.SetAttribute("buttonnumber", buttonNumber);
                    buttonXml.SetAttribute("buttontype", ddlButtonType.SelectedValue);
                    buttonXml.SetAttribute("enabled", "false");
                    break;
				default:
                    buttonXml.RemoveAll();
                    buttonXml.SetAttribute("buttonnumber", buttonNumber);
                    buttonXml.SetAttribute("buttontype", ddlButtonType.SelectedValue);
                    buttonXml.SetAttribute("enabled", string.Empty);
                    break;
			}

            if (save)
            {
                SaveMenustoSession(doc);
            }
            pnlItemEditor.Update();
			grdMenuItems.Rebind();
		}

		protected void btnButtonEditorCancel_Click(object sender, EventArgs e)
		{
			HandlePanel(pnlItemEditor);
			grdMenuItems.Rebind();

			// restore menu item details
			int menuId = int.Parse(ViewState["menuId"].ToString());
			ViewMenuItems(menuId.ToString());
		}

		protected void btnButtonEditorOK_Click(object sender, EventArgs e)
		{
			SaveButtonType(true);
			grdMenuItems.Rebind();

			// restore menu item details
			int menuId = int.Parse(ViewState["menuId"].ToString());
			ViewMenuItems(menuId.ToString());
		}

		protected void ddlMenuBundle_Language_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlLanguage = (DropDownList)sender;
			SaveMenuBundleDetails();
			ViewState["menuBundleLanguageId"] = ddlLanguage.SelectedValue;
			LoadMenuBundleLanguageText(ddlLanguage.SelectedValue);
			grdMenuItems.Rebind();
		}

		protected void ddlMenuButton_Language_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool showMenuDiscount = GetTemplateMenuDiscount();

			DropDownList ddlLanguage = (DropDownList)sender;
			SaveMenuButtonLanguageText(ViewState["menuButtonLanguageId"].ToString());
			if (showMenuDiscount)
			{
				SaveMenuDiscountLanguageText(ViewState["menuButtonLanguageId"].ToString());
			}
			ViewState["menuButtonLanguageId"] = ddlLanguage.SelectedValue;
			LoadMenuButtonLanguageText(ddlLanguage.SelectedValue);
			if (showMenuDiscount)
			{
				LoadMenuDiscountLanguageText(ddlLanguage.SelectedValue);
			}
		}

		protected void rgMenuBundle_Items_ItemCommand(object sender, GridCommandEventArgs e)
		{
			if (e.CommandName == "DeleteItem")
			{
				XmlDocument doc = GetLoadedMenus();
				XmlNode bundleNode = doc.DocumentElement.SelectSingleNode("//MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']/BUNDLE");
				bundleNode.RemoveChild(bundleNode.SelectSingleNode("./ITEM[@posid='" + e.CommandArgument + "']"));
				SaveMenustoSession(doc);
				SaveMenuBundleDetails();
				LoadMenuBundleItems(bundleNode);
			}
		}

		protected void ddlMultiMenuButton_Language_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlLanguage = (DropDownList)sender;
            SaveMultiMenuButtonLanguageText(ViewState["menuButtonLanguageId"].ToString());
            ViewState["menuButtonLanguageId"] = ddlLanguage.SelectedValue;
            LoadMultiMenuButtonLanguageText(ddlLanguage.SelectedValue);
        }

		protected void ddlManyItemsMenuButton_Language_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlLanguage = (DropDownList)sender;
			SaveManyItemsMenuButtonLanguageText(ViewState["menuButtonLanguageId"].ToString());
			ViewState["menuButtonLanguageId"] = ddlLanguage.SelectedValue;
			LoadManyItemsMenuButtonLanguageText(ddlLanguage.SelectedValue);
		}

		protected void ddlSelectModifierPopup_Language_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlLanguage = (DropDownList)sender;
			SaveSelectModifierPopupLanguageText(ViewState["selectModifierPopupLanguageId"].ToString());
			ViewState["selectModifierPopupLanguageId"] = ddlLanguage.SelectedValue;
			LoadSelectModifierPopupLanguageText(ddlLanguage.SelectedValue);
		}

		protected void ddlSelectOther_Language_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlLanguage = (DropDownList)sender;
			SaveSelectOtherLanguageText(ViewState["selectOtherLanguageId"].ToString());
			ViewState["selectOtherLanguageId"] = ddlLanguage.SelectedValue;
			LoadSelectOtherLanguageText(ddlLanguage.SelectedValue);
		}

		protected void rgSelectOther_Items_ItemCommand(object sender, GridCommandEventArgs e)
		{
            if (e.CommandName == RadGrid.ExpandCollapseCommandName && e.Item is GridDataItem)
            {
                var dataItem = e.Item as GridDataItem;

                // rebinding fix situation
                (dataItem.ChildItem.FindControl("ChildRadGrid1") as RadGrid).Rebind();
            }
			if (e.CommandName == "DeleteItem")
			{
				XmlNode oXmlNode;
				XmlNode node;
				oXmlNode = (XmlNode)Session["menuItemNode"];
				node = oXmlNode.SelectSingleNode("./SELECTOTHER");
				node.RemoveChild(node.SelectSingleNode("./SELECTITEM[@posid='" + e.CommandArgument + "']"));
				Session["menuItemNode"] = oXmlNode;
				LoadSelectOtherItems();
			}
		}

		protected void btnAddMenuItem_Click(object sender, EventArgs e)
		{
			AddMenuItem();
			grdMenuItems.Rebind();
		}

		protected void btnCancelEdit_Click(object sender, EventArgs e)
		{
			try
			{
				lblError.Text = "";
				grdMenus.Rebind();
				HandlePanel(pnlList);
			}
			catch (Exception ex)
			{
                HandleError(ex);
				HandlePanel(pnlList);
			}
		}

		protected void btnOK_Click(object sender, EventArgs e)
		{
			try
			{
				SaveMenuDetails();
				HandlePanel(pnlList);
				grdMenus.Rebind();
			}
			catch (Exception ex)
			{
                HandleError(ex);
				HandlePanel(pnlList);
			}
		}

		[WebMethod(true)]
		[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
		public static string CheckPromotedItems(int? currentMenuId)
		{
			XmlDocument doc = CurrentMenuValues.GetLoadedMenus(false);
			XmlElement promotedItemsNode = (XmlElement)doc.DocumentElement.SelectSingleNode("/MENUS/MENU[@promoteditems='true']");
			if (promotedItemsNode != null)
			{
				var promotedItemsMenuId = Convert.ToInt32(promotedItemsNode.GetAttribute("id"));
				if(currentMenuId != promotedItemsMenuId)
                {
					return $"You have already selected {promotedItemsNode.GetAttribute("title")} as your promoted items.";
				}
			}
			return string.Empty;
		}

		protected void chkNoThanksMenu_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                panNoThanksMenu.Visible = chkNoThanksMenu.Checked;
                grdMenuItems.Rebind();

                if (chkNoThanksMenu.Checked)
                {
                    ddlNoThanksMenu.SelectedMenuId = "";
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        bool _eventsLoaded = false;

        protected override void Render(HtmlTextWriter writer)
        {
            base.Render(writer);
        }

        protected override void OnPreInit(EventArgs e)
        {
            base.OnPreInit(e);
        }

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);

			try
			{
				canEditItems = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditItems) == Common.Enumerations.PermissionRights.Full;
				canEnableDisableItem = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EnableDisableItems) == Common.Enumerations.PermissionRights.Full;
                canEditMenuButtons = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditMenuButtons) == Common.Enumerations.PermissionRights.Full;
                canEditItemPrice = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditPrice) == Common.Enumerations.PermissionRights.Full;

                mdMenuDetailsMain.SessionKey = "menuNode";
                menuAssignedTo.SessionKey = "menuNode";
				mdMenuDetailsPopup.SessionKey = "newPopupMenuNode";

				if (!_eventsLoaded)
				{
					mbButtonActions.GetButtonNode += new ButtonActions.GetButtonNodeEvent(mbButtonActions_GetButtonNode);
                    mmbButtonActions.GetButtonNode += new ButtonActions.GetButtonNodeEvent(mbButtonActions_GetButtonNode);
					mibButtonActions.GetButtonNode += new ButtonActions.GetButtonNodeEvent(mbButtonActions_GetButtonNode);

					btnCancelEdit.Click += btnCancelEdit_Click;
					btnMenuPrev.Click += btnMenuPrev_Click;
					btnMenuNext.Click += btnMenuNext_Click;
					btnPreview.Click += btnPreview_Click;
					btnCancel.Click += btnCancel_Click;
					btnSave.Click += btnSave_Click;
					btnPublish.Click += btnPublish_Click;
					btnPopMenuOK.Click += btnPopMenuOK_Click;
					btnButtonEditorPrevious.Click += btnButtonEditorPrevious_Click;
					btnButtonEditorNext.Click += btnButtonEditorNext_Click;
					btnButtonEditorCancel.Click += btnButtonEditorCancel_Click;
					btnAddMenu.Click += btnAddMenu_Click;
					btnAddMenuItem.Click += btnAddMenuItem_Click;
					btnMenuItemsPrev.Click += btnMenuItemsPrev_Click;
					btnMenuItemsNext.Click += btnMenuItemsNext_Click;

					_eventsLoaded = true;
				}

				if (Session["LoadedMenusXml"] == null)
				{
					Response.Redirect("~/Web/MenuManagement/Default.aspx");
				}

				//add confirmations to breadcrumb
				SiteMapPath oSiteMapPath = (SiteMapPath)this.Master.FindControl("SiteMapPath");

				int i = 0;
				while (i < 6)
				{
					SiteMapNodeItem oBreadCrumb = (SiteMapNodeItem)oSiteMapPath.Controls[i];
					oBreadCrumb.Attributes.Add("onclick", "return confirm('Are you sure you want to leave? If you leave any changes you have not saved will be lost.');");
					i += 2;
				}

				//add confirmations to menu
                System.Web.UI.WebControls.Menu oMenu = (System.Web.UI.WebControls.Menu)this.Master.FindControl("menu");
                if (oMenu != null)
                {
                    oMenu.Attributes.Add("onclick", "return confirm('Are you sure you want to leave? If you leave any changes you have not saved will be lost.');");
                }

                if (GetTemplateMenuDiscount())
                {
                    mbMenuDiscountsRow.Visible = true;
                }
                else
                {
                    mbMenuDiscountsRow.Visible = false;
                }

                if (!Page.IsPostBack)
				{
                    HandlePanel(pnlList);

                    DDMDMenuControls.Visible = false;

					ShowAlcoholFlag();

                    try
					{
						SetPreviewImageName(ImagePopUpPreview1, ddlMenuButton_Image.Text);
						SetPreviewImageName(ImagePopUpPreview2, ddlSelectOther_Image.Text);
						SetPreviewImageName(ImagePopUpPreview3, ddlSelectOther_Image.Text);
					}
					catch (Exception ex)
					{
						CatchException(ex);
					}

					NEXTEP.Gateway.Common.Utilities.ControlUtilities.ForceSingleButtonClick(this, btnMenuItemsCancel);
					NEXTEP.Gateway.Common.Utilities.ControlUtilities.ForceSingleButtonClick(this, btnMenuItemsOk);
					NEXTEP.Gateway.Common.Utilities.ControlUtilities.ForceSingleButtonClick(this, btnOK);
					NEXTEP.Gateway.Common.Utilities.ControlUtilities.ForceSingleButtonClick(this, btnButtonEditorOK);

					btnPreview.Visible = CurrentMenuValues.IsPreviewAvailable;

                    Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

                    pnlList.Visible = true;
                    pnlEditor.Visible = false;
                    pnlItemEditor.Visible = false;
                    pnlButtonEditor.Visible = false;

                    if (status.IsLocked)
                    {
                        Locking menuLock = Locking.GetLockByLocationId(LocationId);

                        if (menuLock != null)
                        {
                            if (menuLock.LockedByUser != new Guid(UserId)
                                && DateTime.Now > menuLock.LockedDate)
                            {
                                string message = String.Format(Resources.NotificationMessages.Location_NA_MenuLockedWaiting, menuLock.lockedByUserName);

                                AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, message, status.IsLocked);

                                pnlList.Visible = false;
                                pnlEditor.Visible = false;
                                pnlItemEditor.Visible = false;
                                pnlButtonEditor.Visible = false;
                            }
                        }
                        else
                        {
                            AddNotificationError(Resources.ErrorMessages.Locking_FailedToGetLock);
                        }
                    }
                }
            }
            catch (Exception ex)
			{
				CatchException(ex);
			}

			Session["LoadedSoftKeyXml"] = Session["LoadedMenusXml"].ToString();
		}

		protected override void OnPreRender(EventArgs e)
		{
            try
            {
                ClientScript.RegisterClientScriptBlock(this.GetType(), "ButtonTypeChanged",
				@"<script language='javascript'>
				function Confirmation(dropdownlist, currentValue, previousValue){

						var ddl = document.getElementById(dropdownlist);
						var answer = false;
						switch(currentValue)
						{
							case '[CLEAR MENU ITEM]':
								answer = confirm('Are you sure you want to clear this menu item?');
								break;
							case '[DELETE MENU ITEM]':
								answer = confirm('Are you sure you want to delete this menu item?');
								break;
							default:
								answer = confirm('Are you sure you want to change the button type?');
								break;
						}
						if(answer == false)
						{
							ddl.value = previousValue;
							return false;
						}
						return true;

				}
				</script>");

				try
				{
					XmlNode node = (XmlNode)Session["menuNode"];
					lblMenuInfo.Text = "Menu " + XmlUtility.GetAttributeValue(node, "id") + ": " + XmlUtility.GetAttributeValue(node, "title");
                }
				catch (Exception ex)
				{
					string x = ex.Message;
				}
			}
			catch (Exception ex)
			{
				CatchException(ex);
			}

			base.OnPreRender(e);
		}

		public void HandlePanel(Control showPanel)
		{
			if (showPanel == null)
			{
				showPanel = pnlList;
			}

			try
			{
				MenuProg.AssociatedUpdatePanelID = showPanel.ID;

				pnlEditor.Visible = false;

				pnlButtonEditor.Visible = false;
				pnlItemEditor.Visible = false;
				pnlList.Visible = false;
				pnlSelectNE.Visible = false;
				pnlSelectNE.Visible = false;

				showPanel.Visible = true;


				ShowAlcoholFlag();
			}
			catch (Exception ex)
			{
				CatchException(ex);
			}
		}

		protected void btnAddMenu_Click(object sender, EventArgs e)
		{
			ViewState["menuId"] = null;
			HandlePanel(pnlEditor);
			PopulateNode();
			LoadEditor();
		}

		protected void btnPreview_Click(object sender, EventArgs e)
		{
            Common.API.Locations loc = Common.API.Locations.GetLocation(Session["LocationId"].ToString());
			Preview.Utility.SetCurrentPreviewSettings(loc.CompanyIdentifier, loc.Theme.ThemeName, loc.LocationIdentifier);
            ClientScript.RegisterStartupScript(this.GetType(), "ShowPreview", "PreviewMenu();", true);
		}

		protected void btnCancel_Click(object sender, EventArgs e)
		{
			Session["LoadedMenusXml"] = Session["SavedMenusXml"];
            Session["LoadedMenusXml_Doc"] = null;

            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
		}

		protected void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (IsReadOnly) return;

				CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true,false);

				Response.Redirect("~/Web/MenuManagement/Menu.aspx");
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnPublish_Click(object sender, EventArgs e)
		{
			try
			{
				if (IsReadOnly) return;

				CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true,false);

				Response.Redirect("~/Web/MenuManagement/Publish.aspx");
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdMenus_PreRender(object sender, EventArgs e)
		{
			XmlDocument systemDoc = new XmlDocument();
			if (Session["LoadedSystemXml"] != null && Session["LoadedSystemXml"].ToString().Length > 0)
			{
				systemDoc.LoadXml(Session["LoadedSystemXml"].ToString());
            } 
			else
            {
				string systemXml = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, CurrentLocation).GetConfiguration();
				systemDoc.LoadXml(systemXml);
			}

			string thirdPartySyncType = systemDoc.DocumentElement.GetAttribute("thirdpartysynctype");
			SynchronizationType syncType;
			bool parsedEnum = Enum.TryParse(thirdPartySyncType, out syncType);

			ThirdPartyMenuSyncSettings thirdPartySyncSettings = new ThirdPartyMenuSyncSettings(CompanyId, CurrentLocation.LocationId);

			if (parsedEnum && syncType == SynchronizationType.XenialXmeFullMenuSync && thirdPartySyncSettings.EnableMenuIntegration)
			{
				grdMenus.Visible = false;
				btnAddMenu.Visible = false;
				btnPreview.Visible = false;
				btnSave.Visible = false;
				btnPublish.Visible = false;
				pnlXenialMenuSyncMsg.Visible = true;
				btnCancel.OnClientClick = "";
				return;
			}

            XmlDocument menusXml = GetLoadedMenus();

			foreach (GridItem item in grdMenus.MasterTableView.Items)
			{
				GridDataItem current = item as GridDataItem;

				string id = current.GetDataKeyValue("id").ToString();

				LinkButton itemsButton = (LinkButton)current.FindControl("lnkEditItems");
                itemsButton.Enabled = TemplatePopulated(id, menusXml);

                LinkButton lnkEditMenu = (LinkButton)current.FindControl("lnkEditMenu");

                //enable or disable remove button
                ImageButton oDeleteButton = (ImageButton)current.FindControl("btnRemoveMenu");
                LinkButton copyButton = (LinkButton)current.FindControl("lnkCopy");

                if (ExistsInMenuItems(id) || ExistsInMenu(id) )
				{
					oDeleteButton.Visible = false;
					oDeleteButton.Enabled = false;
				}
				else
				{
					oDeleteButton.Enabled = true;
					oDeleteButton.OnClientClick = "return confirm('Are you sure you want to delete this menu?');";
				}

                if (!canEditItems)
                {
                    oDeleteButton.Enabled = false;
                    oDeleteButton.Visible = false;
                    copyButton.Enabled = false;
                    copyButton.Visible = false;
                    lnkEditMenu.Enabled = false;
                    lnkEditMenu.Visible = false;
                }
            }
		}

		protected void txtMaxQuantity_TextChanged(object sender, EventArgs e)
		{
			TextBox txtMaxQuantity = (TextBox)sender;
			XmlDocument doc = GetLoadedMenus();
            XmlElement root = doc.DocumentElement;
			XmlNode node = root.SelectSingleNode("//MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
			if (node.Attributes["maxquantity"] == null)
			{
				XmlAttribute includeQuantityAttr = doc.CreateAttribute("maxquantity");
				includeQuantityAttr.Value = txtMaxQuantity.Text;
				node.Attributes.Append(includeQuantityAttr);
			}
			else
			{
				node.Attributes["maxquantity"].Value = txtMaxQuantity.Text;
			}
            SaveMenustoSession(doc);
        }

		protected void txtMinQuantity_TextChanged(object sender, EventArgs e)
		{
			TextBox txtMinQuantity = (TextBox)sender;
			XmlDocument doc = GetLoadedMenus();
            XmlElement root = doc.DocumentElement;
			XmlNode node = root.SelectSingleNode("//MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
			if (node.Attributes["incquantity"] == null)
			{
				XmlAttribute includeQuantityAttr = doc.CreateAttribute("incquantity");
				includeQuantityAttr.Value = txtMinQuantity.Text;
				node.Attributes.Append(includeQuantityAttr);
			}
			else
			{
				node.Attributes["incquantity"].Value = txtMinQuantity.Text;
			}
            SaveMenustoSession(doc);
		}

		private void SetPreviewImageName(WebControls.ImagePopUpPreview PopUpName, string ImageName)
		{
			PopUpName.ImageName = ImageName;
		}

		private void LoadContinueMenu()
		{
            bool isUpsell = false;

            //don't waste time if parent is not visible
            if (!pnlItemEditor.Visible)
			{
				return;
			}
            //Session["LoadedMenusXml_Doc"] = null;
            //find out how many buttons we have by looping through each row
            XmlDocument doc = GetLoadedMenus();

			if (ViewState["menuId"] != null)
			{
                string menuId = ViewState["menuId"].ToString();

                XmlElement parentMenuXml = (XmlElement)doc.DocumentElement.SelectSingleNode("/MENUS/MENU[@id='" + menuId + "']");

                chkNoThanksMenu.Checked = false;

                panNoThanksMenu.Visible = false;
                panSecondaryMenu.Visible = false;
                ContinueMenuControls.Visible = false;

                if (parentMenuXml != null && GetTemplateContinueMenu())
                {
                    isUpsell = (parentMenuXml.GetAttribute("upsell") == "true") ? true : false;

                    //find continue menu and don't show current in the list...
                    ddlContinueMenu.RemoveMenu(menuId);
                    ddlContinueMenu.SelectedMenuId = parentMenuXml.GetAttribute("continuemenu");
                    ContinueMenuControls.Visible = true;

                    if (isUpsell)
                    {
                        panSecondaryMenu.Visible = true;

                        string noThanksMenu = parentMenuXml.GetAttribute("nothanksmenu");

                        ddlNoThanksMenu.RemoveMenu(menuId);

                        if (noThanksMenu.Length > 0)
                        {
                            chkNoThanksMenu.Checked = true;
                            panNoThanksMenu.Visible = true;
                            ddlNoThanksMenu.SelectedMenuId = noThanksMenu;
                        }
                        else
                        {
                            ddlNoThanksMenu.LoadEmptyRow = true;
                            ddlNoThanksMenu.SelectedMenuId = "";
                        }
                    }
                }
			}
		}

		private void CopyMenu()
		{
			XmlDocument doc = new XmlDocument();

			XmlElement node;
			XmlElement oNewNode;
			node = (XmlElement)Session["menuNode"];

			oNewNode = (XmlElement)node.Clone();
            oNewNode.SetAttribute("id", string.Empty); //set to empty to take the next id
            oNewNode.SetAttribute("tag", string.Empty); 

            // Set this equal to the new menu id
            ViewState["menuId"] = null; // menuID;

			if (node.Attributes["title"] != null)
			{
				oNewNode.Attributes["title"].Value = "Copy of " + node.Attributes["title"].Value;
			}
			else
			{
				oNewNode.Attributes["title"].Value = "Copy of menu";
			}

			// Add the new node
			Session["menuNode"] = oNewNode;
		}

		protected void ddlMenuBundle_Image_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlImage = (DropDownList)sender;
			if (ddlImage.SelectedValue == "-1")
			{
				LoadImages(ddlImage, (ddlImage.SelectedItem.Text.StartsWith("View Shared")));
			}
			SelectItemOrEmpty(ddlImage, ddlImage.SelectedItem);
			SetPreviewImageName(ddlMenuBundle_ImagePreview, ddlImage.Text);

			SaveMenuBundleDetails();
		}

		protected void ddlMenuButton_Image_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlImage = (DropDownList)sender;
			if (ddlImage.SelectedValue == "-1")
			{
				LoadImages(ddlImage, (ddlImage.SelectedItem.Text.StartsWith("View Shared")));
			}
            SelectItemOrEmpty(ddlImage, ddlImage.SelectedItem);

            SetPreviewImageName(ImagePopUpPreview1, ddlImage.Text);
		}

        protected void ddlMultiMenuButton_Image_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlImage = (DropDownList)sender;
            if (ddlImage.SelectedValue == "-1")
            {
                LoadImages(ddlImage, (ddlImage.SelectedItem.Text.StartsWith("View Shared")));
            }
            SelectItemOrEmpty(ddlImage, ddlImage.SelectedItem);
            SetPreviewImageName(ImagePopUpPreview4, ddlImage.Text);
        }

		protected void ddlManyItemsMenuButton_Image_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlImage = (DropDownList)sender;
			if (ddlImage.SelectedValue == "-1")
			{
				LoadImages(ddlImage, (ddlImage.SelectedItem.Text.StartsWith("View Shared")));
			}
			SelectItemOrEmpty(ddlImage, ddlImage.SelectedItem);
			SetPreviewImageName(ImagePopUpPreview5, ddlImage.Text);
		}

		protected void ddlSelectOther_Image_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlImage = (DropDownList)sender;
			if (ddlImage.SelectedValue == "-1")
			{
				LoadImages(ddlImage, (ddlImage.SelectedItem.Text.StartsWith("View Shared")));
			}
            SelectItemOrEmpty(ddlImage, ddlImage.SelectedItem);
            SetPreviewImageName(ImagePopUpPreview2, ddlImage.Text);
		}

		protected void ddlSelectModifierPopup_Image_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlImage = (DropDownList)sender;
			if (ddlImage.SelectedValue == "-1")
			{
				LoadImages(ddlImage, (ddlImage.SelectedItem.Text.StartsWith("View Shared")));
			}
            SelectItemOrEmpty(ddlImage, ddlImage.SelectedItem);
            SetPreviewImageName(ImagePopUpPreview3, ddlImage.Text);
		}

        protected void menuButton_bgImage_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList dropDownList = (DropDownList) sender;
            if (dropDownList.SelectedValue == "-1")
            {
                LoadImages(dropDownList, (dropDownList.SelectedItem.Text.StartsWith("View Shared")));
            }
            SelectItemOrEmpty(dropDownList, dropDownList.SelectedItem, false);
            SetPreviewImageName(menuButton_bgImagePopUpPreview, dropDownList.Text);
        }

        private void CatchException(Exception ex)
		{
            base.HandleError(ex);
			throw new Exception(ex.Message);
		}


		protected void btnQuickSort_Click(object sender, EventArgs e)
		{
			QuickSort();
			grdMenuItems.Rebind();
		}

		private void ShowAlcoholFlag()
		{
            pnlAlcoholFlag.Visible = Common.API.Collections.MenusXml.AreAnyAlcoholFlagsTrue(GetLoadedMenus(), ItemsXml);

			if (pnlAlcoholFlag.Visible)
			{
				XmlElement menusNode = (XmlElement)GetLoadedMenus().SelectSingleNode("/MENUS");
				SetAlcoholFlag(menusNode, lnkEnableAlcohol);
			}
		}

		protected void lnkEnableAlcohol_Click(object sender, ImageClickEventArgs e)
		{
            XmlDocument doc = GetLoadedMenus();
			XmlElement menusNode = (XmlElement)doc.SelectSingleNode("/MENUS");

            if (menusNode.GetAttribute("alcoholflag") == "true")
			{
				menusNode.SetAttribute("alcoholflag", "false");
			}
			else
			{
				menusNode.SetAttribute("alcoholflag", "true");
			}

			SetAlcoholFlag(menusNode, lnkEnableAlcohol);
            SaveMenustoSession(doc);
        }

		protected void btnPopMenuOK_Click(object sender, EventArgs e)
		{
			//save the menu menu node, update the dropdown, and select the menu in the dropdown.
			try
			{
                int count = GetCurrentMenuCount() + 1;
				mdMenuDetailsPopup.SaveLanguageText();
				mdMenuDetailsPopup.SaveUpSellItem();
				mdMenuDetailsPopup.SaveDetails(true, count);

                XmlDocument docMenus = GetLoadedMenus();
				SaveNewMenuDetailsToXml(docMenus);
                SaveMenustoSession(docMenus);

                XmlNode node = (XmlNode)Session["menuItemNode"];
				XmlDocument docMenusItems = node.OwnerDocument;
				SaveNewMenuDetailsToXml(docMenusItems);
				SaveMenustoSession(docMenusItems);

                grdMenus.Rebind();

                ddlMenuButton_NextMenu.SelectedMenuId = count.ToString();
                ddlSelectModifierPopup_NextMenu.SelectedMenuId =count.ToString();
                ddlSelectOne_NextMenu.SelectedMenuId = count.ToString();

				//hide the popup now
				pnlPopupMenuContainer.Visible = false;
			}
			catch (Exception ex)
			{
                base.HandleError(ex);
			}
		}

		private void SaveNewMenuDetailsToXml(XmlDocument doc)
		{
			XmlElement root = doc.DocumentElement;

			XmlNode newNode = doc.ImportNode((XmlNode)Session["newPopupMenuNode"], true);
			root.AppendChild(newNode);
		}

		private void SetPrevNextStateForButtonTypes()
		{
			int menuItemId = int.Parse(ViewState["menuItemId"].ToString());

			btnButtonEditorPrevious.Enabled = (menuItemId > 1);
			btnButtonEditorNext.Enabled = (menuItemId < grdMenuItems.MasterTableView.Items.Count);
			lblButtonPageNumber.Text = menuItemId + " of " + grdMenuItems.MasterTableView.Items.Count;
		}

		protected void btnButtonEditorPrevious_Click(object sender, EventArgs e)
		{
			if (SaveButtonType(false))
			{
				//move to the prior record on save.
				int menuItemId = int.Parse(ViewState["menuItemId"].ToString());

				if (menuItemId > 0)
				{
					menuItemId--;
				}
				else
				{
					lblButtonEditorError.Text = "At First Record.";
				}

				ViewState["menuItemId"] = menuItemId;

				PopulateMenuItemNode();
				HandlePanel(pnlButtonEditor);
				HandleButtonType();
			}
		}

		protected void btnButtonEditorNext_Click(object sender, EventArgs e)
		{
			if (SaveButtonType(false))
			{
				//move to the next record on save.
				int menuItemId = int.Parse(ViewState["menuItemId"].ToString());

				if (menuItemId < grdMenuItems.MasterTableView.Items.Count)
				{
					menuItemId++;
				}
				else
				{
					lblButtonEditorError.Text = "At Last Record.";
				}

				ViewState["menuItemId"] = menuItemId;

				PopulateMenuItemNode();
				HandlePanel(pnlButtonEditor);
				HandleButtonType();
			}
		}

		protected void btnMenuItemsPrev_Click(object sender, EventArgs e)
		{
			try
			{
				SaveMenuBundleDetails();
				SaveMenuItems();

				//move to the prior record on save.
				int menuId = int.Parse(ViewState["menuId"].ToString());

				if (menuId > 0)
				{
					menuId--;
				}
				ViewMenuItems(menuId.ToString());
			}
			catch (Exception ex)
			{
                HandleError(ex);
			}
		}

		protected void btnMenuItemsNext_Click(object sender, EventArgs e)
		{
			try
			{
				SaveMenuBundleDetails();
				SaveMenuItems();

				//move to the next record on save.
				int menuId = int.Parse(ViewState["menuId"].ToString());

				if (menuId < grdMenus.Items.Count)
				{
					menuId++;
				}
				ViewMenuItems(menuId.ToString());
			}
			catch (Exception ex)
			{
				HandleError(ex);
			}
		}

		protected void btnMenuPrev_Click(object sender, EventArgs e)
		{
			try
			{
				SaveMenuDetails();

				//move to the prior record on save.
				int menuId = int.Parse(ViewState["menuId"].ToString());

				if (menuId > 0)
				{
					menuId--;
				}
				ViewState["menuId"] = menuId;

				HandlePanel(pnlEditor);
				PopulateNode();
				LoadEditor();
				grdMenuItems.Rebind();
			}
			catch (Exception ex)
			{
                HandleError(ex);
			}
		}

		protected void btnMenuNext_Click(object sender, EventArgs e)
		{
			try
			{
				SaveMenuDetails();

				//move to the next record on save.
				int menuId = int.Parse(ViewState["menuId"].ToString());

				if (menuId < grdMenus.Items.Count)
				{
					menuId++;
				}
				ViewState["menuId"] = menuId;

				HandlePanel(pnlEditor);
				PopulateNode();
				LoadEditor();
			}
			catch (Exception ex)
			{
                HandleError(ex);
			}
		}

		private void SaveMenuDetails()
		{
			if (Session["menuNode"] != null)
			{

				mdMenuDetailsMain.SaveLanguageText();
				mdMenuDetailsMain.SaveUpSellItem();
                mdMenuDetailsMain.SaveDetails((ViewState["menuId"] == null), GetCurrentMenuCount() + 1);

				XmlDocument doc  = GetLoadedMenus();
				XmlElement root = doc.DocumentElement;

				if (Session["menuNode"] != null)
				{
					if (ViewState["menuId"] != null)
					{
						XmlNode oldNode = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
						XmlNode newNode = doc.ImportNode((XmlNode)Session["menuNode"], true);
						root.ReplaceChild(newNode, oldNode);
					}
					else
					{
						XmlNode newNode = doc.ImportNode((XmlNode)Session["menuNode"], true);
						root.AppendChild(newNode);
					}
                    SaveMenustoSession(doc);
				}
			}
		}

		private void SaveMenuBundleDetails()
		{
			if (divMenuBundle.Visible)
			{
				XmlDocument doc = GetLoadedMenus();
				XmlNode bundleNode = doc.DocumentElement.SelectSingleNode("//MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']/BUNDLE");
				bundleNode.Attributes["enabled"].Value = chkMenuBundle_Enabled.Checked.ToString().ToLower();

				XmlElement textNode = (XmlElement)bundleNode.SelectSingleNode("./TEXT[@languageid='" + ViewState["menuBundleLanguageId"].ToString() + "']");
				if (textNode == null)
				{
					//if node doesn't exist create it
					textNode = doc.CreateElement("TEXT");
					textNode.SetAttribute("languageid", ViewState["menuBundleLanguageId"].ToString());
					bundleNode.AppendChild(textNode);
				}
				textNode.SetAttribute("text", txtMenuBundle_Text.Text);
				textNode.SetAttribute("description", txtMenuBundle_Description.Text);

				bundleNode.Attributes["image"].Value = ddlMenuBundle_Image.SelectedValue;
				bundleNode.Attributes["alcoholflag"].Value = chkMenuBundle_Alcohol.Checked.ToString().ToLower();
				bundleNode.Attributes["daypart"].Value = ddlMenuBundle_DayPart.SelectedValue;
				SaveMenustoSession(doc);
			}
		}

		private void SetPrevNextStateForMenus()
		{
			try
			{
				if (ViewState["menuId"] == null || ViewState["menuId"].ToString().Length == 0)
				{
					btnMenuPrev.Visible = false;
					btnMenuNext.Visible = false;
					lblMenuPageNumber.Visible = false;
				}
				else
				{
					btnMenuPrev.Visible = true;
					btnMenuNext.Visible = true;
					lblMenuPageNumber.Visible = true;

					int menuId = int.Parse(ViewState["menuId"].ToString());

					btnMenuPrev.Enabled = (menuId > 1);
					btnMenuNext.Enabled = (menuId < grdMenus.Items.Count);
					lblMenuPageNumber.Text = menuId + " of " + grdMenus.Items.Count;
				}
			}
			catch (Exception ex)
			{
				btnMenuPrev.Visible = false;
				btnMenuNext.Visible = false;
				lblMenuPageNumber.Visible = false;

                base.HandleError(ex);
			}
		}

		protected void grdMenus_OnItemDataBound(object sender, GridItemEventArgs e)
		{
			try
			{
				if (e.Item is GridDataItem)
				{

					GridDataItem dataItem = e.Item as GridDataItem;
					string postBackUrl = GetPostBackURL(dataItem.GetDataKeyValue("id").ToString());

					//dataItem.GetDataKeyValue
					LinkButton editMenu = (LinkButton)e.Item.FindControl("lnkEditMenu");
					editMenu.PostBackUrl = postBackUrl;

					LinkButton editMenuItems = (LinkButton)e.Item.FindControl("lnkEditItems");
					editMenuItems.PostBackUrl = postBackUrl;

					LinkButton copyMenu = (LinkButton)e.Item.FindControl("lnkCopy");
					copyMenu.PostBackUrl = postBackUrl;

					ImageButton deleteMenu = (ImageButton)e.Item.FindControl("btnRemoveMenu");
					deleteMenu.PostBackUrl = postBackUrl;
                }
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		private string GetPostBackURL(string id)
		{
			try
			{
				StringBuilder postback = new StringBuilder();
				postback.Append(MENU_POSTBACK_URL);
				postback.Append(id);
				return postback.ToString();
			}
			catch (Exception ex)
			{
				HandleException(ex);
				return string.Empty;
			}
		}

		protected void grdMenuItems_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
            try
            {
                grdMenuItems.DataSource = NEXTEP.Gateway.Common.API.Collections.MenusXml.GetMenuItems(GetLoadedMenusAsString(),
                    CurrentMenuValues.GetLoadedItemsAsString(), ViewState["menuId"].ToString());
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

		protected void grdMenus_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
            try
            {
                grdMenus.DataSource = Common.API.Collections.MenusXml.GetMenus(GetLoadedMenusAsString());
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
		}

		protected void grdMenus_OnRowDrop(object sender, GridDragDropEventArgs e)
		{
			try
			{
				GridDataItem dest = e.DestDataItem;
				if (dest == null)
				{
					return;
				}

				GridDataItem source = e.DraggedItems[0];

				int destinationId = (int)dest.GetDataKeyValue("id");
				int sourceId = (int)source.GetDataKeyValue("id");

				bool moveAbove = (e.DropPosition == GridItemDropPosition.Above);

				MoveMenuToPosition(sourceId, destinationId, moveAbove);
				grdMenus.Rebind();
			}

			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		private void SetPrevNextStateForMenuItems()
		{
			try
			{
				if (ViewState["menuId"] == null || ViewState["menuId"].ToString().Length == 0)
				{
					btnMenuItemsPrev.Visible = false;
					btnMenuItemsNext.Visible = false;
					lblMenuItemsPageNumber.Visible = false;
				}
				else
				{
					btnMenuItemsPrev.Visible = true;
					btnMenuItemsNext.Visible = true;
					lblMenuItemsPageNumber.Visible = true;

					int menuId = int.Parse(ViewState["menuId"].ToString());

					btnMenuItemsPrev.Enabled = (menuId > 1);
					btnMenuItemsNext.Enabled = (menuId < grdMenus.Items.Count);
				   lblMenuItemsPageNumber.Text = menuId + " of " + grdMenus.Items.Count;
				}
			}
			catch (Exception ex)
			{
				btnMenuItemsPrev.Visible = false;
				btnMenuItemsNext.Visible = false;
				lblMenuItemsPageNumber.Visible = false;
                base.HandleError(ex);
			}
		}

        public override void ShowAddMenuPopup()
        {
            mdMenuDetailsPopup.InitMenu(true);
            pnlPopupMenuContainer.Visible = true;
            mpeAddMenuPopup.Show();
        }

        protected void itemPrompt_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            SetPriceLevel((Control)sender, e.Value);
            LoadButtonTextLabel((Control)sender, e.Value);
		}

        private void LoadButtonTextLabel(Control itemPrompt, string selectedPOSID)
        {
            switch (itemPrompt.ID)
            {
                case "ddlSelectOne_Item":
                    {
                        lblbtSelectOneButtonText.Text = GetButtonTextByPosId(selectedPOSID);
                        break;
                    }
                case "ddlSelectNLN_NoneItem":
                    {
                        lblSelectNLN_NoneItemButtonText.Text = GetButtonTextByPosId(selectedPOSID);
                        break;
                    }
                case "ddlSelectNLN_LessItem":
                    {
                        lblSelectNLN_LessItemButtonText.Text = GetButtonTextByPosId(selectedPOSID);
                        break;
                    }
                case "ddlSelectNLN_NormalItem":
                    {
                        lblSelectNLN_NormalItemButtonText.Text = GetButtonTextByPosId(selectedPOSID);
                        break;
                    }
                case "ddSelectNND_NoneItem":
                    {
                        lbl_NND_NoneItem_ButtonText.Text = GetButtonTextByPosId(selectedPOSID);
                        break;
                    }
                case "ddSelectNND_NormalItem":
                    {
                        lbl_NND_NormalItem_ButtonText.Text = GetButtonTextByPosId(selectedPOSID);
                        break;
                    }
                case "ddSelectNND_DoubleItem":
                    {
                        lbl_NND_DoubleItem_ButtonText.Text = GetButtonTextByPosId(selectedPOSID);
                        break;
                    }
            }
        }

        private string GetButtonTextByPosId(string posId)
        {
            string buttonText = "";
            if (posId != null && posId.Length > 0)
            {
                string posid = posId;
                XmlDocument _itemsDoc = ItemsXml;
                XmlElement itemsEle = _itemsDoc.DocumentElement;
                XmlElement itemXml = (XmlElement)itemsEle.SelectSingleNode("./ITEM[@posid='" + posid + "']");
				if (itemXml != null)
                {
					XmlElement textNode = (XmlElement)itemXml.SelectSingleNode("TEXT");
					XmlElement buttonTextNode = (XmlElement)textNode.SelectSingleNode("BUTTONTEXT");
					buttonText = buttonTextNode.GetAttribute("buttontext");
				}
                else
                {
					buttonText = "ITEM NOT FOUND";
					Logger.Publish(Log.LogLevel.Informational, $"Menus.aspx.cs - GetButtonTextByPosId - The item was not found in the itemsXml, POSID: {posId}, Location: {CurrentLocation.LocationIdentifier}");
				}
            }
            return buttonText;
        }


        protected void chkSelectOne_Filter_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				selectOneFilters.Show(chkSelectOne_Filter.Checked, null, null);
                trSelectOne_SelectItem.Visible = !chkSelectOne_Filter.Checked;

				if (chkSelectOne_Filter.Checked)
                {
					trSelectOne_AutoMod.Visible = false;
					chkSelectOne_AutoMod.Checked = false;
				}
				else
                {
					if (Modules.GetDataBaseTypeByCompanyIdentifier(CurrentCompany.CompanyIdentifier) != Modules.DataBaseType.Deli)
					{
						trSelectOne_AutoMod.Visible = true;
					}
				}
            }
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
            btnSave.Visible = rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly;
			btnPublish.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
            bool canEditItems = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditItems) == Common.Enumerations.PermissionRights.Full;
            bool canEnableDisableItem = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EnableDisableItems) == Common.Enumerations.PermissionRights.Full;
            bool canEditMenuButtons = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditMenuButtons) == Common.Enumerations.PermissionRights.Full;
            bool canEditItemPrice = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditPrice) == Common.Enumerations.PermissionRights.Full;

            if (!CurrentUser.IsNEXTEPUser)
            {
                btnDeleteAll.Visible = false;
            }
            else if (CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_DeleteAllMenuItems) == Common.Enumerations.PermissionRights.None)
            {
                btnDeleteAll.Visible = false;
            }
            if (!canEditItems && !canEnableDisableItem && !canEditItemPrice)
            {
                btnSave.Visible = false;
            }
            if (!canEditItems)
            {
                pnlEditorContainer.Enabled = false;

                btnAddMenu.Visible = false;
                btnAddMenuItem.Visible = false;
                btnButtonEditorOK.Visible = false;
                btnMenuItemsOk.Visible = false;
            }
        }

		protected XmlElement mbButtonActions_GetButtonNode()
		{
			try
			{
				XmlNode node = (XmlNode)Session["menuItemNode"];
				string nodeButtonName = node.Attributes["buttontype"].Value;
				XmlElement buttonNode = (XmlElement)node.SelectSingleNode("./" + nodeButtonName);
				return buttonNode;
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}

			return null;
		}

		protected void EditMenu(object sender, EventArgs e)
		{
			try
			{
				LinkButton link = sender as LinkButton;

				ViewState["menuId"] = link.CommandArgument;
				HandlePanel(pnlEditor);
				PopulateNode();
				LoadEditor();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void EditItems(object sender, EventArgs e)
		{
			try
			{
				LinkButton link = sender as LinkButton;
				ViewMenuItems(link.CommandArgument);
				grdMenuItems.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void CopyMenu(object sender, EventArgs e)
		{
			try
			{
				LinkButton link = sender as LinkButton;
				ViewState["menuId"] = link.CommandArgument;
				PopulateNode();
				CopyMenu();
				HandlePanel(pnlEditor);
				LoadEditor();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void RemoveMenu(object sender, EventArgs e)
		{
			try
			{
				ImageButton button = sender as ImageButton;
				RemoveMenu(button.CommandArgument);
				grdMenus.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdMenuItems_OnItemDataBound(object sender, GridItemEventArgs e)
		{
			try
			{
				if (e.Item is GridDataItem)
				{
					GridDataItem dataItem = e.Item as GridDataItem;
					Grid.SetButtonTypeProperties(dataItem, GetTemplateDefaultButtonType, canEditItems);
                    Grid.SetEnableButtonProperties(dataItem, canEnableDisableItem);
                    Grid.SetEditButtonProperties(dataItem, canEditMenuButtons);
                }
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdMenuItems_OnRowDrop(object sender, GridDragDropEventArgs e)
		{
			try
			{
				GridDataItem dest = e.DestDataItem;
				if (dest == null)
				{
					grdMenuItems.Rebind();
					return;
				}

				GridDataItem source = e.DraggedItems[0];

				bool moveAbove = (e.DropPosition == GridItemDropPosition.Above);

				int destinationId = (int)dest.GetDataKeyValue("buttonnumber");
				int sourceId = (int)source.GetDataKeyValue("buttonnumber");

				Grid.MoveMenuToPosition(sourceId, destinationId, moveAbove, MoveMenuItemUp, MoveMenuItemDown);

				grdMenuItems.Rebind();
			}

			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void lnkEnable_Click(object sender, EventArgs e)
		{
			try
			{
				ImageButton button = sender as ImageButton;
				EditMenuItemEnabled(button.CommandArgument);
				grdMenuItems.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void lnkEditMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				LinkButton link = sender as LinkButton;
				ViewState["menuItemId"] = link.CommandArgument.ToString();
				// save the bundle changes
				SaveMenuBundleDetails();

				PopulateMenuItemNode();
				HandlePanel(pnlButtonEditor);
				HandleButtonType();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

        protected void MultiMenuSelectOneGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            MultiMenuSelectOneGrid.DataSource = GetMultiMenuSelectOneChildren();
        }

        private DataTable GetMultiMenuSelectOneChildren()
        {
            DataTable MultiMenuSelectOneChildren = new DataTable();
            MultiMenuSelectOneChildren.Columns.Add("buttonnumber");
            MultiMenuSelectOneChildren.Columns.Add("posid");
            MultiMenuSelectOneChildren.Columns.Add("pricelevel");
            MultiMenuSelectOneChildren.Columns.Add("showpriceflag");
            MultiMenuSelectOneChildren.Columns.Add("nextmenu");
            try
            {
                XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];
                XmlElement multiMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MULTIMENUBUTTON");

                int counter = 1;
                if (multiMenuXml.SelectNodes("./MENUITEM/SELECTONE").Count > 0)
                {
                    XmlNodeList relevantNodes = multiMenuXml.SelectNodes("./MENUITEM/SELECTONE");
                    foreach (XmlElement selectOne in relevantNodes)
                    {
                        DataRow SelectOneChildProperties = MultiMenuSelectOneChildren.NewRow();
                        SelectOneChildProperties["buttonnumber"] = selectOne.ParentNode.Attributes["buttonnumber"].Value;
                        SelectOneChildProperties["posid"] = selectOne.Attributes["posid"].Value;
                        SelectOneChildProperties["pricelevel"] = selectOne.Attributes["pricelevel"].Value;
                        SelectOneChildProperties["showpriceflag"] = selectOne.Attributes["showpriceflag"].Value;
                        SelectOneChildProperties["nextmenu"] = selectOne.Attributes["nextmenu"].Value;
                        MultiMenuSelectOneChildren.Rows.Add(SelectOneChildProperties);
                        counter = counter++;
                    }
                }
            }
            catch (Exception ex)
            {
                AddNotificationError(ex.ToString());
            }
            return MultiMenuSelectOneChildren;
        }

        private XmlNode GetMultiMenuSelectOneChild(string buttonNumber)
        {
            XmlNode selectOneChild = null;
            try
            {
                XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];
                XmlElement multiMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MULTIMENUBUTTON");
                selectOneChild = multiMenuXml.SelectSingleNode("./MENUITEM[@buttonnumber='" + buttonNumber + "']");
            }
            catch (Exception ex)
            {
                AddNotificationError(ex.ToString());
            }
            return selectOneChild;
        }

        protected void MultiMenuSelectOneGrid_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];
                XmlElement multiMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MULTIMENUBUTTON");

                GridEditableItem editedItem = e.Item as GridEditableItem;
                MultiMenuSelectOneProperties userControl = (MultiMenuSelectOneProperties)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                XmlElement menuItemEle = multiMenuXml.OwnerDocument.CreateElement("MENUITEM");
                menuItemEle.SetAttribute("buttontype", "SELECTONE");
                menuItemEle.SetAttribute("buttonnumber", ((multiMenuXml.SelectNodes("./MENUITEM/SELECTONE").Count) + 1).ToString());
                menuItemEle.SetAttribute("enabled", "true");
                XmlElement selectOneEle = multiMenuXml.OwnerDocument.CreateElement("SELECTONE");
                selectOneEle.SetAttribute("posid", userControl.SelectedItemPOSId);
                selectOneEle.SetAttribute("pricelevel", userControl.PriceLevel);
                selectOneEle.SetAttribute("showpriceflag", userControl.GetShowPriceValue);
                selectOneEle.SetAttribute("nextmenu", userControl.NextMenuId);

                menuItemEle.AppendChild(selectOneEle);
                multiMenuXml.AppendChild(menuItemEle);
                GetMultiMenuSelectOneChildren();
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }
        }

        protected void MultiMenuSelectOneGrid_RowDrop(object sender, GridDragDropEventArgs e)
        {
            XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];
            XmlElement multiMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MULTIMENUBUTTON");

            GridDataItem source = e.DraggedItems[0];
            GridDataItem dest = e.DestDataItem;
            if (dest == null)
            {
                return;
            }

            bool moveAbove = (e.DropPosition == GridItemDropPosition.Above);
            if (moveAbove)
            {
                XmlNode ExistsAtDestination = multiMenuXml.SelectSingleNode("./MENUITEM[@buttontype='SELECTONE'][@buttonnumber='" + dest.GetDataKeyValue("buttonnumber").ToString() + "']");
                XmlNode NodeBeingMoved = multiMenuXml.SelectSingleNode("./MENUITEM[@buttontype='SELECTONE'][@buttonnumber='" + source.GetDataKeyValue("buttonnumber").ToString() + "']");
                multiMenuXml.InsertBefore(NodeBeingMoved, ExistsAtDestination);
            }
            else if (!moveAbove)
            {
                XmlNode ExistsAtDestination = multiMenuXml.SelectSingleNode("./MENUITEM[@buttontype='SELECTONE'][@buttonnumber='" + dest.GetDataKeyValue("buttonnumber").ToString() + "']");
                XmlNode NodeBeingMoved = multiMenuXml.SelectSingleNode("./MENUITEM[@buttontype='SELECTONE'][@buttonnumber='" + source.GetDataKeyValue("buttonnumber").ToString() + "']");
                multiMenuXml.InsertAfter(NodeBeingMoved, ExistsAtDestination);
            }
            ReorderButtonNumbers();
            MultiMenuSelectOneGrid.DataSource = GetMultiMenuSelectOneChildren();
            MultiMenuSelectOneGrid.DataBind();
        }

        protected void MultiMenuSelectOneGrid_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                MultiMenuSelectOneProperties userControl = (MultiMenuSelectOneProperties)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];
                XmlElement multiMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MULTIMENUBUTTON");
                string buttonNumber = ((e.Item as GridEditableItem).GetDataKeyValue("buttonnumber").ToString());
                XmlNode relevantNode = multiMenuXml.SelectSingleNode("./MENUITEM[@buttontype='SELECTONE'][@buttonnumber='" + buttonNumber + "']");

                relevantNode.FirstChild.Attributes["posid"].Value = userControl.SelectedItemPOSId;
                relevantNode.FirstChild.Attributes["pricelevel"].Value = userControl.PriceLevel.ToString();
                relevantNode.FirstChild.Attributes["showpriceflag"].Value = userControl.ShowPrice.ToString().ToLower();
                relevantNode.FirstChild.Attributes["nextmenu"].Value = userControl.NextMenuId;
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }
        }

        protected void MultiMenuSelectOneGrid_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                string thisButton = ((e.Item as GridDataItem).GetDataKeyValue("buttonnumber").ToString());
                XmlNode SelectOneChild = GetMultiMenuSelectOneChild(thisButton);
                SelectOneChild.ParentNode.RemoveChild(SelectOneChild);
                ReorderButtonNumbers();
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }
        }

        protected void MultiMenuSelectOneGrid_CancelCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                Logger.Publish(ex);
            }
        }

        protected void MultiMenuSelectOneGrid_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == "InitInsert")
            {
                if (Session["menuItemNode"] == null)
                {
                    e.Canceled = true;
                }
            }
        }

		protected void ManyItemsMenuSelectOneGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			ManyItemsMenuSelectOneGrid.DataSource = GetManyItemsMenuSelectOneChildren();
		}

		private DataTable GetManyItemsMenuSelectOneChildren()
		{
			var aboveMaxItemAllowed = false;
			DataTable ManyItemsMenuSelectOneChildren = new DataTable();
			ManyItemsMenuSelectOneChildren.Columns.Add("buttonnumber");
			ManyItemsMenuSelectOneChildren.Columns.Add("posid");
			ManyItemsMenuSelectOneChildren.Columns.Add("pricelevel");
			ManyItemsMenuSelectOneChildren.Columns.Add("showpriceflag");
			ManyItemsMenuSelectOneChildren.Columns.Add("nextmenu");
			try
			{
				XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];
				XmlElement manyItemsMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MANYITEMS");

				int counter = 1;
			    if (manyItemsMenuXml.SelectNodes("./MENUITEM/SELECTONE").Count > 0 && !aboveMaxItemAllowed)
				{

					XmlNodeList relevantNodes = manyItemsMenuXml.SelectNodes("./MENUITEM/SELECTONE");
					foreach (XmlElement selectOne in relevantNodes)
					{
						DataRow SelectOneChildProperties = ManyItemsMenuSelectOneChildren.NewRow();
						SelectOneChildProperties["buttonnumber"] = selectOne.ParentNode.Attributes["buttonnumber"].Value;
						SelectOneChildProperties["posid"] = selectOne.Attributes["posid"].Value;
						SelectOneChildProperties["pricelevel"] = selectOne.Attributes["pricelevel"].Value;
						SelectOneChildProperties["showpriceflag"] = selectOne.Attributes["showpriceflag"].Value;
						SelectOneChildProperties["nextmenu"] = selectOne.Attributes["nextmenu"].Value;
						ManyItemsMenuSelectOneChildren.Rows.Add(SelectOneChildProperties);
						counter = counter++;
					}

					if (ManyItemsMenuSelectOneChildren.Rows.Count > 0 && ManyItemsMenuSelectOneChildren.Rows.Count <= 5)
					{
						// check to see if the count is more then 5 if so dont allow any more buttons
						aboveMaxItemAllowed = false;
                    }
                    else
                    {
						aboveMaxItemAllowed = true;
						ManyItemsMenuSelectOneGrid.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.None;
					}
				}
			}
			catch (Exception ex)
			{
				AddNotificationError(ex.ToString());
			}
			return ManyItemsMenuSelectOneChildren;
		}

		private XmlNode GetManyItemsMenuSelectOneChild(string buttonNumber)
		{
			XmlNode selectOneChild = null;
			try
			{
				XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];
				XmlElement manyItemsMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MANYITEMS");
				selectOneChild = manyItemsMenuXml.SelectSingleNode("./MENUITEM[@buttonnumber='" + buttonNumber + "']");
				ManyItemsMenuSelectOneGrid.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.Bottom;
			}
			catch (Exception ex)
			{
				AddNotificationError(ex.ToString());
			}
			return selectOneChild;
		}

		protected void ManyItemsMenuSelectOneGrid_InsertCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];
				XmlElement manyItemsMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MANYITEMS");

				GridEditableItem editedItem = e.Item as GridEditableItem;
				MultiMenuSelectOneProperties userControl = (MultiMenuSelectOneProperties)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

				XmlElement menuItemEle = manyItemsMenuXml.OwnerDocument.CreateElement("MENUITEM");
				menuItemEle.SetAttribute("buttontype", "SELECTONE");
				menuItemEle.SetAttribute("buttonnumber", ((manyItemsMenuXml.SelectNodes("./MENUITEM/SELECTONE").Count) + 1).ToString());
				menuItemEle.SetAttribute("enabled", "true");
				XmlElement selectOneEle = manyItemsMenuXml.OwnerDocument.CreateElement("SELECTONE");
				selectOneEle.SetAttribute("posid", userControl.SelectedItemPOSId);
				selectOneEle.SetAttribute("pricelevel", userControl.PriceLevel);
				selectOneEle.SetAttribute("showpriceflag", userControl.GetShowPriceValue);
				selectOneEle.SetAttribute("nextmenu", userControl.NextMenuId);

				menuItemEle.AppendChild(selectOneEle);
				manyItemsMenuXml.AppendChild(menuItemEle);
				GetManyItemsMenuSelectOneChildren();
			}
			catch (Exception ex)
			{
				e.Canceled = true;
				AddNotificationError(ex.ToString());
			}
		}

		protected void ManyItemsMenuSelectOneGrid_RowDrop(object sender, GridDragDropEventArgs e)
		{
			XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];
			XmlElement manyItemsMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MANYITEMS");

			GridDataItem source = e.DraggedItems[0];
			GridDataItem dest = e.DestDataItem;
			if (dest == null)
			{
				return;
			}

			bool moveAbove = (e.DropPosition == GridItemDropPosition.Above);
			if (moveAbove)
			{
				XmlNode ExistsAtDestination = manyItemsMenuXml.SelectSingleNode("./MENUITEM[@buttontype='SELECTONE'][@buttonnumber='" + dest.GetDataKeyValue("buttonnumber").ToString() + "']");
				XmlNode NodeBeingMoved = manyItemsMenuXml.SelectSingleNode("./MENUITEM[@buttontype='SELECTONE'][@buttonnumber='" + source.GetDataKeyValue("buttonnumber").ToString() + "']");
				manyItemsMenuXml.InsertBefore(NodeBeingMoved, ExistsAtDestination);
			}
			else if (!moveAbove)
			{
				XmlNode ExistsAtDestination = manyItemsMenuXml.SelectSingleNode("./MENUITEM[@buttontype='SELECTONE'][@buttonnumber='" + dest.GetDataKeyValue("buttonnumber").ToString() + "']");
				XmlNode NodeBeingMoved = manyItemsMenuXml.SelectSingleNode("./MENUITEM[@buttontype='SELECTONE'][@buttonnumber='" + source.GetDataKeyValue("buttonnumber").ToString() + "']");
				manyItemsMenuXml.InsertAfter(NodeBeingMoved, ExistsAtDestination);
			}
			ReorderButtonNumbers();
			ManyItemsMenuSelectOneGrid.DataSource = GetManyItemsMenuSelectOneChildren();
			ManyItemsMenuSelectOneGrid.DataBind();
		}

		protected void ManyItemsMenuSelectOneGrid_UpdateCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				MultiMenuSelectOneProperties userControl = (MultiMenuSelectOneProperties)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);
				if (this.IsReadOnly)
				{
					e.Canceled = true;
					return;
				}

				XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];
				XmlElement manyItemsMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MANYITEMS");
				string buttonNumber = ((e.Item as GridEditableItem).GetDataKeyValue("buttonnumber").ToString());
				XmlNode relevantNode = manyItemsMenuXml.SelectSingleNode("./MENUITEM[@buttontype='SELECTONE'][@buttonnumber='" + buttonNumber + "']");

				relevantNode.FirstChild.Attributes["posid"].Value = userControl.SelectedItemPOSId;
				relevantNode.FirstChild.Attributes["pricelevel"].Value = userControl.PriceLevel.ToString();
				relevantNode.FirstChild.Attributes["showpriceflag"].Value = userControl.ShowPrice.ToString().ToLower();
				relevantNode.FirstChild.Attributes["nextmenu"].Value = userControl.NextMenuId;
			}
			catch (Exception ex)
			{
				e.Canceled = true;
				AddNotificationError(ex.ToString());
			}
		}

		protected void ManyItemsMenuSelectOneGrid_DeleteCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				if (this.IsReadOnly)
				{
					e.Canceled = true;
					return;
				}
				string thisButton = ((e.Item as GridDataItem).GetDataKeyValue("buttonnumber").ToString());
				XmlNode SelectOneChild = GetManyItemsMenuSelectOneChild(thisButton);
				SelectOneChild.ParentNode.RemoveChild(SelectOneChild);
				ReorderButtonNumbers();
			}
			catch (Exception ex)
			{
				e.Canceled = true;
				AddNotificationError(ex.ToString());
			}
		}

		protected void ManyItemsMenuSelectOneGrid_CancelCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				if (this.IsReadOnly)
				{
					e.Canceled = true;
					return;
				}
			}
			catch (Exception ex)
			{
				e.Canceled = true;
				Logger.Publish(ex);
			}
		}

		protected void ManyItemsMenuSelectOneGrid_ItemCommand(object source, GridCommandEventArgs e)
		{
			if (e.CommandName == "InitInsert")
			{
				if (Session["menuItemNode"] == null)
				{
					e.Canceled = true;
				}
			}
		}

		protected void ReorderButtonNumbers()
        {
            XmlElement menuItemXml = (XmlElement)Session["menuItemNode"];
			XmlNodeList allMenuItemNodes = null;

			int counter = 1;
			if (menuItemXml.FirstChild.Name == "MANYITEMS")
            {
				XmlElement manyItemsMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MANYITEMS");
				allMenuItemNodes = manyItemsMenuXml.SelectNodes("./MENUITEM");
            }
            else
            {
				XmlElement multiMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MULTIMENUBUTTON");
				allMenuItemNodes = multiMenuXml.SelectNodes("./MENUITEM");
			}

            foreach (XmlNode node in allMenuItemNodes)
            {
                XmlElement thisEle = (XmlElement)node;
                thisEle.SetAttribute("buttonnumber", counter.ToString());
                counter++;
            }
        }

        public string GetButtonNumberValue(object sender)
        {
            return (String)sender;
        }

        public string GetPriceLevelValue(object sender)
        {
            return (String)sender;
        }

        public string GetPosIdValue(object sender)
        {
            XmlElement itemsEle = ItemsXml.DocumentElement;
            string posid = sender.ToString();
            string text = string.Empty;
            XmlElement itemXml = (XmlElement)itemsEle.SelectSingleNode("./ITEM[@posid='" + posid + "']");
            if (itemXml != null)
            {
                XmlElement textNode = (XmlElement)itemXml.SelectSingleNode("TEXT");
                XmlElement buttonTextNode = (XmlElement)textNode.SelectSingleNode("BUTTONTEXT");
                text = buttonTextNode.GetAttribute("buttontext") + " - " + posid;
            }
            else
            {
                AddNotificationError(string.Format("Item with POSID {0} does not exist in the item list. Add this item into the item list or remove from this menu", posid));
            }

            return text;
        }
        public string GetShowPriceValue(object sender)
        {
            string showPriceChecked = (string)sender;
            if (showPriceChecked == "true")
            {
                return "Yes";
            }
            else
            {
                return "No";
            }
        }
        public string GetNextMenuValue(object sender)
        {
            string menuValue = (String)sender;

            XmlElement menusEle = GetLoadedMenus().DocumentElement;

            string text = String.Empty;
            XmlNode menusNode = menusEle.SelectSingleNode("/MENUS/MENU[@id='" + menuValue.ToString() + "']");
            text = menusNode.Attributes["title"].Value + " - " + menuValue.ToString();
            return text;
        }

        protected void lnkEditMultiMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton link = sender as LinkButton;
                ViewState["menuItemId"] = link.CommandArgument.ToString();
                PopulateMenuItemNode();
                HandlePanel(pnlButtonEditor);
                HandleButtonType();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnDeleteAll_Click(object sender, EventArgs e)
        {
            DeleteAllMenuItems();
        }

        protected override void ShowMenuEditor()
        {
            HandlePanel(pnlItemEditor);
        }

        public override void MenuXMLUpdated()
        {
            //always refresh prmopts if the menu xml was changed
            ddlSelectOne_NextMenu.ReloadMenus();
            ddlMenuButton_NextMenu.ReloadMenus();
            ddlMultiMenuButton_NextMenu.ReloadMenus();
			ddlSelectModifierPopup_NextMenu.ReloadMenus();
        }

        protected void grdMenuItems_DataBound(object sender, EventArgs e)
        {
			try
			{
				if (GetEnabledMenuItemsCount(ViewState["menuId"].ToString()) > PROMOTED_ITEMS_LIMIT)
				{
					AddNotificationError(PROMOTED_ITEMS_OVER_LIMIT_MESSAGE);
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}
    }
}
