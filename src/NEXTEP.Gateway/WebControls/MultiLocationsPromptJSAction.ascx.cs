using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using System.Collections;
using System.Data;


namespace NEXTEP.Gateway.WebControls
{
    public partial class MultiLocationsPromptJSAction : BaseUserControl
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
                if (Visible)
                {
                    LoadLocations();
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
                foreach (ListItem item in lbSelectedLocations.Items)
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