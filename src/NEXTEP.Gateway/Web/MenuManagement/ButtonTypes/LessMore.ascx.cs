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
    public partial class LessMore : BaseButtonType
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void chkLessMore_Filter_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                lessMoreFilters.Show(chkLessMore_Filter.Checked, null, null);
                lessMore_selectItems.Visible = !chkLessMore_Filter.Checked;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected override void SaveButtonXmlInternal(XmlElement menuItemXml, XmlDocument menuDoc)
        {
            //remove the child node if it exists
            XmlElement lessMoreXml = (XmlElement)menuItemXml.SelectSingleNode("./LESSMORE");
            XmlNodeList attributesList = null;
            if (lessMoreXml != null)
            {
                attributesList = lessMoreXml.SelectNodes("./ATTRIBUTE");
                menuItemXml.RemoveChild(lessMoreXml);
            }

            //create child node
            lessMoreXml = menuDoc.CreateElement("LESSMORE");
            menuItemXml.AppendChild(lessMoreXml);

            if (chkLessMore_Filter.Checked)
            {
                if (attributesList?.Count > 0)
                {
                    foreach (XmlNode attributeNode in attributesList)
                    {
                        //add the attribute nodes if they exist
                        lessMoreXml.AppendChild(attributeNode);
                    }
                }
                lessMoreFilters.SetButtonFilterXml(lessMoreXml);

                lessMoreXml.SetAttribute("posid1", string.Empty);
                lessMoreXml.SetAttribute("posid2", string.Empty);
                lessMoreXml.SetAttribute("posid3", string.Empty);
            }
            else
            {
                lessMoreFilters.ClearButtonFilterXml(lessMoreXml);

                lessMoreXml.SetAttribute("posid1", ddlLessMore_LessItem.SelectedPOSID);
                lessMoreXml.SetAttribute("posid2", ddlLessMore_NormalItem.SelectedPOSID);
                lessMoreXml.SetAttribute("posid3", ddlLessMore_MoreItem.SelectedPOSID);

                lessMoreXml.SetAttribute("pricelevel1", ddlLessMore_LessItem_PriceLevel.SelectedValue);
                lessMoreXml.SetAttribute("pricelevel2", ddlLessMore_NormalItem_PriceLevel.SelectedValue);
                lessMoreXml.SetAttribute("pricelevel3", ddlLessMore_MoreItem_PriceLevel.SelectedValue);
            }

            lessMoreXml.SetAttribute("showpriceflag", chkLessMore_ShowPrice.Checked.ToString().ToLower());

        }

        public override void LoadButton(XmlElement menuItemXml)
        {
            XmlElement lessMoreXml = (XmlElement)menuItemXml.FirstChild;

            if (lessMoreXml == null)
            {
                lessMoreXml = menuItemXml.OwnerDocument.CreateElement("LESSMORE");
                menuItemXml.AppendChild(lessMoreXml);
            }

            if (lessMoreXml.GetAttribute("filter") == "true")
            {
                lessMoreFilters.Show(true, menuItemXml, lessMoreXml);
                chkLessMore_Filter.Checked = true;
                lessMore_selectItems.Visible = false;
            }
            else
            {
                chkLessMore_Filter.Checked = false;
                lessMoreFilters.Show(false, null, null);
                lessMore_selectItems.Visible = true;
                
                ddlLessMore_LessItem.SelectedPOSID = XmlUtility.GetAttributeValue(menuItemXml.SelectSingleNode("./LESSMORE"), "posid1");
                LoadPiceLevel(ddlLessMore_LessItem, (XmlElement)menuItemXml.SelectSingleNode("./LESSMORE"), "posid1");
                lblLessMore_LessItemButtonText.Text = LoadButtonText(XmlUtility.GetAttributeValue(menuItemXml.SelectSingleNode("./LESSMORE"), "posid1"));

                //load normal item
                ddlLessMore_NormalItem.SelectedPOSID = XmlUtility.GetAttributeValue(menuItemXml.SelectSingleNode("./LESSMORE"), "posid2");
                LoadPiceLevel(ddlLessMore_NormalItem, (XmlElement)menuItemXml.SelectSingleNode("./LESSMORE"), "posid2");
                lblLessMore_NormalItemButtonText.Text = LoadButtonText(XmlUtility.GetAttributeValue(menuItemXml.SelectSingleNode("./LESSMORE"), "posid2"));
                SetNoItem(ddlLessMore_NormalItem.SelectedPOSID, lblNoItem, trNoItem);

                //load more item
                ddlLessMore_MoreItem.SelectedPOSID = XmlUtility.GetAttributeValue(menuItemXml.SelectSingleNode("./LESSMORE"), "posid3");
                LoadPiceLevel(ddlLessMore_MoreItem, (XmlElement)menuItemXml.SelectSingleNode("./LESSMORE"), "posid3");
                lblLessMore_MoreItemButtonText.Text = LoadButtonText(XmlUtility.GetAttributeValue(menuItemXml.SelectSingleNode("./LESSMORE"), "posid3"));
            }

            //load show price
            if (XmlUtility.GetAttributeValue(menuItemXml.SelectSingleNode("./LESSMORE"), "showpriceflag").ToLower() == "true")
            {
                chkLessMore_ShowPrice.Checked = true;
            }
            else
            {
                chkLessMore_ShowPrice.Checked = false;
            }
        }

        protected override void ItemChanged()
        {
            SetNoItem(ddlLessMore_NormalItem.SelectedPOSID, lblNoItem, trNoItem);
        }
    }
}