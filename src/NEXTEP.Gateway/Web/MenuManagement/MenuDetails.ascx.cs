using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml;
using NEXTEP.Gateway.Common.Utilities;
using System.Text.RegularExpressions;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class MenuDetails : System.Web.UI.UserControl
    {

        private void ShowHideControls(bool announceChecked)
        {
            //show Text and Header for Announcement
            lblAnnounceHeader.Visible = announceChecked;
            lblAnnounceText.Visible = announceChecked;
            txtAnnounceHeader.Visible = announceChecked;
            txtAnnounceText.Visible = announceChecked;
            ddlAnnounceLanguage.Visible = announceChecked;
        }

        private bool ShowModificationPopUp { get; set; }

        private string _sessionKey;
        public string SessionKey
        {
            get { return _sessionKey; }
            set { _sessionKey = value; }
        }

        public void InitMenu(bool select)
        {
            if (select)
            {
                Session[_sessionKey] = null;
            }

            ddlPosition.Items.Clear();

            XmlElement menuNode;

            if (Session[_sessionKey] == null)
            {
                menuNode = (XmlElement)((BaseMenusPage)Page).CreateEmptyMenuNode();
                Session[_sessionKey] = menuNode;
            }
            else
            {
                menuNode = (XmlElement)Session[_sessionKey];
            }

            if (Page is Menus || Page is EOSMenus)
            {
                //if new add it to the end for now...
                //show drop down on new menus only (from the add or from doing a copy)
                trMenuPosition.Visible = !select;

                if (!select)
                {
                    //fill with the total number of menus...
                    XmlDocument menuXmlDoc = ((BaseMenusPage)Page).GetLoadedMenus();

                    XmlNodeList menus = menuXmlDoc.DocumentElement.SelectNodes("./MENU");
                    XmlElement menuXml;
                    foreach (XmlNode menu in menus)
                    {
                        menuXml = (XmlElement)menu;
                        string id = menuXml.GetAttribute("id");
                        string text = id + " - " + menuXml.GetAttribute("title");
                        ddlPosition.Items.Add(new ListItem(text, id));
                    }

                    if (menuNode.GetAttribute("id").Length == 0)
                    {
                        string newId = (menus.Count + 1).ToString();
                        ddlPosition.Items.Add(newId);
                        ddlPosition.SelectedValue = newId;
                    }
                }
            }


            if (Page is Menus)
            {
                ddlVoiceover.DataSource = ((Menus)(this.Page)).VoiceoverDataSource;
            }
            else
            {
                ddlVoiceover.DataSource = ((EOSMenus)(this.Page)).VoiceoverDataSource;
            }

            ddlVoiceover.DataBind();

            if (Page is Menus)
            {
                ddlAd.DataSource = ((Menus)(this.Page)).AdDataSource;
            }
            else
            {
                ddlAd.DataSource = ((EOSMenus)(this.Page)).AdDataSource;
            }
            ddlAd.DataBind();

            if (Page is Menus)
            {
                ddlTemplate.DataSource = ((Menus)(this.Page)).TemplateDataSource;
            }
            else
            {
                ddlTemplate.DataSource = ((EOSMenus)(this.Page)).TemplateDataSource;
            }
            ddlTemplate.DataBind();

            if (Page is Menus)
            {
                ddlBackGround.DataSource = ((Menus)(this.Page)).OtherDataSource;
            }
            else
            {
                ddlBackGround.DataSource = ((EOSMenus)(this.Page)).OtherDataSource;
            }

            ddlBackGround.DataBind();

            ShowHideControls(chkAnnounce.Checked);

            if (select)
            {
                SelectItemOrEmpty(ddlAd, null);
                SelectItemOrEmpty(ddlVoiceover, null);
                SelectItemOrEmpty(ddlTemplate, null);
                SelectItemOrEmpty(ddlBackGround, null);

                txtMenuTitle.Text = "";
                chkAlcohol.Checked = false;
                chkUpsell.Checked = false;
                chkEmployee.Checked = false;
                chkHighlight.Checked = false;
                chkAnnounce.Checked = false;
                chkPromotedItems.Checked = false;
                chkStartMenu.Checked = false;
                txtMenuHeader.Text = "";
                txtAnnounceHeader.Text = "";
                txtTag.Text = string.Empty;
            }
        }

        public void LoadMenuDetails()
        {
            InitMenu(false);

            XmlElement menuNode;
            menuNode = (XmlElement)Session[_sessionKey];
            txtMenuTitle.Text = XmlUtility.GetAttributeValue(menuNode, "title");


            txtTag.Text = menuNode.GetAttribute("tag").Replace(" ", string.Empty);

            ListItem itmVoiceover = ddlVoiceover.Items.FindByValue(XmlUtility.GetAttributeValue(menuNode, "voiceover"));
            SelectItemOrEmpty(ddlVoiceover, itmVoiceover);

            ListItem itmAd = ddlAd.Items.FindByValue(XmlUtility.GetAttributeValue(menuNode, "ad"));
            SelectItemOrEmpty(ddlAd, itmAd);

            chkAlcohol.Checked = XmlUtility.GetAttributeValue(menuNode, "alcohol").ToLower() == "true";
            chkUpsell.Checked = XmlUtility.GetAttributeValue(menuNode, "upsell").ToLower() == "true";
            chkEmployee.Checked = XmlUtility.GetAttributeValue(menuNode, "employee").ToLower() == "true";
            chkHighlight.Checked = XmlUtility.GetAttributeValue(menuNode, "highlight").ToLower() == "true";

            if (Page is EOSMenus)
            {
                chkAnnounce.Visible = false;
                lblAnnounce.Visible = false;
            }
            else
            {
                chkAnnounce.Checked = XmlUtility.GetAttributeValue(menuNode, "announce").ToLower() == "true";
            }

            chkPromotedItems.Checked = XmlUtility.GetAttributeValue(menuNode, "promoteditems").ToLower() == "true";
            chkStartMenu.Checked = XmlUtility.GetAttributeValue(menuNode, "startmenu").ToLower() == "true";

            ShowHideControls(chkAnnounce.Checked);


            ListItem itmTemplate = ddlTemplate.Items.FindByValue(XmlUtility.GetAttributeValue(menuNode, "template"));
            if (itmTemplate != null)
            {
                itmTemplate.Selected = true;
            }

            setModificationPopUp();

            lblModMenuDescription.Visible = ShowModificationPopUp;
            lblModHeader.Visible = ShowModificationPopUp;
            txtModMenuDescription.Visible = ShowModificationPopUp;
            txtModHeader.Visible = ShowModificationPopUp;

            ListItem itmBackground = ddlBackGround.Items.FindByValue(XmlUtility.GetAttributeValue(menuNode, "menubg"));
            SelectItemOrEmpty(ddlBackGround, itmBackground);

            if ((Page is Menus || Page is EOSMenus) && trMenuPosition.Visible)
            {
                if (menuNode.GetAttribute("id").Length == 0)
                {
                    menuNode.SetAttribute("id", ddlPosition.Items[ddlPosition.Items.Count - 1].Value);
                }

                ddlPosition.SelectedValue = menuNode.GetAttribute("id");
            }
        }

        public void LoadLanguageText(string languageId)
        {
            XmlNode menuNode;
            menuNode = (XmlNode)Session[_sessionKey];
            ddlLanguage.SelectedValue = languageId;
            ViewState["langid"] = languageId;
            XmlElement Header = (XmlElement)menuNode.SelectSingleNode("./HEADER[@languageid='" + languageId + "']");
            XmlElement menuDescription = (XmlElement)menuNode.SelectSingleNode("./MENUDESCRIPTION[@languageid='" + languageId + "']");

            txtMenuHeader.Text = Header?.GetAttribute("headertext");
            txtAnnounceHeader.Text = Header?.GetAttribute("atitle");
            txtAnnounceText.Text = Header?.GetAttribute("atext");
            txtMenuDescription.Text = menuDescription?.GetAttribute("menudescriptiontext");
            txtModHeader.Text = Header?.GetAttribute("modificationheader");
            txtModMenuDescription.Text = menuDescription?.GetAttribute("modificationmenudescription");
        }

        public void SaveLanguageText()
        {
            string languageId = ddlLanguage.SelectedValue.ToString();

            if (ViewState["langid"] != null)
            {
                languageId = ViewState["langid"].ToString();
            }

            XmlElement menuNode;
            XmlElement tempNode;


            menuNode = (XmlElement)Session[_sessionKey];

            setModificationPopUp();

            tempNode = (XmlElement)menuNode.SelectSingleNode("./HEADER[@languageid='" + languageId + "']");

            if (tempNode != null)
            {
                tempNode.Attributes["headertext"].Value = txtMenuHeader.Text;

                // Limit the number of character that will be pulled for the prompt header and text
                if (txtAnnounceHeader.Text.Length > 55)
                {
                    txtAnnounceHeader.Text = txtAnnounceHeader.Text.Substring(0, 55);
                }
                if (txtAnnounceText.Text.Length > 300)
                {
                    txtAnnounceText.Text = txtAnnounceText.Text.Substring(0, 300);
                }

                tempNode.SetAttribute("atitle", txtAnnounceHeader.Text);
                tempNode.SetAttribute("atext", txtAnnounceText.Text);
                tempNode.SetAttribute("modificationheader", ShowModificationPopUp ? txtModHeader.Text : "");
            }
            else
            {
                XmlDocument oDoc = menuNode.OwnerDocument;
                XmlElement omenuTextElem = oDoc.CreateElement("HEADER");
                XmlAttribute omenuTextLanguageAttr = oDoc.CreateAttribute("languageid");
                XmlAttribute omenuTextAttr = oDoc.CreateAttribute("headertext");
                omenuTextLanguageAttr.Value = languageId;
                omenuTextAttr.Value = txtMenuHeader.Text;
                omenuTextElem.Attributes.Append(omenuTextLanguageAttr);
                omenuTextElem.Attributes.Append(omenuTextAttr);

                menuNode.SetAttribute("atitle", txtAnnounceHeader.Text);
                menuNode.SetAttribute("atext", txtAnnounceText.Text);
                menuNode.SetAttribute("modificationheader", ShowModificationPopUp ? txtModHeader.Text : "");

                menuNode.AppendChild(omenuTextElem);

            }

            tempNode = (XmlElement)menuNode.SelectSingleNode("./MENUDESCRIPTION[@languageid='" + languageId + "']");

            XmlNode header = menuNode.FirstChild;
            // check if the menudescription element follows the header element
            if (tempNode != null && header.NextSibling.Name != "MENUDESCRIPTION")
            {
                // it's not in the correct position in the xml. remove it. reset the tempNode
                menuNode.RemoveChild(tempNode);
                tempNode = (XmlElement)menuNode.SelectSingleNode("./MENUDESCRIPTION[@languageid='" + languageId + "']");
            }

            if (tempNode != null)
            {
                tempNode.Attributes["menudescriptiontext"].Value = txtMenuDescription.Text;
                tempNode.SetAttribute("modificationmenudescription", ShowModificationPopUp ? txtModMenuDescription.Text : "");
            }
            else
            {
                XmlDocument oDoc = menuNode.OwnerDocument;
                XmlElement omenuTextElem = oDoc.CreateElement("MENUDESCRIPTION");
                XmlAttribute omenuTextLanguageAttr = oDoc.CreateAttribute("languageid");
                XmlAttribute omenuTextAttr = oDoc.CreateAttribute("menudescriptiontext");
                omenuTextLanguageAttr.Value = languageId;
                omenuTextAttr.Value = txtMenuDescription.Text;
                omenuTextElem.Attributes.Append(omenuTextLanguageAttr);
                omenuTextElem.Attributes.Append(omenuTextAttr);
                menuNode.SetAttribute("modificationmenudescription", ShowModificationPopUp ? txtModMenuDescription.Text : "");

                // insert the element after the header
                menuNode.InsertAfter(omenuTextElem, menuNode.FirstChild);
            }

            Session[_sessionKey] = menuNode;

        }

        protected void ddlLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddlLanguage = (DropDownList)sender;
                SaveLanguageText();
                LoadLanguageText(ddlLanguage.SelectedValue);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                if (Page is Menus)
                {
                    ((Menus)Page).HandlePanel(null);
                }
                else
                {
                    ((EOSMenus)Page).HandlePanel(null);
                }
            }
        }

        public void LoadUpSellItem()
        {
            XmlNode oNode;
            oNode = (XmlNode)Session[_sessionKey];
            ddlUpsellItem.SelectedPOSID = XmlUtility.GetAttributeValue(oNode.SelectSingleNode("./UPSELLITEM"), "posid");
        }

        public void SaveDetails(bool newMenu, int count)
        {
            XmlElement menuXml;
            menuXml = (XmlElement)Session[_sessionKey];

            if (newMenu && menuXml.GetAttribute("id").Length == 0)
            {
                menuXml.SetAttribute("id", count.ToString());
            }
            menuXml.SetAttribute("title", txtMenuTitle.Text);

            //remove anything not 
            string tag = txtTag.Text.ToLower();
            Regex rgx = new Regex("[^a-z0-9]");
            tag = rgx.Replace(tag, "");

            menuXml.SetAttribute("tag", tag);
            menuXml.SetAttribute("voiceover", ddlVoiceover.SelectedValue);
            menuXml.SetAttribute("ad", ddlAd.SelectedValue);
            menuXml.SetAttribute("template", ddlTemplate.SelectedValue);
            menuXml.SetAttribute("alcohol", chkAlcohol.Checked.ToString().ToLower());
            menuXml.SetAttribute("upsell", chkUpsell.Checked.ToString().ToLower());
            menuXml.SetAttribute("employee", chkEmployee.Checked.ToString().ToLower());
            menuXml.SetAttribute("highlight", chkHighlight.Checked.ToString().ToLower());
            menuXml.SetAttribute("announce", chkAnnounce.Checked.ToString().ToLower());
            menuXml.SetAttribute("promoteditems", chkPromotedItems.Checked.ToString().ToLower());
            menuXml.SetAttribute("startmenu", chkStartMenu.Checked.ToString().ToLower());
            menuXml.SetAttribute("menubg", ddlBackGround.SelectedValue);

            Session[_sessionKey] = menuXml;

            int menuId = int.Parse(menuXml.GetAttribute("id"));
            int newPos = string.IsNullOrWhiteSpace(ddlPosition.SelectedValue) ? menuId : int.Parse(this.ddlPosition.SelectedValue);

            //reset the loaded xml
            if (menuXml.ParentNode == null)
            {
                menuXml.OwnerDocument.DocumentElement.AppendChild(menuXml);
            }

            Session[_sessionKey] = null; //wipe from session to prevent the node from being saved again...
            ((BaseMenusPage)Page).SaveMenustoSession(menuXml.OwnerDocument);

            if (menuId != newPos)
            {
                bool moveBefore = true;
                if (newPos == count)
                {
                    moveBefore = false;
                }
                else if (newPos > menuId)
                {
                    moveBefore = false;
                }

                if (Page is Menus)
                {
                    ((Menus)(this.Page)).MoveMenuToPosition(menuId, newPos, moveBefore);
                }
                else
                {
                    ((EOSMenus)(this.Page)).MoveMenuToPosition(menuId, newPos, moveBefore);
                }
            }

        }

        public void SaveUpSellItem()
        {
            try
            {

                XmlNode oNode;
                XmlNode tempNode;

                oNode = (XmlNode)Session[_sessionKey];

                tempNode = oNode.SelectSingleNode("./UPSELLITEM");

                if (tempNode != null)
                {
                    tempNode.Attributes["posid"].Value = ddlUpsellItem.SelectedPOSID;
                }
                else
                {
                    XmlDocument oDoc = oNode.OwnerDocument;
                    XmlElement omenuTextElem = oDoc.CreateElement("UPSELLITEM");
                    XmlAttribute omenuTextAttr = oDoc.CreateAttribute("posid");
                    omenuTextAttr.Value = ddlUpsellItem.SelectedPOSID;
                    omenuTextElem.Attributes.Append(omenuTextAttr);

                    oNode.AppendChild(omenuTextElem);
                }

                Session["menuNode"] = oNode;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void CheckDetailAttribute(XmlNode oNode, string attribute)
        {
            XmlElement oElement = (XmlElement)oNode;
            if (!oElement.HasAttribute(attribute))
            {
                XmlAttribute oAttribute = oNode.OwnerDocument.CreateAttribute(attribute);
                oAttribute.Value = String.Empty;
                oNode.Attributes.Append(oAttribute);
                Session["menuNode"] = oNode;
            }
        }


        private void SelectItemOrEmpty(DropDownList list, ListItem item)
        {
            if (Page is Menus)
            {
                ((Menus)Page).SelectItemOrEmpty(list, item);
            }
            else
            {
                ((EOSMenus)Page).SelectItemOrEmpty(list, item);
            }
        }

        protected void chkAnnounce_CheckedChanged(object sender, EventArgs e)
        {
            ShowHideControls(chkAnnounce.Checked);
        }

        protected void ddlTemplate_OnSelectedIndexChange(object sender, EventArgs e)
        {
            setModificationPopUp();

            lblModHeader.Visible = ShowModificationPopUp;
            lblModMenuDescription.Visible = ShowModificationPopUp;
            txtModHeader.Visible = ShowModificationPopUp;
            txtModMenuDescription.Visible = ShowModificationPopUp;


        }

        protected void setModificationPopUp()
        {
            string templateString = Preview.Utility.GetTemplateXml();
            XmlDocument templateXml = new XmlDocument();

            if (!String.IsNullOrEmpty(templateString))
            {
                templateXml.LoadXml(templateString);
            }

            XmlElement templateNode = (XmlElement)templateXml.SelectSingleNode("./TEMPLATES/TEMPLATE[@name='" + ddlTemplate.SelectedValue + "']");

            if (templateNode != null)
            {
                ShowModificationPopUp = XmlUtility.GetAttributeValue(templateNode, "modificationpopup").ToLower() == "true";
            }
        }
    }
}