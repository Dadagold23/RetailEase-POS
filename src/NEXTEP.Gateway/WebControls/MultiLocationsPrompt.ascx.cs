using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;
using System.Collections;
using System.Data;


namespace NEXTEP.Gateway.WebControls
{
    public partial class MultiLocationsPrompt : BaseUserControl
    {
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

        protected void Page_Load(object sender, EventArgs e)
        {
           if (!Page.IsPostBack)
            {
                lblAvailableLocations.Text = "Available " + BasePage.RevenueCenterLabeltextPlural;
                lblSelectedLocations.Text = "Selected " + BasePage.RevenueCenterLabeltextPlural;
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                if (this.Visible)
                {
                    LoadLocations();

                    btnAdd.Enabled = !ReadOnly;
                    btnAddAll.Enabled = !ReadOnly;
                    btnRemove.Enabled = !ReadOnly;
                    btnRemoveAll.Enabled = !ReadOnly;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void LoadLocations()
        {
            if (!IsLoaded)
            {
                DataSet ds = UserLocations.GetLocationsForCurrentUserAndCompany();
                lbSelectedLocations.Items.Clear();
                lbAvailableLocations.Items.Clear();
                lbAvailableLocations.DataSource = ds.Tables[0];
                lbAvailableLocations.DataValueField = "LocationId";
                lbAvailableLocations.DataTextField = "Name";
                lbAvailableLocations.DataBind();
                ds.Dispose();

                IsLoaded = true;
            }
        }

        public List<string> SelectedLocationIds
        {
            get
            {
                List<string> ids = new List<string>(lbSelectedLocations.Items.Count);
                foreach(ListItem item in lbSelectedLocations.Items)
                {
                    ids.Add(item.Value);
                }

                return ids;
            }
        }

        public void SetSelectedLocations(List<string> locationIds)
        {
            IsLoaded = false;
            LoadLocations();

            if (locationIds != null)
            {
                foreach (string loc in locationIds)
                {
                    ListItem item = lbAvailableLocations.Items.FindByValue(loc.ToLower());

                    if (item != null)
                    {
                        lbAvailableLocations.Items.Remove(item);
                        lbSelectedLocations.Items.Insert(0, item);
                    }
                }
            }

            SortListBoxes(lbSelectedLocations);
            SortListBoxes(lbAvailableLocations);
        }

        public List<string> UnSelectedLocationIds
        {
            get
            {
                List<string> ids = new List<string>(lbAvailableLocations.Items.Count);
                foreach (ListItem item in lbAvailableLocations.Items)
                {
                    ids.Add(item.Value.ToLower());
                }

                return ids;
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

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableLocations.Items[i];

                lbSelectedLocations.Items.Insert(0, Item);
                lbAvailableLocations.Items.Remove(Item);
            }

            SortListBoxes(lbSelectedLocations);
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableLocations.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedLocations.Items.Insert(0, Item);
                    lbAvailableLocations.Items.Remove(Item);
                }
            }

            SortListBoxes(lbSelectedLocations);
        }

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedLocations.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedLocations.Items.Remove(Item);
                    lbAvailableLocations.Items.Insert(0, Item);
                }
            }

            SortListBoxes(lbAvailableLocations);
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedLocations.Items[i];

                lbSelectedLocations.Items.Remove(Item);
                lbAvailableLocations.Items.Insert(0, Item);
            }

            SortListBoxes(lbAvailableLocations);
        }

        private void SortListBoxes(ListBox lb)
        {
            SortedList sl = new SortedList();

            foreach (ListItem Item in lb.Items)
            {
                sl.Add(Item.Text + "-" + Item.Value, Item);
            }

            lb.Items.Clear();

            for (int i = 0; i <= sl.Count - 1; i++)
            {
                lb.Items.Add((ListItem)sl.GetByIndex(i));
            }

        }
    }
}