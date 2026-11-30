using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class EOSMenus : BaseMenusPage
    {
        // Session Variables Used
        //LoadedEOSMenusXml
        //EOSMenuNode
        //loadedSystemXml
        //LoadedEOSTemplatesXml
        //EOSMenuItemNode
        //EOSNewPopupMenuNode
        //LoadedItemsXml
        //LocationId
        //SavedEOSMenusXml
        //SourcePage
        //menuId


        public System.Web.UI.WebControls.ObjectDataSource LanguageDataSource;
        public System.Web.UI.WebControls.ObjectDataSource VoiceoverDataSource;
        public System.Web.UI.WebControls.ObjectDataSource AdDataSource;
        public System.Web.UI.WebControls.ObjectDataSource TemplateDataSource;
        public System.Web.UI.WebControls.ObjectDataSource ButtonTypesDataSource;
        public System.Web.UI.WebControls.ObjectDataSource DayPartsDataSource;
        public System.Web.UI.WebControls.ObjectDataSource ImageDataSource;
        public System.Web.UI.WebControls.ObjectDataSource OtherDataSource;

        private const string DEFAULT_SOFT_KEY_CAPTION = "";
        private const string MENU_POSTBACK_URL = "~/web/MenuManagement/EOSMenus.aspx?";

        private bool canEditItems = false;
        private bool canEnableDisableItem = false;
        private bool canEditMenuButtons = false;
        private bool canEditItemPrice = false;
        
        public override bool IsEOS
        {
            get
            {
                return true;
            }
        }

        protected override string SessionNameMenuNode 
        {
            get { return "EOSMenuNode"; }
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

                XmlDocument doc = GetLoadedMenus();

                XmlElement root = doc.DocumentElement;
                XmlNode node = root.SelectSingleNode("/MENUS/MENU[@id='" + grdMenus.MasterTableView.Items.Count + "']");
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
                ((EOSMenus)Page).HandlePanel(null);
            }
        }


        public void SelectItemOrEmpty(DropDownList list, ListItem item)
        {
            ListItem temp = item;
            if (temp != null)
            {
                list.SelectedIndex = list.Items.IndexOf(item);
            }
            else
            {
                temp = list.Items.FindByValue("Empty.swf");
                if (temp != null)
                {
                    list.SelectedIndex = list.Items.IndexOf(temp);
                }
                else
                {
                    temp = list.Items.FindByValue("empty.swf");
                    if (temp != null)
                    {
                        list.SelectedIndex = list.Items.IndexOf(temp);
                    }
                }
            }
        }

        private Boolean TemplatePopulated(string id)
        {
            try
            {
                XmlDocument doc = GetLoadedMenus();
                XmlElement root = doc.DocumentElement;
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
            int templateMaxButtons = CurrentMenuValues.GetTemplateMaxButtons(true, GetTemplateName());

            //find out how many buttons we have by looping through each row
            XmlDocument doc1 = GetLoadedMenus(); // new XmlDocument();
            
            XmlElement root1 = doc1.DocumentElement;
            XmlNode oParentNode1 = root1.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
            XmlNodeList oList1 = oParentNode1.SelectNodes("./MENUITEM");

            //if template is scrollable then show AddMenuItem button
            btnAddMenuItem.Visible = CurrentMenuValues.GetTemplateScrollable(true, GetTemplateName());

            LoadContinueMenu();

            //if template has a quantity limit
            if (GetTemplateIncludeQuantity())
            {
                if (oParentNode1.Attributes["incquantity"] != null)
                {
                    txtMinQuantity.Text = oParentNode1.Attributes["incquantity"].Value;
                }
                else
                {
                    txtMinQuantity.Text = "";
                }

                if (oParentNode1.Attributes["maxquantity"] != null)
                {
                    txtMaxQuantity.Text = oParentNode1.Attributes["maxquantity"].Value;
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

            //determine the highest button number
            int maxButtonNumber = 0;

            foreach (XmlNode node1 in oList1)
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
                for(int i = maxButtonNumber + 1; i <= templateMaxButtons; i++)
                {
                    XmlElement menuItem = doc1.CreateElement("MENUITEM");
                    menuItem.SetAttribute("buttontype", templateDefaultButtonType);
                    menuItem.SetAttribute("buttonnumber", i.ToString());
                    menuItem.SetAttribute("enabled", string.Empty);
                    oParentNode1.AppendChild(menuItem);
                }
            }

            SaveMenustoSession(doc1);

            this.SetPrevNextStateForMenuItems();
        }

        private bool GetTemplateContinueMenu()
        {
            bool continueMenu = false;
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(Session["LoadedEOSTemplatesXml"].ToString());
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

        private bool GetTemplateIncludeQuantity()
        {
            bool includeQuantity = false;
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(Session["LoadedEOSTemplatesXml"].ToString());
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

        private string GetTemplateDefaultButtonType()
        {
            string defaultButtonType = String.Empty;
            XmlDocument doc = new XmlDocument();
            string test = Session["LoadedEOSTemplatesXml"].ToString();
            doc.LoadXml(Session["LoadedEOSTemplatesXml"].ToString());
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
            XmlDocument doc = GetLoadedMenus(); // new XmlDocument();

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

                XmlDocument doc = GetLoadedMenus(); // new XmlDocument();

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
                XmlDocument doc = GetLoadedMenus(); // new XmlDocument();

                XmlElement root = doc.DocumentElement;
                XmlNode oParentNode = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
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
                int buttonNumber = grdMenuItems.Items.Count + 1;

                XmlDocument doc = GetLoadedMenus(); // new XmlDocument();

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
            XmlDocument doc = GetLoadedMenus(); // new XmlDocument();
            XmlElement root = doc.DocumentElement;
            XmlNode oParentNode = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
            XmlNode node = oParentNode.SelectSingleNode("./MENUITEM[@buttonnumber='" + ViewState["menuItemId"].ToString() + "']");
            Session["EOSMenuItemNode"] = node;
        }

        private void HandleButtonType()
        {
            pnlPopupMenuContainer.Visible = false;
            Session["EOSNewPopupMenuNode"] = null;
			Session["buttonType"] = null;
			SetPrevNextStateForButtonTypes();
            string buttonType = String.Empty;			
			XmlElement menuItemXml = (XmlElement)Session["EOSMenuItemNode"];
            if (menuItemXml != null)
            {
                buttonType = menuItemXml.Attributes["buttontype"].Value;
                lblButtonEditorTitle.Text = "Edit Button - " + buttonType;
				Session["buttonType"] = buttonType;

				switch (buttonType)
                {
                    case "BLANK":
                        //do nothing
                        ShowButtonType(null);
                        break;
                    case "CHECKOUT":
                        LoadCheckout(menuItemXml);
                        break;
                    case "LESSMORE":
                        //display LESS MORE button editor
                        ShowButtonType(btLessMore);
                        btnLessMore.LoadButton(menuItemXml);
                        break;
                    case "MENUBUTTON":
                        //display MENU BUTTON button editor
                        ShowButtonType(btMenuButton);
                        LoadMenuButton(menuItemXml);
                        break;
                    case "MULTIMENUBUTTON":
                        //display MULTI MENU BUTTON button editor
                        ShowButtonType(btnMultiMenuButton);
                        LoadMultiMenuButton(menuItemXml);
                        break;
                    case "SELECTMODIFIERPOPUP":
                        //display SELECT MODIFIER POPUP button editor
                        ShowButtonType(btSelectModifierPopup);
                        LoadSelectModifierPopup(menuItemXml);
                        break;
                    case "SELECTNLN":
                        //display SELECTNLN button editor
                        ShowButtonType(btSelectNLN);
                        LoadSelectNLN(menuItemXml);
                        break;
                    case "SELECTNND":
                        //display SELECTNLN button editor
                        ShowButtonType(btSelectNND);
                        LoadSelectNND(menuItemXml);
                        break;
                    case "SELECTOTHER":
                        //display SELECTOTHER button editor
                        ShowButtonType(btSelectOther);
                        LoadSelectOther(menuItemXml);
                        break;

                    case "SELECTMANYITEM":
                    case "SELECTMANYMODIFIER":
                        //display SELECTMANYITEM button editor
                        ShowButtonType(btSelectMany);
                        btnSelectMany.LoadButton(menuItemXml);
                        break;
                    case "SELECTONE":
                    case "SELECTONEMODIFIER":
                    case "SELECTONEQUANTITY":
                        //display SELECT ONE button editor
                        ShowButtonType(btSelectOne);
                        LoadSelectOne(menuItemXml);
                        break;
                    case "SELECTNE":
                        //display SELECT ONE button editor
                        ShowButtonType(pnlSelectNE);
                        btnSelectNE.LoadButton(menuItemXml);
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
            btSelectModifierPopup.Visible = false;
            btSelectNLN.Visible = false;
            btSelectNND.Visible = false;
            btSelectOther.Visible = false;
            btSelectMany.Visible = false;
            btSelectOne.Visible = false;
            pnlSelectNE.Visible = false;
            btnMultiMenuButton.Visible = false;
            if (panelName != null)
            {
                panelName.Visible = true;
            }
        }

        private bool SaveButtonType(bool navOnSave)
        {
            lblButtonEditorError.Text = String.Empty;
            string buttonType = String.Empty;

            XmlElement menuItemXml = (XmlElement)Session["EOSMenuItemNode"];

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

        private void LoadCheckout(XmlNode node)
        {
            //display SELECT CHECK OUT button editor
            ShowButtonType(btCheckOut);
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

            ddl.SelectedIndex = 1;
        }

        private void LoadMenuButton(XmlNode node)
        {
            //load button text
            ViewState["menuButtonLanguageId"] = "English";
            LoadMenuButtonLanguageText("English");

            //if node doesn't exist create it
            XmlNode oMenuButtonNode = node.SelectSingleNode("./MENUBUTTON");
            if (oMenuButtonNode == null)
            {
                XmlDocument doc = node.OwnerDocument;
                XmlElement oMenuButtonElem = doc.CreateElement("MENUBUTTON");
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
                oMenuButtonElem.Attributes.Append(oImageAttr);
                oMenuButtonElem.Attributes.Append(oDayPartAttr);
                oMenuButtonElem.Attributes.Append(oNextMenuAttr);
                oMenuButtonElem.Attributes.Append(oShowPrice1Attr);
                oMenuButtonElem.Attributes.Append(oShowPrice2Attr);
                oMenuButtonElem.Attributes.Append(oShowPrice3Attr);
                node.AppendChild(oMenuButtonElem);
                oMenuButtonNode = node.SelectSingleNode("./MENUBUTTON");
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


            //load show price 1
            if (XmlUtility.GetAttributeValue(oMenuButtonNode, "showprice1flag") == "true")
            {
                chkMenuButton_ShowPrice1.Checked = true;
            }
            else
            {
                chkMenuButton_ShowPrice1.Checked = false;
            }

            //load show price 2
            if (XmlUtility.GetAttributeValue(oMenuButtonNode, "showprice2flag") == "true")
            {
                chkMenuButton_ShowPrice2.Checked = true;
            }
            else
            {
                chkMenuButton_ShowPrice2.Checked = false;
            }

            //load show price 3
            if (XmlUtility.GetAttributeValue(oMenuButtonNode, "showprice2flag") == "true")
            {
                chkMenuButton_ShowPrice3.Checked = true;
            }
            else
            {
                chkMenuButton_ShowPrice3.Checked = false;
            }

            if (XmlUtility.GetAttributeValue(oMenuButtonNode, "showdescription") == "true")
            {
                chkMenuButton_ShowDescription.Checked = true;
            }
            else
            {
                chkMenuButton_ShowDescription.Checked = false;
            }

            LoadKioskDevices((XmlElement)oMenuButtonNode);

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
        }

        /// <summary>
        /// Gets "VISIBILITY" Xml element
        /// </summary>
        /// <param name="menuButtonElement">Parent "menu button" Xml element</param>
        /// <param name="shouldCreateNotDelete">Optional flag "should create if missing / not delete if exists". By default, it will be ignored</param>
        /// <returns>"VISIBILITY" Xml element or null if doesn't exists or deleted</returns>
        private static XmlElement GetMenuButtonVisibilityElement(XmlElement menuButtonElement, bool? shouldCreateNotDelete = null)
        {
            const string VISIBILITY = "VISIBILITY";
            XmlElement visibilityElement = (XmlElement)menuButtonElement?.SelectSingleNode(VISIBILITY);
            if (visibilityElement == null)
            {
                if (shouldCreateNotDelete == true)
                {
                    visibilityElement = menuButtonElement.OwnerDocument.CreateElement(VISIBILITY);
                    menuButtonElement.AppendChild(visibilityElement);
                }
            }
            else if (shouldCreateNotDelete == false)
            {
                visibilityElement.ParentNode.RemoveChild(visibilityElement);
                visibilityElement = null;
            }

            return visibilityElement;
        }

        private void SaveKioskDevices(XmlElement menuButtonElement)
        {
            string deviceNames = string.Empty;
            foreach (ListItem device in chblKioskDevices.Items)
            {
                if (device.Selected)
                {
                    deviceNames += device.Value + ",";
                }
            }

            bool areAnyDevices = !string.IsNullOrEmpty(deviceNames);
            XmlElement visibilityElement = GetMenuButtonVisibilityElement(menuButtonElement, areAnyDevices);
            if (visibilityElement != null)
            {
                visibilityElement.SetAttribute("devicenamefilter", deviceNames);
            }
        }

        private void LoadKioskDevices(XmlElement menuButtonElement)
        {
            const char DEVICE_NAME_DELIMITER = ',';
            chblKioskDevices.Items.Clear();
            XmlDocument kioskDoc = LoadKioskXml();

            XmlElement visibilityElement = GetMenuButtonVisibilityElement(menuButtonElement);
            string deviceNames = visibilityElement?.GetAttribute("devicenamefilter") ?? String.Empty;

            if (kioskDoc.ChildNodes.Count > 0)
            {
                HashSet<string> selectedDevices = new HashSet<string>(deviceNames.Split(DEVICE_NAME_DELIMITER)
                    .Select(x => x.Trim())
                    .Where(x => !string.IsNullOrEmpty(x)));
                XmlNodeList kioskList = kioskDoc.DocumentElement.SelectNodes("kiosk");
                for (int i = 0; i < kioskList.Count; i++)
                {
                    XmlNode kioskItem = kioskList.Item(i);
                    string pcType = kioskItem.Attributes["pctype"].Value;
                    bool isEos = string.Equals(pcType, "eos", StringComparison.OrdinalIgnoreCase);
                    if (isEos)
                    {
                        string pcId = kioskItem.Attributes["pcid"].Value;
                        ListItem templi = new ListItem(pcId)
                        {
                            Selected = selectedDevices.Contains(pcId)
                        };
                        chblKioskDevices.Items.Add(templi);
                    }
                }
            }
        }

        private XmlDocument LoadKioskXml()
        {
            XmlDocument kioskDoc = null;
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

            return kioskDoc;
        }

        private void LoadMenuButtonLanguageText(string languageId)
        {
            XmlNode node;
            node = (XmlNode)Session["EOSMenuItemNode"];
            ddlMenuButton_Language.SelectedValue = languageId;
            txtMenuButton_ButtonText.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./MENUBUTTON/BUTTONTEXT[@languageid='" + languageId + "']"), "buttontext");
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
            node = (XmlNode)Session["EOSMenuItemNode"];
            ddlSelectModifierPopup_Language.SelectedValue = languageId;
            txtSelectModifierPopup_ButtonText.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTMODIFIERPOPUP/BUTTONTEXT[@languageid='" + languageId + "']"), "buttontext");
        }

        private void LoadSelectAll(XmlNode node)
        {

        }

        private void LoadSelectNLN(XmlNode node)
        {
            ddlSelectNLN_NoneItem.SelectedPOSID = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNLN"), "posid1");
            LoadPiceLevel(ddlSelectNLN_NoneItem, (XmlElement)node.SelectSingleNode("./SELECTNLN"), "posid1");

            ddlSelectNLN_LessItem.SelectedPOSID = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNLN"), "posid2");
            LoadPiceLevel(ddlSelectNLN_LessItem, (XmlElement)node.SelectSingleNode("./SELECTNLN"), "posid2");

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
            ddSelectNND_NoneItem.SelectedPOSID = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNND"), "posid1");
            LoadPiceLevel(ddSelectNND_NoneItem, (XmlElement)node.SelectSingleNode("./SELECTNND"), "posid1");

            ddSelectNND_NormalItem.SelectedPOSID = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNND"), "posid2");
            LoadPiceLevel(ddSelectNND_NormalItem, (XmlElement)node.SelectSingleNode("./SELECTNND"), "posid2");

            ddSelectNND_DoubleItem.SelectedPOSID = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTNND"), "posid3");
            LoadPiceLevel(ddSelectNND_DoubleItem, (XmlElement)node.SelectSingleNode("./SELECTNND"), "posid3");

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

            string template = ((XmlElement)node.ParentNode).GetAttribute("template");

            //if node doesn't exist create it
            XmlElement soElem = (XmlElement)node.SelectSingleNode("./SELECTOTHER");
            if (soElem == null)
            {
                XmlDocument doc = node.OwnerDocument;
                XmlElement oSelectOtherElem = doc.CreateElement("SELECTOTHER");
                node.AppendChild(oSelectOtherElem);
                soElem = (XmlElement)node.SelectSingleNode("./SELECTOTHER");
            }

            // TODO: hide and show quick pick button based on template. 

            string qpType = "None";

            if ((string.IsNullOrEmpty(soElem.GetAttribute("quickpicktype")))
                || ((template == "Select Many of NE") || (template == "Select Many of N-12 NE Check")))
            {
                soElem.SetAttribute("quickpicktype", "None");
            }

            qpType = soElem.GetAttribute("quickpicktype");

            SelectOtherIntoLabel.Text = "Items to Exclude from QuickPick";

            switch (qpType)
            {
                case "None":
                    soQPnone.Checked = true;
                    SelectOtherIntoLabel.Text = "Items to Auto Click";
                    break;
                case "Lite":
                    soQPlite.Checked = true;
                    break;
                case "Plain":
                    soQPplain.Checked = true;
                    break;
                case "Extra":
                    soQPextra.Checked = true;
                    break;
            }

            if ((template == "Select Many of NE") || (template == "Select Many of N-12 NE Check"))
            {
                soQPextra.Visible = false;
                soQPlite.Visible = false;
                soQPplain.Visible = false;
                soQPnone.Visible = true;
                soQPnone.Checked = true;
            }

            LoadSelectOtherItems();

            Session["EOSMenuItemNode"] = node;
        }

        private void LoadSelectOtherLanguageText(string languageId)
        {
            XmlNode node;
            node = (XmlNode)Session["EOSMenuItemNode"];
            ddlSelectOther_Language.SelectedValue = languageId;
            txtSelectOther_ButtonText.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./SELECTOTHER/BUTTONTEXT[@languageid='" + languageId + "']"), "buttontext");
        }

        private void LoadSelectOtherItems()
        {
            XmlNode oXmlNode = (XmlNode)Session["EOSMenuItemNode"];
            XmlDocument doc = oXmlNode.OwnerDocument;
            XmlElement root = doc.DocumentElement;
            XmlNodeList oList = oXmlNode.SelectNodes("./SELECTOTHER/SELECTITEM");

            XmlDocument oItemsDoc = new XmlDocument();
            oItemsDoc.LoadXml(Session["LoadedItemsXml"].ToString());
            XmlElement oItemsRoot = oItemsDoc.DocumentElement;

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

        protected void soQuickPick_CheckedChanged(object sender, EventArgs e)
        {
            XmlNode oXmlNode = (XmlNode)Session["EOSMenuItemNode"];
            XmlElement oSelectOtherNode = (XmlElement)oXmlNode.SelectSingleNode("./SELECTOTHER");

            if (string.IsNullOrEmpty(oSelectOtherNode.GetAttribute("quickpicktype")))
            {
                ((XmlElement)oSelectOtherNode).SetAttribute("quickpicktype", "None");
            }

            SelectOtherIntoLabel.Text = "Items to Exclude from QuickPick";

            switch (((RadioButton)sender).ID)
            {
                case "soQPnone":
                    oSelectOtherNode.SetAttribute("quickpicktype", "None");
                    SelectOtherIntoLabel.Text = "Items to Auto Click";
                    break;
                case "soQPlite":
                    oSelectOtherNode.SetAttribute("quickpicktype", "Lite");
                    break;
                case "soQPextra":
                    oSelectOtherNode.SetAttribute("quickpicktype", "Extra");
                    break;
                case "soQPplain":
                    oSelectOtherNode.SetAttribute("quickpicktype", "Plain");
                    break;
                default:
                    oSelectOtherNode.SetAttribute("quickpicktype", "None");
                    SelectOtherIntoLabel.Text = "Items to Auto Click";
                    soQPnone.Checked = true;
                    break;
            }

            Session["EOSMenuItemNode"] = oXmlNode;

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

            ddlSelectOne_ModifyMenu.SelectedMenuId = selectOneXml.GetAttribute("modifymenu");

            if (selectOneXml.GetAttribute("filter") == "true")
            {
                selectOneFilters.Show(true, menuItemXml, selectOneXml);
                chkSelectOne_Filter.Checked = true;
                trSelectOne_SelectItem.Visible = false;
            }
            else
            {
                chkSelectOne_Filter.Checked = false;
                selectOneFilters.Show(false, null, null);
                trSelectOne_SelectItem.Visible = true;
            }

            if (buttonType == "SELECTONE" || buttonType == "SELECTONEQUANTITY")
            {
                trSelectOne_ModifyMenu.Visible = true;
            }
            else
            {
                trSelectOne_ModifyMenu.Visible = false;
            }
            if (buttonType == "SELECTONEQUANTITY")
            {
                trSelectOne_NextMenu.Visible = false;
                ddlSelectOne_NextMenu.SelectFirstRow();
            }
            else
            {
                trSelectOne_NextMenu.Visible = true;
            }
        }

        private void SaveCheckout(XmlNode node)
        {
            //load xml document
            XmlDocument doc = node.OwnerDocument;

            //remove the child node if it exists
            XmlNode oChildNode = node.SelectSingleNode("./CHECKOUT");
            if (oChildNode != null)
            {
                node.RemoveChild(oChildNode);
            }

            if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
            {
                node.Attributes["enabled"].Value = "true";
            }

            Session["EOSMenuItemNode"] = node;
            SaveMenustoSession(doc);
        }

        private void SaveMenuButton(XmlNode node)
        {
            SaveMenuButtonLanguageText(ViewState["menuButtonLanguageId"].ToString());

            //load xml document
            XmlDocument doc = node.OwnerDocument;

            //select the child node if it exists
            XmlElement oChildNode = (XmlElement)node.SelectSingleNode("./MENUBUTTON");
            oChildNode.Attributes["image"].Value = ddlMenuButton_Image.SelectedValue;
            oChildNode.Attributes["showprice1flag"].Value = chkMenuButton_ShowPrice1.Checked.ToString().ToLower();
            oChildNode.Attributes["showprice2flag"].Value = chkMenuButton_ShowPrice2.Checked.ToString().ToLower();
            oChildNode.Attributes["showprice3flag"].Value = chkMenuButton_ShowPrice3.Checked.ToString().ToLower();
            oChildNode.SetAttribute("showdescription", chkMenuButton_ShowDescription.Checked.ToString().ToLower());
            oChildNode.Attributes["daypart"].Value = ddlMenuButton_DayPart.SelectedValue;
            oChildNode.Attributes["nextmenu"].Value = ddlMenuButton_NextMenu.SelectedMenuId;

            if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
            {
                node.Attributes["enabled"].Value = "true";
            }

            SaveKioskDevices(oChildNode);

            //save or clear any actions for this menu button
            mbButtonActions.Save();

            Session["EOSMenuItemNode"] = node;
            SaveMenustoSession(doc);
        }

        private void SaveMenuButtonLanguageText(string languageId)
        {
            XmlNode node = (XmlNode)Session["EOSMenuItemNode"];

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

            Session["EOSMenuItemNode"] = node;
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

            Session["EOSMenuItemNode"] = node;
            SaveMenustoSession(doc);
        }

        private void SaveSelectModifierPopupLanguageText(string languageId)
        {
            XmlNode node = (XmlNode)Session["EOSMenuItemNode"];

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

            Session["EOSMenuItemNode"] = node;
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

            Session["EOSMenuItemNode"] = node;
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

            Session["EOSMenuItemNode"] = node;
            SaveMenustoSession(doc);
            HandlePanel(pnlItemEditor);
        }

        private void SaveSelectOther(XmlNode node)
        {
            SaveSelectOtherLanguageText(ddlSelectOther_Language.SelectedValue);

            //load xml document
            XmlDocument doc = node.OwnerDocument;

            //select the child node if it exists
            XmlElement selectOther = (XmlElement)node.SelectSingleNode("./SELECTOTHER");

            if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
            {
                node.Attributes["enabled"].Value = "true";
            }

            if (soQPnone.Checked)
            {
                selectOther.SetAttribute("quickpicktype", "None");
            }
            else if (soQPlite.Checked)
            {
                selectOther.SetAttribute("quickpicktype", "Lite");
            }
            else if (soQPextra.Checked)
            {
                selectOther.SetAttribute("quickpicktype", "Extra");
            }
            else if (soQPplain.Checked)
            {
                selectOther.SetAttribute("quickpicktype", "Plain");
            }

            Session["EOSMenuItemNode"] = node;
            SaveMenustoSession(doc);
        }

        private void SaveSelectOtherLanguageText(string languageId)
        {
            XmlNode node = (XmlNode)Session["EOSMenuItemNode"];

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

            Session["EOSMenuItemNode"] = node;
        }

        protected void btnSelectOther_AddItem_Click(object sender, EventArgs e)
        {
            XmlNode oXmlNode;
            oXmlNode = (XmlNode)Session["EOSMenuItemNode"];
            if (ddlSelectOther_AddItem.SelectedPOSID != String.Empty)
            {
                if (!AlreadyInSelectOther(oXmlNode, ddlSelectOther_AddItem.SelectedPOSID))
                {
                    XmlDocument doc = oXmlNode.OwnerDocument;
                    XmlElement SelectItemElem = doc.CreateElement("SELECTITEM");
                    SelectItemElem.SetAttribute("posid", ddlSelectOther_AddItem.SelectedPOSID);

                    XmlNode oChildNode = oXmlNode.SelectSingleNode("./SELECTOTHER");

                    oChildNode.AppendChild(SelectItemElem);

                    lblError.Text = "";
                    Session["EOSMenuItemNode"] = oXmlNode;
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
            selectOneXml.SetAttribute("modifymenu", ddlSelectOne_ModifyMenu.SelectedMenuId);

            selectOneXml.SetAttribute("nextmenu", ddlSelectOne_NextMenu.SelectedMenuId);

            menuItemXml.AppendChild(selectOneXml);

            if (menuItemXml.Attributes["enabled"].Value != "true" && menuItemXml.Attributes["enabled"].Value != "false")
            {
                menuItemXml.Attributes["enabled"].Value = "true";
            }

            Session["EOSMenuItemNode"] = menuItemXml;
            SaveMenustoSession(doc);  

        }

        protected void btnMenuItemsOk_Click(object sender, EventArgs e)
        {
            //remove any items that have enabled equal to an empty string
            SaveMenuItems();
            HandlePanel(pnlList);
        }

        private void SaveMenuItems()
        {
            XmlDocument doc = GetLoadedMenus();// new XmlDocument();
            XmlElement menuXml = (XmlElement)doc.DocumentElement.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
            if (ContinueMenuControls.Visible)
            {
                menuXml.SetAttribute("continuemenu", ddlContinueMenu.SelectedMenuId);
            }
            else
            {
                menuXml.SetAttribute("continuemenu", string.Empty);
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

            XmlDocument doc = GetLoadedMenus(); // new XmlDocument();
            XmlElement root = doc.DocumentElement;
            XmlNode oParentNode = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
            XmlNode node = oParentNode.SelectSingleNode("./MENUITEM[@buttonnumber='" + buttonNumber + "']");
            bool save = true;
            switch (ddlButtonType.SelectedValue)
            {
                case "[CLEAR MENU ITEM]":
                    XmlAttribute oClearButtonNumberAttr = doc.CreateAttribute("buttonnumber");
                    XmlAttribute oClearButtonTypeAttr = doc.CreateAttribute("buttontype");
                    XmlAttribute oClearEnabledAttr = doc.CreateAttribute("enabled");
                    oClearButtonNumberAttr.Value = buttonNumber;
                    oClearButtonTypeAttr.Value = GetTemplateDefaultButtonType();
                    oClearEnabledAttr.Value = String.Empty;
                    node.RemoveAll();
                    node.Attributes.Append(oClearButtonNumberAttr);
                    node.Attributes.Append(oClearButtonTypeAttr);
                    node.Attributes.Append(oClearEnabledAttr);
                    break;
                case "[DELETE MENU ITEM]":
                    DeleteMenuItem(buttonNumber, grdMenuItems.Items.Count);
                    save = false; 
                    break;
                case "BLANK":
                    XmlAttribute oBlankButtonNumberAttr = doc.CreateAttribute("buttonnumber");
                    XmlAttribute oBlankButtonTypeAttr = doc.CreateAttribute("buttontype");
                    XmlAttribute oBlankEnabledAttr = doc.CreateAttribute("enabled");
                    oBlankButtonNumberAttr.Value = buttonNumber;
                    oBlankButtonTypeAttr.Value = ddlButtonType.SelectedValue;
                    oBlankEnabledAttr.Value = "false";
                    node.RemoveAll();
                    node.Attributes.Append(oBlankButtonNumberAttr);
                    node.Attributes.Append(oBlankButtonTypeAttr);
                    node.Attributes.Append(oBlankEnabledAttr);
                    break;
                default:
                    XmlAttribute oDefaultButtonNumberAttr = doc.CreateAttribute("buttonnumber");
                    XmlAttribute oDefaultButtonTypeAttr = doc.CreateAttribute("buttontype");
                    XmlAttribute oDefaultEnabledAttr = doc.CreateAttribute("enabled");
                    oDefaultButtonNumberAttr.Value = buttonNumber;
                    oDefaultButtonTypeAttr.Value = ddlButtonType.SelectedValue;
                    oDefaultEnabledAttr.Value = String.Empty;
                    node.RemoveAll();
                    node.Attributes.Append(oDefaultButtonNumberAttr);
                    node.Attributes.Append(oDefaultButtonTypeAttr);
                    node.Attributes.Append(oDefaultEnabledAttr);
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
        }

        protected void btnButtonEditorOK_Click(object sender, EventArgs e)
        {
            SaveButtonType(true);
            grdMenuItems.Rebind();
        }

        protected void ddlMenuButton_Language_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlLanguage = (DropDownList)sender;
            SaveMenuButtonLanguageText(ViewState["menuButtonLanguageId"].ToString());
            ViewState["menuButtonLanguageId"] = ddlLanguage.SelectedValue;
            LoadMenuButtonLanguageText(ddlLanguage.SelectedValue);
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
            if (e.CommandName == "DeleteItem")
            {
                XmlNode oXmlNode;
                XmlNode node;
                oXmlNode = (XmlNode)Session["EOSMenuItemNode"];
                node = oXmlNode.SelectSingleNode("./SELECTOTHER");
                node.RemoveChild(node.SelectSingleNode("./SELECTITEM[@posid='" + e.CommandArgument + "']"));
                Session["EOSMenuItemNode"] = oXmlNode;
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

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                canEditItems = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditItems) == Common.Enumerations.PermissionRights.Full;
                canEnableDisableItem = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EnableDisableItems) == Common.Enumerations.PermissionRights.Full;
                canEditMenuButtons = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditMenuButtons) == Common.Enumerations.PermissionRights.Full;
                canEditItemPrice = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditPrice) == Common.Enumerations.PermissionRights.Full;

                mdMenuDetailsMain.SessionKey = "EOSMenuNode";
                menuAssignedTo.SessionKey = "EOSMenuNode";
                mdMenuDetailsPopup.SessionKey = "EOSNewPopupMenuNode";

                mbButtonActions.GetButtonNode += new ButtonActions.GetButtonNodeEvent(mbButtonActions_GetButtonNode);
                mmbButtonActions.GetButtonNode += new ButtonActions.GetButtonNodeEvent(mbButtonActions_GetButtonNode);

                Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

                if (Session["LoadedEOSMenusXml"] == null)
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

                if (!Page.IsPostBack)
                {
                    Session["LoadedEOSMenusXml_Doc"] = null;
                    HandlePanel(pnlList);

                    ShowAlcoholFlag();

                    try
                    {
                        SetPreviewImageName(ImagePopUpPreview1, ddlMenuButton_Image.Text);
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
                            }
                        }
                        else
                        {
                            AddNotificationError(Resources.ErrorMessages.Locking_FailedToGetLock);
                        }
                    }
                }

                if (!canEditItems)
                {
                    btnOK.Visible = false;
                    btnCancelEdit.Visible = false;
                    btnAddMenu.Visible = false;
                    btnAddMenuItem.Visible = false;
                    pnlmdMenuDetailsMain.Enabled = false;
                }
                btnMenuItemsOk.Visible = canEnableDisableItem;
                btMenuButton.Enabled = canEditMenuButtons;
                btnButtonEditorOK.Visible = canEditMenuButtons;
            }
            catch (System.Threading.ThreadAbortException)
            {

            }
            catch (Exception ex)
            {
                CatchException(ex);
            }

            Session["LoadedSoftKeyXml"] = GetLoadedMenusAsString();
        }

        protected void Page_PreRender(object sender, EventArgs e)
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
                    XmlNode node = (XmlNode)Session["EOSMenuNode"];
                    lblMenuInfo.Text = "Menu " + XmlUtility.GetAttributeValue(node, "id") + ": " + XmlUtility.GetAttributeValue(node, "title");
                }
                catch (Exception ex)
                {
                    string x = ex.Message;
                }

                // menu description not needed for POS - msg
                mdMenuDetailsMain.FindControl("trMenuDescription").Visible = false;
            }
            catch (Exception ex)
            {
                CatchException(ex);
            }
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
            Common.API.Locations loc = CurrentLocation;
            Preview.Utility.SetCurrentPreviewSettings(loc.CompanyIdentifier, loc.Theme.ThemeName, loc.LocationIdentifier, Preview.Utility.CurrentPreviewTypes.EOS, string.Empty);
            ClientScript.RegisterStartupScript(this.GetType(), "ShowPreview", "PreviewMenu();", true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Session["LoadedEOSMenusXml"] = Session["SavedEOSMenusXml"];
            Session["LoadedEOSMenusXml_Doc"] = null;
            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;


            CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true, false);
            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;

            Session["SourcePage"] = "MenuManagement";
            CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true, false);

            Response.Redirect("~/Web/MenuManagement/Publish.aspx");
        }


        protected void txtMaxQuantity_TextChanged(object sender, EventArgs e)
        {
            TextBox txtMaxQuantity = (TextBox)sender;
            XmlDocument doc = GetLoadedMenus(); // new XmlDocument();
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
            XmlDocument doc = GetLoadedMenus(); // new XmlDocument();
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
            //don't waste time if parent is not visible
            if (!pnlItemEditor.Visible)
            {
                return;
            }

            //find out how many buttons we have by looping through each row
            XmlDocument doc = GetLoadedMenus();

            if (ViewState["menuId"] != null)
            {
                string menuId = ViewState["menuId"].ToString();

                XmlElement menuXml = (XmlElement)doc.DocumentElement.SelectSingleNode("/MENUS/MENU[@id='" + menuId + "']");
                if (menuXml != null && GetTemplateContinueMenu())
                {
                    //find continue menu
                    ddlContinueMenu.RemoveMenu(menuId);
                    ddlContinueMenu.SelectedMenuId = menuXml.GetAttribute("continuemenu");
                    ContinueMenuControls.Visible = true;
                }
                else
                {
                    ContinueMenuControls.Visible = false;
                }
            }
        }

        private void CopyMenu()
        {
            XmlDocument doc = new XmlDocument();

            string menuID;
            XmlElement node;
            XmlElement oNewNode;
            node = (XmlElement)Session["EOSMenuNode"];

            oNewNode = (XmlElement)node.Clone();

            // Change the ID and title for the new menu
            menuID = Convert.ToString(GetCurrentMenuCount() + 1);
            oNewNode.Attributes["id"].Value = menuID;
            oNewNode.SetAttribute("tag", string.Empty);

            // Set this equal to the new menu id
            ViewState["menuId"] = menuID;

            if (node.Attributes["title"] != null)
            {
                oNewNode.Attributes["title"].Value = "Copy of " + node.Attributes["title"].Value;
            }
            else
            {
                oNewNode.Attributes["title"].Value = "Copy of menu";
            }

            doc = GetLoadedMenus();
            XmlElement root = doc.DocumentElement;
            root.AppendChild(doc.ImportNode(oNewNode, true));

            SaveMenustoSession(doc);
            // Add the new node
            Session["EOSMenuNode"] = oNewNode;
        }


        protected void ddlMenuButton_Image_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlImage = (DropDownList)sender;
            if (ddlImage.SelectedIndex == 0)
            {
                LoadImages(ddlImage, (ddlImage.SelectedItem.Text.StartsWith("View Shared")));
            }
            SetPreviewImageName(ImagePopUpPreview1, ddlImage.Text);
        }

        protected void ddlSelectModifierPopup_Image_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlImage = (DropDownList)sender;
            if (ddlImage.SelectedIndex == 0)
            {
                LoadImages(ddlImage, (ddlImage.SelectedItem.Text.StartsWith("View Shared")));
            }
            SetPreviewImageName(ImagePopUpPreview3, ddlImage.Text);
        }

        private void CatchException(Exception ex)
        {
            base.HandleError(ex);
            //throw new Exception(ex.Message);
        }

        protected void btnQuickSort_Click(object sender, EventArgs e)
        {
            QuickSort();
            grdMenuItems.Rebind();
        }

        private void ShowAlcoholFlag()
        {
            XmlDocument menudoc = GetLoadedMenus();
            XmlDocument itemdoc = CurrentMenuValues.GetLoadedItemsXml();

            pnlAlcoholFlag.Visible = Common.API.Collections.MenusXml.AreAnyAlcoholFlagsTrue(menudoc, itemdoc);

            if (pnlAlcoholFlag.Visible)
            {
                XmlElement menusNode = (XmlElement)menudoc.SelectSingleNode("/MENUS");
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

                //after node is saved, update the drodown list and set values
                grdMenus.DataBind();

                ddlMenuButton_NextMenu.SelectedMenuId = count.ToString();
                ddlSelectModifierPopup_NextMenu.SelectedMenuId = count.ToString();
                ddlSelectOne_NextMenu.SelectedMenuId = count.ToString();
                
                //hide the popup now
                pnlPopupMenuContainer.Visible = false;

                Session["EOSNewPopupMenuNode"] = null;
            }
            catch (Exception ex)
            {
                base.HandleError(ex);
            }
        }
        
        private void SetPrevNextStateForButtonTypes()
        {

            int menuItemId = int.Parse(ViewState["menuItemId"].ToString());

            btnButtonEditorPrevious.Enabled = (menuItemId > 1);
            btnButtonEditorNext.Enabled = (menuItemId < grdMenuItems.Items.Count);
            lblButtonPageNumber.Text = menuItemId + " of " + grdMenuItems.Items.Count;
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

                if (menuItemId < grdMenuItems.Items.Count)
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
            if (Session["EOSmenuNode"] != null)
            {
                mdMenuDetailsMain.SaveLanguageText();
                mdMenuDetailsMain.SaveUpSellItem();
                mdMenuDetailsMain.SaveDetails((ViewState["menuId"] == null), GetCurrentMenuCount() + 1);

                XmlDocument doc = GetLoadedMenus();
                XmlElement root = doc.DocumentElement;

                if (Session["EOSmenuNode"] != null)
                {
                    if (ViewState["menuId"] != null)
                    {
                        XmlNode oldNode = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
                        XmlNode newNode = doc.ImportNode((XmlNode)Session["EOSMenuNode"], true);
                        root.ReplaceChild(newNode, oldNode);
                    }
                    else
                    {
                        XmlNode newNode = doc.ImportNode((XmlNode)Session["EOSMenuNode"], true);
                        root.AppendChild(newNode);
                    }

                    SaveMenustoSession(doc);

                }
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
            switch(itemPrompt.ID){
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
                XmlElement textNode = (XmlElement)itemXml.SelectSingleNode("TEXT");				
				XmlElement buttonTextNode = (XmlElement)textNode.SelectSingleNode("BUTTONTEXT");				
				buttonText = buttonTextNode.GetAttribute("buttontext");
            }
            return buttonText;
        }

        protected void chkSelectOne_Filter_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                selectOneFilters.Show(chkSelectOne_Filter.Checked, null, null);
                trSelectOne_SelectItem.Visible = !chkSelectOne_Filter.Checked;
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


            if (!CurrentUser.IsNEXTEPUser)
            {
                btnDeleteAll.Visible = false;
            }
            else if (CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_DeleteAllMenuItems) == Common.Enumerations.PermissionRights.None)
            {
                btnDeleteAll.Visible = false;
            }



        }
      
        protected void CopyMenu(object sender, EventArgs e)
        {
            try
            {
                LinkButton link = sender as LinkButton;
                ViewState["menuId"] = link.CommandArgument.ToString();
                PopulateNode();
                CopyMenu();
                HandlePanel(pnlEditor);
                PopulateNode();
                LoadEditor();
                grdMenus.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void EditMenu(object sender, EventArgs e)
        {
            try
            {
                LinkButton link = sender as LinkButton;
                ViewState["menuId"] = link.CommandArgument.ToString();
                HandlePanel(pnlEditor);
                PopulateNode();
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
                RemoveMenu(button.CommandArgument.ToString());
                grdMenus.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void EditMenuItems(object sender, EventArgs e)
        {
            try
            {
                LinkButton link = sender as LinkButton;
                ViewMenuItems(link.CommandArgument.ToString());
                grdMenuItems.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void grdMenus_OnItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridDataItem)
                {
                    GridDataItem dataItem = e.Item as GridDataItem;
                    SetItemsButtonProperties(dataItem);
                    SetRemoveButtonProperties(dataItem);
                }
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

                Grid.MoveMenuToPosition(sourceId, destinationId, moveAbove, MoveMenuUp, MoveMenuDown);

                grdMenus.Rebind();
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

        private void SetItemsButtonProperties(GridDataItem dataItem)
        {
            try
            {
                string id = dataItem.GetDataKeyValue("id").ToString();
                LinkButton items = (LinkButton)dataItem.FindControl("lnkMenuItems");
                items.Enabled = TemplatePopulated(id);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void SetRemoveButtonProperties(GridDataItem dataItem)
        {
            try
            {
                string id = dataItem.GetDataKeyValue("id").ToString();
                ImageButton delete = (ImageButton)dataItem.FindControl("btnRemoveMenu");
                LinkButton copy = (LinkButton)dataItem.FindControl("lnkCopyMenu");
                LinkButton lnkEditMenu = (LinkButton)dataItem.FindControl("lnkEditMenu");

                if (ExistsInMenuItems(id) || ExistsInMenu(id))
                {
                    delete.Visible = false;
                    delete.Enabled = false;
                }

                if (!canEditItems)
                {
                    delete.Enabled = false;
                    delete.Visible = false;
                    copy.Enabled = false;
                    copy.Visible = false;
                    lnkEditMenu.Enabled = false;
                    lnkEditMenu.Visible = false;
                }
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

                int destinationId = (int)dest.GetDataKeyValue("buttonnumber");
                int sourceId = (int)source.GetDataKeyValue("buttonnumber");

                bool moveAbove = (e.DropPosition == GridItemDropPosition.Above);

                Grid.MoveMenuToPosition(sourceId, destinationId, moveAbove, MoveMenuItemUp, MoveMenuItemDown);

                grdMenuItems.Rebind();
            }

            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void EnableMenuItems(object sender, EventArgs e)
        {
            try
            {
                ImageButton edit = sender as ImageButton;
                EditMenuItemEnabled(edit.CommandArgument);
                grdMenuItems.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void EditMenuItem(object sender, EventArgs e)
        {
            try
            {
                LinkButton edit = sender as LinkButton;
                ViewState["menuItemId"] = edit.CommandArgument;
                PopulateMenuItemNode();
                HandlePanel(pnlButtonEditor);
                HandleButtonType();

            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        #region multimenu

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
            MultiMenuSelectOneChildren.Columns.Add("modifymenu");
            try
            {
                XmlElement menuItemXml = (XmlElement)Session["EOSMenuItemNode"];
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
                        SelectOneChildProperties["modifymenu"] = selectOne.Attributes["modifymenu"].Value;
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
                XmlElement menuItemXml = (XmlElement)Session["EOSMenuItemNode"];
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
                XmlElement menuItemXml = (XmlElement)Session["EOSMenuItemNode"];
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
                selectOneEle.SetAttribute("modifymenu", userControl.ModifierMenuId);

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
            XmlElement menuItemXml = (XmlElement)Session["EOSMenuItemNode"];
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

                XmlElement menuItemXml = (XmlElement)Session["EOSMenuItemNode"];
                XmlElement multiMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MULTIMENUBUTTON");
                string buttonNumber = ((e.Item as GridEditableItem).GetDataKeyValue("buttonnumber").ToString());
                XmlNode relevantNode = multiMenuXml.SelectSingleNode("./MENUITEM[@buttontype='SELECTONE'][@buttonnumber='" + buttonNumber + "']");

                relevantNode.FirstChild.Attributes["posid"].Value = userControl.SelectedItemPOSId;
                relevantNode.FirstChild.Attributes["pricelevel"].Value = userControl.PriceLevel.ToString();
                relevantNode.FirstChild.Attributes["showpriceflag"].Value = userControl.ShowPrice.ToString().ToLower();
                relevantNode.FirstChild.Attributes["nextmenu"].Value = userControl.NextMenuId;
                relevantNode.FirstChild.Attributes["modifymenu"].Value = userControl.ModifierMenuId;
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
                if (Session["EOSMenuItemNode"] == null)
                {
                    e.Canceled = true;
                }
            }
        }

        protected void ReorderButtonNumbers()
        {
            XmlElement menuItemXml = (XmlElement)Session["EOSMenuItemNode"];
            XmlElement multiMenuXml = (XmlElement)menuItemXml.SelectSingleNode("./MULTIMENUBUTTON");

            int counter = 1;
            XmlNodeList allMenuItemNodes = multiMenuXml.SelectNodes("./MENUITEM");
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
            XmlDocument _itemsDoc = ItemsXml; // new XmlDocument();
            //_itemsDoc.LoadXml(Session["LoadedItemsXml"].ToString());
            XmlElement itemsEle = _itemsDoc.DocumentElement;
            string posid = sender.ToString();
            string text = string.Empty;
            XmlElement itemXml = (XmlElement)itemsEle.SelectSingleNode("./ITEM[@posid='" + posid + "']");
            XmlElement textNode = (XmlElement)itemXml.SelectSingleNode("TEXT");
            XmlElement buttonTextNode = (XmlElement)textNode.SelectSingleNode("BUTTONTEXT");
            text = buttonTextNode.GetAttribute("buttontext") + " - " + posid;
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
            XmlDocument _menusDoc = GetLoadedMenus();
            XmlElement menusEle = _menusDoc.DocumentElement;
            string text = String.Empty;
            XmlNode menusNode = menusEle.SelectSingleNode("/MENUS/MENU[@id='" + menuValue.ToString() + "']");
            text = menusNode.Attributes["title"].Value + " - " + menuValue.ToString();
            return text;
        }

        public string GetModifyMenuValue(object sender)
        {
            string text = String.Empty;
            string menuValue = (String)sender;
            if (!string.IsNullOrEmpty(menuValue))
            {
                XmlDocument _menusDoc = GetLoadedMenus();
                XmlElement menusEle = _menusDoc.DocumentElement;
                XmlNode menusNode = menusEle.SelectSingleNode("/MENUS/MENU[@id='" + menuValue.ToString() + "']");
                text = menusNode.Attributes["title"].Value + " - " + menuValue.ToString();
            }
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

        protected void ddlMultiMenuButton_Language_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlLanguage = (DropDownList)sender;
            SaveMultiMenuButtonLanguageText(ViewState["menuButtonLanguageId"].ToString());
            ViewState["menuButtonLanguageId"] = ddlLanguage.SelectedValue;
            LoadMultiMenuButtonLanguageText(ddlLanguage.SelectedValue);
        }

        private void SaveMultiMenuButtonLanguageText(string languageId)
        {
            XmlNode node = (XmlNode)Session["EOSMenuItemNode"];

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

            Session["EOSMenuItemNode"] = node;
        }

        private void LoadMultiMenuButtonLanguageText(string languageId)
        {
            XmlNode node;
            node = (XmlNode)Session["EOSMenuItemNode"];
            ddlMultiMenuButton_Language.SelectedValue = languageId;
            txtMultiMenuButton_ButtonText.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./MULTIMENUBUTTON/BUTTONTEXT[@languageid='" + languageId + "']"), "buttontext");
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

            //save or clear any actions for this menu button
            mmbButtonActions.Save();

            SaveMenustoSession(doc);
        }


        private void LoadMultiMenuButton(XmlNode node)
        {
            //ddlMultiMenuButton_Image.
            ViewState["menuButtonLanguageId"] = "English";
            LoadMultiMenuButtonLanguageText("English");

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
            if (XmlUtility.GetAttributeValue(oMultiMenuButtonNode, "showprice1flag") == "true")
            {
                chkMultiMenuButton_ShowPrice1.Checked = true;
            }
            else
            {
                chkMultiMenuButton_ShowPrice1.Checked = false;
            }

            //load show price 2
            if (XmlUtility.GetAttributeValue(oMultiMenuButtonNode, "showprice2flag") == "true")
            {
                chkMultiMenuButton_ShowPrice2.Checked = true;
            }
            else
            {
                chkMultiMenuButton_ShowPrice2.Checked = false;
            }

            //load show price 3
            if (XmlUtility.GetAttributeValue(oMultiMenuButtonNode, "showprice2flag") == "true")
            {
                chkMultiMenuButton_ShowPrice3.Checked = true;
            }
            else
            {
                chkMultiMenuButton_ShowPrice3.Checked = false;
            }

            if (XmlUtility.GetAttributeValue(oMultiMenuButtonNode, "showdescription") == "true")
            {
                chkMultiMenuButton_ShowDescription.Checked = true;
            }
            else
            {
                chkMultiMenuButton_ShowDescription.Checked = false;
            }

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
        }

        protected void ddlMultiMenuButton_Image_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlImage = (DropDownList)sender;
            if (ddlImage.SelectedIndex == 0)
            {
                LoadImages(ddlImage, (ddlImage.SelectedItem.Text.StartsWith("View Shared")));
            }
            SetPreviewImageName(ImagePopUpPreview4, ddlImage.Text);
        }

      
        #endregion

        //Delete all menu items from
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
            ddlSelectModifierPopup_NextMenu.ReloadMenus();
            ddlSelectOne_ModifyMenu.ReloadMenus();
            ddlMultiMenuButton_NextMenu.ReloadMenus();
        }

        protected XmlElement mbButtonActions_GetButtonNode()
        {
            try
            {
                XmlNode node = (XmlNode)Session["EOSMenuItemNode"];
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
    }
}
