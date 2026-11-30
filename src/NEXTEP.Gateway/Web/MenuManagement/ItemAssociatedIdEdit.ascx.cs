using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class ItemAssociatedIdEdit : WebControls.BaseUserControl
    {

        public enum ItemAddType
        {
            POSMenu,
            KioskMenu,
            SuggestedModifier,
            RecipeItem,
            UpsellItem,
            LessAndMore,
            NoneAndExtra,
            NoItem
        }

        private object _dataItem = null;

        public object DataItem
        {
            get
            {
                return this._dataItem;
            }
            set
            {
                this._dataItem = value;
            }
        }

        public ItemAddType ItemAddTo
        {
            get
            {
                return (ItemAddType)int.Parse(ddlAddType.SelectedValue);
            }
        }

        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += ItemAssociatedIdEdit_DataBinding;
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            mpMenu.SelectedIndexChanged += MpMenu_SelectedIndexChanged;
            mpMenu.NeedsMenuXml += MpMenu_NeedsMenuXml;
            mpNextMenu.NeedsMenuXml += MpMenu_NeedsMenuXml;
            mpModifyMenu.NeedsMenuXml += MpMenu_NeedsMenuXml;

            //ShowControls();
            if (!IsPostBack)
            {
                ShowControls();
            }

            if (CurrentMenuValues.ItemEditMode == CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit
                && ddlAddType.Items.Count > 6)
            {
                ddlAddType.Items.RemoveAt(0);
                ddlAddType.Items.RemoveAt(0);
            }
        }

        private void MpMenu_NeedsMenuXml(object sender, out string menuXml)
        {
            if (ItemAddTo == ItemAddType.POSMenu)
            {
                //pos menu
                menuXml = CurrentMenuValues.GetLoadedMenusAsString(true);
            }
            else
            {
                //kiosk menu
                menuXml = CurrentMenuValues.GetLoadedMenusAsString(false);
            }
        }

        private void ItemAssociatedIdEdit_DataBinding(object sender, EventArgs e)
        {

            object id = DataBinder.Eval(DataItem, "id");

            if (id != DBNull.Value)
            {
                //at this point never doing an update... add only. 
            }
            else
            {
                // new record! init everything
                btnSave.CommandName = "PerformInsert";
                ShowControls();
            }

            btnSave.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.MenuManagement_Access) == Common.Enumerations.PermissionRights.Full);
        }

        public string GetValidationError()
        {
            if (Page.IsValid)
            {

                if (ItemAddTo == ItemAddType.RecipeItem 
                    || ItemAddTo == ItemAddType.SuggestedModifier
                    || ItemAddTo == ItemAddType.LessAndMore
                    || ItemAddTo == ItemAddType.NoneAndExtra
                    || ItemAddTo == ItemAddType.NoItem
                    || ItemAddTo == ItemAddType.UpsellItem)
                {
                    if (string.IsNullOrWhiteSpace(ipItem.SelectedPOSID))
                    {
                        return "Item is required";
                    }

                    OrderProcess.Item.Item currentItem = ((Items)Page).GetCurrentItem();

                    if (currentItem.POSId == ipItem.SelectedPOSID)
                    {
                        return "An item cannot be assigned to itself";
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(mpMenu.SelectedMenuId))
                    {
                        return "Menu is required";
                    }

                    switch (ddlButtonType.SelectedValue)
                    {
                        case "SELECTONE":
                        case "SELECTONEMODIFIER":
                            if (string.IsNullOrWhiteSpace(mpNextMenu.SelectedMenuId))
                            {
                                return "Next Menu is required";
                            }
                            break;
                        case "SELECTONEQUANTITY":
                        case "SELECTMANYITEM":
                        case "SELECTMANYMODIFIER":
                            break;
                    }

                    int nextButtonId = 0;
                    bool forPos = (ItemAddTo == ItemAddType.POSMenu);
                    XmlDocument menuDoc = CurrentMenuValues.GetLoadedMenus(forPos);
                    XmlElement menuXml = (XmlElement)menuDoc.DocumentElement.SelectSingleNode($"./MENU[@id = '{ mpMenu.SelectedMenuId }']");
                    if (menuXml != null)
                    {
                        string templateName = menuXml.GetAttribute("template");

                        int maxButtons = CurrentMenuValues.GetTemplateMaxButtons(forPos, templateName);
                        bool scrollable = CurrentMenuValues.GetTemplateScrollable(forPos, templateName);

                        //find the last MENUITEM with a button the menu, add this item after that one
                        foreach (XmlElement menuItemXMl in menuXml.ChildNodes)
                        {
                            if (menuItemXMl.Name == "MENUITEM")
                            {
                                nextButtonId++;
                            }
                        }

                        if (nextButtonId >= maxButtons && !scrollable)
                        {
                            return "The selected menu's template does not support scrolling and the menu is full. A new item cannot be added to this menu. Edit the menu directly to change its items.";
                        }
                    }

                    if ((mpMenu.SelectedMenuId ?? string.Empty) == (mpNextMenu.SelectedMenuId ?? string.Empty))
                    {
                        return "The 'Next Menu' cannot be the same as the 'Add to Menu'";
                    }
                }

                if (ItemAddTo == ItemAddType.LessAndMore
                   || ItemAddTo == ItemAddType.NoneAndExtra)
                {
                    if (string.IsNullOrWhiteSpace(ipItem2.SelectedPOSID))
                    {
                        return "Item is required";
                    }
                }
            }
            else
            {
                return "invalid";
            }

            return string.Empty;
        }

        protected void ddlAddType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowControls();
        }

        private void MpMenu_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            try
            {
                //alter the available buttons types and positions based on the menu selected. 
                //only menus that have buttons with a single posid are allowed
                ddlButtonType.Items.Clear();
                
                //get the menu xml and the template to figure out what we have
                string menuId = mpMenu.SelectedMenuId;

                if (string.IsNullOrWhiteSpace(menuId))
                {
                    nextMenuRow.Visible = false;
                    mpNextMenu.IsRequired = false;
                    return;
                }

                XmlDocument menuDoc;
                XmlDocument templateDoc;

                if (ItemAddTo == ItemAddType.POSMenu)
                {
                    menuDoc = CurrentMenuValues.GetLoadedMenus(true);
                    templateDoc = CurrentMenuValues.GetLoadedTemplates(true);
                }
                else 
                {
                    menuDoc = CurrentMenuValues.GetLoadedMenus(false);
                    templateDoc = CurrentMenuValues.GetLoadedTemplates(false);
                }

                XmlElement menuXml = (XmlElement)menuDoc.DocumentElement.SelectSingleNode($"./MENU[@id = '{ menuId }']");
                string templateName = menuXml.GetAttribute("template");

                XmlElement templateXml = (XmlElement)templateDoc.DocumentElement.SelectSingleNode($"./TEMPLATE[@name = '{ templateName }']");
                XmlNodeList buttonTypes = templateXml.SelectNodes("./SUPPORTEDBUTTONTYPE");

                foreach(XmlElement buttonType in buttonTypes)
                {
                    string buttonName = buttonType.GetAttribute("buttontype");

                    switch(buttonName)
                    {
                        case "SELECTONE":
                        case "SELECTONEMODIFIER":
                            ddlButtonType.Items.Add(buttonName);
                            nextMenuRow.Visible = true;
                            mpNextMenu.IsRequired = true;
                            modifyMenuRow.Visible = (buttonName == "SELECTONE" && ItemAddTo == ItemAddType.POSMenu);
                            break;
                        case "SELECTONEQUANTITY":
                        case "SELECTMANYITEM":
                        case "SELECTMANYMODIFIER":
                            ddlButtonType.Items.Add(buttonName);
                            nextMenuRow.Visible = false;
                            mpNextMenu.IsRequired = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                this.BasePage.HandleException(ex);
            }
        }


        private void ShowControls()
        {
            ItemAddType addType = ItemAddTo;
            OrderProcess.Item.Item currentItem = ((Items)Page).GetCurrentItem();
            OrderProcess.Item.Attribute ia;

            mpNextMenu.ReloadMenus();
            mpModifyMenu.ReloadMenus();
            mpMenu.ReloadMenus();

            mpNextMenu.SelectedMenuId = string.Empty;
            mpModifyMenu.SelectedMenuId = string.Empty;
            mpMenu.SelectedMenuId = string.Empty;
            
            ipItem.SelectedPOSID = string.Empty;
            ipItem2.SelectedPOSID = string.Empty;

            if (addType == ItemAddType.KioskMenu 
                || addType == ItemAddType.POSMenu)
            {
                //kiosk menu or pos menu
                mpMenu.IsRequired = true;
                menuEdit.Visible = true;
                itemEdit.Visible = false;
                nextMenuRow.Visible = false;
                multiItemEdit.Visible = false;
                priceLevelRow.Visible = false;
                ipItem.IsRequired = false;
                ipItem2.IsRequired = false;

                ddlPriceLevel.Items.Clear();

                CurrentMenuValues.PopulatePriceLevelsForItem(ipItem.SelectedPOSID, ddlPriceLevel);
                if (ddlPriceLevel.Items.Count > 0)
                {
                    priceLevelRow.Visible = true;
                }

                modifyMenuRow.Visible = false;
            }
            else
            {
                //selected mod or recipe or upsell
                mpMenu.IsRequired = false;
                menuEdit.Visible = false;
                itemEdit.Visible = true;
                ipItem.IsRequired = true;
               
                switch (addType)
                {
                    case ItemAddType.RecipeItem:
                    case ItemAddType.SuggestedModifier:
                    case ItemAddType.UpsellItem:
                        lblItemLabel.Text = "Target Item";
                        multiItemEdit.Visible = false;
                        ipItem2.IsRequired = false;
                        ipItem.ErrorMessage = "Target Item is required";
                        break;
                    case ItemAddType.NoItem:
                        lblItemLabel.Text = "Default 'No' Item";
                        multiItemEdit.Visible = false;
                        ipItem.FilterOnItemType = OrderProcess.Item.Item.ItemType.Modifier;
                        ipItem2.IsRequired = false;
                        ipItem.ErrorMessage = "Default 'No' Item is required";

                        //fill in attribute if they are already set
                        ia = currentItem.GetAttribute("No Item");
                        if (ia != null)
                        {
                            ipItem.SelectedPOSID = ia.Value;
                        }

                        break;

                    case ItemAddType.LessAndMore:
                        lblItemLabel.Text = "Default 'Less' Item";
                        lblItem2Label.Text = "Default 'More' Item";
                        multiItemEdit.Visible = true;
                        ipItem2.IsRequired = true;
                        ipItem2.ErrorMessage = "Default More Item is required";
                        ipItem.ErrorMessage = "Default Less Item is required";

                        //fill in attribute if they are already set
                        ia = currentItem.GetAttribute("Less Item");
                        if (ia != null)
                        {
                            ipItem.SelectedPOSID = ia.Value;
                        }

                        ia = currentItem.GetAttribute("More Item");
                        if (ia != null)
                        {
                            ipItem2.SelectedPOSID = ia.Value;
                        }

                        break;
                    case ItemAddType.NoneAndExtra:
                        lblItemLabel.Text = "Default 'None' Item";
                        lblItem2Label.Text = "Default 'Extra' Item";
                        multiItemEdit.Visible = true;
                        ipItem2.ErrorMessage = "Default Extra Item is required";
                        ipItem.ErrorMessage = "Default None Item is required";

                        //fill in attribute if they are already set
                        ia = currentItem.GetAttribute("None Item");
                        if (ia != null)
                        {
                            ipItem.SelectedPOSID = ia.Value;
                        }

                        ia = currentItem.GetAttribute("Extra Item");
                        if (ia != null)
                        {
                            ipItem2.SelectedPOSID = ia.Value;
                        }

                        break;

                  
                }
            }
        }

        public void Save(OrderProcess.Item.Item currentItem)
        {
            string selectedPOSID = ipItem.SelectedPOSID;
            string currentItemPOSID = currentItem.Identifier;
            OrderProcess.Item.Item itemToEdit = null;

            if (ItemAddTo == ItemAssociatedIdEdit.ItemAddType.RecipeItem
                || ItemAddTo == ItemAssociatedIdEdit.ItemAddType.SuggestedModifier
                || ItemAddTo == ItemAssociatedIdEdit.ItemAddType.UpsellItem)
            {
                itemToEdit = ((Items)Page).GetItemForEdit(selectedPOSID, true);
            }

            //all good! save the changes away...
            switch (ItemAddTo)
            {
                case ItemAddType.POSMenu:
                case ItemAddType.KioskMenu:
                    //add the item to the MENUITEM's button

                    //find the menu to add this button to
                    bool forPos = (ItemAddTo == ItemAddType.POSMenu);
                    XmlDocument menuDoc = CurrentMenuValues.GetLoadedMenus(forPos);
                    XmlElement menuXml = (XmlElement)menuDoc.DocumentElement.SelectSingleNode($"./MENU[@id = '{ mpMenu.SelectedMenuId }']");

                    if (menuXml != null)
                    {
                        int nextButtonId = 1;
                        
                        //find the last MENUITEM with a button the menu, add this item after that one
                        foreach (XmlElement menuItemXMl in menuXml.ChildNodes)
                        {
                            if (menuItemXMl.Name == "MENUITEM")
                            {
                                nextButtonId++;
                            }
                        }

                        //create the new menuitem element
                        XmlElement menuItemXml = menuDoc.CreateElement("MENUITEM");
                        XmlElement buttonXml = menuDoc.CreateElement(ddlButtonType.SelectedValue);
                        menuItemXml.AppendChild(buttonXml);

                        menuItemXml.SetAttribute("enabled", "true");
                        menuItemXml.SetAttribute("buttontype", ddlButtonType.SelectedValue);
                        menuItemXml.SetAttribute("buttonnumber", nextButtonId.ToString());

                        buttonXml.SetAttribute("posid", currentItem.POSId);
                        switch (ddlButtonType.SelectedValue)
                        {
                            case "SELECTONE":
                            case "SELECTONEMODIFIER":
                                //set continue menu
                                buttonXml.SetAttribute("nextmenu", mpNextMenu.SelectedMenuId);
                                buttonXml.SetAttribute("filter", "false");
                                buttonXml.SetAttribute("itemclassid", string.Empty);
                                buttonXml.SetAttribute("sortattribute", string.Empty);
                                buttonXml.SetAttribute("sortby", string.Empty);
                                buttonXml.SetAttribute("pricelevel", string.Empty);

                                if (ItemAddTo == ItemAddType.POSMenu && !string.IsNullOrWhiteSpace(mpModifyMenu.SelectedMenuId))
                                {
                                    buttonXml.SetAttribute("modifymenu", mpModifyMenu.SelectedMenuId);
                                }

                                if (ddlPriceLevel.Items.Count > 0)
                                {
                                    buttonXml.SetAttribute("pricelevel", ddlPriceLevel.SelectedValue);
                                }

                                break;
                            case "SELECTONEQUANTITY":
                            case "SELECTMANYITEM":
                            case "SELECTMANYMODIFIER":
                                if (ddlPriceLevel.Items.Count > 0)
                                {
                                    buttonXml.SetAttribute("pricelevel", ddlPriceLevel.SelectedValue);
                                }
                                break;
                        }

                        menuXml.AppendChild(menuItemXml);
                        CurrentMenuValues.SaveMenustoSession(menuDoc, ItemAddTo == ItemAddType.POSMenu);
                    }

                    break;
                case ItemAssociatedIdEdit.ItemAddType.RecipeItem:
                    //add if not already part of the recipe
                    if (!itemToEdit.GetRecipes().ContainsKey(currentItemPOSID))
                    {
                        itemToEdit.UpdateRecipe(currentItemPOSID, itemToEdit.GetFirstPrice().UseQuantity, null);
                    }
                    break;
                case ItemAssociatedIdEdit.ItemAddType.SuggestedModifier:
                    //add if not already a suggested mod
                    if (itemToEdit.GetSuggestedModByPosid(currentItemPOSID) == null)
                    {
                        itemToEdit.UpdateSuggestedMod(currentItemPOSID, null);
                    }
                    break;
                case ItemAssociatedIdEdit.ItemAddType.UpsellItem:
                    //add if not already a upsell 
                    if (itemToEdit.GetUpsellByPosid(currentItemPOSID) == null)
                    {
                        itemToEdit.UpdateUpsell(currentItemPOSID, null);
                    }
                    break;
                case ItemAddType.LessAndMore:
                    currentItem.UpdateAttribute("Less Item", ipItem.SelectedPOSID);
                    currentItem.UpdateAttribute("More Item", ipItem2.SelectedPOSID);
                    break;

                case ItemAddType.NoneAndExtra:
                    currentItem.UpdateAttribute("None Item", ipItem.SelectedPOSID);
                    currentItem.UpdateAttribute("Extra Item", ipItem2.SelectedPOSID);
                    break;

                case ItemAddType.NoItem:
                    currentItem.UpdateAttribute("No Item", ipItem.SelectedPOSID);
                    break;
            }
        }
    }
}