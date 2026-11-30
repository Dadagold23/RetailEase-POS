using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public partial class ItemAttribute : System.Web.UI.UserControl
    {

        public string SortBy => SortByDropdown.SelectedValue == "Name" ? "BUTTONTEXT" : SortByDropdown.SelectedValue.ToUpper();

        private bool showAttributeBox = false;

        protected void Page_Load(Object sender, EventArgs e)
        {

        }

        protected void DropdownChanged(Object sender, EventArgs e)
        {
            //rebind menu items on Menus.aspx to prevent button type dropdowns from loosing binding during the post back.
            RadGrid rad = (RadGrid) Parent.FindControl("grdMenuItems");
            rad?.Rebind();

            if (SortByDropdown.SelectedValue == "Attribute")
            {
                showAttributeBox = true;
            }
            else
            {
                showAttributeBox = false;
                txtName.Text = "";
            }
            txtName.Visible = showAttributeBox;
            AttributeNameLabel.Visible = showAttributeBox;
        }

        public string GetCurrentAttributeName()
        {
            if (txtName.Visible)
                return txtName.Text;
            else
                return "";
        }

        public void SetSortAttributeName(string name )
        {
            txtName.Text = name;
        }
        public void SetCurrentSortbyAttribute(string name = "")
        {
            txtName.Text = string.Empty;
            showAttributeBox = false;

            if (!string.IsNullOrEmpty(name))
            {
                switch (name)
                {
                    case "ATTRIBUTE":
                        SortByDropdown.SelectedValue = "Attribute";
                        showAttributeBox = true;
                        break;
                    case "POPULARITY":
                        SortByDropdown.SelectedValue = "Popularity";
                        break;
                    case "BUTTONTEXT":
                        SortByDropdown.SelectedValue = "Name";
                        break;
                }
            }
            else
            {
                SortByDropdown.SelectedValue = "Name";
            }

            txtName.Visible = showAttributeBox;
            AttributeNameLabel.Visible = showAttributeBox;
        }

        public void DisableSortByDropdown()
        {
            SortByDropdown.Visible = false;
            SortByLabel.Visible = false;
        }
    }
}