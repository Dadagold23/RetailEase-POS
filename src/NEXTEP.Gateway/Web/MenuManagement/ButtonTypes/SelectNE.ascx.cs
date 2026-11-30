using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace NEXTEP.Gateway.Web.MenuManagement.ButtonTypes
{
    public partial class SelectNE : BaseButtonType
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void chkFilter_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                menuFilters.Show(chkFilter.Checked, null, null);
                selectItems.Visible = !chkFilter.Checked;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected override void SaveButtonXmlInternal(XmlElement menuItemXml, XmlDocument menuDoc)
        {
            //remove the child node if it exists
            XmlElement selectneXml = (XmlElement)menuItemXml.SelectSingleNode("./SELECTNE");
            XmlNodeList attributesList = null;
            if (selectneXml != null)
            {
                attributesList = selectneXml.SelectNodes("./ATTRIBUTE");
                menuItemXml.RemoveChild(selectneXml);
            }

            //create child node
            selectneXml = menuDoc.CreateElement("SELECTNE");
            menuItemXml.AppendChild(selectneXml);

            if (chkFilter.Checked)
            {
                if (attributesList?.Count > 0)
                {
                    foreach (XmlNode attributeNode in attributesList)
                    {
                        //add the attribute nodes if they exist
                        selectneXml.AppendChild(attributeNode);
                    }
                }
                menuFilters.SetButtonFilterXml(selectneXml);
            }
            else
            {
                menuFilters.ClearButtonFilterXml(selectneXml);

                selectneXml.SetAttribute("posid1", ddlNoneNormalExtra_NoneItem.SelectedPOSID);
                selectneXml.SetAttribute("posid2", ddlNoneNormalExtra_NormalItem.SelectedPOSID);
                selectneXml.SetAttribute("posid3", ddlNoneNormalExtra_ExtraItem.SelectedPOSID);

                selectneXml.SetAttribute("pricelevel1", ddlNoneNormalExtra_NoneItem_PriceLevel.SelectedValue);
                selectneXml.SetAttribute("pricelevel2", ddlNoneNormalExtra_NormalItem_PriceLevel.SelectedValue);
                selectneXml.SetAttribute("pricelevel3", ddlNoneNormalExtra_ExtraItem_PriceLevel.SelectedValue);
            }

            selectneXml.SetAttribute("showpriceflag", chkNoneNormalExtraShowPrice.Checked.ToString().ToLower());
        }

        public override void LoadButton(XmlElement menuItemXml)
        {
            XmlElement buttonXml = (XmlElement)menuItemXml.FirstChild;

            if (buttonXml == null)
            {
                buttonXml = menuItemXml.OwnerDocument.CreateElement("SELECTNE");
                menuItemXml.AppendChild(buttonXml);
            }

            if (buttonXml.GetAttribute("filter") == "true")
            {
                menuFilters.Show(true, menuItemXml, buttonXml);
                chkFilter.Checked = true;
                selectItems.Visible = false;
            }
            else
            {
                menuFilters.Show(false, null, null);
                chkFilter.Checked = false;
                selectItems.Visible = true;

                //load item
                ddlNoneNormalExtra_NoneItem.SelectedPOSID = buttonXml.GetAttribute("posid1");
                LoadPiceLevel(ddlNoneNormalExtra_NoneItem, buttonXml, "posid1");
                lblNoneNormalExtra_NoneItem_ButtonText.Text = LoadButtonText(buttonXml.GetAttribute("posid1"));

                //load item
                ddlNoneNormalExtra_NormalItem.SelectedPOSID = buttonXml.GetAttribute("posid2");
                LoadPiceLevel(ddlNoneNormalExtra_NormalItem, buttonXml, "posid2");
                lblNoneNormalExtra_NormalItem_ButtonText.Text = LoadButtonText(buttonXml.GetAttribute("posid2"));

                //load item
                ddlNoneNormalExtra_ExtraItem.SelectedPOSID = buttonXml.GetAttribute("posid3");
                LoadPiceLevel(ddlNoneNormalExtra_ExtraItem, buttonXml, "posid3");
                lblNoneNormalExtra_ExtraItem_ButtonText.Text = LoadButtonText(buttonXml.GetAttribute("posid3"));
            }

            //load show price
            chkNoneNormalExtraShowPrice.Checked = (buttonXml.GetAttribute("showpriceflag") == "true");
        }
    }
}