using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Xml;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public partial class Accounts : BasePage
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Common.API.Users.SetLastModule(User.Identity.Name, "AccountManagement");

                SelectedAccountId = 0;

                ddlLoc.Items.Clear();
                Common.API.UserLocations.BindLocationDropdown(ddlLoc, CompanyId);
                ddlLoc.Items.Insert(0, new ListItem(string.Empty, string.Empty));
                ddlLoc.SelectedValue = string.Empty;
                //default to the current locations's accounts
                ListItem locItem = ddlLoc.Items.FindByValue(CurrentLocation.LocationId);
                if (locItem != null)
                {
                    ddlLoc.SelectedValue = locItem.Value;
                }
        
                txtEnd.SelectedDate = DateTime.Now.Date;
                txtStart.SelectedDate = DateTime.Now.Date.AddDays(-7);

            }
            if (!IsPostBack)
            {
                //< asp:Label ID = "lblWarning" runat = "server" Text = "Software maintenance will soon expire or has expired for the location(s) below. Please contact NEXTEP for more information" CssClass = "toolbarText" ></ asp:Label >

                //                                   < asp:Label ID = "lblGood" runat = "server" Text = "Software maintenance is up to date for all listed locations." CssClass = "toolbarText" ></ asp:Label >
                Label4.Text = $"{RevenueCenterLabeltext}:";
                
            }
        }

        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

        public override bool AllowLocationChange
        {
            get
            {
                return false;
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Accounts_Access; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //remove add and import as needed
            btnAdd.Visible = (rights == Common.Enumerations.PermissionRights.Full);
            btnSave.Visible = (rights == Common.Enumerations.PermissionRights.Full);
            mlpLocs.ReadOnly = (rights == Common.Enumerations.PermissionRights.ReadOnly);

            //double check import rights
            btnImport.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_Import) == Common.Enumerations.PermissionRights.Full);

            //can link to customer profile?
            btnOOPRofile.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_CustomerProfileLinking) == Common.Enumerations.PermissionRights.Full);
        }

        protected void grdAccounts_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            bool? onlineProfile = null;
            if (chkHasOnlineProfile.Checked)
            {
                onlineProfile = true;
            }

            NEXTEP.Common.Enumerations.AccountStatusType? statusType = null;
            if (ddlStatusSearch.SelectedValue != "-1")
            {
                statusType = (NEXTEP.Common.Enumerations.AccountStatusType)int.Parse(ddlStatusSearch.SelectedValue);
            }

            grdAccounts.DataSource = Common.API.Account.Search(this.CompanyId, txtNameSearch.Text, 
                                                                atpSearch.AccountTypeId, statusType,
                                                                ddlLoc.SelectedValue, onlineProfile);
        }

        protected void grdAccounts_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (PageRights() != Common.Enumerations.PermissionRights.Full )
                {
                    return;
                }

                SelectedAccountId = 0;
                PopuplateControls();
                ShowEditPanel(tabDetails);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        public int SelectedAccountId
        {
            get
            {
                if (ViewState["SelectedAccountId"] == null)
                {
                    ViewState["SelectedAccountId"] = false;
                }

                return (int)ViewState["SelectedAccountId"];
            }
            set
            {
                ViewState["SelectedAccountId"] = value;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Save(true);
        }

        private Common.API.Account Save(bool navigateAway)
        {
            Common.API.Account account = null;
                        
            try
            {
                if (PageRights() != Common.Enumerations.PermissionRights.Full)
                {
                    return null;
                }

                if (Page.IsValid)
                {
                    if (atpType.AccountTypeId != null)
                    {
                        if (SelectedAccountId > 0)
                        {
                            account = Common.API.Account.Get(SelectedAccountId, null, CompanyId);
                        }
                        else
                        {
                            account = new Common.API.Account();
                        }

                        account.Name = txtName.Text;
                        account.AccountTypeId = atpType.AccountTypeId.Value;
                        account.Email = txtEmail.Text;
                        account.Name = txtName.Text;
                        account.Number = txtNumber.Text;
                        account.Pin = txtPin.Text;
                        account.Status = (NEXTEP.Common.Enumerations.AccountStatusType)int.Parse(ddlStatus.SelectedValue);
                        account.Notes = txtNotes.Text;

                        //get the selected locations
                        List<string> locations = mlpLocs.SelectedLocationIds;
                        DataSet ds = Common.API.UserLocations.GetLocationsForCurrentUserAndCompany();

                        if (SelectedAccountId > 0)
                        {
                            //remove all locations the user has access to the currently selected list
                            foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                string locId = dr["LocationId"].ToString();
                                if (account.LocationIds.Contains(locId))
                                {
                                    account.LocationIds.Remove(locId);
                                }
                            }
                        }

                        //add back in the selected user locations
                        foreach (string locId in locations)
                        {
                            if (!account.LocationIds.Contains(locId))
                            {
                                account.LocationIds.Add(locId);
                            }
                        }

                        if (account.Save(CompanyId, true))
                        {
                            if (navigateAway)
                            {
                                ShowEditPanel(null);
                                grdAccounts.Rebind();
                            }
                        }
                        else
                        {
                            account = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                account = null;
                AddNotificationError("Unable to save account. Ensure that all required fields are entered and that the account number is not already in use.");
                Common.API.Logger.Publish(ex);
            }

            return account;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                ShowEditPanel(null);
                grdAccounts.Rebind();
            }
            catch(Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnDetails_Click(object sender, EventArgs e)
        {
            ShowEditPanel(tabDetails);
        }

        protected void btnOOPRofile_Click(object sender, EventArgs e)
        {
            ShowEditPanel(tabOnline);


        }

        protected void btnOrders_Click(object sender, EventArgs e)
        {
            ShowEditPanel(tabOrders);
            grdOrders.Rebind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            grdAccounts.Rebind();
        }

        protected void EditAccount(object sender, EventArgs e)
        {
            try
            {
                LinkButton link = sender as LinkButton;
                SelectedAccountId = int.Parse(link.CommandArgument);
                PopuplateControls();
                ShowEditPanel(tabDetails);

            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        
        protected void btnImport_Click(object sender, EventArgs e)
        {
            //redirect to import page
            Response.Redirect("AccountsImport.aspx");
        }


        private void ShowEditPanel(Panel panelToShow)
        {
            tabDetails.Visible = false;
            tabOrders.Visible = false;
            tabOnline.Visible = false;

            if (panelToShow == null)
            {
                tabGrid.Visible = true;
                tabDetailsParent.Visible = false;
            }
            else
            {
                tabGrid.Visible = false;
                tabDetailsParent.Visible = true;
                panelToShow.Visible = true;


            }
        }

        private void PopuplateControls()
        {
            txtEmailLabel.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtName.Text = string.Empty;
            txtNotes.Text = string.Empty;
            txtNumber.Text = string.Empty;
            txtPin.Text = string.Empty;
            mlpLocs.IsLoaded = false;

            pnlNoOO.Visible = true;
            pnlYesOO.Visible = false;

            lblNoOOOff.Visible = false;
            lblNoOONew.Visible = true;

            txtEmail.Visible = true;
            txtEmailLabel.Visible = false;

            if (SelectedAccountId > 0)
            {
                Common.API.Account account = Common.API.Account.Get(SelectedAccountId, null, CompanyId);
                txtEmail.Text = account.Email;
                txtEmailLabel.Text = account.Email;
                txtName.Text = account.Name;
                txtNotes.Text = account.Notes;
                txtNumber.Text = account.Number;
                txtPin.Text = account.Pin;

                ddlStatus.SelectedIndex = (int)account.Status;
                mlpLocs.SetSelectedLocations(account.LocationIds);
                atpType.AccountTypeId = account.AccountTypeId;

                if (account.CustomerProfileId != null)
                {
                    //can't change email once linked
                    txtEmail.Visible = false;
                    txtEmailLabel.Visible = true;

                    if (account.CustomerProfileActive)
                    {
                        pnlNoOO.Visible = false;
                        pnlYesOO.Visible = true;
                    }
                    else
                    {
                        lblNoOOOff.Visible = true;
                        lblNoOONew.Visible = false;
                    }
                }
            }
        }


        protected void btnCreateOO_Click(object sender, EventArgs e)
        {
            try
            {
                Common.API.Account account = Save(false);
                if (account != null)
                {
                    if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !string.IsNullOrWhiteSpace(txtPin.Text))
                    {
                        Common.OldCustomerProfiles.SaveResults cusResults = Common.OldCustomerProfiles.SaveResults.Success;
                        Guid customerId;
                        NEXTEP.Gateway.Common.OldCustomerProfiles.CustomerProfiles cp = new Common.OldCustomerProfiles.CustomerProfiles();
                            
                        if (account.CustomerProfileId == null)
                        {
                            Common.API.Logger.Publish(Log.LogLevel.Informational, "Attempting to tie account: " + txtNumber.Text + " to a customer profile");
                            Common.OldCustomerProfiles.Customer customer = new Common.OldCustomerProfiles.Customer();
                            customer.Email = txtEmail.Text;
                            customer.LastName = txtName.Text;
                            customer.OriginatingCompany = CurrentCompany.CompanyIdentifier;
                            customer.OriginatingLocation = CurrentLocation.LocationIdentifier;
                            Common.OldCustomerProfiles.SaveCustomerResults results = cp.SaveCustomer(customer);
                            cusResults = results.Results;
                            customerId = results.CustomerId;
                            Common.API.Logger.Publish(Log.LogLevel.Informational, "Results for creating customer profile for account: " + txtNumber.Text + ": " + results.ToString());
                        }
                        else
                        {
                            customerId = account.CustomerProfileId.Value;
                            Common.API.Logger.Publish(Log.LogLevel.Informational, "Account: " + txtNumber.Text + " is already tied to a customer profile. attempting to reactivate it.");
                        }

                        if (cusResults == Common.OldCustomerProfiles.SaveResults.Success)
                        {
                            Common.OldCustomerProfiles.GenericAccountSyncResults syncResults = cp.GenericAccountSync(account.AccountId, customerId);
                            Common.API.Logger.Publish(Log.LogLevel.Informational, "Results for linking customer profile for account: " + txtNumber.Text + ": " + syncResults.ToString());

                            if (syncResults == Common.OldCustomerProfiles.GenericAccountSyncResults.Success)
                            {
                                Common.API.Account.CustomerProfileSync(CompanyId, account.AccountId, customerId, true);
                                AddNotificationMsg(Resources.NotificationMessages.Accounts_CustomerProfileTitle, Resources.NotificationMessages.Accounts_CustomerProfileAdded);
                                pnlYesOO.Visible = true;
                                pnlNoOO.Visible = false;

                                txtEmailLabel.Visible = true;
                                txtEmail.Visible = false;

                                ShowEditPanel(tabDetails);
                            }
                            else
                            {
                                string errMsg = string.Format(Resources.NotificationMessages.Accounts_CustomerProfileFailure, syncResults.ToString());
                                AddNotificationMsg(Resources.NotificationMessages.Accounts_CustomerProfileTitle, errMsg);
                            }
                        }
                        else
                        {
                            string errMsg = string.Format(Resources.NotificationMessages.Accounts_CustomerProfileFailure, cusResults.ToString());
                            AddNotificationMsg(Resources.NotificationMessages.Accounts_CustomerProfileTitle, errMsg);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void btnRemoveOO_Click(object sender, EventArgs e)
        {
            try
            {
                Common.API.Account account = Save(false);
                if (account != null && account.CustomerProfileId != null)
                {
                    Common.API.Logger.Publish(Log.LogLevel.Informational, "Attempting to remove tie from account: " + txtNumber.Text + " to customer profile: " + account.CustomerProfileId.Value.ToString());
                    NEXTEP.Gateway.Common.OldCustomerProfiles.CustomerProfiles cp = new Common.OldCustomerProfiles.CustomerProfiles();

                    Common.OldCustomerProfiles.GenericAccountSyncResults syncResults = cp.GenericAccountSync(SelectedAccountId, account.CustomerProfileId.Value);
                    Common.API.Logger.Publish(Log.LogLevel.Informational, "Results for linking customer profile for account: " + txtNumber.Text + ": " + syncResults.ToString());

                    if (syncResults == Common.OldCustomerProfiles.GenericAccountSyncResults.Success)
                    {
                        Common.API.Account.CustomerProfileSync(CompanyId, account.AccountId, account.CustomerProfileId.Value, false);
                        AddNotificationMsg(Resources.NotificationMessages.Accounts_CustomerProfileTitle, Resources.NotificationMessages.Accounts_CustomerProfileRemoved);

                        pnlYesOO.Visible = false;
                        pnlNoOO.Visible = true;

                        lblNoOONew.Visible = false;
                        lblNoOOOff.Visible = true;

                        ShowEditPanel(tabDetails);
                    }
                    else
                    {
                        string errMsg = string.Format(Resources.NotificationMessages.Accounts_CustomerProfileFailure, syncResults.ToString());
                        AddNotificationMsg(Resources.NotificationMessages.Accounts_CustomerProfileTitle, errMsg);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void grdOrders_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (tabOrders.Visible && txtStart.SelectedDate != null && txtEnd.SelectedDate != null)
            {
                grdOrders.DataSource = Common.API.Account.SearchOrders(CompanyId, SelectedAccountId, txtStart.SelectedDate.Value, txtEnd.SelectedDate.Value);
            }
        }

        protected void grdOrders_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            try
            {

                switch (e.CommandName)
                {
                    case "SelectOrder":
                        //OrderIndex = e.Item.ItemIndex;
                        LoadDetails(e.CommandArgument.ToString());
                        break;
                    case "Page":
                    case "Sort":
                     //   BindOrders();
                        break;
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void LoadDetails(string orderId)
        {
            try
            {
                Common.API.OrderManagement order = new Common.API.OrderManagement(CompanyId, orderId);
               
                XmlDocument orderXml = new XmlDocument();
                string receiptText = String.Empty;
                if ((order.Receipt.ToString().Contains("<PRINTRECEIPT") == true) || (order.Receipt.ToString().Contains("<PRINTADVANCEDORDER") == true))
                {
                    orderXml.LoadXml(order.Receipt.ToString());

                    receiptText = NEXTEP.Common.Print.ReceiptUtility.GetRawReceiptText(orderXml.DocumentElement.Attributes["kitchentext"].Value, "<BR />", "&nbsp;");
                    receiptText = receiptText.Replace("$amp;", "&amp;"); //hack to fix when viewing some bad data. server code was uploading ampersands that were not escaped properly. need this here until all data is fixed.

                    //btnPrint.OnClientClick = "javascript:window.open('PrintReceipt.aspx?orderid=" + orderId + "','Receipt','menubar=1,toolbar=0,status=0,directories=1');return false";
                }

                divReceiptText.InnerHtml = receiptText;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnSearchOrders_Click(object sender, EventArgs e)
        {
            grdOrders.Rebind();
        }
    }
}