using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.MenuManagement
{
    public delegate void NeedsMenuXmlHandler(object sender, out string menuXml);

    public partial class MenuPrompt : System.Web.UI.UserControl
    {

        private const string EOSMENU_POSTBACK_URL = "~/web/MenuManagement/EOSMenus.aspx?";
        private const string MENU_POSTBACK_URL = "~/web/MenuManagement/Menus.aspx?";

        public event RadComboBoxSelectedIndexChangedEventHandler SelectedIndexChanged;
        public event NeedsMenuXmlHandler NeedsMenuXml;

        #region props

        public bool ShowGoToNext
        {
            get
            {
                if (ViewState["ShowGoToNext"] == null)
                {
                    ViewState["ShowGoToNext"] = false;
                }

                return (bool)ViewState["ShowGoToNext"];
            }
            set
            {
                ViewState["ShowGoToNext"] = value;
            }
        }

        public bool ShowAdd
        {
            get
            {
                if (ViewState["ShowAdd"] == null)
                {
                    ViewState["ShowAdd"] = false;
                }

                return (bool)ViewState["ShowAdd"];
            }
            set
            {
                ViewState["ShowAdd"] = value;
            }
        }

        public bool ReadOnly
        {
            get
            {
                if (ViewState["ReadOnly"] == null)
                {
                    ViewState["ReadOnly"] = false;
                }

                return (bool)ViewState["ReadOnly"];
            }
            set
            {
                ViewState["ReadOnly"] = value;
            }
        }
        public bool DisbleDropDown
        {
            get
            {
                if (ViewState["DisbleDropDown"] == null)
                {
                    ViewState["DisbleDropDown"] = false;
                }

                return (bool)ViewState["DisbleDropDown"];
            }
            set
            {
                ViewState["DisbleDropDown"] = value;
            }
        }

        public bool LoadEmptyRow
        {
            get
            {
                if (ViewState["LoadEmptyRow"] == null)
                {
                    ViewState["LoadEmptyRow"] = false;
                }

                return (bool)ViewState["LoadEmptyRow"];
            }
            set
            {
                ViewState["LoadEmptyRow"] = value;
            }
        }


        public bool IsLoaded
        {
            get
            {
                if (ViewState["IsLoaded"] == null)
                {
                    return false;

                }
                return (bool)ViewState["IsLoaded"];

            }
            set { ViewState["IsLoaded"] = value; }
        }

        public bool IsRequired
        {
            get
            {
                if (ViewState["IsRequired"] == null)
                {
                    return true;

                }
                return (bool)ViewState["IsRequired"];

            }
            set { ViewState["IsRequired"] = value; }
        }

        public string MenuToExclude
        {
            get
            {
                if (ViewState["MenuToExclude"] == null)
                {
                    return string.Empty;

                }
                return (string)ViewState["MenuToExclude"];

            }
            set { ViewState["MenuToExclude"] = value; }
        }



        public bool AutoPostBack
        {
            get
            {
                return cmbMenu.AutoPostBack;
            }
            set
            {
                cmbMenu.AutoPostBack = true;
            }

        }

        public string SelectedMenuId
        {
            get
            {
                return (cmbMenu.SelectedValue ?? string.Empty);
            }
            set
            {
                if (!IsLoaded || cmbMenu.Items.Count == 0)
                {
                    LoadMenus();
                }

                //if resetting to empty/null then hide sub and clear cat
                cmbMenu.SelectedIndex = 0;
                if (value != null)
                {
                    RadComboBoxItem item;
                    cmbMenu.ClearSelection();
                    cmbMenu.Text = string.Empty;
                    item = cmbMenu.FindItemByValue(value);
                    if (item != null)
                    {
                        item.Selected = true;
                    }
                }
            }
        }

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                if (Request.Form["__EVENTARGUMENT"] != null &&
                    Request.Form["__EVENTARGUMENT"] == "refresh")
                {
                    IsLoaded = false;
                }
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            btnMenuPromptAddMenu.Visible = !ReadOnly && ShowAdd;
            btnGoToMenuItems.Visible = ShowGoToNext;

            if (btnGoToMenuItems.Visible)
            {
                if (Page is EOSMenus)
                {
                    btnGoToMenuItems.PostBackUrl = EOSMENU_POSTBACK_URL;
                }
                else if (Page is Menus)
                {
                    btnGoToMenuItems.PostBackUrl = MENU_POSTBACK_URL;
                }
            }

            cmbMenu.Enabled = !DisbleDropDown;
        }

        protected void btnAddMenu_Click(object sender, ImageClickEventArgs e)
        {
            if (Page is BaseMenusPage)
            {
                ((BaseMenusPage)Page).ShowAddMenuPopup();
            }
        }

        protected void btnGoToMenuItems_Click(object sender, ImageClickEventArgs e)
        {
            ProcessViewMenuItemsClick();
        }

        private void ProcessViewMenuItemsClick()
        {
            if (this.SelectedMenuId.Length > 0)
            {
                if (Page is BaseMenusPage)
                {
                    ((BaseMenusPage)Page).ViewMenuItems(SelectedMenuId);
                }
            }
        }

        public void ReloadMenus()
        {
            IsLoaded = false;
            cmbMenu.Items.Clear();
        }


        public void RemoveMenu(string menuId)
        {
            //removes a menu from the dropdown
            ReloadMenus();
            MenuToExclude = menuId;
        }


        public void SelectFirstRow()
        {
            if (cmbMenu.Items.Count > 0)
            {
                cmbMenu.SelectedIndex = 0;
            }
        }

        public void LoadMenus()
        {
            IsLoaded = true;
            DataTable dt = GetMenus(string.Empty, -1);
            cmbMenu.DataSource = dt;
            cmbMenu.DataBind();
        }

        protected void cmbMenu_DataBound(object sender, EventArgs e)
        {

        }

        protected void cmbMenu_ItemDataBound(object sender, Telerik.Web.UI.RadComboBoxItemEventArgs e)
        {

        }

        protected void cmbMenu_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            try
            {
                DataTable dt = GetMenus(e.Text, e.NumberOfItems);
                cmbMenu.DataSource = dt;
                e.EndOfItems = (dt.Rows.Count == 0); //no more when the number of rows returned is less than the numbe requested
                cmbMenu.DataBind();
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }

        protected void cmbMenu_PreRender(object sender, EventArgs e)
        {
            try
            {
                cmbMenu.Enabled = !DisbleDropDown;

                rfMenu.Enabled = IsRequired;
                //rfMenu.ErrorMessage = ErrorMessage;

                if (!IsLoaded && cmbMenu.Items.Count == 0 && Visible && !DisbleDropDown)
                {
                    LoadMenus();
                }
            }
            catch (Exception ex)
            {
                NEXTEP.Gateway.Common.API.Logger.Publish(ex);
            }
        }

        protected void cmbMenu_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (SelectedIndexChanged != null)
            {
                SelectedIndexChanged(sender, e);
            }
        }

        private DataTable GetMenus(string searchString, int maxCount)
        {
            try
            {
                string menuXml = string.Empty;
                if (NeedsMenuXml != null)
                {
                    NeedsMenuXml(this, out menuXml);
                }

                if (string.IsNullOrWhiteSpace(menuXml))
                {
                    menuXml = ((BaseMenusPage)Page).GetLoadedMenusAsString();
                }

                DataTable dtMenus = NEXTEP.Gateway.Common.API.Collections.MenusXml.GetMenus(menuXml);

              //  int rows = maxCount + 200;
                DataView dv = dtMenus.DefaultView;

                //just return all...
                string search = searchString.Replace("'", "''");
                dv.RowFilter = string.Format("Title like '%{0}%' OR Tag like '%{0}%' OR Name like '%{0}%'", search);
                dv.Sort = "Id ASC";

                int itemOffset = Math.Max(maxCount, 0);
                int endOffset = Math.Min(itemOffset + 200, dv.Count);

                if (maxCount < 0)
                {
                    endOffset = dv.Count;
                }

                cmbMenu.Items.Clear();

                DataTable dt = new DataTable("Menus");
                dt.Columns.Add("Id", Type.GetType("System.String"));
                dt.Columns.Add("Name", Type.GetType("System.String"));

                List<DataRow> tagRows = new List<DataRow>();

                for (int i = itemOffset; i < endOffset; i++)
                {
                    string Id = dv[i]["Id"].ToString();
                    string Name = dv[i]["Name"].ToString();
                    dt.Rows.Add(Id, Name);
                }
                
                if (dt.Rows.Count == 0 || LoadEmptyRow)
                {
                    System.Data.DataRow dr = dt.NewRow();
                    dr["Id"] = string.Empty;
                    dr["Name"] = string.Empty;
                    dt.Rows.InsertAt(dr, 0);
                }

                return dt;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
            }

            return null;
        }
    }
}