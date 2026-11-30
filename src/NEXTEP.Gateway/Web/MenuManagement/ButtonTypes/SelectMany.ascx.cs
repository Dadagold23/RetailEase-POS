using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Web.MenuManagement.ButtonTypes
{
    public partial class SelectMany : BaseButtonType
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected override void SaveButtonXmlInternal(XmlElement menuItemXml, XmlDocument menuDoc)
        {
            string buttonName = menuItemXml.Attributes["buttontype"].Value;

            XmlDocument doc = menuItemXml.OwnerDocument;

            //remove the child node if it exists
            XmlElement buttonXml = (XmlElement)menuItemXml.SelectSingleNode("./" + buttonName);
            XmlNodeList attributesList = buttonXml.SelectNodes("./ATTRIBUTE");
            if (buttonXml != null)
            {
                menuItemXml.RemoveChild(buttonXml);
            }

            //create child node
            buttonXml = doc.CreateElement(buttonName);

            buttonXml.SetAttribute("posid", ddlSelectMany_Item.SelectedPOSID);
            buttonXml.SetAttribute("showpriceflag", chkSelectMany_ShowPrice.Checked.ToString().ToLower());
            buttonXml.SetAttribute("selectquantity", "");
            buttonXml.SetAttribute("pricelevel", ddlSelectMany_Item_PriceLevel.SelectedValue);

            if (chkSelectManyFilter.Checked)
            {
                if (attributesList.Count > 0)
                {
                    foreach (XmlNode attributeNode in attributesList)
                    {
                        buttonXml.AppendChild(attributeNode);
                    }
                }
                selectManyFilter.SetButtonFilterXml(buttonXml);
            }
            else
            {
                selectManyFilter.ClearButtonFilterXml(buttonXml);
            }

            menuItemXml.AppendChild(buttonXml);

        }

        public override void LoadButton(XmlElement menuItemXml)
        {
            //create empty button node to the menu item if it doesn't exist
            string buttonType = menuItemXml.Attributes["buttontype"].Value;
            XmlElement selectManyXml = (XmlElement)menuItemXml.SelectSingleNode("./" + buttonType);
            if (selectManyXml == null)
            {
                selectManyXml = menuItemXml.OwnerDocument.CreateElement(buttonType);
                menuItemXml.AppendChild(selectManyXml);
            }

            ddlSelectMany_Item.SelectedPOSID = XmlUtility.GetAttributeValue(selectManyXml, "posid");
            SetNoItem(selectManyXml.GetAttribute("posid"), lblNoItem, trNoItem);
            LoadPiceLevel(ddlSelectMany_Item, selectManyXml, "posid");
            lblSelectMany_Item_ButtonText.Text = LoadButtonText(XmlUtility.GetAttributeValue(selectManyXml, "posid"));

            //load show price
            if (XmlUtility.GetAttributeValue(selectManyXml, "showpriceflag").ToLower() == "true")
            {
                chkSelectMany_ShowPrice.Checked = true;
            }
            else
            {
                chkSelectMany_ShowPrice.Checked = false;
            }


            if (selectManyXml.GetAttribute("filter") == "true")
            {
                selectManyFilter.Show(true, menuItemXml, selectManyXml);
                chkSelectManyFilter.Checked = true;
                selectItems.Visible = false;
            }
            else
            {
                chkSelectManyFilter.Checked = false;
                selectManyFilter.Show(false, menuItemXml, null);
                selectItems.Visible = true;
            }
        }

        protected void chkSelectMany_Filter_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                selectManyFilter.Show(chkSelectManyFilter.Checked, null, null);
                selectItems.Visible = !chkSelectManyFilter.Checked;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected override void ItemChanged()
        {
            SetNoItem(ddlSelectMany_Item.SelectedPOSID, lblNoItem, trNoItem);
        }

    }
}