using NEXTEP.Gateway.Common.API;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class ComboEdit : System.Web.UI.UserControl
    {
        private object _dataItem = null;
        private bool _dataBindingComplete = false;
        private bool _newCombo = false;
        private bool _editingCorpCombo = false;

        private bool ComboIsCorporate()
        {
            return DataBinder.Eval(DataItem, "IsCorpCombo") != DBNull.Value && DataBinder.Eval(DataItem, "IsCorpCombo") != null;
        }

        private bool IsNotCorpComboUI()
        {
            return Request.QueryString["corp"] != "true";
        }
        private bool IsCorpComboUI()
        {
            return Request.QueryString["corp"] == "true";
        }

        private string GetCurrentLocationId()
        {
            return IsCorpComboUI() ? ((BasePage)Page).LocationId : CurrentMenuValues.LocationId;
        }

        protected override void OnInit(EventArgs e)
        {
            DataBinding += new System.EventHandler(ComboEdit_DataBinding);
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            //controls and image dropdowns loaded after DataBinding to avoid duplicate call
            if (_dataBindingComplete)
            {
                if (ComboIsCorporate())
                {
                    bool.TryParse(DataBinder.Eval(DataItem, "IsCorpCombo").ToString(), out _editingCorpCombo);
                }

                SetComboItemControls(false);

                SetImageDropDownLists();
                _dataBindingComplete = false;
            }
        }

        public object DataItem
        {
            get
            {
                return _dataItem;
            }
            set
            {
                _dataItem = value;
            }
        }

        protected void ComboEdit_DataBinding(object sender, System.EventArgs e)
        {
            _dataBindingComplete = true;
        }

        /// <summary>
        /// Set the list of combo items for new entries or making updates to existing
        /// </summary>
        /// <param name="addRow"></param>
        private void SetComboItemControls(bool addRow)
        {
            try
            {
                if (DataBinder.Eval(DataItem, "ComboDefId") == DBNull.Value)
                {
                    Combo combo = new Combo();
                    ComboItem ci = new ComboItem
                    {
                        ComboItemType = 1
                    };

                    int minComboItemCount = 2;
                    for (int i = 0; i < minComboItemCount; i++)
                    {
                        combo.items.Add(ci);
                    }

                    if (addRow == true)
                    {
                        combo.items.Add(ci);
                    }

                    rptrItems.DataSource = combo.items;
                    rptrItems.DataBind();
                }
                else
                {
                    object comboDefId = DataBinder.Eval(DataItem, "ComboDefId");

                    Combo combo = (Combo)DataItem;
                    txtComboName.Text = combo.comboName;
                    hdnComboDefId.Value = combo.comboDefId.ToString();
                    lblFullPrice.Text = Convert.ToDecimal(combo.comboPrice).ToString("C");
                    txtReceiptText.Text = combo.receiptText.ReceiptText;
                    txtMenuBoardDesc.Text = combo.menuBoardDescription.MenuBoardDesc;
                    txtMenuBoardText.Text = combo.menuBoardText.MenuBoardText;

                    // set the dropdownlist to the current daypart value if applicable
                    if (combo.detail.DayPart != null && combo.detail.DayPart != string.Empty)
                    {
                        ddlDayPart.SelectedValue = combo.detail.DayPart;
                    }

                    if (addRow == true)
                    {
                        ComboItem ci = new ComboItem
                        {
                            ComboItemType = 1
                        };

                        combo.items.Add(ci);
                    }

                    if (IsNotCorpComboUI() && _editingCorpCombo)
                    {
                        btnSave.Visible = false;
                    }

                    rptrItems.DataSource = combo.items;
                    rptrItems.DataBind();

                    if (comboDefId != DBNull.Value && _newCombo == false)
                    {
                        ViewState["comboDefId"] = Guid.Parse(comboDefId.ToString());
                        btnSave.CommandName = "Update";
                    }
                    else
                    {
                        btnSave.CommandName = "PerformInsert";
                    }
                }

                // hide the delete option if list has a minimum of two items
                if (rptrItems.Items.Count <= 2)
                {
                    foreach (RepeaterItem item in rptrItems.Items)
                    {
                        LinkButton lnkDelete = (LinkButton)item.FindControl("lnkDelete");
                        lnkDelete.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        /// <summary>
        /// Load the image dropdowns
        /// </summary>
        private void SetImageDropDownLists()
        {
            try
            {
                Combo combo = new Combo();
                if (DataBinder.Eval(DataItem, "ComboDefId") != DBNull.Value)
                {
                    combo = (Combo)DataItem;
                }

                string imageName = "";

                if (combo.detail.Image != null && combo.detail.Image != string.Empty)
                {
                    imageName = combo.detail.Image;

                    if (!imageName.Contains("."))
                    {
                        imageName += ".swf";
                    }
                }
                else
                {
                    imageName = "empty.swf";
                }

                LoadImages(ddlImage, imageName.ToLower().StartsWith("shared"), false);

                ListItem itmImage = ddlImage.Items.FindByValue(imageName);
                SelectItemOrEmpty(ddlImage, itmImage);
                SetPreviewImageName(imageName);

                string menuImage = "";
                if (combo.detail.MenuBoardImage != null && combo.detail.MenuBoardImage != string.Empty)
                {
                    menuImage = combo.detail.MenuBoardImage;

                    if (!menuImage.Contains("."))
                    {
                        menuImage += ".swf";
                    }
                }
                else
                {
                    menuImage = string.Empty;
                }

                LoadImages(ddlMenuBoardImage, menuImage.ToLower().StartsWith("shared"), true);

                itmImage = ddlMenuBoardImage.Items.FindByValue(menuImage);
                SelectItemOrEmpty(ddlMenuBoardImage, itmImage);
                SetPreviewImageName2(menuImage);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public Guid ComboDefId
        {
            get
            {
                return Guid.Parse(ViewState["ComboDefId"].ToString());
            }
        }

        protected void ddlMenuBoardImage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMenuBoardImage.SelectedItem.Value == "-1")
            {
                LoadImages(ddlMenuBoardImage, (ddlMenuBoardImage.SelectedItem.Text.StartsWith("View Shared")), true);
            }
            SetPreviewImageName2(ddlMenuBoardImage.Text);
        }

        protected void ddlImage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlImage.SelectedItem.Value == "-1")
            {
                LoadImages(ddlImage, (ddlImage.SelectedItem.Text.StartsWith("View Shared")), false);
            }
            SetPreviewImageName(ddlImage.Text);
        }

        protected void ddlLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlPriceLevel_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void PopulatePriceLevelsForItem(string itemValue, DropDownList ddlPriceLevel)
        {
            CurrentMenuValues.PopulatePriceLevelsForItem(itemValue, ddlPriceLevel);
            if (ddlPriceLevel.Items.Count > 0)
            {
                ddlPriceLevel.Items.Insert(0, string.Empty);
            }
        }

        /// <summary>
        /// Update the visible controls when a new filter is selected
        /// </summary>
        protected void ddlItemFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlItemFilter = (DropDownList)sender;
            RepeaterItem rptrItems = (RepeaterItem)ddlItemFilter.Parent;

            System.Web.UI.HtmlControls.HtmlGenericControl divPOSIdControls = (System.Web.UI.HtmlControls.HtmlGenericControl)rptrItems.FindControl("divPOSIdControls");
            System.Web.UI.HtmlControls.HtmlGenericControl divCategoryControls = (System.Web.UI.HtmlControls.HtmlGenericControl)rptrItems.FindControl("divCategoryControls");
            System.Web.UI.HtmlControls.HtmlGenericControl divAttributeControls = (System.Web.UI.HtmlControls.HtmlGenericControl)rptrItems.FindControl("divAttributeControls");

            switch (Convert.ToInt16(ddlItemFilter.SelectedValue))
            {
                case 1:
                    divPOSIdControls.Visible = true;
                    divCategoryControls.Visible = false;
                    divAttributeControls.Visible = false;
                    ItemPrompt ddlItems = ((Control)sender).Parent.FindControl("ddlItems") as ItemPrompt;
                    DropDownList ddlPriceLevel = ((Control)sender).Parent.FindControl("ddlPriceLevel") as DropDownList;
                    PopulatePriceLevelsForItem(ddlItems.SelectedPOSID, ddlPriceLevel);
                    break;
                case 2:
                    divPOSIdControls.Visible = false;
                    divCategoryControls.Visible = true;
                    divAttributeControls.Visible = false;
                    break;
                case 3:
                    divPOSIdControls.Visible = false;
                    divCategoryControls.Visible = false;
                    divAttributeControls.Visible = true;
                    break;
                default:
                    divPOSIdControls.Visible = true;
                    divCategoryControls.Visible = false;
                    divAttributeControls.Visible = false;
                    break;
            }

        }

        private void LoadImages(DropDownList ddl, bool shared, bool menuBoards)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = true;

            string CompanyId = ((BasePage)Page).CompanyId;

            if (shared)
            {
                ddl.Items.Add(new ListItem("View " + CurrentMenuValues.ThemeName + " Images...", "-1"));
                ddl.DataSource = Common.API.MediaManagement.GetSharedMedia(CompanyId, CurrentMenuValues.ThemeName, "Images", true);
            }
            else
            {
                ddl.Items.Add(new ListItem("View Shared Images...", "-1"));

                DataView dv = null;

                if (menuBoards)
                {
                    dv = Common.API.MediaManagement.GetMedia(CompanyId, CurrentMenuValues.ThemeName, "MenuBoardImages");
                }

                if (dv == null || dv.Count <= 0)
                {
                    dv = Common.API.MediaManagement.GetMedia(CompanyId, CurrentMenuValues.ThemeName, "Images");
                }

                ddl.DataSource = dv;
            }

            ddl.DataBind();
            if (ddl.Items.Count == 1)
            {
                ddl.Items.Add("empty.swf");
            }

            ddl.SelectedIndex = 1;
        }

        private void SetPreviewImageName(string ImageName)
        {
            if (ImageName.Length > 0)
            {
                ImagePopUpPreview1.ImageName = ImageName;
            }
        }

        private void SetPreviewImageName2(string ImageName)
        {
            if (ImageName.Length > 0)
            {
                ImagePopUpPreview2.ImageName = ImageName;
            }
        }

        private void SelectItemOrEmpty(DropDownList list, ListItem item)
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

        /// <summary>
        /// Set the Combo object based on the collection of entries in the form
        /// </summary>
        /// <returns></returns>
        public Combo GetCombo()
        {
            try
            {
                Combo combo = new Combo();
                decimal priceTotal = 0;

                combo.comboName = txtComboName.Text;
                if (hdnComboDefId.Value == null || hdnComboDefId.Value == string.Empty)
                {
                    combo.comboDefId = Guid.NewGuid();
                    _newCombo = true;
                }
                else
                {
                    combo.comboDefId = new Guid(hdnComboDefId.Value);
                    _newCombo = false;
                }
                combo.receiptText.ReceiptText = txtReceiptText.Text;
                combo.receiptText.LanguageId = ddlLanguage.SelectedValue;

                // set the details for the combo being saved
                combo.detail.DayPart = ddlDayPart.SelectedValue;
                combo.detail.Image = ddlImage.SelectedValue;
                combo.detail.MenuBoardImage = ddlMenuBoardImage.SelectedValue;

                combo.menuBoardText.MenuBoardText = txtMenuBoardText.Text;
                combo.menuBoardText.LanguageId = ddlLanguage.SelectedValue;

                combo.menuBoardDescription.MenuBoardDesc = txtMenuBoardDesc.Text;
                combo.menuBoardDescription.LanguageId = ddlLanguage.SelectedValue;

                foreach (RepeaterItem item in rptrItems.Items)
                {
                    if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                    {
                        ComboItem comboItem = new ComboItem();
                        DropDownList ddlItemFilter = (DropDownList)item.FindControl("ddlItemFilter");
                        RadNumericTextBox rnItemPrice = (RadNumericTextBox)item.FindControl("rnItemPrice");

                        int comboItemType = Convert.ToInt16(ddlItemFilter.SelectedValue);
                        comboItem.ComboItemType = comboItemType;
                        comboItem.Price = Convert.ToDecimal(rnItemPrice.Text);
                        priceTotal += comboItem.Price;

                        switch (comboItemType)
                        {
                            case 1:
                                ItemPrompt ddlItems = (ItemPrompt)item.FindControl("ddlItems");
                                DropDownList ddlPriceLevel = (DropDownList)item.FindControl("ddlPriceLevel");

                                comboItem.PosId = ddlItems.SelectedPOSID;
                                comboItem.Name = "";
                                comboItem.PriceLevel = ddlPriceLevel.SelectedValue;
                                comboItem.Category = string.Empty;
                                comboItem.Subcategory = string.Empty;
                                comboItem.ItemClassId = string.Empty;
                                comboItem.ParentItemClassId = string.Empty;
                                comboItem.AttributeName = string.Empty;
                                comboItem.AttributeValue = string.Empty;
                                break;
                            case 2:
                                comboItem.PosId = string.Empty;
                                comboItem.Name = string.Empty;
                                comboItem.PriceLevel = string.Empty;

                                DropDownList ddlCategory = (DropDownList)item.FindControl("ddlCategory");
                                DropDownList ddlSubcategory = (DropDownList)item.FindControl("ddlSubcategory");
                                if (ddlCategory != null)
                                {
                                    if (ddlSubcategory.Items.Count > 1 && ddlSubcategory.SelectedIndex != 0)
                                    {
                                        comboItem.Category = ddlCategory.SelectedItem.Text;
                                        comboItem.Subcategory = ddlSubcategory.SelectedItem.Text;
                                        comboItem.ItemClassId = ddlSubcategory.SelectedValue;
                                        comboItem.ParentItemClassId = ddlCategory.SelectedValue;
                                    }
                                    else
                                    {
                                        comboItem.Category = ddlCategory.SelectedItem.Text;
                                        comboItem.Subcategory = string.Empty;
                                        comboItem.ItemClassId = ddlCategory.SelectedValue;
                                        comboItem.ParentItemClassId = string.Empty;
                                    }
                                }
                                else
                                {
                                    comboItem.Category = string.Empty;
                                    comboItem.Subcategory = string.Empty;
                                    comboItem.ItemClassId = string.Empty;
                                    comboItem.ParentItemClassId = string.Empty;
                                }

                                comboItem.AttributeName = string.Empty;
                                comboItem.AttributeValue = string.Empty;
                                break;
                            case 3:
                                comboItem.PosId = string.Empty;
                                comboItem.Name = string.Empty;
                                comboItem.PriceLevel = string.Empty;
                                comboItem.Category = string.Empty;
                                comboItem.Subcategory = string.Empty;
                                comboItem.ItemClassId = string.Empty;
                                comboItem.ParentItemClassId = string.Empty;

                                DropDownList ddlAttributeNameSearch = (DropDownList)item.FindControl("ddlAttributeNameSearch");
                                DropDownList ddlAttributeValueSearch = (DropDownList)item.FindControl("ddlAttributeValueSearch");
                                if (ddlAttributeNameSearch.SelectedValue != null)
                                {
                                    comboItem.AttributeName = ddlAttributeNameSearch.SelectedValue;
                                }
                                else
                                {
                                    comboItem.AttributeName = string.Empty;
                                }
                                if (ddlAttributeValueSearch.SelectedValue != null)
                                {
                                    comboItem.AttributeValue = ddlAttributeValueSearch.SelectedValue;
                                }
                                else
                                {
                                    comboItem.AttributeValue = string.Empty;
                                }
                                break;
                        }

                        combo.items.Add(comboItem);
                    }
                }

                combo.comboPrice = priceTotal.ToString("##0.00");

                return combo;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }
        }

        public string GetValidationError()
        {
            if (txtComboName.Text.Trim().Length == 0)
            {
                return "Combo name is required";
            }
            if (txtReceiptText.Text.Trim().Length == 0)
            {
                return "Receipt text is required";
            }

            foreach (RepeaterItem item in rptrItems.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    DropDownList ddlItemFilter = (DropDownList)item.FindControl("ddlItemFilter");
                    RadNumericTextBox rnItemPrice = (RadNumericTextBox)item.FindControl("rnItemPrice");
                    if (rnItemPrice.Text.Trim().Length == 0 || Convert.ToDecimal(rnItemPrice.Text.Trim()) == 0)
                    {
                        return "Combo item price is required";
                    }
                    int comboItemType = Convert.ToInt16(ddlItemFilter.SelectedValue);

                    switch (comboItemType)
                    {
                        case 1:
                            ItemPrompt ddlItems = (ItemPrompt)item.FindControl("ddlItems");
                            if (ddlItems != null)
                            {
                                if (ddlItems.SelectedPOSID == null || ddlItems.SelectedPOSID.Trim().Length == 0)
                                {
                                    return "Combo item POS Id is required";
                                }
                            }
                            break;
                        case 2:
                            DropDownList ddlCategory = (DropDownList)item.FindControl("ddlCategory");
                            if (ddlCategory != null)
                            {
                                if (ddlCategory.SelectedValue == null || ddlCategory.SelectedIndex == 0)
                                {
                                    return "Combo item category is required";
                                }
                            }
                            break;
                        case 3:
                            DropDownList ddlAttributeNameSearch = (DropDownList)item.FindControl("ddlAttributeNameSearch");
                            DropDownList ddlAttributeNameValue = (DropDownList)item.FindControl("ddlAttributeNameValue");
                            if (ddlAttributeNameSearch != null)
                            {
                                if (ddlAttributeNameSearch.SelectedValue == null || ddlAttributeNameSearch.SelectedIndex == 0)
                                {
                                    return "Combo item attribute name is required";
                                }
                            }
                            break;
                    }
                }
            }
            return string.Empty;
        }

        /// <summary>
        /// Set existing combo items for editing
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void rptrItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            try
            {
                DropDownList ddlItemFilter = (DropDownList)e.Item.FindControl("ddlItemFilter");
                System.Web.UI.HtmlControls.HtmlGenericControl divPOSIdControls = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Item.FindControl("divPOSIdControls");
                System.Web.UI.HtmlControls.HtmlGenericControl divCategoryControls = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Item.FindControl("divCategoryControls");
                System.Web.UI.HtmlControls.HtmlGenericControl divAttributeControls = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Item.FindControl("divAttributeControls");
                ddlItemFilter.SelectedIndexChanged += ddlItemFilter_SelectedIndexChanged;
                ComboItem comboItem = (ComboItem)e.Item.DataItem;

                ItemPrompt ddlItems = (ItemPrompt)e.Item.FindControl("ddlItems");
                DropDownList ddlPriceLevel = (DropDownList)e.Item.FindControl("ddlPriceLevel");
                Label lblPriceLevel = (Label)e.Item.FindControl("lblPriceLevel");
                LinkButton lnkDelete = (LinkButton)e.Item.FindControl("lnkDelete");

                string CompanyId = ((BasePage)Page).CompanyId;

                ddlItems.SelectedPOSID = comboItem.PosId;
                PopulatePriceLevelsForItem(comboItem.PosId, ddlPriceLevel);

                switch (ddlItemFilter.SelectedIndex)
                {
                    case 0:
                        divPOSIdControls.Visible = true;
                        divCategoryControls.Visible = false;
                        divAttributeControls.Visible = false;
                        break;
                    case 1:
                        divPOSIdControls.Visible = false;
                        divCategoryControls.Visible = true;
                        divAttributeControls.Visible = false;
                        break;
                    case 2:
                        divPOSIdControls.Visible = false;
                        divCategoryControls.Visible = false;
                        divAttributeControls.Visible = true;
                        break;
                    default:
                        divPOSIdControls.Visible = true;
                        divCategoryControls.Visible = false;
                        divAttributeControls.Visible = false;
                        break;
                }

                if (ddlPriceLevel.Items.Count == 0)
                {
                    lblPriceLevel.Visible = false;
                }
                else
                {
                    ddlPriceLevel.SelectedValue = comboItem.PriceLevel;
                }

                Locations location = new Locations(GetCurrentLocationId());

                DropDownList ddlCategory = (DropDownList)e.Item.FindControl("ddlCategory");
                ddlCategory.Items.Clear();

                DataTable icTable = ItemClass.GetAllItemClasses(CompanyId, location.LocationIdentifier, null, null);
                AddEmptyItemClassRow(icTable);
                ddlCategory.DataTextField = "Name";
                ddlCategory.DataValueField = "ItemClassId";
                ddlCategory.DataSource = icTable;
                ddlCategory.DataBind();

                if (comboItem.ParentItemClassId != null && comboItem.ParentItemClassId != string.Empty)
                {
                    ddlCategory.SelectedValue = comboItem.ParentItemClassId;
                }
                else
                {
                    ddlCategory.SelectedValue = comboItem.ItemClassId;
                }


                DropDownList ddlSubcategory = (DropDownList)e.Item.FindControl("ddlSubcategory");
                Label lblSubcategory = (Label)ddlCategory.Parent.FindControl("lblSubcategory");

                icTable = ItemClass.GetAllItemClasses(CompanyId, location.LocationIdentifier, new Guid(ddlCategory.SelectedValue), null);
                AddEmptyItemClassRow(icTable);
                ddlSubcategory.DataSource = icTable;
                ddlSubcategory.DataTextField = "Name";
                ddlSubcategory.DataValueField = "ItemClassId";
                ddlSubcategory.DataBind();

                if (ddlSubcategory.Items.Count > 1)
                {
                    ddlSubcategory.SelectedValue = comboItem.ItemClassId;
                }
                else
                {
                    lblSubcategory.Visible = false;
                    ddlSubcategory.Visible = false;
                }

                DropDownList ddlAttributeNameSearch = (DropDownList)e.Item.FindControl("ddlAttributeNameSearch");

                ddlAttributeNameSearch.AppendDataBoundItems = true;
                ddlAttributeNameSearch.Items.Add("");
                ddlAttributeNameSearch.DataSource = CurrentMenuValues.CurrentOrderProcess.Items.GetAllUniqueAttributeNames("", false);
                ddlAttributeNameSearch.DataBind();

                ddlAttributeNameSearch.SelectedIndexChanged += ddlAttributeNameSearch_SelectedIndexChanged;
                ddlAttributeNameSearch.SelectedValue = comboItem.AttributeName;

                DropDownList ddlAttributeValueSearch = (DropDownList)ddlAttributeNameSearch.Parent.FindControl("ddlAttributeValueSearch");
                ddlAttributeValueSearch.Items.Clear();
                ddlAttributeValueSearch.AppendDataBoundItems = true;
                ddlAttributeValueSearch.Items.Add("*");
                ddlAttributeValueSearch.DataSource = CurrentMenuValues.CurrentOrderProcess.Items.GetAllUniqueAttributeValuesForName(ddlAttributeNameSearch.SelectedValue, "");
                ddlAttributeValueSearch.DataBind();

                ddlAttributeValueSearch.SelectedValue = comboItem.AttributeValue;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void ddlItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            ItemPrompt ddlItems = (ItemPrompt)sender;
            DropDownList ddlPriceLevel = ((Control)sender).Parent.FindControl("ddlPriceLevel") as DropDownList;
            PopulatePriceLevelsForItem(ddlItems.SelectedPOSID, ddlPriceLevel);

            Label lblPriceLevel = ((Control)sender).Parent.FindControl("lblPriceLevel") as Label;
            if (ddlPriceLevel.Items.Count == 0)
            {
                lblPriceLevel.Visible = false;
            }
            else
            {
                lblPriceLevel.Visible = true;
            }
        }

        private void AddEmptyItemClassRow(System.Data.DataTable dt)
        {
            System.Data.DataRow dr = dt.NewRow();
            dr["ItemClassId"] = Guid.Empty;
            dr["Name"] = string.Empty;
            dt.Rows.InsertAt(dr, 0);
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            string CompanyId = ((BasePage)Page).CompanyId;
            string locationId = GetCurrentLocationId();

            if (!string.IsNullOrWhiteSpace(locationId))
            {
                Common.API.Locations location = new Locations(locationId);
                DropDownList ddlCategory = (DropDownList)sender;
                DropDownList ddlSubcategory = (DropDownList)ddlCategory.Parent.FindControl("ddlSubcategory");
                Label lblSubcategory = (Label)ddlCategory.Parent.FindControl("lblSubcategory");

                DataTable icTable = ItemClass.GetAllItemClasses(CompanyId, location.LocationIdentifier, new Guid(ddlCategory.SelectedValue), null);
                if (icTable != null && icTable.Rows.Count > 0)
                {
                    lblSubcategory.Visible = true;
                    ddlSubcategory.Visible = true;
                    AddEmptyItemClassRow(icTable);
                    ddlSubcategory.DataSource = icTable;
                    ddlSubcategory.DataTextField = "Name";
                    ddlSubcategory.DataValueField = "ItemClassId";
                    ddlSubcategory.DataBind();
                }
                else
                {
                    lblSubcategory.Visible = false;
                    ddlSubcategory.Visible = false;
                }
            }
        }

        protected void ddlAttributeNameSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlAttributeNameSearch = (DropDownList)sender;
            DropDownList ddlAttributeValueSearch = (DropDownList)ddlAttributeNameSearch.Parent.FindControl("ddlAttributeValueSearch");
            ddlAttributeValueSearch.Items.Clear();
            ddlAttributeValueSearch.AppendDataBoundItems = true;
            ddlAttributeValueSearch.Items.Add("*");
            ddlAttributeValueSearch.DataSource = CurrentMenuValues.CurrentOrderProcess.Items.GetAllUniqueAttributeValuesForName(ddlAttributeNameSearch.SelectedValue, "");
            ddlAttributeValueSearch.DataBind();

            if (ddlAttributeValueSearch.Items.Count == 0)
            {
                ddlAttributeValueSearch.Visible = false;
            }
        }

        /// <summary>
        /// Celete combo item
        /// </summary>
        protected void rptrItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                try
                {
                    int row = e.Item.ItemIndex;

                    Combo combo = GetCombo();
                    combo.items.RemoveAt(row);
                    _dataItem = combo;

                    SetComboItemControls(false);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }
        }

        /// <summary>
        /// Add a new combo item option to the existing list
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void lbAddComboItem_Click(object sender, EventArgs e)
        {
            Combo combo = GetCombo();
            _dataItem = combo;

            SetComboItemControls(true);
        }
    }
}