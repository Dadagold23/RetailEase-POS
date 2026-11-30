using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class DayParts : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["LoadedDayPartsXml"] == null)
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
                HandlePanel(pnlList);

                Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

                if (status.IsLocked)
                {
                    NEXTEP.Gateway.Common.API.Locking menuLock = NEXTEP.Gateway.Common.API.Locking.GetLockByLocationId(LocationId);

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

            btnPreview.Visible = CurrentMenuValues.IsPreviewAvailable;

        }

        protected void HandlePanel(Panel showPanel)
        {
            pnlEditor.Visible = false;
            pnlList.Visible = false;
            showPanel.Visible = true;
        }

        protected void btnAddDayPart_Click(object sender, EventArgs e)
        {
            ViewState["daypartName"] = null;
            HandlePanel(pnlEditor);
            PopulateNode();
            LoadEditor();
        }

        private void DeleteDayPart(string daypartName)
        {
            try
            {
                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(Session["LoadedDayPartsXml"].ToString());

                XmlElement oRoot = oDoc.DocumentElement;
                XmlNode oNode = oRoot.SelectSingleNode("/DAYPARTS/DAYPART[@name='" + daypartName + "']");
                oNode.ParentNode.RemoveChild(oNode);
                Session["LoadedDayPartsXml"] = oDoc.OuterXml;
                dgDayparts2.DataBind();
            }
            catch
            {
                //do nothing
            }
        }

        private void PopulateNode()
        {
            XmlNode oNode;
            if (ViewState["daypartName"] == null)
            {
                oNode = CreateEmptyDayPartNode();
            }
            else
            {
                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(Session["LoadedDayPartsXml"].ToString());
                XmlElement oRoot = oDoc.DocumentElement;
                oNode = oRoot.SelectSingleNode("/DAYPARTS/DAYPART[@name='" + ViewState["daypartName"].ToString() + "']");
            }
            Session["daypartNode"] = oNode;
        }

        private XmlNode CreateEmptyDayPartNode()
        {
            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(Session["LoadedDayPartsXml"].ToString());
            XmlElement oRoot = oDoc.DocumentElement;

            //detail element
            XmlElement oDayPartElem = oDoc.CreateElement("DAYPART");
            XmlAttribute oDayPartName = oDoc.CreateAttribute("name");
            XmlAttribute oMondayStart = oDoc.CreateAttribute("mondaystart");
            XmlAttribute oMondayStop = oDoc.CreateAttribute("mondaystop");
            XmlAttribute oTuesdayStart = oDoc.CreateAttribute("tuesdaystart");
            XmlAttribute oTuesdayStop = oDoc.CreateAttribute("tuesdaystop");
            XmlAttribute oWednesdayStart = oDoc.CreateAttribute("wednesdaystart");
            XmlAttribute oWednesdayStop = oDoc.CreateAttribute("wednesdaystop");
            XmlAttribute oThursdayStart = oDoc.CreateAttribute("thursdaystart");
            XmlAttribute oThursdayStop = oDoc.CreateAttribute("thursdaystop");
            XmlAttribute oFridayStart = oDoc.CreateAttribute("fridaystart");
            XmlAttribute oFridayStop = oDoc.CreateAttribute("fridaystop");
            XmlAttribute oSaturdayStart = oDoc.CreateAttribute("saturdaystart");
            XmlAttribute oSaturdayStop = oDoc.CreateAttribute("saturdaystop");
            XmlAttribute oSundayStart = oDoc.CreateAttribute("sundaystart");
            XmlAttribute oSundayStop = oDoc.CreateAttribute("sundaystop");
            oDayPartName.Value = String.Empty;
            oMondayStart.Value = String.Empty;
            oMondayStop.Value = String.Empty;
            oTuesdayStart.Value = String.Empty;
            oTuesdayStop.Value = String.Empty;
            oWednesdayStart.Value = String.Empty;
            oWednesdayStop.Value = String.Empty;
            oThursdayStart.Value = String.Empty;
            oThursdayStop.Value = String.Empty;
            oFridayStart.Value = String.Empty;
            oFridayStop.Value = String.Empty;
            oSaturdayStart.Value = String.Empty;
            oSaturdayStop.Value = String.Empty;
            oSundayStart.Value = String.Empty;
            oSundayStop.Value = String.Empty;
            oDayPartElem.Attributes.Append(oDayPartName);
            oDayPartElem.Attributes.Append(oMondayStart);
            oDayPartElem.Attributes.Append(oMondayStop);
            oDayPartElem.Attributes.Append(oTuesdayStart);
            oDayPartElem.Attributes.Append(oTuesdayStop);
            oDayPartElem.Attributes.Append(oWednesdayStart);
            oDayPartElem.Attributes.Append(oWednesdayStop);
            oDayPartElem.Attributes.Append(oThursdayStart);
            oDayPartElem.Attributes.Append(oThursdayStop);
            oDayPartElem.Attributes.Append(oFridayStart);
            oDayPartElem.Attributes.Append(oFridayStop);
            oDayPartElem.Attributes.Append(oSaturdayStart);
            oDayPartElem.Attributes.Append(oSaturdayStop);
            oDayPartElem.Attributes.Append(oSundayStart);
            oDayPartElem.Attributes.Append(oSundayStop);

            XmlNode oNode = (XmlNode)oDayPartElem;

            return oNode;
        }

        private void LoadEditor()
        {
            try
            {
                XmlNode oNode;
                oNode = (XmlNode)Session["daypartNode"];

                txtDayPartName.Text = GetAttributeValue(oNode, "name");
                string startText = GetAttributeValue(oNode, "start");
                string endText = GetAttributeValue(oNode, "end");
                if (!string.IsNullOrWhiteSpace(startText))
                {
                    dtpDayPartStart.SelectedDate = DateTime.Parse(startText);
                }
                else
                {
                    dtpDayPartStart.Clear();
                }
                if (!string.IsNullOrWhiteSpace(endText))
                {
                    dtpDayPartEnd.SelectedDate = DateTime.Parse(endText);
                } 
                else
                {
                    dtpDayPartEnd.Clear();
                }

                string[] weekday = new string[7];
                weekday[0] = "Monday";
                weekday[1] = "Tuesday";
                weekday[2] = "Wednesday";
                weekday[3] = "Thursday";
                weekday[4] = "Friday";
                weekday[5] = "Saturday";
                weekday[6] = "Sunday";

                string sTime = String.Empty;
                string sHour = String.Empty;
                string sMinute = String.Empty;
                string sStart = String.Empty;
                string sStop = String.Empty;

                for (int i = 0; i < 7; i++)
                {
                    TextBox txtStart = (TextBox)pnlEditor.FindControl("txt" + weekday[i] + "Start");
                    DropDownList ddlStartAmPm = (DropDownList)pnlEditor.FindControl("ddl" + weekday[i] + "StartAmPm");
                    TextBox txtStop = (TextBox)pnlEditor.FindControl("txt" + weekday[i] + "End");
                    DropDownList ddlStopAmPm = (DropDownList)pnlEditor.FindControl("ddl" + weekday[i] + "EndAmPm");

                    //start time
                    sTime = GetAttributeValue(oNode, weekday[i].ToLower() + "start");
                    sTime = sTime.PadLeft(4, '0');



                    if (sTime != String.Empty)
                    {
                        if (sTime != "0")
                        {
                            try
                            {
                                sHour = sTime.Substring(0, 2);
                                sMinute = sTime.Substring(2, 2);
                            }
                            catch (Exception)
                            {
                            }

                            if (Convert.ToInt32(sHour) > 12)
                            {
                                ddlStartAmPm.SelectedValue = "PM";
                                sHour = Convert.ToString(Convert.ToInt32(sHour) - 12);
                            }
                            else if (Convert.ToInt32(sHour) == 12)
                            {
                                ddlStartAmPm.SelectedValue = "PM";
                            }
                            else
                            {
                                ddlStartAmPm.SelectedValue = "AM";
                                sHour = Convert.ToString(Convert.ToInt32(sHour));
                            }
                            if (sHour == "0" || sHour == "00")
                            {
                                sHour = "12";
                            }
                        }
                        else
                        {
                            ddlStartAmPm.SelectedValue = "AM";
                            sHour = "12";
                            sMinute = "00";
                        }
                        txtStart.Text = sHour + ":" + sMinute;
                    }
                    else
                    {
                        ddlStartAmPm.SelectedValue = "AM";
                        txtStart.Text = String.Empty;
                    }

                    //stop time
                    sTime = GetAttributeValue(oNode, weekday[i].ToLower() + "stop");
                    sTime = sTime.PadLeft(4, '0');


                    if (sTime != String.Empty)
                    {
                        if (sTime != "0")
                        {
                            try
                            {
                                sHour = sTime.Substring(0, 2);
                                sMinute = sTime.Substring(2, 2);
                            }
                            catch (Exception)
                            {
                            }

                            if (Convert.ToInt32(sHour) > 12)
                            {
                                ddlStopAmPm.SelectedValue = "PM";
                                sHour = Convert.ToString(Convert.ToInt32(sHour) - 12);
                            }
                            else if (Convert.ToInt32(sHour) == 12)
                            {
                                ddlStopAmPm.SelectedValue = "PM";
                            }
                            else
                            {
                                ddlStopAmPm.SelectedValue = "AM";
                                sHour = Convert.ToString(Convert.ToInt32(sHour));
                            }
                            if (sHour == "0" || sHour == "00")
                            {
                                sHour = "12";
                            }
                        }
                        else
                        {
                            ddlStopAmPm.SelectedValue = "AM";
                            sHour = "12";
                            sMinute = "00";
                        }
                        txtStop.Text = sHour + ":" + sMinute;
                    }
                    else
                    {
                        ddlStopAmPm.SelectedValue = "PM";
                        txtStop.Text = String.Empty;
                    }
                }
            }
            catch (Exception)
            {
                HandlePanel(pnlList);
            }

            SetPrevNextStateForDayParts();
        }

        private string GetAttributeValue(XmlNode selectedNode, string selectedAttribute)
        {
            string attribute = String.Empty;
            if (selectedNode != null)
            {
                if (selectedNode.Attributes[selectedAttribute] != null)
                {
                    attribute = selectedNode.Attributes[selectedAttribute].Value;
                }
            }
            return attribute;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Session["LoadedDayPartsXml"] = Session["SavedDayPartsXml"];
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

            CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true, false);
            Response.Redirect("~/Web/MenuManagement/Publish.aspx");
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            if (SaveDayPart())
            {
                HandlePanel(pnlList);
            }

            dgDayparts2.DataBind();
        }

        private Int32 DayPartCount(string daypartName)
        {
            try
            {
                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(Session["LoadedDayPartsXml"].ToString());
                XmlElement oRoot = oDoc.DocumentElement;
                XmlNodeList oNodeList = oRoot.SelectNodes("//DAYPART[@name='" + daypartName + "']");
                return oNodeList.Count;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Creates a list of all dayparts avaialeble, so are accessible via index
        /// </summary>
        /// <returns></returns>

        private List<string> GetDayPartList()
        {
            try
            {
                List<string> dlist = new List<string>();
                XmlDocument doc = new XmlDocument();

                doc.LoadXml(Session["LoadedDayPartsXml"].ToString());
                XmlElement root = doc.DocumentElement;
                XmlNodeList list = root.SelectNodes("/DAYPARTS/DAYPART");
                foreach (XmlNode node in list)
                {
                    String name = node.Attributes["name"].Value;
                    dlist.Add(name);
                }

                return dlist;
            }
            catch
            {
                return null;
            }
        }


        private bool SaveDayPart()
        {
            lblError.Text = "";
            txtDayPartName.Text = txtDayPartName.Text.Trim();

            if (!Page.IsValid)
            {
                return false;
            }
            
            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(Session["LoadedDayPartsXml"].ToString());

            XmlElement daypartXml = (XmlElement)Session["daypartNode"];
            string oldName = daypartXml.GetAttribute("name");

            if (oldName != txtDayPartName.Text)
            {
                //make sure the new name doesn't alrady exist
                XmlElement otherDaypartXml = (XmlElement)oDoc.DocumentElement.SelectSingleNode("./DAYPART[@name = '" + txtDayPartName.Text + "']");
                if (otherDaypartXml != null)
                {
                    AddNotificationError("Day part name already in use. Use different name.");
                    return false;
                }
            }

            if (dtpDayPartStart.SelectedDate != null &&
                dtpDayPartEnd.SelectedDate != null)
            {
                if (dtpDayPartEnd.SelectedDate.Value < dtpDayPartStart.SelectedDate.Value)
                {
                    AddNotificationError("If start and end date are both used, the start date must be before the end date.");
                    return false;
                }
            }
            
            if (dtpDayPartStart.SelectedDate != null)
            {
                daypartXml.SetAttribute("start", dtpDayPartStart.SelectedDate.Value.ToString("yyyy-MM-dd HH:mm"));
            }
            else
            {
                daypartXml.RemoveAttribute("start");
            }

            if (dtpDayPartEnd.SelectedDate != null)
            {
                daypartXml.SetAttribute("end", dtpDayPartEnd.SelectedDate.Value.ToString("yyyy-MM-dd HH:mm"));
            }
            else
            {
                daypartXml.RemoveAttribute("end");
            }

            string[] weekday = new string[7];
            weekday[0] = "Monday";
            weekday[1] = "Tuesday";
            weekday[2] = "Wednesday";
            weekday[3] = "Thursday";
            weekday[4] = "Friday";
            weekday[5] = "Saturday";
            weekday[6] = "Sunday";

            int iSeperator;
            string sHour;
            string sMinute;
            string sStart;
            string sStop;

            for (int i = 0; i < 7; i++)
            {
                TextBox txtStart = (TextBox)pnlEditor.FindControl("txt" + weekday[i] + "Start");
                DropDownList ddlStartAmPm = (DropDownList)pnlEditor.FindControl("ddl" + weekday[i] + "StartAmPm");
                TextBox txtStop = (TextBox)pnlEditor.FindControl("txt" + weekday[i] + "End");
                DropDownList ddlStopAmPm = (DropDownList)pnlEditor.FindControl("ddl" + weekday[i] + "EndAmPm");
                if (txtStart.Text != String.Empty && txtStop.Text != String.Empty)
                {
                    //start time
                    iSeperator = txtStart.Text.IndexOf(":");
                    sHour = txtStart.Text.Substring(0, iSeperator);
                    sMinute = txtStart.Text.Substring(iSeperator + 1, 2);
                    if (ddlStartAmPm.SelectedValue == "AM")
                    {
                        if (sHour == "12")
                        {
                            sHour = "00";
                        }
                        else if (sHour.Length == 1)
                        {
                            sHour = "0" + sHour;
                        }
                    }
                    else
                    {
                        if (sHour != "12")
                        {
                            sHour = Convert.ToString(Convert.ToInt32(sHour) + 12);
                        }
                    }
                    sStart = sHour + sMinute;

                    if (sStart == "0000")
                    {
                        sStart = "0";
                    }

                    //stop time
                    iSeperator = txtStop.Text.IndexOf(":");
                    sHour = txtStop.Text.Substring(0, iSeperator);
                    sMinute = txtStop.Text.Substring(iSeperator + 1, 2);
                    if (ddlStopAmPm.SelectedValue == "AM")
                    {
                        if (sHour == "12")
                        {
                            sHour = "00";
                        }
                        else if (sHour.Length == 1)
                        {
                            sHour = "0" + sHour;
                        }
                    }
                    else
                    {
                        if (sHour != "12")
                        {
                            sHour = Convert.ToString(Convert.ToInt32(sHour) + 12);
                        }
                    }
                    sStop = sHour + sMinute;

                    if (sStop == "0000")
                    {
                        sStop = "0";
                    }

                    if (Convert.ToInt32(sStart) > Convert.ToInt32(sStop))
                    {
                        //report error
                        lblError.Text = "Start time cannot be greater then stop time.";
                        return false;
                    }
                    else
                    {
                        daypartXml.Attributes[weekday[i].ToLower() + "start"].Value = sStart;
                        daypartXml.Attributes[weekday[i].ToLower() + "stop"].Value = sStop;
                    }
                }
                else if (txtStart.Text == String.Empty && txtStop.Text == String.Empty)
                {
                    daypartXml.Attributes[weekday[i].ToLower() + "start"].Value = "";
                    daypartXml.Attributes[weekday[i].ToLower() + "stop"].Value = "";
                }
                else
                {
                    //report error
                    lblError.Text = "Start time and stop time are both required to enable a day.";
                    return false;
                }
            }

            daypartXml.Attributes["name"].Value = txtDayPartName.Text;
            Session["daypartNode"] = daypartXml;

            if (Session["daypartNode"] != null)
            {
                oDoc.LoadXml(Session["LoadedDayPartsXml"].ToString());
                XmlElement oRoot = oDoc.DocumentElement;

                if (ViewState["daypartName"] != null)
                {
                    XmlNode oldNode = oRoot.SelectSingleNode("/DAYPARTS/DAYPART[@name='" + ViewState["daypartName"].ToString() + "']");
                    if (oldNode != null)
                    {
                        XmlNode newNode = oDoc.ImportNode((XmlNode)Session["daypartNode"], true);
                        oRoot.ReplaceChild(newNode, oldNode);
                    }
                }
                else
                {
                    XmlNode newNode = oDoc.ImportNode((XmlNode)Session["dayPartNode"], true);
                    oRoot.AppendChild(newNode);
                }

                Session["LoadedDayPartsXml"] = oDoc.OuterXml;

                if (ViewState["daypartName"] != null)
                {
                    UpdateDayparts(ViewState["daypartName"].ToString(), daypartXml.GetAttribute("name"));
                }
            }

            ViewState["daypartName"] = txtDayPartName.Text;

            return true;
        }

        private void UpdateDayparts(string oldName, string newName)
        {
            if (oldName == newName)
            {
                return;
            }

            //change all menu nodes with day part 
            XmlDocument oMenusDocument = new XmlDocument();
            oMenusDocument.LoadXml(Session["LoadedMenusXml"].ToString());
            XmlElement oMenusRoot = oMenusDocument.DocumentElement;
            XmlNodeList oMenuDayParts = oMenusRoot.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@daypart='" + oldName + "']");
            if (oMenuDayParts.Count > 0)
            {
                foreach (XmlNode oMenuDayPart in oMenuDayParts)
                {
                    oMenuDayPart.Attributes["daypart"].Value = newName;
                }
                Session["LoadedMenusXml"] = oMenusDocument.OuterXml;
                Session["LoadedMenusXml_Doc"] = null;
            }

            if (Session["LoadedEOSMenusXml"] != null && Session["LoadedEOSMenusXml"].ToString().Length > 1)
            {
                XmlDocument eosDoc = new XmlDocument();
                eosDoc.LoadXml(Session["LoadedEOSMenusXml"].ToString());
                XmlNodeList eosDayparts = eosDoc.DocumentElement.SelectNodes("/MENUS/MENU/MENUITEM/child::*[@daypart='" + oldName + "']");
                if (eosDayparts.Count > 0)
                {
                    foreach (XmlNode daypart in eosDayparts)
                    {
                        daypart.Attributes["daypart"].Value = newName;
                    }
                    Session["LoadedEOSMenusXml"] = eosDoc.OuterXml;
                    Session["LoadedEOSMenusXml_Doc"] = null;
                }
            }

            if (Session["LoadedMenuBoardsXml"] != null && Session["LoadedMenuBoardsXml"].ToString().Length > 1)
            {
                XmlDocument mbDoc = new XmlDocument();
                mbDoc.LoadXml(Session["LoadedMenuBoardsXml"].ToString());
                XmlNodeList mbDayparts = mbDoc.DocumentElement.SelectNodes("/MENUBOARDS/MENUBOARD[@daypart='" + oldName + "']");
                if (mbDayparts.Count > 0)
                {
                    foreach (XmlNode daypart in mbDayparts)
                    {
                        daypart.Attributes["daypart"].Value = newName;
                    }
                    Session["LoadedMenuBoardsXml"] = mbDoc.OuterXml;
                    Session["LoadedMenuBoardsXml_Doc"] = null;
                }
            }

            if (Session["LoadedDDMDXml"] != null && Session["LoadedDDMDXml"].ToString().Length > 1)
            {
                XmlDocument ddmdDoc = new XmlDocument();
                ddmdDoc.LoadXml(Session["LoadedDDMDXml"].ToString());
                XmlNodeList ddmdDayparts = ddmdDoc.DocumentElement.SelectNodes("/DISPLAYS/DISPLAY[@daypart='" + oldName + "']");
                if (ddmdDayparts.Count > 0)
                {
                    foreach (XmlNode daypart in ddmdDayparts)
                    {
                        daypart.Attributes["daypart"].Value = newName;
                    }
                    Session["LoadedDDMDXml"] = ddmdDoc.OuterXml;
                }
            }

            //change all item nodes with day part 
            foreach (OrderProcess.Item.Item item in CurrentMenuValues.CurrentOrderProcess.Items.Values)
            {
                if (item.DayPart == ViewState["daypartName"].ToString())
                {
                    item.DayPart = newName;
                    CurrentMenuValues.CurrentOrderProcess.TrackChangedItem(item);
                }
            }

            XmlDocument oItemsDocument = new XmlDocument();
            oItemsDocument.LoadXml(Session["LoadedItemsXml"].ToString());
            XmlElement oItemsRoot = oItemsDocument.DocumentElement;
            XmlNodeList oItemDayParts = oItemsRoot.SelectNodes("/ITEMS/ITEM/child::*[@daypart='" + oldName + "']");
            if (oItemDayParts.Count > 0)
            {
                foreach (XmlNode oItemDayPart in oItemDayParts)
                {
                    oItemDayPart.Attributes["daypart"].Value = newName;
                }

                CurrentMenuValues.SaveItemsXml(oItemsDocument);
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            HandlePanel(pnlList);
        }


        private Boolean ExistsInMenu(string daypartName)
        {
            try
            {
                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(Session["LoadedMenusXml"].ToString());
                Session["LoadedMenusXml_Doc"] = null;
                XmlElement oRoot = oDoc.DocumentElement;
                XmlNode oNode = oRoot.SelectSingleNode("//MENUITEM/child::*[@daypart='" + daypartName + "']");
                if (oNode == null)
                    return false;
                else
                    return true;
            }
            catch
            {
                return false;
            }
        }

        private Boolean ExistsInItems(string daypartName)
        {
            try
            {
                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(Session["LoadedItemsXml"].ToString());
                XmlElement oRoot = oDoc.DocumentElement;
                XmlNode oNode = oRoot.SelectSingleNode("//ITEM/child::*[@daypart='" + daypartName + "']");
                if (oNode == null)
                    return false;
                else
                    return true;
            }
            catch
            {
                return false;
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.MenuManagement_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            btnSave.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
            btnPublish.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
        }


        protected void btnPreview_Click(object sender, EventArgs e)
        {
            Common.API.Locations loc = Common.API.Locations.GetLocation(Session["LocationId"].ToString());
            Preview.Utility.SetCurrentPreviewSettings(loc.CompanyIdentifier, loc.Theme.ThemeName, loc.LocationIdentifier);
            ClientScript.RegisterStartupScript(this.GetType(), "ShowPreview", "PreviewMenu();", true);
        }

        protected void dgDayparts2_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "EditDayPart":
                    ViewState["daypartName"] = e.CommandArgument.ToString();
                    HandlePanel(pnlEditor);
                    PopulateNode();
                    LoadEditor();
                    break;
                case "DeleteDayPart":
                    ViewState["daypartName"] = e.CommandArgument.ToString();
                    DeleteDayPart(e.CommandArgument.ToString());
                    break;
            }
        }

        protected void dgDayparts2_PreRender(object sender, EventArgs e)
        {
            foreach (GridDataItem oRow in dgDayparts2.Items)
            {
                if (oRow.ItemType == GridItemType.Item || oRow.ItemType == GridItemType.AlternatingItem)
                {
                    //enable or disable remove button
                    ImageButton oLinkButton = (ImageButton)oRow.FindControl("lnkDayPartDelete");
                    if (ExistsInMenu(oLinkButton.CommandArgument) || ExistsInItems(oLinkButton.CommandArgument))
                    {
                        oLinkButton.Enabled = false;
                        oLinkButton.Visible = false;
                    }
                    else
                    {
                        oLinkButton.Enabled = true;
                        oLinkButton.Visible = true;
                        oLinkButton.OnClientClick = "return confirm('Are you sure you want to delete this day part?');";
                    }
                }
            }
        }


        private int GetdayPartId(List<string> list, string name)
        {
            int dayPartId = 0;
            int index = 0;
            foreach (string day in list)
            {
                if (list[index] == name)
                {
                    dayPartId = index;
                    break;
                }
                else
                {
                    index++;
                }
            }
            return dayPartId;
        }



        protected void btnDayPartPrev_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveDayPart())
                {
                    List<string> dayPartList = GetDayPartList();
                    string name = (ViewState["daypartName"].ToString());
                    int dayPartId = GetdayPartId(dayPartList, name);
                    //move to the Previous record .
                    if (dayPartId > 0)
                    {
                        dayPartId--;
                    }

                    ViewState["daypartName"] = dayPartList[dayPartId];
                    Session["daypartName"] = dayPartList[dayPartId];

                    HandlePanel(pnlEditor);
                    PopulateNode();
                    LoadEditor();
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }



        protected void btnDayPartNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveDayPart())
                {
                    List<string> dayPartList = GetDayPartList();
                    string name = (ViewState["daypartName"].ToString());
                    int dayPartId = GetdayPartId(dayPartList, name);
                    //move to the next record .
                    if (dayPartId < dayPartList.Count)
                    {
                        dayPartId++;
                    }
                    ViewState["daypartName"] = dayPartList[dayPartId];
                    Session["dayPartName"] = dayPartList[dayPartId];
                    HandlePanel(pnlEditor);
                    PopulateNode();
                    LoadEditor();
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void SetPrevNextStateForDayParts()
        {
            try
            {
                if (ViewState["daypartName"] == null || ViewState["daypartName"].ToString().Length == 0)
                {
                    btnDayPartPrev.Visible = false;
                    btnDayPartNext.Visible = false;
                    lblDayPartPageNumber.Visible = false;
                }
                else
                {
                    lblDayPartPageNumber.Visible = true;
                    List<string> dayPartList = GetDayPartList();
                    string name = (ViewState["daypartName"].ToString());
                    int dayPartId = GetdayPartId(dayPartList, name);
                    dayPartId++;
                    btnDayPartPrev.Enabled = (dayPartId > 1);
                    btnDayPartNext.Enabled = (dayPartId < dayPartList.Count);
                    lblDayPartPageNumber.Text = dayPartId + " of " + dayPartList.Count;
                }
            }
            catch (Exception ex)
            {
                btnDayPartPrev.Visible = false;
                btnDayPartNext.Visible = false;
                lblDayPartPageNumber.Visible = false;

                HandleException(ex);
            }
        }
    }
}
