using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;
using System.Web;
using NEXTEP.Gateway.Common.OldCustomerProfiles;
using System.Text;
using System.Text.RegularExpressions;

namespace NEXTEP.Gateway.Web.CustomerManagement
{
    public partial class CustomerManagement : BasePage
    {
        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                StateProvinceDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

                if (!Page.IsPostBack)
                {
                    uxMerge.Attributes.Add("onclick", "ShowMergeForm(); return false;");
                    if (IsReadOnly)
                    {
                        uxDelete.Visible = false;
                    }
                    Common.API.Users.SetLastModule(User.Identity.Name, "CustomerManagement");

                    InitControls();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void OrdersGrid_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                HyperLink editLink = (HyperLink)e.Item.FindControl("EditLink");
                editLink.Attributes["href"] = "#";
                editLink.Attributes["onclick"] = String.Format("return ShowOrderDetails('{0}');", e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["OrderId"]);
            }
        }

        protected void uxHistory_Click(object sender, EventArgs e)
        {
            try
            {
                pnlCustomers.Visible = false;
                pnlEdit.Visible = false;
                pnlHistory.Visible = true;
                OrdersGrid.Rebind();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void uxEdit_Click(object sender, EventArgs e)
        {
            try
            {
                pnlCustomers.Visible = false;
                pnlHistory.Visible = false;
                CustomerId = (Guid)CustomersGrid.MasterTableView.GetSelectedItems()[0].GetDataKeyValue("CustomerID");
                LoadCustomer();
                if (PageRights() == Common.Enumerations.PermissionRights.ReadOnly)
                {
                    btnUserSave.Enabled = false;
                }
                pnlEdit.Visible = true;
                txtFirstName.Focus();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void uxDelete_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridItem item in CustomersGrid.MasterTableView.Items)
                {
                    if (item is GridDataItem)
                    {
                        GridDataItem current = item as GridDataItem;
                        CheckBox box = (CheckBox)current["SelectColumn"].Controls[0];
                        if (box.Checked)
                        {
                            DeleteCustomer((Guid)(current.GetDataKeyValue("CustomerID")), current["LastName"].Text);
                        }
                    }
                }
                CustomersGrid.MasterTableView.Rebind();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnUserSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveCustomer())
                {
                    pnlHistory.Visible = false;
                    pnlEdit.Visible = false;
                    CustomersGrid.Rebind();
                    pnlCustomers.Visible = true;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnUserCancel_Click(object sender, EventArgs e)
        {
            pnlCustomers.Visible = true;
            pnlHistory.Visible = false;
            pnlEdit.Visible = false;
            CustomersGrid.MasterTableView.ClearSelectedItems();
        }

        protected void uxReturnToCustomerManagement_Click(object sender, EventArgs e)
        {
            pnlCustomers.Visible = true;
            pnlHistory.Visible = false;
            CustomersGrid.MasterTableView.ClearSelectedItems();
        }

        protected string FormatPhone(string phoneNumber)
        {
            return phoneNumber;
        }

        //Find all matches in the grid for Last Name, First Name, City, Address 1 and 2
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                Logger.Publish(Log.LogLevel.Informational, "in btnSearch_Click" + System.DateTime.Now);
                System.Text.StringBuilder filterExpression = new System.Text.StringBuilder();
                if (uxSearchText.Text.Length > 0)
                {
                    String validatedFilterExpression = System.Web.HttpUtility.HtmlEncode(uxSearchText.Text);

                    filterExpression.Append("(([LastName] LIKE '%" + validatedFilterExpression + "%')");
                    filterExpression.Append("OR ([FirstName] LIKE '%" + validatedFilterExpression + "%')");
                    filterExpression.Append("OR ([City] LIKE '%" + validatedFilterExpression + "%')");
                    filterExpression.Append("OR ([Address1] LIKE '%" + validatedFilterExpression + "%')");
                    filterExpression.Append("OR ([Phone] LIKE '%" + validatedFilterExpression + "%')");
                    filterExpression.Append("OR ([Address2] LIKE '%" + validatedFilterExpression + "%'))");
                }

                CustomersGrid.MasterTableView.FilterExpression = filterExpression.ToString();
                CustomersGrid.MasterTableView.Rebind();
                uxSearchText.Focus();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public override void LocationChanged()
        {
            CustomersGrid.MasterTableView.Rebind();
        }

      

        protected void CustomersGrid_OnItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;

                string phoneNumberText = item.Cells[10].Text;
                double phoneNumber;
                
                if(Double.TryParse(phoneNumberText, out phoneNumber))
                {
                    //first we must remove all non numeric characters
                    phoneNumberText = phoneNumberText.Replace("(", "").Replace(")", "").Replace("-", "");
                    string results = string.Empty;
                    string formatPattern = @"(\d{3})(\d{3})(\d{4})";
                    results = Regex.Replace(phoneNumberText, formatPattern, "($1) $2-$3");
                    item.Cells[10].Text = results;
                }
            }
        }

        protected void EditCustomer(object sender, EventArgs e)
        {
            LinkButton btnEdit = sender as LinkButton;
            GridDataItem item = btnEdit.NamingContainer as GridDataItem;
            
            pnlCustomers.Visible = false;
            pnlHistory.Visible = false;
            CustomerId = new Guid(item.GetDataKeyValue("CustomerID").ToString());
            LoadCustomer();
            if (PageRights() == Common.Enumerations.PermissionRights.ReadOnly)
            {
                btnUserSave.Enabled = false;
            }
            pnlEdit.Visible = true;
            txtFirstName.Focus();
        }

        protected void CustomersGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                CustomersGrid.DataSource = GetCustomers(CurrentCompany, CurrentLocation);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void OrdersGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                Guid customerId = (Guid)CustomersGrid.MasterTableView.GetSelectedItems()[0].GetDataKeyValue("CustomerID");
                OrdersGrid.DataSource = GetOrdersByCustomer(CurrentCompany, CurrentLocation, customerId);
            }
            catch (Exception ex)
            { 
                Logger.Publish(ex);
            }
            
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.CustomerManagement_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            if (rights == Common.Enumerations.PermissionRights.ReadOnly)
            {
                uxDelete.Enabled = false;
                uxEdit.Enabled = false;
            }
        }

        private Customer GetCustomer(Guid customerId)
        { 
            CustomerProfiles cp = new CustomerProfiles();
            return cp.GetCustomer(customerId);
        }

        private void LoadCustomer()
        {
            try
            {
                Customer profile = GetCustomer(CustomerId);

                txtAddressLine1.Text = profile.Address1;
                txtAddressLine2.Text = profile.Address2;
                txtLastName.Text = profile.LastName;
                txtFirstName.Text = profile.FirstName;
                txtCity.Text = profile.City;
                if (profile.State != null)
                {
                    ddlStateProvince.SelectedValue = profile.State;
                }
                txtPostalCode.Text = profile.PostalCode;

                SetPhoneValue(profile.Phone);

				txtNotes.Text = profile.Notes.Replace("~", "\n");

                lblTitle.Text = GetTitleDescription(profile);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                npCustomerManagement.AddNotificationError("Error loading customer.");
            }
        }

        private void SetPhoneValue(string phone)
        {
            try
            {
                txtPhoneAreaCode.Text = phone.Substring(0, 3);
            }
            catch
            {
                txtPhoneAreaCode.Text = string.Empty;
            }
            try
            {
                txtPhonePrefix.Text = phone.Substring(3, 3);
            }
            catch
            {
                txtPhonePrefix.Text = string.Empty;
            }
            try
            {
                txtPhoneNumber.Text = phone.Substring(6, 4);
            }
            catch
            {
                txtPhoneNumber.Text = string.Empty;
            }
        }

        private string GetTitleDescription(Customer profile)
        {
            StringBuilder nameDescription = new StringBuilder();
            nameDescription.Append("Editing Customer - ");
            if (profile.LastName.Length > 0)
            {
                nameDescription.Append(profile.LastName);
                if (profile.FirstName.Length > 0)
                {
                    nameDescription.Append(", ");
                    nameDescription.Append(profile.FirstName);
                }
            }
            else if (profile.FirstName.Length > 0)
            {
                nameDescription.Append(profile.FirstName);
            }
            else
            {
                nameDescription.Append("no name entered");
            }

            return nameDescription.ToString();
        }

        private bool SaveCustomer()
        {
            try
            {
                Customer profile = GetCustomer(CustomerId);
                string lastNameValue = txtLastName.Text.Trim();
                string firstNameValue = txtFirstName.Text.Trim();
                string address1Value = txtAddressLine1.Text.Trim();
                string address2Value = txtAddressLine2.Text.Trim();
                string cityValue = txtCity.Text.Trim();
                string postalCodeValue = txtPostalCode.Text.Trim();
                string phoneValue = txtPhoneAreaCode.Text.Trim() + txtPhonePrefix.Text.Trim() + txtPhoneNumber.Text.Trim();

                if (lastNameValue.Length > 0)
                {
                    profile.LastName = lastNameValue;
                }
                else
                {
                    profile.LastName = null;
                }
                if (firstNameValue.Length > 0)
                {
                    profile.FirstName = txtFirstName.Text;
                }
                else
                {
                    profile.FirstName = null;
                }
                
                if (firstNameValue.Length > 0)
                {
                    profile.FirstName = txtFirstName.Text;
                }
                else
                {
                    profile.FirstName = null;
                }
                if (address1Value.Length > 0)
                {
                    profile.Address1 = address1Value;
                }
                else
                {
                    profile.Address1 = null;
                }

                if (address2Value.Length > 0)
                {
                    profile.Address2 = address2Value;
                }
                else
                {
                    profile.Address2 = null;
                }

                if (cityValue.Length > 0)
                {
                    profile.City = cityValue;
                }
                else
                {
                    profile.City = null;
                }

                if (ddlStateProvince.SelectedValue.Length > 0)
                {
                    profile.State = ddlStateProvince.SelectedValue;
                }
                else
                {
                    profile.State = null;
                }

                if (phoneValue.Length > 0)
                {
                    profile.Phone = phoneValue;
                }
                else
                {
                    profile.Phone = null;
                }

                if (postalCodeValue.Length > 0)
                {
                    profile.PostalCode = postalCodeValue;
                }
                else
                {
                    profile.PostalCode = null;
                }


				profile.Notes = txtNotes.Text.Replace("\n", "~");


                CustomerProfiles cp = new CustomerProfiles();
                cp.SaveCustomer(profile);

                return true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                npCustomerManagement.AddNotificationError("Error saving customer.");
                return false;
            }

        }

        private void DeleteCustomer(Guid customerId, string lastName)
        {
            try
            {
                CustomerProfiles cp = new CustomerProfiles();
                string locationIdentifier = null;
                if (CurrentLocation != null)
                {
                    locationIdentifier = CurrentLocation.LocationIdentifier;
                }

                if (!cp.DeleteOrders(customerId, CurrentCompany.CompanyIdentifier, locationIdentifier))
                {
                    npCustomerManagement.AddNotificationError("Error deleting - " + lastName);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                npCustomerManagement.AddNotificationError("Error deleting customer.");
            }
        }

        public override void CompanyChanged()
        {
            InitControls(); 
        }

        private void InitControls()
        {
            uxSearchText.Text = string.Empty;
            CustomersGrid.MasterTableView.FilterExpression = string.Empty;
            CustomersGrid.Rebind();
        }


        private DataTable GetCustomers(Company company, Locations location)
        {
            NEXTEP.Gateway.Common.OldCustomerProfiles.CustomerProfiles cp = new NEXTEP.Gateway.Common.OldCustomerProfiles.CustomerProfiles();

            string locationIdentifier = null;
            if (location != null)
            {
                locationIdentifier = location.LocationIdentifier;
            }

            return cp.GetCustomersByLocation(company.CompanyIdentifier, locationIdentifier);
        }

        private DataTable GetOrdersByCustomer(Company company, Locations location, Guid customerId)
        {
            string locationIdentifier = null;
            if (location != null)
            {
                locationIdentifier = location.LocationIdentifier;
            }
            return NEXTEP.Gateway.Common.API.OrderManagement.GetOrdersByCustomer(company.CompanyIdentifier, company.CompanyId, locationIdentifier, customerId);
        }

        private Guid CustomerId
        {
            get
            {
                if (Session["CustomerManagementCustomerId"] != null)
                {
                    return (Guid)Session["CustomerManagementCustomerId"];
                }
                else
                {
                    return Guid.Empty;
                }
            }

            set 
            {
                Session["CustomerManagementCustomerId"] = value;
            }
        }


    }
}