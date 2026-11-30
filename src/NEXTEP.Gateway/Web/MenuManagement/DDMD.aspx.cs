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
using NEXTEP.Gateway.Common.API;
using System.IO;
using NEXTEP.Gateway.Common.Licensing;
using NEXTEP.Gateway.Web.MenuManagement;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class DDMD : BasePage
    {
        private const string SECTIONTYPE_PLAYLIST = "PLAYLIST";
        private const string SECTIONTYPE_OSM = "OSM";
        private const string SECTIONTYPE_MENUBOARD = "MENUBOARD";
        private const string SECTIONTYPE_CUSTOMERPAYMENT = "CUSTOMERPAYMENT";
        private const string SECTIONTYPE_CUSTOMERRECEIPT = "CUSTOMERRECEIPT";
        
        private Hashtable _ordersExpandedState;
     

        private void LoadKiosks()
        {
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
                XmlNodeList kioskList = kioskDoc.DocumentElement.SelectNodes("kiosk");
                for (int i = 0; i < kioskList.Count; i++)
                {
                    ddlPCId.Items.Add(new ListItem(kioskList.Item(i).Attributes["pcid"].Value, kioskList.Item(i).Attributes["pcid"].Value));
                }
            }

            ddlPCId.Items.Add(string.Empty);
        }

        private void PopulateSectionNode()
        {
            XmlNode node;
            if (Session["sectionId"] == null)
            {
                node = null;
            }
            else
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session["LoadedDDMDXml"].ToString());
                XmlElement root = doc.DocumentElement;
                node = root.SelectSingleNode("/DISPLAYS/DISPLAY[" + Session["ddmdIndex"] + "]/SECTION[@id='" + Session["sectionId"].ToString() + "']");
            }
            Session["SectionNode"] = node;
        }

        private void PopulateNode()
        {
            XmlNode node;
            if (Session["ddmdIndex"] == null)
            {
                node = null;
            }
            else
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session["LoadedDDMDXml"].ToString());
                
                XmlElement root = doc.DocumentElement;
                node = root.SelectSingleNode("/DISPLAYS/DISPLAY[" + Session["ddmdIndex"].ToString() + "]");

                if (node.Attributes.GetNamedItem("pcid") == null)
                {
                    node.Attributes.Append(doc.CreateAttribute("pcid"));
                }
            }
            Session["DDMDNode"] = node;
        }

        protected void grdLayouts_OnRowDrop(object sender, GridDragDropEventArgs e)
        {
            try
            {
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
                doc.LoadXml(Session["LoadedDDMDXml"].ToString());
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
                draggedXml.SetAttribute("pcid", destinationXml.GetAttribute("pcid"));

                //save away the changes to session
                Session["LoadedDDMDXml"] = doc.OuterXml;

                grdLayouts.MasterTableView.Rebind();
            }

            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void grdSections_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            grdSections.DataSource = NEXTEP.Gateway.Common.API.Collections.DDMDXml.GetSections(Session["LoadedDDMDXml"].ToString(), Session["ddmdIndex"].ToString());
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
            try
            {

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

                    //csutomer display is only available for layouts that defined as customer display layouts
                    DropDownList ddlSection = (DropDownList)item.FindControl("ddlSectionType");
                    if (customerDisplay && ddlSection.Items.Count < 5)
                    {
                        ddlSection.Items.Add(new ListItem("CUSTOMER PAYMENT", "CUSTOMERPAYMENT"));
                        ddlSection.Items.Add(new ListItem("CUSTOMER RECEIPT", "CUSTOMERRECEIPT"));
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

                    Session["LoadedDDMDXml"] = section.OwnerDocument.OuterXml;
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
                            XmlElement osmXml = (XmlElement)section.SelectSingleNode("./OSM");
                            if (osmXml != null)
                            {
                                textString.Append(osmXml.GetAttribute("filename"));
                            }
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
                            XmlElement cusXml = (XmlElement)section.SelectSingleNode("./CUSTOMERPAYMENT");
                            if (cusXml != null)
                            {
                                textString.Append(cusXml.GetAttribute("paymentasset"));
                            }
                            break;
                        case SECTIONTYPE_CUSTOMERRECEIPT:
                            XmlElement cusRecXml = (XmlElement)section.SelectSingleNode("./CUSTOMERRECEIPT");
                            if (cusRecXml != null)
                            {
                                textString.Append(cusRecXml.GetAttribute("receiptasset"));
                            }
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
                    editLink.PostBackUrl = "~/web/MenuManagement/DDMD.aspx?";
                  
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }


        protected void grdSections_OnRowDrop(object sender, GridDragDropEventArgs e)
        {
            try
            {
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
                doc.LoadXml(Session["LoadedDDMDXml"].ToString());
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
                Session["LoadedDDMDXml"] = doc.OuterXml;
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
                //SaveLayout();
                XmlElement layout = (XmlElement)Session["DDMDNode"];
                if (layout != null)
                {
                    Session["LoadedDDMDXml"] = layout.OwnerDocument.OuterXml;
                }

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
            XmlElement layout = (XmlElement)Session["DDMDNode"];

            if (layout != null)
            {
                if (layout.GetAttribute("name") != txtDisplayName.Text)
                {
                    //cehck if the name is already in use
                    XmlElement otherLayout = (XmlElement)layout.OwnerDocument.DocumentElement.SelectSingleNode("/DISPLAYS/DISPLAY[@name='" + txtDisplayName.Text + "']");
                    if (otherLayout != null)
                    {
                        base.AddNotificationError("Name must be unique");
                        return false;
                    }
                }

                if (layout.GetAttribute("layout") != ddlLayoutName.SelectedValue 
                    && ddlLayoutName.SelectedValue.Length > 0 
                    && layout.ChildNodes.Count > 0)
                {
                    for (int i = layout.ChildNodes.Count - 1; i >= 0; i--)
                    {
                        layout.RemoveChild(layout.ChildNodes[i]);
                    }
                }

                layout.SetAttribute("name", txtDisplayName.Text);
                layout.SetAttribute("layout", ddlLayoutName.SelectedValue);
                layout.SetAttribute("pcid", ddlPCId.SelectedValue);
                layout.SetAttribute("daypart", ddlLayoutDaypart.SelectedValue);

                int sectionCount = GetSectionCount(ddlLayoutName.SelectedValue);
                int curSectionCount = layout.SelectNodes("SECTION").Count;

                for (int i = curSectionCount; i < sectionCount; i++)
                {
                    XmlElement sec = layout.OwnerDocument.CreateElement("SECTION");
                    sec.SetAttribute("id", (i + 1).ToString());
                    sec.SetAttribute("type", string.Empty);
                    layout.AppendChild(sec);
                }

                Session["LoadedDDMDXml"] = layout.OwnerDocument.OuterXml;
            }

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
            }
        }

        private void LoadSection()
        {
            switch (GetSectionType().ToUpper())
            {
                case SECTIONTYPE_PLAYLIST:
                    HandlePanel(pnlAdEditor);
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

            Session["LoadedDDMDXml"] = ddmdDoc.OuterXml;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (Session["LoadedDDMDXml"] == null)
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
                oMenu.Attributes.Add("onclick", "return confirm('Are you sure you want to leave? If you leave any changes you have not saved will be lost.');");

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

                }

            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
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

            CurrentMenuValues.CommitSavedXmlToDB(true);
            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
        }

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;

            CurrentMenuValues.CommitSavedXmlToDB(true);
            Response.Redirect("~/Web/MenuManagement/Publish.aspx");
        }

        protected void grdLayouts_DetailTableDataBind(object source, Telerik.Web.UI.GridDetailTableDataBindEventArgs e)
        {
            GridDataItem dataItem = (GridDataItem)e.DetailTableView.ParentItem;
            
            string PCId = dataItem.GetDataKeyValue("pcid").ToString();
            e.DetailTableView.DataSource = NEXTEP.Gateway.Common.API.Collections.DDMDXml.GetDDMD(Session["LoadedDDMDXml"].ToString(), PCId);
        }

        protected void grdLayouts_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            DataTable dt = NEXTEP.Gateway.Common.API.Collections.DDMDXml.GetPCIds(Session["LoadedDDMDXml"].ToString());
            DataView dv = dt.DefaultView;
            dv.Sort="pcid ASC";
            grdLayouts.DataSource = dv;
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
                case "RemoveLayout":
                    Session["ddmdIndex"] = e.CommandArgument.ToString();
                    this.ExpandedStates.Remove(e.Item.Cells[2].Text);
                    DeleteLayout();
                    break;
                case "PreviewDDMD":
                    string id = e.CommandArgument.ToString();
                    if (id == "Unassigned")
                    {
                        id = string.Empty;
                    }
                    Preview.Utility.SetCurrentPreviewSettings(CurrentLocation.CompanyIdentifier, CurrentLocation.Theme.ThemeName, CurrentLocation.LocationIdentifier, Preview.Utility.CurrentPreviewTypes.DDMD, id);
                    ClientScript.RegisterStartupScript(this.GetType(), "ShowPreview", "PreviewMenu();", true);
                    break;
            }
        }
       
        private void DeleteLayout()
        {
            XmlNode node;
            if (Session["ddmdIndex"] == null)
            {
                node = null;
            }
            else
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session["LoadedDDMDXml"].ToString());
                XmlElement root = doc.DocumentElement;
                node = root.SelectSingleNode("/DISPLAYS/DISPLAY[" + Session["ddmdIndex"].ToString() + "]");

                root.RemoveChild(node);

                Session["LoadedDDMDXml"] = root.OuterXml;
            }
            
            Session["DDMDNode"] = null;
            Session["ddmdIndex"] = null;

            grdLayouts.MasterTableView.Rebind();
        }

        protected void btnAddLayout_Click(object sender, EventArgs e)
        {
            try
            {
                string data = (string)Session["LoadedDDMDTemplatesXml"];

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session["LoadedDDMDXml"].ToString());
                XmlElement root = doc.DocumentElement;

                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(data);
                XmlNodeList layoutsList = xDoc.DocumentElement.SelectNodes("/LAYOUTS/LAYOUT");
                XmlNodeList usedLayoutsList = root.SelectNodes("/DISPLAYS/DISPLAY");

                ddlLayoutName.Items.Clear();

                SortedList allLayouts = new SortedList();
                foreach (XmlNode n in layoutsList)
                {
                    if (allLayouts.Contains(n.Attributes["name"].Value) == false)
                    {
                        allLayouts.Add(n.Attributes["name"].Value, n.Attributes["name"].Value);
                    }
                }

                SortedList usedLayouts = new SortedList();
                foreach (XmlNode n in usedLayoutsList)
                {
                    if (usedLayouts.Contains(n.Attributes["layout"].Value) == false)
                    {
                        usedLayouts.Add(n.Attributes["layout"].Value, n.Attributes["layout"].Value);
                    }
                }

                foreach (string s in allLayouts.Values)
                {
                    ListItem li = ddlLayoutName.Items.FindByText(s);
                    if (li == null)
                    {
                        ddlLayoutName.Items.Add(new ListItem(s, s));
                    }
                }

                int displayCount = root.SelectNodes("/DISPLAYS/DISPLAY").Count + 1;

                XmlElement display = root.OwnerDocument.CreateElement("DISPLAY");
                display.SetAttribute("name", "Display " + displayCount.ToString());
                display.SetAttribute("layout", string.Empty);
                root.AppendChild(display);

                Session["LoadedDDMDXml"] = root.OuterXml;

                Session["ddmdIndex"] = displayCount.ToString(); // display.ParentNode.ChildNodes.display.GetAttribute("name");
                HandlePanel(pnlLayoutEditor);
                PopulateNode();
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
            try
            {
                ddlPCId.SelectedIndex = 0;
                string data = (string)Session["LoadedDDMDTemplatesXml"];

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Session["LoadedDDMDXml"].ToString());
                XmlElement root = doc.DocumentElement;

                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(data);
                XmlNodeList layoutsList = xDoc.DocumentElement.SelectNodes("/LAYOUTS/LAYOUT");
                XmlNodeList usedLayoutsList = root.SelectNodes("/DISPLAYS/DISPLAY");


                ddlLayoutName.Items.Clear();

                SortedList allLayouts = new SortedList();
                foreach (XmlNode n in layoutsList)
                {
                    if (allLayouts.Contains(n.Attributes["name"].Value) == false)
                    {
                        allLayouts.Add(n.Attributes["name"].Value, n.Attributes["name"].Value);
                    }
                }

                SortedList usedLayouts = new SortedList();
                foreach (XmlNode n in usedLayoutsList)
                {
                    if (usedLayouts.Contains(n.Attributes["layout"].Value) == false)
                    {
                        usedLayouts.Add(n.Attributes["layout"].Value, n.Attributes["layout"].Value);
                    }
                }

                foreach (string s in allLayouts.Values)
                {
                    ListItem li = ddlLayoutName.Items.FindByText(s);

                    if (li == null)
                    {
                        ddlLayoutName.Items.Add(new ListItem(s, s));
                    }
                }

            
                XmlElement layout = (XmlElement)Session["DDMDNode"];
                if (layout != null)
                {
                    txtDisplayName.Text = layout.Attributes["name"].Value;


                    if (ddlLayoutName.Items.Count <= 0)
                    {
                        ddlLayoutName.Items.Add(new ListItem(layout.GetAttribute("layout"), layout.GetAttribute("layout")));
                    }

                    
                    if (ddlLayoutName.Items.FindByValue(layout.GetAttribute("layout")) != null)
                    {
                        ddlLayoutName.SelectedValue = layout.GetAttribute("layout");
                    }
                    else
                    {
                        ddlLayoutName.SelectedIndex = 0;
                    }

                    if (ddlPCId.Items.FindByValue(layout.GetAttribute("pcid")) != null)
                    {
                        ddlPCId.SelectedValue = layout.GetAttribute("pcid");
                    }
                    else
                    {
                        ddlPCId.SelectedIndex = 0;
                    }

                    ddlLayoutDaypart.DataBind();
                    ListItem itmDayPart = ddlLayoutDaypart.Items.FindByValue(layout.GetAttribute("daypart"));
                    if (itmDayPart != null)
                    {
                        ddlLayoutDaypart.SelectedValue = itmDayPart.Value;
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
            XmlElement sectionElement = (XmlElement)Session["SectionNode"];

            if (sectionElement != null)
             {
                 XmlElement cusElement = (XmlElement)sectionElement.SelectSingleNode("CUSTOMERPAYMENT");
                 // If the node is not there then create it for the first time.
                 if (cusElement == null)
                 {
                     cusElement = sectionElement.OwnerDocument.CreateElement("CUSTOMERPAYMENT");
                     cusElement.SetAttribute("paymentasset", "CustomerPayment.swf"); //set default asset

                     sectionElement.AppendChild(cusElement);

                     Session["LoadedDDMDXml"] = sectionElement.OwnerDocument.OuterXml;
                     Session["SectionNode"] = sectionElement;
                 }

                 DataView dv = Common.API.MediaManagement.GetMedia(CompanyId, CurrentMenuValues.ThemeName, "DDMD");

                 foreach (DataRow dr in dv.Table.Rows)
                 {
                     ListItem li = ddlCustomerPaymentAsset.Items.FindByText(dr["FileName"].ToString());

                     if (li == null)
                     {
                         if (dr["FileName"].ToString().ToUpper() != "EMPTY.SWF" && dr["FileName"].ToString().ToUpper().Contains(".SWF"))
                         {
                             ddlCustomerPaymentAsset.Items.Add(dr["FileName"].ToString());
                         }
                     }
                 }

                 try
                 {
                     ddlCustomerPaymentAsset.Text = cusElement.GetAttribute("paymentasset");
                 }
                 catch
                 {
                     // The file no longer exists so just ignore it.
                 }

             }
        }


        private void LoadCustomerReceiptInfo()
        {
            XmlElement sectionElement = (XmlElement)Session["SectionNode"];

            if (sectionElement != null)
            {
                XmlElement cusElement = (XmlElement)sectionElement.SelectSingleNode("CUSTOMERRECEIPT");
                // If the node is not there then create it for the first time.
                if (cusElement == null)
                {
                    cusElement = sectionElement.OwnerDocument.CreateElement("CUSTOMERRECEIPT");
                    cusElement.SetAttribute("receiptasset", "CustomerReceipt.swf");//set default asset

                    sectionElement.AppendChild(cusElement);

                    Session["LoadedDDMDXml"] = sectionElement.OwnerDocument.OuterXml;
                    Session["SectionNode"] = sectionElement;
                }

                DataView dv = Common.API.MediaManagement.GetMedia(CompanyId, CurrentMenuValues.ThemeName, "DDMD");

                foreach (DataRow dr in dv.Table.Rows)
                {
                    ListItem li = ddlCustomerReceiptAsset.Items.FindByText(dr["FileName"].ToString());

                    if (li == null)
                    {
                        if (dr["FileName"].ToString().ToUpper() != "EMPTY.SWF" && dr["FileName"].ToString().ToUpper().Contains(".SWF"))
                        {
                            ddlCustomerReceiptAsset.Items.Add(dr["FileName"].ToString());
                        }
                    }
                }

                try
                {
                    ddlCustomerReceiptAsset.Text = cusElement.GetAttribute("receiptasset");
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

                    Session["LoadedDDMDXml"] = sectionElement.OwnerDocument.OuterXml;
                    Session["SectionNode"] = sectionElement;
                }
                

                DataView dv = Common.API.MediaManagement.GetMedia(Session["CompanyId"].ToString(), CurrentMenuValues.ThemeName, "Templates");

                foreach (DataRow dr in dv.Table.Rows)
                {                   
                    ListItem li = ddlOSMTemplate.Items.FindByText(dr["FileName"].ToString());

                    if (li == null)
                    {
                        if (dr["FileName"].ToString().ToUpper() != "EMPTY.SWF")
                        {
                            ddlOSMTemplate.Items.Add(dr["FileName"].ToString());
                        }
                    }
                }

                try
                {
                    ddlOSMTemplate.Text = osmElement.GetAttribute("filename");
                }
                catch (Exception ex)
                {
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

                Session["LoadedDDMDXml"] = ad.OwnerDocument.OuterXml;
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

                    Session["LoadedDDMDXml"] = sectionElement.OwnerDocument.OuterXml;
                    Session["SectionNode"] = sectionElement;
                }


                ddlStartMenu.Items.Clear();

                string  data = (string)Session["LoadedMenuBoardsXml"];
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
                catch (Exception ex)
                {
                    // No match found
                }
            }

        }

        private void LoadAddInfo()
        {
            ddlPlaylistBackground.Items.Clear();
            AvailableMedia.Items.Clear();
            lbPlaylist.Items.Clear();

            DataView dv = Common.API.MediaManagement.GetMedia(Session["CompanyId"].ToString(), CurrentMenuValues.ThemeName, "Banners");

            foreach (DataRow dr in dv.Table.Rows)
            {
                ListItem li = lbPlaylist.Items.FindByText(dr["FileName"].ToString());

                if (li == null)
                {
                    if ((dr["FileName"].ToString().ToUpper() != "EMPTY.SWF")  && (dr["FileName"].ToString().ToUpper().Contains(".XML") == false))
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
                    if ((dr["FileName"].ToString().ToUpper() != "EMPTY.SWF") && (dr["FileName"].ToString().ToUpper().Contains(".XML") == false))
                    {
                        ddlPlaylistBackground.Items.Add(dr["FileName"].ToString());
                    }
                }
            }

            XmlNode sectionNode = (XmlNode)Session["SectionNode"];

            if (sectionNode != null)
            {
                XmlElement sectionElement = (XmlElement)sectionNode;




                XmlElement playList = (XmlElement)sectionElement.SelectSingleNode("PLAYLIST");

                // If the node is not there then create it for the first time.
                if (playList == null)
                {
                    playList = sectionElement.OwnerDocument.CreateElement("PLAYLIST");
                    XmlAttribute imageduration = playList.OwnerDocument.CreateAttribute("imageduration");
                    XmlAttribute transition = playList.OwnerDocument.CreateAttribute("transition");
                    XmlAttribute filename = playList.OwnerDocument.CreateAttribute("filename");
                    XmlAttribute trackimpressions = playList.OwnerDocument.CreateAttribute("trackimpressions");

                    playList.Attributes.Append(imageduration);
                    playList.Attributes.Append(transition);
                    playList.Attributes.Append(filename);
                    playList.Attributes.Append(trackimpressions);

                    sectionElement.AppendChild(playList);

                    Session["LoadedDDMDXml"] = sectionElement.OwnerDocument.OuterXml;
                    Session["SectionNode"] = sectionElement;
                }

                if (playList.GetAttribute("trackimpressions").ToUpper() == "TRUE")
                {
                    chktrackimpressions.Checked = true;
                }
                else
                {
                    chktrackimpressions.Checked = false;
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
                catch (Exception ex)
                {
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
                    else
                    {
                        //XmlNode data = n.OwnerDocument.CreateElement("DATA");
                        //XmlAttribute value = n.OwnerDocument.CreateAttribute("value");
                        //data.Attributes.Append(value);
                        //n.AppendChild(data);

                        //Session["LoadedDDMDXml"] = sectionElement.OwnerDocument.OuterXml;
                        //Session["SectionNode"] = sectionElement;
                    }


                }
            }

            lblFeed.Visible = false;
            lblFeedExample.Visible = false;
            txtFeedValue.Visible = false;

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
                    curPage = i+1;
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
            }

            lblAdSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblOSMSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblMenuboardSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblLayoutPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblCustomerPaymentSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            lblCustomerReceiptSectionPageInfo.Text = curPage.ToString() + " of " + pageCount.ToString();
            
        }

        public void UpdateLayoutPageInfo()
        {
            XmlElement displayNode = (XmlElement)Session["DDMDNode"];

            lblSectionListHeader.Text = string.Empty;
            if (displayNode != null)
            {
                lblSectionListHeader.Text = "DMD: " + displayNode.GetAttribute("name");
            }

            int pageCount = displayNode.ParentNode.ChildNodes.Count;
            int curPage = 1;

            for (int i = 0; i <= displayNode.ParentNode.ChildNodes.Count - 1; i++)
            {
                XmlNode currentNode = displayNode.ParentNode.ChildNodes[i];
                if (displayNode == currentNode)
                {
                    curPage = i + 1;
                }
            }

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

        protected void btnMenuPrev_Click(object sender, EventArgs e)
        {
            try
            {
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

                if (chktrackimpressions.Checked == true)
                {
                    playlistNode.SetAttribute("trackimpressions", "true");
                }
                else
                {
                    playlistNode.SetAttribute("trackimpressions", "false");
                }

                // Remove all the ads that aren't in the list
                XmlNodeList adList = playlistNode.SelectNodes("AD");
                for (int i = adList.Count - 1; i >= 0; i--)
                {
                    XmlNode curNode = adList[i];
                    Boolean itemFound = false;
                    foreach (ListItem item in lbPlaylist.Items)
                    {
                        if (item.Text == curNode.Attributes["filename"].Value)
                        {
                            itemFound = true;
                            break;
                        }
                    }

                    if (itemFound == false)
                    {
                        playlistNode.RemoveChild(adList[i]);
                    }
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
                Session["LoadedDDMDXml"] = playlistNode.OwnerDocument.DocumentElement.OuterXml;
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

            for(int i=node.ParentNode.ChildNodes.Count-1; i>-1; i--)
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

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(Session["LoadedDDMDXml"].ToString());
            XmlElement root = doc.DocumentElement;
            return (XmlElement)root.SelectSingleNode("/DISPLAYS/DISPLAY[" + displayIndex + "]");

        }

        private XmlElement GetCurrentSectionElement()
        {
            string displayIndex = (string)Session["ddmdIndex"];
            string sectionID = (string)Session["sectionId"];
            
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(Session["LoadedDDMDXml"].ToString());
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
                Session["LoadedDDMDXml"] = menuboardNode.OwnerDocument.DocumentElement.OuterXml;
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
                Session["LoadedDDMDXml"] = osmNode.OwnerDocument.DocumentElement.OuterXml;
                Session["SectionNode"] = osmNode.ParentNode;
                Session["DDMDNode"] = osmNode.ParentNode.ParentNode;
            }
            RemoveSiblings(osmNode);
        }

        private void SaveCustomerReceipt()
        {
            XmlElement cusXml = GetCurrentSectionEditElement("CUSTOMERRECEIPT");

            if (cusXml != null)
            {
                // Update values
                cusXml.SetAttribute("receiptasset", ddlCustomerReceiptAsset.Text);

                // Update the data
                Session["LoadedDDMDXml"] = cusXml.OwnerDocument.DocumentElement.OuterXml;
                Session["SectionNode"] = cusXml.ParentNode;
                Session["DDMDNode"] = cusXml.ParentNode.ParentNode;
            }
            RemoveSiblings(cusXml);
        }

        private void SaveCustomerPayment()
        {
            XmlElement cusXml = GetCurrentSectionEditElement("CUSTOMERPAYMENT");

            if (cusXml != null)
            {
                // Update values
                cusXml.SetAttribute("paymentasset", ddlCustomerPaymentAsset.Text);

                // Update the data
                Session["LoadedDDMDXml"] = cusXml.OwnerDocument.DocumentElement.OuterXml;
                Session["SectionNode"] = cusXml.ParentNode;
                Session["DDMDNode"] = cusXml.ParentNode.ParentNode;
            }
            RemoveSiblings(cusXml);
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

                    PopulateSectionNode();
                    HandlePanel(pnlLayoutEditor);
                    UpdateLayoutInfo();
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

                    PopulateSectionNode();
                    HandlePanel(pnlLayoutEditor);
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

        protected void ddlLayoutName_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

    }
}
