using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    /// <summary>
    /// a common base class for EOSMenus and Menus so they can share stuff to cut down on code duplication/// 
    /// most of the functions in here are very old code refactored into this class.
    /// thus the apparent mess and some old school naming that hasn't been cleaned up yet
    /// 
    /// Moving as much here as reasonable cut down on the heavy code duplication between EOSMenus.aspx and Menus.aspx
    /// </summary>
    public abstract class BaseMenusPage : BasePage
    {
        protected abstract string SessionNameMenuNode { get; }
        protected abstract void LoadMenuItems();
        protected abstract RadGrid MenuItemsGrid { get; }
        protected abstract void ShowMenuEditor();
        public abstract void ShowAddMenuPopup();
        public abstract void MenuXMLUpdated();

        public abstract bool IsEOS { get; }
        
        protected XmlDocument ItemsXml
        {
            get
            {
                return CurrentMenuValues.GetLoadedItemsXml();
            }
        }

        public void SetPriceLevel(Control itemPrompt, string selectedPOSID)
        {
            //DropDownList ddlItem = (DropDownList)sender;
            DropDownList ddlPriceLevel = GetPriceLevelDropdown(itemPrompt);

            if (selectedPOSID != null && selectedPOSID.Length > 0)
            {
                string posid = selectedPOSID;

                XmlElement root = ItemsXml.DocumentElement;
                XmlElement node = (XmlElement)root.SelectSingleNode("//ITEMS/ITEM[@posid='" + posid + "']");
            }

            if (CurrentMenuValues.CurrentOrderProcess.PriceLevels.Count <= 1)
            {
                ddlPriceLevel.Items.Clear();
                return;
            }

            PopulatePriceLevelsForItem(selectedPOSID, ddlPriceLevel);
        }

        protected DropDownList GetPriceLevelDropdown(Control ddlItem)
        {
            string controlName = ddlItem.ID + "_PriceLevel";
            return (DropDownList)ddlItem.Parent.FindControl(controlName);
        }

        public void LoadPiceLevel(ItemPrompt ddlItem, XmlElement buttonNode, string posidAttribute)
        {
            DropDownList ddlPriceLevel = GetPriceLevelDropdown(ddlItem);
            if (ddlPriceLevel == null)
            {
                return;
            }

            if (CurrentMenuValues.CurrentOrderProcess.PriceLevels.Count <= 1 || buttonNode == null)
            {
                ddlPriceLevel.Items.Clear();
                ddlPriceLevel.Visible = false;
                return;
            }

            //if (ddlPriceLevel.Items.Count == 0)
            //{
            PopulatePriceLevelsForItem(ddlItem.SelectedPOSID, ddlPriceLevel);
            //}

            if (ddlPriceLevel.Visible && ddlPriceLevel.Items.Count > 0)
            {
                string priceLevel = posidAttribute.Replace("posid", "pricelevel");
                string priceLevelValue = buttonNode.GetAttribute(priceLevel);

                ListItem selectedItem = ddlPriceLevel.Items.FindByValue(priceLevelValue);
                if (selectedItem != null)
                {
                    ddlPriceLevel.SelectedValue = selectedItem.Value;
                }
            }
        }

        public void SetButtonText(Control ddlItem, string selectedPOSID)            
        {
            switch (ddlItem.ID)
            {
                case "ddlLessMore_LessItem":
                case "ddlLessMore_NormalItem":
                case "ddlLessMore_MoreItem":
                    {
                        ItemPrompt ddlLessMore_LessItem = (ItemPrompt)ddlItem.Parent.FindControl("ddlLessMore_LessItem");
                        Label lblLessMore_LessItemButtonText = (Label)ddlItem.Parent.FindControl("lblLessMore_LessItemButtonText");
                        lblLessMore_LessItemButtonText.Text = GetButtonText(ddlLessMore_LessItem.SelectedPOSID);

                        ItemPrompt ddlLessMore_NormalItem = (ItemPrompt)ddlItem.Parent.FindControl("ddlLessMore_NormalItem");
                        Label lblLessMore_NormalItemButtonText = (Label)ddlItem.Parent.FindControl("lblLessMore_NormalItemButtonText");
                        lblLessMore_NormalItemButtonText.Text = GetButtonText(ddlLessMore_NormalItem.SelectedPOSID);

                        ItemPrompt ddlLessMore_MoreItem = (ItemPrompt)ddlItem.Parent.FindControl("ddlLessMore_MoreItem");
                        Label lblLessMore_MoreItemButtonText = (Label)ddlItem.Parent.FindControl("lblLessMore_MoreItemButtonText");
                        lblLessMore_MoreItemButtonText.Text = GetButtonText(ddlLessMore_MoreItem.SelectedPOSID);
                        break;
                    }
				case "ddlNoneNormalExtra_NoneItem":
                case "ddlNoneNormalExtra_NormalItem":
                case "ddlNoneNormalExtra_ExtraItem":
                    {
                        ItemPrompt ddlNoneNormalExtra_NoneItem = (ItemPrompt)ddlItem.Parent.FindControl("ddlNoneNormalExtra_NoneItem");
                        Label lblNoneNormalExtra_NoneItem_ButtonText = (Label)ddlItem.Parent.FindControl("lblNoneNormalExtra_NoneItem_ButtonText");
                        lblNoneNormalExtra_NoneItem_ButtonText.Text = GetButtonText(ddlNoneNormalExtra_NoneItem.SelectedPOSID);

                        ItemPrompt ddlNoneNormalExtra_NormalItem = (ItemPrompt)ddlItem.Parent.FindControl("ddlNoneNormalExtra_NormalItem");
                        Label lblNoneNormalExtra_NormalItem_ButtonText = (Label)ddlItem.Parent.FindControl("lblNoneNormalExtra_NormalItem_ButtonText");
                        lblNoneNormalExtra_NormalItem_ButtonText.Text = GetButtonText(ddlNoneNormalExtra_NormalItem.SelectedPOSID);

                        ItemPrompt ddlNoneNormalExtra_ExtraItem = (ItemPrompt)ddlItem.Parent.FindControl("ddlNoneNormalExtra_ExtraItem");
                        Label lblNoneNormalExtra_ExtraItem_ButtonText = (Label)ddlItem.Parent.FindControl("lblNoneNormalExtra_ExtraItem_ButtonText");
                        lblNoneNormalExtra_ExtraItem_ButtonText.Text = GetButtonText(ddlNoneNormalExtra_ExtraItem.SelectedPOSID);
                        break;
                    }
                case "ddlSelectMany_Item_PriceLevel":
                    {
                        ItemPrompt ddlSelectMany_Item_PriceLevel = (ItemPrompt)ddlItem.Parent.FindControl("ddlSelectMany_Item_PriceLevel");
                        Label lblSelectMany_Item_ButtonText = (Label)ddlItem.Parent.FindControl("lblSelectMany_Item_ButtonText");
                        lblSelectMany_Item_ButtonText.Text = GetButtonText(ddlSelectMany_Item_PriceLevel.SelectedPOSID);
                        break;
                    }
				case "ddlSelectMany_Item":
					{
						ItemPrompt ddlSelectMany_Item = (ItemPrompt)ddlItem.Parent.FindControl("ddlSelectMany_Item");
						Label lblSelectMany_Item_ButtonText = (Label)ddlItem.Parent.FindControl("lblSelectMany_Item_ButtonText");
						lblSelectMany_Item_ButtonText.Text = GetButtonText(ddlSelectMany_Item.SelectedPOSID);
						break;
					}
			}
        }

		public string GetButtonText(string posId)
        {
            string buttonText = GetItemByPOSID(posId);
            if (buttonText.Contains("ZZZZZZZZZZ"))
            {
                buttonText = "";
            }
            return buttonText;
        }

        protected void PopulatePriceLevelsForItem(string itemValue, DropDownList ddlPriceLevel)
        {
            CurrentMenuValues.PopulatePriceLevelsForItem(itemValue, ddlPriceLevel);
        }

        public void ViewMenuItems(string menuId)
        {
            ViewState["menuId"] = menuId;
            PopulateNode();
            Session["templateName"] = GetTemplateName();
            ShowMenuEditor();
            LoadMenuItems();
            MenuItemsGrid.DataSource = null;
            MenuItemsGrid.Rebind();
        }

        protected string GetTemplateName()
        {
            try
            {
                XmlNode node = (XmlNode)Session[SessionNameMenuNode];
                return node?.Attributes["template"].Value ?? string.Empty;
            }
            catch
            {
                return String.Empty;
            }
        }

        protected void PopulateNode()
        {
            XmlNode node;
            if (ViewState["menuId"] == null)
            {
                node = CreateEmptyMenuNode();
            }
            else
            {
                XmlDocument doc = CurrentMenuValues.GetLoadedMenus(IsEOS);
                XmlElement root = doc.DocumentElement;
                node = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");
            }

            Session[SessionNameMenuNode] = node;
        }

        public virtual XmlElement CreateEmptyMenuNode()
        {
            XmlDocument doc = GetLoadedMenus();
            XmlElement root = doc.DocumentElement;

            //menu element
            XmlElement oMenuElem = doc.CreateElement("MENU");

            //loop through each language and add text
            foreach (DataRow dr in Common.API.Collections.SystemXml.GetLanguages(Session["loadedSystemXml"].ToString()).Rows)
            {
                XmlElement oHeaderElem = doc.CreateElement("HEADER");
                XmlAttribute oLanguageIdAttr = doc.CreateAttribute("languageid");
                XmlAttribute oHeaderTextAttr = doc.CreateAttribute("headertext");
                oLanguageIdAttr.Value = dr["Name"].ToString();
                oHeaderTextAttr.Value = String.Empty;

                oHeaderElem.Attributes.Append(oLanguageIdAttr);
                oHeaderElem.Attributes.Append(oHeaderTextAttr);

                oMenuElem.AppendChild(oHeaderElem);
            }

            XmlAttribute oContinueMenuAttr = doc.CreateAttribute("continuemenu");
            XmlAttribute oIdAttr = doc.CreateAttribute("id");
            XmlAttribute oTitleAttr = doc.CreateAttribute("title");
            XmlAttribute oTemplateAttr = doc.CreateAttribute("template");
            XmlAttribute oVoiceoverAttr = doc.CreateAttribute("voiceover");
            XmlAttribute oAlcoholAttr = doc.CreateAttribute("alcohol");
            XmlAttribute oUpsellAttr = doc.CreateAttribute("upsell");

            oContinueMenuAttr.Value = String.Empty;
            oIdAttr.Value = String.Empty;
            oTitleAttr.Value = String.Empty;
            oTemplateAttr.Value = String.Empty;
            oVoiceoverAttr.Value = String.Empty;
            oAlcoholAttr.Value = "false";
            oUpsellAttr.Value = "false";

            oMenuElem.Attributes.Append(oContinueMenuAttr);
            oMenuElem.Attributes.Append(oIdAttr);
            oMenuElem.Attributes.Append(oTitleAttr);
            oMenuElem.Attributes.Append(oTemplateAttr);
            oMenuElem.Attributes.Append(oVoiceoverAttr);
            oMenuElem.Attributes.Append(oAlcoholAttr);
            oMenuElem.Attributes.Append(oUpsellAttr);

            return oMenuElem;
        }


        public XmlDocument GetLoadedMenus()
        {
            return CurrentMenuValues.GetLoadedMenus(IsEOS);
        }

        public void SaveMenustoSession(XmlDocument menuDoc)
        {
            CurrentMenuValues.SaveMenustoSession(menuDoc, IsEOS);
            MenuXMLUpdated();
        }

        public string GetLoadedMenusAsString()
        {
            return CurrentMenuValues.GetLoadedMenusAsString(IsEOS);
        }

        protected void SetAlcoholFlag(XmlElement menusNode, ImageButton lnkEnableAlcohol)
        {
            if (menusNode.GetAttribute("alcoholflag") == "true")
            {
                lnkEnableAlcohol.ImageUrl = "~/Images/enable.png";
                lnkEnableAlcohol.ToolTip = "The Sale of Alcohol is Enabled. Click to Disable.";
            }
            else
            {
                lnkEnableAlcohol.ImageUrl = "~/Images/Disable.png";
                lnkEnableAlcohol.ToolTip = "The Sale of Alcohol is Disabled. Click to Enable.";
            }
        }

        /// <summary>
		/// This will return the button text for the posid if found.  If it can't be found it
		/// return a string of ZZZZZZZZZZ and a guid added.
		/// </summary>
		/// <param name="posid">POSID for the item to get the button text for.</param>
		/// <returns></returns>
		public string GetItemByPOSID(string posid)
        {
            if (posid != String.Empty)
            {
                XmlElement root = ItemsXml.DocumentElement;
                XmlNode node = root.SelectSingleNode("//ITEMS/ITEM[@posid='" + posid + "']");

                // Make sure a node was found before 
                // trying to use it.
                if (node != null)
                {
                    foreach (XmlNode n in node.ChildNodes)
                    {
                        if (n.LocalName.ToUpper() == "TEXT")
                        {
                            foreach (XmlNode n2 in n.ChildNodes)
                            {
                                if (n2.LocalName.ToUpper() == "BUTTONTEXT")
                                {
                                    return n2.Attributes["buttontext"].Value.ToString();
                                }
                            }
                        }
                    }

                    return GetTempKey();
                }
                else
                {
                    return GetTempKey();
                }
            }
            else
            {
                return GetTempKey();
            }
        }

		protected string GetTempKey()
        {
            // This will ensure the unfinished item is at the bottom of the list.
            return "ZZZZZZZZZZ" + Guid.NewGuid().ToString();
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.MenuManagement_Access; }
        }

        protected void MoveMenuUp(string id)
        {
            XmlDocument doc = GetLoadedMenus();

            string id1 = id;
            string id2 = Convert.ToString(Convert.ToInt32(id) - 1);

            XmlElement root = doc.DocumentElement;
            XmlNode node1 = root.SelectSingleNode("/MENUS/MENU[@id='" + id1 + "']");
            XmlNode node2 = root.SelectSingleNode("/MENUS/MENU[@id='" + id2 + "']");

            //change all nodes that use either id as a continue menu or nextmenu attribute
            XmlNodeList nodeListContinueMenus1 = root.SelectNodes("/MENUS/MENU[@continuemenu='" + id1 + "']");
            XmlNodeList nodeListContinueMenus2 = root.SelectNodes("/MENUS/MENU[@continuemenu='" + id2 + "']");
            XmlNodeList nodeListNoThanksMenus1 = root.SelectNodes("/MENUS/MENU[@nothanksmenu='" + id1 + "']");
            XmlNodeList nodeListNoThanksMenus2 = root.SelectNodes("/MENUS/MENU[@nothanksmenu='" + id2 + "']");
            XmlNodeList nodeListNextMenus1 = root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@nextmenu='" + id1 + "']");
            XmlNodeList nodeListNextMenus2 = root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@nextmenu='" + id2 + "']");
            XmlNodeList nodeListSoftKeys1 = null;
            XmlNodeList nodeListSoftKeys2 = null;

            XmlNodeList modMenuList1 = root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@modifymenu='" + id1 + "']");
            XmlNodeList modMenuList2 = root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@modifymenu='" + id2 + "']");

            //select nodes that are selectone children of multimenubuttons with nextmenu attributes subject to this move
            XmlNodeList multiMenuSelectOneChildren1 = root.SelectNodes("/MENUS/MENU/MENUITEM/MULTIMENUBUTTON/MENUITEM/SELECTONE[@nextmenu='" + id1 + "']");
            XmlNodeList multiMenuSelectOneChildren2 = root.SelectNodes("/MENUS/MENU/MENUITEM/MULTIMENUBUTTON/MENUITEM/SELECTONE[@nextmenu='" + id2 + "']");


            try
            {
                nodeListSoftKeys1 = root.SelectNodes("/MENUS/SOFTKEYS/SOFTKEY/[@nextmenu='" + id1 + "']");
                nodeListSoftKeys2 = root.SelectNodes("/MENUS/SOFTKEYS/SOFTKEY/[@nextmenu='" + id2 + "']");
            }
            catch (Exception)
            {
                // The nodes were not found.
            }


            //loop through each node and update attributes
            foreach (XmlNode oContinueMenu1 in nodeListContinueMenus1)
            {
                oContinueMenu1.Attributes["continuemenu"].Value = "0";
            }

            foreach (XmlNode oContinueMenu2 in nodeListContinueMenus2)
            {
                oContinueMenu2.Attributes["continuemenu"].Value = id1;
            }

            foreach (XmlNode oContinueMenuNode in root.SelectNodes("/MENUS/MENU[@continuemenu='0']"))
            {
                oContinueMenuNode.Attributes["continuemenu"].Value = id2;
            }

            foreach (XmlNode oNoThanksMenu1 in nodeListNoThanksMenus1)
            {
                oNoThanksMenu1.Attributes["nothanksmenu"].Value = "0";
            }

            foreach (XmlNode oNoThanksMenu2 in nodeListNoThanksMenus2)
            {
                oNoThanksMenu2.Attributes["nothanksmenu"].Value = id1;
            }

            foreach (XmlNode oNoThanksNode in root.SelectNodes("/MENUS/MENU[@nothanksmenu='0']"))
            {
                oNoThanksNode.Attributes["nothanksmenu"].Value = id2;
            }

            foreach (XmlNode oNextMenu1 in nodeListNextMenus1)
            {
                oNextMenu1.Attributes["nextmenu"].Value = "0";
            }

            foreach (XmlNode oNextMenu2 in nodeListNextMenus2)
            {
                oNextMenu2.Attributes["nextmenu"].Value = id1;
            }

            foreach (XmlNode oNextMenuNode in root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@nextmenu='0']"))
            {
                oNextMenuNode.Attributes["nextmenu"].Value = id2;
            }

            foreach (XmlNode modMenu in modMenuList1)
            {
                modMenu.Attributes["modifymenu"].Value = "0";
            }

            foreach (XmlNode modMenu in modMenuList2)
            {
                modMenu.Attributes["modifymenu"].Value = id1;
            }

            foreach (XmlNode modMenu in root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@modifymenu='0']"))
            {
                modMenu.Attributes["modifymenu"].Value = id2;
            }

            // Make sure the nodes exist first.
            if ((nodeListSoftKeys1 != null) && (nodeListSoftKeys2 != null))
            {
                // Update the Softkeys
                foreach (XmlNode oNextSoftKey1 in nodeListSoftKeys1)
                {
                    oNextSoftKey1.Attributes["nextmenu"].Value = "0";
                }

                foreach (XmlNode oNextSoftKey2 in nodeListNextMenus2)
                {
                    oNextSoftKey2.Attributes["nextmenu"].Value = id1;
                }

                foreach (XmlNode oNextSoftKey in root.SelectNodes("/MENUS/SOFTKEYS/SOFTKEY/[@nextmenu='0']"))
                {
                    oNextSoftKey.Attributes["nextmenu"].Value = id2;
                }
            }

            //Move Node
            root.InsertBefore(node1, node2);

            try
            {
                //switch attribute values
                node1.Attributes["id"].Value = id2;
                node2.Attributes["id"].Value = id1;
            }
            catch (Exception ex)
            {
                //Just eat. Fixes bug where menu id are not contiguous and node2 becomes null.
                Console.Write(ex.Message);
            }

            //update the nextmenu id for each selectone child of any affected multimenubutton
            foreach (XmlNode child in multiMenuSelectOneChildren1)
            {
                child.Attributes["nextmenu"].Value = "0";
            }
            foreach (XmlNode child in multiMenuSelectOneChildren2)
            {
                child.Attributes["nextmenu"].Value = id1;
            }
            foreach (XmlNode child in root.SelectNodes("/MENUS/MENU/MENUITEM/MULTIMENUBUTTON/MENUITEM/SELECTONE[@nextmenu='0']"))
            {
                child.Attributes["nextmenu"].Value = id2;
            }

            SaveMenustoSession(doc);
        }

        protected void MoveMenuDown(string id)
        {
            XmlDocument doc = GetLoadedMenus();

            string id1 = id;
            string id2 = Convert.ToString(Convert.ToInt32(id) + 1);

            XmlElement root = doc.DocumentElement;
            XmlNode node1 = root.SelectSingleNode("/MENUS/MENU[@id='" + id1 + "']");
            XmlNode node2 = root.SelectSingleNode("/MENUS/MENU[@id='" + id2 + "']");

            //change all nodes that use either id as a continue menu or nextmenu attribute
            XmlNodeList nodeListContinueMenus1 = root.SelectNodes("/MENUS/MENU[@continuemenu='" + id1 + "']");
            XmlNodeList nodeListContinueMenus2 = root.SelectNodes("/MENUS/MENU[@continuemenu='" + id2 + "']");
            XmlNodeList nodeListNoThanksMenus1 = root.SelectNodes("/MENUS/MENU[@nothanksmenu='" + id1 + "']");
            XmlNodeList nodeListNoThanksMenus2 = root.SelectNodes("/MENUS/MENU[@nothanksmenu='" + id2 + "']");
            XmlNodeList nodeListNextMenus1 = root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@nextmenu='" + id1 + "']");
            XmlNodeList nodeListNextMenus2 = root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@nextmenu='" + id2 + "']");
            XmlNodeList nodeListSoftKeys1 = null;
            XmlNodeList nodeListSoftKeys2 = null;
           
            //select nodes that are selectone children of multimenubuttons with nextmenu attributes subject to this move
            XmlNodeList multiMenuSelectOneChildren1 = root.SelectNodes("/MENUS/MENU/MENUITEM/MULTIMENUBUTTON/MENUITEM/SELECTONE[@nextmenu='" + id1 + "']");
            XmlNodeList multiMenuSelectOneChildren2 = root.SelectNodes("/MENUS/MENU/MENUITEM/MULTIMENUBUTTON/MENUITEM/SELECTONE[@nextmenu='" + id2 + "']");

            XmlNodeList modMenuList1 = root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@modifymenu='" + id1 + "']");
            XmlNodeList modMenuList2 = root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@modifymenu='" + id2 + "']");

            try
            {
                nodeListSoftKeys1 = root.SelectNodes("/MENUS/SOFTKEYS/SOFTKEY/[@nextmenu='" + id1 + "']");
                nodeListSoftKeys2 = root.SelectNodes("/MENUS/SOFTKEYS/SOFTKEY/[@nextmenu='" + id2 + "']");
            }
            catch (Exception)
            {
                // The nodes were not found.
            }

            //loop through each node and update attributes
            foreach (XmlNode oContinueMenu1 in nodeListContinueMenus1)
            {
                oContinueMenu1.Attributes["continuemenu"].Value = "0";
            }

            foreach (XmlNode oContinueMenu2 in nodeListContinueMenus2)
            {
                oContinueMenu2.Attributes["continuemenu"].Value = id1;
            }

            foreach (XmlNode oContinueMenuNode in root.SelectNodes("/MENUS/MENU[@continuemenu='0']"))
            {
                oContinueMenuNode.Attributes["continuemenu"].Value = id2;
            }

            foreach (XmlNode oNoThanksMenu1 in nodeListNoThanksMenus1)
            {
                oNoThanksMenu1.Attributes["nothanksmenu"].Value = "0";
            }

            foreach (XmlNode oNoThanksMenu2 in nodeListNoThanksMenus2)
            {
                oNoThanksMenu2.Attributes["nothanksmenu"].Value = id1;
            }

            foreach (XmlNode oNoThanksNode in root.SelectNodes("/MENUS/MENU[@nothanksmenu='0']"))
            {
                oNoThanksNode.Attributes["nothanksmenu"].Value = id2;
            }

            foreach (XmlNode oNextMenu1 in nodeListNextMenus1)
            {
                oNextMenu1.Attributes["nextmenu"].Value = "0";
            }

            foreach (XmlNode oNextMenu2 in nodeListNextMenus2)
            {
                oNextMenu2.Attributes["nextmenu"].Value = id1;
            }

            foreach (XmlNode oNextMenuNode in root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@nextmenu='0']"))
            {
                oNextMenuNode.Attributes["nextmenu"].Value = id2;
            }


            foreach (XmlNode modMenu in modMenuList1)
            {
                modMenu.Attributes["modifymenu"].Value = "0";
            }

            foreach (XmlNode modMenu in modMenuList2)
            {
                modMenu.Attributes["modifymenu"].Value = id1;
            }

            foreach (XmlNode modMenu in root.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@modifymenu='0']"))
            {
                modMenu.Attributes["modifymenu"].Value = id2;
            }

            // Make sure the nodes exist first.
            if ((nodeListSoftKeys1 != null) && (nodeListSoftKeys2 != null))
            {
                // Update the Softkeys
                foreach (XmlNode oNextSoftKey1 in nodeListSoftKeys1)
                {
                    oNextSoftKey1.Attributes["nextmenu"].Value = "0";
                }

                foreach (XmlNode oNextSoftKey2 in nodeListNextMenus2)
                {
                    oNextSoftKey2.Attributes["nextmenu"].Value = id1;
                }

                foreach (XmlNode oNextSoftKey in root.SelectNodes("/MENUS/SOFTKEYS/SOFTKEY/[@nextmenu='0']"))
                {
                    oNextSoftKey.Attributes["nextmenu"].Value = id2;
                }
            }

            //Move Node
            root.InsertAfter(node1, node2);


            //update the nextmenu id for each selectone child of any affected multimenubutton
            foreach (XmlNode child in multiMenuSelectOneChildren1)
            {
                child.Attributes["nextmenu"].Value = "0";
            }
            foreach (XmlNode child in multiMenuSelectOneChildren2)
            {
                child.Attributes["nextmenu"].Value = id1;
            }

            foreach (XmlNode child in root.SelectNodes("/MENUS/MENU/MENUITEM/MULTIMENUBUTTON/MENUITEM/SELECTONE[@nextmenu='0']"))
            {
                child.Attributes["nextmenu"].Value = id2;
            }

            try
            { 
                //switch id attribute values
                node1.Attributes["id"].Value = id2;
                node2.Attributes["id"].Value = id1;
            }
            catch (Exception ex)
            {
                //Just eat. Fixes bug where menu id are not contiguous and node2 becomes null.
                Console.Write(ex.Message);
            }

            SaveMenustoSession(doc);

        }

        //This function is also used by menu details.
        public void MoveMenuToPosition(int menuId, int newPosition, bool moveBefore)
        {
            NEXTEP.Gateway.Common.Utilities.Grid.MoveMenuToPosition(menuId, newPosition, moveBefore, MoveMenuUp, MoveMenuDown);
        }

        protected int GetCurrentMenuCount()
        {
            XmlDocument doc = GetLoadedMenus();
            int count = doc.DocumentElement.SelectNodes("./MENU").Count;
            return count;
        }


        protected Boolean ExistsInMenuItems(string id)
        {
            try
            {
                return GetLoadedMenusAsString().Contains("nextmenu=\"" + id + "\"");
            }
            catch
            {
                return false;
            }
        }

        protected Boolean ExistsInMenu(string id)
        {
            try
            {
                string menuXml = GetLoadedMenusAsString();
                return (menuXml.Contains("continuemenu=\"" + id + "\"") || menuXml.Contains("modifymenu=\"" + id + "\""));
            }
            catch
            {
                return false;
            }
        }


        protected void QuickSort()
        {
            System.Collections.SortedList sl = new System.Collections.SortedList();

            XmlDocument doc = GetLoadedMenus();
            XmlElement root = doc.DocumentElement;
            XmlNode oStartNode = root.SelectSingleNode("/MENUS/MENU[@id='" + ViewState["menuId"].ToString() + "']");

            // Loop through all items for this menu and add them to the sorted list.
            foreach (XmlNode node in oStartNode.SelectNodes("./MENUITEM"))
            {
                // If the item was not full setup it will may not have any child nodes.
                if (node.ChildNodes.Count > 0)
                {
                    foreach (XmlNode n in node.ChildNodes)
                    {
                        if (n.ChildNodes.Count > 0)
                        {
                            foreach (XmlNode n2 in n.ChildNodes)
                            {
                                if (n2.LocalName.ToUpper() == "BUTTONTEXT")
                                {
                                    sl.Add(n2.Attributes["buttontext"].Value.ToString() + node.Attributes["buttonnumber"].Value.ToString(), node);
                                    break;
                                }
                            }
                        }
                        else
                        {
                            string itemButtonText = string.Empty;

                            // If the items has more than one posid then get the buttontext for the 2nd posid.
                            // otherwise get the buttontext for the first posid.
                            if (n.Attributes["posid2"] != null)
                            {
                                itemButtonText = GetItemByPOSID(n.Attributes["posid2"].Value.ToString()) + n.Attributes["posid2"].Value.ToString();
                            }
                            else
                            {
                                if (n.Attributes["posid"] != null)
                                {
                                    itemButtonText = GetItemByPOSID(n.Attributes["posid"].Value.ToString()) + n.Attributes["posid"].Value.ToString();
                                }
                                else
                                {
                                    sl.Add(GetTempKey(), node);
                                }
                            }

                            if (itemButtonText != string.Empty)
                            {
                                sl.Add(itemButtonText + Guid.NewGuid().ToString(), node);
                            }
                            else
                            {
                                sl.Add(GetTempKey(), node);
                            }

                            break;

                        }
                    }
                }
                else
                {
                    sl.Add(GetTempKey(), node);
                }

            }

            // Loop through all the items in the sorted
            // list and set the new buttonnumber to match
            // the way they are sorted.
            for (int i = 0; i < sl.Count; i++)
            {
                XmlNode n = (XmlNode)sl.GetByIndex(i);

                int newPos = i + 1;

                n.Attributes["buttonnumber"].Value = newPos.ToString();
            }

            // Now loop and change positions.
            for (int i = 0; i < sl.Count; i++)
            {
                int newPos = i + 1;

                XmlNode node1 = oStartNode.SelectSingleNode("./MENUITEM[@buttonnumber='" + newPos.ToString() + "']");
                XmlNode node2 = oStartNode.ChildNodes[newPos + 1];

                oStartNode.InsertBefore(node1, node2);
            }

            SaveMenustoSession(doc);
        }
    }
}