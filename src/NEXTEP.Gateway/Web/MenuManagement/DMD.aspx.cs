using System;
using System.Data;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Enumerations;
using System.Web.Services;
using System.Web;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class DMD : BasePage
    {
        private const string SECTIONTYPE_PLAYLIST = "PLAYLIST";
        private const string SECTIONTYPE_OSM = "OSM";
        private const string SECTIONTYPE_MENUBOARD = "MENUBOARD";
        private const string SECTIONTYPE_CUSTOMERPAYMENT = "CUSTOMERPAYMENT";
        private const string SECTIONTYPE_CUSTOMERRECEIPT = "CUSTOMERRECEIPT";
        private const string SECTIONTYPE_CUSTOMERPROMPT = "CUSTOMERPROMPT";
        private const string SECTIONTYPE_CUSTOMERCODE = "CUSTOMERCODE";
        private const string SECTIONTYPE_POSCLOSED = "POSCLOSED";
        private const string SECTIONTYPE_RSS = "RSS";

        private Hashtable _ordersExpandedState;
        private IDictionary<string, string> _dmdDevices;

        private bool loadTypes = true;
        private bool previewSplash = false;

        public class DmdSplashSettings
        {
            public bool isSplash;
            public string workingXmlFileName;
            public string pcOrSplashId;
            public string splashOrDMDHeader;

            public DmdSplashSettings(string queryString)
            {
                isSplash = bool.TryParse(queryString, out isSplash) ? isSplash : false;
                workingXmlFileName = isSplash ? "WorkingSplashXml" : "WorkingDDMDXml";
                pcOrSplashId = isSplash ? "splashid" : "pcid";
                splashOrDMDHeader = isSplash ? "Splash: " : "DMD: ";
            }
        }

        private void LoadDevices()
        {
            Common.API.Locations loc = Common.API.Locations.GetLocation(Session["LocationId"].ToString());
            Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, CurrentLocation);
            XDocument tmProfile = config.GetXDocument();

            //Gather both DMDs and DDMDs in the same query so we can create the drop down in one loop
            List<XElement> displays = tmProfile.Root?.Elements("FILE").Where(f => f.Attribute("name").Value == "kiosk.xml").FirstOrDefault()
                                        ?.Element("kiosks").Elements("kiosk").Where(k => (k.Attribute("pctype").Value == "DDMD" || k.Attribute("pctype").Value == "DMD")).ToList();

            _dmdDevices = new Dictionary<string, string>();

            if (displays != null)
            {
                foreach (XElement display in displays)
                {
                    //Add reference into _dmdDevices so we don't have to deal with the tmProfile XML again
                    if (!_dmdDevices.ContainsKey(display.Attribute("pcid").Value))
                    {
                        _dmdDevices.Add(new KeyValuePair<string, string>(display.Attribute("pcid").Value, display.Attribute("pctype").Value));
                    }
                }
            }
        }

        private void LoadKiosks()
        {
            ddlPCId.Items.Add(string.Empty); //Add an empty by default to allow for unassigning display

            Common.API.Locations loc = Common.API.Locations.GetLocation(Session["LocationId"].ToString());
            Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, CurrentLocation);
            if (config != null)
            {
                XDocument tmProfile = config.GetXDocument();

                if (tmProfile.Root != null)
                {
                    // the list of devices that have been configured are in the FILE element for kiosks.xml
                    // <PROFILE><FILE name="kiosk.xml"><kiosks><kiosk><location /></kiosk></kiosks></FILE></PROFILE>
                    List<XElement> displays = tmProfile.Root.Elements("FILE").Where(f => f.Attribute("name").Value == "kiosk.xml").FirstOrDefault()
                                                .Element("kiosks")
                                                .Elements("kiosk").Where(k => (k.Attribute("pctype").Value == "DDMD" || k.Attribute("pctype").Value == "DMD")).ToList();

                    foreach (XElement display in displays)
                    {
                        if (ddlPCId.Items.FindByValue(display.Attribute("pcid").Value) == null)
                        {
                            ddlPCId.Items.Add(new ListItem(display.Attribute("pcid").Value, display.Attribute("pcid").Value));
                        }
                    }
                }
            }
        }

        private void PopulateSectionNode()
        {
            DmdSplashSettings dmdSplashSettings = new DmdSplashSettings(Request["splash"]);
            XmlNode node;
            if (Session["sectionId"] == null)
            {
                node = null;
            }
            else
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session[dmdSplashSettings.workingXmlFileName].ToString());
                XmlElement root = doc.DocumentElement;
                node = root.SelectSingleNode("/DISPLAYS/DISPLAY[" + Session["ddmdIndex"] + "]/SECTION[@id='" + Session["sectionId"].ToString() + "']");
            }
            Session["SectionNode"] = node;
        }

        private void PopulateNode()
        {
            XmlNode node;
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            if (Session["ddmdIndex"] == null)
            {
                node = null;
            }
            else
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session[settings.workingXmlFileName].ToString());

                XmlElement root = doc.DocumentElement;
                node = root.SelectSingleNode("/DISPLAYS/DISPLAY[" + Session["ddmdIndex"].ToString() + "]");

                if (node.Attributes.GetNamedItem(settings.pcOrSplashId) == null)
                {
                    node.Attributes.Append(doc.CreateAttribute(settings.pcOrSplashId));
                }
            }
            Session["DDMDNode"] = node;
        }

        protected void grdLayouts_OnRowDrop(object sender, GridDragDropEventArgs e)
        {
            try
            {
                DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
                GridDataItem dest = e.DestDataItem;
                if (dest == null)
                {
                    grdLayouts.MasterTableView.Rebind();
                    return;
                }
                GridDataItem dragged = e.DraggedItems[0];
                string destinationId = "0";
                if (dest.GetDataKeyValue("Index") != null)
                {
                    destinationId = dest.GetDataKeyValue("Index").ToString();
                }
                string draggedId = dragged.GetDataKeyValue("Index").ToString();

                bool moveAbove = (e.DropPosition == GridItemDropPosition.Above);


                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session[settings.workingXmlFileName].ToString());
                XmlElement root = doc.DocumentElement;
                XmlElement destinationXml = (XmlElement)root.SelectSingleNode("/DISPLAYS/DISPLAY[" + destinationId + "]");
                XmlElement draggedXml = (XmlElement)root.SelectSingleNode("/DISPLAYS/DISPLAY[" + draggedId + "]");

                if (moveAbove)
                {
                    destinationXml.ParentNode.InsertBefore(draggedXml, destinationXml);
                }
                else
                {
                    destinationXml.ParentNode.InsertAfter(draggedXml, destinationXml);
                }

                //reset thhe pcid of the dragged row
                draggedXml.SetAttribute(settings.pcOrSplashId, destinationXml.GetAttribute(settings.pcOrSplashId));

                //save away the changes to session
                SaveWorkingXMLToLoadedDDMDXml();

                grdLayouts.MasterTableView.Rebind();
            }

            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void grdSections_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            grdSections.DataSource = NEXTEP.Gateway.Common.API.Collections.DDMDXml.GetSections(Session[settings.workingXmlFileName].ToString(), Session["ddmdIndex"].ToString());
        }

        protected void grdSections_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case "EditSection":
                        Session["sectionId"] = e.CommandArgument.ToString();
                        PopulateSectionNode();

                        LoadSection();
                        break;
                }

                UpdateSectionPageInfo();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void grdSections_DataBound(object sender, EventArgs e)
        {
        }

        protected void grdSections_PreRender(object sender, EventArgs e)
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            try
            {
                //Gather all dmdDevices and their types to accommodate DDMD/DMD settings
                LoadDevices();

                XmlElement ddmd = (XmlElement)Session["DDMDNode"];
                bool customerDisplay = false;
                if (ddmd != null)
                {
                    customerDisplay = IsCustomerDisplay(ddmd.GetAttribute("layout"));
                }

                string data = (string)Session["LoadedMenuBoardsXml"];
                XmlDocument mbDoc = new XmlDocument();
                mbDoc.LoadXml(data);

                for (int i = 0; i < grdSections.MasterTableView.Items.Count; i++)
                {
                    GridDataItem item = grdSections.MasterTableView.Items[i];

                    //customer display is only available for layouts that defined as customer display layouts
                    DropDownList ddlSection = (DropDownList)item.FindControl("ddlSectionType");
                    if (loadTypes)
                    {


                        if (settings.isSplash)
                        {
                            //only show playlist for splash
                            ddlSection.Items.Clear();
                            ddlSection.Items.Add(new ListItem("PlayList", "PlayList"));
                        }
                        else
                        {
                            //original binding from aspx
                            ddlSection.Items.Clear();
                            ddlSection.Items.Add(new ListItem("", ""));
                            ddlSection.Items.Add(new ListItem("MENU", "MENUBOARD"));
                            ddlSection.Items.Add(new ListItem("OSM", "OSM"));
                            ddlSection.Items.Add(new ListItem("PLAYLIST", "PLAYLIST"));
                            ddlSection.Items.Add(new ListItem("RSS FEED", "RSS"));
                        }
                        if (!settings.isSplash && customerDisplay && ddlSection.Items.FindByValue("CUSTOMERPAYMENT") == null)
                        {
                            //existing override for customer displays, not used for splash 
                            ddlSection.Items.Add(new ListItem("CUSTOMER PAYMENT", "CUSTOMERPAYMENT"));
                            ddlSection.Items.Add(new ListItem("CUSTOMER RECEIPT", "CUSTOMERRECEIPT"));
                            ddlSection.Items.Add(new ListItem("CUSTOMER PROMPT", "CUSTOMERPROMPT"));
                            ddlSection.Items.Add(new ListItem("CUSTOMER CODE", "CUSTOMERCODE"));
                            ddlSection.Items.Add(new ListItem("CLOSED", "POSCLOSED"));
                        }

                        //We will not be supporting RSS Feeds on the UX DMD boards
                        if (CurrentMenuValues.ShowDMDFeatures() == "BOTH" || CurrentMenuValues.ShowDMDFeatures() == "SWF")
                        {
                            ddlSection.Items.Remove(ddlSection.Items.FindByValue("RSS"));
                        }
                    }

                    Label lblText = (Label)item.FindControl("lblText");
                    lblText.Text = string.Empty;

                    string sectionId = item.GetDataKeyValue("id").ToString();

                    XmlElement section = GetSectionById(sectionId);
                    if (section == null)
                    {
                        ddlSection.SelectedIndex = 0;
                    }
                    else
                    {
                        if (ddlSection.SelectedValue == "")
                        {
                            ddlSection.SelectedValue = section.GetAttribute("type");
                        }
                        else
                        {
                            section.SetAttribute("type", ddlSection.SelectedValue);
                        }
                    }

                    SaveXMLToSession(section.OwnerDocument.OuterXml);
                    Session["SectionNode"] = section;

                    string sectionType = ddlSection.SelectedValue;

                    System.Text.StringBuilder textString = new System.Text.StringBuilder();
                    //set section type text based on the type of section
                    switch (sectionType.ToUpper())
                    {
                        case SECTIONTYPE_PLAYLIST:
                            //show the first 3 ads...
                            XmlNodeList adList = section.SelectNodes("./PLAYLIST/AD");
                            for (int j = 0; j < adList.Count && j < 3; j++)
                            {
                                if (j > 0)
                                {
                                    textString.Append(", ");
                                }
                                textString.Append((adList[j] as XmlElement).GetAttribute("filename"));
                            }
                            break;
                        case SECTIONTYPE_OSM:
                            AppendAssetText(textString, section, "OSM", "filename");
                            break;
                        case SECTIONTYPE_MENUBOARD:
                            XmlElement menuboardXml = (XmlElement)section.SelectSingleNode("./MENUBOARD");

                            if (menuboardXml != null)
                            {
                                XmlElement actualMB = (XmlElement)mbDoc.DocumentElement.SelectSingleNode("./MENUBOARD[@id='" + menuboardXml.GetAttribute("startmenu") + "']");
                                textString.Append(menuboardXml.GetAttribute("startmenu") + " - " + actualMB.GetAttribute("title"));
                            }
                            break;
                        case SECTIONTYPE_CUSTOMERPAYMENT:
                            AppendAssetText(textString, section, "CUSTOMERPAYMENT", "paymentasset");
                            break;
                        case SECTIONTYPE_CUSTOMERRECEIPT:
                            AppendAssetText(textString, section, "CUSTOMERRECEIPT", "receiptasset");
                            break;
                        case SECTIONTYPE_CUSTOMERPROMPT:
                            AppendAssetText(textString, section, "CUSTOMERPROMPT", "promptasset");
                            break;
                        case SECTIONTYPE_CUSTOMERCODE:
                            AppendAssetText(textString, section, "CUSTOMERCODE", "codeasset");
                            break;
                        case SECTIONTYPE_POSCLOSED:
                            AppendAssetText(textString, section, "POSOFFLINE", "asset");
                            break;
                        case SECTIONTYPE_RSS:
                            AppendAssetText(textString, section, "RSS", "name");
                            break;
                    }

                    if (textString.Length > 40)
                    {
                        textString.Remove(40, textString.Length - 40);
                        textString.Append("...");
                    }

                    lblText.Text = textString.ToString();

                    ddlSection.Attributes.Add("OnChange", "if(!Confirmation(this.id, this.value, '" + sectionType + "')) return false;");

                    //enable edit items if template is populated
                    LinkButton editLink = (LinkButton)item.FindControl("lnkSectionEdit");

                }
                loadTypes = true;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }


        private void AppendAssetText(System.Text.StringBuilder textString, XmlElement parentEle, string elementName, string attributeName)
        {
            XmlElement xml = (XmlElement)parentEle.SelectSingleNode("./" + elementName);
            if (xml != null)
            {
                textString.Append(xml.GetAttribute(attributeName));
            }
        }

        protected void grdSections_OnRowDrop(object sender, GridDragDropEventArgs e)
        {
            try
            {
                DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);

                GridDataItem dest = e.DestDataItem;
                if (dest == null)
                {
                    grdSections.Rebind();
                    return;
                }
                GridDataItem dragged = e.DraggedItems[0];

                string sectionId = (string)Session["ddmdIndex"];

                string destinationId = dest.GetDataKeyValue("id").ToString();
                string draggedId = dragged.GetDataKeyValue("id").ToString();

                bool moveAbove = (e.DropPosition == GridItemDropPosition.Above);

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session[settings.workingXmlFileName].ToString());
                XmlElement root = doc.DocumentElement;

                XmlNode layout = root.SelectSingleNode("/DISPLAYS/DISPLAY[" + sectionId + "]");
                XmlElement destinationXml = (XmlElement)layout.SelectSingleNode("./SECTION[@id='" + destinationId + "']");
                XmlElement draggedXml = (XmlElement)layout.SelectSingleNode("./SECTION[@id='" + draggedId + "']");

                if (moveAbove)
                {
                    destinationXml.ParentNode.InsertBefore(draggedXml, destinationXml);
                }
                else
                {
                    destinationXml.ParentNode.InsertAfter(draggedXml, destinationXml);
                }

                //reset thhe pcid of the dragged row
                draggedXml.SetAttribute("pcid", destinationXml.GetAttribute("pcid"));

                //save away the changes to session
                SaveXMLToSession(doc.OuterXml);
                Session["DDMDNode"] = layout;

                grdSections.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }


        protected void btnSectionCancel_Click(object sender, EventArgs e)
        {
            HandlePanel(pnlList);
            grdLayouts.MasterTableView.Rebind();
        }

        protected void btnSectionOK_Click(object sender, EventArgs e)
        {
            try
            {
                SaveWorkingXMLToLoadedDDMDXml();

                HandlePanel(pnlList);
                grdLayouts.MasterTableView.Rebind();
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
            }
        }

        private int GetSectionCount(string layoutid)
        {
            string data = (string)Session["LoadedDDMDTemplatesXml"];

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(data);

            return doc.DocumentElement.SelectNodes("/LAYOUTS/LAYOUT[@name='" + layoutid + "']/SECTION").Count;
        }

        private bool IsCustomerDisplay(string layoutid)
        {
            string data = (string)Session["LoadedDDMDTemplatesXml"];

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(data);

            XmlElement layoutXml = (XmlElement)doc.DocumentElement.SelectSingleNode("/LAYOUTS/LAYOUT[@name='" + layoutid + "']");
            if (layoutXml != null)
            {
                return (layoutXml.GetAttribute("customerdisplay").ToUpper() == "TRUE");
            }

            return false;
        }

        private bool SaveLayout()
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            XmlElement layout = (XmlElement)Session["DDMDNode"];

            if (layout != null)
            {
                if (!settings.isSplash && layout.GetAttribute("name") != txtDisplayName.Text)
                {
                    //cehck if the name is already in use
                    XmlElement otherLayout = (XmlElement)layout.OwnerDocument.DocumentElement.SelectSingleNode("/DISPLAYS/DISPLAY[@name='" + txtDisplayName.Text + "']");
                    if (otherLayout != null)
                    {
                        base.AddNotificationError("Name must be unique");
                        return false;
                    }
                }


                if (layout.ParentNode == null)
                {
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(Session[settings.workingXmlFileName].ToString());
                    //add mode, add it to the root
                    layout = (XmlElement)doc.ImportNode(layout, true);
                    doc.DocumentElement.AppendChild(layout);
                }

                var selectedLayout = settings.isSplash ? hdnSelectedLayout.Value : ddlLayoutName.SelectedValue;

                if (layout.GetAttribute("layout") != selectedLayout
                    && selectedLayout.Length > 0
                    && layout.ChildNodes.Count > 0)
                {
                    for (int i = layout.ChildNodes.Count - 1; i >= 0; i--)
                    {
                        layout.RemoveChild(layout.ChildNodes[i]);
                    }
                }

                layout.SetAttribute("name", settings.isSplash ? Guid.NewGuid().ToString() : txtDisplayName.Text);
                layout.SetAttribute("layout", selectedLayout);
                layout.SetAttribute(settings.pcOrSplashId, ddlPCId.SelectedValue);
                layout.SetAttribute("daypart", ddlLayoutDaypart.SelectedValue);

                if (pnlLayoutEditorLanguage.Visible == true)
                {
                    layout.SetAttribute("languageid", ddlLayoutLanguage.SelectedValue);
                }

                int sectionCount = GetSectionCount(selectedLayout);
                int curSectionCount = layout.SelectNodes("SECTION").Count;

                for (int i = curSectionCount; i < sectionCount; i++)
                {
                    XmlElement sec = layout.OwnerDocument.CreateElement("SECTION");
                    sec.SetAttribute("id", (i + 1).ToString());
                    sec.SetAttribute("type", string.Empty);
                    layout.AppendChild(sec);
                }

                Session[settings.workingXmlFileName] = layout.OwnerDocument.OuterXml;
            }
            SaveWorkingXMLToLoadedDDMDXml();
            return true;
        }


        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            try
            {
                HandlePanel(pnlSectionList);
                grdSections.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private string GetSectionType()
        {
            XmlElement section = (XmlElement)Session["SectionNode"];

            if (section == null)
            {
                return string.Empty;
            }
            else
            {
                return section.GetAttribute("type");
            }
        }

        private void SaveSection()
        {

            switch (GetSectionType().ToUpper())
            {
                case SECTIONTYPE_PLAYLIST:
                    SavePlayList();
                    break;
                case SECTIONTYPE_OSM:
                    SaveOSM();
                    break;
                case SECTIONTYPE_MENUBOARD:
                    SaveMenuBoard();
                    break;
                case SECTIONTYPE_CUSTOMERPAYMENT:
                    SaveCustomerPayment();
                    break;
                case SECTIONTYPE_CUSTOMERRECEIPT:
                    SaveCustomerReceipt();
                    break;
                case SECTIONTYPE_CUSTOMERPROMPT:
                    SaveCustomerPrompt();
                    break;
                case SECTIONTYPE_CUSTOMERCODE:
                    SaveCustomerCode();
                    break;
                case SECTIONTYPE_POSCLOSED:
                    SavePOSClosed();
                    break;
                case SECTIONTYPE_RSS:
                    SaveRSS();
                    break;
            }
        }

        private void LoadSection()
        {
            LoadDevices();

            switch (GetSectionType().ToUpper())
            {
                case SECTIONTYPE_PLAYLIST:
                    HandlePanel(pnlAdEditor);
                    txtSearchMedia.Text = string.Empty;
                    LoadAddInfo();
                    break;
                case SECTIONTYPE_OSM:
                    HandlePanel(pnlOSMEditor);
                    LoadOSMInfo();
                    break;
                case SECTIONTYPE_MENUBOARD:
                    HandlePanel(pnlMenuBoardEditor);
                    LoadMenuBoardInfo();
                    break;
                case SECTIONTYPE_CUSTOMERPAYMENT:
                    HandlePanel(pnlCustomerPayment);
                    LoadCustomerPaymentInfo();
                    break;
                case SECTIONTYPE_CUSTOMERRECEIPT:
                    HandlePanel(pnlCustomerReceipt);
                    LoadCustomerReceiptInfo();
                    break;
                case SECTIONTYPE_CUSTOMERPROMPT:
                    HandlePanel(pnlCustomerPrompt);
                    LoadCustomerPromptInfo();
                    break;
                case SECTIONTYPE_CUSTOMERCODE:
                    HandlePanel(pnlCustomerCode);
                    LoadCustomerCodeInfo();
                    break;
                case SECTIONTYPE_POSCLOSED:
                    HandlePanel(pnlPOSClosed);
                    LoadPOSClosedInfo();
                    break;
                case SECTIONTYPE_RSS:
                    HandlePanel(pnlRSS);
                    LoadRSSInfo();
                    break;

            }
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {

            SaveSection();

            grdSections.Rebind();
            HandlePanel(pnlSectionList);
        }

        public void BuildDDMDXml()
        {
            XmlDocument ddmdDoc = new XmlDocument();
            XmlNode displays = ddmdDoc.CreateElement("DISPLAYS");
            ddmdDoc.AppendChild(displays);

            SaveXMLToSession(ddmdDoc.OuterXml);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            if (settings.isSplash)
            {
                Page.Title = "Splash Screens";
                previewSplash = true;
            }
            try
            {

                if (Session["LoadedDDMDXml"] == null)
                {
                    Response.Redirect("~/Web/MenuManagement/Default.aspx");
                }
                else
                {
                    GenerateDmdAndSplashXml(Session["LoadedDDMDXml"].ToString());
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
                    if ((string)Session["LoadedDDMDXml"] == string.Empty)
                    {
                        BuildDDMDXml();
                    }

                    HandlePanel(pnlList);
                    txtDuration.Attributes.Add("onkeypress", "return NumbersOnly(event);");
                    txtDuration.Attributes.Add("onchange", "Validate(this.id);");

                    txtOrderCount.Attributes.Add("onkeypress", "return NumbersOnly(event);");
                    txtOrderCount.Attributes.Add("onchange", "CheckOrderCount(this.id);");

                    LoadKiosks();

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
                    if (settings.isSplash)
                    {
                        reqName.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void GenerateDmdAndSplashXml(string loadedDDmdXml)
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            if (string.IsNullOrWhiteSpace(loadedDDmdXml))
            {
                loadedDDmdXml = "<DISPLAYS />";
            }
            XElement displaysXml = XElement.Parse(loadedDDmdXml);
            IEnumerable<XElement> ddmdDisplays = GetSpecificDisplayType(displaysXml, "DDMD");
            IEnumerable<XElement> splashDisplays = GetSpecificDisplayType(displaysXml, "splash");

            SaveWorkingDisplayListToSession(ddmdDisplays, "DDMD");
            SaveWorkingDisplayListToSession(splashDisplays, "splash");
        }

        private void SaveWorkingDisplayListToSession(IEnumerable<XElement> displayList, string splashOrDmd)
        {
            string sessionVariableName = splashOrDmd == "DDMD" ? "WorkingDDMDXml" : "WorkingSplashXml";
            Session[sessionVariableName] = "";
            XDocument ddmdDoc = new XDocument(new XElement("DISPLAYS"));
            foreach (XElement x in displayList)
            {
                ddmdDoc.Element("DISPLAYS").Add(x);
            }
            Session[sessionVariableName] = ddmdDoc.ToString();
        }

        private IEnumerable<XElement> GetSpecificDisplayType(XElement displaysXml, string displayType)
        {
            string attributeToCheck = displayType == "DDMD" ? "pcid" : "splashid";
            return from display in displaysXml.Descendants("DISPLAY")
                   where (string)display.Attribute(attributeToCheck) != null
                   select display;
        }

        //Save/load expanded states Hash from the session
        //this can also be implemented in the ViewState
        private Hashtable ExpandedStates
        {
            get
            {
                if (this._ordersExpandedState == null)
                {
                    _ordersExpandedState = this.Session["_ordersExpandedState"] as Hashtable;
                    if (_ordersExpandedState == null)
                    {
                        _ordersExpandedState = new Hashtable();
                        this.Session["_ordersExpandedState"] = _ordersExpandedState;
                    }
                }

                return this._ordersExpandedState;
            }
        }

        protected void HandlePanel(Control showPanel)
        {
            pnlSectionList.Visible = false;
            pnlAdEditor.Visible = false;
            pnlOSMEditor.Visible = false;
            pnlMenuBoardEditor.Visible = false;
            pnlList.Visible = false;
            pnlLayoutEditor.Visible = false;
            pnlCustomerPayment.Visible = false;
            pnlCustomerReceipt.Visible = false;
            pnlCustomerPrompt.Visible = false;
            pnlCustomerCode.Visible = false;
            pnlPOSClosed.Visible = false;
            pnlRSS.Visible = false;

            showPanel.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Session["LoadedDDMDXml"] = Session["SavedDDMDXml"];

            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;
            SaveWorkingXMLToLoadedDDMDXml();
            CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true, false);
            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }

        private void SaveWorkingXMLToLoadedDDMDXml()
        {
            //Remove the displays tag
            string workingDDMDXml;
            string workingSplashXml;
            if (Session["WorkingDDMDXml"].ToString() == "<DISPLAYS />")
            {
                workingDDMDXml = "<DISPLAYS>";
            }
            else
            {
                workingDDMDXml = Session["WorkingDDMDXml"].ToString().Remove(Session["WorkingDDMDXml"].ToString().Length - 11);
            }
            if (Session["WorkingSplashXml"].ToString() == "<DISPLAYS />")
            {
                workingSplashXml = "</DISPLAYS>";
            }
            else
            {
                workingSplashXml = Session["WorkingSplashXml"].ToString().Substring(10, Session["WorkingSplashXml"].ToString().Length - 10);
            }
            string combinedXmlString = $"{workingDDMDXml}{workingSplashXml}";

            Session["LoadedDDMDXml"] = combinedXmlString;
        }

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;

            CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true, false);
            Response.Redirect("~/Web/MenuManagement/Publish.aspx");
        }

        protected void grdLayouts_DetailTableDataBind(object source, Telerik.Web.UI.GridDetailTableDataBindEventArgs e)
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            GridDataItem dataItem = (GridDataItem)e.DetailTableView.ParentItem;
            string PCId = dataItem.GetDataKeyValue(settings.pcOrSplashId).ToString();
            e.DetailTableView.DataSource = NEXTEP.Gateway.Common.API.Collections.DDMDXml.GetDDMD(Session[settings.workingXmlFileName].ToString(), PCId, settings.isSplash);
        }

        protected void grdLayouts_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            grdLayouts.MasterTableView.DataKeyNames = new string[] { settings.pcOrSplashId };
            grdLayouts.MasterTableView.GetColumnSafe("ddmdHeader").Visible = !settings.isSplash;
            grdLayouts.MasterTableView.GetColumnSafe("splashHeader").Visible = settings.isSplash;

            DataTable dt = NEXTEP.Gateway.Common.API.Collections.DDMDXml.GetPCIds(Session[settings.workingXmlFileName].ToString(), settings.isSplash);

            dt.Columns.Add(new DataColumn("kiosks"));
            if (settings.isSplash)
            {
                PopulateKiosksUsedBySplashes(dt);
            }

            DataView dv = dt.DefaultView;

            dv.Sort = $"{settings.pcOrSplashId} ASC";
            grdLayouts.DataSource = dv;
        }

        private void PopulateKiosksUsedBySplashes(DataTable splashes)
        {
            Common.API.Configuration config = new Common.API.Configuration(ConfigurationFileType.TMProfile, CurrentLocation);
            const string splashIdColumnName = "splashid";

            if (splashes.Columns.Contains(splashIdColumnName))
            {
                foreach (DataRow splash in splashes.Rows)
                {
                    var kiosksAssignedToSplash = SplashMenu.GetKiosksAssignedToSplash(config, splash[splashIdColumnName]?.ToString());
                    splash["kiosks"] = SplashMenu.GetAssignedKioskDescription(kiosksAssignedToSplash);
                }
            }
        }

        protected void grdLayouts_PreRender(object sender, EventArgs e)
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            foreach (GridDataItem row in grdLayouts.Items)
            {
                if ((row.ItemType == GridItemType.AlternatingItem || row.ItemType == GridItemType.Item)
                    && row.ChildItem != null)
                {
                    foreach (GridTableView innerView in row.ChildItem.NestedTableViews)
                    {
                        innerView.GetColumnSafe("LayoutContent").Visible = !settings.isSplash;

                        foreach (GridDataItem innerRow in innerView.Items)
                        {
                            // Set enabled button.
                            ImageButton lnkEnable = (ImageButton)innerRow["EnableCol"].FindControl("lnkEnable");

                            if (lnkEnable != null)
                            {
                                if (lnkEnable.AlternateText.ToLower() == "true")
                                {
                                    lnkEnable.ImageUrl = "~/Images/enable.png";
                                    lnkEnable.ToolTip = "On";
                                }
                                else
                                {
                                    lnkEnable.ImageUrl = "~/Images/Disable.png";
                                    lnkEnable.ToolTip = "Off";
                                }
                            }
                        }
                    }
                }
            }
        }

        protected void grdLayouts_OnItemDataBound(object sender, GridItemEventArgs e)
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            if (settings.isSplash && e.Item is GridDataItem && e.Item.OwnerTableView.Name == "Layouts")
            {
                UpdateEditButton((GridDataItem)e.Item);
            }
        }

        protected void grdLayouts_ItemCommand(object sender, GridCommandEventArgs e)
        {
            //save the expanded/selected state in the session
            if (e.CommandName == RadGrid.ExpandCollapseCommandName)
            {
                //Is the item about to be expanded or collapsed
                if (!e.Item.Expanded)
                {
                    //Save its unique index among all the items in the hierarchy
                    this.ExpandedStates[e.Item.Cells[2].Text] = true;
                }
                else //collapsed
                {
                    this.ExpandedStates.Remove(e.Item.Cells[2].Text);
                }
            }

            switch (e.CommandName)
            {
                case "Enable":
                    Session["ddmdIndex"] = e.CommandArgument.ToString();
                    UpdateEnabled(e.Item);
                    break;
                case "EditLayout":
                    Session["ddmdIndex"] = e.CommandArgument.ToString();
                    HandlePanel(pnlLayoutEditor);
                    PopulateNode();
                    UpdateLayoutInfo();
                    UpdateLayoutPageInfo();
                    break;
                case "EditSections":
                    Session["ddmdIndex"] = e.CommandArgument.ToString();
                    HandlePanel(pnlSectionList);
                    PopulateNode();
                    UpdateLayoutPageInfo();
                    grdSections.Rebind();
                    break;
                case "EditPlaylist":
                    DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
                    EditPlaylistFromLayouts(e.CommandArgument.ToString(), settings);
                    break;
                case "RemoveLayout":
                    Session["ddmdIndex"] = e.CommandArgument.ToString();
                    this.ExpandedStates.Remove(e.Item.Cells[2].Text);
                    DeleteLayout();
                    break;
                case "PreviewDDMD":
                    string id = e.CommandArgument.ToString();
                    LoadDevices();
                    string deviceType = (_dmdDevices.ContainsKey(id)) ? _dmdDevices[id] : "unassigned";

                    if (id == "Unassigned")
                    {
                        id = string.Empty;
                    }

                    if (!previewSplash)
                    {
                        Preview.Utility.CurrentPreviewTypes pre = Preview.Utility.CurrentPreviewTypes.DDMD;

                        if (deviceType == "DMD")
                        {
                            pre = Preview.Utility.CurrentPreviewTypes.DDMDUX;
                        }

                        Preview.Utility.SetCurrentPreviewSettings(CurrentLocation.CompanyIdentifier, CurrentLocation.Theme.ThemeName, CurrentLocation.LocationIdentifier, pre, id);
                    }
                    else
                    {
                        Preview.Utility.SetCurrentPreviewSettings(CurrentLocation.CompanyIdentifier, CurrentLocation.Theme.ThemeName, CurrentLocation.LocationIdentifier, Preview.Utility.CurrentPreviewTypes.KioskUX, null);
                    }
                    ClientScript.RegisterStartupScript(this.GetType(), "ShowPreview", "PreviewMenu();", true);
                    break;
            }
        }

        private void EditPlaylistFromLayouts(string ddmdIndex, DmdSplashSettings settings)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(Session[settings.workingXmlFileName].ToString());

            XmlElement root = doc.DocumentElement;

            //we populate these session values in grdSections_PreRender. However,
            //when this method is being called, we are not showing grdSections so we
            //have to manually handle.
            XmlNode node = root.SelectSingleNode("/DISPLAYS/DISPLAY[" + ddmdIndex + "]");
            SaveXMLToSession(node.ParentNode.OuterXml);
            Session["sectionId"] = node.FirstChild?.Attributes["id"]?.Value;
            Session["ddmdIndex"] = ddmdIndex;
            PopulateSectionNode();
            PopulateNode();
            UpdateLayoutPageInfo();

            XmlElement sectionElement = (XmlElement)Session["SectionNode"];
            //The first time a section is added, the type is not defined. However, in this scenario
            //the client is using Edit Playlist so we will populate.
            if (sectionElement.HasAttribute("type") && sectionElement.GetAttribute("type") == string.Empty)
            {
                sectionElement.SetAttribute("type", SECTIONTYPE_PLAYLIST);
                Session["SectionNode"] = sectionElement;
            }

            LoadSection();
            UpdateSectionPageInfo();
        }

        private void UpdateEditButton(GridDataItem item)
        {
            var displayName = item["LayoutContent"].Text;
            var hasOnlyOneSectionPlaylist = SplashMenu.ShouldAllowEditPlaylist(Session["WorkingSplashXml"].ToString(), displayName);
            if (hasOnlyOneSectionPlaylist)
            {
                var button = (LinkButton)item.FindControl("lnkLayoutSectionEdit");
                button.Text = "Edit Playlist";
                button.CommandName = "EditPlaylist";
            }
        }

        private void UpdateEnabled(GridItem item)
        {
            bool isCurrentlyEnabled = false;
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            // Set enabled button.
            ImageButton lnkEnable = (ImageButton)item.FindControl("lnkEnable");

            if (lnkEnable != null)
            {
                bool.TryParse(lnkEnable.AlternateText.ToLower(), out isCurrentlyEnabled);

                XmlNode node;
                if (Session["ddmdIndex"] == null)
                {
                    node = null;
                }
                else
                {
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(Session[settings.workingXmlFileName].ToString());
                    XmlElement root = doc.DocumentElement;
                    node = root.SelectSingleNode("/DISPLAYS/DISPLAY[" + Session["ddmdIndex"].ToString() + "]");

                    if (node != null)
                    {
                        if (node.Attributes["enabled"] == null)
                        {
                            XmlAttribute xAttribute = doc.CreateAttribute("enabled");

                            xAttribute.Value = "true";

                            node.Attributes.SetNamedItem(xAttribute);
                        }

                        if (isCurrentlyEnabled)
                        {
                            node.Attributes["enabled"].Value = "false";
                        }
                        else
                        {
                            node.Attributes["enabled"].Value = "true";
                        }
                    }

                    Session[settings.workingXmlFileName] = root.OuterXml;
                    SaveWorkingXMLToLoadedDDMDXml();
                }

                Session["DDMDNode"] = null;
                Session["ddmdIndex"] = null;

                grdLayouts.MasterTableView.Rebind();
            }
        }

        private void DeleteLayout()
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            XmlNode node;
            if (Session["ddmdIndex"] == null)
            {
                node = null;
            }
            else
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session[settings.workingXmlFileName].ToString());
                XmlElement root = doc.DocumentElement;
                node = root.SelectSingleNode("/DISPLAYS/DISPLAY[" + Session["ddmdIndex"].ToString() + "]");
                root.RemoveChild(node);
                Session[settings.workingXmlFileName] = root.OuterXml;
                SaveWorkingXMLToLoadedDDMDXml();
            }

            Session["DDMDNode"] = null;
            Session["ddmdIndex"] = null;
            grdLayouts.MasterTableView.Rebind();
        }

        protected void btnAddLayout_Click(object sender, EventArgs e)
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            try
            {
                string data = (string)Session["LoadedDDMDTemplatesXml"];

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session[settings.workingXmlFileName].ToString());
                XmlElement root = doc.DocumentElement;

                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(data);
                XmlNodeList layoutsList = xDoc.DocumentElement.SelectNodes("/LAYOUTS/LAYOUT");

                ddlLayoutName.Items.Clear();
                hdnSelectedLayout.Value = string.Empty;

                if (!settings.isSplash)
                {
                    foreach (XmlNode n in layoutsList)
                    {
                        if (n.Attributes["splash"] == null)
                        {
                            ddlLayoutName.Items.Add(new ListItem(n.Attributes["name"].Value, n.Attributes["name"].Value));
                        }
                    }
                }

                int displayCount = root.SelectNodes("/DISPLAYS/DISPLAY").Count + 1;

                XmlElement display = root.OwnerDocument.CreateElement("DISPLAY");
                display.SetAttribute("name", "Display " + displayCount.ToString());
                display.SetAttribute("layout", string.Empty);

                //node is not parented yet... will be on save
                Session["DDMDNode"] = display;

                Session["ddmdIndex"] = null;

                HandlePanel(pnlLayoutEditor);
                UpdateLayoutInfo();
                UpdateLayoutPageInfo();

            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void grdLayouts_DataBound(object sender, EventArgs e)
        {
            //Expand all items using our custom storage
            string[] indexes = new string[this.ExpandedStates.Keys.Count];
            this.ExpandedStates.Keys.CopyTo(indexes, 0);

            ArrayList arr = new ArrayList(indexes);
            //Sort so we can guarantee that a parent item is expanded before any of 
            //its children
            arr.Sort();

            foreach (string key in arr)
            {
                bool value = (bool)this.ExpandedStates[key];
                if (value)
                {
                    foreach (GridDataItem item in grdLayouts.MasterTableView.Items)
                    {
                        if (item.Cells[2].Text == key)
                        {
                            item.Expanded = true;
                        }
                    }
                }
            }
        }

        private void UpdateLayoutInfo()
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            try
            {
                string systemData = "";
                string defaultLanguage = "";

                XmlDocument systemDoc = new XmlDocument();

                SortedList activeLanguages = new SortedList();

                ddlPCId.SelectedIndex = 0;

                string data = (string)Session["LoadedDDMDTemplatesXml"];
                systemData = Session["LoadedSystemXml"] as string;

                pnlLayoutEditorLanguage.Visible = false;

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session[settings.workingXmlFileName].ToString());
                systemDoc.LoadXml(systemData);

                XmlElement root = doc.DocumentElement;

                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(data);

                XmlNodeList languagesList = systemDoc.DocumentElement.SelectNodes("./LANGUAGE");

                ddlLayoutName.Items.Clear();

                //splash layouts will be added after ddlPCId is selected by the user.
                if (!settings.isSplash)
                {
                    XmlNodeList layoutsList = xDoc.DocumentElement.SelectNodes("/LAYOUTS/LAYOUT");
                    foreach (XmlNode n in layoutsList)
                    {
                        if (n.Attributes["splash"] == null)
                        {
                            ddlLayoutName.Items.Add(new ListItem(n.Attributes["name"].Value, n.Attributes["name"].Value));
                        }
                    }
                }

                XmlElement layout = (XmlElement)Session["DDMDNode"];
                if (layout != null)
                {
                    if (!settings.isSplash)
                    {
                        txtDisplayName.Text = layout.Attributes["name"].Value;
                    }

                    DataTable dt;
                    if (settings.isSplash)
                    {
                        ddlPCId.Items.Clear();
                        ddlPCId.Items.Add(new ListItem("", ""));

                        Common.API.Configuration config = new Common.API.Configuration(ConfigurationFileType.TMProfile, CurrentLocation);
                        dt = SplashMenu.GetSplashesThatHaveKioskAssigned(config);
                    }
                    else
                    {
                        dt = NEXTEP.Gateway.Common.API.Collections.DDMDXml.GetPCIds(Session[settings.workingXmlFileName].ToString(), settings.isSplash);
                    }
                    foreach (DataRow dr in dt?.Rows)
                    {
                        string pcid = dr[settings.pcOrSplashId].ToString();
                        ListItem item = new ListItem(pcid, pcid);
                        if (ddlPCId.Items.FindByValue(pcid) == null)
                        {
                            ddlPCId.Items.Add(item);
                        }
                    }

                    if (layout.HasAttribute(settings.pcOrSplashId) && layout.GetAttribute(settings.pcOrSplashId) != string.Empty && ddlPCId.Items.FindByValue(layout.GetAttribute(settings.pcOrSplashId)) != null)
                    {
                        ddlPCId.SelectedValue = layout.GetAttribute(settings.pcOrSplashId);

                        if (settings.isSplash)
                        {
                            var resolution = SplashMenu.GetResolutionOfSplash(ddlPCId.SelectedValue, systemData);
                            var layoutsUsingResolution = SplashMenu.GetLayoutsUsingResolution(resolution, data);
                            layoutsUsingResolution.ForEach(layoutName =>
                            {
                                ddlLayoutName.Items.Add(new ListItem(layoutName, layoutName));
                            });
                        }
                    }

                    if (ddlLayoutName.Items.Count <= 0)
                    {
                        ddlLayoutName.Items.Add(new ListItem(layout.GetAttribute("layout"), layout.GetAttribute("layout")));
                    }

                    if (ddlLayoutName.Items.FindByValue(layout.GetAttribute("layout")) != null)
                    {
                        var selectedLayoutName = layout.GetAttribute("layout");
                        ddlLayoutName.SelectedValue = selectedLayoutName;
                        hdnSelectedLayout.Value = selectedLayoutName;
                    }
                    else
                    {
                        ddlLayoutName.SelectedIndex = 0;
                        hdnSelectedLayout.Value = string.Empty;
                    }


                    ddlLayoutDaypart.DataBind();
                    ListItem itmDayPart = ddlLayoutDaypart.Items.FindByValue(layout.GetAttribute("daypart"));
                    if (itmDayPart != null)
                    {
                        ddlLayoutDaypart.SelectedValue = itmDayPart.Value;
                    }

                    foreach (XmlNode node in languagesList)
                    {
                        bool isActive = false;
                        string languageName = "";

                        if (node.Attributes != null)
                        {
                            if (node.Attributes["active"] != null)
                            {
                                bool.TryParse(node.Attributes["active"].Value, out isActive);
                            }

                            if (node.Attributes["name"] != null)
                            {
                                languageName = node.Attributes["name"].Value;
                            }

                            if (isActive)
                            {
                                // I feel like this could be done better. Maybe add a default flag to the different languages?
                                if (defaultLanguage.Length == 0)
                                {
                                    defaultLanguage = languageName;
                                }

                                activeLanguages.Add(languageName, languageName);
                            }
                        }
                    }

                    if (activeLanguages.Count > 0)
                    {
                        bool hasLayoutLanguage = true;
                        bool shouldShowLanguages = false;

                        string layoutLanguage = layout.GetAttribute("languageid");

                        if (layoutLanguage.Length != 0)
                        {
                            hasLayoutLanguage = activeLanguages.ContainsValue(layoutLanguage);
                        }

                        if (activeLanguages.Count == 1)
                        {
                            string activeLangauge = activeLanguages.GetByIndex(0) as string;

                            if (String.Compare(activeLangauge, defaultLanguage, true) == 0)
                            {
                                shouldShowLanguages = true;
                            }
                        }

                        if (!shouldShowLanguages || !hasLayoutLanguage)
                        {
                            pnlLayoutEditorLanguage.Visible = true;
                            ddlLayoutLanguage.DataSource = activeLanguages;
                            ddlLayoutLanguage.DataBind();

                            ListItem selectedLangauge = ddlLayoutLanguage.Items.FindByValue(layoutLanguage);

                            if (selectedLangauge != null)
                            {
                                ddlLayoutLanguage.SelectedValue = selectedLangauge.Value;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void ddlSectionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadTypes = false;
        }

        private string GetSectionTypeById(string id)
        {
            XmlNode ddmd = (XmlNode)Session["DDMDNode"];
            XmlNode section = ddmd.SelectSingleNode("SECTION[@id='" + id + "']");

            if (section == null)
            {
                return SECTIONTYPE_PLAYLIST;
            }
            else
            {
                return section.Attributes["type"].Value;
            }
        }

        private XmlElement GetSectionById(string id)
        {
            XmlElement ddmd = (XmlElement)Session["DDMDNode"];
            XmlElement section = (XmlElement)ddmd.SelectSingleNode("SECTION[@id='" + id + "']");

            return section;
        }

        private XmlNode GetAdByName(string name)
        {
            XmlNode ddmd = (XmlNode)Session["DDMDNode"];
            XmlNode section = ddmd.SelectSingleNode("SECTION/PLAYLIST/AD[@filename='" + name + "']");

            return section;
        }

        private void LoadCustomerPaymentInfo()
        {
            if (CurrentMenuValues.ShowDMDFeatures() == "HTML")
            {
                LoadCustomerInfo("CUSTOMERPAYMENT", "paymentasset", "CustomerPayment.html", ddlCustomerPaymentAsset);
            }
            else if (CurrentMenuValues.ShowDMDFeatures() == "SWF")
            {
                LoadCustomerInfo("CUSTOMERPAYMENT", "paymentasset", "CustomerPayment.swf", ddlCustomerPaymentAsset);
            }
            else if (CurrentMenuValues.ShowDMDFeatures() == "BOTH")
            {
                LoadCustomerInfo("CUSTOMERPAYMENT", "paymentasset", "CustomerPayment.html", ddlCustomerPaymentAsset);
                LoadCustomerInfo("CUSTOMERPAYMENT", "paymentasset", "CustomerPayment.swf", ddlCustomerPaymentAsset);
            }
        }


        private void LoadCustomerReceiptInfo()
        {
            if (CurrentMenuValues.ShowDMDFeatures() == "HTML")
            {
                LoadCustomerInfo("CUSTOMERRECEIPT", "receiptasset", "CustomerReceipt.html", ddlCustomerReceiptAsset);
            }
            else if (CurrentMenuValues.ShowDMDFeatures() == "SWF")
            {
                LoadCustomerInfo("CUSTOMERRECEIPT", "receiptasset", "CustomerReceipt.swf", ddlCustomerReceiptAsset);
            }
            else if (CurrentMenuValues.ShowDMDFeatures() == "BOTH")
            {
                LoadCustomerInfo("CUSTOMERRECEIPT", "receiptasset", "CustomerReceipt.html", ddlCustomerReceiptAsset);
                LoadCustomerInfo("CUSTOMERRECEIPT", "receiptasset", "CustomerReceipt.swf", ddlCustomerReceiptAsset);

            }
        }

        private void LoadCustomerPromptInfo()
        {
            if (CurrentMenuValues.ShowDMDFeatures() == "HTML")
            {
                LoadCustomerInfo("CUSTOMERPROMPT", "promptasset", "CustomerPrompt.html", ddlCustomerPromptAsset);
            }
            else if (CurrentMenuValues.ShowDMDFeatures() == "SWF")
            {
                LoadCustomerInfo("CUSTOMERPROMPT", "promptasset", "CustomerPrompt.swf", ddlCustomerPromptAsset);
            }
            else if (CurrentMenuValues.ShowDMDFeatures() == "BOTH")
            {
                LoadCustomerInfo("CUSTOMERPROMPT", "promptasset", "CustomerPrompt.html", ddlCustomerPromptAsset);
                LoadCustomerInfo("CUSTOMERPROMPT", "promptasset", "CustomerPrompt.swf", ddlCustomerPromptAsset);
            }
        }

        private void LoadCustomerCodeInfo()
        {
            if (CurrentMenuValues.ShowDMDFeatures() == "HTML")
            {
                LoadCustomerInfo("CUSTOMERCODE", "codeasset", "CustomerCode.html", ddlCustomerCodeAsset);
            }
            else if (CurrentMenuValues.ShowDMDFeatures() == "SWF")
            {
                LoadCustomerInfo("CUSTOMERCODE", "codeasset", "CustomerCode.swf", ddlCustomerCodeAsset);
            }
            else if (CurrentMenuValues.ShowDMDFeatures() == "BOTH")
            {
                LoadCustomerInfo("CUSTOMERCODE", "codeasset", "CustomerCode.html", ddlCustomerCodeAsset);
                LoadCustomerInfo("CUSTOMERCODE", "codeasset", "CustomerCode.swf", ddlCustomerCodeAsset);
            }
        }

        private void LoadPOSClosedInfo()
        {
            if (CurrentMenuValues.ShowDMDFeatures() == "HTML")
            {
                LoadCustomerInfo("POSOFFLINE", "asset", "Closed.html", ddlPOSClosedAsset);
            }
            else if (CurrentMenuValues.ShowDMDFeatures() == "SWF")
            {
                LoadCustomerInfo("POSOFFLINE", "asset", "Closed.swf", ddlPOSClosedAsset);
            }
            else if (CurrentMenuValues.ShowDMDFeatures() == "BOTH")
            {
                LoadCustomerInfo("POSOFFLINE", "asset", "Closed.html", ddlPOSClosedAsset);
                LoadCustomerInfo("POSOFFLINE", "asset", "Closed.swf", ddlPOSClosedAsset);
            }
        }

        private void LoadCustomerInfo(string elementName, string attributeName, string assetName, DropDownList dropdown)
        {
            XmlElement sectionElement = (XmlElement)Session["SectionNode"];

            if (sectionElement != null)
            {
                XmlElement cusElement = (XmlElement)sectionElement.SelectSingleNode(elementName);
                // If the node is not there then create it for the first time.
                if (cusElement == null)
                {
                    cusElement = sectionElement.OwnerDocument.CreateElement(elementName);
                    cusElement.SetAttribute(attributeName, assetName); //set default asset

                    sectionElement.AppendChild(cusElement);

                    SaveXMLToSession(sectionElement.OwnerDocument.OuterXml);
                    Session["SectionNode"] = sectionElement;
                }

                DataView dv = Common.API.MediaManagement.GetMedia(CompanyId, CurrentMenuValues.ThemeName, "DDMD");

                bool foundDefault = false;
                foreach (DataRow dr in dv.Table.Rows)
                {
                    ListItem li = dropdown.Items.FindByText(dr["FileName"].ToString());

                    if (li == null)
                    {
                        if (CurrentMenuValues.ShowDMDFeatures() == "HTML")
                        {
                            if (dr["FileName"].ToString().ToUpper() != "EMPTY.HTML" && dr["FileName"].ToString().ToUpper().Contains(".HTML"))
                            {
                                dropdown.Items.Add(dr["FileName"].ToString());
                                if (dr["FileName"].ToString().ToLower() == assetName.ToLower())
                                {
                                    foundDefault = true;
                                }
                            }
                        }
                        else if (CurrentMenuValues.ShowDMDFeatures() == "SWF")
                        {
                            if (dr["FileName"].ToString().ToUpper() != "EMPTY.SWF" && dr["FileName"].ToString().ToUpper().Contains(".SWF"))
                            {
                                dropdown.Items.Add(dr["FileName"].ToString());
                                if (dr["FileName"].ToString().ToLower() == assetName.ToLower())
                                {
                                    foundDefault = true;
                                }
                            }
                        }
                        else if (CurrentMenuValues.ShowDMDFeatures() == "BOTH")
                        {
                            if (dr["FileName"].ToString().ToUpper() != "EMPTY.SWF" && dr["FileName"].ToString().ToUpper().Contains(".SWF"))
                            {
                                dropdown.Items.Add(dr["FileName"].ToString());
                                if (dr["FileName"].ToString().ToLower() == assetName.ToLower())
                                {
                                    foundDefault = true;
                                }
                            }
                            if (dr["FileName"].ToString().ToUpper() != "EMPTY.HTML" && dr["FileName"].ToString().ToUpper().Contains(".HTML"))
                            {
                                dropdown.Items.Add(dr["FileName"].ToString());
                                if (dr["FileName"].ToString().ToLower() == assetName.ToLower())
                                {
                                    foundDefault = true;
                                }
                            }
                        }
                    }
                }

                //add default named asset if it didn't already exist
                if (!foundDefault)
                {
                    dropdown.Items.Add(assetName);
                    dropdown.SelectedIndex = dropdown.Items.Count - 1;
                }

                try
                {
                    if (attributeName.Length > 0)
                    {
                        dropdown.Text = cusElement.GetAttribute(attributeName);
                    }
                }
                catch
                {
                    // The file no longer exists so just ignore it.
                }
            }
        }

        private void LoadOSMInfo()
        {

            XmlElement sectionElement = (XmlElement)Session["SectionNode"];

            string pcid = sectionElement.ParentNode.Attributes["pcid"].Value;

            if (sectionElement != null)
            {
                XmlElement osmElement = (XmlElement)sectionElement.SelectSingleNode("OSM");

                // If the node is not there then create it for the first time.
                if (osmElement == null)
                {
                    osmElement = sectionElement.OwnerDocument.CreateElement("OSM");
                    XmlAttribute fileName = osmElement.OwnerDocument.CreateAttribute("filename");
                    XmlAttribute ordercount = osmElement.OwnerDocument.CreateAttribute("ordercount");

                    osmElement.Attributes.Append(fileName);
                    osmElement.Attributes.Append(ordercount);

                    sectionElement.AppendChild(osmElement);

                    SaveXMLToSession(sectionElement.OwnerDocument.OuterXml);
                    Session["SectionNode"] = sectionElement;
                }

                //Need to refresh the list to accommodate DMD/DDMD settings
                ddlOSMTemplate.Items.Clear();

                if (CurrentLocation.Theme.ProductThemeID > 0)
                {
                    ListItem productHeader = new ListItem("----Product Theme----", "-1");
                    productHeader.Attributes.Add("disabled", "true");
                    ddlOSMTemplate.Items.Add(productHeader);

                    string[] productTemplateFiles = CurrentLocation.Theme.GetProductThemeMediaFiles("Templates");
                    foreach (string file in productTemplateFiles)
                    {
                        ddlOSMTemplate.Items.Add(System.IO.Path.GetFileName(file));
                    }

                    // Also pull in the templates from customer theme in case there are customer specific templates
                    DataView dv = Common.API.MediaManagement.GetMedia(Session["CompanyId"].ToString(), CurrentMenuValues.ThemeName, "Templates");

                    if( dv != null)
                    {

                        ListItem customerHeader = new ListItem("----Customer Theme----", "-1");
                        customerHeader.Attributes.Add("disabled", "true");
                        ddlOSMTemplate.Items.Add(customerHeader);

                        foreach (DataRow dr in dv.Table.Rows)
                        {
                            ListItem li = ddlOSMTemplate.Items.FindByText(dr["FileName"].ToString());

                            if (li == null)
                            {
                                string fileName = dr["FileName"].ToString().ToUpper();
                                string deviceType = (_dmdDevices.ContainsKey(pcid)) ? _dmdDevices[pcid] : "unassigned";

                                if (fileName != "EMPTY.SWF")
                                {
                                    //Only add swift files to use for DDMD devices and only add html files for DMD devices
                                    if ((deviceType == "DMD" && fileName.Contains(".HTML")) ||
                                        (deviceType == "DDMD" && fileName.Contains(".SWF")) ||
                                        (deviceType == "unassigned"))
                                    {
                                        ddlOSMTemplate.Items.Add(dr["FileName"].ToString());
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    DataView dv = Common.API.MediaManagement.GetMedia(Session["CompanyId"].ToString(), CurrentMenuValues.ThemeName, "Templates");
                    foreach (DataRow dr in dv.Table.Rows)
                    {
                        ListItem li = ddlOSMTemplate.Items.FindByText(dr["FileName"].ToString());

                        if (li == null)
                        {
                            string fileName = dr["FileName"].ToString().ToUpper();
                            string deviceType = (_dmdDevices.ContainsKey(pcid)) ? _dmdDevices[pcid] : "unassigned";

                            if (fileName != "EMPTY.SWF")
                            {
                                //Only add swift files to use for DDMD devices and only add html files for DMD devices
                                if ((deviceType == "DMD" && fileName.Contains(".HTML")) ||
                                    (deviceType == "DDMD" && fileName.Contains(".SWF")) ||
                                    (deviceType == "unassigned"))
                                {
                                    ddlOSMTemplate.Items.Add(dr["FileName"].ToString());
                                }
                            }
                        }
                    }
                }

                try
                {
                    ddlOSMTemplate.Text = osmElement.GetAttribute("filename");
                }
                catch
                {
                    //TODO: BFM We will always consume this?  Is this correct?
                    // The file no longer exists so just ignore it.
                }

                txtOrderCount.Text = osmElement.GetAttribute("ordercount");
            }

        }

        protected void lbPlayList_SelectedIndexChanged(object sender, EventArgs e)
        {
            XmlNode ad = null;

            //if the the feed value was visible set the vlaue on the previous ad before hiding it or setting it to the new value
            if (txtFeedValue.Visible && Session["PreviousAd"] != null)
            {
                ad = (XmlNode)Session["PreviousAd"];
                XmlElement data = (XmlElement)ad.SelectSingleNode("DATA");
                if (data == null)
                {
                    data = ad.OwnerDocument.CreateElement("DATA");
                    ad.AppendChild(data);
                }

                data.SetAttribute("value", txtFeedValue.Text);

                SaveXMLToSession(ad.OwnerDocument.OuterXml);
                Session["SectionNode"] = ad.ParentNode.ParentNode;
                Session["DDMDNode"] = ad.ParentNode.ParentNode.ParentNode;
            }

            ad = GetAdByName(lbPlaylist.SelectedValue);
            Session["PreviousAd"] = ad;
            Session["PreviousAdFileName"] = lbPlaylist.SelectedValue;

            txtFeedValue.Text = string.Empty;
            lblFeed.Visible = false;
            txtFeedValue.Visible = false;
            lblFeedExample.Visible = false;

            if (ad != null)
            {
                string fileName = lbPlaylist.SelectedValue + ".xml";

                //check if the selected ad has xml data behind it. load if it does
                NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse update = new NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse();
                NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate.FileTransferStream fts = update.DownloadFile(CurrentLocation.Company.CompanyIdentifier, CurrentLocation.Theme.ThemeName, NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate.FileType.Media, "Banners", fileName);

                if (fts != null)
                {
                    string xmlData = System.Text.ASCIIEncoding.ASCII.GetString(fts.fileData);

                    XmlDocument xDoc = new XmlDocument();
                    xDoc.LoadXml(xmlData);

                    XmlElement root = (XmlElement)xDoc.SelectSingleNode("./DATAFEED");
                    lblFeed.Text = root.GetAttribute("label") + ":";
                    lblFeedExample.Text = root.GetAttribute("sample");

                    XmlElement data = (XmlElement)ad.SelectSingleNode("DATA");
                    if (data != null)
                    {
                        txtFeedValue.Text = data.GetAttribute("value");
                    }

                    lblFeed.Visible = true;
                    txtFeedValue.Visible = true;
                    lblFeedExample.Visible = true;
                }
            }
        }

        private void LoadMenuBoardInfo()
        {

            XmlNode sectionNode = (XmlNode)Session["SectionNode"];

            if (sectionNode != null)
            {
                XmlElement sectionElement = (XmlElement)sectionNode;
                XmlElement menuboardElement = (XmlElement)sectionElement.SelectSingleNode("MENUBOARD");

                // If the node is not there then create it for the first time.
                if (menuboardElement == null)
                {
                    menuboardElement = sectionElement.OwnerDocument.CreateElement("MENUBOARD");
                    XmlAttribute startmenu = menuboardElement.OwnerDocument.CreateAttribute("startmenu");

                    menuboardElement.Attributes.Append(startmenu);

                    sectionElement.AppendChild(menuboardElement);

                    SaveXMLToSession(sectionElement.OwnerDocument.OuterXml);
                    Session["SectionNode"] = sectionElement;
                }


                ddlStartMenu.Items.Clear();

                string data = (string)Session["LoadedMenuBoardsXml"];
                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(data);

                XmlNodeList menuboards = xDoc.DocumentElement.SelectNodes("MENUBOARD");

                foreach (XmlNode n in menuboards)
                {
                    ddlStartMenu.Items.Add(new ListItem(n.Attributes["id"].Value + " " + n.Attributes["title"].Value, n.Attributes["id"].Value));
                }

                try
                {
                    ddlStartMenu.SelectedValue = menuboardElement.GetAttribute("startmenu");
                }
                catch
                {
                    //TODO: BFM this will always be consumed?  Is this correct?
                    // No match found
                }
            }

        }

        private void LoadAddInfo()
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            XmlElement sectionElement = (XmlElement)Session["SectionNode"];

            ddlPlaylistBackground.Items.Clear();
            AvailableMedia.Items.Clear();
            lbPlaylist.Items.Clear();

            string pcid = sectionElement.ParentNode.Attributes[settings.pcOrSplashId].Value;

            DataView dv = Common.API.MediaManagement.GetMedia(Session["CompanyId"].ToString(), CurrentMenuValues.ThemeName, "Banners");

            foreach (DataRow dr in dv.Table.Rows)
            {
                ListItem li = lbPlaylist.Items.FindByText(dr["FileName"].ToString());

                if (li == null)
                {
                    string fileName = dr["FileName"].ToString().ToUpper();

                    string deviceType = (_dmdDevices.ContainsKey(pcid)) ? _dmdDevices[pcid] : "unassigned";

                    if (CanDisplayOnDevicePlaylist(fileName, deviceType, settings.isSplash))
                    {
                        AvailableMedia.Items.Add(dr["FileName"].ToString());
                    }
                }
            }

            dv = Common.API.MediaManagement.GetMedia(Session["CompanyId"].ToString(), CurrentMenuValues.ThemeName, "Other");

            foreach (DataRow dr in dv.Table.Rows)
            {
                ListItem li = lbPlaylist.Items.FindByText(dr["FileName"].ToString());

                if (li == null)
                {
                    bool isFileValid = true;
                    string fileNameUpper = dr["FileName"].ToString().ToUpper();
                    string deviceType = (_dmdDevices.ContainsKey(pcid)) ? _dmdDevices[pcid] : "unassigned";

                    if ((fileNameUpper == "EMPTY.SWF") ||
                        (fileNameUpper.Contains(".XML") == true) ||
                        (deviceType == "DMD" && fileNameUpper.Contains(".SWF")) ||
                        (deviceType == "DDMD" && fileNameUpper.Contains(".HTML")) ||
                        (deviceType == "DMD" && ((fileNameUpper.Contains(".WEBM") == true) || (fileNameUpper.Contains(".MP5") == true)))) //UX DMDs will not allow videos as backgrounds
                    {
                        isFileValid = false;
                    }

                    if (settings.isSplash && (fileNameUpper.Contains(".SWF") || fileNameUpper.Contains(".WEBM")))
                    {
                        isFileValid = false;
                    }

                    if ((fileNameUpper.Contains(".CSS") || fileNameUpper.Contains(".JS")))
                    {
                        isFileValid = false;
                    }

                    if (isFileValid)
                    {
                        ddlPlaylistBackground.Items.Add(dr["FileName"].ToString());
                    }
                }
            }

            if (sectionElement != null)
            {
                XmlElement playList = (XmlElement)sectionElement.SelectSingleNode("PLAYLIST");

                // If the node is not there then create it for the first time.
                if (playList == null)
                {
                    playList = sectionElement.OwnerDocument.CreateElement("PLAYLIST");
                    XmlAttribute imageduration = playList.OwnerDocument.CreateAttribute("imageduration");
                    XmlAttribute transition = playList.OwnerDocument.CreateAttribute("transition");
                    XmlAttribute filename = playList.OwnerDocument.CreateAttribute("filename");

                    playList.Attributes.Append(imageduration);
                    playList.Attributes.Append(transition);
                    playList.Attributes.Append(filename);

                    sectionElement.AppendChild(playList);

                    Session[settings.workingXmlFileName] = sectionElement.OwnerDocument.OuterXml;
                    Session["SectionNode"] = sectionElement;
                }

                txtDuration.Text = playList.GetAttribute("imageduration");

                if (playList.GetAttribute("transition") != string.Empty)
                {
                    ddlTransition.Text = playList.GetAttribute("transition");
                }

                try
                {
                    ddlPlaylistBackground.Text = playList.GetAttribute("filename");
                }
                catch
                {
                    //TODO: BFM This is always being consumed?  Is this correct?
                }

                XmlNodeList playListAds = sectionElement.SelectNodes("PLAYLIST/AD");

                foreach (XmlNode n in playListAds)
                {
                    AvailableMedia.Items.Remove(n.Attributes["filename"].Value);
                    lbPlaylist.Items.Add(n.Attributes["filename"].Value);

                    XmlElement dataNode = (XmlElement)n.SelectNodes("DATA")[0];

                    if (dataNode != null)
                    {
                        txtFeedValue.Text = dataNode.GetAttribute("value");
                    }
                }
            }

            lblFeed.Visible = false;
            lblFeedExample.Visible = false;
            txtFeedValue.Visible = false;
        }

        public bool CanDisplayOnDevicePlaylist(string fileName, string deviceType, bool isSplash)
        {
            if (fileName.ToLower() == "empty.swf")
                return false;
            else if (fileName.ToLower().Contains(".xml"))
                return false;
            else if (deviceType == "DDMD" && fileName.ToLower().Contains(".mp4"))
                return false;
            else if (deviceType == "DDMD" && fileName.ToLower().Contains(".webm"))
                return false;
            else if (deviceType == "DDMD" && fileName.ToLower().Contains(".html"))
                return false;
            else if (deviceType == "DMD" && fileName.ToLower().Contains(".swf"))
                return false;
            else if (isSplash && fileName.ToLower().Contains(".swf"))
                return false;
            else
                return true;
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.MenuManagement_Access; }
        }

        protected void btnSectionPrev_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSection();

                XmlNode sectionNode = (XmlNode)Session["SectionNode"];
                XmlNode prevSectionNode = sectionNode.PreviousSibling;

                if (prevSectionNode != null)
                {
                    Session["SectionNode"] = prevSectionNode;
                    Session["sectionId"] = prevSectionNode.Attributes["id"].Value;
                }

                LoadSection();

                UpdateSectionPageInfo();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnSectionNext_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSection();

                XmlNode sectionNode = (XmlNode)Session["SectionNode"];
                XmlNode prevSectionNode = sectionNode.NextSibling;

                if (prevSectionNode != null)
                {
                    Session["SectionNode"] = prevSectionNode;
                    Session["sectionId"] = prevSectionNode.Attributes["id"].Value;
                }

                LoadSection();

                UpdateSectionPageInfo();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        public void UpdateSectionPageInfo()
        {
            XmlNode sectionNode = (XmlNode)Session["SectionNode"];

            int pageCount = sectionNode.ParentNode.ChildNodes.Count;
            int curPage = 1;

            for (int i = 0; i <= sectionNode.ParentNode.ChildNodes.Count - 1; i++)
            {
                XmlNode currentNode = sectionNode.ParentNode.ChildNodes[i];
                if (sectionNode == currentNode)
                {
                    curPage = i + 1;
                }
            }


            if (curPage <= 1)
            {
                btnSectionPrevious.Enabled = false;
                btnOSMSectionPrev.Enabled = false;
                btnPlaylistSectionPrev.Enabled = false;
                btnMenuboardSectionPrev.Enabled = false;
                btnLayoutPrev.Enabled = false;
                btnCustomerPaymentSectionPrev.Enabled = false;
                btnCustomerReceiptSectionPrev.Enabled = false;
                btnCustomerPromptSectionPrev.Enabled = false;
                btnCustomerCodeSectionPrev.Enabled = false;
            }
            else
            {
                btnSectionPrevious.Enabled = true;
                btnOSMSectionPrev.Enabled = true;
                btnPlaylistSectionPrev.Enabled = true;
                btnMenuboardSectionPrev.Enabled = true;
                btnLayoutPrev.Enabled = true;
                btnCustomerPaymentSectionPrev.Enabled = true;
                btnCustomerReceiptSectionPrev.Enabled = true;
                btnCustomerPromptSectionPrev.Enabled = true;
                btnCustomerCodeSectionPrev.Enabled = true;
            }

            if (curPage >= pageCount)
            {
                btnSectionNext.Enabled = false;
                btnOSMSectionNext.Enabled = false;
                btnPlaylistSectionNext.Enabled = false;
                btnMenuboardSectionNext.Enabled = false;
                btnLayoutNext.Enabled = false;
                btnCustomerPaymentSectionNext.Enabled = false;
                btnCustomerReceiptSectionNext.Enabled = false;
                btnCustomerPromptSectionPrev.Enabled = false;
                btnCustomerCodeSectionPrev.Enabled = false;
            }
            else
            {
                btnSectionNext.Enabled = true;
                btnOSMSectionNext.Enabled = true;
                btnPlaylistSectionNext.Enabled = true;
                btnMenuboardSectionNext.Enabled = true;
                btnLayoutNext.Enabled = true;
                btnCustomerPaymentSectionNext.Enabled = true;
                btnCustomerReceiptSectionNext.Enabled = true;
                btnCustomerPromptSectionPrev.Enabled = true;
                btnCustomerCodeSectionPrev.Enabled = true;
            }

            lblAdSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblOSMSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblMenuboardSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblLayoutPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblCustomerPaymentSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblCustomerReceiptSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblCustomerPromptSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblCustomerCodeSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblPOSClosedSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
        }

        public void UpdateLayoutPageInfo()
        {
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            XmlElement displayNode = (XmlElement)Session["DDMDNode"];

            lblSectionListHeader.Text = string.Empty;
            if (displayNode != null)
            {
                lblSectionListHeader.Text = settings.splashOrDMDHeader + displayNode.GetAttribute(settings.isSplash ? "splashid" : "name");
            }

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(Session[settings.workingXmlFileName].ToString());

            XmlElement docEle = doc.DocumentElement;

            int pageCount = docEle.ChildNodes.Count;

            if (Session["ddmdIndex"] == null)
            {
                lblLayoutPageInfo.Visible = false;
                btnLayoutPrev.Visible = false;
                btnLayoutNext.Visible = false;
            }
            else
            {
                lblLayoutPageInfo.Visible = true;
                btnLayoutPrev.Visible = true;
                btnLayoutNext.Visible = true;

                int curPage = int.Parse(Session["ddmdIndex"].ToString());

                if (curPage <= 1)
                {
                    btnSectionPrevious.Enabled = false;
                    btnLayoutPrev.Enabled = false;
                }
                else
                {
                    btnSectionPrevious.Enabled = true;
                    btnLayoutPrev.Enabled = true;
                }

                if (curPage >= pageCount)
                {
                    btnSectionNext.Enabled = false;
                    btnLayoutNext.Enabled = false;
                }
                else
                {
                    btnSectionNext.Enabled = true;
                    btnLayoutNext.Enabled = true;
                }
                lblPlaylistSectionPage.Text = curPage.ToString() + " of " + pageCount.ToString();
                lblLayoutPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            }
        }

        protected void btnMenuPrev_Click(object sender, EventArgs e)
        {
            try
            {
                // SavePlayList();
                int index = int.Parse(Session["ddmdIndex"].ToString());
                XmlNode sectionNode = (XmlNode)Session["DDMDNode"];
                XmlNode prevSectionNode = sectionNode.PreviousSibling;

                Session["sectionId"] = null;

                if (prevSectionNode != null)
                {
                    Session["DDMDNode"] = prevSectionNode;
                    index--;
                    Session["ddmdIndex"] = index.ToString();
                    UpdateLayoutInfo();
                }
                UpdateLayoutPageInfo();
                grdSections.Rebind();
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
                //  SavePlayList();
                int index = int.Parse(Session["ddmdIndex"].ToString());
                XmlNode sectionNode = (XmlNode)Session["DDMDNode"];
                XmlNode nextSectionNode = sectionNode.NextSibling;

                Session["sectionId"] = null;

                if (nextSectionNode != null)
                {
                    Session["DDMDNode"] = nextSectionNode;
                    index++;
                    Session["ddmdIndex"] = index.ToString();
                    UpdateLayoutInfo();
                }

                UpdateLayoutPageInfo();
                grdSections.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void SavePlayList()
        {
            XmlElement playlistNode = GetCurrentSectionEditElement("PLAYLIST");
            if (playlistNode == null)
            {
                XmlNode section = GetCurrentSectionElement();
                playlistNode = section.OwnerDocument.CreateElement("PLAYLIST");
                if (section != null)
                {
                    section.AppendChild(playlistNode);
                }
            }

            if (playlistNode != null)
            {
                // Update values
                playlistNode.SetAttribute("imageduration", txtDuration.Text);
                playlistNode.SetAttribute("transition", ddlTransition.Text);
                playlistNode.SetAttribute("filename", ddlPlaylistBackground.Text);

                // Remove all the ads and the add them back
                XmlNodeList adList = playlistNode.SelectNodes("AD");
                for (int i = adList.Count - 1; i >= 0; i--)
                {
                    playlistNode.RemoveChild(adList[i]);
                }

                for (int i = 0; i < lbPlaylist.Items.Count; i++)
                {
                    XmlElement ad = (XmlElement)playlistNode.SelectSingleNode("AD[@filename='" + lbPlaylist.Items[i].Text + "']");

                    // Only add it if it is not already there.
                    if (ad == null)
                    {
                        ad = playlistNode.OwnerDocument.CreateElement("AD");
                        ad.SetAttribute("filename", lbPlaylist.Items[i].Text);
                        playlistNode.AppendChild(ad);
                    }

                    if (txtFeedValue.Visible)
                    {
                        XmlElement data = (XmlElement)ad.SelectSingleNode("./DATA");
                        if (data == null)
                        {
                            data = ad.OwnerDocument.CreateElement("DATA");
                            ad.AppendChild(data);
                        }
                        data.SetAttribute("value", txtFeedValue.Text);
                    }
                }

                // Update the data
                SaveXMLToSession(playlistNode.OwnerDocument.DocumentElement.OuterXml);
                Session["SectionNode"] = playlistNode.ParentNode;
                Session["DDMDNode"] = playlistNode.ParentNode.ParentNode;
            }

            lblFeed.Visible = false;
            lblFeedExample.Visible = false;
            txtFeedValue.Visible = false;

            txtFeedValue.Text = string.Empty;

            RemoveSiblings(playlistNode);
        }

        protected void ddlStartMenu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void RemoveSiblings(XmlElement node)
        {
            if (node == null)
                return;

            for (int i = node.ParentNode.ChildNodes.Count - 1; i > -1; i--)
            {
                if (node.ParentNode.ChildNodes[i] != node)
                {
                    node.ParentNode.RemoveChild(node.ParentNode.ChildNodes[i]);
                }
            }
        }

        private XmlElement GetCurrentDisplayElement()
        {
            string displayIndex = (string)Session["ddmdIndex"];
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(Session[settings.workingXmlFileName].ToString());
            XmlElement root = doc.DocumentElement;
            return (XmlElement)root.SelectSingleNode("/DISPLAYS/DISPLAY[" + displayIndex + "]");

        }

        private XmlElement GetCurrentSectionElement()
        {
            string displayIndex = (string)Session["ddmdIndex"];
            string sectionID = (string)Session["sectionId"];
            DmdSplashSettings settings = new DmdSplashSettings(Request["splash"]);

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(Session[settings.workingXmlFileName].ToString());
            XmlElement root = doc.DocumentElement;
            return (XmlElement)root.SelectSingleNode("/DISPLAYS/DISPLAY[" + displayIndex + "]/SECTION[@id='" + sectionID + "']");
        }

        private XmlElement GetCurrentSectionEditElement(string elementName)
        {
            string sectionID = (string)Session["sectionId"];
            XmlElement displayNode = GetCurrentDisplayElement();
            if (displayNode != null)
            {
                XmlElement node = (XmlElement)displayNode.SelectSingleNode("SECTION[@id='" + sectionID + "']/" + elementName);
                return node;
            }
            return null;
        }

        private void SaveMenuBoard()
        {
            XmlElement menuboardNode = GetCurrentSectionEditElement("MENUBOARD");

            if (menuboardNode != null)
            {
                // Update values
                menuboardNode.Attributes["startmenu"].Value = ddlStartMenu.SelectedValue;

                // Update the data
                SaveXMLToSession(menuboardNode.OwnerDocument.DocumentElement.OuterXml);
                Session["SectionNode"] = menuboardNode.ParentNode;
                Session["DDMDNode"] = menuboardNode.ParentNode.ParentNode;
            }

            RemoveSiblings(menuboardNode);
        }

        private void SaveOSM()
        {
            XmlElement osmNode = GetCurrentSectionEditElement("OSM");

            if (osmNode != null)
            {
                // Update values
                osmNode.Attributes["filename"].Value = ddlOSMTemplate.Text;

                if (txtOrderCount.Text.Length <= 0)
                {
                    osmNode.Attributes["ordercount"].Value = "20";
                }
                else
                {
                    osmNode.Attributes["ordercount"].Value = txtOrderCount.Text;
                }

                // Update the data
                SaveXMLToSession(osmNode.OwnerDocument.DocumentElement.OuterXml);
                Session["SectionNode"] = osmNode.ParentNode;
                Session["DDMDNode"] = osmNode.ParentNode.ParentNode;
            }
            RemoveSiblings(osmNode);
        }

        private void SaveCustomerReceipt()
        {
            SaveCustomerAsset("CUSTOMERRECEIPT", "receiptasset", ddlCustomerReceiptAsset);
        }

        private void SaveCustomerPayment()
        {
            SaveCustomerAsset("CUSTOMERPAYMENT", "paymentasset", ddlCustomerPaymentAsset);
        }

        private void SaveCustomerPrompt()
        {
            SaveCustomerAsset("CUSTOMERPROMPT", "promptasset", ddlCustomerPromptAsset);
        }

        private void SaveCustomerCode()
        {
            SaveCustomerAsset("CUSTOMERCODE", "codeasset", ddlCustomerCodeAsset);
        }

        private void SavePOSClosed()
        {
            SaveCustomerAsset("POSOFFLINE", "asset", ddlPOSClosedAsset);
        }

        private void SaveCustomerAsset(string elementName, string attributeName, DropDownList dropDown)
        {
            XmlElement cusXml = GetCurrentSectionEditElement(elementName);

            if (cusXml != null)
            {
                // Update values
                cusXml.SetAttribute(attributeName, dropDown.Text);

                // Update the data
                SaveXMLToSession(cusXml.OwnerDocument.DocumentElement.OuterXml);
                Session["SectionNode"] = cusXml.ParentNode;
                Session["DDMDNode"] = cusXml.ParentNode.ParentNode;
            }
            RemoveSiblings(cusXml);
        }

        protected void moveallright_Click(object sender, EventArgs e)
        {
            for (int i = AvailableMedia.Items.Count - 1; i >= 0; i--)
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
        }

        protected void btnLayoutPrev_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveLayout())
                {

                    XmlNode sectionNode = (XmlNode)Session["DDMDNode"];
                    XmlNode prevSectionNode = sectionNode.PreviousSibling;
                    int index = int.Parse(Session["ddmdIndex"].ToString());
                    if (prevSectionNode != null)
                    {
                        Session["DDMDNode"] = prevSectionNode;
                        index--;
                        Session["ddmdIndex"] = index.ToString();
                    }


                    HandlePanel(pnlLayoutEditor);
                    PopulateSectionNode();
                    UpdateLayoutInfo();
                    //UpdateSectionPageInfo();
                    UpdateLayoutPageInfo();
                }

            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnLayoutNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveLayout())
                {

                    XmlNode sectionNode = (XmlNode)Session["DDMDNode"];
                    XmlNode nextSectionNode = sectionNode.NextSibling;
                    int index = int.Parse(Session["ddmdIndex"].ToString());

                    if (nextSectionNode != null)
                    {
                        Session["DDMDNode"] = nextSectionNode;
                        index++;
                        Session["ddmdIndex"] = index.ToString();

                    }

                    HandlePanel(pnlLayoutEditor);

                    PopulateSectionNode();
                    UpdateLayoutInfo();
                    UpdateLayoutPageInfo();
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnLayoutOK_Click(object sender, EventArgs e)
        {
            if (SaveLayout())
            {
                HandlePanel(pnlList);
                grdLayouts.MasterTableView.Rebind();
            }
        }

        protected void btnLayoutCancel_Click(object sender, EventArgs e)
        {
            HandlePanel(pnlList);
            grdLayouts.MasterTableView.Rebind();
        }

        private void SaveRSS()
        {
            XmlElement rssXml = GetCurrentSectionEditElement("RSS");

            if (rssXml != null)
            {
                // Update values
                rssXml.SetAttribute("name", ddlRssFeed.SelectedValue);
                rssXml.SetAttribute("asset", ddlRssAsset.Text);

                // Update the data
                SaveXMLToSession(rssXml.OwnerDocument.DocumentElement.OuterXml);
                Session["SectionNode"] = rssXml.ParentNode;
                Session["DDMDNode"] = rssXml.ParentNode.ParentNode;
            }
            RemoveSiblings(rssXml);
        }

        private void LoadRSSInfo()
        {
            XmlElement sectionElement = (XmlElement)Session["SectionNode"];

            if (sectionElement != null)
            {
                XmlElement rssXml = (XmlElement)sectionElement.SelectSingleNode("RSS");
                // If the node is not there then create it for the first time.
                if (rssXml == null)
                {
                    rssXml = sectionElement.OwnerDocument.CreateElement("RSS");
                    rssXml.SetAttribute("asset", "rssfeed.swf"); //set default asset

                    sectionElement.AppendChild(rssXml);

                    SaveXMLToSession(sectionElement.OwnerDocument.OuterXml);
                    Session["SectionNode"] = sectionElement;
                }

                ddlRssFeed.Items.Clear();
                ddlRssFeed.Items.Add(string.Empty);
                DataTable dt = RssFeeds.GetRssFeedList(CurrentLocation);
                foreach (DataRow dr in dt.Rows)
                {
                    ddlRssFeed.Items.Add(dr["Name"].ToString());
                }

                if (ddlRssFeed.Items.FindByValue(rssXml.GetAttribute("name")) != null)
                {
                    ddlRssFeed.SelectedValue = rssXml.GetAttribute("name");
                }
                else
                {
                    ddlRssFeed.SelectedValue = string.Empty;
                }

                DataView dv = Common.API.MediaManagement.GetMedia(CompanyId, CurrentMenuValues.ThemeName, "DDMD");

                foreach (DataRow dr in dv.Table.Rows)
                {
                    ListItem li = ddlCustomerPaymentAsset.Items.FindByText(dr["FileName"].ToString());

                    if (li == null)
                    {
                        if (dr["FileName"].ToString().ToUpper() != "EMPTY.SWF" && dr["FileName"].ToString().ToUpper().Contains(".SWF"))
                        {
                            ddlRssAsset.Items.Add(dr["FileName"].ToString());
                        }
                    }
                }

                try
                {
                    ddlRssAsset.Text = rssXml.GetAttribute("asset");
                }
                catch
                {
                    // The file no longer exists so just ignore it.
                }

            }
        }
        public string GetSplashOrPcId()
        {
            bool isSplash = bool.TryParse(Request["splash"], out isSplash) ? isSplash : false;
            string pcOrSplashId = isSplash ? "splashid" : "pcid";
            return pcOrSplashId;
        }

        [WebMethod(true)]
        public static List<string> GetKiosksAssignedToSplash(string splashId)
        {
            var locationId = HttpContext.Current.Session["LocationId"].ToString();

            if (locationId == null || locationId.Length < 10)
            {
                return null;
            }

            var currentLocation = Locations.GetLocation(locationId);

            Common.API.Configuration config = new Common.API.Configuration(ConfigurationFileType.TMProfile, currentLocation);

            return SplashMenu.GetKiosksAssignedToSplash(config, splashId);
        }

        [WebMethod(true)]
        public static List<string> UpdateLayoutsForSelectedSplash(string splashId)
        {
            string data = (string)HttpContext.Current.Session["LoadedSystemXml"];
            var resolution = SplashMenu.GetResolutionOfSplash(splashId, data);

            string loadedDDMDTemplates = (string)HttpContext.Current.Session["LoadedDDMDTemplatesXml"];

            var layoutsUsingResolution = SplashMenu.GetLayoutsUsingResolution(resolution, loadedDDMDTemplates);

            return layoutsUsingResolution;
        }


        private void SaveXMLToSession(string dmdXml)
        {
            DmdSplashSettings dmdSplashSettings = new DmdSplashSettings(Request["splash"]);
            Session[dmdSplashSettings.workingXmlFileName] = dmdXml;
            SaveWorkingXMLToLoadedDDMDXml();
        }
    }
}
