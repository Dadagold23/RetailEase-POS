using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using System.Xml.Linq;
using System.Xml;
using System.Data;

namespace NEXTEP.Gateway.Web.PromotionManagement
{
    public partial class DiscountEdit : BasePage
    {
        public Guid discountID
        { get; set; }

        public XmlElement Discount
        { get; set; }

        public struct DiscountItemGridStruct
        {
            public String ID { get; set;}
            public String Text { get; set; }
        }

        public struct DiscountRoleGridStruct
        {
            public String ID { get; set; }
            public String Text { get; set; }
        }

        protected List<DiscountRoleGridStruct> _discountRoles;
        protected List<DiscountItemGridStruct> _discountedItems;
        protected Dictionary<String, String> _itemList;
        protected List<String> _languageList;
        protected Dictionary<String, String> _roleList;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Discount_ItemList"] != null)
            {
                _itemList = (Dictionary<String, String>)Session["Discount_ItemList"];
            }
            if (Session["Discount_RoleList"] != null)
            {
                _roleList = (Dictionary<String, String>)Session["Discount_RoleList"];
            }
            if (Session["Discount_DiscountedItems"] != null)
            {
                _discountedItems = (List<DiscountItemGridStruct>)Session["Discount_DiscountedItems"];
            }
            if (Session["Discount_DiscountRoles"] != null)
            {
                _discountRoles = (List<DiscountRoleGridStruct>)Session["Discount_DiscountRoles"];
            }
            if (Session["Discount_Discount"] != null)
            {
                Discount = (XmlElement)Session["Discount_Discount"];
            }
            if (!IsPostBack)
            {
                NEXTEP.Gateway.Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, CurrentLocation);
                XmlDocument systemXml = config.Get();
                _languageList = new List<string>();
                string selectedLanguage = string.Empty;
                foreach(XmlElement language in systemXml.SelectSingleNode("SYSTEM").SelectNodes("LANGUAGE"))
                {
                    _languageList.Add(language.GetAttribute("name"));
                    if (language.GetAttribute("active") == "true")
                    {
                        selectedLanguage = language.GetAttribute("name");
                    }
                }

                _discountedItems = new List<DiscountItemGridStruct>();
                Session["Discount_DiscountedItems"] = _discountedItems;
                _discountRoles = new List<DiscountRoleGridStruct>();
                Session["Discount_DiscountRoles"] = _discountRoles;
                

                _roleList = new Dictionary<string, string>();
                System.Data.DataTable roles = EmployeeRole.GetRolesForLocation(CurrentCompany.CompanyId, CurrentLocation.LocationIdentifier).Tables[0];
                foreach (System.Data.DataRow roleRow in roles.Rows)
                {
                    _roleList.Add(roleRow.ItemArray[1].ToString(),roleRow.ItemArray[0].ToString());
                }
                Session["Discount_RoleList"] = _roleList;

                discountID = (Guid)Session["discountEditId"];
                XmlElement discountsElement = ((XmlDocument)Session["discountsXML"]).DocumentElement;
                bool newElement = true;
                foreach (XmlElement element in discountsElement.SelectNodes("DISCOUNT"))
                {
                    if (new Guid(element.GetAttribute("ID")) == discountID)
                    {
                        newElement = false;
                        Discount = element;
                        break;
                    }
                }
                if (newElement)
                {
                    Discount = discountsElement.OwnerDocument.CreateElement("DISCOUNT");
                    Discount.SetAttribute("ID", ID.ToString());
                }
                Session["Discount_Discount"] = Discount;
                //bind data to the controls.
                try
                {
                    chkItemLevelDiscounts.Checked = (Discount.GetAttribute("allowitem") != "false");
                    if(chkItemLevelDiscounts.Checked)
                    {
                        ddlRangeUsage.Items.Add(new ListItem("Item", "2"));
                    }
                    tabSelectedItems.Visible = chkItemLevelDiscounts.Checked;

                    txtName.Text = Discount.GetAttribute("name").Trim();
                    txtValue.Text = Discount.GetAttribute("value").Trim();
                    txtPromoCode.Text = Discount.GetAttribute("promocode");
                    if (!String.IsNullOrEmpty(Discount.GetAttribute("promoexclusive")))
                    {
                        chkPromoNotCombined.Checked = String.Equals(Discount.GetAttribute("promoexclusive").ToLower(), "true");
                    }

                    if(!String.IsNullOrEmpty(Discount.GetAttribute("istaxexempt")))
                    {
                        chkTaxExempt.Checked = String.Equals(Discount.GetAttribute("istaxexempt").ToLower(), "true");
                    }
                    ddlType.SelectedValue = Discount.GetAttribute("type");

                    if (!String.IsNullOrEmpty(Discount.GetAttribute("rangeusage")))
                    {
                        ListItem selectedItem = ddlRangeUsage.Items.FindByText(Discount.GetAttribute("rangeusage"));
                        ddlRangeUsage.SelectedValue = selectedItem.Value;
                    }

                    if (!String.IsNullOrEmpty(Discount.GetAttribute("rangefrom")))
                    {
                        txtFromRange.Text = Discount.GetAttribute("rangefrom");
                    }

                    if (!String.IsNullOrEmpty(Discount.GetAttribute("rangeto")))
                    {
                        txtToRange.Text = Discount.GetAttribute("rangeto");
                    }

                    DataTable locationMenuIds = Common.API.MenuManagement.GetLocationMenuIdsForLocation(CurrentCompany, LocationId);

                    pnlMenuDiscountMenus.Visible = false;

                    foreach (DataRow dr in locationMenuIds.Rows)
                    {
                        string locationMenuId = dr["LocationMenuId"].ToString();

                        Common.API.MenuManagement mm = new Common.API.MenuManagement(CurrentCompany, LocationId, locationMenuId, Common.API.MenuManagement.MenuManagementSource.LastPublished);

                        XmlDocument fullMenusXml = new XmlDocument();
                        fullMenusXml.LoadXml(mm.MenusXml);

                        XmlNodeList menusXml = fullMenusXml.SelectNodes("//MENU");

                        foreach (XmlElement menuXml in menusXml)
                        {
                            XmlNodeList menuButtonsXml = menuXml.SelectNodes("./MENUITEM/MENUBUTTON");

                            foreach (XmlElement menuButtonXml in menuButtonsXml)
                            {
                                string discountid = menuButtonXml.GetAttribute("discountid");

                                if (discountid == discountID.ToString())
                                {
                                    pnlMenuDiscountMenus.Visible = true;
                                    if (lblMenuDiscountMenuPath.Text == "")
                                    {
                                        lblMenuDiscountMenuPath.Text += menuXml.GetAttribute("title");
                                    }
                                    else
                                    {
                                        lblMenuDiscountMenuPath.Text += " | " + menuXml.GetAttribute("title");
                                    }
                                    break;
                                }
                            }
                        }
                    }

                    ddlText.DataSource = _languageList;
                    ddlText.DataBind();
                    XmlElement receiptTextNode = (XmlElement)Discount.SelectSingleNode("RECEIPTTEXT");
                    if (receiptTextNode != null)
                    {
                        ddlText.SelectedValue = receiptTextNode.GetAttribute("languageid");
                        txtText.Text = receiptTextNode.GetAttribute("text");
                    }
                    List<string> itemListKeys = _itemList.Values.ToList();
                    itemListKeys.Sort();
                    lbAvailableItems.DataSource = _itemList.OrderBy(x => x.Value);
                    lbAvailableItems.DataTextField = "Value";
                    lbAvailableItems.DataValueField = "Key";
                    lbAvailableItems.DataBind();

                    List<string> roleListKeys = _roleList.Keys.ToList();
                    roleListKeys.Sort();
                    DropDownListRoles.DataSource = roleListKeys;
                    DropDownListRoles.DataBind();

                    foreach (XmlElement item in Discount.SelectNodes("ITEM"))
                    {
                        DiscountItemGridStruct newItem = new DiscountItemGridStruct();
                        newItem.ID = item.GetAttribute("posid");
                        string text = "";
                        if (!_itemList.ContainsKey(newItem.ID))
                        {
                            Logger.Publish(Log.LogLevel.Informational, "Item with POSID: " + newItem.ID + " no longer exists, removing it from discount list");
                            continue;
                        }

                        newItem.Text = _itemList[newItem.ID]; 
                        _discountedItems.Add(newItem);
                    }
                    _discountedItems = _discountedItems.OrderBy(x => x.Text).ToList();
                    lbSelectedItems.DataSource = GetSelectedItems();
                    lbSelectedItems.DataTextField = "Value";
                    lbSelectedItems.DataValueField = "Key";
                    lbSelectedItems.DataBind();
                    RemoveSelectedItemsFromAvailableItems();

                    Session["Discount_DiscountedItems"] = _discountedItems;

                    foreach (XmlElement role in Discount.SelectNodes("ROLE"))
                    {

                        DiscountRoleGridStruct newRole = new DiscountRoleGridStruct();
                        newRole.Text = role.GetAttribute("name");
                        newRole.ID = role.GetAttribute("id");
                        _discountRoles.Add(newRole);
                    }
                    _discountRoles.Sort();
                    RadGridRoles.DataSource = _discountRoles;
                    RadGridRoles.DataBind();
                    Session["Discount_DiscountRoles"] = _discountRoles;

                }
                catch (Exception ex)
                {
                    Logger.Publish(Log.LogLevel.Informational, "Exception in discount edit page load");
                    Logger.Publish(ex);
                }
            }
        }

        private void RemoveSelectedItemsFromAvailableItems()
        {
            foreach (ListItem item in lbSelectedItems.Items)
            {
                lbAvailableItems.Items.Remove(item);
            }
        }

        private Dictionary<string, string> GetSelectedItems()
        {
            Dictionary<string, string> selected = new Dictionary<string, string>();

            _discountedItems.ForEach(x =>
            {
                selected.Add(x.ID, x.Text);
            });

            return selected;
        }

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Promotions_Discounts; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //no read only view so move along...
        }

        #endregion


        protected void okButton_Click(object sender, EventArgs e)
        {
            discountID = (Guid)Session["discountEditId"];
            XmlElement discountsElement = ((XmlDocument)Session["discountsXML"]).DocumentElement;
            bool newElement = true;
            updateAttributes();
            foreach (XmlElement element in discountsElement.SelectNodes("DISCOUNT"))
            {
                if (new Guid(element.GetAttribute("ID")) == discountID)
                {
                    newElement = false;
                    discountsElement.ReplaceChild(element,Discount);
                    break;
                }
            }
            if (newElement)
            {
                discountsElement.AppendChild(Discount);
            }
            XmlDocument newDoc = new XmlDocument();
            newDoc.LoadXml(discountsElement.OuterXml);
            Session["discountsXML"] = newDoc;
            Response.Redirect("~/Web/PromotionManagement/Discounts.aspx");
        }

        protected void updateAttributes()
        {
            Discount.SetAttribute("name", txtName.Text);
            Discount.SetAttribute("allowitem", chkItemLevelDiscounts.Checked.ToString().ToLower());
            Discount.SetAttribute("ID", discountID.ToString());
            Discount.SetAttribute("value", txtValue.Text);
            Discount.SetAttribute("istaxexempt", chkTaxExempt.Checked.ToString().ToLower());
            Discount.SetAttribute("type", ddlType.SelectedValue);
            Discount.SetAttribute("rangeusage", ddlRangeUsage.SelectedItem.Text);
            Discount.SetAttribute("rangefrom", txtFromRange.Text.Trim());
            Discount.SetAttribute("rangeto", txtToRange.Text.Trim());
            Discount.SetAttribute("promocode", txtPromoCode.Text);
            Discount.SetAttribute("promoexclusive", chkPromoNotCombined.Checked.ToString().ToLower());
            bool newReceiptText = false;
            XmlElement receiptText = (XmlElement)Discount.SelectSingleNode("./RECEIPTTEXT[@languageid='" + ddlText.SelectedValue + "']");
            if (receiptText == null)
            {
                newReceiptText = true;
                receiptText = Discount.OwnerDocument.CreateElement("RECEIPTTEXT");
            }
            receiptText.SetAttribute("languageid", ddlText.SelectedValue);
            receiptText.SetAttribute("text", txtText.Text);
            if (newReceiptText)
            {
                Discount.AppendChild(receiptText);
            }
            foreach (XmlNode itemNode in Discount.SelectNodes("ITEM"))
            {
                Discount.RemoveChild(itemNode);
            }

            //only add specific items if item level is being used...
            if (chkItemLevelDiscounts.Checked)
            {
                foreach (DiscountItemGridStruct item in _discountedItems)
                {
                    XmlElement itemNode = Discount.OwnerDocument.CreateElement("ITEM");
                    itemNode.SetAttribute("posid", item.ID);
                    Discount.AppendChild(itemNode);
                }
            }

            foreach (XmlNode roleNode in Discount.SelectNodes("ROLE"))
            {
                Discount.RemoveChild(roleNode);
            }
            foreach (DiscountRoleGridStruct role in _discountRoles)
            {
                XmlElement roleNode = Discount.OwnerDocument.CreateElement("ROLE");
                roleNode.SetAttribute("id", role.ID);
                roleNode.SetAttribute("name", role.Text);
                Discount.AppendChild(roleNode);
            }
            Session["Discount_Discount"] = Discount;
        }

        protected void ButtonRoles_Click(object sender, EventArgs e)
        {
            //TODO - Modify for roles
            DiscountRoleGridStruct newItem = new DiscountRoleGridStruct();
            newItem.Text = DropDownListRoles.SelectedValue;
            newItem.ID = _roleList[DropDownListRoles.SelectedValue];
            foreach (DiscountRoleGridStruct item in _discountRoles)
            {
                if (item.ID == newItem.ID)
                {
                    //because there is no reason to add duplicate roles
                    return;
                }
            }
            _discountRoles.Add(newItem);
            _discountRoles.Sort(delegate(DiscountRoleGridStruct d1, DiscountRoleGridStruct d2) { return (d1.ID.CompareTo(d2.ID)); });
            RadGridRoles.DataSource = _discountRoles;
            RadGridRoles.DataBind();
            Session["Discount_DiscountRoles"] = _discountRoles;

        }

        protected void RadGridRoles_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            RadGridRoles.DataSource = _discountRoles;
        }

        protected void RadGridRoles_DeleteCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            String removeItem = (String)e.CommandArgument;
            Telerik.Web.UI.GridDataItem gridItem = e.Item as Telerik.Web.UI.GridDataItem;
            removeItem = gridItem["ID"].ID;

            foreach (DiscountRoleGridStruct item in _discountRoles)
            {
                if (item.ID == removeItem)
                {
                    _discountRoles.Remove(item);
                    break;
                }
            }
            RadGridRoles.DataSource = _discountRoles;
            RadGridRoles.DataBind();
            Session["Discount_DiscountRoles"] = _discountRoles;
        }

        protected void RadGridRoles_InsertCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        protected void RadGridRoles_CancelCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        protected void rgDeleteRole_Click(object sender, ImageClickEventArgs e)
        {
            String removeItem = ((ImageButton)sender).CommandArgument;

            foreach (DiscountRoleGridStruct item in _discountRoles)
            {
                if (item.ID == removeItem)
                {
                    _discountRoles.Remove(item);
                    break;
                }
            }
            RadGridRoles.DataSource = _discountRoles;
            RadGridRoles.DataBind();
            Session["Discount_DiscountRoles"] = _discountRoles;
        }

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedItems.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedItems.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedItems.Items.Remove(Item);
                    lbAvailableItems.Items.Insert(0, Item);
                }
            }

            SortListBoxes(lbAvailableItems);
            UpdateDiscountedItemsSelected();

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableItems.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableItems.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedItems.Items.Insert(0, Item);
                    lbAvailableItems.Items.Remove(Item);
                }
            }

            SortListBoxes(lbSelectedItems);
            UpdateDiscountedItemsSelected();
        }

        private void SortListBoxes(ListBox lb)
        {
            SortedList sl = new SortedList();

            foreach (ListItem Item in lb.Items)
            {
                sl.Add(Item.Text + "-" + Item.Value, Item);
            }

            lb.Items.Clear();

            for (int i = 0; i <= sl.Count - 1; i++)
            {
                lb.Items.Add((ListItem)sl.GetByIndex(i));
            }
        }


        private void UpdateDiscountedItemsSelected()
        {
            _discountedItems.Clear();
            foreach (ListItem item in lbSelectedItems.Items)
            {
                DiscountItemGridStruct newItem = new DiscountItemGridStruct();
                newItem.ID = item.Value;
                newItem.Text = item.Text;
                _discountedItems.Add(newItem);
            }
            Session["Discount_DiscountedItems"] = _discountedItems;
        }

        protected void chkItemLevelDiscounts_CheckedChanged(object sender, EventArgs e)
        {
            tabSelectedItems.Visible = chkItemLevelDiscounts.Checked;
            if(chkItemLevelDiscounts.Checked)
            {
                ddlRangeUsage.Items.Add(new ListItem("Item", "2"));
            }
            else
            {
                int index = ddlRangeUsage.Items.IndexOf(ddlRangeUsage.Items.FindByValue("2"));
                if (index > -1)
                {
                    ddlRangeUsage.Items.RemoveAt(index);
                }
            }
        }
    }
}