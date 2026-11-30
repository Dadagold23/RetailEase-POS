using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Data;


namespace NEXTEP.Gateway.Web.MenuManagement
{
   
    public partial class ItemAttributesSelector : System.Web.UI.UserControl
    {
        public delegate XmlElement GetAttributeParentNodeEvent(string key);
        
        public event GetAttributeParentNodeEvent GetAttributeParentNode;

        public delegate void testButtonPressed();
        public event testButtonPressed getSortAttribute;

        public string SortAttribute
        {
            get { return _sortAttribute; }
            set { _sortAttribute = value;} 
        }

        public bool ShowOperator
        {
            get { return _showOperator; }
            set { _showOperator = value; }
        }
        

        private string _sortAttribute = string.Empty;

        private bool _isMenuBoard = false;
        private bool _showOperator = true;

        public bool IsMenuBoard
        {
            get { return _isMenuBoard; }
            set { _isMenuBoard = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if(!ShowOperator)
            {
                txtSelectOne_AttributeOperator.Enabled = false;
            }
        }

        private XmlElement AttributesParentNode
        {
            get 
            {
                if (GetAttributeParentNode != null)
                {
                    return GetAttributeParentNode(Key);
                }


                return null;
            }
        }

        public XmlNodeList GetAttributeList()
        {
            XmlNodeList attributeList = AttributesParentNode.SelectNodes("./ATTRIBUTE");
            return attributeList;
        }
        
        public string Key
        {
            get { return ViewState["key"].ToString(); }
            set { ViewState["key"] = value; }
        }

        public bool ShowTestButton
        {
            get
            {
                if (ViewState["ShowTestButton"] == null)
                {
                    return false;
                }
                return Convert.ToBoolean(ViewState["ShowTestButton"]);
            }
            set { ViewState["ShowTestButton"] = value; }
        }
        

        public void Show()
        {
            //do the databinding...
            BindAttributes();
            btnTestItems.Visible = ShowTestButton;
        }
        // MM-2015  Adds operator attribute to the xml file for MenuBoards to support Equal or NotEqual in Menu Genie.
        protected void btnAddAttribute_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                string value = txtValue.Text;
                string op = txtSelectOne_AttributeOperator.Text;  // adding operator attribute


                // Make sure an item was selected from the dropdown list
                if (name != string.Empty && value != string.Empty)
                {

                    XmlNodeList nameList = AttributesParentNode.SelectNodes(string.Format("./ATTRIBUTE[@name = '{0}']", name));

                    if (nameList.Count > 0)
                    {
                        if (ErrorLabel != null)
                        {
                            ErrorLabel.Text = "An attribute filter with this name already exists.";

                        }
                    }
                    else
                    {

                        XmlElement attribute = AttributesParentNode.OwnerDocument.CreateElement("ATTRIBUTE");
                        AttributesParentNode.AppendChild(attribute);
                        XmlAttribute nameAtt = AttributesParentNode.OwnerDocument.CreateAttribute("name");
                        XmlAttribute valueAtt = AttributesParentNode.OwnerDocument.CreateAttribute("value");
                        XmlAttribute operatorAtt = AttributesParentNode.OwnerDocument.CreateAttribute("operator");  // adding operator attribute

                        nameAtt.Value = name;
                        valueAtt.Value = value;
                        operatorAtt.Value = op;

                        attribute.Attributes.Append(nameAtt);
                        attribute.Attributes.Append(valueAtt);
                        attribute.Attributes.Append(operatorAtt);

                        txtName.Text = string.Empty;
                        txtValue.Text = string.Empty;
                        txtSelectOne_AttributeOperator.Text = string.Empty;

                        BindAttributes();
                    }
                }
                else
                {
                    if (ErrorLabel != null)
                    {
                        ErrorLabel.Text = "Both fields are required.";
                    }
                }

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void dgAttributes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteAttribute")
            {
                string name = e.CommandArgument.ToString();
                
                XmlNodeList nameList = AttributesParentNode.SelectNodes(string.Format("./ATTRIBUTE[@name = '{0}']", name));
                if (nameList.Count > 0)
                {
                    nameList[0].ParentNode.RemoveChild(nameList[0]);
                }

                BindAttributes();
            }
        }

        //MM-2015 Binds data to the grid and shows operator value as well.
        private void BindAttributes()
        {
            XmlNodeList attributeList = AttributesParentNode.SelectNodes("./ATTRIBUTE");

            DataTable dt = new DataTable("Items");
            dt.Columns.Add("Name", System.Type.GetType("System.String"));
            dt.Columns.Add("Value", System.Type.GetType("System.String"));
          
            dt.Columns.Add("Operator", System.Type.GetType("System.String")); // Adding operator attribute

            foreach (XmlElement attribute in attributeList)
            {
                string name = attribute.GetAttribute("name");
                string value = attribute.GetAttribute("value");
                // Adding opeartor attribute               
                string op = attribute.GetAttribute("operator");
                if (string.IsNullOrEmpty(op))
                {
                    op = "Equals";
                    attribute.SetAttribute("operator", "Equals");
                }


                dt.Rows.Add(name, value, op);
                // dt.Rows.Add(name, value);
            }

            DataView dv = dt.DefaultView;
            dv.Sort = "Name ASC";

            dgAttributes.DataSource = dv;
            dgAttributes.DataBind();
        }


        protected void btnTestItems_Click(object sender, EventArgs e)
        {
            try
            {
                if (getSortAttribute != null)
                {
                    getSortAttribute();
                }
                XmlNode node;
                XmlNodeList attributeList;
                string nodeButtonName = string.Empty;
                if (_isMenuBoard)
                {
                    node = (XmlNode)Session["menuBoardItemNode"];
                    attributeList = node.SelectNodes("./MENUBOARDITEM/ATTRIBUTE");
                }
                else
                {     
                    if (Page is EOSMenus)
                    {
                        node = (XmlNode)Session["EOSMenuItemNode"];
                    }
                    else
                    {
                        node = (XmlNode)Session["menuItemNode"];
                    }
                    nodeButtonName = node.Attributes["buttontype"].Value;
                    XmlElement buttonNode = (XmlElement)node.SelectSingleNode("./" + nodeButtonName);
                    attributeList = buttonNode.SelectNodes("./ATTRIBUTE");
                }

                string itemType = string.Empty;
                if (_isMenuBoard 
                    || nodeButtonName == "SELECTONE"
                    || nodeButtonName == "SELECTONEQUANTITY"
                    || nodeButtonName == "SELECTMANYITEM")
                {
                    itemType = "Item";
                }
                else
                {
                    itemType = "Modifier";      
                }

                iaItemAttribute.ShowItemsForAttributes(attributeList,string.Empty , itemType, SortAttribute);
                pnlPopupItemTestContainer.Visible = true;
                mpeItemTest.TargetControlID = "btnTestItems";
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
                Common.API.Logger.Publish(ex);
            }
        }

    }
}