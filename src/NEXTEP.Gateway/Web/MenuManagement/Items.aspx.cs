using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;
using System.Web.Services;
using System.Web.Script.Services;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Common.Enumerations;
using System.Web.Script.Serialization;
using NEXTEP.Log;
using Attribute = NEXTEP.Gateway.OrderProcess.Item.Attribute;
using Logger = NEXTEP.Gateway.Common.API.Logger;
using static NEXTEP.Gateway.OrderProcess.Item.Item;
using System.ComponentModel;
using System.Drawing;
using Image = System.Web.UI.WebControls.Image;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using System.IO;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class Items : BaseItemsPage
    {
        private bool canEditItems = false;
        private bool canEnableDisableItem = false;
        private bool canEditItemDescription = false;
        private bool canEditItemPosId = false;
        private bool canEditItemPrice = false;
        private bool canRevertAllCorporateOverrides = false;

        private enum ItemSaveType
        {
            SaveCurrentOnly,
            SaveCurrentToAll,
            SaveChangesToAll
        }

        private Color _ClickedBackColor = ColorTranslator.FromHtml("#002454");
        private Color _ClickedForeColor = Color.White;
        private Color _AvailableBackColor = ColorTranslator.FromHtml("#EDEDED");
        private Color _AvailableForeColor = Color.Black;

        /// <summary>
        /// gets all the items that are on promotion currently and in the future. stored in session to limit database callbacks.
        /// </summary>
        public List<PromotionItem> PromotionsItems
        {
            get
            {
                if (Session["LoadedPromotionItemsList"] == null)
                {
                    Session["LoadedPromotionItemsList"] = PromotionItems.GetPromotionItems(CurrentLocation.LocationId, CompanyId);
                }

                return (List<PromotionItem>)Session["LoadedPromotionItemsList"];
            }
        }

        private ThirdPartyMenuSyncSettings ThirdPartyMenuSyncSettings => (ThirdPartyMenuSyncSettings)Session["ThirdPartySyncSettings"] ?? new ThirdPartyMenuSyncSettings(CompanyId, CurrentLocation.LocationId);

        public List<ThisVsParentDifferences> CorporateItemDiffs;

        protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
                ((MynextepPage)MasterPage).MasterScriptManager.Services.Add(new ServiceReference("~/Web/MenuManagement/MenuManagement.asmx"));

                dsBuildGroups.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

                canEditItems = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditItems) == Common.Enumerations.PermissionRights.Full;
                canEnableDisableItem = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EnableDisableItems) == Common.Enumerations.PermissionRights.Full;
                canEditItemDescription = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_ItemDescriptions) == Common.Enumerations.PermissionRights.Full;
                canEditItemPosId = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_ItemPOSIds) == Common.Enumerations.PermissionRights.Full;
                canEditItemPrice = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_EditPrice) == Common.Enumerations.PermissionRights.Full;

                if (ThirdPartyMenuSyncSettings.SyncIsEnabled)
                {
                    canEditItemPosId = false;
                    if (ThirdPartyMenuSyncSettings.SyncPrices)
                    {
                        canEditItemPrice = false;
                    }
                    if (ThirdPartyMenuSyncSettings.SyncItemOnOff)
                    {
                        canEnableDisableItem = false;
                    }
                    
                }

                btnDeleteCorpOverrides.Visible = false;
                if (CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess != null)
                {
                    if (CurrentUser.IsNEXTEPUser)
                    {
                        canRevertAllCorporateOverrides = CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_RevertAllCorporateOverrides) == Common.Enumerations.PermissionRights.Full;
                        if (canRevertAllCorporateOverrides)
                        {
                            btnDeleteCorpOverrides.Visible = true;
                        }
                    }
                    trAddPriceButton.Visible = false;

                    ddlOverride.Visible = true;
                    lblOverride.Visible = true;

                }
                else
                {
                    ddlOverride.Visible = false;
                    lblOverride.Visible = false;
                    
                }

                    if (CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_ComboManagement) != Common.Enumerations.PermissionRights.Full)
                {
                    btnComboManagement.Visible = false;
                }

                MasterPage.MasterScriptManager.EnablePageMethods = true;

				txtSearch.Attributes.Add("onkeypress", "return doClick(event,'" + btnSearch.ClientID + "')");
				lblError.Text = "";

                lblImportWarning.Visible = false;

			    if (!Page.IsPostBack)
                {
                    numericValidator.Enabled = false;
                    string numericPosIdsValuesOnly = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyId(CurrentCompany.CompanyId, "NumericPosid", "false");
                    if(numericPosIdsValuesOnly.Trim().ToLower() == "true")
                    {
                        reloc.Enabled = false;
                        numericValidator.Enabled = true;
                    }
                    if (Session["Import_DuplicateUPCWarnings"] != null)
                    {
                        List<string> nonUniqueUpcWarnings = (List<string>)Session["Import_DuplicateUPCWarnings"];

                        foreach (string nonUniqueUpcWarning in nonUniqueUpcWarnings)
                        {
                            lblImportWarning.Text += $"{nonUniqueUpcWarning}<br/>";
                        }

                        lblImportWarning.Visible = true;

                        Session.Remove("Import_DuplicateUPCWarnings");
                    }

                    #region location lock

                    Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();

                    pnlList.Visible = true;
                    pnlEditor.Visible = true;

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

                                pnlEditor.Visible = false;
                                pnlList.Visible = false;

                                return;
                            }
                        }
                        else
                        {
                            AddNotificationError(Resources.ErrorMessages.Locking_FailedToGetLock);
                            return;
                        }
                    }               
                   #endregion

                    lblLocalOverrideWarning.Text = $"The following { RevenueCenterLabeltextPlural } have a local override for this item:";

                    HandlePanel(pnlList);
                    Session["LoadedMenusXml_Doc"] = null;
                    Session["LoadedItemsXml_Doc"] = null;
                    Session["LoadedEOSMenusXml_Doc"] = null; //Null this out to be safe -Trey
                    Session["LoadedPromotionItemsList"] = null;

                    // Do NOT allow access to the inventory tab if the use does NOT belong to the requested role.
                    secInventory.Visible = ((Modules.GetDataBaseType(CurrentCompany.CompanyId) == Modules.DataBaseType.Kiosk) && CurrentUser.GetRights(Common.Enumerations.Permissions.InventoryManagement_Access) != Common.Enumerations.PermissionRights.None);

                    // Do NOT show add new price level button if the use does NOT have the requested right.
                    divAddNewPriceLevel.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_PriveLevelMaintenance) != Common.Enumerations.PermissionRights.None);

                    cbAttributeNameSearch.AppendDataBoundItems = true;
                    cbAttributeNameSearch.Items.Add(new RadComboBoxItem("", ""));
                    cbAttributeNameSearch.DataSource = CurrentMenuValues.CurrentOrderProcess.Items.GetAllUniqueAttributeNames("", false);
                    cbAttributeNameSearch.DataBind();


                    importChangedPOSID.Value = (Session["import_changeposid"] != null) ? Session["import_changeposid"].ToString() : "false";

                    radSaveChangedItems.Visible = false;
                    radSaveToAll.Visible = false;
                    areMoreMenus.Value = "false";

                    if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.LocalItemEdit
                        && !String.IsNullOrEmpty(HttpContext.Current.Session["MM_LocationId"].ToString()))
                    {
                        DataTable menuTable = Common.API.MenuManagement.GetLocationMenuIdsForLocation(CurrentCompany, HttpContext.Current.Session["MM_LocationId"].ToString());
                        if (menuTable.Rows.Count > 1 && 
                            (CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_SaveAllMenus) == Common.Enumerations.PermissionRights.Full) &&
                            (importChangedPOSID.Value.ToLower() == "false")) // do not show the more menus popup when new POSIDs are import since it is not support; an import must be performed against each saved menu
                        {
                            areMoreMenus.Value = "true";
                            radSaveChangedItems.Visible = true;
                            radSaveToAll.Visible = true;
                        }
                    }
                }
                else
                {
                    //This will cause the item class prompt to populate the sub category list if a category was selected
                    //when search was clicked, or record was edited, or record was added.
                    if (icpSearch.ItemClassId != new Guid())
                    {
                        icpSearch.ItemClassId = icpSearch.ItemClassId;
                    }
                }

                if (Session["ItemSortCol"] == null)
                {
                    Session["ItemSortCol"] = "buttontext";
                }

                if (Session["ItemSortDirection"] == null)
                {
                    Session["ItemSortDirection"] = "ASC";
                }

                if(CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess == null)
                {
                    rgItems.MasterTableView.GetColumn("OverrideCol").Display = false;
                }

                // Add confirmations to breadcrumb.
                WebControls.SiteMapPath oSiteMapPath = (WebControls.SiteMapPath)Master?.FindControl("SiteMapPath");
                int i = 0;
                while (i < 6)
                {
                    SiteMapNodeItem oBreadCrumb = (SiteMapNodeItem)oSiteMapPath?.Controls[i];
                    oBreadCrumb?.Attributes.Add("onclick", "return confirm('Are you sure you want to leave? If you leave any changes you have not saved will be lost.');");
                    i += 2;
                }

                oSiteMapPath?.SetSitePathNodeVisibility(SiteMap.CurrentNode?.ParentNode.Key, true);
                if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
                {
                    if (SiteMap.CurrentNode?.ParentNode.Key == "/mynextepdev/web/menumanagement/menu.aspx")
                    {
                        oSiteMapPath?.SetSitePathNodeVisibility(SiteMap.CurrentNode.ParentNode.Key, false);
                    }

                    Title = @"myCorporateItems";
                }

                // Add confirmations to menu.
                System.Web.UI.WebControls.Menu oMenu = (System.Web.UI.WebControls.Menu)Master?.FindControl("menu");

                oMenu?.Attributes.Add("onclick", "return confirm('Are you sure you want to leave? If you leave any changes you have not saved will be lost.');");

                // Make sure the validation of item price is
                // done when page is loaded.
                EnableRequiredPrice(ddlItemType.SelectedValue);

                btnPreview.Visible = CurrentMenuValues.IsPreviewAvailable;

                if (Modules.GetDataBaseType(CurrentCompany.CompanyId) == Modules.DataBaseType.Kiosk)
                {
                    icpInventory.SelectedIndexChanged += icpInventory_SelectedIndexChanged;
                    icp.TextColWidth = 122;
                }
                else
                {
                    icp.TextColWidth = 80;
                }

                //Intuitive on search screen to always come back with focus in the search text box.
                txtSearch.Focus();

                btnAddItem.Visible = AllowAdd();
                rgItems.MasterTableView.GetColumn("CopyCol").Visible = AllowAdd();

                btnImportCorp.Visible = ((CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
                                           && PageRights() == Common.Enumerations.PermissionRights.Full);

                if (!canEditItems)
                {
                    btnSave.Visible = canEnableDisableItem || canEditItemPrice;
                    btnAddItem.Visible = false;
                    btnComboManagement.Visible = false;
                    btnPublish.Visible = false;
                    btnOK.Visible = canEditItemPosId || canEditItemPrice || canEditItemDescription;
                    tabRecipe.Enabled = false;
                    tabNutritionalInfo.Enabled = false;
                    tabUDF.Enabled = false;
                    tabCorporateOverrides.Enabled = false;
                    tabOrdering.Visible = false;
                }

                ucCorporateItemOverrides.TriggerRefresh += new
                    EventHandler(ucCorporateItemOverrides_Refresh);

			}
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void ucCorporateItemOverrides_Refresh(object sender, EventArgs e)
        {
            LoadEditor();
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                int pricePrecision = Modules.GetPricePrecision(CompanyId);

                ClientScript.RegisterStartupScript(GetType(), "startup",
                    @"<script language='javascript'>
				
					var _pricePrecision = " + pricePrecision + "; </script>");

                if (trMultiPrice.Visible)
                {
                    BindPrices();
                }
                if (secInventory.Visible)
                {
                    icpInventory.FireOnIndexChanged();

                    if (trMultiUseQuantity.Visible)
                    {
                        BindUseQuantities();
                    }
                }

                SetPagingControls();

            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void icpInventory_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            try
            {
                if (icpInventory.InventoryClassId == null)
                {
                    txtUseQuantity.Text = string.Empty;
                    if (trSingleUseQuantity.Visible)
                        lblSingleUseUnitName.Text = string.Empty;
                    if (trMultiUseQuantity.Visible)
                    {
                        foreach (GridDataItem gvr in rgUseQuantity.Items)
                        {
                            TableCell tbc = gvr.Cells[1];
                            Label lblName = (Label)tbc.FindControl("lblMultiUseUnitName");
                            lblName.Text = string.Empty;
                        }
                    }
                    return;
                }

                InventoryClass ic = icpInventory.SelectedInventory;
                if (trMultiUseQuantity.Visible)
                {
                    foreach (GridDataItem gvr in rgUseQuantity.Items)
                    {
                        TableCell tbc = gvr.Cells[1];
                        Label lblName = (Label)tbc.FindControl("lblMultiUseUnitName");
                        lblName.Text = ic.UseUnitName;
                    }
                }
                if (trSingleUseQuantity.Visible)
                    lblSingleUseUnitName.Text = ic.UseUnitName;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected override void OnPreRenderComplete(EventArgs e)
        {
            base.OnPreRenderComplete(e);

            if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.LocalItemEdit)
            {
                string parentName = string.Empty;
                if(CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess != null)
                {
                    MasterPage.SetCurrentSiteMapNodeTitle("Items  (Parent: " + CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess.Name + ")");
                }
                Title = @"Items";
                MasterPage.GetSiteMapPath().SetSitePathNodeVisibility("/web/menumanagement/items.aspx", true);
            }
            else
            {
                Title = $"Corporate Items - {CurrentMenuValues.CurrentOrderProcess.Name}";
                MasterPage.SetCurrentSiteMapNodeTitle(CurrentMenuValues.CurrentOrderProcess.Name);
                MasterPage.GetSiteMapPath().SetSitePathNodeVisibility("/web/menumanagement/items.aspx", false);
            }
        }

        private void RefreshItemsCache()
        {
            DataTable dt = CurrentMenuValues.CurrentOrderProcess.GetItemsDataTable(false, null, null);
            dt.DefaultView.Sort = "ButtonText ASC";
            HttpContext.Current.Session["ItemDataSource"] = dt;
        }

        #region pnlList Events

        protected void rgItems_ItemCommand(object sender, GridCommandEventArgs e)
        {
            OrderProcess.Item.Item item = null;
            string identifier;

            switch (e.CommandName)
            {
                case "Enable":
                    EditItemEnabled(e.CommandArgument.ToString());
                    break;
                case "EditItem":
                    ViewState["ItemIdentifier"] = e.CommandArgument.ToString();
                    HandlePanel(pnlEditor);
                    PopulateNode();
                    ShowBasicOrAdvance();
                    LoadEditor();
                    break;
                case "RemoveItem":
                    identifier = e.CommandArgument.ToString();
                    item = GetItemForEdit(identifier, true);
                    CurrentMenuValues.CurrentOrderProcess.Items.Remove(item.Identifier);
                    CurrentMenuValues.CurrentOrderProcess.TrackDeletedItem(item);
                    RefreshItemsCache();
                    rgItems.Rebind();
                    break;
                case "RemoveItemConfirm":
                    string buttonId = ((Control)e.CommandSource).ClientID;
                    buttonId = buttonId.Replace("lnkItemDeleteConfirm", "lnkItemDelete");
                    identifier = e.CommandArgument.ToString();
                    item = GetItemForEdit(identifier, true);
                    ShowConfirmationMessage(item, buttonId);
                    break;

                case "ViewOverrides":
                    identifier = e.CommandArgument.ToString();
                    lblLocalOverridesTitle.Text = "Override for: " + identifier;
                    pnlPopupOverridesContainer.Visible = true;
                    ioItemOverrides.ItemIdentifier = identifier;
                    mpeViewOverrides.Show();
                    break;
                case "CopyItem":
                    CopyItem(e.CommandArgument.ToString());
                    break;
            }
        }

        private void ShowConfirmationMessage(Item item, string buttonId)
        {
            SortedDictionary<string, Attribute> itemAttributes = item.GetAttributes();

            List<string> genieAttributes = new List<string>();

            XmlDocument menu = CurrentMenuValues.GetLoadedMenus(true);
            XmlNodeList posMenus = menu.DocumentElement?.SelectNodes("/MENUS/MENU");
            menu = CurrentMenuValues.GetLoadedMenus(false);
            XmlNodeList kioskMenus = menu.DocumentElement?.SelectNodes("/MENUS/MENU");
            menu = CurrentMenuValues.GetLoadedMenuBoards();
            XmlNodeList menuBoardMenus = menu.DocumentElement?.SelectNodes("/MENUBOARDS/MENUBOARD");

            //return any menu genie attributes for item
            IList<string> attributes = GetMenuGenieAttributesForItemAttributes(itemAttributes, item.POSId, posMenus);
            genieAttributes.AddRange(attributes);
            attributes = GetMenuGenieAttributesForItemAttributes(itemAttributes, item.POSId, kioskMenus);
            genieAttributes.AddRange(attributes);
            attributes = GetMenuGenieAttributesForItemAttributes(itemAttributes, item.POSId, menuBoardMenus);

            genieAttributes.AddRange(attributes);
            StringBuilder message = SetDeleteMessage(genieAttributes);

            //close spinner and call confirm message on client to trigger delete if ok to delete pressed
            ScriptManager.RegisterClientScriptBlock(this, GetType(), "none", $"<script>HideLoadingTimer(); confirmRemoveItem('{message}', '{buttonId}');</script>", false);
        }

        private static StringBuilder SetDeleteMessage(IList<string> menuGenieAttributes)
        {
            StringBuilder message = new StringBuilder();
            menuGenieAttributes = menuGenieAttributes.Distinct().ToList();
            //if any menu genie item attributes match, display first 5.
            if (menuGenieAttributes.Any())
            {
                message.Append($"Warning! {menuGenieAttributes.Count} Menu Genie Attributes or Item Categories were found for this item");
                if (menuGenieAttributes.Count > 5) message.Append("(Showing First 5");
                message.Append(":\\n\\n");
                message.Append(string.Join("\\\n\\n", menuGenieAttributes.Take(5)));
            }

            return message.Append("\\n\\nAre you sure you want to remove this item?");
        }

        private static IList<string> GetMenuGenieAttributesForItemAttributes(SortedDictionary<string, Attribute> itemAttributes, string posid, XmlNodeList menus)
        {
            if (menus == null)
            {
                Logger.Publish(LogLevel.Informational, $"Null menu found in GetMenuGenieAttributesForItemAttributes for POSID {posid}");
                return new List<string>();
            }

            IList<string> genieAttributes = new List<string>();
            IList<string> itemClassIds = new List<string>();

            //loop through all the menu's for Menu Genie attributes,
            // and run Menu Genie for attributes.
            // Return all Menu Genie items that match current posid.
            foreach (XmlElement menu in menus)
            {
                string menuName = menu.GetAttribute("title");
                string id = menu.GetAttribute("id");
                XmlNodeList attributes = menu.SelectNodes("MENUITEM[@enabled = 'true']/child::*[@filter = 'true']/ATTRIBUTE");
                XmlNodeList itemClassIdAttr = menu.SelectNodes("MENUITEM[@enabled = 'true']/child::*[@filter = 'true']/@itemclassid");

                if (itemClassIdAttr?.Count > 0)
                {
                    itemClassIds.Add(itemClassIdAttr[0].Value);
                }

                if (attributes?.Count > 0 || itemClassIdAttr?.Count > 0)
                {
                    DataTable menuGenieResult = MenuGenie.RunMenuGenie(attributes, string.Empty, string.Empty, itemClassIds);

                    bool inMenuGenie = menuGenieResult.AsEnumerable()
                        .Any(i => i.Field<string>("Enabled").ToLower() == "true" && i.Field<string>("POSID") == posid);



                    if (inMenuGenie)
                    {
                        if (attributes?.Count > 0)
                        {
                            foreach (XmlElement attr in attributes)
                            {
                                string itemAttribute = attr.GetAttribute("name");
                                if (
                                    itemAttributes.Any(
                                        x =>
                                            string.Equals(x.Key, itemAttribute,
                                                StringComparison.CurrentCultureIgnoreCase)))
                                {
                                    genieAttributes.Add($"{itemAttribute} in Menu {id}-{menuName}");
                                }
                            }
                        }
                        else
                        {
                            if (itemClassIdAttr?.Count > 0)
                            {
                                genieAttributes.Add($"Item Category found in Menu {id}-{menuName}");
                            }
                        }
                    }
                }
            }

            return genieAttributes.Distinct().ToList();
        }



        protected void rgItems_SortCommand(object sender, GridSortCommandEventArgs e)
        {
            Session["ItemSortCol"] = e.SortExpression;

            if (e.NewSortOrder == GridSortOrder.Ascending)
            {
                Session["ItemSortDirection"] = "ASC";
            }
            else if (e.NewSortOrder == GridSortOrder.Descending)
            {
                Session["ItemSortDirection"] = "DESC";
            }
            else
            {
                Session["ItemSortCol"] = "buttontext";
                Session["ItemSortDirection"] = "ASC";
            }
        }
        protected void rgItems_PreRender(object sender, EventArgs e)
        {
            if (_priceChanged)
            {
                RefreshItemsCache();
                rgItems.Rebind();
            }

            OrderProcess.Item.Item item = null;
            foreach (GridDataItem row in rgItems.Items)
            {
                if (row.ItemType == GridItemType.AlternatingItem || row.ItemType == GridItemType.Item)
                {
                    Label idLabel = (Label)row["Price"].FindControl("lblid");
                    item = GetItemForEdit(idLabel.Text, true);
                    PopulateRowControls(row, item);
                }
            }

            SetPagingControls();
        }

        protected void rgItems_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            string itemFilter = GetItemFilter();
            DataTable dt = CurrentMenuValues.GetItemsList(cbAttributeNameSearch.Text, cbAttributeValueSearch.Text, string.IsNullOrEmpty(cbAttributeNameSearch.SelectedValue), true);
            HttpContext.Current.Session["FilteredItemDataSource"] = dt;
            
            //Removed for Performance. In Dev it seemed to drop the time of render significantly. Comment left incase problems occur. 
            //dt.AsEnumerable().ToList().ForEach(dr => dr.SetField("OverrideState", GetItemForEdit(dr["POSId"].ToString(), true)?.OverrideState.ToString()));

            DataView dv = dt.DefaultView;

            HttpContext.Current.Session["ItemDataSource"] = dt;

            if (itemFilter.Length > 0)
            {
                dv.RowFilter = itemFilter;
            }
            rgItems.DataSource = dv;
            
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            rgItems.PageSize = 100;
            rgItems.CurrentPageIndex = 0;
            ViewState["SearchFor"] = txtSearch.Text.Replace("'", "''");
            ViewState["SearchFor"] = txtSearch.Text.Replace("%", "[%]");
            rgItems.Rebind();
        }

        protected void btnAddItem_Click(object sender, EventArgs e)
        {
            //only allow add if not using corporate items and setting is not set
            if (AllowAdd())
            {
                ViewState["ItemIdentifier"] = "";
                HandlePanel(pnlEditor);
                PopulateNode();
                ShowBasicOrAdvance();
                LoadEditor();
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //CurrentMenuValues.CurrentOrderProcess = null;
            if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
            {
                Response.Redirect("~/Web/MenuManagement/Default.aspx");
            }
            else
            {
                Response.Redirect("~/Web/MenuManagement/Menu.aspx");
            }
        }



        protected void btnItemSave_Click(object sender, EventArgs e)
        {
            // Get  javascript for publishing icon
            if (IsReadOnly) return;

            string saveType = hdnItemSaveType.Value;

            Session["myMenus_Saving"] = "true";

            if (radSaveToAll.Checked)
			{
				SaveAllChanges(ItemSaveType.SaveCurrentToAll);
			}
            else if (radSaveChangedItems.Checked)
            {
                SaveAllChanges(ItemSaveType.SaveChangesToAll);
            }
            else
            {
                SaveAllChanges(ItemSaveType.SaveCurrentOnly);
            }

            Session["myMenus_Saving"] = null;

            if (saveType == "publish")
            {
                if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
                {
                    Response.Redirect("~/Web/MenuManagement/PublishCorporateItems.aspx");
                }
                else
                {
                    Response.Redirect("~/Web/MenuManagement/Publish.aspx");
                }
            }
            else
            {
                if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
                {
                    Response.Redirect("~/Web/MenuManagement/Default.aspx");
                }
                else
                {
                    Response.Redirect("~/Web/MenuManagement/Menu.aspx");
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;

            SaveAllChanges(ItemSaveType.SaveCurrentOnly);

            if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
            {
                Response.Redirect("~/Web/MenuManagement/Default.aspx");
            }
            else
            {

                Response.Redirect("~/Web/MenuManagement/Menu.aspx");
            }
        }

        protected void btnPublish_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;

            SaveAllChanges(ItemSaveType.SaveCurrentOnly);
            if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
            {
                Response.Redirect("~/Web/MenuManagement/PublishCorporateItems.aspx");
            }
            else
            {
                Response.Redirect("~/Web/MenuManagement/Publish.aspx");
            }
            
        }

        protected void btnBasic_Click(object sender, EventArgs e)
        {
            ShowBasic();
        }

        protected void btnAdvance_Click(object sender, EventArgs e)
        {
            ShowAdvance();
        }

        protected void btnGeneral_Click(object sender, EventArgs e)
        {
            UpdateActiveSubButton();
            ShowAdvance();
        }

        protected void btnOrdering_Click(object sender, EventArgs e)
        {
            UpdateActiveSubButton(btnOrdering);
            HandleTab(tabOrdering);
            rgAssignedTo.Rebind();
        }

        protected void btnOverrides_Click(object sender, EventArgs e)
        {
            UpdateActiveSubButton(btnOverrides);
            HandleTab(tabOverrides);
        }

        protected void btnAutoModifiers_Click(object sender, EventArgs e)
        {
            UpdateActiveSubButton(btnAutoModifiers);
            HandleTab(tabAutoModifiers);
        }

        protected void btnTaxation_Click(object sender, EventArgs e)
        {
            UpdateActiveSubButton(btnTaxation);
            HandleTab(tabTaxation);
        }

        [WebMethod(true)]
        [ScriptMethod]
        protected static void SetupPreview(object sender, EventArgs e)
        {
            Common.API.Locations loc = Common.API.Locations.GetLocation(HttpContext.Current.Session["LocationId"].ToString());
            Preview.Utility.SetCurrentPreviewSettings(loc.CompanyIdentifier, loc.Theme.ThemeName, loc.LocationIdentifier);
        }

        protected void btnPopMenuOK_Click(object sender, EventArgs e)
        {
            // Hide the popup's container.
            pnlPopupOverridesContainer.Visible = false;
        }

        private bool _priceChanged = false;
        public void dgtxtPrice_TextChanged(Object sender, EventArgs e)
        {
            TextBox oTextBox = (TextBox)sender;

            Label label = (Label)oTextBox.Parent.FindControl("lblid");
            GridDataItem oRow = (GridDataItem)oTextBox.NamingContainer;

            OrderProcess.Item.Item item = GetItemForEdit(label.Text, true);

            string money = string.Empty;
            decimal itemPrice = (decimal)0.0;

            money = oTextBox.Text.Split('$')[1];

            bool trackChanges = decimal.TryParse(money, out itemPrice);

            if (trackChanges == false)
            {
                trackChanges = decimal.TryParse(oTextBox.Text, out itemPrice);
            }

            if (trackChanges)
            {
                item.GetFirstPrice().ItemPrice = itemPrice;
                CurrentMenuValues.CurrentOrderProcess.TrackChangedItem(item);
            }

            _priceChanged = true;
        }

        protected void ddlItemStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            rgItems.Rebind();
        }

        #endregion


        #region pnlList Helpers

        // this can have al location set to true
        private void SaveAllChanges(ItemSaveType itemSaveType)
        {
            if (IsReadOnly) return;

            try
            {
                string currentLocationMenuId = HttpContext.Current.Session["LocationMenuId"].ToString();
                string activeLocationMenuId = currentLocationMenuId;
                
                if (itemSaveType != ItemSaveType.SaveCurrentOnly)
                {
                    activeLocationMenuId = "All Menus";
                }
                Logger.Publish(Log.LogLevel.Informational, string.Format("Saving change items. Save all: {0}, Location {1}, Item Edit Mode {2}, OP Id: {3}, LocationId: {4}, LocationMenuId: {5}",
                                                    itemSaveType.ToString(),
                                                    base.CurrentLocation.LocationIdentifier,
                                                    CurrentMenuValues.ItemEditMode,
                                                    CurrentMenuValues.CurrentOrderProcess.OrderProcessId,
                                                    CurrentMenuValues.LocationId,
                                                    activeLocationMenuId));
                
                CurrentMenuValues.CurrentOrderProcess.SaveTrackedItems(CompanyId, CurrentLocation.LocationIdentifier);
                if (HttpContext.Current.Session["DeltaItemsXml"] != null)
                {
                    DeltaItemsForPublishing deltaItems = new DeltaItemsForPublishing(HttpContext.Current.Session["DeltaItemsXml"] as List<string>, CurrentMenuValues.CurrentOrderProcess.DeltaItemsXmlStrings);
                    HttpContext.Current.Session["DeltaItemsXml"] = deltaItems.GetUpdatedDeltaList();
                }
                else
                {
                    HttpContext.Current.Session["DeltaItemsXml"] = CurrentMenuValues.CurrentOrderProcess.DeltaItemsXmlStrings;
                }

                List<string> trackedItemPosids = new List<string>();
                foreach (Item item in CurrentMenuValues.CurrentOrderProcess.Items.Values)
                {
                    //don't track deletes...
                    if (!item.IsSuppressed)
                    {
                        trackedItemPosids.Add(item.POSId);
                    }
                }

                // Only deals with xml files if doing a normal publish.
                if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.LocalItemEdit)
                {
                    // Generate the items.xml based on what is saved in the database.
                    CurrentMenuValues.SaveItemsXml(CurrentMenuValues.CurrentOrderProcess.Items.Serialize(true));

                    //Passing saveToAllLocation as true will make changes to all published menu and saves the copy in locationmenuSaves to publish for later.
                    CurrentMenuValues.CommitSavedXmlToDB(CompanyId, true, false);
                }
                else
                {
                    //back up corp items
                    Common.API.Company comp = Common.API.Company.GetCompany(CurrentCompany.CompanyId);
                    Common.API.MenuManagement.BackupCorporateItems(comp, CurrentMenuValues.CurrentOrderProcess.Items.Serialize(true), CurrentMenuValues.CurrentOrderProcess.OrderProcessId, CurrentUser.UserId);
                }
                try
                {
                    if (itemSaveType != ItemSaveType.SaveCurrentOnly)
                    {
                        //now, update the other locationmenuid records as needed.

                        //steps:
                        //1. get all the other locationmenuids for this location.
                        //2. for each one check for an existing save copy. if one doesn't exist make one
                        //3. update the saved copy order process for each as requested. either with the changed items or all items
                        //4. save the order process items and save the update items.xml to the locationmenusaves table
                        DataSet ds = Common.API.MenuManagement.GetSavedMenusForLocation(CurrentCompany, CurrentLocation.LocationId);
                        DataTable dt = ds.Tables[0];

                        //create an empty order process record to save the item xml into
                        NEXTEP.Gateway.OrderProcess.OrderProcess opFromXml = new NEXTEP.Gateway.OrderProcess.OrderProcess(CurrentCompany, string.Empty);
                        opFromXml.Items.Deserialize(Session["LoadedItemsXml"].ToString());

                        foreach (DataRow dr in dt.Rows)
                        {
                            string locLocationMenuId = dr["LocationMenuid"].ToString();
                            bool saveExists = Convert.ToBoolean(dr["SaveExists"]);
                            string menuName = dr["MenuName"].ToString();
                            if (locLocationMenuId != currentLocationMenuId)
                            {
                                Logger.Publish(Log.LogLevel.Informational, $"Saving location menu: {currentLocationMenuId}'s items to location menu: {locLocationMenuId} for location {CurrentLocation.LocationIdentifier}. Save type:{itemSaveType.ToString()}");

                                Common.API.MenuManagement locMM = new Common.API.MenuManagement(CurrentCompany, CurrentLocation.LocationId, locLocationMenuId, Common.API.MenuManagement.MenuManagementSource.Saved);

                                if (!saveExists)
                                {
                                    //make a new saved copy if one doesn't exist
                                    Common.API.MenuManagement.SaveToSavedCopy(CurrentCompany, locMM.LocationMenuId, CurrentLocation.LocationId,
                                        locMM.MenusXml, locMM.ItemsXml, locMM.DayPartsXml, locMM.UDFXml, "<SYSTEM />", locMM.PriceLevelsXml, locMM.MenuBoardsXml, locMM.EOSMenusXml, locMM.DDMDXml, null);
                                }

                                //merge the order process as needed
                                NEXTEP.Gateway.OrderProcess.OrderProcess locOp = new OrderProcess.OrderProcess(CurrentCompany, new Guid(CurrentLocation.LocationId), locLocationMenuId, true, false, new Guid(CurrentCompany.CompanyId));
                                locOp.ParentOrderProcess = CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess;
                                locOp.Items.Load(false);

                                if (itemSaveType == ItemSaveType.SaveChangesToAll)
                                {
                                    NEXTEP.Gateway.OrderProcess.Item.Item origItem = null;
                                    foreach (string posid in trackedItemPosids)
                                    {
                                        //only merge the tracked items
                                        NEXTEP.Gateway.OrderProcess.Item.Item trackedItem = opFromXml.Items.FindItemRecursive(posid);
                                        if (trackedItem != null)
                                        {
                                            //if item exist already delete it and add this new item
                                            origItem = locOp.Items.FindItemRecursive(posid);
                                            if (origItem == null)
                                            {
                                                origItem = trackedItem.Clone(locOp);
                                                locOp.TrackChangedItem(origItem);
                                            }
                                            else
                                            {
                                                //only do more action if they are not the same....
                                                if (!origItem.Equals(trackedItem))
                                                {
                                                    //item was found and they don't match.
                                                    if (origItem.ContainingOrderProcess.OrderProcessId == locOp.OrderProcessId)
                                                    {
                                                        //item is already overridden at the location level. update local item with new changes
                                                        origItem.SyncWithItem(trackedItem);
                                                        locOp.TrackChangedItem(origItem);
                                                    }
                                                    else
                                                    {
                                                        Item newItem = trackedItem.Clone(locOp);
                                                        newItem.Save_OriginalItem = origItem;
                                                        origItem.IsOverridden = true;
                                                        locOp.TrackChangedItem(newItem);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    locOp.MergeOrderProcess(opFromXml);
                                }
                                locOp.SaveTrackedItems();

                                string locItemXml = locOp.Items.Serialize();

                                locOp.Dispose();
                                locOp = null;

                                Common.API.Audit audit = new Common.API.Audit(CurrentCompany.CompanyId, Common.API.Audit.AuditAction.Update, "LocationMenus", new Guid(CurrentMenuValues.LocationId), $"Location menu {locLocationMenuId.ToString()} was updated for {(CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit ? "CorporateItems" : "Items")} with item save type of :{itemSaveType.ToString()} from location menu:{currentLocationMenuId}");
                                audit.AddDetail(Common.API.Audit.AuditAction.Informational, null, string.Empty);
                                audit.Save();

                                Common.API.MenuManagement.SaveToSavedCopy(CurrentCompany, locMM.LocationMenuId, CurrentLocation.LocationId,
                                        locMM.MenusXml, locItemXml, locMM.DayPartsXml, locMM.UDFXml, "<SYSTEM />", locMM.PriceLevelsXml, locMM.MenuBoardsXml, locMM.EOSMenusXml, locMM.DDMDXml, audit.AuditId);
                            }
                        }
                    }
                }
                catch (Exception ex2)
                {
                    Logger.Publish(ex2);
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void LoadEditor()
        {
            ViewState["languageId"] = "English";

            OrderProcess.Item.Item item = GetCurrentItem();

            SetPriceControls();

            LoadLanguageText("English", item);
            LoadDetails(item);
            LoadRecipe(item);
            LoadUpsell(item);
            LoadSuggestedMods(item);
            LoadUDF(item);
            LoadAllergies(item);
            LoadAttributes(item);
            LoadUPC(item);
            LoadAutoModifiers(item);
            LoadNutritionalInfo(item);
            LoadOverlays(item);
            LoadDayParts();
            if (Modules.GetDataBaseType(CurrentCompany.CompanyId) == Modules.DataBaseType.Kiosk)
            {
                LoadInventory(item);
            }

            pnlAssignTo.Visible = (ViewState["ItemIdentifier"] != null && ViewState["ItemIdentifier"].ToString().Length > 0);

            btnAutoModifiers.Visible = !item.Type.ToString().Equals("Modifier");

            SetPrevNextStateForItem();
        }

        private void EditItemEnabled(string identifier)
        {
            // Get the item and flip the value. Only work on the saved copy!
            OrderProcess.Item.Item item = GetItemForEdit(identifier, true);
            if (item.IsEnabled == null)
            {
                item.IsEnabled = true;
            }
            else
            {
                item.IsEnabled = !item.IsEnabled;
            }
            CurrentMenuValues.CurrentOrderProcess.TrackChangedItem(item);
            RefreshItemsCache();

            rgItems.Rebind();
        }

        private bool AllowAdd()
        {
            if (CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess != null && CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess.IsAbstract)
            {
                return Modules.AllowLocationItemAdds(CompanyId);
            }

            if (ThirdPartyMenuSyncSettings.SyncIsEnabled) {
                return false;
            }

            return true;
        }

        private bool AllowDelete()
        {
            if (CurrentMenuValues.CurrentOrderProcess.IsAbstract)
            {
                return false;
            }

            if (CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess != null && CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess.IsAbstract)
            {
                return false;
            }

            if (ThirdPartyMenuSyncSettings.SyncIsEnabled)
            {
                return false;
            }

            return true;
        }

        private void PopulateRowControls(GridDataItem row, Item item)
        {
            // Set enabled button.
            ImageButton lnkEnable = (ImageButton)row["EnableCol"].FindControl("lnkEnable");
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

            LinkButton lnkItemEdit = (LinkButton)row["ButtonText"].FindControl("lnkItemEdit");
            if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
            {
                lnkItemEdit.PostBackUrl = "~/web/MenuManagement/Items.aspx?corp=true";
            }
            else
            {
                lnkItemEdit.PostBackUrl = "~/web/MenuManagement/Items.aspx";
            }

            // Enable or disable remove button.
            ImageButton DeleteButton = (ImageButton)row["DelCol"].FindControl("lnkItemDeleteConfirm");
            if (!AllowDelete() || DoesItemExistInAnyXmls(row["POSID"].Text) || ExistsInRecipe(item))
            {
                DeleteButton.Enabled = false;
                DeleteButton.Visible = false;
            }
            else
            {
                DeleteButton.Enabled = true;
                DeleteButton.Visible = true;
            }

            Image imgCorp = (Image)row["OverrideCol"].FindControl("imgCorp");
            if (item.OverrideState != Item.OverrideStates.Local)
            {
                if (item.OverrideState == Item.OverrideStates.Override)
                {
                    imgCorp.Visible = true;
                    imgCorp.ToolTip = "Item has local overrides";
                }
                else
                {
                    imgCorp.Visible = true;
                    imgCorp.ImageUrl = "~/Images/Checked.png";
                    imgCorp.ToolTip = "Item is controlled by a corporate item.";
                }
            }
            else
            {
                imgCorp.Visible = false;
            }


            // Set image for promotion row.
            Image imgPromotion = (Image)row["PromotionCol"].FindControl("imgPromotion");

            // if promotion items exist for this location
            if (PromotionsItems != null && PromotionsItems.Count > 0)
            {
                // get the promotion status for an item
                int promotionStatus = GetPromotionStatusForItem(row["POSID"].Text);
                // if the item promotion is current
                if (promotionStatus == (int)ItemPromotionStatus.Current)
                {
                    imgPromotion.ImageUrl = "~/Images/Checked.png";
                }
                else if (promotionStatus == (int)ItemPromotionStatus.Future)
                {
                    imgPromotion.ImageUrl = "~/Images/Checked-Blue.png";
                }
                else
                {
                    imgPromotion.Visible = false;
                }
            }
            else
            {
                imgPromotion.Visible = false;
            }

            LinkButton lnkItemCopy = (LinkButton)row["CopyCol"].FindControl("lnkItemCopy");
            if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
            {
                lnkItemCopy.PostBackUrl = "~/web/MenuManagement/Items.aspx?corp=true";
            }
            else
            {
                lnkItemCopy.PostBackUrl = "~/web/MenuManagement/Items.aspx?";
            }

            if (!canEditItemPrice)
            {
                TextBox txtPrice = (TextBox)row.Cells[3].FindControl("dgtxtPrice");
                txtPrice.Enabled = false;
                txtPrice.ReadOnly = true;
                txtPrice.BackColor = System.Drawing.Color.LightGray;
            }

            if (!canEditItems)
            {
                DeleteButton.Enabled = false;
                DeleteButton.Visible = false;
                lnkItemCopy.PostBackUrl = string.Empty;
                lnkItemCopy.Enabled = false;
                lnkItemCopy.Visible = false;
            }

            if (!canEnableDisableItem)
            {
                lnkEnable.Style.Add("cursor", "default");
                lnkEnable.ImageUrl = lnkEnable.AlternateText.ToLower() == "true" ? "~/Images/EnableDisabled.png" : "~/Images/DisableDisabled.png";
                lnkEnable.Enabled = false;
            }
        }


        /// <summary>
        /// returns true if the item is directly tied to any kiosk, pos, or menuboard
        /// </summary>
        /// <param name="posid"></param>
        /// <returns></returns>
        private bool DoesItemExistInAnyXmls(string posid)
        {
            try
            {
                //check kiosk menus
                XmlDocument menusXml = CurrentMenuValues.GetLoadedMenus(false);
                if (menusXml != null && menusXml.DocumentElement != null)
                {
                    XmlElement node = (XmlElement)menusXml.DocumentElement.SelectSingleNode($"//MENUITEM/child::*[@posid='{ posid }' or @posid1='{ posid }' or @posid2='{ posid }'  or @posid3='{ posid }']");
                    if (node != null && node.GetAttribute("filter") != "true")
                    {
                        return true;
                    }
                }

                //check EOS menus
                menusXml = CurrentMenuValues.GetLoadedMenus(true);
                if (menusXml != null && menusXml.DocumentElement != null)
                {
                    XmlElement node = (XmlElement)menusXml.DocumentElement.SelectSingleNode($"//MENUITEM/child::*[@posid='{ posid }' or @posid1='{ posid }' or @posid2='{ posid }'  or @posid3='{ posid }']");
                    if (node != null && node.GetAttribute("filter") != "true")
                    {
                        return true;
                    }
                }

                //check menu boards
                menusXml = CurrentMenuValues.GetLoadedMenuBoards();
                if (menusXml != null && menusXml.DocumentElement != null)
                {
                    if (menusXml.DocumentElement.SelectSingleNode("//MENUITEM/child::*[@posid='" + posid + "']") != null) return true;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return false;
        }

        private Boolean ExistsInRecipe(OrderProcess.Item.Item item)
        {
            try
            {
                if (item == null) return false;
                return CurrentMenuValues.CurrentOrderProcess.Items.DoesItemExistInRecipe(item);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// check to see if an item is part of a promotion currently or in the future
        /// </summary>
        /// <param name="posId"></param>
        /// <returns></returns>
        private int GetPromotionStatusForItem(string posId)
        {
            int promoStatus = 0;
            try
            {
                foreach (PromotionItem li in PromotionsItems)
                {
                    // check for the posid in the items xml string
                    if (li.PromotionItemsXml.Contains("posid=\"" + posId + "\""))
                    {
                        // the promotion is occurring in the future
                        if (li.PromotionFromDate > DateTime.Today)
                        {
                            promoStatus = (int)ItemPromotionStatus.Future;
                        }
                        else if (li.PromotionFromDate <= DateTime.Today && li.PromotionToDate >= DateTime.Today)
                        {
                            promoStatus = (int)ItemPromotionStatus.Current;
                        }
                    }
                }
            }
            catch
            {
                return promoStatus;
            }

            return promoStatus;
        }

        private void CopyItem(string identifier)
        {
            OrderProcess.Item.Item item = null;
            ViewState["ItemIdentifier"] = identifier;
            //Current item is driven by the ItemIdentifier in the ViewState
            item = GetCurrentItem();
            HandlePanel(pnlEditor);

            //Now get a new blank item
            ViewState["ItemIdentifier"] = string.Empty;
            PopulateNode();

            //right now, the viewstate for the item identifier is blank, so it will return the new blank one.
            OrderProcess.Item.Item newItem = GetCurrentItem();
            OrderProcess.Item.Item.CopyFrom(item, newItem, false, false);

            //We copied all the values from the source item, now clear out the unique identifiers so we load the correct item.
            newItem.POSId = string.Empty;
            newItem.Identifier = string.Empty;

            ShowBasicOrAdvance();
            LoadEditor();
        }

        public OrderProcess.Item.Item GetCurrentItem()
        {
            // Get item and create copy of item if this version isn't currently a copy.
            OrderProcess.Item.Item oldItem = CurrentMenuValues.CurrentOrderProcess.Items.FindItemRecursive(ViewState["ItemIdentifier"].ToString());
            //  Here is the exception
            if (!oldItem.ContainingOrderProcess.IsSavedCopy)
            {
                // Return a clone that is saved copy version. Reset the in viewstate ID for the current edit record.
                OrderProcess.Item.Item newItem = oldItem.Clone(CurrentMenuValues.CurrentOrderProcess);
                ViewState["ItemIdentifier"] = newItem.Identifier;
                return newItem;
            }

            return oldItem;
        }

        public OrderProcess.Item.Item GetItemForEdit(string identifier, bool forceCopy)
        {
            // Get item and create copy of item if this version isn't currently a copy.
            OrderProcess.Item.Item oldItem = CurrentMenuValues.CurrentOrderProcess.Items.FindItemRecursive(identifier);
            if (oldItem != null && !oldItem.ContainingOrderProcess.IsSavedCopy && forceCopy)
            {
                // Return a clone that is saved copy version. Reset the in viewstate ID for the current edit record.
                OrderProcess.Item.Item newItem = oldItem.Clone(CurrentMenuValues.CurrentOrderProcess);
                return newItem;
            }

            return oldItem;
        }

        private void PopulateNode()
        {
            if (ViewState["ItemIdentifier"] == null || ViewState["ItemIdentifier"].ToString().Length == 0)
            {
                // Remove any old blank item.
                if (CurrentMenuValues.CurrentOrderProcess.Items.ContainsKey(""))
                {
                    CurrentMenuValues.CurrentOrderProcess.UnTrackItem(CurrentMenuValues.CurrentOrderProcess.Items[""]);
                    CurrentMenuValues.CurrentOrderProcess.Items.Remove("");
                }

                OrderProcess.Item.Item item = new NEXTEP.Gateway.OrderProcess.Item.Item(CurrentMenuValues.CurrentOrderProcess);
                item.Identifier = "";
                CurrentMenuValues.CurrentOrderProcess.Items.Add(item.Identifier, item);
                ViewState["ItemIdentifier"] = item.Identifier;
            }
        }

        private void SetPrevNextStateForItem()
        {
            try
            {
                btnItemPrev.Visible = false;
                btnItemNext.Visible = false;
                lblItemPageNumber.Visible = false;

                if (ViewState["ItemIdentifier"] == null || ViewState["ItemIdentifier"].ToString().Length == 0)
                {
                    btnItemPrev.Visible = false;
                    btnItemNext.Visible = false;
                    lblItemPageNumber.Visible = false;
                }
                else
                {
                    btnItemPrev.Visible = true;
                    btnItemNext.Visible = true;
                    lblItemPageNumber.Visible = true;

                    System.Collections.Generic.Dictionary<string, int> itemDict = (System.Collections.Generic.Dictionary<string, int>)Session["ItemPaging"];
                    int index = itemDict[ViewState["ItemIdentifier"].ToString()];

                    btnItemPrev.Enabled = (index > 0);
                    btnItemNext.Enabled = (index < itemDict.Count - 1);
                    lblItemPageNumber.Text = (index + 1).ToString() + " of " + itemDict.Count;
                }
            }
            catch (Exception ex)
            {
                btnItemPrev.Visible = false;
                btnItemNext.Visible = false;
                lblItemPageNumber.Visible = false;
                base.HandleException(ex);
            }
        }

        private string GetItemFilter()
        {
            System.Text.StringBuilder filterCriteria = new System.Text.StringBuilder();

            if (ViewState["SearchFor"] != null)
            {
                string searchFor = ViewState["SearchFor"].ToString();
                filterCriteria.Append("(SearchText Like '%" + searchFor.ToLower() + "%')");

            }
            if (txtPriceSearch.Value != null && txtPriceSearch.Value > 0)
            {
                string priceSearchValue = txtPriceSearch.Value.Value.ToString("########.00");
                filterCriteria.Append(" AND (Price = '" + priceSearchValue + "' OR Prices LIKE '%" + priceSearchValue + "%')");
            }

            if (icpSearch.SelectedItemClass != null)
            {
                //If the parent item classid == new guid, then they only have the Category selected.
                //Return items that match that category, whether they only have used the category or have used the category as well as an unentered subcategory.
                if (icpSearch.SelectedItemClass.ParentItemClassId == new Guid())
                {
                    filterCriteria.Append(" AND (ParentItemClassId = '" + icpSearch.ItemClassId + "' OR ItemClassId = '" + icpSearch.ItemClassId + "')");
                }
                else
                {
                    //they have both a category and a sub category selected, use both for criteria. Only look for complete matches.
                    filterCriteria.Append(" AND (ParentItemClassId = '" + icpSearch.SelectedItemClass.ParentItemClassId + "' AND ItemClassId = '" + icpSearch.ItemClassId + "')");
                }

            }

            if (ddlItemStatusFilter.SelectedIndex == 1)
            {
                filterCriteria.Append(" AND Enabled = 'True'");
            }
            else if (ddlItemStatusFilter.SelectedIndex == 2)
            {
                filterCriteria.Append(" AND Enabled = 'False'");
            }

            if (CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess != null)
            {
                int overrideSelection = int.Parse(ddlOverride.SelectedValue);
                if (overrideSelection > -1)
                {
                    if (overrideSelection == 1)
                    {
                        filterCriteria.Append(" AND (OverrideState = 1 or OverrideState = 2)");
                    }
                    else
                    {
                        filterCriteria.Append($" AND (OverrideState = " + overrideSelection + " )");
                    }
                }
            }


            return filterCriteria.ToString();
        }

        private void SetPagingControls()
        {
            DataTable dt = (DataTable)HttpContext.Current.Session["FilteredItemDataSource"]; //ItemDataSource has all of the items, not just the filtered items.  Use FilteredItemDataSource to get the filtered items.

            if (dt != null)
            {

                dt.DefaultView.RowFilter = GetItemFilter();

                DataTable sortedTable = dt.DefaultView.ToTable();

                sortedTable.DefaultView.Sort = Session["ItemSortCol"].ToString() + " " + Session["ItemSortDirection"].ToString();


                sortedTable = sortedTable.DefaultView.ToTable();

                TotalItems.Value = sortedTable.Rows.Count.ToString();

                System.Collections.Generic.Dictionary<string, int> itemDict = new System.Collections.Generic.Dictionary<string, int>(dt.DefaultView.Table.Rows.Count);

                int i = 0;

                HttpContext.Current.Session["ItemDataSourceSorted"] = sortedTable;

                foreach (DataRow dr in sortedTable.Rows)
                {
                    itemDict.Add(dr["Identifier"].ToString(), i);
                    i++;
                }

                Session["ItemPaging"] = itemDict;
            }
        }

        #endregion


        #region pnlEditor Sidebar Events

        protected void btnRecipe_Click(object sender, EventArgs e)
        {
            UpdateActiveSubButton(btnRecipe);
            HandleTab(tabRecipe);
        }

        protected void btnUDF_Click(object sender, EventArgs e)
        {
            HandleTab(tabUDF);
        }

        protected void btnNutrtionalInfo_Click(object sender, EventArgs e)
        {
            UpdateActiveSubButton(btnNutrtionalInfo);
            HandleTab(tabNutritionalInfo);
        }

        protected void btnAllergies_Click(object sender, EventArgs e)
        {
            UpdateActiveSubButton(btnAllergies);
            HandleTab(tabAllergies);
        }


        protected void btnCorporateOveride_Click(object sender, EventArgs e)
        {
            RevertAllSubButtonColors();
            btnCorporateOveride.BackColor = ColorTranslator.FromHtml("#002454");
            btnCorporateOveride.ForeColor = Color.White;
            HandleTab(tabCorporateOverrides);
        }

        #endregion


        #region panel handles

		protected void HandlePanel(Control showPanel)
		{
			pnlEditor.Visible = false;
			pnlList.Visible = false;

            showPanel.Visible = true;
        }

        protected void HandleCorpButton(Item item)
        {
            foreach (Control control in btnCorporateOveride.Controls)
            {
                btnCorporateOveride.Controls.Remove(control);
            }

            if (item.OverrideState != Item.OverrideStates.Local)
            {
                if (item.OverrideState == Item.OverrideStates.Override)
                {
                    btnCorporateOveride.Style.Add("padding", "5px 12px");
                    Label label = new Label();
                    label.Text = "CORPORATE ";
                    btnCorporateOveride.Controls.Add(label);
                    Image corpItemImage = new Image();
                    corpItemImage.ToolTip = "Item Has Corporate Overrides.";
                    corpItemImage.ImageUrl = "~/Images/Checked-Blue.png";
                    btnCorporateOveride.Controls.Add(corpItemImage);
                }
                else
                {
                    btnCorporateOveride.Style.Add("padding", "5px 12px");
                    Label label = new Label();
                    label.Text = "CORPORATE ";
                    btnCorporateOveride.Controls.Add(label);
                    Image corpItemImage = new Image();
                    corpItemImage.ToolTip = "Item Is Controlled By A Corporate Item";
                    corpItemImage.ImageUrl = "~/Images/Checked.png";
                    btnCorporateOveride.Controls.Add(corpItemImage);
                }
            }
            else
            {
                Label label = new Label();
                label.Text = "CORPORATE ";
                btnCorporateOveride.Controls.Add(label);
            }
        }

        protected void HandleTab(Panel showTab, string lblText = null)
        {
            Item item = GetCurrentItem();
            if (showTab != tabCorporateOverrides)
            {
                HandleCorpButton(item);
            }

            lblTitle.Text = showTab.ID.Replace("tab", "");

            switch (showTab.ID)
            {
                case "tabNutritionalInfo":
                    lblTitle.Text = "Nutritional Info";
                    break;
                case "tabAllergies":
                    lblTitle.Text = "Allergens & Dietary";
                    break;
                case "tabCorporateOverrides":
                    lblTitle.Text = "Corporate Overrides";
                    break;
                case "tabAssignedTo":
                    lblTitle.Text = "Assigned To";
                    break;
                case "tabUPC":
                    lblTitle.Text = "UPC Codes";
                    break;
                case "tabSuggestedMod":
                    lblTitle.Text = "Suggested Modifiers";
                    break;
                case "tabAutoModifiers":
                    lblTitle.Text = "Auto Modifiers";
                    break;
                case "tabOrdering":
                    lblTitle.Text = "Ordering";
                    break;
                case "tabGeneral":
                    lblTitle.Text = lblText;
                    break;
            }

            lblTitle.Text += " - " + ViewState["ItemIdentifier"].ToString();

            if (item.Texts.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.ButtonText) && item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.ButtonText].ContainsKey("English"))
            {
                lblTitle.Text += " - " + item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.ButtonText]["English"].ItemText;
            }

            tabGeneral.Visible = false;           
            tabOrdering.Visible = false;
            tabRecipe.Visible = false;
            tabUDF.Visible = false;
            tabNutritionalInfo.Visible = false;
            tabAllergies.Visible = false;
            tabCorporateOverrides.Visible = false;
            tabAutoModifiers.Visible = false;
            tabOverrides.Visible = false;
            tabTaxation.Visible = false;

            if (CurrentLocation.Country.Equals("CA"))
            {
                tabTaxationCanadaDiv.Visible = true;
            }
            else
            {
                tabTaxationCanadaDiv.Visible = false;
            }

            showTab.Visible = true;
            ViewState["SelectedTab"] = showTab.ID;
        }

        #endregion


        #region pnlEditor Events
        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            //rebind to the objects
            rgItems.Rebind();
            HandlePanel(pnlList);
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            if (SaveItem())
            {
                //rebind to the objects
                RefreshItemsCache();
                rgItems.Rebind();
                HandlePanel(pnlList);
            }
            else
            {
                SetPrevNextStateForItem();
            }
        }
        protected void btnItemPrev_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveItem())
                {
                    // Move to the prior record on save.
                    System.Collections.Generic.Dictionary<string, int> itemDict = (System.Collections.Generic.Dictionary<string, int>)Session["ItemPaging"];
                    int index = itemDict[ViewState["ItemIdentifier"].ToString()];

                    if (index > 0)
                    {
                        index--;
                    }

                    DataTable dt = (DataTable)HttpContext.Current.Session["ItemDataSourceSorted"];
                    ViewState["ItemIdentifier"] = dt.DefaultView.Table.Rows[index]["Identifier"];
                    HandlePanel(pnlEditor);
                    PopulateNode();
                    if (ViewState["SelectedTab"] != null)
                    {
                        Panel selectedPanel = (Panel)pnlEditor.FindControl(ViewState["SelectedTab"].ToString());
                        if (selectedPanel != null)
                        {
                            HandleTab(selectedPanel);
                        }
                        else
                        {
                            ShowBasicOrAdvance();
                        }
                    }
                    else
                    {
                        ShowBasicOrAdvance();
                    }
                    LoadEditor();
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnItemNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveItem())
                {
                    System.Collections.Generic.Dictionary<string, int> itemDict = (System.Collections.Generic.Dictionary<string, int>)Session["ItemPaging"];
                    int index = itemDict[ViewState["ItemIdentifier"].ToString()];

                    if (index < itemDict.Count - 1)
                    {
                        index++;
                    }

                    DataTable dt = (DataTable)HttpContext.Current.Session["ItemDataSourceSorted"];
                    ViewState["ItemIdentifier"] = dt.DefaultView.Table.Rows[index]["Identifier"];

                    HandlePanel(pnlEditor);
                    PopulateNode();

                    if (ViewState["SelectedTab"] != null)
                    {
                        Panel selectedPanel = (Panel)pnlEditor.FindControl(ViewState["SelectedTab"].ToString());
                        if (selectedPanel != null)
                        {
                            HandleTab(selectedPanel);
                        }
                        else
                        {
                            ShowBasicOrAdvance();
                        }
                    }
                    else
                    {
                        ShowBasicOrAdvance();
                    }
                    LoadEditor();
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        #endregion


        #region pnlEditor Helpers
        private List<string> GetRequiredAttributesforItem(OrderProcess.Item.Item item)
        {
            string RequiredAttributes = Modules.GetSettingByCompanyId(CompanyId, "RequiredAttributes", "");
            if (RequiredAttributes.Length > 0)
            {
                string whatToParse = "";

                foreach (char c in RequiredAttributes)
                {
                    if (c == ',' | c == ';' | char.IsLetterOrDigit(c))
                    {
                        whatToParse += c;
                    }
                }
                char[] delimiterChars = { ',', ';' };
                return whatToParse.Split(delimiterChars, StringSplitOptions.RemoveEmptyEntries).ToList<string>();
            }
            return null;
        }
        private void ShowRequiredAttributePlaceHolders()
        {
            OrderProcess.Item.Item item = GetCurrentItem();
            var requiredAttributes = GetRequiredAttributesforItem(item);
            if (requiredAttributes != null)
            {
                foreach (string requiredAttribute in requiredAttributes)
                {
                    string attribHolder = item.GetValueForAttribute(requiredAttribute);

                    if (attribHolder == null || attribHolder.Length == 0)
                    {
                        item.UpdateAttribute(requiredAttribute, "");
                    }
                }
            }
        }
        private bool SaveItem()
        {
            string posId = (string.IsNullOrWhiteSpace(txtPOSId.Text)) ? string.Empty : txtPOSId.Text.Trim();

            //Validation on if the item is numeric. There is already a validator on the page but this is a just incase.
            string numericPosIdsValuesOnly = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyId(CurrentCompany.CompanyId, "NumericPosid", "false");
            if (numericPosIdsValuesOnly.Trim().ToLower() == "true")
            {
                int posIdInt = -1;
                bool isInt = int.TryParse(posId, out posIdInt);
                if (!isInt || posIdInt < 0)
                {
                    AddNotificationMsg("POSID", $"The POSID: {posId} is required to be numeric and a positive number. ");
                    return false;
                }

            }
            OrderProcess.Item.Item item = GetCurrentItem();

            lblError.Text = "";
            var requiredAttributes = GetRequiredAttributesforItem(item);
            if (requiredAttributes != null)
            {
                if (requiredAttributes != null && requiredAttributes.Count > 0)
                {
                    foreach (string requiredAttribute in requiredAttributes)
                    {
                        string attribHolder = item.GetValueForAttribute(requiredAttribute);

                        if (attribHolder == null || attribHolder.Length == 0)
                        {

                            lblError.Text = $"The {requiredAttribute} attribute is required for all items.";
                            LoadAttributes(item);
                            HandleTab(tabGeneral);
                            return false;
                        }
                    }
                }
            }

            //Blank button text was causing issues with NEXTEP Mobile, so we are making sure it is populated before we move forward
            if (string.IsNullOrWhiteSpace(txtButtonText.Text))
            {
                lblError.Text = "The Button Text is required.";
                return false;
            }

            if (posId == string.Empty)
            {
                txtPOSId.Text = string.Empty;
                lblError.Text = "The POSID is required.";
                return false;
            }

            if (trIdentifier.Visible && string.IsNullOrWhiteSpace(txtIdentifier.Text))
            {
                lblError.Text = "The Identifier is required.";
                return false;
            }

            if (!trIdentifier.Visible && item.Parent == null)
            {
                txtIdentifier.Text = txtPOSId.Text;
            }

            string oldPosId = item.POSId;
            if (oldPosId != posId)
            {
                //see if there is an item that has this posid (not counting this item)
                OrderProcess.Item.Item positem = CurrentMenuValues.CurrentOrderProcess.Items.FindByPOSIDRecursive(posId, item);
                if (positem != null)
                {
                    lblError.Text = "The POSID is already in use.";
                    return false;
                }
            }

            if (Modules.GetDataBaseType(CompanyId) == Modules.DataBaseType.Deli
                && !chkPound.Checked && !chkSlice.Checked && !chkContainer.Checked && !chkQuantity.Checked
                && ddlItemType.SelectedValue.ToLower() == "item")
            {

                lblError.Text = "Either Pound, Slice, Quantity, or Container must be checked when Item Type is set to \"Item\"";
                return false;
            }

            string oldIdentifier = item.Identifier;
            if (oldIdentifier != txtIdentifier.Text)
            {
                // Remove any existing item that has this identifier. this could happen if the user is adding back an item that was deleted.
                if (oldIdentifier != null && oldIdentifier.Length > 0 && CurrentMenuValues.CurrentOrderProcess.Items.ContainsKey(txtIdentifier.Text))
                {
                    if (CurrentMenuValues.CurrentOrderProcess.Items[txtIdentifier.Text].IsSuppressed)
                    {
                        CurrentMenuValues.CurrentOrderProcess.Items.Remove(txtIdentifier.Text);
                    }
                    else
                    {
                        lblError.Text = "An item with this Identifier already exists.";
                        return false;
                    }
                }

                if (CurrentMenuValues.CurrentOrderProcess.Items.ContainsKey(oldIdentifier))
                {
                    CurrentMenuValues.CurrentOrderProcess.WeAreNotForcingAFullPublish = false;
                    CurrentMenuValues.CurrentOrderProcess.Items.Remove(oldIdentifier);
                }


                item.Identifier = txtIdentifier.Text;
                if (!CurrentMenuValues.CurrentOrderProcess.Items.ContainsKey(item.Identifier))
                {
                    CurrentMenuValues.CurrentOrderProcess.Items.Add(item.Identifier, item);
                    ViewState["ItemIdentifier"] = item.Identifier;
                }
            }

            SaveLanguageText(ViewState["languageId"].ToString(), item);

            SaveDetails(item);
            SaveAllergiesAndDietary(item);
            SaveUDF(item);

            SaveOverlays(item);

            SaveNutritionalInfo(item);

            if (oldPosId != null && oldPosId.Length > 0 && oldPosId != posId)
            {
                System.Collections.Generic.Dictionary<string, int> itemDict = (System.Collections.Generic.Dictionary<string, int>)Session["ItemPaging"];
                if (itemDict.ContainsKey(oldPosId))
                {
                    int index = itemDict[oldPosId];
                    itemDict.Remove(oldPosId);
                    if (!itemDict.ContainsKey(posId))
                    {
                        itemDict.Add(posId, index);
                    }
                }
            }

            if (oldPosId != null && 
                oldPosId.Length > 0 && oldPosId != posId && 
                CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.LocalItemEdit)
            {
                try
                {
                    //find any items that point this item as it's less/more/none/extra item
                    UpdateItemsUsingPOSInAttribute(oldPosId, posId, "Less Item");
                    UpdateItemsUsingPOSInAttribute(oldPosId, posId, "More Item");
                    UpdateItemsUsingPOSInAttribute(oldPosId, posId, "None Item");
                    UpdateItemsUsingPOSInAttribute(oldPosId, posId, "Extra Item");
                    UpdateItemsUsingPOSInAttribute(oldPosId, posId, "No Item");

                    UpdateItemInRecipe(oldIdentifier, item.Identifier, CurrentMenuValues.CurrentOrderProcess);

                   ChangePOSID change = new ChangePOSID(CurrentCompany, CurrentLocation, Session["LocationMenuId"].ToString());
                    change.UpdateMenus(oldPosId, oldIdentifier, posId, item.Identifier);
                }
                catch (Exception ex)
                {
                    HandleException(ex);
                }
            }

            CurrentMenuValues.CurrentOrderProcess.TrackChangedItem(item);

            return (lblError.Text.Length == 0);
        }

        /// <summary>
        /// will search for items using the oldposid and update to use the new posid.... using the given attribute name
        /// </summary>
        private void UpdateItemsUsingPOSInAttribute(string oldPosId, string posId, string attributeName)
        {
            try
            {
                XmlDocument itemsXml = CurrentMenuValues.GetLoadedItemsXml();
                XmlNodeList attributeList = itemsXml.DocumentElement.SelectNodes($"./ITEM/ATTRIBUTE[@name = '{attributeName}' and @value = '{oldPosId}']");
                XmlElement itemXml;
                foreach (XmlElement attributeXml in attributeList)
                {
                    itemXml = (XmlElement)attributeXml.ParentNode;

                    //this item was using the old posid for this attirbute! update the attribute on this item
                    OrderProcess.Item.Item item = GetItemForEdit(itemXml.GetAttribute("posid"), true);
                    item.UpdateAttribute(attributeName, posId);
                    CurrentMenuValues.CurrentOrderProcess.TrackChangedItem(item);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public void UpdateItemInRecipe(string oldIdentifier, string newIdentifier, OrderProcess.OrderProcess op)
        {
            try
            {
                foreach (OrderProcess.Item.Item item in op.Items.Values)
                {
                    if (!item.IsOverridden)
                    {
                        OrderProcess.Item.Recipe recipe = item.GetRecipeByPosid(oldIdentifier);
                        if (recipe != null)
                        {
                            OrderProcess.Item.Item newItem = GetItemForEdit(item.Identifier, true);

                            //remove and add with new id
                            item.RemoveRecipe(oldIdentifier);
                            newItem.UpdateRecipe(newIdentifier, recipe.UseQuantity, null);
                            CurrentMenuValues.CurrentOrderProcess.TrackChangedItem(newItem);
                        }


                        OrderProcess.Item.SuggestedModifier suggested = item.GetSuggestedModByPosid(oldIdentifier);
                        if (suggested != null)
                        {
                            OrderProcess.Item.Item newItem = GetItemForEdit(item.Identifier, true);

                            //remove and add with new id
                            item.RemoveSuggestedMod(oldIdentifier);
                            newItem.UpdateSuggestedMod(newIdentifier, null);
                            CurrentMenuValues.CurrentOrderProcess.TrackChangedItem(newItem);
                        }
                    }
                }

                if (op.IsSavedCopy && op.NonSavedCopyOrderProcess != null)
                {
                    UpdateItemInRecipe(oldIdentifier, newIdentifier, op.NonSavedCopyOrderProcess);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }




        #endregion


        #region pnlList and Text Shared Methods

        private void LoadLanguageText(string languageId, OrderProcess.Item.Item item)
        {
            try
            {
                //                OrderProcess.Item.Text text;
                if (item.Texts.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.ButtonText) && item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.ButtonText].ContainsKey(languageId))
                {
                    txtButtonText.Text = item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.ButtonText][languageId].ItemText;
                }
                else
                {
                    txtButtonText.Text = "";
                }

                if (item.Texts.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.POSText) && item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.POSText].ContainsKey(languageId))
                {
                    txtPosText.Text = item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.POSText][languageId].ItemText;
                }
                else
                {
                    txtPosText.Text = "";

                }

                if (item.Texts.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.ReceiptText) && item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.ReceiptText].ContainsKey(languageId))
                {
                    txtReceiptText.Text = item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.ReceiptText][languageId].ItemText;
                }
                else
                {
                    txtReceiptText.Text = "";
                }

                if (item.Texts.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.KitchenText) && item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.KitchenText].ContainsKey(languageId))
                {
                    txtKitchenText.Text = item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.KitchenText][languageId].ItemText;
                }
                else
                {
                    txtKitchenText.Text = "";
                }

                if (item.Texts.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.Description) && item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.Description].ContainsKey(languageId))
                {
                    txtDescription.Text = item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.Description][languageId].ItemText;
                }
                else
                {
                    txtDescription.Text = "";
                }

                if (item.Texts.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.MenuBoardDescription) && item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.MenuBoardDescription].ContainsKey(languageId))
                {
                    txtMenuBoardDescription.Text = item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.MenuBoardDescription][languageId].ItemText;
                }
                else
                {
                    txtMenuBoardDescription.Text = "";
                }

                if (item.Texts.ContainsKey(Text.TextType.LTOText) && item.Texts[Text.TextType.LTOText].ContainsKey(languageId))
                {
                    txtLTOText.Text = item.Texts[Text.TextType.LTOText][languageId].ItemText;
                }
                else
                {
                    txtLTOText.Text = "";
                }

                if (item.Texts.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.MenuBoardText) && item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.MenuBoardText].ContainsKey(languageId))
                {
                    txtMenuBoardText.Text = item.Texts[NEXTEP.Gateway.OrderProcess.Item.Text.TextType.MenuBoardText][languageId].ItemText;
                }
                else
                {
                    txtMenuBoardText.Text = "";
                }

                if (ddlLanguage != null)
                {
                    ddlLanguage.SelectedValue = languageId;
                }
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                HandlePanel(pnlList);
            }
        }

        private void SaveLanguageText(string languageId, OrderProcess.Item.Item item)
        {
            // Make sure all the language objects exists and add them if they don't for this language.
            CheckForLanguage(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.ButtonText, languageId, item);
            CheckForLanguage(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.POSText, languageId, item);
            CheckForLanguage(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.KitchenText, languageId, item);
            CheckForLanguage(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.Description, languageId, item);
            CheckForLanguage(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.MenuBoardDescription, languageId, item);
            CheckForLanguage(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.LTOText, languageId, item);
            CheckForLanguage(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.MenuBoardText, languageId, item);
            CheckForLanguage(NEXTEP.Gateway.OrderProcess.Item.Text.TextType.ReceiptText, languageId, item);

            // Update the text to match the controls.
            item.Texts[OrderProcess.Item.Text.TextType.ButtonText][languageId].ItemText = txtButtonText.Text;
            item.Texts[OrderProcess.Item.Text.TextType.POSText][languageId].ItemText = txtPosText.Text;
            item.Texts[OrderProcess.Item.Text.TextType.Description][languageId].ItemText = txtDescription.Text;
            item.Texts[OrderProcess.Item.Text.TextType.KitchenText][languageId].ItemText = txtKitchenText.Text;
            item.Texts[OrderProcess.Item.Text.TextType.MenuBoardDescription][languageId].ItemText = txtMenuBoardDescription.Text;
            item.Texts[OrderProcess.Item.Text.TextType.LTOText][languageId].ItemText = txtLTOText.Text;
            item.Texts[OrderProcess.Item.Text.TextType.MenuBoardText][languageId].ItemText = txtMenuBoardText.Text;
            item.Texts[OrderProcess.Item.Text.TextType.ReceiptText][languageId].ItemText = txtReceiptText.Text;
        }

        /// <summary>
        /// Add the language to the item object if it doesn't exist.
        /// </summary>
        private void CheckForLanguage(OrderProcess.Item.Text.TextType textType, string languageId, OrderProcess.Item.Item item)
        {
            System.Collections.Generic.SortedDictionary<string, OrderProcess.Item.Text> textLang;
            if (!item.Texts.ContainsKey(textType))
            {
                textLang = new System.Collections.Generic.SortedDictionary<string, OrderProcess.Item.Text>();
                item.Texts.Add(textType, textLang);
            }

            textLang = item.Texts[textType];

            if (!textLang.ContainsKey(languageId))
            {
                OrderProcess.Item.Text text = new NEXTEP.Gateway.OrderProcess.Item.Text(item.ContainingOrderProcess);
                text.Type = textType;
                text.LanguageId = languageId;
                textLang.Add(languageId, text);
            }
        }

        private void EnableRequiredPrice(string itemType)
        {
            if (itemType == "Item")
            {
                rfvPrice.Enabled = true;
            }
            else
            {
                rfvPrice.Enabled = false;
            }
        }

        #endregion


        #region Text

        protected void ddlItemType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlItemType = (DropDownList)sender;
            EnableRequiredPrice(ddlItemType.SelectedValue);
        }



        protected void ddlLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlLanguage = (DropDownList)sender;
            SaveLanguageText(ViewState["languageId"].ToString(), GetCurrentItem());

            ViewState["languageId"] = ddlLanguage.SelectedValue;
            LoadLanguageText(ddlLanguage.SelectedValue, GetCurrentItem());
        }

        #endregion


        #region Details

        private void LoadDetails(OrderProcess.Item.Item item)
        {
            try
            {
                rgAssignedTo.Rebind();
                if (ViewState["ItemIdentifier"].ToString().Length == 0 || canEditItemPosId)
                {
                    txtPOSId.Enabled = true;
                }
                else
                {
                    txtPOSId.Enabled = false;
                    txtPOSId.BackColor = System.Drawing.Color.LightGray;
                }
                
                if (!canEditItems)
                {
                    ddlItemType.Enabled = false;
                    ddlItemType.BackColor = System.Drawing.Color.LightGray;
                    ddlDayPart.Enabled = false;
                    ddlDayPart.BackColor = System.Drawing.Color.LightGray;
                    txtButtonText.Enabled = false;
                    txtButtonText.BackColor = System.Drawing.Color.LightGray;
                }

                if (!canEditItemDescription)
                {
                    txtDescription.Enabled = false;
                    txtDescription.BackColor = System.Drawing.Color.LightGray;
                    txtMenuBoardDescription.Enabled = false;
                    txtMenuBoardDescription.BackColor = System.Drawing.Color.LightGray;
                }

                if (ThirdPartyMenuSyncSettings.SyncIsEnabled && ThirdPartyMenuSyncSettings.SyncText)
                {
                    txtButtonText.Enabled = false;
                    txtButtonText.BackColor = System.Drawing.Color.LightGray;
                }

                Boolean noUnitOfMeasureFound = true;

                chkPound.Checked = false;
                chkContainer.Checked = false;
                chkSlice.Checked = false;
                chkQuantity.Checked = false;



                btnNutrtionalInfo.Visible = true;

                if (CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess != null)
                {
                    btnCorporateOveride.Visible = true;
                    btnCorporateOveride.Visible = true;
                }
                else
                {
                    btnCorporateOveride.Visible = false;
                    btnCorporateOveride.Visible = false;
                    tabCorporateOverrides.Visible = false;
                }

                btnOverrides.Visible = (CurrentMenuValues.CurrentOrderProcess.IsAbstract);

                txtPOSId.Text = item.POSId;
                txtIdentifier.Text = item.Identifier;
                lblIdenfierLabel.Text = item.Identifier;

                // Only allows edit of this field if there is no parent for this item and this is a corp item
                if (item.Parent == null && CurrentMenuValues.CurrentOrderProcess.IsAbstract)
                {
                    trIdentifier.Visible = true;
                    lblIdenfierLabel.Visible = false;
                }
                else if (item.Parent != null)
                {
                    lblIdenfierLabel.Visible = true;
                    trIdentifier.Visible = false;
                }
                else
                {
                    lblIdenfierLabel.Visible = false;
                    trIdentifier.Visible = false;
                }

                txtPrice.Text = (item.GetFirstPrice().ItemPrice ?? 0.00m).ToString("########.00");

                string imageName = "";
                if (item.Media.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.ButtonImage))
                {
                    imageName = item.Media[NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.ButtonImage].FileName;
                    if (!imageName.Contains("."))
                    {
                        imageName += ".swf";
                    }
                }

                ddoverlayselect.DataBind();

                LoadImages(ddlImage, imageName.ToLower().StartsWith("shared"), false);

                ListItem itmImage = ddlImage.Items.FindByValue(imageName);
                SelectItemOrEmpty(ddlImage, itmImage);
                SetPreviewImageName(imageName);

                string menuImage = "";
                if (item.Media.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.MenuBoardImage))
                {
                    menuImage = item.Media[NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.MenuBoardImage].FileName;
                    if (menuImage.Length > 0 && !menuImage.Contains("."))
                    {
                        menuImage += ".swf";
                    }
                }

                LoadImages(ddlMenuBoardImage, menuImage.ToLower().StartsWith("shared"), true);

                itmImage = ddlMenuBoardImage.Items.FindByValue(menuImage);
                SelectItemOrEmpty(ddlMenuBoardImage, itmImage);
                SetPreviewImageName2(menuImage);

                ddlItemType.DataBind();
                if (item.Type == OrderProcess.Item.Item.ItemType.Item)
                {
                    ddlItemType.SelectedValue = "Item";
                }
                else
                {
                    ddlItemType.SelectedValue = "Modifier";
                }

                ddlDayPart.DataBind();
                ListItem itmDayPart = ddlDayPart.Items.FindByValue(item.DayPart);
                if (itmDayPart != null)
                {
                    ddlDayPart.SelectedValue = itmDayPart.Value;
                }
                ddlBuildGroup.DataBind();
                ListItem itmBuildGroup = ddlBuildGroup.Items.FindByValue(item.BuildGroup);
                if (itmBuildGroup != null)
                {
                    ddlBuildGroup.SelectedValue = itmBuildGroup.Value;
                }

                txtPrepTime.Text = (item.PrepTime == null) ? "" : item.PrepTime.ToString();

                chkUnit.Checked = item.IsUnit ?? false;
                chkAlcohol.Checked = item.IsAlcohol ?? false;
                chkUpsell.Checked = item.IsUpSell ?? false;
                chkEmployee.Checked = item.IsEmployeeOnly ?? false;
                chkDiscount.Checked = item.IsDiscount ?? false;
                chkLookupOnly.Checked = item.IsLookupOnly ?? false;
                chkSampleSlice.Checked = item.IsSampleSlice ?? false;

                chkSale.Checked = false;
                chkNew.Checked = false;

                string saleVal = item.GetValueForAttribute("Sale");
                string newVal = item.GetValueForAttribute("New");
                string highlight = item.GetValueForAttribute("highlight");
                string allergywarning = item.GetValueForAttribute("allergywarning");
                string taxExempt = item.GetValueForAttribute("Tax Exempt");
                string taxUnitQty = item.GetValueForAttribute("UnitQty");
                string taxCanadaProfile = item.GetValueForAttribute("CATax");

                if (!string.IsNullOrEmpty(saleVal))
                {
                    chkSale.Checked = saleVal.ToLower() == "true";
                }

                if (!string.IsNullOrEmpty(newVal))
                {
                    chkNew.Checked = newVal.ToLower() == "true";
                }

                if (!string.IsNullOrEmpty(highlight))
                {
                    chkHighlight.Checked = (highlight.ToLower() == "true");
                    item.RemoveAttribute("highlight");
                }

                if (!string.IsNullOrEmpty(allergywarning))
                {
                    chkAllergy.Checked = (allergywarning.ToLower() == "true");
                    item.RemoveAttribute("allergywarning");
                }

                if (!string.IsNullOrEmpty(taxExempt))
                {
                    taxationAlwaysTaxExemptchk.Checked = taxExempt.ToLower() == "true";
                }
                else
                {
                    taxationAlwaysTaxExemptchk.Checked = false;
                }

                int qty = 1;
                if (!string.IsNullOrEmpty(taxUnitQty))
                {

                    if (int.TryParse(taxUnitQty, out qty))
                    {
                        if (qty > 1 && qty <= 99)
                        {
                            taxationGeneralUnitQty.Text = qty.ToString();
                        }
                    }
                    else
                    {
                        taxationGeneralUnitQty.Text = "1";
                    }
                }
                else
                {
                    taxationGeneralUnitQty.Text = qty.ToString();
                }

                if (!string.IsNullOrEmpty(taxCanadaProfile) && ddlTaxationCanadaTaxProfile.Items.FindByValue(taxCanadaProfile) != null)
                {
                    ddlTaxationCanadaTaxProfile.SelectedValue = taxCanadaProfile;
                }
                else
                {
                    ddlTaxationCanadaTaxProfile.SelectedValue = "-1";
                }
                
                ddlCoupon.Items.Clear();
                ddlCoupon.AppendDataBoundItems = true;
                ddlCoupon.Items.Add(new ListItem(""));
                ddlCoupon.DataBind();

                ListItem itmCoupon = null;
                if (item.Media.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.CouponImage))
                {
                    itmCoupon = ddlCoupon.Items.FindByValue(item.Media[NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.CouponImage].FileName);
                }
                if (itmCoupon != null)
                {
                    itmCoupon.Selected = true;
                }

                foreach (OrderProcess.Item.UOM uom in item.UOMs)
                {
                    switch (uom.Type)
                    {
                        case NEXTEP.Gateway.OrderProcess.Item.UOM.UOMType.Container:
                            chkContainer.Checked = true;
                            noUnitOfMeasureFound = false;
                            break;
                        case NEXTEP.Gateway.OrderProcess.Item.UOM.UOMType.Pound:
                            chkPound.Checked = true;
                            noUnitOfMeasureFound = false;
                            break;
                        case NEXTEP.Gateway.OrderProcess.Item.UOM.UOMType.Quantity:
                            chkQuantity.Checked = true;
                            noUnitOfMeasureFound = false;
                            break;
                        case NEXTEP.Gateway.OrderProcess.Item.UOM.UOMType.Slice:
                            chkSlice.Checked = true;
                            noUnitOfMeasureFound = false;
                            break;
                    }
                }

                // If no units of measure were found then default to pound for deli only
                if (noUnitOfMeasureFound == true && Modules.GetDataBaseType(base.CompanyId) == Modules.DataBaseType.Deli)
                {
                    chkPound.Checked = true;
                }

                if (item.ItemClassId != null)
                {
                    icp.ItemClassId = item.ItemClassId.Value;
                }
                else
                {
                    icp.ItemClassId = Guid.Empty;
                }

            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                HandlePanel(pnlList);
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

        private void LoadDayParts()
        {
            try
            {
                string xmlData = Session["SavedDayPartsXml"].ToString();

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlData);

                XmlNodeList list = doc.DocumentElement.SelectNodes("./DAYPART");
                DataTable dt = new DataTable("Items");
                dt.Columns.Add("name", Type.GetType("System.String"));

                foreach (XmlElement dayPartXml in list)
                {
                    string daypartname = dayPartXml.GetAttribute("name");
                    dt.Rows.Add(daypartname);
                }

                try
                {
                    ddlDayPart.DataSourceID = "";
                    ddlDayPart.DataSource = dt;
                    ddlDayPart.DataBind();
                }
                catch (Exception ex)
                {
                    // Need to figure out what is going on here?
                    base.HandleException(ex);
                }
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                HandlePanel(pnlList);
            }
        }


        public void BindPrices()
        {
            rgPrices.DataSource = ((Items)this.Page).GetCurrentItem().GetPriceDataTable(ddlLanguage.SelectedValue);
            rgPrices.DataBind();
        }

        protected void rgPrices_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "Remove")
            {
                if (CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess == null)
                {
                    OrderProcess.Item.Item item = ((Items)this.Page).GetCurrentItem();
                    if (item.ContainsPrice(e.CommandArgument.ToString()))
                    {
                        OrderProcess.Item.Price price = item.GetPrice(e.CommandArgument.ToString());
                        if (item.RemovePrice(e.CommandArgument.ToString()))
                        {
                            CurrentMenuValues.CurrentOrderProcess.DeleteObject(price);
                        }
                    }
                }
                else
                {
                    AddNotificationError("The price level is controlled by the corporate item and cannot be removed");
                }
                //revert this local change
            }

            ((Items)this.Page).SetPriceControls();
        }

        protected void rgPrices_PreRender(object sender, EventArgs e)
        {
            OrderProcess.Item.Item item = GetCurrentItem();

            foreach (GridDataItem row in rgPrices.Items)
            {
                if (row.ItemType == GridItemType.Item || row.ItemType == GridItemType.AlternatingItem)
                {
                    PopulateItemPriceRowControls(row, item);
                }
            }
        }

        private void SaveDetails(OrderProcess.Item.Item item)
        {
            item.POSId = txtPOSId.Text;
            
            Price firstPrice;
            firstPrice = item.GetFirstPrice();

            if (item.PriceCount <= 1 && firstPrice.Name == "")
            {

                item.GetFirstPrice().ItemPrice = (decimal)(txtPrice.Value ?? 0);
                decimal useQuantity;
                if (decimal.TryParse(txtUseQuantity.Text, out useQuantity))
                {
                    if (useQuantity > 0.0m)
                        item.GetFirstPrice().UseQuantity = useQuantity;
                    else
                        item.GetFirstPrice().UseQuantity = null;
                }
                else
                    item.GetFirstPrice().UseQuantity = null;
            }

            // Flag all existing UOMs for deletion.
            foreach (OrderProcess.Item.UOM uom in item.UOMs)
            {
                CurrentMenuValues.CurrentOrderProcess.DeleteObject(uom);
            }

            // Clear the list and add the new ones.
            item.UOMs.Clear();
            OrderProcess.Item.UOM uomToAdd;

            if (chkPound.Checked == true)
            {
                uomToAdd = new NEXTEP.Gateway.OrderProcess.Item.UOM(item.ContainingOrderProcess);
                uomToAdd.Type = OrderProcess.Item.UOM.UOMType.Pound;
                uomToAdd.ParentItem = item;
                item.UOMs.Add(uomToAdd);
            }

            if (chkSlice.Checked == true)
            {
                uomToAdd = new NEXTEP.Gateway.OrderProcess.Item.UOM(item.ContainingOrderProcess);
                uomToAdd.Type = OrderProcess.Item.UOM.UOMType.Slice;
                uomToAdd.ParentItem = item;
                item.UOMs.Add(uomToAdd);
            }

            if (chkContainer.Checked == true)
            {
                uomToAdd = new NEXTEP.Gateway.OrderProcess.Item.UOM(item.ContainingOrderProcess);
                uomToAdd.Type = OrderProcess.Item.UOM.UOMType.Container;
                uomToAdd.ParentItem = item;
                item.UOMs.Add(uomToAdd);
            }

            if (chkQuantity.Checked == true)
            {
                uomToAdd = new NEXTEP.Gateway.OrderProcess.Item.UOM(item.ContainingOrderProcess);
                uomToAdd.Type = OrderProcess.Item.UOM.UOMType.Quantity;
                uomToAdd.ParentItem = item;
                item.UOMs.Add(uomToAdd);
            }

            // Auto add pound if no UOM is selected.
            if (Modules.GetDataBaseType(CompanyId) == Modules.DataBaseType.Deli
                && !chkPound.Checked && !chkSlice.Checked && !chkContainer.Checked && !chkQuantity.Checked
                && ddlItemType.SelectedValue.ToLower() == "item")
            {
                uomToAdd = new NEXTEP.Gateway.OrderProcess.Item.UOM(item.ContainingOrderProcess);
                uomToAdd.Type = OrderProcess.Item.UOM.UOMType.Pound;
                uomToAdd.ParentItem = item;
                item.UOMs.Add(uomToAdd);
            }

            if (item.IsEnabled == null)
            {
                item.IsEnabled = true;
            }

            OrderProcess.Item.Media media = null;

            if (!item.Media.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.ButtonImage))
            {
                media = new NEXTEP.Gateway.OrderProcess.Item.Media(item.ContainingOrderProcess);
                media.Type = NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.ButtonImage;
                media.ParentItem = item;
                item.Media.Add(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.ButtonImage, media);
            }
            else
            {
                media = item.Media[NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.ButtonImage];
            }

            media.FileName = ddlImage.SelectedValue;

            if (!item.Media.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.CouponImage))
            {
                media = new NEXTEP.Gateway.OrderProcess.Item.Media(item.ContainingOrderProcess);
                media.Type = NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.CouponImage;
                media.ParentItem = item;
                item.Media.Add(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.CouponImage, media);
            }
            else
            {
                media = item.Media[NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.CouponImage];
            }

            media.FileName = ddlCoupon.SelectedValue;

            if (!item.Media.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.MenuBoardImage))
            {
                media = new NEXTEP.Gateway.OrderProcess.Item.Media(item.ContainingOrderProcess);
                media.Type = NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.MenuBoardImage;
                media.ParentItem = item;
                item.Media.Add(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.MenuBoardImage, media);
            }
            else
            {
                media = item.Media[NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.MenuBoardImage];
            }

            media.FileName = ddlMenuBoardImage.SelectedValue;

            if (ddlItemType.SelectedValue.ToLower() == "item")
            {
                item.Type = OrderProcess.Item.Item.ItemType.Item;
            }
            else
            {
                item.Type = OrderProcess.Item.Item.ItemType.Modifier;
            }

            item.DayPart = ddlDayPart.SelectedValue;
            item.BuildGroup = ddlBuildGroup.SelectedValue;
            if (txtPrepTime.Text.Length > 0)
            {
                item.PrepTime = int.Parse(txtPrepTime.Text);
            }
            else
            {
                item.PrepTime = null;
            }

            item.IsUnit = chkUnit.Checked;
            item.IsAlcohol = chkAlcohol.Checked;
            item.IsUpSell = chkUpsell.Checked;
            item.IsEmployeeOnly = chkEmployee.Checked;
            item.IsSale = chkSale.Checked;
            item.IsNew = chkNew.Checked;
            item.IsDiscount = chkDiscount.Checked;
            item.IsLookupOnly = chkLookupOnly.Checked;

            if (Modules.GetDataBaseType(CompanyId) == Modules.DataBaseType.Deli)
            {
                if (chkSale.Checked)
                {
                    item.UpdateAttribute("Sale", "true");
                }
                else
                {
                    item.UpdateAttribute("Sale", "false");
                }

                if (chkNew.Checked)
                {
                    item.UpdateAttribute("New", "true");
                }
                else
                {
                    item.UpdateAttribute("New", "false");
                }

                item.IsSampleSlice = chkSampleSlice.Checked;
            }
            else
            {
                item.UpdateAttribute("highlight", chkHighlight.Checked.ToString().ToLower());
                item.UpdateAttribute("allergywarning", chkAllergy.Checked.ToString().ToLower());
            }

            if (Modules.GetDataBaseType(CurrentCompany.CompanyId) == Modules.DataBaseType.Kiosk)
            {
                item.InventoryClassId = icpInventory.InventoryClassId;
            }
            else
            {
                item.InventoryClassId = null;
            }

            ItemClass itemClass = icp.SelectedItemClass;
            if (itemClass != null)
            {
                item.ItemClassId = itemClass.ItemClassId;
                item.ParentItemClassId = itemClass.ParentItemClassId;
            }
            else
            {
                item.ItemClassId = null;
                item.ParentItemClassId = null;
            }

            string taxExempt = taxationAlwaysTaxExemptchk.Checked.ToString().ToLowerInvariant();
            if (taxExempt == "true")
            {
                item.UpdateAttribute("Tax Exempt", "true");
            }
            else
            {
                item.RemoveAttribute("Tax Exempt");
            }

            int unitQty = int.Parse(taxationGeneralUnitQty.Text);
            if (unitQty > 1 && unitQty <= 99)
            {
                item.UpdateAttribute("UnitQty", unitQty.ToString());
            }
            else
            {
                item.RemoveAttribute("UnitQty");
            }

            string taxCanadaProfile = ddlTaxationCanadaTaxProfile.SelectedValue;
            if (!taxCanadaProfile.Equals("-1"))
            {
                item.UpdateAttribute("CATax", taxCanadaProfile);
            }
            else
            {
                item.RemoveAttribute("CATax");
            }

        }

        protected void btnAddPrice_Click(object sender, EventArgs e)
        {
            //save before showing add item popup
            if (!SaveItem())
            {
                return;
            }

            //add all levels not currently on the item
            OrderProcess.Item.Item item = GetCurrentItem();

            OrderProcess.Item.Price firstPrice;
            firstPrice = item.GetFirstPrice();
            if (firstPrice.Name == "")
            {
                item.RemovePrice("");
            }
            DataTable dtAvailablePriceLevels = LoadAvailablePriceLevels(item);
            this.dgAvailablePriceLevels.AutoGenerateColumns = false;
            this.dgAvailablePriceLevels.DataSource = dtAvailablePriceLevels;
            this.dgAvailablePriceLevels.DataBind();
            txtNewPriceLevel.Text = "";
            pnlAddPricePopupContainer.Visible = true;
            mpeAddPrice.Show();
            txtNewPriceLevel.Focus();
        }

        private static DataTable LoadAvailablePriceLevels(OrderProcess.Item.Item item)
        {
            DataColumn[] keys = new DataColumn[1];
            DataTable dtAvailablePriceLevels = new DataTable("dtAvailablePriceLevels");
            DataColumn dcChecked = new DataColumn();
            dcChecked.DataType = System.Type.GetType("System.Boolean");
            dcChecked.ColumnName = "IncludedOnItem";
            dtAvailablePriceLevels.Columns.Add(dcChecked);
            DataColumn dcPriceLevel = new DataColumn();
            dcPriceLevel.DataType = System.Type.GetType("System.String");
            dcPriceLevel.ColumnName = "PriceLevel";
            dcPriceLevel.Caption = "Price Level";
            dtAvailablePriceLevels.Columns.Add(dcPriceLevel);
            keys[0] = dcPriceLevel;
            dtAvailablePriceLevels.PrimaryKey = keys;
            foreach (string priceLevel in CurrentMenuValues.CurrentOrderProcess.PriceLevels)
            {
                if (!item.ContainsPrice(priceLevel))
                {
                    DataRow newPriceLevelRow = dtAvailablePriceLevels.NewRow();
                    newPriceLevelRow["IncludedOnItem"] = false;
                    newPriceLevelRow["PriceLevel"] = priceLevel;
                    dtAvailablePriceLevels.Rows.Add(newPriceLevelRow);
                }
            }

            return dtAvailablePriceLevels;
        }
        private static List<PriceLevelDisplay> ListofAvailablePriceLevels(OrderProcess.Item.Item item)
        {
            List<PriceLevelDisplay> priceLevelstoDisplay = new List<PriceLevelDisplay>();
            foreach (string priceLevel in CurrentMenuValues.CurrentOrderProcess.PriceLevels)
            {
                if (item == null || !item.ContainsPrice(priceLevel))
                {
                    PriceLevelDisplay priceLevelDisplay = new PriceLevelDisplay();
                    priceLevelDisplay.IncludedOnItem = false;
                    priceLevelDisplay.PriceLevel = priceLevel;
                    priceLevelstoDisplay.Add(priceLevelDisplay);
                }
                //there are no price levels left to add!
            }
            return priceLevelstoDisplay;
        }

        public void SetPriceControls()
        {
            //Hide Add Price Level button and multi price level grid if user does not have permission to
            //add new price levels and there are no price levels defined for current customer
            if (CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_PriveLevelMaintenance) == Common.Enumerations.PermissionRights.None && CurrentMenuValues.CurrentOrderProcess.PriceLevels.Count == 0)
            {
                trAddPriceButton.Visible = false;
                trMultiPrice.Visible = false;
            }
            else
            {
                OrderProcess.Item.Item item = GetCurrentItem();
                OrderProcess.Item.Price firstPrice;
                firstPrice = item.GetFirstPrice();
                if (!canEditItemPrice)
                {
                    txtPrice.Enabled = false;
                    txtPrice.BackColor = System.Drawing.Color.LightGray;
                    btnAddPrice.Visible = false;
                    trAddPriceButton.Visible = false;
                }
                if (CurrentMenuValues.CurrentOrderProcess.PriceLevels.Count > 0) //multiple price levels for client and at least one level selected
                {
                    if (item.PriceCount > 0 && firstPrice.Name != "") // was >1 at least 1 multiple level price assigned to item
                    {
                        trMultiPrice.Visible = true;
                        trSinglePrice.Visible = false;

                        trMultiUseQuantity.Visible = true;
                        trSingleUseQuantity.Visible = false;
                    }
                    else
                    {
                        trMultiPrice.Visible = false;
                        trSinglePrice.Visible = true;
                        txtPrice.Text = (item.GetFirstPrice().ItemPrice ?? 0.00m).ToString("########.00");

                        trMultiUseQuantity.Visible = false;
                        trSingleUseQuantity.Visible = true;
                        txtUseQuantity.Text = (item.GetFirstPrice().UseQuantity ?? 0.00m).ToString("######.00");
                    }
                }
                else
                {
                    txtPrice.Text = (item.GetFirstPrice().ItemPrice ?? 0.00m).ToString("########.00");
                    trMultiPrice.Visible = false;
                    trSinglePrice.Visible = true;

                    txtUseQuantity.Text = (item.GetFirstPrice().UseQuantity ?? 0.00m).ToString("######.00");
                    trMultiUseQuantity.Visible = false;
                    trSingleUseQuantity.Visible = true;
                }
            }
        }

        DataView _mediaDV = null;
        private void PopulateItemPriceRowControls(GridDataItem row, OrderProcess.Item.Item item)
        {
            //set price textbox
            DropDownList ddl = (DropDownList)row.Cells[4].FindControl("dgItemddlImage");
            Label label = (Label)row.Cells[4].FindControl("lblid4");

            if (_mediaDV == null)
            {
                _mediaDV = Common.API.MediaManagement.GetMedia(Session["CompanyId"].ToString(), CurrentMenuValues.ThemeName, "Images");
            }
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = true;
            ddl.Items.Add("");
            ddl.DataSource = _mediaDV;
            ddl.DataBind();

            if (item.ContainsPrice(label.Text))
            {
                ddl.SelectedValue = item.GetPrice(label.Text).Image ?? "";
            }

            if (!canEditItemPrice)
            {
                TextBox dgItemtxtPrice = (TextBox)row.Cells[1].FindControl("dgItemtxtPrice");
                dgItemtxtPrice.Enabled = false;
                dgItemtxtPrice.ReadOnly = true;

                CheckBox dgItemchkUpsell = (CheckBox)row.Cells[2].FindControl("dgItemchkUpsell");
                dgItemchkUpsell.Enabled = false;

                TextBox dgItemtxtText = (TextBox)row.Cells[3].FindControl("dgItemtxtText");
                dgItemtxtText.Enabled = false;
                dgItemtxtText.ReadOnly = true;

                DropDownList dgItemddlImage = (DropDownList)row.Cells[4].FindControl("dgItemddlImage");
                dgItemddlImage.Enabled = false;

                ImageButton lnkItemDeleteConfirm = (ImageButton)row.Cells[5].FindControl("lnkItemDeleteConfirm");
                lnkItemDeleteConfirm.Visible = false;
            }
        }

        public void dgItemtxtPrice_TextChanged(Object sender, EventArgs e)
        {
            RadNumericTextBox textBox = (RadNumericTextBox)sender;
            Label label = (Label)textBox.Parent.FindControl("lblid1");

            OrderProcess.Item.Item item = ((Items)this.Page).GetCurrentItem();
            item.GetPrice(label.Text).ItemPrice = (decimal)(textBox.Value ?? 0);
        }

        public void dgItemchkUpsell_Changed(Object sender, EventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            Label label = (Label)checkBox.Parent.FindControl("lblid2");

            OrderProcess.Item.Item item = ((Items)this.Page).GetCurrentItem();
            item.GetPrice(label.Text).IsUpsell = checkBox.Checked;
        }

        public void dgItemtxtText_TextChanged(Object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            Label label = (Label)textBox.Parent.FindControl("lblid3");

            OrderProcess.Item.Item item = ((Items)this.Page).GetCurrentItem();
            item.GetPrice(label.Text).SetText(ddlLanguage.SelectedValue, textBox.Text);
        }

        public void dgItemddlImage_SelectedIndexChanged(Object sender, EventArgs e)
        {
            DropDownList ddl = (DropDownList)sender;
            Label label = (Label)ddl.Parent.FindControl("lblid4");

            OrderProcess.Item.Item item = ((Items)this.Page).GetCurrentItem();
            item.GetPrice(label.Text).Image = ddl.SelectedValue;
        }

        private void LoadImages(DropDownList ddl, bool shared, bool menuBoards)
        {
            ddl.Items.Clear();
            ddl.AppendDataBoundItems = true;

            Logger.Publish(LogLevel.Debug, $"Calling MediaManagement.GetMedia for Menu Boards: {menuBoards} shared Media: {shared}");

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
                    Logger.Publish(LogLevel.Debug, $"Retrieved {dv?.Count} Menuboards media");

                }

                if (dv == null || dv.Count <= 0)
                {
                    dv = Common.API.MediaManagement.GetMedia(CompanyId, CurrentMenuValues.ThemeName, "Images");
                    Logger.Publish(LogLevel.Debug, $"Retrieved {dv?.Count} media");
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

        protected void ddlImage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlImage.SelectedIndex == 0)
            {
                LoadImages(ddlImage, (ddlImage.SelectedItem.Text.StartsWith("View Shared")), false);
            }
            SetPreviewImageName(ddlImage.Text);
        }

        protected void ddlMenuBoardImage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMenuBoardImage.SelectedIndex == 0)
            {
                LoadImages(ddlMenuBoardImage, (ddlMenuBoardImage.SelectedItem.Text.StartsWith("View Shared")), true);
            }
            SetPreviewImageName2(ddlMenuBoardImage.Text);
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

        #endregion


        #region Add Price Popup

        protected void btnAddPriceOk_Click(object sender, EventArgs e)
        {
            //if going from 1 price to many change the UI state and update the first price to be the default price if it doesn't have a name yet
            OrderProcess.Item.Item item = GetCurrentItem();
            if (HttpContext.Current.Session["PriceLevelsonItem"] != null)
            {
                string priceLevelsonItem = HttpContext.Current.Session["PriceLevelsonItem"].ToString();
                JavaScriptSerializer js = new JavaScriptSerializer();
                PriceLevelDisplay[] pricelevels = js.Deserialize<PriceLevelDisplay[]>(priceLevelsonItem);
                foreach (PriceLevelDisplay pld in pricelevels)
                {
                    if (pld.IncludedOnItem)
                    {
                        string PriceLevel = pld.PriceLevel;
                        OrderProcess.Item.Price newPrice = new NEXTEP.Gateway.OrderProcess.Item.Price(item.ContainingOrderProcess);

                        newPrice.Name = PriceLevel;
                        newPrice.ItemPrice = 0;

                        item.AddPrice(newPrice);
                    }
                }
            }
            HttpContext.Current.Session["PriceLevelsonItem"] = null;
            SetPriceControls();
        }

        #endregion

        #region Allergies

        private void LoadAllergies(OrderProcess.Item.Item item)
        {
            try
            {
                LoadAllergiesAndDietaryXml();
                BindAllergiesAndDietary(item);
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                HandlePanel(pnlList);
            }
        }

        protected void rgAllergies_ItemCommand(object sender, GridCommandEventArgs e)
        {
        }

        protected void rgDietary_ItemCommand(object sender, GridCommandEventArgs e)
        { 
        }

        private void LoadAllergiesAndDietaryXml()
        {
            var allergyData = LoadDataSourceFromXml("allergies.xml");
            var dietaryData = LoadDataSourceFromXml("dietary.xml");
            FormatRowCountsForAllergiesAndDietary(allergyData, dietaryData);

            rgAllergies.DataSource = allergyData.Tables[0];
            rgAllergies.DataBind();

            rgDietary.DataSource = dietaryData.Tables[0];
            rgDietary.DataBind();
        }

        private static void FormatRowCountsForAllergiesAndDietary(DataSet allergyData, DataSet dietaryData)
        {
            //make sure allergy and dietary show the same row in UI
            if (allergyData.Tables[0].Rows.Count != dietaryData.Tables[0].Rows.Count)
            {
                var count = allergyData.Tables[0].Rows.Count - dietaryData.Tables[0].Rows.Count;
                if (count > 0)
                {
                    for (int i = 0; i < count; i++)
                    {
                        dietaryData.Tables[0].Rows.Add("", "");
                    }
                }
                else
                {
                    for (int i = 0; i < Math.Abs(count); i++)
                    {
                        allergyData.Tables[0].Rows.Add("", "");
                    }
                }
            }
        }

        private DataSet LoadDataSourceFromXml(string fileName)
        {
            DataSet ds = new DataSet();
            string filePath = System.IO.Path.Combine(Server.MapPath("~"), fileName);
            ds.ReadXml(filePath);
            return ds;
        }

        private void BindAllergiesAndDietary(OrderProcess.Item.Item item)
        {
            bindDataForAllergiesOrDietary(item, rgAllergies, "Allergy");
            bindDataForAllergiesOrDietary(item, rgDietary, "Dietary");
        }

        private void bindDataForAllergiesOrDietary(Item item, RadGrid grid, string type)
        {
            foreach (GridDataItem row in grid.Items)
            {
                string attribute = row.GetDataKeyValue("Attribute").ToString();
                string value = item.GetValueForAttribute(attribute);

                if (!string.IsNullOrEmpty(value))
                {
                    (row["Value"].FindControl($"cbx{type}Value") as CheckBox).Checked = (value.ToLower() == type.ToLower());
                    item.RemoveAttribute(attribute);
                }

                if ("&nbsp;".Equals(row["Name"].Text) || string.IsNullOrEmpty(row["Name"].Text))
                {
                    (row["Value"].FindControl($"cbx{type}Value") as CheckBox).Visible = false;
                    item.RemoveAttribute(attribute);
                }
            }
        }

        private void SaveAllergiesAndDietary(Item item)
        {
            try
            {
                SaveDataForAllergyOrDietary(item, rgAllergies, "Allergy");
                SaveDataForAllergyOrDietary(item, rgDietary, "Dietary");
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void SaveDataForAllergyOrDietary(Item item, RadGrid grid, string type)
        {
            foreach (GridDataItem row in grid.Items)
            {
                if ("&nbsp;".Equals(row["Name"].Text) || string.IsNullOrEmpty(row["Name"].Text))
                {
                    continue;
                }

                if ((row["Value"].FindControl($"cbx{type}Value") as CheckBox).Checked)
                {
                    item.UpdateAttribute(row.GetDataKeyValue("Attribute").ToString(), type.ToLower());
                }
            }
        }

        #endregion


        #region Recipe

        private void LoadRecipe(OrderProcess.Item.Item item)
        {
            try
            {
                BindRecipeItems(item);
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                HandlePanel(pnlList);
            }
        }

        private void BindRecipeItems(OrderProcess.Item.Item item)
        {
            rgRecipe.DataSource = item.GetRecipeDataTable();
            rgRecipe.DataBind();
        }

        protected void rgRecipe_PreRender(object sender, EventArgs e)
        {
            try
            {
                bool showUse = ((Modules.GetDataBaseType(CurrentCompany.CompanyId) == Modules.DataBaseType.Kiosk) && CurrentUser.GetRights(Common.Enumerations.Permissions.InventoryManagement_Access) != Common.Enumerations.PermissionRights.None);
                rgRecipe.Columns[2].Visible = showUse;
                rgRecipe.Columns[3].Visible = showUse;

                if (showUse)
                {
                    //set the use unit for the rows in the grid
                    foreach (GridDataItem row in rgRecipe.Items)
                    {
                        if (row.ItemType == GridItemType.Item || row.ItemType == GridItemType.AlternatingItem)
                        {
                            string classId = row["InventoryClassId"].Text;

                            if (classId != "&nbsp;")
                            {
                                InventoryClass ic = new InventoryClass(new Guid(classId), base.CurrentLocation);
                                row["InventoryClassId"].Text = ic.UseUnitName;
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

        protected void rgRecipe_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "DeleteItem")
            {
                string identifier = e.CommandArgument.ToString();

                OrderProcess.Item.Item item = GetCurrentItem();

                if (!item.RemoveRecipe(identifier))
                {
                    AddNotificationError(string.Format("The '{0}' recipe is controlled by the corporate item and cannot be removed", identifier));
                }

                CurrentMenuValues.CurrentOrderProcess.TrackChangedItem(item);
                BindRecipeItems(item);
            }
        }

        

        protected void btnAddItemToRecipe_Click(object sender, EventArgs e)
        {
            OrderProcess.Item.Item item = GetCurrentItem();

            string identifier = ddlItem.SelectedPOSID;

            // Make sure an item was selected from the dropdown list.
            if (identifier != String.Empty)
            {
                // Make sure the item selected is not the same as this item.
                if (identifier != item.Identifier)
                {

                    if (item.GetRecipes().ContainsKey(identifier))
                    {
                        // Item is already in recipe, bail out!
                        lblError.Text = "The item is already part of the recipe.";
                        return;
                    }
                    
                    item.UpdateRecipe(identifier, item.GetFirstPrice().UseQuantity, null);
                    BindRecipeItems(item);
                }
                else
                {
                    lblError.Text = "An item cannot be part of its own recipe.";
                }
            }
            else
            {
                lblError.Text = "An item must be selected to be added to the recipe.";
            }
        }

        protected void txtRecipeUseQuantity_TextChanged(object sender, EventArgs e)
        {
            try
            {
                TextBox textBox = (TextBox)sender;
                string posid = ((GridDataItem)((TextBox)sender).NamingContainer)["posid"].Text;
                OrderProcess.Item.Recipe recipe = GetCurrentItem().GetRecipeByPosid(posid);
                if (recipe != null)
                {
                    recipe.UseQuantity = decimal.Parse(textBox.Text);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        #endregion

        #region UDF

        private void LoadUDF(OrderProcess.Item.Item item)
        {
            try
            {
                Common.API.Collections.UDFXml udf = new Common.API.Collections.UDFXml(Session["LoadedUDFXml"].ToString());

                lblUDF1.Text = udf.UDF1;
                lblUDF2.Text = udf.UDF2;
                lblUDF3.Text = udf.UDF3;
                lblUDF4.Text = udf.UDF4;
                lblUDF5.Text = udf.UDF5;
                lblUDF6.Text = udf.UDF6;
                lblUDF7.Text = udf.UDF7;
                lblUDF8.Text = udf.UDF8;
                lblUDF9.Text = udf.UDF9;
                lblUDF10.Text = udf.UDF10;

                txtUDF1.Text = "";
                txtUDF2.Text = "";
                txtUDF3.Text = "";
                txtUDF4.Text = "";
                txtUDF5.Text = "";
                txtUDF6.Text = "";
                txtUDF7.Text = "";
                txtUDF8.Text = "";
                txtUDF9.Text = "";
                txtUDF10.Text = "";

                if (item.UDFs.ContainsKey(1))
                {
                    txtUDF1.Text = item.UDFs[1].Value;
                }
                if (item.UDFs.ContainsKey(2))
                {
                    txtUDF2.Text = item.UDFs[2].Value;
                }
                if (item.UDFs.ContainsKey(3))
                {
                    txtUDF3.Text = item.UDFs[3].Value;
                }
                if (item.UDFs.ContainsKey(4))
                {
                    txtUDF4.Text = item.UDFs[4].Value;
                }
                if (item.UDFs.ContainsKey(5))
                {
                    txtUDF5.Text = item.UDFs[5].Value;
                }
                if (item.UDFs.ContainsKey(6))
                {
                    txtUDF6.Text = item.UDFs[6].Value;
                }
                if (item.UDFs.ContainsKey(7))
                {
                    txtUDF7.Text = item.UDFs[7].Value;
                }
                if (item.UDFs.ContainsKey(8))
                {
                    txtUDF8.Text = item.UDFs[8].Value;
                }
                if (item.UDFs.ContainsKey(9))
                {
                    txtUDF9.Text = item.UDFs[9].Value;
                }
                if (item.UDFs.ContainsKey(10))
                {
                    txtUDF10.Text = item.UDFs[10].Value;
                }
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                HandlePanel(pnlList);
            }
        }

        private void SaveUDF(OrderProcess.Item.Item item)
        {
            // Flag all existing UDFs for deletion.
            foreach (OrderProcess.Item.UDF udf in item.UDFs.Values)
            {
                CurrentMenuValues.CurrentOrderProcess.DeleteObject(udf);
            }

            // Clear the list and add the new ones.
            item.UDFs.Clear();

            // Read the UDFs back that have a value.
            for (int i = 1; i < 11; i++)
            {
                Label lblUDF = (Label)tabUDF.FindControl("lblUDF" + i.ToString());
                TextBox txtUDF = (TextBox)tabUDF.FindControl("txtUDF" + i.ToString());
                if (txtUDF.Text != String.Empty)
                {
                    // Add udf it it doesn't exist yet.
                    if (!item.UDFs.ContainsKey(i))
                    {
                        OrderProcess.Item.UDF udf = new NEXTEP.Gateway.OrderProcess.Item.UDF(item.ContainingOrderProcess);
                        udf.Number = i;
                        udf.ParentItem = item;
                        item.UDFs.Add(i, udf);
                    }

                    item.UDFs[i].Value = txtUDF.Text;
                    item.UDFs[i].Name = lblUDF.Text;
                }
            }
        }

        #endregion

        #region overlays

        private void LoadOverlays(OrderProcess.Item.Item item)
        {
            Session["ImageOverlayListPT"] = null;
            Session["ImageOverlayList"] = null;
            rgOverlayImages.Rebind();
        }

        private void SaveOverlays(OrderProcess.Item.Item item)
        {
            try
            {
                Tuple<List<string>, List<string>> overlaysTuple = GetImageOverlayData(); ;

                List<string> overlaysCT = overlaysTuple.Item1;
                List<string> overlaysPT = overlaysTuple.Item2;
                List<string> removeListCT = new List<string>();
                List<string> removeListPT = new List<string>();

                int overlayindexCT = 1;
                int overlayindexPT = 1;

                foreach (string key in item.GetAttributes().Keys)
                {
                    if (key.ToLower().StartsWith("imageoverlaypt"))
                    {
                        string val = item.GetValueForAttribute(key);
                        if (overlayindexPT <= overlaysPT.Count)
                        {
                            item.UpdateAttribute(key, overlaysPT[overlayindexPT - 1]);
                        }
                        else
                        {
                            removeListPT.Add(key);
                        }
                        overlayindexPT++;
                    }
                    else if (key.ToLower().StartsWith("imageoverlay"))
                    {
                        string val = item.GetValueForAttribute(key);
                        if (overlayindexCT <= overlaysCT.Count)
                        {
                            item.UpdateAttribute(key, overlaysCT[overlayindexCT - 1]);
                        }
                        else
                        {
                            removeListCT.Add(key);
                        }
                        overlayindexCT++;
                    }
                    
                }

                foreach (string key in removeListCT)
                {
                    item.RemoveAttribute(key);
                }
                foreach (string key in removeListPT)
                {
                    item.RemoveAttribute(key);
                }

                if (overlayindexCT <= overlaysCT.Count)
                {
                    for (int i = overlayindexCT; i <= overlaysCT.Count; i++)
                    {
                        item.UpdateAttribute("imageoverlay" + i, overlaysCT[i - 1]);
                    }
                }

                if (overlayindexPT <= overlaysPT.Count)
                {
                    for (int i = overlayindexPT; i <= overlaysPT.Count; i++)
                    {
                        item.UpdateAttribute("imageoverlaypt" + i, overlaysPT[i - 1]);
                    }
                }

                Session["ImageOverlayList"] = null;
                Session["ImageOverlayListPT"] = null;
             
            }
            catch (Exception ex)
            {
                HandleException(ex);
                Logger.Publish(ex);
            }
        }

        protected void btnAddOverlay_Click(object sender, EventArgs e)
        {
            if (ddoverlayselect.SelectedValue != "" && ddoverlayselect.SelectedValue != "-1")
            {
                List<string> overlays;

                if (ddoverlayselect.SelectedValue.StartsWith("PT_"))
                {
                    overlays = GetImageOverlayData().Item2;
                    overlays.Add(ddoverlayselect.SelectedItem.Text);
                    Session["ImageOverlayListPT"] = overlays;
                }
                else
                {
                    overlays = GetImageOverlayData().Item1;
                    overlays.Add(ddoverlayselect.SelectedItem.Text);
                    Session["ImageOverlayList"] = overlays;
                }

                rgOverlayImages.Rebind();
            }

            ddoverlayselect.ClearSelection();
        }

        protected void rgOverlayImages_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "DeleteOverlay")
            {
                string name = (string)e.Item.Cells[2].Text;

                if (name == "&nbsp;" || string.IsNullOrWhiteSpace(name))
                {
                    name = "";
                }

                bool productTheme = e.CommandArgument.ToString().ToLower() == "true";

                Tuple<List<string>, List<string>> overLayTuple = GetImageOverlayData();

                if (productTheme)
                {
                    if (overLayTuple.Item2.Contains(name))
                    {
                        overLayTuple.Item2.Remove(name);
                        Session["ImageOverlayListPT"] = overLayTuple.Item2;
                    }
                }
                else
                {
                    if (overLayTuple.Item1.Contains(name))
                    {
                        overLayTuple.Item1.Remove(name);
                        Session["ImageOverlayList"] = overLayTuple.Item1;
                    }
                }

                rgOverlayImages.Rebind();
            }
        }

        protected void rgOverlayImages_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            Tuple<List<string>, List<string>> overLayTuple = GetImageOverlayData();
            DataTable dt = new DataTable("OverlayTable");
            dt.Columns.Add("Overlay", Type.GetType("System.String"));
            dt.Columns.Add("ProductTheme", Type.GetType("System.Boolean"));
            dt.Columns.Add("Count", Type.GetType("System.String"));

            int count = 0;
            foreach (string overlayImage in overLayTuple.Item2)
            {
                dt.Rows.Add(overlayImage, true, count);
                count++;
            }

            count = 0;
            foreach (string overlayImage in overLayTuple.Item1)
            {
                dt.Rows.Add(overlayImage, false , count);
                count++;
            }
            rgOverlayImages.DataSource = dt;
        }

        protected Tuple<List<string>, List<string>> GetImageOverlayData()
        {
            List<string> overlaysPT = null;
            List<string> overlaysCT = null;

            if (Session["ImageOverlayList"] == null)
            {
                overlaysCT = new List<string>();
                overlaysPT = new List<string>();
                OrderProcess.Item.Item item = GetCurrentItem();

                foreach (OrderProcess.Item.Attribute attr in item.GetAttributes().Values)
                {

                    if (attr.Name.ToLower().StartsWith("imageoverlaypt"))
                    {
                        overlaysPT.Add(attr.Value);
                    }
                    else if (attr.Name.ToLower().StartsWith("imageoverlay"))
                    {
                        overlaysCT.Add(attr.Value);
                    }
                    
                }

                Session["ImageOverlayList"] = overlaysCT;
                Session["ImageOverlayListPT"] = overlaysPT;

            }
            else
            {
                overlaysCT = (List<string>)Session["ImageOverlayList"];
                overlaysPT = (List<string>)Session["ImageOverlayListPT"];
            }

            return new Tuple<List<string>, List<string>>(overlaysCT, overlaysPT);
        }

        #endregion

        #region Nutritional Info

        private int MAX_NUTRITIONAL_INFOS = 12;

        private void LoadNutritionalInfo(OrderProcess.Item.Item item)
        {
            try
            {
                Dictionary<int, NutritionalInfo> nutritionalInfos;
                if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
                {
                    nutritionalInfos = Common.API.NutritionalInfo.GetAllNutritionalInfoDictionary(Guid.Empty);
                }
                else
                {
                    Locations loc = Locations.GetLocation(CurrentMenuValues.LocationId);
                    nutritionalInfos = loc.NutritionalInfos;
                }

                for (int i = 0; i < MAX_NUTRITIONAL_INFOS; i++)
                {
                    TextBox txtNi = (TextBox)tabNutritionalInfo.FindControl("txtNI" + i.ToString());
                    Label lblNi = (Label)tabNutritionalInfo.FindControl("lblNI" + i.ToString());

                    if (txtNi != null)
                    {
                        txtNi.Text = "";

                        if (nutritionalInfos.ContainsKey(i))
                        {
                            lblNi.Text = nutritionalInfos[i].Title;
                            txtNi.Visible = true;
                            lblNi.Visible = true;

                            //this location using this nutrition info, now find it in the item. if it doesn't exist write out empty string
                            //TODO: could clean this up so it's not looping inside of a loop...
                            foreach (OrderProcess.Item.Attribute att in item.GetAttributes().Values)
                            {
                                if (att.NutritionalInfoId != null && att.NutritionalInfoId == i)
                                {
                                    txtNi.Text = att.Value;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            txtNi.Visible = false;
                            lblNi.Visible = false;
                        }
                    }
                    else
                    {
                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Items.LoadNutritionalInfo() - txtNi not found for index: " + i.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                HandlePanel(pnlList);
            }
        }

        private void SaveNutritionalInfo(OrderProcess.Item.Item item)
        {
            try
            {
                Dictionary<int, NutritionalInfo> nutritionalInfos;
                if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
                {
                    nutritionalInfos = Common.API.NutritionalInfo.GetAllNutritionalInfoDictionary(Guid.Empty);
                }
                else
                {
                    nutritionalInfos = Locations.GetLocation(CurrentMenuValues.LocationId).NutritionalInfos;
                }

                for (int i = 0; i < MAX_NUTRITIONAL_INFOS; i++)
                {
                    TextBox txtNi = (TextBox)tabNutritionalInfo.FindControl("txtNI" + i.ToString());
                    Label lblNi = (Label)tabNutritionalInfo.FindControl("lblNI" + i.ToString());

                    if (txtNi != null)
                    {
                        if (nutritionalInfos.ContainsKey(i))
                        {
                            lblNi.Text = nutritionalInfos[i].Title;

                            OrderProcess.Item.Attribute niAttribute = null;
                            //this location using this nutrition info, now find it in the item. if it doesn't exist write out empty string
                            //TODO: could clean this up so it's not looping inside of a loop...
                            foreach (OrderProcess.Item.Attribute att in item.GetAttributes().Values)
                            {
                                if (att.NutritionalInfoId != null && att.NutritionalInfoId == i)
                                {
                                    niAttribute = att;
                                    break;
                                }
                            }

                            if (niAttribute == null)
                            {
                                if (txtNi.Text != string.Empty)
                                {
                                    item.UpdateAttribute(nutritionalInfos[i].Attribute, txtNi.Text, i);
                                }
                            }
                            else
                            {
                                if (txtNi.Text != string.Empty)
                                {
                                    item.UpdateAttribute(nutritionalInfos[i].Attribute, txtNi.Text, i);
                                }
                                else
                                {
                                    item.RemoveAttribute(niAttribute.Name);
                                }
                            }
                        }
                    }
                    else
                    {
                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Items.SaveNutritionalInfo() - txtNi not found for index: " + i.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        #endregion

        #region Attributes

        private void LoadAttributes(OrderProcess.Item.Item item)
        {
            try
            {
                ShowRequiredAttributePlaceHolders();
                BindAttributes(item);
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                HandlePanel(pnlList);
            }
        }

        protected void rgAttributes_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "DeleteAttribute")
            {
                string name = e.CommandArgument.ToString().ToLower();

                OrderProcess.Item.Item item = GetCurrentItem();

                if (item.RemoveAttribute(name))
                {
                    // Reserved attributes
                    switch (name.ToLower())
                    {
                        case "highlight":
                            chkHighlight.Checked = false;
                            break;
                        case "allergywarning":
                            chkAllergy.Checked = false;
                            break;
                        case "new":
                            chkNew.Checked = false;
                            break;
                        case "sale":
                            chkSale.Checked = false;
                            break;
                    }
                }
                else
                {
                    AddNotificationError(string.Format("The '{0}' attribute is controlled by the corporate item and cannot be removed", name));
                }

                BindAttributes(item);
            }
        }

        private void BindAttributes(OrderProcess.Item.Item item)
        {
            DataTable dt = item.GetAttributesDataTable(false);
            DataView dv = dt.DefaultView;
            dv.Sort = "Name ASC";
            rgAttributes.DataSource = dv;
            rgAttributes.DataBind();
        }

        protected void btnAddAttribute_Click(object sender, EventArgs e)
        {
            OrderProcess.Item.Item item = GetCurrentItem();

            string name = txtAttributeNAme.Text.Trim();
            string value = txtAttributeValue.Text.Trim();

            bool process = true;

            if (name == string.Empty || value == string.Empty)
            {
                lblError.Text = "Name and Value are required.";
                process = false;
            }

            if (name.ToLower().Equals("tax exempt") || name.ToLower().Equals("unitqty") || name.ToLower().Equals("catax"))
            {
                lblError.Text = "Use the TAXATION tab to update this setting";
                process = false;
            }

            List<string> invalidChars = new List<string> { "'", "\"", "<", ">", "&" };
            if (process)
            {
                foreach (string character in invalidChars)
                {
                    if (name.Contains(character))
                    {
                        process = false;
                        lblError.Text = $"Attribute name can not contain {character}";
                        break;
                    }

                    if (value.Contains(character))
                    {
                        process = false;
                        lblError.Text = $"Attribute value can not contain {character}";
                        break;
                    }
                }
            }
            // Make sure an item was selected from the drop down list.
            if (process)
            {
                string val = item.GetValueForAttribute(name.ToLower());
                if (!string.IsNullOrEmpty(val))
                {
                    lblError.Text = "An attribute with this name already exists.";
                }
                else
                {
                    Dictionary<int, NutritionalInfo> nutritionalInfos;
                    if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
                    {
                        nutritionalInfos = Common.API.NutritionalInfo.GetAllNutritionalInfoDictionary(Guid.Empty);
                    }
                    else
                    {
                        nutritionalInfos = Locations.GetLocation(CurrentMenuValues.LocationId).NutritionalInfos;
                    }

                    bool error = false;
                    for (int i = 0; i < nutritionalInfos.Count && !error; i++)
                    {
                        if (nutritionalInfos[i].Attribute == name)
                        {
                            lblError.Text = "To edit nutritional information attributes, click on the nutritional information button.";
                            error = true;
                        }
                    }

                    if (name.ToLower().StartsWith("imageoverlay"))
                    {
                        lblError.Text = "To edit overlay images, click on the overlays button.";
                        error = true;
                    }

                    if (!error)
                    {
                        // Reserved attributes
                        switch (name.ToLower())
                        {
                            case "highlight":
                                chkHighlight.Checked = (value.ToLower() == "true");
                                break;
                            case "allergywarning":
                                chkAllergy.Checked = (value.ToLower() == "true");
                                break;
                            case "new":
                                chkNew.Checked = (value.ToLower() == "true");
                                break;
                            case "sale":
                                chkSale.Checked = (value.ToLower() == "true");
                                break;
                        }

                        item.UpdateAttribute(name, value);
                        BindAttributes(item);
                        txtAttributeNAme.Text = string.Empty;
                        txtAttributeValue.Text = string.Empty;
                    }
                }
            }
        }

        #endregion

        #region Corporate Overrides

        protected void tabCorporateOverrides_PreRender(object sender, EventArgs e)
        {
            OrderProcess.Item.Item item = GetCurrentItem();
            bool differencesExist = false;

            differencesExist = DifferencesExist(item);

            if (differencesExist)
            {
                lblCorporateOverrideDifferences.Visible = true;
                lnkRevertLocalChange.Visible = true;
                lblCorporateOverrideNoDifferences.Visible = false;
                ucCorporateItemOverrides.Visible = true;

                CorporateItemDiffs = item.ParentDifferences();
                PopulateCorpItemDiff(CorporateItemDiffs);
            }
            else
            {
                lblCorporateOverrideDifferences.Visible = false;
                lnkRevertLocalChange.Visible = false;
                lblCorporateOverrideNoDifferences.Visible = true;
                ucCorporateItemOverrides.Visible = false;                
            }
            HandleCorpButton(item);
        }

        private static bool DifferencesExist(Item item)
        {
            bool differencesExist = item.DifferencesExist();
            return differencesExist;
        }

        private void PopulateCorpItemDiff(List<ThisVsParentDifferences> diff)
        {

            GridView dgCorpItemDiffs = ucCorporateItemOverrides.FindControl("dgCorpItemDiffs") as GridView;
            HiddenField hdnCurrentMenuItemIdentifier = ucCorporateItemOverrides.FindControl("hdnCurrentMenuItemIdentifier") as HiddenField;

            dgCorpItemDiffs.DataSource = diff;
            dgCorpItemDiffs.DataBind();
            hdnCurrentMenuItemIdentifier.Value = currentMenuItemIdentifier;
            hdnCurrentMenuItemIdentifier.DataBind();
        }

        protected void lnkRevertLocalChange_Click(object sender, EventArgs e)
        {
            if (CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess != null)
            {
                // Revert the local item changes and go back to using the parent items values.
                OrderProcess.Item.Item item = GetCurrentItem();

                item.SyncWithItem(item.Parent);
                item.ContainingOrderProcess.TrackChangedItem(item);
            }

            lblError.Text = "";

            RefreshItemsCache();

            //rebind to the objects
            rgItems.Rebind();
            HandlePanel(pnlList);
        }
        #endregion

        #region Overrides

        protected void tabOverrides_PreRender(object sender, EventArgs e)
        {
            ioItemOverridesOnTab.ItemIdentifier = ViewState["ItemIdentifier"].ToString();
        }

        #endregion

        #region Upsell

        private void LoadUpsell(OrderProcess.Item.Item item)
        {
            try
            {
                BindUpsellItems(item);
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                HandlePanel(pnlList);
            }
        }

        private void BindUpsellItems(OrderProcess.Item.Item item)
        {
            rgUpsell.DataSource = item.GetUpsellDataTable();
            rgUpsell.DataBind();
        }

        protected void rgUpsell_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "DeleteItem")
            {
                string identifier = e.CommandArgument.ToString();

                OrderProcess.Item.Item item = GetCurrentItem();
                if (!item.RemoveUpsell(identifier))
                {
                    AddNotificationError(string.Format("The '{0}' upsell is controlled by the corporate item and cannot be removed", identifier));
                }
                BindUpsellItems(item);
            }
        }

        protected void btnAddItemToUpsell_Click(object sender, EventArgs e)
        {
            OrderProcess.Item.Item item = GetCurrentItem();

            string identifier = ddlUpsellItem.SelectedPOSID;

            // Make sure an item was selected from the dropdown list.
            if (identifier != String.Empty)
            {
                // Make sure the item selected is not the same as this item.
                if (identifier != item.Identifier)
                {

                    if (item.GetUpsellByPosid(identifier) != null)
                    {
                        lblError.Text = "The item is already part of the upsell.";
                        return;
                    }

                    item.UpdateUpsell(identifier, null);
                    BindUpsellItems(item);
                }
                else
                {
                    lblError.Text = "An item cannot be part of its own upsell.";
                }
            }
            else
            {
                lblError.Text = "An item must be selected to be added to the upsell.";
            }
        }

        #endregion

        #region SuggestedMods

        private void LoadSuggestedMods(OrderProcess.Item.Item item)
        {
            try
            {
                BindSuggestedMods(item);
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                HandlePanel(pnlList);
            }
        }

        private void BindSuggestedMods(OrderProcess.Item.Item item)
        {
            rgSuggestedMods.DataSource = item.GetSuggestedModsDataTable();
            rgSuggestedMods.DataBind();
        }

        protected void rgSuggestedMods_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "DeleteItem")
            {
                string identifier = e.CommandArgument.ToString();

                OrderProcess.Item.Item item = GetCurrentItem();
                if (!item.RemoveSuggestedMod(identifier))
                {
                    AddNotificationError(string.Format("The '{0}' suggested modifier list is controlled by the corporate item and cannot be removed", identifier));
                }
                BindSuggestedMods(item);
            }
        }

        protected void btnAddItemToSuggestedMods_Click(object sender, EventArgs e)
        {
            OrderProcess.Item.Item item = GetCurrentItem();

            string identifier = ddlSuggestedModItem.SelectedPOSID;

            // Make sure an item was selected from the dropdown list.
            if (identifier != String.Empty)
            {
                // Make sure the item selected is not the same as this item.
                if (identifier != item.Identifier)
                {

                    if (item.GetSuggestedModByPosid(identifier) != null)
                    {
                        lblError.Text = "The item is already a suggested modifier.";
                        return;
                    }

                    item.UpdateSuggestedMod(identifier, null);
                    BindSuggestedMods(item);
                }
                else
                {
                    lblError.Text = "An item cannot be part of its own suggested modifier list.";
                }
            }
            else
            {
                lblError.Text = "An item must be selected to be added to the suggested modifier list.";
            }
        }

        #endregion

        #region Inventory

        private void LoadInventory(OrderProcess.Item.Item item)
        {
            try
            {
                txtUseQuantity.Text = (item.GetFirstPrice().UseQuantity ?? 0.00m).ToString("########.00");
                if (item.InventoryClassId != null && item.InventoryClassId != Guid.Empty)
                {
                    icpInventory.InventoryClassId = item.InventoryClassId;
                    InventoryClass ic = icpInventory.SelectedInventory;
                    lblSingleUseUnitName.Text = ic.UseUnitName;

                    foreach (GridDataItem gvr in rgUseQuantity.Items)
                    {
                        TableCell tbc = gvr.Cells[1];
                        Label lblName = (Label)tbc.FindControl("lblMultiUseUnitName");
                        lblName.Text = ic.UseUnitName;
                    }
                }
                else
                {
                    icpInventory.InventoryClassId = null;
                    txtUseQuantity.Text = string.Empty;
                    lblSingleUseUnitName.Text = string.Empty;

                    foreach (GridDataItem gvr in rgUseQuantity.Items)
                    {
                        TableCell tbc = gvr.Cells[1];
                        Label lblName = (Label)tbc.FindControl("lblMultiUseUnitName");
                        lblName.Text = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void tabInventory_PreRender(object sender, EventArgs e)
        {
            // Not yet sure if this is needed, just in case.
        }

        private void BindUseQuantities()
        {
            rgUseQuantity.DataSource = ((Items)this.Page).GetCurrentItem().GetPriceDataTable(ddlLanguage.SelectedValue);
            rgUseQuantity.DataBind();
        }

        protected void dgtxtUseQuantity_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            Label label = (Label)textBox.Parent.FindControl("lblid1");
            OrderProcess.Item.Item item = ((Items)this.Page).GetCurrentItem();
            item.GetPrice(label.Text).UseQuantity = decimal.Parse(textBox.Text);
        }

        protected void rgUseQuantity_PreRender(object sender, EventArgs e)
        {
            try
            {
                string unitName = string.Empty;
                InventoryClass ic = icpInventory.SelectedInventory;

                foreach (GridDataItem gvr in rgUseQuantity.Items)
                {
                    TableCell tbc = gvr.Cells[1];
                    Label lblName = (Label)tbc.FindControl("lblMultiUseUnitName");
                    if (ic != null)
                    {
                        lblName.Text = ic.UseUnitName;
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        #endregion

        #region Assigned To

        private DataTable GetAssignedToTable(string posid)
        {
            DataTable assignedToItemsTable = new DataTable();
            assignedToItemsTable.Columns.Add("source");
            assignedToItemsTable.Columns.Add("id");
            assignedToItemsTable.Columns.Add("title");
            assignedToItemsTable.Columns.Add("tag");
            assignedToItemsTable.Columns.Add("allowdelete");

            if (posid.Length > 0)
            {
                //Load standard menus for item, EOS Menus for item, menu boards for item
                GetMenusForItem(posid, assignedToItemsTable, true);
                GetMenusForItem(posid, assignedToItemsTable, false);
                GetMenuBoardsForItem(posid, assignedToItemsTable);
                GetItemLinksForItem(posid, assignedToItemsTable);
                GetPromotionsForItem(posid, assignedToItemsTable);
            }

            return assignedToItemsTable;
        }

        private void GetMenusForItem(string posid, DataTable menuItemsTable, bool isForStandardMenus)
        {
            ArrayList menusDisplayed = new ArrayList();
            PopulateMenusUsedByMenuItems(posid, menusDisplayed, menuItemsTable, isForStandardMenus);
        }

        private void PopulateMenusUsedByMenuItems(string posid, ArrayList menusDisplayed, DataTable menuItemsTable, bool isForStandardMenus)
        {
            XmlNodeList menuItemRecords;
            XmlDocument menuDoc = CurrentMenuValues.GetLoadedMenus(!isForStandardMenus); // GetMenuXml(isForStandardMenus);

            if (menuDoc != null)
            {
                menuItemRecords = menuDoc.SelectNodes("MENUS/MENU/MENUITEM/*[@posid = '" + posid + "' or @posid1 = '" + posid + "' or @posid2 = '" + posid + "' or @posid3 = '" + posid + "']");
                bool allowDelete;
                foreach (XmlElement menuItem in menuItemRecords)
                {
                    //don't count menu genie buttons
                    if (menuItem.GetAttribute("filter").ToLower() != "true")
                    {
                        string buttonType = menuItem.Name;
                        switch (buttonType)
                        {
                            case "SELECTONE":
                            case "SELECTONEMODIFIER":
                            case "SELECTONEQUANTITY":
                            case "SELECTMANYITEM":
                            case "SELECTMANYMODIFIER":
                                allowDelete = true;
                                break;
                            default:
                                allowDelete = false;
                                break;
                        }

                        XmlElement menu = (XmlElement)menuItem.ParentNode.ParentNode;
                        AddMenuRow(menu, menusDisplayed, menuItemsTable, isForStandardMenus ? "Kiosk Menu" : "POS Menu", allowDelete);
                    }
                }

                menuItemRecords = menuDoc.SelectNodes("MENUS/MENU/UPSELLITEM[@posid = '" + posid + "']");
                foreach (XmlNode menuItem in menuItemRecords)
                {
                    XmlElement menu = (XmlElement)menuItem.ParentNode;
                    AddMenuRow(menu, menusDisplayed, menuItemsTable, isForStandardMenus ? "Kiosk Menu" : "POS Menu", true);
                }
            }
        }

        private void GetMenuBoardsForItem(string posid, DataTable assignedToItemsTable)
        {
            XmlDocument doc = CurrentMenuValues.GetLoadedMenuBoards();
            XmlNodeList menuItemRecords;
            ArrayList menusDisplayed = new ArrayList();

            if (doc != null && doc.DocumentElement.ChildNodes.Count > 0)
            {
                menuItemRecords = doc.SelectNodes("MENUBOARDS/MENUBOARD/MENUITEM/MENUBOARDITEM[@posid = '" + posid + "']");
                foreach (XmlElement menuItem in menuItemRecords)
                {
                    XmlElement menu = (XmlElement)menuItem.ParentNode.ParentNode;
                    AddMenuRow(menu, menusDisplayed, assignedToItemsTable, "Menu Board", false);
                }
            }
        }

        /// <summary>
        /// Add current and future promotions for an item
        /// </summary>
        /// <param name="posid"></param>
        /// <param name="assignedToItemsTable"></param>
        private void GetPromotionsForItem(string posid, DataTable assignedToItemsTable)
        {
            foreach (PromotionItem pi in PromotionsItems)
            {
                XmlDocument promoItemsXml = new XmlDocument();
                promoItemsXml.LoadXml("<PROMOITEMS>" + pi.PromotionItemsXml + "</PROMOITEMS>");

                foreach (XmlElement element in promoItemsXml.DocumentElement)
                {
                    if (element.GetAttribute("posid") == posid)
                    {
                        DataRow dr = assignedToItemsTable.NewRow();
                        dr["source"] = "Promotion";
                        dr["id"] = string.Empty;
                        dr["title"] = pi.PromotionName;
                        dr["tag"] = string.Empty;
                        dr["allowdelete"] = "false";

                        assignedToItemsTable.Rows.Add(dr);
                    }
                }
            }
        }

        private void AddMenuRow(XmlElement menu, ArrayList menusDisplayed, DataTable menuItemsTable, string source, bool allowDelete)
        {
            if (!menusDisplayed.Contains(menu.Attributes["id"].Value))
            {
                menusDisplayed.Add(menu.Attributes["id"].Value);
                DataRow dr = menuItemsTable.NewRow();
                dr["source"] = source;
                dr["id"] = menu.Attributes["id"].Value;
                dr["title"] = menu.Attributes["title"].Value;
                string tag = string.Empty;
                if (menu.GetAttribute("tag").Length > 0)
                {
                    tag = "#" + menu.GetAttribute("tag").ToLower();
                }
                dr["tag"] = tag;
                dr["allowdelete"] = allowDelete.ToString().ToLower();

                menuItemsTable.Rows.Add(dr);
            }
        }

        private void GetItemLinksForItem(string posid, DataTable assignedToItemsTable)
        {
            XmlDocument itemsXml = new XmlDocument();

            foreach (OrderProcess.Item.Item item in CurrentMenuValues.CurrentOrderProcess.GetItemsAsList())
            {
                if (item.GetSuggestedModByPosid(posid) != null)
                {
                    LoadAssignedItemsForChildren(item, assignedToItemsTable, "Suggested Modifier");
                }

                if (item.GetRecipeByPosid(posid) != null)
                {
                    LoadAssignedItemsForChildren(item, assignedToItemsTable, "Item Recipe");
                }

                if (item.GetUpsellByPosid(posid) != null)
                {
                    LoadAssignedItemsForChildren(item, assignedToItemsTable, "Item Upsell");
                }
            }

            OrderProcess.Item.Attribute ia = null;
            OrderProcess.Item.Item currentItem = GetCurrentItem();
            OrderProcess.Item.Item attributeItem = null;

            ia = currentItem.GetAttribute("Less Item");
            if (ia != null)
            {
                attributeItem = this.GetItemForEdit(ia.Value, true);
                if (attributeItem != null)
                {
                    LoadAssignedItemsForChildren(attributeItem, assignedToItemsTable, "Default 'Less' Item");
                }
            }

            ia = currentItem.GetAttribute("More Item");
            if (ia != null)
            {
                attributeItem = this.GetItemForEdit(ia.Value, true);
                if (attributeItem != null)
                {
                    LoadAssignedItemsForChildren(attributeItem, assignedToItemsTable, "Default 'More' Item");
                }
            }

            ia = currentItem.GetAttribute("None Item");
            if (ia != null)
            {
                attributeItem = this.GetItemForEdit(ia.Value, true);
                if (attributeItem != null)
                {
                    LoadAssignedItemsForChildren(attributeItem, assignedToItemsTable, "Default 'None' Item");
                }
            }

            ia = currentItem.GetAttribute("Extra Item");
            if (ia != null)
            {
                attributeItem = this.GetItemForEdit(ia.Value, true);
                if (attributeItem != null)
                {
                    LoadAssignedItemsForChildren(attributeItem, assignedToItemsTable, "Default 'Extra' Item");
                }
            }

            ia = currentItem.GetAttribute("No Item");
            if (ia != null)
            {
                attributeItem = this.GetItemForEdit(ia.Value, true);
                if (attributeItem != null)
                {
                    LoadAssignedItemsForChildren(attributeItem, assignedToItemsTable, "Default 'No' Item");
                }
            }
        }

        private void LoadAssignedItemsForChildren(OrderProcess.Item.Item item, DataTable assignedToItemsTable, string source)
        {
            if (item != null)
            {
                DataRow dr = assignedToItemsTable.NewRow();
                dr["source"] = source;
                dr["id"] = item.Identifier;
                dr["title"] = item.Texts[Text.TextType.ButtonText]["English"].ItemText;
                dr["tag"] = string.Empty;
                dr["allowdelete"] = "true";

                assignedToItemsTable.Rows.Add(dr);
            }
        }

        protected void rgAssignedTo_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            OrderProcess.Item.Item item = GetCurrentItem();
            if (item != null && item.POSId != null)
            {
                rgAssignedTo.DataSource = GetAssignedToTable(item.POSId);
            }
            else
            {
                rgAssignedTo.DataSource = null;
            }
        }

        protected void rgAssignedTo_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                GridEditableItem editedItem = e.Item as GridEditableItem;
                ItemAssociatedIdEdit userControl = (ItemAssociatedIdEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                string error = userControl.GetValidationError();
                if (error.Length > 0)
                {
                    base.AddNotificationError(error);
                    e.Canceled = true;
                    return;
                }

                userControl.Save(GetCurrentItem());

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                HandleException(ex);
            }
        }

        protected void rgAssignedTo_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            //TODO: allowing updates?
        }


        protected void rgAssignedTo_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            e.Canceled = true;
            try
            {
                if (e.CommandArgument?.ToString().Length > 0)
                {

                    string command = e.CommandArgument.ToString();
                    int index = command.IndexOf("_");
                    if (index > 0)
                    {
                        string removeType = command.Substring(0, index).Replace(" ", string.Empty).ToUpper();
                        string removeValue = command.Substring(index + 1);

                        switch (removeType)
                        {
                            case "POSMENU":
                            case "KIOSKMENU":
                                //find the item in this menu using the single POS id
                                XmlDocument menuDoc = CurrentMenuValues.GetLoadedMenus(removeType == "POSMENU");
                                if (menuDoc != null)
                                {
                                    XmlElement menuXml = (XmlElement)menuDoc.DocumentElement.SelectSingleNode($"./MENU[@id = '{ removeValue }']");

                                    if (menuXml != null)
                                    {
                                        XmlElement buttonXml = (XmlElement)menuXml.SelectSingleNode($"./MENUITEM/*[@posid = '{ GetCurrentItem().POSId }']");
                                        if (buttonXml != null)
                                        {
                                            //disconnect the menuitem from the menu element
                                            buttonXml.ParentNode.ParentNode.RemoveChild(buttonXml.ParentNode);
                                            CurrentMenuValues.SaveMenustoSession(menuDoc, removeType == "POSMENU");
                                        }
                                    }
                                }

                                break;

                            case "ITEMUPSELL":
                                OrderProcess.Item.Item upsellItem = GetItemForEdit(removeValue, true);
                                upsellItem?.RemoveUpsell(GetCurrentItem().Identifier);
                                break;

                            case "SUGGESTEDMODIFIER":
                                OrderProcess.Item.Item suggestedItem = GetItemForEdit(removeValue, true);
                                suggestedItem?.RemoveSuggestedMod(GetCurrentItem().Identifier);
                                break;

                            case "ITEMRECIPE":
                                OrderProcess.Item.Item recipeItem = GetItemForEdit(removeValue, true);
                                recipeItem?.RemoveRecipe(GetCurrentItem().Identifier);
                                break;

                            case "DEFAULT'LESS'ITEM":
                                GetCurrentItem().RemoveAttribute("Less Item");
                                break;

                            case "DEFAULT'MORE'ITEM":
                                GetCurrentItem().RemoveAttribute("More Item");
                                break;

                            case "DEFAULT'NONE'ITEM":
                                GetCurrentItem().RemoveAttribute("None Item");
                                break;

                            case "DEFAULT'EXTRA'ITEM":
                                GetCurrentItem().RemoveAttribute("Extra Item");
                                break;
                            case "DEFAULT'NO'ITEM":
                                GetCurrentItem().RemoveAttribute("No Item");
                                break;
                        }
                    }
                }
                else
                {
                    e.Item.Edit = false;
                }
                e.Canceled = false;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        #endregion

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get
            {
                return Common.Enumerations.Permissions.MenuManagement_Access;
            }
        }

        protected override Common.Enumerations.Permissions[] AllPermissionForView
        {
            get
            {
                Common.Enumerations.Permissions[] perms = new Common.Enumerations.Permissions[2];
                perms[0] = Common.Enumerations.Permissions.MenuManagement_Access;
                perms[1] = Common.Enumerations.Permissions.MenuManagement_CorporateItems;
                return perms;
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            btnPublish.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
            btnSave.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
        }

        #endregion

        protected void ItemsIncreasePageSize_Click(object sender, EventArgs e)
        {
            rgItems.PageSize += 25;
            //RefreshItemsCache();
            rgItems.Rebind();
        }

        #region UPCs

        protected void btnAddUpc_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(txtUPC.Text))
                {
                    lblUPCError.Text = @"Please enter a UPC";
                    lblUPCError.Visible = true;
                    return;
                }

                Item item = GetCurrentItem();
                string newUpc = txtUPC.Text.Trim();

                Attribute upcAttribute = item.GetAttribute("UPC");
                if (upcAttribute != null)
                {
                    string[] upcs = upcAttribute.Value.Split('|');
                    foreach (string upc in upcs)
                    {
                        if(upc == newUpc)
                        {
                            lblUPCError.Text = @"UPC Already Entered";
                            lblUPCError.Visible = true;
                            return;
                        }
                    }
                }

                
                KeyValuePair<string, string> newUpcKVP = new KeyValuePair<string, string>(item.POSId, newUpc);

                string itemPosidUsingThisUpc;
                bool isItemUsingThisUpcPendingSave;

                if (ItemLogic.IsItemUpcUnique(newUpcKVP, item.ContainingOrderProcess, item.ContainingOrderProcess.Items == null ? string.Empty : item.ContainingOrderProcess.Items.Serialize(), out itemPosidUsingThisUpc, out isItemUsingThisUpcPendingSave))
                {
                    StringBuilder upcs = new StringBuilder(item.GetValueForAttribute("UPC"));

                    if (upcs.Length > 0)
                    {
                        upcs.Append("|");
                    }

                    upcs.Append(newUpc);

                    item.UpdateAttribute("UPC", upcs.ToString());

                    BindUPC(item);
                }
                else
                {
                    string errorMessage = string.Format("Please enter a unique UPC for the item within the current {2} Menu. The code you entered, {0}, is already in use for item {1}", newUpc, itemPosidUsingThisUpc, this.RevenueCenterLabeltext);

                    lblUPCError.Text = isItemUsingThisUpcPendingSave ? string.Format("{0} (pending save).", errorMessage) : errorMessage;
                    lblUPCError.Visible = true;
                }
                
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
            finally
            {
                txtUPC.Text = string.Empty;
            }
        }

        protected void btnAddAutoModifier_Click(object sender, EventArgs e)
        {
            Item item = GetCurrentItem();
            string errorMsg = "";

            string selectedPOSId = ddlAutoModItem.SelectedPOSID;
            // Make sure an item was selected from the dropdown list.
            if (selectedPOSId != String.Empty)
            {
                // Make sure the item selected is not the same as this item.
                if (selectedPOSId != item.Identifier)
                {
                    if (item.AddAutoModifier(selectedPOSId))
                    {
                        BindAutoModifiers(item);
                    }
                    else
                    {
                        errorMsg = string.Format("Please select a unique Auto Modifier for the item within the current {2} Menu.The code you entered, {0}, is already in use for item {1}", selectedPOSId, item.POSId, this.RevenueCenterLabeltext);
                    }
                }
                else
                {
                    errorMsg = "An item cannot be part of its own Auto Modifier list.";
                }
            }
            else
            {
                errorMsg = "Please select an Auto Modifier from the list before adding it to this item";
            }
            if (errorMsg.Length > 0)
            {
                base.AddNotificationError(errorMsg);
            }
        }

        protected void txtUpc_TextChanged(object sender, EventArgs e)
        {
            TextBox upc = (TextBox)sender;

            if (!string.IsNullOrEmpty(upc.Text))
            {
                lblUPCError.Visible = false;
            }
        }

        protected void rgUPC_PreRender(object sender, EventArgs e)
        {

        }

        protected void rgUPC_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "DeleteUPC")
            {
                OrderProcess.Item.Item item = GetCurrentItem();
                int index = e.Item.ItemIndex;
                string val = item.GetValueForAttribute("UPC");
                Logger.Publish(Log.LogLevel.Informational, $"Removing UPC for location { CurrentLocation.LocationIdentifier }, item: { item.POSId}, UPC:{ val }, OP: { item.ContainingOrderProcess.OrderProcessId }");

                if (!string.IsNullOrEmpty(val))
                {
                    string[] values = val.Split('|');

                    System.Text.StringBuilder sb = new System.Text.StringBuilder();

                    for (int i = 0; i < values.Length; i++)
                    {
                        if (i != index)
                        {
                            if (sb.Length > 0)
                            {
                                sb.Append("|");
                            }
                            sb.Append(values[i]);
                        }
                    }

                    item.UpdateAttribute("UPC", sb.ToString());
                }

                BindUPC(item);
            }
        }

        protected void rgAutoModifiers_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "DeleteAutoModifier")
            {
                Item item = GetCurrentItem();
                item.RemoveAutoModifier(e.CommandArgument.ToString());
                BindAutoModifiers(item);
            }
        }

        private void LoadUPC(OrderProcess.Item.Item item)
        {
            try
            {
                BindUPC(item);
                lblUPCError.Visible = false;
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
            }
        }

        private void BindUPC(OrderProcess.Item.Item item)
        {
            List<string> upcs = new List<string>();

            string val = item.GetValueForAttribute("UPC");
            if (!string.IsNullOrEmpty(val))
            {
                string[] vals = val.Split('|');
                upcs.AddRange(vals.Where(upc => !string.IsNullOrWhiteSpace(upc.Trim())));
            }

            rgUPC.DataSource = upcs;
            rgUPC.DataBind();
        }

        private void LoadAutoModifiers(OrderProcess.Item.Item item)
        {
            try
            {
                BindAutoModifiers(item);
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
            }
        }

        private void BindAutoModifiers(OrderProcess.Item.Item item)
        {
            List<AutoModifier> lstAutoModifiers = item.GetAutoModifiers();

            rgAutoModifiers.DataSource = lstAutoModifiers;
            rgAutoModifiers.DataBind();
        }

        #endregion

        protected void cbAttributeNameSearch_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cbAttributeValueSearch.Items.Clear();
            cbAttributeValueSearch.AppendDataBoundItems = true;
            cbAttributeValueSearch.Items.Add(new RadComboBoxItem("*", "*"));
            cbAttributeValueSearch.DataSource = CurrentMenuValues.CurrentOrderProcess.Items.GetAllUniqueAttributeValuesForName(cbAttributeNameSearch.SelectedValue, "");
            cbAttributeValueSearch.DataBind();
        }


        [WebMethod(true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<string> GetAttributeValues(string attributeName)
        {
            List<string> retVal = CurrentMenuValues.CurrentOrderProcess.Items.GetAllUniqueAttributeValuesForName(attributeName, "");
            retVal.Sort();
            return retVal;
        }

        protected void btnItemCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/MenuManagement/Items.aspx");
        }

        protected void txtAttrValue_TextChanged(object sender, EventArgs e)
        {
            try
            {
                TextBox txtAttrValue = (TextBox)sender;

                GridDataItem gridDataItem = (GridDataItem)txtAttrValue.NamingContainer;
                string name = (string)gridDataItem.GetDataKeyValue("Name");
                OrderProcess.Item.Item item = GetCurrentItem();
                item.UpdateAttribute(name, txtAttrValue.Text);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnImportCorp_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/MenuManagement/ImportUtility.aspx?corp=true");
        }
        [WebMethod(true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<PriceLevelDisplay> AddNewPriceLevel(AddNewPriceLevel newPriceLevel)
        {
            List<PriceLevelDisplay> priceLevelstoDisplay = new List<PriceLevelDisplay>();
            bool priceLevelExists = false;
            if (CurrentMenuValues.CurrentOrderProcess.PriceLevels.FindIndex(x => x.Equals(newPriceLevel.newPriceLevel, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                priceLevelExists = true;
            }
            if (!priceLevelExists)
            {
                string priceLevelXML = "";
                if (HttpContext.Current.Session["LoadedPriceLevelsXml"] != null)
                {
                    priceLevelXML = HttpContext.Current.Session["LoadedPriceLevelsXml"].ToString();
                }
                if (priceLevelXML.Length == 0)
                {
                    priceLevelXML = "<pricelevels />"; //Default to empty node set
                }
                XmlDocument priceLevelItemsDoc = new XmlDocument();
                priceLevelItemsDoc.LoadXml(priceLevelXML);
                XmlElement root = priceLevelItemsDoc.DocumentElement;
                XmlElement newPriceLevelNode = priceLevelItemsDoc.CreateElement("pricelevel");
                newPriceLevelNode.SetAttribute("name", newPriceLevel.newPriceLevel);
                root.AppendChild(newPriceLevelNode);
                CurrentMenuValues.CurrentOrderProcess.PriceLevels.Add(newPriceLevel.newPriceLevel);
                HttpContext.Current.Session["LoadedPriceLevelsXml"] = priceLevelItemsDoc.InnerXml;
                CurrentMenuValues.LoadPriceLevels();
                OrderProcess.Item.ItemCollection items = CurrentMenuValues.CurrentOrderProcess.Items;
                OrderProcess.Item.Item item = CurrentMenuValues.CurrentOrderProcess.Items.FindItemRecursive(newPriceLevel.currentMenuItemKey);
                priceLevelstoDisplay = ListofAvailablePriceLevels(item);
            }
            return priceLevelstoDisplay;
        }
        [WebMethod(true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static bool AssignPriceLevelstoItem(string PriceLevels)
        {
            HttpContext.Current.Session["PriceLevelsonItem"] = PriceLevels;
            return true;
        }
        protected void dgAvailablePriceLevels_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;
                CheckBox chk = (CheckBox)item["chkInclude"].Controls[0];
                chk.Enabled = true;
                chk.Attributes.Add("onclick", "addPriceLevelstoItem();");
            }
        }
        public string currentMenuItemIdentifier
        {
            get { if (ViewState["ItemIdentifier"] != null)
                {
                    return ViewState["ItemIdentifier"].ToString();
                }
                else
                {
                    return "";
                }
            }
        }

        protected void btnComboManagement_Click(object sender, EventArgs e)
        {
            if(CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit)
            {
                Response.Redirect("~/Web/MenuManagement/ComboManagement.aspx?corp=true");
            }
            else
            {
                Response.Redirect("~/Web/MenuManagement/ComboManagement.aspx");
            }
        }

        protected void btnRevertCorporateOverrides_Click(object sender, EventArgs e)
        {
            if (CurrentMenuValues.CurrentOrderProcess.ParentOrderProcess != null)
            {
                foreach (KeyValuePair<string, Item> itemPair in CurrentMenuValues.CurrentOrderProcess.Items)
                {
                    if (itemPair.Value.Parent != null)
                    {
                        itemPair.Value.SyncWithItem(itemPair.Value.Parent);
                        itemPair.Value.ContainingOrderProcess.TrackChangedItem(itemPair.Value);
                    }
                }
            }

            RefreshItemsCache();

            rgItems.Rebind();
            HandlePanel(pnlList);
        }

        private void ShowBasicOrAdvance()
        {
            if (canEditItems)
            {
                string showAdvance = "false";
                if (Session["ShowAdvanced"] != null)
                {
                    showAdvance = Session["ShowAdvanced"].ToString();
                }
                if (showAdvance == "true")
                {
                    ShowAdvance();
                }
                else
                {
                    ShowBasic();
                }
            }
            else
            {
                Session["ShowAdvanced"] = "false";
                ShowBasic();
                standardNav.Visible = false;
            }
        }

        private void ShowBasic()
        {
            HandleTab(tabGeneral, "Basic");
            AdvanceRowsVis(false);
            btnBasic.BackColor = _ClickedBackColor;
            btnBasic.ForeColor = _ClickedForeColor;
            btnAdvance.BackColor = _AvailableBackColor;
            btnAdvance.ForeColor = _AvailableForeColor;
            textFields.Style.Remove("display");
            Session["ShowAdvanced"] = "false";
        }

        private void ShowAdvance()
        {
            HandleTab(tabGeneral, "General");            
            AdvanceRowsVis(true);
            btnAdvance.BackColor = _ClickedBackColor;
            btnAdvance.ForeColor = _ClickedForeColor;
            btnBasic.BackColor = _AvailableBackColor;
            btnBasic.ForeColor = _AvailableForeColor;
            textFields.Style["display"] = "inline-block";
            Session["ShowAdvanced"] = "true";

        }

        private void AdvanceRowsVis(bool show)
        {
            UpdateActiveSubButton();
            if (show)
            {
                btnGeneral.BackColor = _ClickedBackColor;
                btnGeneral.ForeColor = _ClickedForeColor;
            }
            advanceNav.Visible = show;
            trLangSelect.Visible = show;

            if (show)
            {
                trReceiptText.Style.Remove("display");
                trKitchenText.Style.Remove("display");
            }
            else
            {
                trReceiptText.Style["display"] = "none";
                trKitchenText.Style["display"] = "none";
            }

            OrderProcess.Item.Item item = GetCurrentItem();
            if (show)
            {
                if (item.Parent == null && CurrentMenuValues.CurrentOrderProcess.IsAbstract)
                {
                    trIdentifier.Visible = true;
                    lblIdenfierLabel.Visible = false;
                }
                else if (item.Parent != null)
                {
                    lblIdenfierLabel.Visible = true;
                    trIdentifier.Visible = false;
                }
                else
                {
                    lblIdenfierLabel.Visible = false;
                    trIdentifier.Visible = false;
                }
            }
            else
            {
                trIdentifier.Visible = false;
            }
            trImage.Visible = show;
            trMenuBoardImage.Visible = show;
            trCoupon.Visible = show;
            trBuildGroup.Visible = show;
            trIcp.Visible = show;
            trPrep.Visible = show;
            trUpsell.Visible = show;
            trAlcohol.Visible = show;
            trSplash.Visible = show;
            trUPC.Visible = show;
            trAttributes.Visible = show;
            if (show)
            {
                secInventory.Visible = ((Modules.GetDataBaseType(CurrentCompany.CompanyId) == Modules.DataBaseType.Kiosk) && CurrentUser.GetRights(Common.Enumerations.Permissions.InventoryManagement_Access) != Common.Enumerations.PermissionRights.None);
            }
            else
            {
                if (((Modules.GetDataBaseType(CurrentCompany.CompanyId) == Modules.DataBaseType.Kiosk) && CurrentUser.GetRights(Common.Enumerations.Permissions.InventoryManagement_Access) != Common.Enumerations.PermissionRights.None))
                {
                    secInventory.Visible = show;
                }
                else
                {
                    secInventory.Visible = false;
                }
            }
            

            Modules.DataBaseType dbtype = Modules.GetDataBaseType(Session["CompanyId"].ToString());
            if (dbtype == Modules.DataBaseType.Deli)
            {
                trSplash.Visible = false;
                trDeliOnly1.Visible = show;
                trDeliOnly2.Visible = show;
                trDeliOnly3.Visible = show;
                trPosText.Visible = false;
                trMenuBoardDescription.Visible = false;
                trMenuBoardImage.Visible = false;
                trMenuBoardText.Visible = false;
            }
            else
            {
                trDeliOnly1.Visible = false;
                trDeliOnly2.Visible = false;
                trDeliOnly3.Visible = false;
                if (show)
                {
                    trPosText.Style.Remove("display");
                    trMenuBoardText.Style.Remove("display");
                }
                else
                {
                    trPosText.Style["display"] = "none";
                    trMenuBoardText.Style["display"] = "none";
                }
                trMenuBoardImage.Visible = show;
            }

            if (trMultiPrice.Visible)
            {
                BindPrices();
            }
        }

        private void RevertAllSubButtonColors()
        {
            btnGeneral.BackColor = ColorTranslator.FromHtml("#EDEDED");
            btnGeneral.ForeColor = Color.Black;
            btnRecipe.BackColor = ColorTranslator.FromHtml("#EDEDED");
            btnRecipe.ForeColor = Color.Black;
            btnOrdering.BackColor = ColorTranslator.FromHtml("#EDEDED");
            btnOrdering.ForeColor = Color.Black;
            btnNutrtionalInfo.BackColor = ColorTranslator.FromHtml("#EDEDED");
            btnNutrtionalInfo.ForeColor = Color.Black;
            btnCorporateOveride.BackColor = ColorTranslator.FromHtml("#EDEDED");
            btnCorporateOveride.ForeColor = Color.Black;
            btnOverrides.BackColor = ColorTranslator.FromHtml("#EDEDED");
            btnOverrides.ForeColor = Color.Black;
            btnAutoModifiers.BackColor = ColorTranslator.FromHtml("#EDEDED");
            btnAutoModifiers.ForeColor = Color.Black;
            btnTaxation.BackColor = ColorTranslator.FromHtml("#EDEDED");
            btnTaxation.ForeColor = Color.Black;
        }

        private void UpdateActiveSubButton(Button clickedButton = null)
        {
            btnGeneral.BackColor = _AvailableBackColor;
            btnGeneral.ForeColor = _AvailableForeColor;
            btnRecipe.BackColor = _AvailableBackColor;
            btnRecipe.ForeColor = _AvailableForeColor;
            btnOrdering.BackColor = _AvailableBackColor;
            btnOrdering.ForeColor = _AvailableForeColor;
            btnNutrtionalInfo.BackColor = _AvailableBackColor;
            btnNutrtionalInfo.ForeColor = _AvailableForeColor;
            btnAllergies.BackColor = _AvailableBackColor; 
            btnAllergies.ForeColor = _AvailableForeColor;
            btnCorporateOveride.BackColor = _AvailableBackColor;
            btnCorporateOveride.ForeColor = _AvailableForeColor;
            btnOverrides.BackColor = _AvailableBackColor;
            btnOverrides.ForeColor = _AvailableForeColor;
            btnAutoModifiers.BackColor = _AvailableBackColor;
            btnAutoModifiers.ForeColor = _AvailableForeColor;
            btnTaxation.BackColor = _AvailableBackColor;
            btnTaxation.ForeColor = _AvailableForeColor;

            if (clickedButton != null)
            {
                clickedButton.BackColor = _ClickedBackColor;
                clickedButton.ForeColor = _ClickedForeColor;
            }
        }

        protected void ddoverlayselect_DataBinding(object sender, EventArgs e)
        {
            Common.API.MediaManagement.BindImages(ddoverlayselect, this.CurrentLocation, true);
        }
    }
}
