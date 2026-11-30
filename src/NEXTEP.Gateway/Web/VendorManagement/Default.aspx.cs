using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.VendorManagement
{
   
    public partial class Vendors : BasePage
    {
        private bool mblnAllowLocationChange = true;     
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                StateProvinceDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

                if (!IsPostBack)
                {
                    if (Session["LocationMasterId"] == null)
                    {
                        SetLocationMaster(Resources.NotificationMessages.Vendor_LocationNotAvailable, Resources.NotificationMessages.Vendor_LocationNotAvailable);
                    }
                    InitializeControls();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public override bool AllowLocationChange
        {
            get
            {
                return mblnAllowLocationChange;
            }
        }

        public override bool AllowCompanyChange
        {
            get
            {
                return mblnAllowLocationChange;
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.VendorManagement_Access; }
        }

       

        protected void grdVendors_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                
                if (Session["LocationMasterId"] != null)
                {
                    grdVendors.DataSource = NEXTEP.Gateway.Common.API.Vendor.GetAllVendors(Session["LocationMasterId"].ToString(), this.CompanyId, txtSearch.Text);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private string FormatPhone(string phone)
        {
            string phoneNumberText = phone;
            double phoneNumber;

            if (Double.TryParse(phoneNumberText, out phoneNumber))
            {
                return string.Format("{0:(###)###-####}", phoneNumber);
            }
            else
            {
                return phone;
            }
        }

        protected void grdVendors_OnItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;

                item.Cells[8].Text = FormatPhone(item.Cells[8].Text);

                if (IsReadOnly)
                {
                    ImageButton delete = (ImageButton)e.Item.FindControl("btnRemoveVendor");
                    delete.Visible = false;

                }
            }
        }

        protected void EditVendor(object sender, EventArgs e)
        {
            try
            {
                LinkButton link = sender as LinkButton;
                Session["VendorId"] = link.CommandArgument;
                Session["SelectedInventoryClasses"] = null;
                EditView();
                Vendor vendor = new Vendor(link.CommandArgument, CompanyId);
                PopulateControls(vendor);
                
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void PopulateControls(Vendor vendor)
        {
            txtName.Text = vendor.Name;
            txtAddress1.Text = vendor.AddressLine1;
            txtAddress2.Text = vendor.AddressLine2;
            txtCity.Text = vendor.City;
            txtZip.Text = vendor.PostalCode;
            ddlCountry.SelectedValue = vendor.Country;
            ddlState.SelectedValue = vendor.State;

            ControlUtilities.PopulatePhoneFields(vendor.Phone, txtPhone1, txtPhone2, txtPhone3);
            ControlUtilities.PopulatePhoneFields(vendor.Fax, txtFax1, txtFax2, txtFax3);
			email.Text = vendor.Email;

            clbDeliveryDays.Items[0].Selected = vendor.SundayDelivery;
            clbDeliveryDays.Items[1].Selected = vendor.MondayDelivery;
            clbDeliveryDays.Items[2].Selected = vendor.TuesdayDelivery;
            clbDeliveryDays.Items[3].Selected = vendor.WednesdayDelivery;
            clbDeliveryDays.Items[4].Selected = vendor.ThursdayDelivery;
            clbDeliveryDays.Items[5].Selected = vendor.FridayDelivery;
            clbDeliveryDays.Items[6].Selected = vendor.SaturdayDelivery;

            if (vendor.DefaultVendorTermId.Length > 0)
            {
                vtpVendor.VendorTermId = new Guid(vendor.DefaultVendorTermId);
            }
        }

        protected void RemoveVendor(object sender, EventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    return;
                }
                ImageButton btn = sender as ImageButton;
                Vendor vendor = new Vendor(this.CompanyId);
                vendor.VendorId = new Guid(btn.CommandArgument);
                vendor.Delete();
                grdVendors.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        public override void CompanyChanged()
        {
            LocationChanged();
        }

        public override void LocationChanged()
        {
            SetLocationMaster(Resources.NotificationMessages.Vendor_LocationNotAvailable, Resources.NotificationMessages.Vendor_LocationNotAvailable);
            grdVendors.Rebind();
        }

        private void InitializeControls()
        {
            CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);

            var countries = (from r in
                                 from c in cultures
                                 select new RegionInfo(c.LCID)
                             orderby r.EnglishName ascending
                             select new ListItem(r.EnglishName, r.TwoLetterISORegionName))
                              .Distinct();

            foreach (ListItem countryItem in countries)
            {
                ddlCountry.Items.Add(countryItem);
            }
            SetCountryDefault();
        }

        protected void btnDetails_Click(object sender, EventArgs e)
        {
            tabDetails.Visible = true;
            Session["SelectedInventoryClasses"] = GetSelectedInventoryClasses();
            tabInventoryClasses.Visible = false;
        }

        protected void btnInventoryClasses_Click(object sender, EventArgs e)
        {
            tabDetails.Visible = false;
            tabInventoryClasses.Visible = true;
            PopulateSelectedInventoryClasses();
            PopulateAvailableInventoryClasses();
        }

        private void PopulateSelectedInventoryClasses()
        {
            DataSet selectedInventoryClasses = new DataSet();
            
            if (Session["SelectedInventoryClasses"] != null)
            {
                //TODO populate from the session - this will handle scenarios where they add some inventory classes, then navigate away and back. 
                selectedInventoryClasses = (DataSet)Session["SelectedInventoryClasses"];
            }

            else if (Session["VendorId"] != null)
            {
                Vendor vendorManager = new Vendor(this.CompanyId);
                vendorManager.VendorId = new Guid(Session["VendorId"].ToString());
                selectedInventoryClasses = vendorManager.GetAllInventoryClassesAssociatedWithVendor();
                Session["SelectedInventoryClasses"] = selectedInventoryClasses;
            }

            else
            { 
                //They have not saved a vendor, and there are no selected inventory classes. Create a stub table to bind to.
                DataTable dt = new DataTable();
                dt.Columns.Add("InventoryClassId");
                dt.Columns.Add("Name");
                selectedInventoryClasses.Tables.Add(dt);
            }

            lbSelectedInventoryClasses.DataSource = selectedInventoryClasses;
            lbSelectedInventoryClasses.DataValueField = "InventoryClassId";
            lbSelectedInventoryClasses.DataTextField = "Name";
            lbSelectedInventoryClasses.DataBind();
        }

        private void PopulateAvailableInventoryClasses()
        {
            Vendor vendorManager = new Vendor(this.CompanyId);
            if (txtInventoryClassName.Text.Length > 0)
            {
                vendorManager.InventoryClassName = txtInventoryClassName.Text;
            }
            if (txtInventoryClassProductId.Text.Length > 0)
            {
                vendorManager.InventoryClassProductId = txtInventoryClassProductId.Text;
            }
            if (Session["LocationMasterId"] != null)
            {
                vendorManager.LocationMasterId = Session["LocationMasterId"].ToString();
            }
            if (Session["VendorId"] != null)
            {
                vendorManager.VendorId = new Guid(Session["VendorId"].ToString());
            }
            ItemClass item = icpItemClassPrompt.SelectedItemClass;
            if (item != null)
            {
                vendorManager.ParentItemClassId = item.ParentItemClassId;
                vendorManager.ItemClassId = item.ItemClassId;
            }
            vendorManager.SelectedInventoryClassIds = GetSelectedInventoryClassIds();
            lbAvailableInventoryClasses.DataSource = vendorManager.SearchVendorInventoryClass();
            lbAvailableInventoryClasses.DataValueField = "InventoryClassId";
            lbAvailableInventoryClasses.DataTextField = "Name";
            lbAvailableInventoryClasses.DataBind();
        }

        private DataSet GetSelectedInventoryClasses()
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("InventoryClassId");
            dt.Columns.Add("Name");
            
            for (int i = lbSelectedInventoryClasses.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedInventoryClasses.Items[i];
                DataRow dr = dt.NewRow();
                dr["InventoryClassId"] = Item.Value;
                dr["Name"] = Item.Text;
                dt.Rows.Add(dr);
            }
            ds.Tables.Add(dt);
            return ds;
        }

        private DataTable GetSelectedInventoryClassIds()
        { 
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(Guid));

            for (int i = lbSelectedInventoryClasses.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedInventoryClasses.Items[i];
                dt.Rows.Add(new object[] { new Guid(Item.Value) });
            }

            return dt;
        }

        protected void btnAddVendor_Click(object sender, EventArgs e)
        {
            EditView();
            Session["VendorId"] = null;
            Session["SelectedInventoryClasses"] = null;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            grdVendors.Rebind();
        }

        protected void btnSaveVendor_Click(object sender, EventArgs e)
        {
            if (IsReadOnly)
            {
                return;
            }
            SaveVendor();
        }

        protected void btnCancelVendor_Click(object sender, EventArgs e)
        {
            SearchView(false);
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            if(rights == Common.Enumerations.PermissionRights.ReadOnly)
            {
                btnSaveVendor.Visible = false;
                btnAddVendor.Visible = false;    
            }
        }

        private void SaveVendor()
        {
            try
            {
                NEXTEP.Gateway.Common.API.Vendor vendor = new NEXTEP.Gateway.Common.API.Vendor(CompanyId);
                vendor.Name = txtName.Text;
                vendor.AddressLine1 = txtAddress1.Text;
                vendor.AddressLine2 = txtAddress2.Text;
                vendor.City = txtCity.Text;
                vendor.State = ddlState.SelectedValue;
                vendor.PostalCode = txtZip.Text;
                vendor.Country = ddlCountry.SelectedValue;
                vendor.Phone = txtPhone1.Text + txtPhone2.Text + txtPhone3.Text;
                vendor.Fax = txtFax1.Text + txtFax2.Text + txtFax3.Text;
				vendor.Email = email.Text;
                vendor.SundayDelivery = clbDeliveryDays.Items[0].Selected;
                vendor.MondayDelivery = clbDeliveryDays.Items[1].Selected;
                vendor.TuesdayDelivery = clbDeliveryDays.Items[2].Selected;
                vendor.WednesdayDelivery = clbDeliveryDays.Items[3].Selected;
                vendor.ThursdayDelivery = clbDeliveryDays.Items[4].Selected;
                vendor.FridayDelivery = clbDeliveryDays.Items[5].Selected;
                vendor.SaturdayDelivery = clbDeliveryDays.Items[6].Selected;
                vendor.LocationMasterId = Session["LocationMasterId"].ToString();
                if (vtpVendor.VendorTermId != Guid.Empty)
                {
                    vendor.DefaultVendorTermId = vtpVendor.VendorTermId.ToString();
                }
                else
                {
                    vendor.DefaultVendorTermId = string.Empty;
                }
                vendor.LastChangedDate = System.DateTime.Now;
                vendor.LastChangedUser = CurrentUser.UserId;
                if (Session["VendorId"] == null)
                {
                    vendor.Create();
                }
                else
                {
                    vendor.VendorId = new Guid(Session["VendorId"].ToString());
                    vendor.Update();
                }

                SaveVendorInventoryClasses(vendor);

                SearchView(true);
                
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
            }
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableInventoryClasses.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableInventoryClasses.Items[i];

                lbSelectedInventoryClasses.Items.Insert(0, Item);
                lbAvailableInventoryClasses.Items.Remove(Item);
            }

            Session["SelectedInventoryClasses"] = GetSelectedInventoryClasses();
            SortListBoxes(lbSelectedInventoryClasses);
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableInventoryClasses.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableInventoryClasses.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedInventoryClasses.Items.Insert(0, Item);
                    lbAvailableInventoryClasses.Items.Remove(Item);
                }
            }

            Session["SelectedInventoryClasses"] = GetSelectedInventoryClasses();
            SortListBoxes(lbSelectedInventoryClasses);
        }

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedInventoryClasses.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedInventoryClasses.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedInventoryClasses.Items.Remove(Item);
                    lbAvailableInventoryClasses.Items.Insert(0, Item);
                }
            }

            Session["SelectedInventoryClasses"] = GetSelectedInventoryClasses();
            SortListBoxes(lbAvailableInventoryClasses);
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

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedInventoryClasses.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedInventoryClasses.Items[i];

                lbSelectedInventoryClasses.Items.Remove(Item);
                lbAvailableInventoryClasses.Items.Insert(0, Item);
            }

            Session["SelectedInventoryClasses"] = GetSelectedInventoryClasses();
            SortListBoxes(lbAvailableInventoryClasses);
        }

        protected void btnSearchInventoryClasses_Click(object sender, EventArgs e)
        {
            PopulateSelectedInventoryClasses();
            PopulateAvailableInventoryClasses();
        }

        private void SaveVendorInventoryClasses(Vendor vendor)
        {
            List<string> selectedInventoryClasses = new List<string>();

            for (int i = lbSelectedInventoryClasses.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedInventoryClasses.Items[i];
                selectedInventoryClasses.Add(Item.Value);
            }

            vendor.SaveVendorInventoryClasses(selectedInventoryClasses);
        }

        private void EditView()
        {
            tabGrid.Visible = false;
            tabDetailsParent.Visible = true;
            tabDetails.Visible = true;
            tabInventoryClasses.Visible = false;
            txtName.Focus();
            mblnAllowLocationChange = false;
        }

        private void SearchView(bool rebindGrid)
        {
            ClearControls();
            tabDetailsParent.Visible = false;
            tabDetails.Visible = false;
            tabInventoryClasses.Visible = false;
            tabGrid.Visible = true;
            if (rebindGrid)
            {
                grdVendors.Rebind();
            }
            mblnAllowLocationChange = true;
        }

        private void SetCountryDefault()
        {
            //Default u.s. as selected
            ListItem item = ddlCountry.Items.FindByText("United States");
            if (item != null)
            {
                item.Selected = true;
            }
        }

        private void ClearControls()
        {
            txtName.Text = string.Empty;
            txtAddress1.Text = string.Empty;
            txtAddress2.Text = string.Empty;
            txtCity.Text = string.Empty;
            ddlState.SelectedIndex = 0;
            if (ddlState.Items.Count == 0)
            {
                // Get the state data.
                StateProvinceDataSource.DataBind();
                ddlState.DataBind();
            }
            txtZip.Text = string.Empty;
            SetCountryDefault();
            txtPhone1.Text = string.Empty;
            txtPhone2.Text = string.Empty;
            txtPhone3.Text = string.Empty;
            txtFax1.Text = string.Empty;
            txtFax2.Text = string.Empty;
            txtFax3.Text = string.Empty;
			email.Text = string.Empty;
            clbDeliveryDays.ClearSelection();
            vtpVendor.VendorTermId = Guid.Empty;
            txtInventoryClassName.Text = string.Empty;
            txtInventoryClassProductId.Text = string.Empty;
            icpItemClassPrompt.ItemClassId = new Guid();
        }
    }
}