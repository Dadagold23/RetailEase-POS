using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Data;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class MenuFilters : WebControls.BaseUserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        public bool ShowRecepeAndSuggested
        {
            get
            {
                if (ViewState["ShowRecepeAndSuggested"] == null)
                {
                    ViewState["ShowRecepeAndSuggested"] = false;
                }

                return (bool)ViewState["ShowRecepeAndSuggested"];
            }
            set
            {
                ViewState["ShowRecepeAndSuggested"] = value;
            }
        }

        public void SetButtonFilterXml(XmlElement buttonXml)
        {
            buttonXml.SetAttribute("posid", string.Empty);
            buttonXml.SetAttribute("filter", "true");

            buttonXml.SetAttribute("pricelevel", ddlSelectOne_PriceLevel_Filter.SelectedValue);

            if (icpSelectOne_ItemClass.ItemClassId != Guid.Empty)
            {
                buttonXml.SetAttribute("itemclassid", icpSelectOne_ItemClass.ItemClassId.ToString());
            }
            else
            {
                buttonXml.SetAttribute("itemclassid", string.Empty);
            }
            buttonXml.SetAttribute("sortby", itemSortAttribute.SortBy);
            buttonXml.SetAttribute("sortattribute", itemSortAttribute.GetCurrentAttributeName());

            if (ShowRecepeAndSuggested)
            {
                buttonXml.SetAttribute("selectrecipe", chkSelectRecipeMods.Checked.ToString().ToLower());
                buttonXml.SetAttribute("selectsuggested", chkSelectSuggestedMods.Checked.ToString().ToLower());
            }
        }

        public void ClearButtonFilterXml(XmlElement buttonXml)
        {
            buttonXml.SetAttribute("filter", "false");
            buttonXml.SetAttribute("sortby", string.Empty);
            buttonXml.SetAttribute("sortattribute", string.Empty);
            buttonXml.SetAttribute("itemclassid", string.Empty);
            buttonXml.SetAttribute("selectrecipe", string.Empty);
            buttonXml.SetAttribute("selectsuggested", string.Empty);
        }


        private string SessionName
        {
            get
            {
                if (Page is EOSMenus)
                {
                    return "EOSMenuItemNode";
                }
                else
                {
                    return "menuItemNode";
                }
            }
        }

        public void Show(bool show, XmlElement menuItemXml, XmlElement buttonXml)
        {
            this.Visible = show;


            if (menuItemXml == null)
            {
                menuItemXml = (XmlElement)Session[SessionName];
            }

            if (show)
            {
                //Sort by popularity is only enabled for Kiosk menus
                if (Page is EOSMenus)
                {
                    ListItem sortByPopularity = ((DropDownList) itemSortAttribute?.FindControl("SortByDropdown"))?.Items.FindByValue("Popularity");
                    if (sortByPopularity != null)
                    {
                        sortByPopularity.Enabled = false;
                    }
                }

                if (buttonXml != null)
                {
                    chkSelectRecipeMods.Checked = buttonXml.GetAttribute("selectrecipe").ToString().ToLower() == "true";
                    chkSelectSuggestedMods.Checked = buttonXml.GetAttribute("selectsuggested").ToString().ToLower() == "true";
                }
                else
                {
                    chkSelectRecipeMods.Checked = false;
                    chkSelectSuggestedMods.Checked = false;
                }

                if (CurrentMenuValues.CurrentOrderProcess.PriceLevels.Count > 0)
                {
                    trSelectOne_Filter_PriceLevel.Visible = true;
                }

                if (ddlSelectOne_PriceLevel_Filter.Items.Count == 0)
                {
                    ddlSelectOne_PriceLevel_Filter.Items.Add(new ListItem(String.Empty, String.Empty));
                    foreach (string pricelevel in CurrentMenuValues.CurrentOrderProcess.PriceLevels)
                    {
                        ddlSelectOne_PriceLevel_Filter.Items.Add(new ListItem(pricelevel, pricelevel));
                    }
                }


                BindSelectOneFilter(menuItemXml);
            }
            else
            {
                chkSelectRecipeMods.Checked = false;
                chkSelectSuggestedMods.Checked = false;
            }


            if (buttonXml != null)
            {
                //set the item class id
                string itemClassIdString = buttonXml.GetAttribute("itemclassid");
                Guid itemClassId = Guid.Empty;
                if (!Guid.TryParse(itemClassIdString, out itemClassId))
                {
                    itemClassId = Guid.Empty;
                }
                icpSelectOne_ItemClass.ItemClassId = itemClassId;

                trSortAttribute.Visible = true;
                itemSortAttribute.SetCurrentSortbyAttribute(buttonXml.GetAttribute("sortby"));
                if (buttonXml.GetAttribute("sortby") == "ATTRIBUTE")
                {
                    itemSortAttribute.SetSortAttributeName(buttonXml.GetAttribute("sortattribute"));
                }

                ListItem priveLevelItem = ddlSelectOne_PriceLevel_Filter.Items.FindByValue(buttonXml.GetAttribute("pricelevel"));
                if (priveLevelItem != null)
                {
                    ddlSelectOne_PriceLevel_Filter.SelectedValue = priveLevelItem.Value;
                }
            }


            modsAndSuggested.Visible = ShowRecepeAndSuggested;
        }

        protected void btnSelectOne_AddAttribute_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtSelectOne_AttributeNAme.Text;
                string value = txtSelectOne_AttributeValue.Text;
                string op = txtSelectOne_AttributeOperator.Text;

                // Make sure an item was selected from the dropdown list
                if (name != string.Empty && value != string.Empty)
                {
                    XmlNode node = (XmlNode)Session[SessionName];
                    string nodeButtonName = node.Attributes["buttontype"].Value;
                    XmlElement buttonNode = (XmlElement)node.SelectSingleNode("./" + nodeButtonName);

                    XmlNodeList nameList = buttonNode.SelectNodes(string.Format("./ATTRIBUTE[@name = '{0}']", name));

                    if (nameList.Count > 0)
                    {
                        BasePage.AddNotificationError("An attribute filter with this name already exists.");
                    }
                    else
                    {
                        XmlElement attribute = node.OwnerDocument.CreateElement("ATTRIBUTE");
                        buttonNode.AppendChild(attribute);
                        XmlAttribute nameAtt = node.OwnerDocument.CreateAttribute("name");
                        XmlAttribute valueAtt = node.OwnerDocument.CreateAttribute("value");
                        XmlAttribute operatorAtt = node.OwnerDocument.CreateAttribute("operator");

                        nameAtt.Value = name;
                        valueAtt.Value = value;
                        operatorAtt.Value = op;

                        attribute.Attributes.Append(nameAtt);
                        attribute.Attributes.Append(valueAtt);
                        attribute.Attributes.Append(operatorAtt);

                        txtSelectOne_AttributeNAme.Text = string.Empty;
                        txtSelectOne_AttributeValue.Text = string.Empty;
                        txtSelectOne_AttributeOperator.Text = string.Empty;
                        BindSelectOneFilter(node);
                    }
                }
                else
                {
                    BasePage.AddNotificationError("Both fields are required.");
                }

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void rgSelectOne_Attributes_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "DeleteAttribute")
            {
                XmlNode node = (XmlNode)Session[SessionName];
                string nodeButtonName = node.Attributes["buttontype"].Value;
                XmlElement buttonNode = (XmlElement)node.SelectSingleNode("./" + nodeButtonName);

                string name = e.CommandArgument.ToString();


                XmlNodeList nameList = buttonNode.SelectNodes(string.Format("./ATTRIBUTE[@name = '{0}']", name));
                if (nameList.Count > 0)
                {
                    nameList[0].ParentNode.RemoveChild(nameList[0]);
                }

                BindSelectOneFilter(node);
            }
        }

        //MM-2015 Binds data to the grid and shows operator value as well
        private void BindSelectOneFilter(XmlNode menuItem)
        {
            string nodeButtonName = menuItem.Attributes["buttontype"].Value;
            XmlElement buttonNode = (XmlElement)menuItem.SelectSingleNode("./" + nodeButtonName);

            XmlNodeList attributeList = buttonNode.SelectNodes("./ATTRIBUTE");

            DataTable dt = new DataTable("Items");
            dt.Columns.Add("Name", System.Type.GetType("System.String"));
            dt.Columns.Add("Value", System.Type.GetType("System.String"));
            dt.Columns.Add("Operator", System.Type.GetType("System.String"));    // Adding Operator att

            foreach (XmlElement attribute in attributeList)
            {
                string name = attribute.GetAttribute("name");
                string value = attribute.GetAttribute("value");
                string op = attribute.GetAttribute("operator");
                if (string.IsNullOrEmpty(op))
                {
                    op = "Equals";
                    attribute.SetAttribute("operator", "Equals");
                }



                dt.Rows.Add(name, value, op);    // Adding new attribute
            }

            DataView dv = dt.DefaultView;
            dv.Sort = "Name ASC";

            rgSelectOne_Attributes.DataSource = dv;
            rgSelectOne_Attributes.DataBind();
        }

        public string GetPriceLevel()
        {
            return ddlSelectOne_PriceLevel_Filter.SelectedValue;
        }

        public string GetItemSort()
        {
            return itemSortAttribute.GetCurrentAttributeName();
        }

        protected void btnSelectOne_TestITems_Click(object sender, EventArgs e)
        {
            try
            {
                XmlNode node = (XmlNode)Session[SessionName];
                string nodeButtonName = node.Attributes["buttontype"].Value;
                XmlElement buttonNode = (XmlElement)node.SelectSingleNode("./" + nodeButtonName);
                XmlNodeList attributeList = buttonNode.SelectNodes("./ATTRIBUTE");
                string itemClassId = string.Empty;
                if (icpSelectOne_ItemClass.ItemClassId != Guid.Empty)
                {
                    itemClassId = icpSelectOne_ItemClass.ItemClassId.ToString();
                }

                string itemType = string.Empty;
                if (nodeButtonName == "SELECTONE")
                {
                    itemType = "Item";
                }
                else
                {
                    itemType = "Modifier";
                }

                string attributeName = this.GetItemSort(); // itemSortAttribute.GetCurrentAttributeName();


                iaItemAttribute.ShowItemsForAttributes(attributeList, this.GetPriceLevel(), itemType, attributeName, itemClassId);

                pnlPopupItemTestContainer.Visible = true;
                mpeItemTest.TargetControlID = "btnSelectOne_TestItems";
                mpeItemTest.Show();

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void btnPopupItemTest_Close_Click(object sender, EventArgs e)
        {
            //save the menu menu node, update the dropdown, and select the menu in the dropdown.
            try
            {
                //hide the popup now
                pnlPopupItemTestContainer.Visible = false;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
              // base.HandleError(ex);
            }
        }

    }
}