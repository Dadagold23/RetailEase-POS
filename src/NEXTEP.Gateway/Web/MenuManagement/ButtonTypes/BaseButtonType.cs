using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.Web.MenuManagement.ButtonTypes
{
    /// <summary>
    /// as button logic is migrated from eosmenus.aspx and menus.aspx and into button specfic user controls, 
    /// this class this be used as the base for those new controls
    /// A few initial button types have been migrated and more could be as needed.
    /// </summary>
    public abstract class BaseButtonType : System.Web.UI.UserControl
    {

        /// <summary>
        /// buttons are either on the EOS or Menus.aspx
        /// </summary>
        public BaseMenusPage MenuPage
        {
            get
            {
                return (BaseMenusPage)Page;
            }
        }

        public void SaveButtonXml(XmlElement menuItemXml)
        {
            XmlDocument menuDoc = menuItemXml.OwnerDocument;
            SaveButtonXmlInternal(menuItemXml, menuDoc);

            if (menuItemXml.GetAttribute("enabled")!= "true" && menuItemXml.GetAttribute("enabled") != "false")
            {
                menuItemXml.SetAttribute("enabled", "true");
            }

            if (Page is EOSMenus)
            {
                Session["EOSMenuItemNode"] = menuItemXml;
                ((BaseMenusPage)Page).SaveMenustoSession(menuDoc);
            }
            else
            {
                Session["MenuItemNode"] = menuItemXml;
                ((BaseMenusPage)Page).SaveMenustoSession(menuDoc);
            }
        }

        public virtual void LoadButton(XmlElement menuItemXml)
        {

        }

        protected abstract void SaveButtonXmlInternal(XmlElement menuItemXml, XmlDocument menuDoc);

        protected void LoadPiceLevel(ItemPrompt ddlItem, XmlElement buttonNode, string posidAttribute)
        {
            MenuPage.LoadPiceLevel(ddlItem, buttonNode, posidAttribute);            
        }

        protected string LoadButtonText(string posId)
        {
            return MenuPage.GetButtonText(posId);
        }

        protected void itemPrompt_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            MenuPage.SetPriceLevel((Control)sender, e.Value);
            MenuPage.SetButtonText((Control)sender, e.Value);
            ItemChanged();
        }

        protected virtual void ItemChanged()
        {

        }

        public static void SetNoItem(string posid, Label noLabel, Control controlToShowHide)
        {
            try
            {
                OrderProcess.Item.Item noItem = null;

                if (!string.IsNullOrWhiteSpace(posid))
                {
                    OrderProcess.Item.Item item = CurrentMenuValues.CurrentOrderProcess.Items.FindItemRecursive(posid);

                    if (item != null)
                    {
                        OrderProcess.Item.Attribute attribute = item.GetAttribute("No Item");
                        if (attribute == null)
                        {
                            noItem = CurrentMenuValues.CurrentOrderProcess.Items.FindItemRecursive(posid + "-NO");
                        }
                        else
                        {
                            noItem = CurrentMenuValues.CurrentOrderProcess.Items.FindItemRecursive(attribute.Value);
                        }
                    }
                }

                if (noItem != null)
                {
                    noLabel.Text = noItem.Texts[OrderProcess.Item.Text.TextType.ButtonText]["English"].ItemText + " - " + noItem.POSId ;
                    controlToShowHide.Visible = true;
                }
                else
                {
                    controlToShowHide.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }
    }
}