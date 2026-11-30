using System;
using System.Collections;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Web.MenuManagement
{
	public partial class MenuBoards : BasePage
	{
        protected void chkSelectOne_Filter_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				itemAttributesSelector.ShowTestButton = chkSelectOne_Filter.Checked;
				itemAttributesSelector.Show();
				itemAttributesSelector.Visible = chkSelectOne_Filter.Checked;
				trSortAttribute.Visible = chkSelectOne_Filter.Checked;
				itemAttributesSelector.ShowTestButton = chkSelectOne_Filter.Checked;
				trSelectOne_SelectItem.Visible = !chkSelectOne_Filter.Checked;
				trSelectOne_filter_itemclass.Visible = chkSelectOne_Filter.Checked;

			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
		}

        private void HandleDmdSettings()
        {


            if (CurrentMenuValues.ShowDMDFeatures() == "SWF")
            {
                btnDetail.Visible = true;
                btnAd1.Visible = true;
                btnAd2.Visible = true;

                lblRssFeed.Visible = true;
                ddlRssFeed.Visible = true;
            }
            else if (CurrentMenuValues.ShowDMDFeatures() == "HTML")
            {
                btnDetail.Visible = false;
                btnAd1.Visible = false;
                btnAd2.Visible = false;

                lblRssFeed.Visible = false;
                ddlRssFeed.Visible = false;
            }
            else //BOTH
            {
                btnDetail.Visible = true;
                btnAd1.Visible = true;
                btnAd2.Visible = true;

                lblRssFeed.Visible = true;
                ddlRssFeed.Visible = true;
            }
        }

        private void PopulateNode()
		{
			XmlNode node;
			if (ViewState["menuBoardId"] == null)
			{
				node = CreateEmptyMenuNode();
			}
			else
			{
				XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();
				XmlElement oRoot = oDoc.DocumentElement;
				node = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
			}
			Session["menuBoardNode"] = node;
		}

		private XmlNode CreateEmptyMenuNode()
		{
			XmlDocument doc = CurrentMenuValues.GetLoadedMenuBoards();
			XmlElement root = doc.DocumentElement;            

			//menu element
			XmlElement menuElem = doc.CreateElement("MENUBOARD");

			//loop through each language and add text
			foreach (DataRow dr in Common.API.Collections.SystemXml.GetLanguages(Session["loadedSystemXml"].ToString()).Rows)
			{
				XmlElement headerElem = doc.CreateElement("HEADER");
				XmlAttribute languageIdAttr = doc.CreateAttribute("languageid");
				XmlAttribute headerTextAttr = doc.CreateAttribute("headertext");
				languageIdAttr.Value = dr["Name"].ToString();
				headerTextAttr.Value = String.Empty;

				headerElem.Attributes.Append(languageIdAttr);
				headerElem.Attributes.Append(headerTextAttr);

				menuElem.AppendChild(headerElem);
			}

			XmlAttribute continueMenuAttr = doc.CreateAttribute("continuemenu");
			XmlAttribute idAttr = doc.CreateAttribute("id");
			XmlAttribute titleAttr = doc.CreateAttribute("title");
			XmlAttribute templateAttr = doc.CreateAttribute("template");
			XmlAttribute rssAttr = doc.CreateAttribute("rssfeed");


			continueMenuAttr.Value = String.Empty;
			idAttr.Value = String.Empty;
			titleAttr.Value = String.Empty;
			templateAttr.Value = String.Empty;
			rssAttr.Value = String.Empty;

			menuElem.Attributes.Append(continueMenuAttr);
			menuElem.Attributes.Append(idAttr);
			menuElem.Attributes.Append(titleAttr);
			menuElem.Attributes.Append(templateAttr);
			menuElem.Attributes.Append(rssAttr);

			XmlNode node = (XmlNode)menuElem;

			return node;
		}               

		private void RemoveMenuBoard(string menuId)
		{
			try
			{
				//move menu down till it is at the bottom, then remove it
				for (Int32 i = Convert.ToInt32(menuId); i < GetRowCount(grdMenuBoards); i++)
				{
					MoveMenuBoardDown(i.ToString());
				}

				XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();

				XmlElement oRoot = oDoc.DocumentElement;
				XmlNode node = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + GetRowCount(grdMenuBoards).ToString() + "']");
				node.ParentNode.RemoveChild(node);
                CurrentMenuValues.SaveMenusBoardsXml(oDoc);
				
			}
			catch(Exception ex)
			{
				HandleException(ex);
			}
		}

		private void MoveMenuBoardUp(string id)
		{
			XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();

            
			string id1 = id;
			string id2 = Convert.ToString(Convert.ToInt32(id) - 1);


            XmlDocument ddmdXml = null;
            XmlNodeList ddmdListSource = null;
            XmlNodeList ddmdListDest = null;
            if (Session["LoadedDDMDXml"] != null && Session["LoadedDDMDXml"].ToString().Length > 0)
            {
                ddmdXml = new XmlDocument();
                ddmdXml.LoadXml(Session["LoadedDDMDXml"].ToString());
                ddmdListSource = ddmdXml.DocumentElement.SelectNodes("./DISPLAY/SECTION/MENUBOARD[@startmenu = '" + id1 + "']");
                ddmdListDest = ddmdXml.DocumentElement.SelectNodes("./DISPLAY/SECTION/MENUBOARD[@startmenu = '" + id2 + "']");
                Logger.Publish(Log.LogLevel.Debug, string.Format("MenuBoard.MoveMenuBoardUp - found ddmds to move. Source count {0}, id: {1}, dest count {2}, id {3}", ddmdListSource.Count, id1, ddmdListDest.Count, id2));
            }

			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode node1 = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + id1 + "']");
			XmlNode node2 = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + id2 + "']");
			

			//change all nodes that use either id as a continue menu or nextmenu attribute
			XmlNodeList nodeListContinueMenus1 = oRoot.SelectNodes("/MENUBOARDS/MENUBOARD[@continuemenu='" + id1 + "']");
			XmlNodeList nodeListContinueMenus2 = oRoot.SelectNodes("/MENUBOARDS/MENUBOARD[@continuemenu='" + id2 + "']");
			XmlNodeList nodeListNextMenus1 = oRoot.SelectNodes("/MENUBOARDS/MENUBOARD/MENUITEM/child::*[@nextmenu='" + id1 + "']");
			XmlNodeList nodeListNextMenus2 = oRoot.SelectNodes("/MENUBOARDS/MENUBOARD/MENUITEM/child::*[@nextmenu='" + id2 + "']");

			//loop through each node and update attributes
			foreach (XmlNode oContinueMenu1 in nodeListContinueMenus1)
			{
				oContinueMenu1.Attributes["continuemenu"].Value = "0";
			}

			foreach (XmlNode oContinueMenu2 in nodeListContinueMenus2)
			{
				oContinueMenu2.Attributes["continuemenu"].Value = id1;
			}

			foreach (XmlNode oContinueMenuNode in oRoot.SelectNodes("/MENUBOARDS/MENUBOARD/MENUITEM/child::*[@continuemenu='0']"))
			{
				oContinueMenuNode.Attributes["continuemenu"].Value = id2;
			}

			foreach (XmlNode oNextMenu1 in nodeListNextMenus1)
			{
				oNextMenu1.Attributes["nextmenu"].Value = "0";
			}

			foreach (XmlNode oNextMenu2 in nodeListNextMenus2)
			{
				oNextMenu2.Attributes["nextmenu"].Value = id1;
			}

			foreach (XmlNode oNextMenuNode in oRoot.SelectNodes("/MENUBOARDS/MENUBOARD/MENUITEM/child::*[@nextmenu='0']"))
			{
				oNextMenuNode.Attributes["nextmenu"].Value = id2;
			}

			//Move Node
			oRoot.InsertBefore(node1, node2);

			//switch attribute values
			node1.Attributes["id"].Value = id2;
			node2.Attributes["id"].Value = id1;
            CurrentMenuValues.SaveMenusBoardsXml(oDoc);
            if (ddmdListSource != null && ddmdListDest != null)
            {
                foreach (XmlElement ddmd in ddmdListSource)
                {
                    ddmd.SetAttribute("startmenu", id2);
                }

                foreach (XmlElement ddmd in ddmdListDest)
                {
                    ddmd.SetAttribute("startmenu", id1);
                }
                Session["LoadedDDMDXml"] = ddmdXml.OuterXml;
            }
		}

		private void MoveMenuBoardDown(string id)
		{
			XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();

			string id1 = id;
			string id2 = Convert.ToString(Convert.ToInt32(id) + 1);

            XmlDocument ddmdXml = null;
            XmlNodeList ddmdListSource = null;
            XmlNodeList ddmdListDest = null;
            if (Session["LoadedDDMDXml"] != null && Session["LoadedDDMDXml"].ToString().Length > 0)
            {
                ddmdXml = new XmlDocument();
                ddmdXml.LoadXml(Session["LoadedDDMDXml"].ToString());
                ddmdListSource = ddmdXml.DocumentElement.SelectNodes("./DISPLAY/SECTION/MENUBOARD[@startmenu = '" + id1 + "']");
                ddmdListDest = ddmdXml.DocumentElement.SelectNodes("./DISPLAY/SECTION/MENUBOARD[@startmenu = '" + id2 + "']");
                Logger.Publish(Log.LogLevel.Debug, string.Format("MenuBoard.MoveMenuBoardDown - found ddmds to move. Source count {0}, id: {1}, dest count {2}, id {3}", ddmdListSource.Count, id1, ddmdListDest.Count, id2));
            }
           
			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode node1 = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + id1 + "']");
			XmlNode node2 = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + id2 + "']");

			//change all nodes that use either id as a continue menu or nextmenu attribute
			XmlNodeList nodeListContinueMenus1 = oRoot.SelectNodes("/MENUBOARDS/MENUBOARD[@continuemenu='" + id1 + "']");
			XmlNodeList nodeListContinueMenus2 = oRoot.SelectNodes("/MENUBOARDS/MENUBOARD[@continuemenu='" + id2 + "']");
			XmlNodeList nodeListNextMenus1 = oRoot.SelectNodes("/MENUBOARDS/MENUBOARD/MENUITEM/child::*[@nextmenu='" + id1 + "']");
			XmlNodeList nodeListNextMenus2 = oRoot.SelectNodes("/MENUBOARDS/MENUBOARD/MENUITEM/child::*[@nextmenu='" + id2 + "']");

			//loop through each node and update attributes
			foreach (XmlNode oContinueMenu1 in nodeListContinueMenus1)
			{
				oContinueMenu1.Attributes["continuemenu"].Value = "0";
			}

			foreach (XmlNode oContinueMenu2 in nodeListContinueMenus2)
			{
				oContinueMenu2.Attributes["continuemenu"].Value = id1;
			}

			foreach (XmlNode oContinueMenuNode in oRoot.SelectNodes("/MENUBOARDS/MENUBOARD/MENUITEM/child::*[@continuemenu='0']"))
			{
				oContinueMenuNode.Attributes["continuemenu"].Value = id2;
			}

			foreach (XmlNode oNextMenu1 in nodeListNextMenus1)
			{
				oNextMenu1.Attributes["nextmenu"].Value = "0";
			}

			foreach (XmlNode oNextMenu2 in nodeListNextMenus2)
			{
				oNextMenu2.Attributes["nextmenu"].Value = id1;
			}

			foreach (XmlNode oNextMenuNode in oRoot.SelectNodes("/MENUBOARDS/MENUBOARD/MENUITEM/child::*[@nextmenu='0']"))
			{
				oNextMenuNode.Attributes["nextmenu"].Value = id2;
			}

			//Move Node
			oRoot.InsertAfter(node1, node2);

			//switch id attribute values
			node1.Attributes["id"].Value = id2;
			node2.Attributes["id"].Value = id1;

            CurrentMenuValues.SaveMenusBoardsXml(oDoc);


            if (ddmdListSource != null && ddmdListDest != null)
            {
                foreach (XmlElement ddmd in ddmdListSource)
                {
                    ddmd.SetAttribute("startmenu", id2);
                }

                foreach (XmlElement ddmd in ddmdListDest)
                {
                    ddmd.SetAttribute("startmenu", id1);
                }
                Session["LoadedDDMDXml"] = ddmdXml.OuterXml;
            }
		}

		private void LoadEditor()
		{
			Session["PlayList0"] = null;
			Session["PlayList1"] = null;

			ViewState["languageId"] = "English";
			LoadLanguageText("English");
			LoadMenuDetails();

			SetPrevNextStateForMenus();
			
		}

		private void LoadLanguageText(string languageId)
		{
			try
			{
				XmlNode node;
				node = (XmlNode)Session["menuBoardNode"];
				ddlLanguage.SelectedValue = languageId;
				txtMenuHeader.Text = XmlUtility.GetAttributeValue(node.SelectSingleNode("./HEADER[@languageid='" + languageId + "']"), "headertext");                
			}
			catch(Exception ex)
			{
				HandlePanel(pnlList);
				HandleException(ex);
			}
		}
	   
        private void LoadMenuDetails()
		{
            try
			{
                XmlNode node =  (XmlNode)Session["menuBoardNode"];                        
                PopulatePositions();
                XmlElement menuNode = (XmlElement)node;
                if (menuNode.GetAttribute("id").Length == 0)
                {
                    menuNode.SetAttribute("id", ddlPosition.Items[ddlPosition.Items.Count - 1].Value);
                }
                
                ddlPosition.SelectedValue = menuNode.GetAttribute("id");  //sets the position id to the current menu position
                                
                txtMenuTitle.Text = XmlUtility.GetAttributeValue(node, "title");
				ddlTemplate.DataBind();
				ListItem itmTemplate = ddlTemplate.Items.FindByValue(XmlUtility.GetAttributeValue(node, "template"));				
                if (itmTemplate != null)
				{
					itmTemplate.Selected = true;
				}

				ddlDayPart.DataBind();
				ListItem itmDayPart = ddlDayPart.Items.FindByValue(XmlUtility.GetAttributeValue(node, "daypart"));
				if (itmDayPart != null)
				{
					itmDayPart.Selected = true;
				}

				ddlBackGround.DataBind();
				ListItem itmBackground = ddlBackGround.Items.FindByValue(XmlUtility.GetAttributeValue(node, "menubg"));
				SelectItemOrEmpty(ddlBackGround, itmBackground);

                ddlSecondaryLanguage.DataBind();

                if (ddlSecondaryLanguage.Items.Count >= 1)
                {
                    ddlSecondaryLanguage.Items.Insert(0, "");

                    if (ddlSecondaryLanguage.Items.Count == 2)
                    {
                        panSecondaryLanguage.Visible = false;
                    }
                    else
                    {
                        panSecondaryLanguage.Visible = true;

                        if (XmlUtility.GetAttributeValue(node, "secondarylanguage").Length != 0)
                        {
                            ListItem itmSecondaryLanguage = ddlSecondaryLanguage.Items.FindByValue(XmlUtility.GetAttributeValue(node, "secondarylanguage"));

                            if (itmSecondaryLanguage != null)
                            {
                                SelectItemOrEmpty(ddlSecondaryLanguage, itmSecondaryLanguage);
                            }
                        }
                    }
                }
                else
                {
                    panSecondaryLanguage.Visible = false;
                }

                if (ddlRssFeed.Items.Count == 0)
				{
					PopuplateRssFeeds();
				}
				ddlRssFeed.SelectedIndex = 0;
				ListItem feed = ddlRssFeed.Items.FindByValue(XmlUtility.GetAttributeValue(node, "rssfeed"));
				if (feed != null)
				{
					ddlRssFeed.SelectedValue = feed.Value;
				}
				
			}
			catch(Exception ex)
			{
				HandleException(ex);
			}
		}

        // Adds positions in the dropdown for each menu item
        private void PopulatePositions()
        {
            try
			{
                ddlPosition.Items.Clear();

                XmlDocument menuBoardXmlDoc = CurrentMenuValues.GetLoadedMenuBoards();
                XmlNodeList menus = menuBoardXmlDoc.DocumentElement.SelectNodes("./MENUBOARD");   
                XmlNode node = (XmlElement)Session["menuBoardNode"]; 

                foreach (XmlElement menu in menus)
                {
                    string id = menu.GetAttribute("id");
                    string text = id + " - " + menu.GetAttribute("title");
                    ddlPosition.Items.Add(new ListItem(text, id));
                }

                if  (node.Attributes["id"].Value == "")
                {
                    string newId = (menus.Count + 1).ToString();
                    ddlPosition.Items.Add(newId);
                    ddlPosition.SelectedValue = newId;
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }    
    
        private void PopuplateRssFeeds()
		{
			ddlRssFeed.Items.Clear();
			ddlRssFeed.Items.Add("");

			DataTable dt = RssFeeds.GetRssFeedList(Locations.GetLocation(CurrentMenuValues.LocationId));
			foreach (DataRow dr in dt.Rows)
			{
				ddlRssFeed.Items.Add(dr["Name"].ToString());
			}
		}

		private void SelectItemOrEmpty(DropDownList list, ListItem item)
		{
			ListItem temp = item;
			if (temp != null)
			{
				temp.Selected = true;
			}
			else
			{
				temp = list.Items.FindByValue("Empty.swf");
				if (temp != null)
				{
					temp.Selected = true;
				}
				else
				{
					temp = list.Items.FindByValue("empty.swf");
					if (temp != null)
					{
						temp.Selected = true;
					}
				}
			}

		}
		
		private void SaveLanguageText(string languageId)
		{
            XmlNode node;
            XmlNode nodeHeader;
            XmlNode nodeInsertBefore = null;

            node = (XmlNode)Session["menuBoardNode"];

            nodeHeader = node.SelectSingleNode("./HEADER[@languageid='" + languageId + "']");

            if (nodeHeader == null)
            {
                XmlElement headerElem = node.OwnerDocument.CreateElement("HEADER");

                if (node.SelectNodes("./MENUITEM").Count > 0)
                {
                    nodeInsertBefore = node.SelectSingleNode("./MENUITEM");
                }
                else if (node.SelectNodes("./HEADER").Count > 0)
                {
                    nodeInsertBefore = node.SelectSingleNode("./HEADER");
                }

                XmlAttribute languageIdAttr = node.OwnerDocument.CreateAttribute("languageid");
                XmlAttribute headerTextAttr = node.OwnerDocument.CreateAttribute("headertext");

                languageIdAttr.Value = languageId;
                headerTextAttr.Value = String.Empty;

                headerElem.Attributes.Append(languageIdAttr);
                headerElem.Attributes.Append(headerTextAttr);

                // We want to try and keep the headers near each other.
                node.InsertBefore(headerElem, nodeInsertBefore);

                nodeHeader = node.SelectSingleNode("./HEADER[@languageid='" + languageId + "']");
            }

            nodeHeader.Attributes["headertext"].Value = txtMenuHeader.Text;
			Session["menuBoardNode"] = node;
		}

		private void SaveDetails()
		{
			XmlDocument doc = new XmlDocument();

			XmlNode node;
			node = (XmlNode)Session["menuBoardNode"];
			CheckDetailAttribute(node, "id");
			CheckDetailAttribute(node, "title");
			CheckDetailAttribute(node, "ad");
			CheckDetailAttribute(node, "ad2");
			CheckDetailAttribute(node, "template");
			CheckDetailAttribute(node, "daypart");
			CheckDetailAttribute(node, "menubg");
			CheckDetailAttribute(node, "rssfeed");
            CheckDetailAttribute(node, "secondarylanguage");

			if (ViewState["menuBoardId"] == null)
			{
				node.Attributes["id"].Value = Convert.ToString(GetRowCount(grdMenuBoards) + 1);
			}
			node.Attributes["title"].Value = txtMenuTitle.Text;
			
			//node.Attributes["ad"].Value = ddlAd.SelectedValue;
			//node.Attributes["ad2"].Value = ddlAd2.SelectedValue;

			node.Attributes["template"].Value = ddlTemplate.SelectedValue;
			node.Attributes["daypart"].Value = ddlDayPart.SelectedValue;
			node.Attributes["menubg"].Value = ddlBackGround.SelectedValue;
			node.Attributes["rssfeed"].Value = ddlRssFeed.SelectedValue;

            if (panSecondaryLanguage.Visible)
            {
                node.Attributes["secondarylanguage"].Value = ddlSecondaryLanguage.SelectedValue;
            }
            else
            {
                node.Attributes["secondarylanguage"].Value = "";
            }

            Session["menuBoardNode"] = node;

            // Add here to change positions of menu from drop down
            int menuId = int.Parse(node.Attributes["id"].Value);
            int newPos = int.Parse(this.ddlPosition.SelectedValue);


            if (menuId != newPos)
            {
                //reset the loaded xml
                if (node.ParentNode == null)
                {
                    node.OwnerDocument.DocumentElement.AppendChild(node);
                }

                CurrentMenuValues.SaveMenusBoardsXml(node.OwnerDocument);
                Session["menuBoardNode"] = null;  //wipe from session to prevent the node from being saved again...
                   int count = GetRowCount(grdMenuBoards) + 1;
                  
                   bool moveBefore = true;
                  
                   if (newPos == count)
                   {
                       moveBefore = false;
                   }
                   else if (newPos > menuId)
                   {
                       moveBefore = false;
                   }

                  Grid.MoveMenuToPosition(menuId, newPos, moveBefore, MoveMenuBoardUp, MoveMenuBoardDown);
            }
        }
		
		private void CheckDetailAttribute(XmlNode node, string attribute)
		{
			XmlElement oElement = (XmlElement)node;
			if (!oElement.HasAttribute(attribute))
			{
				XmlAttribute oAttribute = node.OwnerDocument.CreateAttribute(attribute);
				oAttribute.Value = String.Empty;
				node.Attributes.Append(oAttribute);
				Session["menuBoardNode"] = node;
			}
		}
				
		private Boolean TemplatePopulated(string id)
		{
			try
			{
				XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();
				XmlElement oRoot = oDoc.DocumentElement;
				XmlNode node = oRoot.SelectSingleNode("//MENUBOARD[@id='" + id + "']");
				if (node.Attributes["template"].Value == String.Empty)
					return false;
				else
					return true;
			}
			catch(Exception ex)
			{
				HandleException(ex);
				return false;
			}
		}

		private Boolean ExistsInMenuBoardItems(string id)
		{
			try
			{
				XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();
				XmlElement oRoot = oDoc.DocumentElement;
				XmlNode node = oRoot.SelectSingleNode("//MENUITEM/child::*[@nextmenu='" + id + "']");
				if (node == null)
					return false;
				else
					return true;
			}
			catch(Exception ex)
			{
				HandleException(ex);
				return false;
			}
		}

		private Boolean ExistsInMenuBoard(string id)
		{
			try
			{
				XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();
				XmlElement oRoot = oDoc.DocumentElement;
				XmlNode node = oRoot.SelectSingleNode("//MENUBOARD[@continuemenu='" + id + "']");
				if (node == null)
					return false;
				else
					return true;
			}
			catch(Exception ex)
			{
				HandleException(ex);
				return false;
			}
		}

		private void LoadMenuItems()
		{
			//get default button type
			string templateDefaultButtonType = GetTemplateDefaultButtonType();

			//get max buttons for template
			int templateMaxButtons = GetTemplateMaxButtons();

			//find out how many buttons we have by looping through each row
            XmlDocument doc = CurrentMenuValues.GetLoadedMenuBoards();
            XmlElement root = doc.DocumentElement;
            XmlElement menuXml = (XmlElement)root.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
            XmlNodeList menuItemList = menuXml.SelectNodes("./MENUITEM");

            //if template is scrollable then show AddMenuItem button
            btnAddMenuItem.Visible = true; 

			LoadContinueMenu();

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

            CurrentMenuValues.SaveMenusBoardsXml(doc);
            this.SetPrevNextStateForMenuItems();
		}

		private string GetTemplateName()
		{
			try
			{
				XmlNode node = (XmlNode)Session["menuBoardNode"];
				return node.Attributes["template"].Value;
			}
			catch
			{
				return String.Empty;
			}
		}
		
		private int GetTemplateMaxButtons()
		{
			int maxButtons = 12;
			XmlDocument oDoc = new XmlDocument();
			oDoc.LoadXml(Session["LoadedMenuBoardTemplatesXml"].ToString());
			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode node = oRoot.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
			if (node != null)
			{
				if (node.Attributes["maxbuttons"] != null)
				{
					maxButtons = Convert.ToInt32(node.Attributes["maxbuttons"].Value);
				}
			}
			return maxButtons;
		}
				
		private bool GetTemplateContinueMenuBoard()
		{
			bool continueMenu = false;
			XmlDocument oDoc = new XmlDocument();
			oDoc.LoadXml(Session["LoadedMenuBoardTemplatesXml"].ToString());
			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode node = oRoot.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
			if (node != null)
			{
				if (node.Attributes["continuemenu"] != null)
				{
					continueMenu = Convert.ToBoolean(node.Attributes["continuemenu"].Value);
				}
			}
			return continueMenu;
		}

		private string GetTemplateDefaultButtonType()
		{
			string defaultButtonType = String.Empty;
			XmlDocument oDoc = new XmlDocument();
			string test = Session["LoadedMenuBoardTemplatesXml"].ToString();
			oDoc.LoadXml(Session["LoadedMenuBoardTemplatesXml"].ToString());
			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode node = oRoot.SelectSingleNode("/TEMPLATES/TEMPLATE[@name='" + GetTemplateName() + "']");
			if (node != null)
			{
				if (node.Attributes["defaulttype"] != null)
				{
					defaultButtonType = node.Attributes["defaulttype"].Value;
				}
			}
			return defaultButtonType;
		}                       
				
		private void EditMenuItemEnabled(string buttonNumber)
		{
			XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();

			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode oParentNode = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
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
            CurrentMenuValues.SaveMenusBoardsXml(oDoc);
        }
				
		private void MoveMenuBoardItemUp(string id)
		{
			XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();

			string id1 = id;
			string id2 = Convert.ToString(Convert.ToInt32(id) - 1);

			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode node = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
			XmlNode node1 = node.SelectSingleNode("./MENUITEM[@buttonnumber='" + id1 + "']");
			XmlNode node2 = node.SelectSingleNode("./MENUITEM[@buttonnumber='" + id2 + "']");
			node.InsertBefore(node1, node2);
			//switch attribute values
			node1.Attributes["buttonnumber"].Value = id2;
			if(node2 != null)
				node2.Attributes["buttonnumber"].Value = id1;

            CurrentMenuValues.SaveMenusBoardsXml(oDoc);
        }
		
		private void MoveMenuBoardItemDown(string id)
		{
			XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();

			string id1 = id;
			string id2 = Convert.ToString(Convert.ToInt32(id) + 1);

			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode node = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
			XmlNode node1 = node.SelectSingleNode("./MENUITEM[@buttonnumber='" + id1 + "']");
			XmlNode node2 = node.SelectSingleNode("./MENUITEM[@buttonnumber='" + id2 + "']");
			node.InsertAfter(node1, node2);
			//switch attribute values
			node1.Attributes["buttonnumber"].Value = id2;
			if (node2 != null)
				node2.Attributes["buttonnumber"].Value = id1;

            CurrentMenuValues.SaveMenusBoardsXml(oDoc);
        }
	
		private void DeleteMenuBoardItem(string buttonNumber)
		{
			try
			{                

				//move button down till it is at the bottom, then remove it
				for (Int32 i = Convert.ToInt32(buttonNumber); i < GetRowCount(grdMenuBoardItems); i++)
				{
					MoveMenuBoardItemDown(i.ToString());
				}

				XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();

				XmlElement oRoot = oDoc.DocumentElement;
				XmlNode oParentNode = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
				XmlNode node = oParentNode.SelectSingleNode("./MENUITEM[@buttonnumber='" + GetRowCount(grdMenuBoardItems).ToString() + "']");
				oParentNode.RemoveChild(node);
                CurrentMenuValues.SaveMenusBoardsXml(oDoc);

            }
			catch(Exception ex)
			{
				HandleException(ex);
				
			}
		
       }

        private void DeleteAllMenuBoardItems()
        {
            try
            {
                XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();
                XmlElement oRoot = oDoc.DocumentElement;
                XmlNode oParentNode = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
                XmlNodeList menuItems = oParentNode.SelectNodes("./MENUITEM");
                for (int i = menuItems.Count - 1; i >= 0; i--)
                {
                    oParentNode.RemoveChild(menuItems[i]);
                }

                CurrentMenuValues.SaveMenusBoardsXml(oDoc);
                pnlItemEditor.Update();
                grdMenuBoardItems.Rebind();

            }
            catch (Exception ex)
            {
                HandleException(ex);

            }
        }
		
      	private void AddMenuBoardItem()
		{
			try
			{
				//add menu item to bottom of the list
				int buttonNumber = GetRowCount(grdMenuBoardItems) + 1;

				XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();

				XmlElement oRoot = oDoc.DocumentElement;
				XmlNode oParentNode = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
				XmlElement oMenuItemElem = oDoc.CreateElement("MENUITEM");
				XmlAttribute oButtonNumberAttr = oDoc.CreateAttribute("buttonnumber");
				XmlAttribute oButtonTypeAttr = oDoc.CreateAttribute("buttontype");
				XmlAttribute oEnabledAttr = oDoc.CreateAttribute("enabled");
				oButtonNumberAttr.Value = buttonNumber.ToString();
				oButtonTypeAttr.Value = GetTemplateDefaultButtonType();
				oEnabledAttr.Value = "true";
				oMenuItemElem.Attributes.Append(oButtonNumberAttr);
				oMenuItemElem.Attributes.Append(oButtonTypeAttr);
				oMenuItemElem.Attributes.Append(oEnabledAttr);
				oParentNode.AppendChild(oMenuItemElem);
                CurrentMenuValues.SaveMenusBoardsXml(oDoc);
            }
			catch(Exception ex)
			{
				HandleException(ex);
			}
		}
		
		private void PopulatemenuBoardItemNode()
		{            
			XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();
			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode oParentNode = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
			XmlNode node = oParentNode.SelectSingleNode("./MENUITEM[@buttonnumber='" + ViewState["menuBoardItemId"].ToString() + "']");
			Session["menuBoardItemNode"] = node;
		}                       

		private void HandleButtonType()
		{
			string buttonType = String.Empty;
			Session["buttonType"] = null;
			XmlNode node = (XmlNode)Session["menuBoardItemNode"];
			SetPrevNextStateForButtonTypes();
			if (node != null)
			{
				buttonType = node.Attributes["buttontype"].Value;
				Session["buttonType"] = buttonType;
				lblButtonEditorTitle.Text = "Edit Button - " + buttonType;
				switch (buttonType)
				{
					case "BLANK":
						//do nothing
						break;
					case "MENUBOARDITEM":
						//display SELECT ONE button editor
						ShowButtonType(btnMENUBOARDITEM);
						LoadMenuBoardItem(node);
						break;
					case "SECTION":
                        ViewState["languageId"] = "English";
                        // Display the section button editor
                        ShowButtonType(btnSection);
						LoadMenuBoardSection(node);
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
			btnMENUBOARDITEM.Visible = false;
			btnSection.Visible = false;


			// Make sure it was found first
			if (panelName != null)
			{
				panelName.Visible = true;
			}
		}

		private bool SaveButtonType(bool navOnSave)
		{
			string buttonType = String.Empty;
			XmlNode node = (XmlNode)Session["menuBoardItemNode"];
			if (node != null)
			{
				buttonType = node.Attributes["buttontype"].Value;
				switch (buttonType)
				{
					case "BLANK":
						//do nothing
						ShowButtonType(null);
						break;
					case "MENUBOARDITEM":
						SaveMenuBoardItem(node);
						break;
					case "SECTION":
						SaveSection(node);
						break;
					default:
						//do nothing
						ShowButtonType(null);
						break;
				}
			}

			if (navOnSave && lblButtonEditorError.Text.Trim().Length == 0)
			{
				HandlePanel(pnlItemEditor);
			}

			return (lblButtonEditorError.Text.Trim().Length == 0);
		}

		private void LoadMenuBoardItem(XmlNode node)
		{
			//load item
            ddlSelectOne_Item.SelectedPOSID = XmlUtility.GetAttributeValue(node.FirstChild, "posid");
            lblbtSelectOneButtonText.Text = GetButtonTextByPosId(XmlUtility.GetAttributeValue(node.FirstChild, "posid"));


            if (XmlUtility.GetAttributeValue(node.FirstChild, "filter") == "true")
			{
				chkSelectOne_Filter.Checked = true;

				itemSortAttribute.SetCurrentSortbyAttribute((XmlUtility.GetAttributeValue(node.FirstChild, "sortby")));

				if (XmlUtility.GetAttributeValue(node.FirstChild, "sortby").ToLower() == "attribute")
				{

					itemSortAttribute.SetSortAttributeName(XmlUtility.GetAttributeValue(node.FirstChild, "sortattribute"));
					
				}
				chkSelectOne_Filter_CheckedChanged(null, null);				
			}

			//load show price
			if (XmlUtility.GetAttributeValue(node.FirstChild, "showpriceflag") == "true")
			{
				chkSelectOne_ShowPrice.Checked = true;
			}
			else
			{
				chkSelectOne_ShowPrice.Checked = false;
			}

			LoadPriceLevels();
			string priceLevel = XmlUtility.GetAttributeValue(node.FirstChild, "pricelevel");
			if (priceLevel.Length > 0)
			{
				ListItem priceLevelItem = ddlMenuBoardItem_PriceLevel.Items.FindByText(priceLevel);
				if (priceLevelItem != null)
				{
					priceLevelItem.Selected = true;
				}
			}

            if (XmlUtility.GetAttributeValue(node.FirstChild, "itemclassid") != string.Empty)
            {
                icpSelectOne_ItemClass.ItemClassId = Guid.Parse(XmlUtility.GetAttributeValue(node.FirstChild, "itemclassid"));
                //oSelectOneElem.SetAttribute("itemclassid", icpSelectOne_ItemClass.ItemClassId.ToString());
            }
		}

		private void LoadPriceLevels()
		{
			ddlMenuBoardItem_PriceLevel.Items.Clear();
			
			ddlMenuBoardItem_PriceLevel.Items.Add(new ListItem(String.Empty, String.Empty));
			foreach (string pricelevel in CurrentMenuValues.CurrentOrderProcess.PriceLevels)
			{
				ddlMenuBoardItem_PriceLevel.Items.Add(new ListItem(pricelevel, pricelevel));
			}
		}

		public void setSortAttribute()
		{
			itemAttributesSelector.SortAttribute = itemSortAttribute.GetCurrentAttributeName();
            
           
        }

		private void LoadMenuBoardSection(XmlNode node)
		{
            string lanagueId = ViewState["languageId"].ToString();

            XmlNode oSectionTextNode = node.SelectSingleNode("./SECTION/SECTIONTEXT[@languageid='" + lanagueId + "']");

			// Blank out in case there is no saved data.
			txtSectionName.Text = string.Empty;
			txtSectionDescription.Text = string.Empty;

            if (oSectionTextNode != null)
            {
                ddlSectionLanguage.Visible = true;

                try
                {
                    ListItem li = ddlSectionLanguage.Items.FindByValue(XmlUtility.GetAttributeValue(oSectionTextNode, "languageid"));

                    if (li != null)
                    {
                        ddlSectionLanguage.SelectedValue = XmlUtility.GetAttributeValue(oSectionTextNode, "languageid");
                    }
                }
                catch (Exception ex)
                {
                    string x = ex.Message;
                    HandleException(ex);
                    //v.SelectedValue = "English";
                }

                txtSectionName.Text = XmlUtility.GetAttributeValue(oSectionTextNode, "sectiontext");
                txtSectionDescription.Text = XmlUtility.GetAttributeValue(oSectionTextNode, "sectiondescription");
            }

		}

		private void SaveMenuBoardItem(XmlNode node)
		{
			//load xml document
			XmlDocument oDoc = node.OwnerDocument;

			//remove the child node if it exists
			XmlElement menuBoardItemXml = (XmlElement)node.SelectSingleNode("./MENUBOARDITEM");
			XmlNodeList attributesList = null;
			if (menuBoardItemXml != null)
			{
				attributesList = menuBoardItemXml.SelectNodes("./ATTRIBUTE");//oChildNode.SelectNodes("./ATTRIBUTE");
				node.RemoveChild(menuBoardItemXml);
			}

			//create child node
			XmlElement oSelectOneElem = oDoc.CreateElement("MENUBOARDITEM");
			XmlAttribute oPOSIdAttr = oDoc.CreateAttribute("posid");
			XmlAttribute oShowPriceAttr = oDoc.CreateAttribute("showpriceflag");
			XmlAttribute oPriceLevel = oDoc.CreateAttribute("pricelevel");
            XmlAttribute oIsCombo = oDoc.CreateAttribute("iscombo");
            oPOSIdAttr.Value = ddlSelectOne_Item.SelectedPOSID;
			oShowPriceAttr.Value = chkSelectOne_ShowPrice.Checked.ToString().ToLower();
			oPriceLevel.Value = ddlMenuBoardItem_PriceLevel.SelectedValue;

            string combosXml = string.Empty;
            if (HttpContext.Current.Session["LoadedCombosXml"] != null && (string.IsNullOrEmpty(HttpContext.Current.Session["LoadedCombosXml"].ToString()) == false))
            {
                combosXml = HttpContext.Current.Session["LoadedCombosXml"].ToString();
            }
            else
            {
                combosXml = "<COMBOS />";
            }
            
            XmlDocument comboDoc = new XmlDocument();
            comboDoc.LoadXml(combosXml);
            XmlElement comboRoot = comboDoc.DocumentElement;
            XmlNode ComboNode = comboRoot.SelectSingleNode("/COMBOS/COMBO[@id='" + oPOSIdAttr.Value + "']");
            if (ComboNode != null)
            {
                oIsCombo.Value = "true";
            }
            else
            {
                oIsCombo.Value = "false";
            }

            oSelectOneElem.Attributes.Append(oPOSIdAttr);
			oSelectOneElem.Attributes.Append(oShowPriceAttr);
			oSelectOneElem.Attributes.Append(oPriceLevel);
            oSelectOneElem.Attributes.Append(oIsCombo);

            if (chkSelectOne_Filter.Checked)
			{
				oSelectOneElem.SetAttribute("filter", chkSelectOne_Filter.Checked.ToString().ToLower());
			  
				if (attributesList != null && attributesList.Count > 0)
				{
					foreach (XmlNode attributeNode in attributesList)
					{
						//add the attribute nodes if they exist
						oSelectOneElem.AppendChild(attributeNode);
					}
				}

				if (icpSelectOne_ItemClass.ItemClassId != Guid.Empty)
				{
					oSelectOneElem.SetAttribute("itemclassid", icpSelectOne_ItemClass.ItemClassId.ToString());
				}
				else
				{
					oSelectOneElem.SetAttribute("itemclassid", string.Empty);
				}
                oSelectOneElem.SetAttribute("sortby", itemSortAttribute.SortBy);
				oSelectOneElem.SetAttribute("sortattribute", itemSortAttribute.GetCurrentAttributeName());
			}
			else
			{
				oSelectOneElem.SetAttribute("sortby", string.Empty);
				oSelectOneElem.SetAttribute("sortattribute", string.Empty);
				oSelectOneElem.SetAttribute("itemclassid", string.Empty);
			}

			//oSelectOneElem.Attributes.Append(oSelectQuantityAttr);
			//oSelectOneElem.Attributes.Append(oNextMenuAttr);
			node.AppendChild(oSelectOneElem);

			if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
			{
				node.Attributes["enabled"].Value = "true";
			}

			Session["menuBoardItemNode"] = node;
            CurrentMenuValues.SaveMenusBoardsXml(oDoc);

        }

		private void SaveSection(XmlNode node)
		{
            //create child node
            XmlElement oSelectOneElem = null;

            //load xml document
            XmlDocument oDoc = node.OwnerDocument;

			//remove the child node if it exists
			XmlNode oChildNode = node.SelectSingleNode("./SECTION");

            if (oChildNode == null)
            {
                //create child node
                oSelectOneElem = oDoc.CreateElement("SECTION");

                if (oSelectOneElem != null)
                {
                    node.AppendChild(oSelectOneElem);
                }
            }
            else
            {
                oSelectOneElem = oChildNode as XmlElement;
            }

			if (node.Attributes["enabled"].Value != "true" && node.Attributes["enabled"].Value != "false")
			{
				node.Attributes["enabled"].Value = "false";
			}

			Session["menuBoardItemNode"] = node;
            CurrentMenuValues.SaveMenusBoardsXml(oDoc);

            if (oSelectOneElem != null)
            {
                SaveSectionText(oSelectOneElem);
            }
		}

		private void SaveSectionText(XmlNode node)
		{
			XmlDocument oDoc = node.OwnerDocument;

			string languageId = ViewState["languageId"].ToString();

			XmlNode oSectionTextNode = node.SelectSingleNode("./SECTIONTEXT[@languageid='" + languageId + "']");

			if (oSectionTextNode != null)
			{
				node.RemoveChild(oSectionTextNode);
			}

			oSectionTextNode = oDoc.CreateElement("SECTIONTEXT");

			XmlAttribute oLanguageIdAttr = oDoc.CreateAttribute("languageid");
			XmlAttribute oSectionTextAttr = oDoc.CreateAttribute("sectiontext");
			XmlAttribute oSectionDescAttr = oDoc.CreateAttribute("sectiondescription");

			oLanguageIdAttr.Value = languageId;
			oSectionTextAttr.Value = txtSectionName.Text;
			oSectionDescAttr.Value = txtSectionDescription.Text;

			oSectionTextNode.Attributes.Append(oLanguageIdAttr);
			oSectionTextNode.Attributes.Append(oSectionTextAttr);
			oSectionTextNode.Attributes.Append(oSectionDescAttr);

			node.AppendChild(oSectionTextNode);



            CurrentMenuValues.SaveMenusBoardsXml(oDoc);
        }

		protected void btnMenuItemsOk_Click(object sender, EventArgs e)
		{
			//remove any items that have enabled equal to an empty string
			XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();
			XmlElement oRoot = oDoc.DocumentElement;
			XmlNodeList oList = oRoot.SelectNodes("//MENUS/MENU/MENUITEM[@enabled='']");
			foreach (XmlNode node in oList)
			{
				node.ParentNode.RemoveChild(node);
			}

            CurrentMenuValues.SaveMenusBoardsXml(oDoc);
            HandlePanel(pnlList);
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

			XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();
			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode oParentNode = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
			XmlNode node = oParentNode.SelectSingleNode("./MENUITEM[@buttonnumber='" + buttonNumber + "']");

			switch (ddlButtonType.SelectedValue)
			{
				case "[CLEAR MENU ITEM]":
					XmlAttribute oClearButtonNumberAttr = oDoc.CreateAttribute("buttonnumber");
					XmlAttribute oClearButtonTypeAttr = oDoc.CreateAttribute("buttontype");
					XmlAttribute oClearEnabledAttr = oDoc.CreateAttribute("enabled");
					oClearButtonNumberAttr.Value = buttonNumber;
					oClearButtonTypeAttr.Value = GetTemplateDefaultButtonType();
					oClearEnabledAttr.Value = String.Empty;
					node.RemoveAll();
					node.Attributes.Append(oClearButtonNumberAttr);
					node.Attributes.Append(oClearButtonTypeAttr);
					node.Attributes.Append(oClearEnabledAttr);
                    CurrentMenuValues.SaveMenusBoardsXml(oDoc);
                    break;
				case "[DELETE MENU ITEM]":
					DeleteMenuBoardItem(buttonNumber);
					break;
				case "BLANK":
					XmlAttribute oBlankButtonNumberAttr = oDoc.CreateAttribute("buttonnumber");
					XmlAttribute oBlankButtonTypeAttr = oDoc.CreateAttribute("buttontype");
					XmlAttribute oBlankEnabledAttr = oDoc.CreateAttribute("enabled");
					oBlankButtonNumberAttr.Value = buttonNumber;
					oBlankButtonTypeAttr.Value = ddlButtonType.SelectedValue;
					oBlankEnabledAttr.Value = "false";
					node.RemoveAll();
					node.Attributes.Append(oBlankButtonNumberAttr);
					node.Attributes.Append(oBlankButtonTypeAttr);
					node.Attributes.Append(oBlankEnabledAttr);
                    CurrentMenuValues.SaveMenusBoardsXml(oDoc);
                    break;
				case "SECTION":
					XmlAttribute oSectionButtonNumberAttr = oDoc.CreateAttribute("buttonnumber");
					XmlAttribute oSectionButtonTypeAttr = oDoc.CreateAttribute("buttontype");
					XmlAttribute oSectionEnabledAttr = oDoc.CreateAttribute("enabled");
					oSectionButtonNumberAttr.Value = buttonNumber;
					oSectionButtonTypeAttr.Value = ddlButtonType.SelectedValue;
					oSectionEnabledAttr.Value = "false";
					node.RemoveAll();
					node.Attributes.Append(oSectionButtonNumberAttr);
					node.Attributes.Append(oSectionButtonTypeAttr);
					node.Attributes.Append(oSectionEnabledAttr);
                    CurrentMenuValues.SaveMenusBoardsXml(oDoc);
                    break;
				default:
					XmlAttribute oDefaultButtonNumberAttr = oDoc.CreateAttribute("buttonnumber");
					XmlAttribute oDefaultButtonTypeAttr = oDoc.CreateAttribute("buttontype");
					XmlAttribute oDefaultEnabledAttr = oDoc.CreateAttribute("enabled");
					oDefaultButtonNumberAttr.Value = buttonNumber;
					oDefaultButtonTypeAttr.Value = ddlButtonType.SelectedValue;
					oDefaultEnabledAttr.Value = String.Empty;
					node.RemoveAll();
					node.Attributes.Append(oDefaultButtonNumberAttr);
					node.Attributes.Append(oDefaultButtonTypeAttr);
					node.Attributes.Append(oDefaultEnabledAttr);
                    CurrentMenuValues.SaveMenusBoardsXml(oDoc);
                    break;
			}


			pnlItemEditor.Update();
			grdMenuBoardItems.Rebind();

		}
			
		protected void ddlContinueMenu_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlContinueMenu = (DropDownList)sender;
			XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();
			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode node = oRoot.SelectSingleNode("//MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
			if (node.Attributes["continuemenu"] == null)
			{
				XmlAttribute ContinueMenuAttr = oDoc.CreateAttribute("continuemenu");
				ContinueMenuAttr.Value = ddlContinueMenu.SelectedValue;
				node.Attributes.Append(ContinueMenuAttr);
			}
			else
			{
				node.Attributes["continuemenu"].Value = ddlContinueMenu.SelectedValue;
			}
            CurrentMenuValues.SaveMenusBoardsXml(oDoc);
        }

		protected void btnButtonEditorCancel_Click(object sender, EventArgs e)
		{
			HandlePanel(pnlItemEditor);
			grdMenuBoardItems.Rebind();
		}
				
		protected void btnButtonEditorOK_Click(object sender, EventArgs e)
		{
			SaveButtonType(true);
			grdMenuBoardItems.Rebind();
		}
		
		protected void btnAddMenuItem_Click(object sender, EventArgs e)
		{
			AddMenuBoardItem();
			grdMenuBoardItems.Rebind();
		}

		protected void btnCancelEdit_Click(object sender, EventArgs e)
		{
			lblError.Text = "";
			HandlePanel(pnlList);

			Session["PlayList0"] = null;
			Session["PlayList1"] = null;
			grdMenuBoards.Rebind();
		}

		protected void btnOK_Click(object sender, EventArgs e)
		{
			SaveMenuDetails();
			HandlePanel(pnlList);

			Session["PlayList0"] = null;
			Session["PlayList1"] = null;
			grdMenuBoards.Rebind();
		}

        private void SaveMenuDetails()
        {

            if  (Session["menuBoardNode"]  != null)
            {
                SaveLanguageText(ViewState["languageId"].ToString());
                SaveDetails();
                SavePlayList();

                XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();
                XmlElement oRoot = oDoc.DocumentElement;
                
                if (Session["menuBoardNode"] != null)
                {

                    if (ViewState["menuBoardId"] != null)
                    {
                        XmlNode oldNode = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");
                        XmlNode newNode = oDoc.ImportNode((XmlNode)Session["menuBoardNode"], true);
                        oRoot.ReplaceChild(newNode, oldNode);
                    }
                    else
                    {
                        XmlNode newNode = oDoc.ImportNode((XmlNode)Session["menuBoardNode"], true);
                        oRoot.AppendChild(newNode);

                        ViewState["menuBoardId"] = newNode.Attributes["id"].Value.ToString();
                    }


                    XmlNode node = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");

                    XmlNode playList = node.SelectSingleNode("./PLAYLIST[@id='0']");
                    XmlNode playList2 = node.SelectSingleNode("./PLAYLIST[@id='1']");

                    if (playList != null)
                    {
                        // Remove the old node
                        node.RemoveChild(playList);
                    }

                    if (playList2 != null)
                    {
                        // Remove the old node
                        node.RemoveChild(playList2);
                    }

                    if (Session["PlayList1"] != null)
                    {
                        XmlNode temp = oDoc.ImportNode((XmlNode)Session["PlayList1"], true);
                        node.PrependChild(temp);
                    }
                    else
                    {
                        if (ViewState["SelectedAd"] != null)
                        {
                            if (ViewState["SelectedAd"].ToString() == "1")
                            {
                                XmlNode temp = CreatePlayList("1");
                                temp = oDoc.ImportNode(temp, true);
                                node.PrependChild(temp);
                            }
                        }
                    }

                    if (Session["PlayList0"] != null)
                    {
                        XmlNode temp = oDoc.ImportNode((XmlNode)Session["PlayList0"], true);
                        node.PrependChild(temp);
                    }
                    else
                    {
                        if (ViewState["SelectedAd"] != null)
                        {
                            if (ViewState["SelectedAd"].ToString() == "0")
                            {
                                XmlNode temp = CreatePlayList("0");
                                temp = oDoc.ImportNode(temp, true);
                                node.PrependChild(temp);
                            }
                        }
                    }

                    // Ad the first 2 entries in the playlist to the ad & ad2 attributes for reverse compatability.
                    if (lbPlaylist.Items.Count > 0)
                    {
                        node.Attributes["ad"].Value = lbPlaylist.Items[0].Text;

                        if (lbPlaylist.Items.Count > 1)
                        {
                            node.Attributes["ad2"].Value = lbPlaylist.Items[1].Text;
                        }
                    }

                    CurrentMenuValues.SaveMenusBoardsXml(oDoc);
                    Session["PlayList0"] = null;
                    Session["PlayList1"] = null;

                }
            }
        }

		protected XmlElement ItemAttributesSelector_GetAttributeParentNode(string key)
		{
			//remove the child node if it exists
			XmlElement menuItem = (XmlElement)Session["menuBoardItemNode"];
			XmlElement menuBoardItem = (XmlElement)menuItem.SelectSingleNode("./MENUBOARDITEM");
			if (menuBoardItem == null)
			{
				menuBoardItem = menuItem.OwnerDocument.CreateElement("MENUBOARDITEM");
				menuItem.AppendChild(menuBoardItem);
			}

			return menuBoardItem;
		}

		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
                //Hide DDMD options if there are any DMD devices found for revenue center
                HandleDmdSettings();

				Response.Cache.SetCacheability(HttpCacheability.NoCache);
				if (Session["LoadedMenuBoardsXml"] == null)
				{
					Response.Redirect("~/Web/MenuManagement/Default.aspx");
				}

				itemAttributesSelector.GetAttributeParentNode += new ItemAttributesSelector.GetAttributeParentNodeEvent(ItemAttributesSelector_GetAttributeParentNode);
				itemAttributesSelector.Key = "fakeKey";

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
					HandlePanel(pnlList);
					ddlSectionLanguage.DataBind();
					ddlSectionLanguage.SelectedValue = "English";
					ddlLanguage.DataBind();
					ddlLanguage.SelectedValue = "English";
					
					txtDuration.Attributes.Add("onkeypress", "return NumbersOnly(event);");
					txtDuration.Attributes.Add("onchange", "Validate(this.id);");

                    Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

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

				XmlNode menuBoardNode = (XmlNode)Session["menuBoardNode"];

				if (menuBoardNode != null)
				{
					if (Session["PlayList0"] == null)
					{
						Session["PlayList0"] = menuBoardNode.SelectSingleNode("./PLAYLIST[@id='0']");
					}
					if (Session["PlayList1"] == null)
					{
						Session["PlayList1"] = menuBoardNode.SelectSingleNode("./PLAYLIST[@id='1']");
					}
				}

				itemAttributesSelector.IsMenuBoard = true;
            }
			catch (Exception ex)
			{
				HandleException(ex);
			}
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
				
				LoadContinueMenu();
				
				try
				{
					XmlNode node = (XmlNode)Session["menuBoardNode"];
					lblMenuInfo.Text = "Menu Board " + XmlUtility.GetAttributeValue(node, "id") + ": " + XmlUtility.GetAttributeValue(node, "title");
				}
				catch (Exception ex)
				{
					HandleException(ex);
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void HandlePanel(Control showPanel)
		{

			pnlButtonEditor.Visible = false;
			pnlEditor.Visible = false;
			pnlItemEditor.Visible = false;
			pnlList.Visible = false;
			pnlAdEditor.Visible = false;

			showPanel.Visible = true;
			MenuProg.AssociatedUpdatePanelID = showPanel.ID;
		}

		protected void btnAddMenu_Click(object sender, EventArgs e)
		{
			Session["PlayList0"] = null;
			Session["PlayList1"] = null;
			ViewState["menuBoardId"] = null;
			HandlePanel(pnlEditor);
			PopulateNode();
			LoadEditor();
		}

		protected void btnCancel_Click(object sender, EventArgs e)
		{
			Session["LoadedMenuBoardsXml"] = Session["SavedMenuBoardsXml"];
            Session["LoadedMenuBoardsXml_Doc"] = null;

            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
		}

		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;

			CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true,false);          

			Response.Redirect("~/Web/MenuManagement/Menu.aspx");
		}

		protected void btnPublish_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;
			
			CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true,false);          

			Response.Redirect("~/Web/MenuManagement/Publish.aspx");
		}

		protected void ddlLanguage_SelectedIndexChanged(object sender, EventArgs e)
		{
			DropDownList ddlLanguage = (DropDownList)sender;
			SaveLanguageText(ViewState["languageId"].ToString());
			ViewState["languageId"] = ddlLanguage.SelectedValue;
			LoadLanguageText(ddlLanguage.SelectedValue);
            LoadMenuDetails();
        }

        protected void ddlSectionLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlSectionLanguage = (DropDownList)sender;
            ViewState["languageId"] = ddlSectionLanguage.SelectedValue;

            XmlNode node = (XmlNode)Session["menuBoardItemNode"];
            SetPrevNextStateForButtonTypes();
            if (node != null)
            {
                // Display the section button editor
                ShowButtonType(btnSection);
                LoadMenuBoardSection(node);
            }
        }

        private XmlDocument GetLoadedMenus()
        {

            if (Session["LoadedMenusXml_Doc"] == null || Session["LoadedMenusXml"].ToString().Length != ((XmlDocument)Session["LoadedMenusXml_Doc"]).OuterXml.Length)
            {
                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(Session["LoadedMenusXml"].ToString());
                Session["LoadedMenusXml_Doc"] = oDoc;
            }
            if (Session["LoadedMenusXml_Doc"] != null)
            {
                return (XmlDocument)Session["LoadedMenusXml_Doc"];
            }
            return null;


        }

        private void SaveMenusXml(XmlDocument DoctoSave)
        {
            Session["LoadedMenusXml"] = DoctoSave.OuterXml;
            Session["LoadedMenusXml_Doc"] = null;
        }
       
        private void LoadContinueMenu()
		{

			//find out how many buttons we have by looping through each row
			XmlDocument oDoc1  = CurrentMenuValues.GetLoadedMenuBoards();
			XmlElement oRoot1 = oDoc1.DocumentElement;

			if (ViewState["menuBoardId"] != null)
			{
				XmlNode oParentNode1 = oRoot1.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");

				if (GetTemplateContinueMenuBoard())
				{
					//find continue menu
					if (oParentNode1.Attributes["continuemenu"] != null)
					{
						ddlContinueMenu.DataBind();
						ListItem oContinueMenuItem = ddlContinueMenu.Items.FindByValue(oParentNode1.Attributes["continuemenu"].Value);
						if (oContinueMenuItem != null)
						{
							ddlContinueMenu.SelectedValue = oContinueMenuItem.Value;
						}
					}
					lblContinueMenu.Visible = true;
					ddlContinueMenu.Visible = true;
				}
				else
				{
					lblContinueMenu.Visible = false;
					ddlContinueMenu.Visible = false;
				}
			}
		}

		private void CopyMenu()
		{

			XmlDocument oDoc = new XmlDocument();

			string menuID;
			XmlNode node;
			XmlNode oNewNode;
			node = (XmlNode)Session["menuBoardNode"];
			
			oNewNode = node.Clone();

			// Change the ID and title for the new menu
			menuID = Convert.ToString(GetRowCount(grdMenuBoards) + 1);
			oNewNode.Attributes["id"].Value = menuID;

			// Set this equal to the new menu id
			ViewState["menuBoardId"] = menuID;
			Session["menuBoardId"] = menuID;

			if (node.Attributes["title"] != null)
			{
				oNewNode.Attributes["title"].Value = "Copy of " + node.Attributes["title"].Value;
			}
			else
			{
				oNewNode.Attributes["title"].Value = "Copy of menu";
			}


            oDoc = CurrentMenuValues.GetLoadedMenuBoards();
			XmlElement oRoot = oDoc.DocumentElement;
			oRoot.AppendChild(oDoc.ImportNode(oNewNode, true));



            CurrentMenuValues.SaveMenusBoardsXml(oDoc);
			// Add the new node
			Session["menuBoardNode"] = oNewNode;
		}

		protected void ddlMenuButton_Image_SelectedIndexChanged(object sender, EventArgs e)
		{
			

		}

		protected void ddlSelectOther_Image_SelectedIndexChanged(object sender, EventArgs e)
		{
		   
		}

		protected void ddlSelectModifierPopup_Image_SelectedIndexChanged(object sender, EventArgs e)
		{
		   
		}

		private void QuickSort()
		{
			SortedList sl = new SortedList();

            XmlDocument oDoc = CurrentMenuValues.GetLoadedMenuBoards();
			XmlElement oRoot = oDoc.DocumentElement;
			XmlNode oStartNode = oRoot.SelectSingleNode("/MENUBOARDS/MENUBOARD[@id='" + ViewState["menuBoardId"].ToString() + "']");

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

								if (n2.LocalName.ToUpper() == "SECTIONTEXT")
								{
									sl.Add(n2.Attributes["sectiontext"].Value.ToString() + node.Attributes["buttonnumber"].Value.ToString(), node);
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
								if (sl.Contains(itemButtonText) == true)
								{
									sl.Add(itemButtonText + GetTempKey(), node);
								}
								else
								{
									sl.Add(itemButtonText, node);
								}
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
            CurrentMenuValues.SaveMenusBoardsXml(oDoc);
			
		}

		protected void btnQuickSort_Click(object sender, EventArgs e)
		{
			QuickSort();
			grdMenuBoardItems.Rebind();
		}

		/// <summary>
		/// This will return the button text for the posid if found.  If it can't be found it
		/// return a string of ZZZZZZZZZZ and a guid added.
		/// </summary>
		/// <param name="posid">POSID for the item to get the button text for.</param>
		/// <returns></returns>
		private string GetItemByPOSID(string posid)
		{
			if (posid != String.Empty)
			{
				XmlDocument oDoc = new XmlDocument();
				oDoc.LoadXml(Session["LoadedItemsXml"].ToString());
				XmlElement oRoot = oDoc.DocumentElement;
				XmlNode node = oRoot.SelectSingleNode("//ITEMS/ITEM[@posid='" + posid + "']"); 
			   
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

		private string GetTempKey()
		{
			// This will ensure the unfinished item is at the bottom of the list.
			return "ZZZZZZZZZZ" + Guid.NewGuid().ToString();
		}

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
            get { return Common.Enumerations.Permissions.MenuManagement_Access; }
        }

		protected void btnButtonEditorPrevious_Click(object sender, EventArgs e)
		{
			if (SaveButtonType(false))
			{
				//move to the prior record on save.
				int menuItemId = int.Parse(ViewState["menuBoardItemId"].ToString());

				if (menuItemId > 0)
				{
					menuItemId--;
				}
				else
				{
					lblButtonEditorError.Text = "At First Record.";
				}

				ViewState["menuBoardItemId"] = menuItemId;
				PopulatemenuBoardItemNode();
				HandlePanel(pnlButtonEditor);
				HandleButtonType();
			}
		}

		protected void btnButtonEditorNext_Click(object sender, EventArgs e)
		{
			if (SaveButtonType(false))
			{
				//move to the next record on save.
				int menuItemId = int.Parse(ViewState["menuBoardItemId"].ToString());

				if (menuItemId < GetRowCount(grdMenuBoardItems))
				{
					menuItemId++;
				}
				else
				{
					lblButtonEditorError.Text = "At Last Record.";
				}


				ViewState["menuBoardItemId"] = menuItemId;
				PopulatemenuBoardItemNode();
				HandlePanel(pnlButtonEditor);
				HandleButtonType();
			}
		}

		protected void btnMenuItemsPrev_Click(object sender, EventArgs e)
		{
			try
			{
				//move to the prior record on save.
				int menuId = int.Parse(ViewState["menuBoardId"].ToString());

				if (menuId > 0)
				{
					menuId--;
				}
				ViewState["menuBoardId"] = menuId;
				Session["menuBoardId"] = menuId;
				PopulateNode();
				Session["templateName"] = GetTemplateName();

				HandlePanel(pnlItemEditor);
				
				LoadMenuItems();
				grdMenuBoardItems.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnMenuItemsNext_Click(object sender, EventArgs e)
		{
			try
			{
				//move to the next record on save.
				int menuId = int.Parse(ViewState["menuBoardId"].ToString());

				if (menuId < GetRowCount(grdMenuBoards))
				{
					menuId++;
				}
				ViewState["menuBoardId"] = menuId;
				Session["menuBoardId"] = menuId;
				PopulateNode();
				Session["templateName"] = GetTemplateName();
				HandlePanel(pnlItemEditor);
				LoadMenuItems();
				grdMenuBoardItems.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnMenuPrev_Click(object sender, EventArgs e)
		{
			try
			{
				SaveMenuDetails();

				//move to the prior record on save.
				int menuId = int.Parse(ViewState["menuBoardId"].ToString());

				if (menuId > 0)
				{
					menuId--;
				}
				ViewState["menuBoardId"] = menuId;
				Session["menuBoardId"] = menuId;


				HandlePanel(pnlEditor);
				PopulateNode();
				LoadEditor();

				if(ViewState["SelectedAd"] != null)
				{
					HandlePanel(pnlAdEditor);
					LoadMedia();
				}

			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnMenuNext_Click(object sender, EventArgs e)
		{
			try
			{
				SaveMenuDetails();

				//move to the next record on save.
				int menuId = int.Parse(ViewState["menuBoardId"].ToString());

				if (menuId < GetRowCount(grdMenuBoards))
				{
					menuId++;
				}
				ViewState["menuBoardId"] = menuId;
				Session["menuBoardId"] = menuId;

				HandlePanel(pnlEditor);
				PopulateNode();
				LoadEditor();

				if (ViewState["SelectedAd"] != null)
				{
					HandlePanel(pnlAdEditor);
					LoadMedia();
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		private void SetPrevNextStateForMenus()
		{
			try
			{
				if (ViewState["menuBoardId"] == null || ViewState["menuBoardId"].ToString().Length == 0)
				{
					btnMenuPrev.Visible = false;
					btnMenuNext.Visible = false;
					lblMenuPageNumber.Visible = false;
					btnAdPrev.Visible = false;
					btnAdNext.Visible = false;
					lblPageOf.Visible = false;
				}
				else
				{

					lblMenuPageNumber.Visible = true;
					lblPageOf.Visible = true;

					int menuId = int.Parse(ViewState["menuBoardId"].ToString());

					btnMenuPrev.Enabled = (menuId > 1);
					btnMenuNext.Enabled = (menuId < GetRowCount(grdMenuBoards));
					lblMenuPageNumber.Text = menuId + " of " + GetRowCount(grdMenuBoards);


					btnAdPrev.Visible = btnMenuPrev.Visible;
					btnAdNext.Visible = btnMenuNext.Visible;
					lblPageOf.Text = lblMenuPageNumber.Text;
				}
			}
			catch (Exception ex)
			{
				btnMenuPrev.Visible = false;
				btnMenuNext.Visible = false;
				lblMenuPageNumber.Visible = false;
				btnAdPrev.Visible = false;
				btnAdNext.Visible = false;
				lblPageOf.Visible = false;

				HandleException(ex);
			}
		}

		private void SetPrevNextStateForMenusAds()
		{
			try
			{
				if (ViewState["menuBoardId"] == null || ViewState["menuBoardId"].ToString().Length == 0)
				{
					
					btnAdPrev.Visible = false;
					btnAdNext.Visible = false;
					lblPageOf.Visible = false;
				}
				else
				{

					lblPageOf.Visible = true;

					int menuId = int.Parse(ViewState["menuBoardId"].ToString());

					btnAdPrev.Enabled = (menuId > 1);
					btnAdNext.Enabled = (menuId < GetRowCount(grdMenuBoards));
					lblPageOf.Text = menuId + " of " + GetRowCount(grdMenuBoards);
				}
			}
			catch (Exception ex)
			{
				btnAdPrev.Visible = false;
				btnAdNext.Visible = false;
				lblPageOf.Visible = false;

				HandleException(ex);
			}
		}

		private void SetPrevNextStateForMenuItems()
		{
			try
			{
				if (ViewState["menuBoardId"] == null || ViewState["menuBoardId"].ToString().Length == 0)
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

					int menuId = int.Parse(ViewState["menuBoardId"].ToString());

					btnMenuItemsPrev.Enabled = (menuId > 1);
					btnMenuItemsNext.Enabled = (menuId < grdMenuBoards.MasterTableView.Items.Count);
					lblMenuItemsPageNumber.Text = menuId + " of " + GetRowCount(grdMenuBoards);
				}
			}
			catch (Exception ex)
			{
				btnMenuItemsPrev.Visible = false;
				btnMenuItemsNext.Visible = false;
				lblMenuItemsPageNumber.Visible = false;
				HandleException(ex);
			}
		}

		private void SetPrevNextStateForButtonTypes()
		{
			int menuItemId = int.Parse(ViewState["menuBoardItemId"].ToString());

			btnButtonEditorPrevious.Enabled = (menuItemId > 1);
			btnButtonEditorNext.Enabled = (menuItemId < GetRowCount(grdMenuBoardItems));
			lblButtonPageNumber.Text = menuItemId + " of " + GetRowCount(grdMenuBoardItems);
		}

		protected void btnDetail_Click(object sender, EventArgs e)
		{
			HandlePanel(pnlEditor);
			ViewState["SelectedAd"] = null;
		}

		protected void btnAd1_Click(object sender, EventArgs e)
		{
			HandlePanel(pnlAdEditor);
			ViewState["SelectedAd"] = "0";
			LoadMedia();
		}

		protected void btnAd2_Click(object sender, EventArgs e)
		{
			HandlePanel(pnlAdEditor);
			ViewState["SelectedAd"] = "1";
			LoadMedia();
		}

		protected void btnAdDetail_Click(object sender, EventArgs e)
		{
			SavePlayList();
			HandlePanel(pnlEditor);
			ViewState["SelectedAd"] = null;
		}

		protected void btnAdAd1_Click(object sender, EventArgs e)
		{
			HandlePanel(pnlAdEditor);
			SavePlayList();
			ViewState["SelectedAd"] = "0";
			LoadMedia();            
		}

		protected void btnAdAd2_Click(object sender, EventArgs e)
		{
			HandlePanel(pnlAdEditor);
			SavePlayList();
			ViewState["SelectedAd"] = "1";
			LoadMedia();
		}

		private void SavePlayList()
		{
			if (ViewState["SelectedAd"] != null)
			{
				string selectedAd = ViewState["SelectedAd"].ToString();

				Session["PlayList" + selectedAd] = CreatePlayList(selectedAd);

			}
		}

		private XmlNode CreatePlayList(string id)
		{
			XmlDocument oDoc  = CurrentMenuValues.GetLoadedMenuBoards();

			XmlElement newPlaylist = oDoc.CreateElement("PLAYLIST");
			XmlAttribute attrId = oDoc.CreateAttribute("id");
			XmlAttribute attrDuration = oDoc.CreateAttribute("imageduration");
			XmlAttribute attrTransition = oDoc.CreateAttribute("trasition");
			XmlAttribute attrImpressions = oDoc.CreateAttribute("trackimpressions");

			attrId.Value = id;

			int dur = 5;
			int.TryParse(txtDuration.Text, out dur);
			if (dur < 5) dur = 5;

			attrDuration.Value = dur.ToString();
			attrTransition.Value = "";

			if (chktrackimpressions.Checked == true)
			{
				attrImpressions.Value = "true";
			}
			else
			{
				attrImpressions.Value = "false";
			}

			newPlaylist.Attributes.Append(attrId);
			newPlaylist.Attributes.Append(attrDuration);
			newPlaylist.Attributes.Append(attrTransition);
			newPlaylist.Attributes.Append(attrImpressions);

			
			newPlaylist.SetAttribute("transition", ddlTransition.SelectedValue);

			for (int i = 0; i < lbPlaylist.Items.Count; i++)
			{
				XmlNode ad = oDoc.CreateElement("AD");
				XmlAttribute fileName = oDoc.CreateAttribute("filename");

				fileName.Value = lbPlaylist.Items[i].Text;

				ad.Attributes.Append(fileName);

				newPlaylist.AppendChild(ad);
			}

			return newPlaylist;

		}

		private void LoadMedia()
		{
			chktrackimpressions.Checked = false;//default to false! 

			SetPrevNextStateForMenusAds();

			DataView dv =Common.API.MediaManagement.GetMedia(Session["CompanyId"].ToString(), CurrentMenuValues.ThemeName, "Banners");

			AvailableMedia.Items.Clear();
			lbPlaylist.Items.Clear();

			if (Session["menuBoardNode"] != null)
			{
				XmlElement menuBoardNode = (XmlElement)Session["menuBoardNode"];
				XmlElement playList = null;

				if (menuBoardNode != null)
				{
					string selectedAd = ViewState["SelectedAd"].ToString();

					if (selectedAd == "0")
					{
						lblAdTitle.Text = "MENU BOARD - AD1";
					}
					else
					{
						lblAdTitle.Text = "MENU BOARD - AD2";
					}

					if(Session["PlayList" + selectedAd] != null)
					{
						playList = (XmlElement)Session["PlayList" + selectedAd];
					}
					else
					{
						playList = (XmlElement)menuBoardNode.SelectSingleNode("./PLAYLIST[@id='" + selectedAd + "']");
					}

					if (playList != null)
					{
						foreach (XmlNode n in playList.ChildNodes)
						{
							if (n.Attributes["filename"].Value.ToString().ToLower() != "empty.swf")
							{
								lbPlaylist.Items.Add(n.Attributes["filename"].Value.ToString());
							}
						}

						if (playList.Attributes["trackimpressions"].Value.ToLower() == "true")
						{
							chktrackimpressions.Checked = true;
						}
						else
						{
							chktrackimpressions.Checked = false;
						}

						txtDuration.Text = playList.GetAttribute("imageduration");
						ddlTransition.SelectedIndex = 0;
						if (playList.GetAttribute("transition").Length > 0)
						{
							try
							{
								ddlTransition.SelectedValue = playList.GetAttribute("transition");
							}
							catch { }
						}
					}
					else
					{
						txtDuration.Text = "5";
						ddlTransition.SelectedIndex = 0;
						chktrackimpressions.Checked = false; 

						string ad0 = ((XmlElement)menuBoardNode).GetAttribute("ad");
						string ad2 = ((XmlElement)menuBoardNode).GetAttribute("ad2");

						if (ad0.Length > 0)
						{
							if (ad0.ToLower() != "empty.swf")
							{
								if (ViewState["SelectedAd"].ToString() == "0")
								{
									lbPlaylist.Items.Add(ad0);
								}
							}
						}

						if (ad2.Length > 0)
						{
							if (ad2.ToLower() != "empty.swf")
							{
								if (ViewState["SelectedAd"].ToString() == "1")
								{
									lbPlaylist.Items.Add(ad2);
								}
							}

						}
					}
				}

			}

			foreach (DataRow dr in dv.Table.Rows)
			{
				ListItem li = lbPlaylist.Items.FindByText(dr["FileName"].ToString());

				if (li == null)
				{
					AvailableMedia.Items.Add(dr["FileName"].ToString());
				}
			}
		}

		protected void moveallright_Click(object sender, EventArgs e)
		{
			for(int i = AvailableMedia.Items.Count -1; i >= 0; i--) 
			{
				string value = AvailableMedia.Items[i].Text;

				AvailableMedia.Items.RemoveAt(i);
				lbPlaylist.Items.Add(value);
			}
		}

		protected void moveoneright_Click(object sender, EventArgs e)
		{
			for (int i = AvailableMedia.Items.Count - 1; i >= 0; i--)
			{
				if (AvailableMedia.Items[i].Selected == true)
				{
					string value = AvailableMedia.Items[i].Text;

					AvailableMedia.Items.RemoveAt(i);
					lbPlaylist.Items.Add(value);
				}
			}
		}

		protected void moveallleft_Click(object sender, EventArgs e)
		{
			for (int i = lbPlaylist.Items.Count - 1; i >= 0; i--)
			{
				string value = lbPlaylist.Items[i].Text;

				lbPlaylist.Items.RemoveAt(i);
				AvailableMedia.Items.Add(value);
			}

		}

		protected void moveoneleft_Click(object sender, EventArgs e)
		{
			for (int i = lbPlaylist.Items.Count - 1; i >= 0; i--)
			{
				if (lbPlaylist.Items[i].Selected == true)
				{
					string value = lbPlaylist.Items[i].Text;

					lbPlaylist.Items.RemoveAt(i);
					AvailableMedia.Items.Add(value);
				}
			}
		 
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			btnPublish.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnSave.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);

            if (!CurrentUser.IsNEXTEPUser)
            {
                btnDeleteAll.Visible = false;
            }
            else if (CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_DeleteAllMenuItems) == Common.Enumerations.PermissionRights.None)
            {
                btnDeleteAll.Visible = false;
            }
        }

		protected void grdMenuBoards_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			try
			{
				grdMenuBoards.DataSource = MenusDataSource;
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		private void SetMenuItemsProperties(GridDataItem dataItem)
		{
			try
			{
				//enable edit items if template is populated
				LinkButton oItemsButton = (LinkButton)dataItem.FindControl("lnkMenuItems");
				string id = dataItem.GetDataKeyValue("id").ToString();
				oItemsButton.Enabled = TemplatePopulated(id);
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		private void SetPreviewProperties(GridDataItem dataItem)
		{
			try
			{
				LinkButton lnkPreview = (LinkButton)dataItem.FindControl("lnkPreview");
				lnkPreview.Visible = CurrentMenuValues.IsPreviewAvailable;
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		private void SetDeleteProperties(GridDataItem dataItem)
		{
			try
			{
				//enable or disable remove button
				ImageButton oDeleteButton = (ImageButton)dataItem.FindControl("btnRemoveMenu");
				string id = dataItem.GetDataKeyValue("id").ToString();

				if (ExistsInMenuBoardItems(id) || ExistsInMenuBoard(id))
				{
					oDeleteButton.Visible = false;
					oDeleteButton.Enabled = false;
				}
				else
				{
					oDeleteButton.Visible = true;
					oDeleteButton.Enabled = true;
					oDeleteButton.OnClientClick = "return confirm('Are you sure you want to delete this menu?');";
				}

				// Don't allow them to remoe the first menu board.
				if (id == "1")
				{
					oDeleteButton.Visible = false;
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdMenuBoards_OnItemDataBound(object sender, GridItemEventArgs e)
		{
			try
			{
				if (e.Item is GridDataItem)
				{
					GridDataItem dataItem = e.Item as GridDataItem;

					SetMenuItemsProperties(dataItem);
					SetPreviewProperties(dataItem);
					SetDeleteProperties(dataItem);
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}

		}

		private int GetRowCount(RadGrid grid)
		{
			return grid.MasterTableView.Items.Count;
		}

		protected void EditMenuBoard(object sender, EventArgs e)
		{
			try
			{
				LinkButton link = sender as LinkButton;
				ViewState["menuBoardId"] = link.CommandArgument.ToString();
				HandlePanel(pnlEditor);
				PopulateNode();
				LoadEditor();      
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void CopyMenuBoard(object sender, EventArgs e)
		{
			try
			{
				LinkButton link = sender as LinkButton;
				ViewState["menuBoardId"] = link.CommandArgument.ToString();
				Session["menuBoardId"] = link.CommandArgument.ToString();
				PopulateNode();
				CopyMenu();
				HandlePanel(pnlEditor);
				PopulateNode();
				LoadEditor();     
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void PreviewMenuBoard(object sender, EventArgs e)
		{
			try
			{
				LinkButton link = sender as LinkButton;
				ViewState["menuBoardId"] = link.CommandArgument.ToString();
				Session["menuBoardId"] = link.CommandArgument.ToString();
				Common.API.Locations loc = Common.API.Locations.GetLocation(Session["LocationId"].ToString());
				Preview.Utility.SetCurrentPreviewSettings(loc.CompanyIdentifier, loc.Theme.ThemeName, loc.LocationIdentifier, Preview.Utility.CurrentPreviewTypes.MenuBoard, link.CommandArgument.ToString());
				ClientScript.RegisterStartupScript(this.GetType(), "ShowPreview", "PreviewMenu();", true);
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void EditMenuBoardItems(object sender, EventArgs e)
		{
			try
			{
				LinkButton link = sender as LinkButton;
				ViewState["menuBoardId"] = link.CommandArgument.ToString();
				Session["menuBoardId"] = link.CommandArgument.ToString();
				PopulateNode();
				Session["templateName"] = GetTemplateName();
				HandlePanel(pnlItemEditor);
				LoadMenuItems();
				grdMenuBoardItems.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void RemoveMenuBoard(object sender, EventArgs e)
		{
			try
			{
				ImageButton button = sender as ImageButton;
				RemoveMenuBoard(button.CommandArgument.ToString());
				grdMenuBoards.Rebind();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdMenuBoards_OnRowDrop(object sender, GridDragDropEventArgs e)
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

                
				Grid.MoveMenuToPosition(sourceId, destinationId, moveAbove, MoveMenuBoardUp, MoveMenuBoardDown);

                
				grdMenuBoards.Rebind();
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
				ImageButton button = sender as ImageButton;
				EditMenuItemEnabled(button.CommandArgument);
				grdMenuBoardItems.Rebind();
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
				LinkButton link = sender as LinkButton;
				ViewState["menuBoardItemId"] = link.CommandArgument.ToString();
				PopulatemenuBoardItemNode();
				HandlePanel(pnlButtonEditor);
				HandleButtonType();

			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdMenuBoardItems_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			try
			{
				grdMenuBoardItems.DataSource = MenuItemsDataSource;
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		private void SetButtonTypeProperties(GridDataItem dataItem)
		{
			try
			{
				DropDownList ddlButtonType = (DropDownList)dataItem.FindControl("ddlButtonType");
				if (ddlButtonType.Items.FindByValue(dataItem.GetDataKeyValue("buttontype").ToString()) != null)
				{
					ddlButtonType.SelectedValue = dataItem.GetDataKeyValue("buttontype").ToString();
				}
				else
				{
					ddlButtonType.SelectedValue = GetTemplateDefaultButtonType();
				}
				ddlButtonType.Attributes.Add("OnChange", "if(!Confirmation(this.id, this.value, '" + dataItem.GetDataKeyValue("buttontype").ToString() + "')) return false;");


			}
			catch(Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdMenuBoardItems_OnItemDataBound(object sender, GridItemEventArgs e)
		{
			try
			{
				if (e.Item is GridDataItem)
				{
					GridDataItem dataItem = e.Item as GridDataItem;
					Grid.SetButtonTypeProperties(dataItem, GetTemplateDefaultButtonType, true);
					Grid.SetEnableButtonProperties(dataItem, true);
					Grid.SetEditButtonProperties(dataItem, true);
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void grdMenuBoardItems_OnRowDrop(object sender, GridDragDropEventArgs e)
		{
			try
			{
				GridDataItem dest = e.DestDataItem;
				if (dest == null)
				{
					grdMenuBoardItems.Rebind();
					return;
				}

				GridDataItem source = e.DraggedItems[0];

				int destinationId = (int)dest.GetDataKeyValue("buttonnumber");
				int sourceId = (int)source.GetDataKeyValue("buttonnumber");

				bool moveAbove = (e.DropPosition == GridItemDropPosition.Above);

				Grid.MoveMenuToPosition(sourceId, destinationId, moveAbove, MoveMenuBoardItemUp, MoveMenuBoardItemDown);

				grdMenuBoardItems.Rebind();
			}

			catch (Exception ex)
			{
				HandleException(ex);
			}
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
            }
        }

        private string GetButtonTextByPosId(string posId)
        {
            string buttonText = "";
            if (posId != null && posId.Length > 0)
            {
                string posid = posId;
                XmlDocument _itemsDoc = CurrentMenuValues.GetLoadedItemsXml();

                if (_itemsDoc != null)
                {
                    XmlElement itemsEle = _itemsDoc.DocumentElement;

                    if (itemsEle != null)
                    {
                        XmlElement itemXml = (XmlElement)itemsEle.SelectSingleNode("./ITEM[@posid='" + posid + "']");

                        if (itemXml != null)
                        {
                            XmlElement textNode = (XmlElement)itemXml.SelectSingleNode("TEXT");

                            if (textNode != null)
                            {
                                XmlElement buttonTextNode = (XmlElement)textNode.SelectSingleNode("BUTTONTEXT");

                                if (buttonTextNode != null)
                                {
                                    buttonText = buttonTextNode.GetAttribute("buttontext");
                                }
                            }
                        }
                    }
                }
            }
            return buttonText;
        }

		protected void btnDeleteAll_Click(object sender, EventArgs e)
        {

            DeleteAllMenuBoardItems();
       }

        protected void itemPrompt_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            LoadButtonTextLabel((Control)sender, e.Value);
        }
    }
}
