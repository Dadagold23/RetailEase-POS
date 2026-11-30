using Microsoft.Reporting.WebForms;
using NEXTEP.Common.MFA;
using NEXTEP.Common.MFA.Models;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public partial class GuestAccounts : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (NEXTEP.Gateway.Common.API.Modules.GetDataBaseType(CurrentCompany.CompanyId) != Common.API.Modules.DataBaseType.Kiosk)
                {
                    pnlChargeSearch.Visible = false;
                    pnlAssociatedId.Visible = false;
                }

                btnLocations.Text = RevenueCenterLabeltextPlural.ToUpper();
                lblOrderLocation.Text = RevenueCenterLabeltext + ":";
                grdOrders.MasterTableView.Columns[2].HeaderText = RevenueCenterLabeltext;
                lblAssociatedLocations.Text = $"Associated { RevenueCenterLabeltextPlural }:";
                Common.API.Users.SetLastModule(User.Identity.Name, "AccountManagement");
                lblLocationSearch.Text = RevenueCenterLabeltext + ":";

                SelectedGuestAccountId = 0;

                ddlLoc.Items.Clear();
                Common.API.UserLocations.BindLocationDropdown(ddlLoc, CompanyId);
                ddlLoc.Items.Insert(0, new ListItem(string.Empty, string.Empty));
                ddlLoc.SelectedIndex = 0;

                txtEnd.SelectedDate = DateTime.Now.Date;
                txtStart.SelectedDate = DateTime.Now.Date.AddDays(-7);
            }
            ObfuscateButton.Visible = CurrentUser.IsSuperUser;
            ddlAccountType_SelectedIndexChanged(null, null);
        }

        public override void CompanyChanged()
        {
            base.CompanyChanged();
            ShowEditPanel(null);
        }

        #region properties

        public override bool ShowLocationChange
        {
            get
            {
                return false;
            }
        }

        public bool CreateLogin
        {
            get
            {
                if (ViewState["CreateLogin"] == null)
                {
                    ViewState["CreateLogin"] = false;
                }

                return (bool)ViewState["CreateLogin"];
            }
            set
            {
                ViewState["CreateLogin"] = value;
            }
        }


        public int SelectedGuestAccountId
        {
            get
            {
                if (ViewState["SelectedGuestAccountId"] == null)
                {
                    ViewState["SelectedGuestAccountId"] = 0;
                }

                return (int)ViewState["SelectedGuestAccountId"];
            }
            set
            {
                ViewState["SelectedGuestAccountId"] = value;
                PhoneNumbersOnAccount = new List<Common.API.GuestAccounts.GuestAccountPhone>();
                PhoneNumbersToAdd = new List<Common.API.GuestAccounts.GuestAccountPhone>();
                PhoneNumbersToRemove = new List<Common.API.GuestAccounts.GuestAccountPhone>();
                CreateLogin = false;
            }
        }

        public string SelectedGuestEmail
        {
            get
            {
                if (ViewState["SelectedGuestEmail"] == null)
                {
                    ViewState["SelectedGuestEmail"] = "";
                }

                return ViewState["SelectedGuestEmail"].ToString();
            }
            set
            {
                ViewState["SelectedGuestEmail"] = value;
            }
        }


        private List<Common.API.GuestAccounts.GuestAccountPhone> PhoneNumbersOnAccount
        {
            get
            {
                if (ViewState["PhoneNumbersOnAccount"] == null)
                {
                    ViewState["PhoneNumbersOnAccount"] = new List<Common.API.GuestAccounts.GuestAccountPhone>();
                }

                return (List<Common.API.GuestAccounts.GuestAccountPhone>)ViewState["PhoneNumbersOnAccount"];
            }
            set
            {
                ViewState["PhoneNumbersOnAccount"] = value;
            }
        }


        private List<Common.API.GuestAccounts.GuestAccountPhone> PhoneNumbersToAdd
        {
            get
            {
                if (ViewState["PhoneNumbersToAdd"] == null)
                {
                    ViewState["PhoneNumbersToAdd"] = new List<Common.API.GuestAccounts.GuestAccountPhone>();
                }

                return (List<Common.API.GuestAccounts.GuestAccountPhone>)ViewState["PhoneNumbersToAdd"];
            }
            set
            {
                ViewState["PhoneNumbersToAdd"] = value;
            }
        }

        private List<Common.API.GuestAccounts.GuestAccountPhone> PhoneNumbersToRemove
        {
            get
            {
                if (ViewState["PhoneNumbersToRemove"] == null)
                {
                    ViewState["PhoneNumbersToRemove"] = new List<Common.API.GuestAccounts.GuestAccountPhone>();
                }

                return (List<Common.API.GuestAccounts.GuestAccountPhone>)ViewState["PhoneNumbersToRemove"];
            }
            set
            {
                ViewState["PhoneNumbersToRemove"] = value;
            }
        }

        private List<Common.API.GuestAccounts.GuestAccountRewardsRegistration> UnregisteredAccountsToResend
        {
            get
            {
                if (ViewState["UnregisteredAccountsToResend"] == null)
                {
                    ViewState["UnregisteredAccountsToResend"] = new List<Common.API.GuestAccounts.GuestAccountRewardsRegistration>();
                }

                return (List<Common.API.GuestAccounts.GuestAccountRewardsRegistration>)ViewState["UnregisteredAccountsToResend"];
            }
            set
            {
                ViewState["UnregisteredAccountsToResend"] = value;
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Accounts_Access; }
        }

        #endregion

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //remove add and import as needed
            btnAdd.Visible = (rights == Common.Enumerations.PermissionRights.Full);
            btnSave.Visible = (rights == Common.Enumerations.PermissionRights.Full);
            mlpLocs.ReadOnly = (rights == Common.Enumerations.PermissionRights.ReadOnly);

            //double check import rights
            btnHouseAccount.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountMaintenance) != Common.Enumerations.PermissionRights.None);
            btnHistory.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountMaintenance) != Common.Enumerations.PermissionRights.None);
            grdLocal.MasterTableView.CommandItemSettings.ShowAddNewRecordButton = (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountMaintenance) == Common.Enumerations.PermissionRights.Full);

            btnPublishAll.Visible = false;

            //resend rewards activation link panel 
            btnRewardsReg.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_RewardsRegistrationMaintenance) == Common.Enumerations.PermissionRights.Full);
        }

        private void LoadAccountsData()
        {
            try
            {
                NEXTEP.Common.Enumerations.AccountStatusType? statusType = null;
                if (ddlStatusSearch.SelectedValue != "-1")
                {
                    statusType = (NEXTEP.Common.Enumerations.AccountStatusType)int.Parse(ddlStatusSearch.SelectedValue);
                }

                grdAccounts.DataSource = Common.API.GuestAccounts.GuestAccount.Search(CurrentCompany.CompanyIdentifier,
                                                                    atpSearch.LocalTypeId, statusType,
                                                                    ddlLoc.SelectedValue, txtNameSearch.Text,
                                                                    txtEmailSearch.Text, txtAccountNumberSearch.Text,
                                                                    ddlAccountType.SelectedValue,
                                                                    CurrentUser);
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }

        protected void grdAccounts_PageSizeChanged(object sender, GridPageSizeChangedEventArgs e)
        {
            LoadAccountsData();
        }

        protected void grdAccounts_PageIndexChanged(object sender, Telerik.Web.UI.GridPageChangedEventArgs e)
        {
            LoadAccountsData();
        }

        private Common.API.GuestAccounts.GuestAccount Save(bool navigateAway)
        {
            Common.API.GuestAccounts.GuestAccount guestAccount = null;
            bool newId = false;

            try
            {
                if (PageRights() != Common.Enumerations.PermissionRights.Full)
                {
                    return null;
                }

                if (Page.IsValid)
                {
                    if (SelectedGuestAccountId > 0)
                    {
                        guestAccount = Common.API.GuestAccounts.GuestAccount.GetById(CurrentCompany.CompanyIdentifier,
                                                SelectedGuestAccountId.ToString(), 0, false, true, true, null, null);                        
                    }
                    else
                    {
                        guestAccount = new Common.API.GuestAccounts.GuestAccount(CurrentCompany.CompanyIdentifier);
                        guestAccount.Source = Common.API.GuestAccounts.SourceType.Mynextep;
                        newId = true;
                    }

                    guestAccount.CompanyEmployeeId = txtEmployeeId.Text.Trim();
                    guestAccount.FirstName = txtFirstName.Text.Trim();
                    guestAccount.LastName = txtLastName.Text.Trim();

                    //get the selected locations
                    List<string> locations = mlpLocs.SelectedLocationIds;
                    DataSet ds = Common.API.UserLocations.GetLocationsForCurrentUserAndCompany();

                    if (SelectedGuestAccountId > 0)
                    {
                        //remove all locations the user has access to the currently selected list
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            string locId = dr["LocationId"].ToString().ToUpper();
                            if (guestAccount.LocationIds.Contains(locId))
                            {
                                guestAccount.LocationIds.Remove(locId);
                            }
                        }
                    }

                    //add back in the selected user locations
                    foreach (string locId in locations)
                    {
                        if (!guestAccount.LocationIds.Contains(locId.ToUpper()))
                        {
                            guestAccount.LocationIds.Add(locId.ToUpper());
                        }
                    }


                    if (this.CreateLogin || guestAccount.LoginAccount != null)
                    {
                        if (string.IsNullOrWhiteSpace(txtEmail.Text.Trim()))
                        {
                            AddNotificationError("Email is required for registered accounts");
                        }

                        if (string.IsNullOrWhiteSpace(txtUserName.Text.Trim()))
                        {
                            AddNotificationError("User name is required for registered accounts");
                        }

                        if (string.IsNullOrWhiteSpace(txtFirstName.Text.Trim()) || string.IsNullOrWhiteSpace(txtLastName.Text.Trim()))
                        {
                            AddNotificationError("First and Last name are required");
                        }

                        if (!base.MasterPage.NotificationPrompt.HasErrors)
                        {
                            if (guestAccount.LoginAccount == null)
                            {
                                guestAccount.LoginAccount = new Common.API.GuestAccounts.GuestAccountLogin();
                            }

                            guestAccount.LoginAccount.UserName = txtUserName.Text;
                            if (string.IsNullOrWhiteSpace(guestAccount.LoginAccount.Password))
                            {
                                guestAccount.LoginAccount.Password = "password";
                            }
                        }
                    }

                    if (SelectedGuestAccountId <= 0)
                    {
                        //if creating a new guest from mynextep then a name at least is required
                        if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
                        {
                            AddNotificationError("First and Last name are required");
                        }
                    }

                    if (!base.MasterPage.NotificationPrompt.HasErrors)
                    {

                        guestAccount.Email = txtEmail.Text.Trim();
                        guestAccount.Status = (Common.API.GuestAccounts.StatusType)int.Parse(ddlStatus.SelectedValue);
                        guestAccount.Notes = txtNotes.Text.Trim();

                        guestAccount.DateOfBirth = txtDateOfBirth.SelectedDate;
                        guestAccount.Company = txtCompany.Text.Trim();
                        guestAccount.CompanyEmployeeId = txtEmployeeId.Text.Trim();
                        guestAccount.Gender = (Common.API.GuestAccounts.GenderType)int.Parse(ddlGender.SelectedValue);


                        Common.API.GuestAccounts.GuestAccountAddress address = null;
                        if (guestAccount.Addresses == null || guestAccount.Addresses.Count == 0)
                        {
                            address = new Common.API.GuestAccounts.GuestAccountAddress();
                        }
                        else
                        {
                            address = guestAccount.Addresses[0];
                        }

                        address.Address1 = txtAddress.Text.Trim();
                        address.Address2 = txtAddress2.Text.Trim();
                        address.City = txtCity.Text.Trim();
                        address.State = ddlState.SelectedValue;
                        address.PostalCode = txtZip.Text.Trim();
                        guestAccount.ModifyAddress(address);
                        guestAccount.Source = Common.API.GuestAccounts.SourceType.Mynextep;
                        guestAccount.Save(CurrentLocation.LocationId, true);

                        if (guestAccount.Status == Common.API.GuestAccounts.StatusType.Archived)
                        {
                            foreach (GuestAccountLocal localAccount in guestAccount.ChargeableLocalAccounts)
                            {
                                if (localAccount.Status != StatusType.Archived)
                                {
                                    localAccount.Status = StatusType.Archived;
                                    localAccount.Save(CurrentCompany.CompanyIdentifier);
                                }
                            }
                        }

                        if (newId)
                        {
                            SelectedGuestAccountId = guestAccount.GuestAccountId;
                        }

                        if (SelectedGuestAccountId > 0)
                        {
                            //remove phone numbers (only makes sense for edits)
                            foreach (NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountPhone phone in PhoneNumbersToRemove)
                            {
                                guestAccount.RemovePhoneAndCommit(phone);
                                //If the guest removes thier mobile number and they are enrolled in MFA. Unenroll that factor. 
                                if (phone.Type == PhoneType.Mobile && guestAccount?.LoginAccount?.UserName != null)
                                {
                                    try
                                    {
                                        string apigeeToken = LoadApigeeAuthToken();
                                        string oktaUrl = ConfigurationManager.AppSettings["oktaUrlOLO"];
                                        string oktaUserId = Okta.LookupOktaUserByEmail(guestAccount.LoginAccount.UserName, oktaUrl).Item2;
                                        if (!string.IsNullOrEmpty(oktaUserId) && !string.IsNullOrEmpty(oktaUrl))
                                        {
                                            Okta.ApigeeAuthToken = apigeeToken;
                                            List<OktaFactorModel> userFactors = Okta.GetFactorsForUser(oktaUserId, oktaUrl).Item2;

                                            foreach (OktaFactorModel factor in userFactors)
                                            {
                                                if (factor.factorType.ToLower() == "sms")
                                                {
                                                    if (factor.status.ToLower() == "active" || factor.status.ToLower() == "pending_activation")
                                                    {
                                                        Okta.ResetSingleFactor(oktaUserId, factor.id, oktaUrl, HttpMethod.Delete);
                                                        guestAccount.ResetMfa();
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Common.API.Logger.Publish(ex);
                                    }
                                }
                            }

                            //add new phone numbers
                            foreach (NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountPhone phone in PhoneNumbersToAdd)
                            {
                                guestAccount.AddPhoneAndCommit(phone);
                            }

                            if (navigateAway)
                            {
                                ShowEditPanel(null);
                                //LoadAccountsData();
                                //grdAccounts.DataBind();
                                SelectedGuestAccountId = 0;
                            }
                        }
                    } 
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
                guestAccount = null;
            }

            return guestAccount;
        }

        private void ShowEditPanel(Panel panelToShow)
        {
            tabDetails.Visible = false;
            tabOrders.Visible = false;
            tabOnline.Visible = false;
            tabHouseAccounts.Visible = false;
            tabLocations.Visible = false;
            tabHistory.Visible = false;
            tabAllergies.Visible = false;
            tabRewardsRegistration.Visible = false;
            tabRegistration.Visible = false;

            if (panelToShow == null)
            {
                tabGrid.Visible = true;
                tabDetailsParent.Visible = false;
                tabRewardsRegistration.Visible = false;
            }
            else if (panelToShow.ID == "tabRewardsRegistration")
            {
                //ddlRewardsAccounts.OnSelectedIndexChanged = 0;
                txtLookupDate.SelectedDate = DateTime.Now.Date.AddMonths(-3);

                tabGrid.Visible = false;
                tabDetailsParent.Visible = false;
                panelToShow.Visible = true;
            }
            else
            {
                tabGrid.Visible = false;
                tabRewardsRegistration.Visible = false;
                tabDetailsParent.Visible = true;
                panelToShow.Visible = true;

                lblTitle.Text = "Guest Account";
                switch (panelToShow.ID)
                {
                    case "tabDetails":
                        lblTitle.Text = "Guest Account Details";
                        break;
                    case "tabOrders":
                        lblTitle.Text = "Guest Order History";
                        break;
                    case "tabOnline":
                        lblTitle.Text = "Online Registration Details";
                        break;
                    case "tabHouseAccounts":
                        lblTitle.Text = "Add/Edit Chargeable Accounts";
                        break;
                    case "tabLocations":
                        lblTitle.Text = "Associated " + RevenueCenterLabeltextPlural;
                        break;
                    case "tabHistory":
                        lblTitle.Text = "Chargeable Account History";
                        break;
                    case "tabAllergies":
                        lblTitle.Text = "Guest Allergens & Dietary";
                        break;
                    case "tabRegistration":
                        lblTitle.Text = "Account Registration Codes";
                        break;
                }
            }
        }

        private void ClearPhone()
        {
            txtPhone3.Text = string.Empty;
            txtPhoneAreaCode.Text = string.Empty;
            txtPhone4.Text = string.Empty;
            txtPhoneExt.Text = string.Empty;
        }


        /// <summary>
        /// loads up a guest account record into the UI
        /// </summary>
        private void PopuplateControls()
        {
            txtEmailLabel.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtCompany.Text = string.Empty;
            txtEmployeeId.Text = string.Empty;
            txtNotes.Text = string.Empty;
            mlpLocs.IsLoaded = false;

            pnlNoOO.Visible = true;
            pnlYesOO.Visible = false;
            lblNoOONew.Visible = true;
            btnPrintReceipt.Visible = false;

            txtEmail.Visible = true;
            txtEmailLabel.Visible = false;

            lblLastLogin.Text = "Never";
            btnResetPassword.Visible = false;
            btnResetMFAFactors.Visible = false;
            btnUnlockMFAUser.Visible = false;
            txtEmail.Enabled = true;

            txtAddress.Text = string.Empty;
            txtAddress2.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtZip.Text = string.Empty;

            rgPhone.DataSource = null;


            ClearPhone();
            Common.API.GuestAccounts.GuestAccount guestAccount = null;

            if (SelectedGuestAccountId > 0)
            {
                btnOrders.Visible = true;
                guestAccount = Common.API.GuestAccounts.GuestAccount.GetById(CurrentCompany.CompanyIdentifier,
                                                                    SelectedGuestAccountId.ToString(), 0, false, true, true, null, null);
                SelectedGuestEmail = guestAccount.Email ?? string.Empty;
                txtEmail.Text = guestAccount.Email ?? string.Empty;
                txtEmailLabel.Text = guestAccount.Email ?? string.Empty;
                txtFirstName.Text = guestAccount.FirstName ?? string.Empty;
                txtLastName.Text = guestAccount.LastName ?? string.Empty;
                txtCompany.Text = guestAccount.Company ?? string.Empty;
                txtEmployeeId.Text = guestAccount.CompanyEmployeeId ?? string.Empty;
                txtNotes.Text = guestAccount.Notes ?? string.Empty;

                txtDateOfBirth.SelectedDate = guestAccount.DateOfBirth;
                ddlGender.SelectedValue = ((int)guestAccount.Gender).ToString();

                //load up the location dropdowns
                mlpLocs.SetSelectedLocations(guestAccount.LocationIds);
                ddlOrderLocation.Items.Clear();
                foreach (string locationId in mlpLocs.SelectedLocationIds)
                {
                    Common.API.Locations loc = Common.API.Locations.GetLocation(locationId);
                    if (loc != null)
                    {
                        ddlOrderLocation.Items.Add(new ListItem(loc.Name, loc.LocationId));
                    }
                }
                ddlOrderLocation.Items.Insert(0, "Any");

                if (guestAccount.LoginAccount != null)
                {
                    if (guestAccount.LoginAccount.LastLoginDate != null)
                    {
                        lblLastLogin.Text = guestAccount.LoginAccount.LastLoginDate.Value.ToLongDateString() + " " + guestAccount.LoginAccount.LastLoginDate.Value.ToLongTimeString();
                    }
                    txtUserName.Text = guestAccount.LoginAccount.UserName;
                    btnResetPassword.Visible = true;
                    btnResetMFAFactors.Visible = true;
                    btnUnlockMFAUser.Visible = true;
                    btnRegistrationCode.Visible = true;


                    pnlYesOO.Visible = true;
                    pnlNoOO.Visible = false;

                    btnLocations.Visible = true;
                }
                else
                {
                    btnLocations.Visible = false;
                }

                ddlStatus.SelectedIndex = (int)guestAccount.Status;

                //for not only supporting 1 address
                if (guestAccount.Addresses.Count > 0)
                {
                    Common.API.GuestAccounts.GuestAccountAddress address = guestAccount.Addresses[0];
                    Common.API.State.LoadWithStatesAndSelect(CompanyId, ddlState, address.State);

                    txtAddress.Text = address.Address1;
                    txtAddress2.Text = address.Address2;
                    txtCity.Text = address.City;
                    txtZip.Text = address.PostalCode;
                }

                PhoneNumbersOnAccount = guestAccount.PhoneNumbers;
            }

            if (ddlState.Items.Count == 0)
            {
                Common.API.State.LoadWithStatesAndSelect(CompanyId, ddlState, CurrentLocation.State);
            }

            rgPhone.Rebind();
            rgCode.Rebind();
            rgIds.Rebind();
            grdLocal.Rebind();

            if (guestAccount != null)
            {
                btnHistory.Visible = guestAccount.ChargeableLocalAccounts.Count > 0 && (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountMaintenance) != Common.Enumerations.PermissionRights.None);
                btnOrders.Visible = true;
            }
            else
            {
                btnHistory.Visible = false;
                btnOrders.Visible = false;
            }

            btnHouseAccount.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountMaintenance) != Common.Enumerations.PermissionRights.None);

            if (NEXTEP.Gateway.Common.API.Modules.GetDataBaseType(CurrentCompany.CompanyId) != Common.API.Modules.DataBaseType.Kiosk)
            {
                btnHistory.Visible = false;
                btnHouseAccount.Visible = false;
                btnLocations.Visible = false;
            }
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAccountsData();
            grdAccounts.DataBind();
        }

        protected void lnkEdit_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton link = sender as LinkButton;
                SelectedGuestAccountId = int.Parse(link.CommandArgument);
                PopuplateControls();
                ShowEditPanel(tabDetails);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (PageRights() != Common.Enumerations.PermissionRights.Full)
                {
                    return;
                }

                SelectedGuestAccountId = 0;
                PopuplateControls();
                ShowEditPanel(tabDetails);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Save(true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                ShowEditPanel(null);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        #region Orders history tab maintenance
        protected void grdOrders_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            try
            {
                if (tabOrders.Visible && txtStart.SelectedDate != null && txtEnd.SelectedDate != null)
                {
                    Guid? locationid = null;
                    int? guestAccountLocalId = null;

                    if (ddlOrderSource.SelectedIndex > 0)
                    {
                        guestAccountLocalId = int.Parse(ddlOrderSource.SelectedValue);
                    }

                    if (ddlOrderLocation.SelectedIndex > 0)
                    {
                        locationid = new Guid(ddlOrderLocation.SelectedValue);
                    }

                    grdOrders.DataSource = Common.API.GuestAccounts.GuestAccount.SearchOrders(CurrentCompany.CompanyIdentifier,
                                                    SelectedGuestAccountId, txtStart.SelectedDate.Value, txtEnd.SelectedDate.Value, locationid, guestAccountLocalId);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void grdOrders_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            try
            {
                btnPrintReceipt.Visible = false;

                switch (e.CommandName)
                {
                    case "SelectOrder":
                        {
                            string orderId = e.CommandArgument.ToString();
                            LoadOrderDetails(orderId);
                            btnPrintReceipt.Visible = true;
                            btnPrintReceipt.OnClientClick = "javascript:window.open('" + Page.ResolveClientUrl("~/Web/OrderManagement/PrintReceipt.aspx") + "?receipttype=customer&orderid=" + orderId + "','Receipt','menubar=1,toolbar=0,status=0,directories=1');return false";
                            break;
                        }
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

        private void LoadOrderDetails(string orderId)
        {
            try
            {
                Common.API.OrderManagement order = new Common.API.OrderManagement(CompanyId, orderId);

                XmlDocument orderXml = new XmlDocument();
                string receiptText = String.Empty;
                if ((order.Receipt.ToString().Contains("<PRINTRECEIPT") == true) || (order.Receipt.ToString().Contains("<PRINTADVANCEDORDER") == true))
                {
                    orderXml.LoadXml(order.Receipt.ToString());

                    receiptText = NEXTEP.Common.Print.ReceiptUtility.GetRawReceiptText(orderXml.DocumentElement.Attributes["receipttext"].Value, "<BR />", "&nbsp;");
                    receiptText = receiptText.Replace("$amp;", "&amp;"); //hack to fix when viewing some bad data. server code was uploading ampersands that were not escaped properly. need this here until all data is fixed.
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

        #endregion

        #region changing tabs

        protected void btnDetails_Click(object sender, EventArgs e)
        {
            ShowEditPanel(tabDetails);
        }

        protected void btnOOPRofile_Click(object sender, EventArgs e)
        {
            ShowEditPanel(tabOnline);
        }

        protected void btnHouseAccount_Click(object sender, EventArgs e)
        {
            bool navigate = true;
            //if not yet in edit mode, try to save the guest
            if (SelectedGuestAccountId <= 0)
            {
                Common.API.GuestAccounts.GuestAccount guestAccount = Save(false);
                navigate = (guestAccount != null && guestAccount.GuestAccountId > 0);
            }

            if (navigate)
            {
                ShowEditPanel(tabHouseAccounts);
            }
        }

        protected void btnOrders_Click(object sender, EventArgs e)
        {
            ShowEditPanel(tabOrders);
            grdOrders.Rebind();
        }

        protected void btnHistory_Click(object sender, EventArgs e)
        {
            ShowEditPanel(tabHistory);
            grdHistory.Rebind();
        }

        protected void btnLocations_Click(object sender, EventArgs e)
        {
            ShowEditPanel(tabLocations);
        }
        protected void btnRegistrationCode_Click(object sender, EventArgs e)
        {
            ShowEditPanel(tabRegistration);
        }
        protected void btnAllergies_Click(object sender, EventArgs e)
        {
            ShowEditPanel(tabAllergies);
            grdAllergies.Rebind();
            grdDietary.Rebind();
        }

        #endregion

        #region GuestAccountLogin maintenance
        protected void btnCreateOO_Click(object sender, EventArgs e)
        {
            try
            {
                //showing the login control. 
                CreateLogin = true;
                pnlYesOO.Visible = true;
                pnlNoOO.Visible = false;
                btnRegistrationCode.Visible = true;
                txtUserName.Text = txtEmail.Text;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }


        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            try
            {
                Common.API.GuestAccounts.GuestAccount ga = Common.API.GuestAccounts.GuestAccount.GetById(CurrentCompany.CompanyIdentifier, SelectedGuestAccountId.ToString(), 0, false, false, false, null, null);
                if (ga != null && ga.LoginAccount != null)
                {
                    string newPassword = Common.API.GuestAccounts.GuestAccount.ResetPassword(CurrentCompany.CompanyIdentifier, SelectedGuestAccountId);

                    if (!string.IsNullOrEmpty(newPassword))
                    {
                        //send reset password email...
                        //get the email doc to send...
                        string emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Common.Utilities.EmailTemplate.ResetGuestAccountPassword);

                        emailBody = emailBody.Replace("[USERNAME]", ga.LoginAccount.UserName);
                        emailBody = emailBody.Replace("[FIRSTNAME]", ga.FirstName);
                        emailBody = emailBody.Replace("[LASTNAME]", ga.LastName ?? string.Empty);
                        emailBody = emailBody.Replace("[PASSWORD]", newPassword);

                        string subject = CurrentCompany.GetCompanySetting("GuestAccountPasswordResetSubject", Resources.NotificationMessages.GuestAccount_ResetPasswordSubject);

                        Common.API.Logger.Publish(Log.LogLevel.Informational, string.Format("Guest Account password reset for guest {0}, email {1}", ga.GuestAccountId, ga.Email));
                        Common.Utilities.Email.SendEmail(NEXTEP.Gateway.Common.Utilities.Email.DefaultFromEmail,
                                                        ga.Email, subject, emailBody);

                        ga.ResetMfa();

                        AddNotificationMsg(string.Empty, "Password reset complete. The new password email has been sent to " + ga.Email);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }


        protected void btnMfaResetAllFactors_Click(object sender, EventArgs e)
        {
            try
            {

                Common.API.GuestAccounts.GuestAccount ga = Common.API.GuestAccounts.GuestAccount.GetById(CurrentCompany.CompanyIdentifier, SelectedGuestAccountId.ToString(), 0, false, false, false, null, null);
                if (ga.LoginAccount != null)
                {
                    string apigeeToken = LoadApigeeAuthToken();
                    string oktaUrl = ConfigurationManager.AppSettings["oktaUrlOLO"];
                    Okta.ApigeeAuthToken = apigeeToken;
                    Tuple<HttpStatusCode, string, string> oktaReturn = Okta.LookupOktaUserByEmailWithOktaStatus(ga.LoginAccount.UserName, oktaUrl);
                    if (oktaReturn.Item1 == HttpStatusCode.OK)
                    {
                        Okta.ResetAllFactorsForUser(oktaReturn.Item2, oktaUrl, HttpMethod.Post);
                        ga.ResetMfa();
                        AddNotificationMsg(string.Empty, "MFA Factor reset complete.");
                    }
                    else
                    {
                        AddNotificationError("Error Processing Reset Request. Please Contact Support.");
                    }
                }

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void btnMfaUnlockAccount_Click(object sender, EventArgs e)
        {
            try
            {

                Common.API.GuestAccounts.GuestAccount ga = Common.API.GuestAccounts.GuestAccount.GetById(CurrentCompany.CompanyIdentifier, SelectedGuestAccountId.ToString(), 0, false, false, false, null, null);
                if (ga.LoginAccount != null)
                {
                    string apigeeToken = LoadApigeeAuthToken();
                    string oktaUrl = ConfigurationManager.AppSettings["oktaUrlOLO"];
                    Okta.ApigeeAuthToken = apigeeToken;
                    Tuple<HttpStatusCode, string, string> oktaReturn = Okta.LookupOktaUserByEmailWithOktaStatus(ga.LoginAccount.UserName, oktaUrl);
                    if (oktaReturn.Item1 == HttpStatusCode.OK)
                    {
                        Okta.UnlockUserAccount(oktaReturn.Item2, oktaUrl);
                        ga.ResetMfa();
                        AddNotificationMsg(string.Empty, "MFA Unlock complete.");
                    }
                    else
                    {
                        AddNotificationError("Error Processing Unlock Request. Please Contact Support.");
                    }
                }

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        #endregion

        #region Phone number maintenance
        protected void rgPhone_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            List<Common.API.GuestAccounts.GuestAccountPhone> allPhones = new List<Common.API.GuestAccounts.GuestAccountPhone>(PhoneNumbersOnAccount);
            foreach (Common.API.GuestAccounts.GuestAccountPhone phone in PhoneNumbersToAdd)
            {
                allPhones.Add(phone);
            }

            foreach (Common.API.GuestAccounts.GuestAccountPhone phone in PhoneNumbersToRemove)
            {
                if (allPhones.Contains(phone))
                {
                    allPhones.Remove(phone);
                }
            }

            rgPhone.DataSource = allPhones;
        }

        protected void imgRemovePhone_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton deleteBut = (ImageButton)sender;
            string deletePhone = deleteBut.CommandArgument;

            bool skip = false;

            foreach (Common.API.GuestAccounts.GuestAccountPhone phone in PhoneNumbersToRemove)
            {
                if (phone.PhoneNumber == deletePhone)
                {
                    //phone already ready exists
                    skip = true;
                }
            }


            for (int i = PhoneNumbersToAdd.Count - 1; i >= 0; i--)
            {
                if (PhoneNumbersToAdd[i].PhoneNumber == deletePhone)
                {
                    PhoneNumbersToAdd.RemoveAt(i);
                    skip = true;
                }
            }


            if (!skip)
            {
                foreach (Common.API.GuestAccounts.GuestAccountPhone phone in PhoneNumbersOnAccount)
                {
                    if (phone.PhoneNumber == deletePhone)
                    {
                        PhoneNumbersToRemove.Add(phone);
                    }
                }
            }

            rgPhone.Rebind();
        }

        protected void btnAddPhone_Click(object sender, EventArgs e)
        {
            long temp;
            string phoneString = string.Empty;
            bool isValid = false;

            if (long.TryParse(txtPhoneAreaCode.Text, out temp))
            {
                phoneString = txtPhoneAreaCode.Text.Trim();
                if (long.TryParse(txtPhone3.Text, out temp))
                {
                    phoneString += txtPhone3.Text.Trim();
                    if (long.TryParse(txtPhone4.Text, out temp))
                    {
                        phoneString += txtPhone4.Text.Trim();
                        isValid = true;
                    }
                }
            }

            if (isValid)
            {
                foreach (Common.API.GuestAccounts.GuestAccountPhone phone in PhoneNumbersOnAccount)
                {
                    if (phone.PhoneNumber == phoneString)
                    {
                        //phone already ready exists
                        isValid = false;
                    }
                }

                foreach (Common.API.GuestAccounts.GuestAccountPhone phone in PhoneNumbersToAdd)
                {
                    if (phone.PhoneNumber == phoneString)
                    {
                        //phone already ready exists
                        isValid = false;
                    }
                }

                if (isValid)
                {
                    Common.API.GuestAccounts.PhoneType phoneType = (Common.API.GuestAccounts.PhoneType)int.Parse(ddlPhoneType.SelectedValue);
                    PhoneNumbersToAdd.Add(new Common.API.GuestAccounts.GuestAccountPhone(phoneString, phoneType, txtPhoneExt.Text.Trim()));
                    rgPhone.DataSource = null;
                    rgPhone.Rebind();
                    ClearPhone();
                }
                else
                {
                    AddNotificationError("Phone number is already setup for this guest");
                }
            }
            else
            {
                AddNotificationError("Phone number is not valid. Enter a valid phone number");
            }
        }

        #endregion

        #region Chargeable Account Grid Events

        protected void grdLocal_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem editItem = (GridEditableItem)e.Item;
                UserControl cntrl = (UserControl)editItem.FindControl(GridEditFormItem.EditFormUserControlID);
                ChargeableAccountEditForm userControl = (ChargeableAccountEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);
                userControl.SetLocalType();
            }
        }

        protected void grdLocal_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            try
            {
                DataTable dt = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocal.SearchForChargeableLocalAccountsForGuest(CurrentCompany.CompanyIdentifier, SelectedGuestAccountId, chkLocalIncludeArchived.Checked);
                grdLocal.DataSource = dt;

                //anytime the local table is refreshed the dropdowns should be too
                ddlHisAccountType.Items.Clear();
                ddlHisAccountType.DataTextField = "MaskedNumber";
                ddlHisAccountType.DataValueField = "GuestAccountLocalId";
                ddlHisAccountType.DataSource = dt;
                ddlHisAccountType.DataBind();
                if (ddlHisAccountType.Items.Count > 1)
                {
                    ddlHisAccountType.SelectedIndex = 0;
                }

                ddlOrderSource.Items.Clear();
                ddlOrderSource.DataTextField = "MaskedNumber";
                ddlOrderSource.DataValueField = "GuestAccountLocalId";
                ddlOrderSource.DataSource = dt;
                ddlOrderSource.DataBind();
                ddlOrderSource.Items.Insert(0, new ListItem("Any", "0"));
                ddlOrderSource.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void grdLocal_DeleteCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                int guestAccountLocalId = int.Parse((e.Item as GridDataItem).GetDataKeyValue("GuestAccountLocalId").ToString());
                NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocal.Delete(CurrentCompany.CompanyIdentifier, guestAccountLocalId);
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                HandleException(ex);
            }
        }

        protected void grdLocal_InsertCommand(object sender, GridCommandEventArgs e)
        {
            InsertOrUpdateHouseAccount(e);
        }

        protected void grdLocal_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            InsertOrUpdateHouseAccount(e);
        }

        private void InsertOrUpdateHouseAccount(GridCommandEventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    e.Canceled = true;
                }
                else
                {
                    ChargeableAccountEditForm editForm = (ChargeableAccountEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);
                    ValidateForm(editForm);
                    SaveAccount(editForm);
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                HandleException(ex);
            }
        }

        private void SaveAccount(ChargeableAccountEditForm editForm)
        {
            GuestAccountLocal account = editForm.GetAccount(SelectedGuestAccountId);
            if (!GuestAccountLocalType.IsALinkedSecondaryType(CurrentCompany.CompanyIdentifier, account.LocalTypeId))
            {
                account.Save(CurrentCompany.CompanyIdentifier);
            }
            else
            {
                AddNotificationError("Unable to save account. This is a secondary account type.");
            }
        }

        private void ValidateForm(ChargeableAccountEditForm userControl)
        {
            string error = userControl.GetValidationError();
            if (error.Length > 0)
            {
                base.AddNotificationError(error);
                throw new Exception(error);
            }
        }

        protected void grdLocal_CancelCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        private bool _cancelEdit = false;
        protected void grdLocal_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            switch (Convert.ToString(e.CommandName))
            {

                case "InitInsert":
                    grdLocal.MasterTableView.ClearEditItems();
                    break;

                case "Edit":
                    if (e.Item.Edit)
                    {
                        _cancelEdit = true;
                    }
                    e.Item.OwnerTableView.IsItemInserted = false;
                    break;
            }
        }

        protected void grdLocal_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (_cancelEdit && e.Item.IsInEditMode)
            {
                e.Item.Edit = false;
            }
            /*
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem editItem = (GridEditableItem)e.Item;
                UserControl cntrl = (UserControl)editItem.FindControl(GridEditFormItem.EditFormUserControlID);
                ChargeableAccountEditForm userControl = (ChargeableAccountEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);
            }
            */
        }


        #endregion

        #region Associated ID maintenance

        protected void rgIds_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            try
            {
                if (SelectedGuestAccountId > 0)
                {
                    rgIds.DataSource = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountAlternateIdentifier.SearchForGuest(CurrentCompany.CompanyIdentifier, SelectedGuestAccountId);
                }
                else
                {
                    rgIds.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void rgIds_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            e.Canceled = true;
            try
            {
                Common.API.GuestAccounts.GuestAccountAlternateIdentifier altId = ValidateAssociatedIDValues(e);
                if (altId != null)
                {
                    altId.Save(CurrentCompany.CompanyIdentifier);
                    e.Canceled = false;
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void rgIds_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            e.Canceled = true;
            try
            {
                if (e.CommandArgument?.ToString().Length > 0)
                {
                    int id = int.Parse(e.CommandArgument.ToString());
                    Common.API.GuestAccounts.GuestAccountAlternateIdentifier.Delete(CurrentCompany.CompanyIdentifier, id);
                }
                else
                {
                    e.Item.Edit = false;
                }
                e.Canceled = false;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void rgCode_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            e.Canceled = true;
            try
            {

                string regCode = e.CommandArgument?.ToString();
                if (!string.IsNullOrWhiteSpace(regCode))
                {
                    NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountRegistration.Delete(CurrentCompany.CompanyIdentifier, SelectedGuestAccountId, e.CommandArgument.ToString());
                }
                else if (string.IsNullOrWhiteSpace(regCode))
                {
                    GuestAccountRegistrationPrompt prompt = (GuestAccountRegistrationPrompt)e.Item.FindControl("ddlRgCode");
                    NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountRegistration.Delete(CurrentCompany.CompanyIdentifier, SelectedGuestAccountId, prompt.LocalTypeId.ToString());
                }
                else
                {
                    e.Item.Edit = false;
                }

                e.Canceled = false;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void rgCode_InsertCommand(object sender, GridCommandEventArgs e)
        {
            e.Canceled = false;
        }
        protected void rgCode_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            try
            {
                if (SelectedGuestAccountId > 0)
                {
                    rgCode.DataSource = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountRegistration.GetRegistrationCode(CurrentCompany.CompanyIdentifier, SelectedGuestAccountId);

                }
                else
                {
                    rgCode.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }
        protected void rgIds_InsertCommand(object sender, GridCommandEventArgs e)
        {
            e.Canceled = true;
            try
            {
                Common.API.GuestAccounts.GuestAccountAlternateIdentifier altId = ValidateAssociatedIDValues(e);
                if (altId != null)
                {
                    altId.Save(CurrentCompany.CompanyIdentifier);
                    e.Canceled = false;
                }

            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private Common.API.GuestAccounts.GuestAccountAlternateIdentifier ValidateAssociatedIDValues(GridCommandEventArgs e)
        {
            Common.API.GuestAccounts.GuestAccountAlternateIdentifier result = null;

            GuestAccountAssociatedTypePrompt prompt = (GuestAccountAssociatedTypePrompt)e.Item.FindControl("ddlType");
            TextBox txtID = (TextBox)e.Item.FindControl("txtID");

            bool isValid = true;
            if (prompt.LocalTypeId == null)
            {
                BailGridEdit(e, "ID Type is required");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                BailGridEdit(e, "ID is required");
                isValid = false;
            }

            if (isValid)
            {
                Common.API.GuestAccounts.GuestAccountAlternateIdentiferType altType = new Common.API.GuestAccounts.GuestAccountAlternateIdentiferType();
                altType.GuestAccountAlternateIdentifierTypeId = prompt.LocalTypeId.Value;
                result = new Common.API.GuestAccounts.GuestAccountAlternateIdentifier(SelectedGuestAccountId);
                result.AlternateIdentifierType = altType;
                result.Identifier = txtID.Text;
            }

            return result;
        }

        #endregion

        private void BailGridEdit(GridCommandEventArgs e, string message)
        {
            AddNotificationError(message);
            e.Canceled = true;

        }

        protected void chkLocalIncludeArchived_CheckedChanged(object sender, EventArgs e)
        {
            chkHistoryIncludeArchivesCheck.Checked = chkLocalIncludeArchived.Checked;
            grdLocal.Rebind();
        }

        protected void chkHistoryIncludeArchivesCheck_CheckedChanged(object sender, EventArgs e)
        {
            chkLocalIncludeArchived.Checked = chkHistoryIncludeArchivesCheck.Checked;
            grdLocal.Rebind();
        }

        protected void grdHistory_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (ddlHisAccountType.Items.Count > 0)
            {
                grdHistory.DataSource = Common.API.GuestAccounts.GuestAccountLocalActivity.SearchActivity(CurrentCompany.CompanyIdentifier, txtStartDateHis.SelectedDate, txtEndDateHis.SelectedDate, int.Parse(ddlHisAccountType.SelectedValue));
            }
            else
            {
                grdHistory.DataSource = null;
            }
        }

        protected void btnSearchHis_Click(object sender, EventArgs e)
        {
            grdHistory.Rebind();
        }

        protected void rgIds_ItemCommand(object sender, GridCommandEventArgs e)
        {

        }

        protected void rgIds_ItemCreated(object sender, GridItemEventArgs e)
        {

        }

        protected void btnPublishAll_Click(object sender, EventArgs e)
        {
            try
            {
                Common.API.Logger.Publish(Log.LogLevel.Informational, "Publishing a new accounts.xml to ALL locations for " + CurrentCompany.CompanyIdentifier);
                List<Common.API.Locations> locs = Common.API.Locations.GetAllLocationsForCompany(CurrentCompany);
                foreach (Common.API.Locations loc in locs)
                {
                    Common.API.GuestAccounts.GuestAccountLocal.PublishAccount(null, loc.LocationId, CurrentCompany.CompanyIdentifier);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnPrintHistory_Click(object sender, EventArgs e)
        {
            if (ddlHisAccountType.Items.Count > 0)
            {
                // some logic to make a report run outside of reporting... show in the report popup view
                Common.API.Reports reportData = new NEXTEP.Gateway.Common.API.Reports(base.CompanyId, "Chargeable Account History");
                ReportSettings settings = new ReportSettings();
                settings.Report = reportData;

                int guestAccountLocalId = int.Parse(ddlHisAccountType.SelectedValue);

                SqlParameter param = new SqlParameter("GuestAccountLocalId", SqlDbType.Int);
                param.Value = guestAccountLocalId;
                settings.AppendDBParam(param);

                param = new SqlParameter("StartDate", SqlDbType.DateTime);
                param.Value = txtStartDateHis.SelectedDate;
                settings.AppendDBParam(param);

                param = new SqlParameter("EndDate", SqlDbType.DateTime);
                param.Value = txtEndDateHis.SelectedDate;
                settings.AppendDBParam(param);

                Common.API.GuestAccounts.GuestAccountLocal localAccount = Common.API.GuestAccounts.GuestAccountLocal.GetById(CurrentCompany.CompanyIdentifier, guestAccountLocalId);

                ReportParameter reportParam = new ReportParameter("AccountTypeName", localAccount.TypeName);
                settings.AppendReportParam(reportParam);

                reportParam = new ReportParameter("Name", (txtFirstName.Text + " " + txtLastName.Text).Trim());
                settings.AppendReportParam(reportParam);

                reportParam = new ReportParameter("Account", localAccount.AccountNumber);
                settings.AppendReportParam(reportParam);

                string dates = string.Empty;
                if (txtStartDateHis.SelectedDate != null)
                {
                    dates = txtStartDateHis.SelectedDate.Value.ToShortDateString();
                }
                if (txtStartDateHis.SelectedDate != null || txtEndDateHis.SelectedDate != null)
                {
                    dates += " - ";
                }
                if (txtEndDateHis.SelectedDate != null)
                {
                    dates += txtEndDateHis.SelectedDate.Value.ToShortDateString();
                }

                reportParam = new ReportParameter("Dates", dates);
                settings.AppendReportParam(reportParam);

                settings.CompanyIdentifier = base.CurrentCompany.CompanyIdentifier;
                settings.ReportName = "ChargeableAccountHistory";
                settings.Format = "Text";
                Session["ReportSettings"] = settings;

                ScriptManager.RegisterClientScriptBlock((Control)sender, this.GetType(), "PrintChargeableAccountHistory", "<script>myWindow=window.open('" + Page.ResolveClientUrl("~/Web/Reporting/ViewReportPopup.aspx") + "','','width=950px,height=700px,top=0,left=0');myWindow.focus();</script>", false);
            }
        }

        protected void grdHistory_PreRender(object sender, EventArgs e)
        {
            int selectedID;
            if (int.TryParse(ddlHisAccountType.SelectedValue, out selectedID))
            {
                NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocal account = GuestAccountLocal.GetById(CurrentCompany.CompanyIdentifier, selectedID);
                if (account != null)
                {
                    GuestAccountLocalType galt = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, account.LocalTypeId);
                    if (!galt.RewardsProgramId.HasValue)
                    {
                        grdHistory.MasterTableView.GetColumn("RewardPoints").Display = false;
                    }
                    else
                    {
                        grdHistory.MasterTableView.GetColumn("RewardPoints").Display = true;
                    }
                }
            }
        }

        /// <summary>
        /// Show the Rewards Registration Maintenance panel
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnRewardsReg_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_RewardsRegistrationMaintenance) != Common.Enumerations.PermissionRights.Full)
                {
                    return;
                }

                SelectedGuestAccountId = 0;
                ShowEditPanel(tabRewardsRegistration);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        /// <summary>
        /// Resend the rewards activation SMS to unregistered guests
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnRewardsSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_RewardsRegistrationMaintenance) != Common.Enumerations.PermissionRights.Full)
                {
                    return;
                }

                // this message will prepend to the original activation SMS, if additional detail is needed
                string initialMessage = string.Empty;
                if (txtInitialMessage.Text.Length > 0)
                {
                    initialMessage = txtInitialMessage.Text;
                }

                foreach (GuestAccountRewardsRegistration unRegistered in UnregisteredAccountsToResend)
                {
                    // resend activation text if the status is pending
                    try
                    {
                        Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"GuestAccounts - Resending rewards activation link: GuestAccountLocalId: {unRegistered.GuestAccountLocalId}");
                        GuestAccountRewardsRegistration.ResendRewardsRegistrationSMS(CurrentCompany.CompanyIdentifier, CurrentCompany.CompanyId, LocationId, unRegistered.AccountNumber, unRegistered.GuestAccountLocalId, unRegistered.OriginatingPhone, initialMessage);

                        // log the resend activity
                        Common.API.GuestAccounts.GuestAccountLocalActivity.AddActivity(CurrentCompany.CompanyIdentifier, unRegistered.GuestAccountLocalId, GuestAccountLocalActivityType.RewardsResendRegistration, 0m, string.Empty, Common.API.GuestAccounts.ActivitySourceType.UserInterface, null, null);
                    }
                    catch (Exception ex)
                    {
                        NEXTEP.Log.Logger.Publish(ex);
                    }
                }

                // successful send confirmation 
                AddNotificationMsg("Rewards Registration Maintenance", "SMS Send Successful. The sign up link has been resent to all unregistered guests.");

                tabRewardsRegistration.Visible = false;
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void ddlRewardsAccounts_OnSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            CalculateRewardsRegistrationCounts();
        }

        protected void txtLookupDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            CalculateRewardsRegistrationCounts();
        }

        protected void Obfuscate_Click(object sender, EventArgs e)
        {
            GuestAccount guestAccount = GuestAccount.GetById(CurrentCompany.CompanyIdentifier, $"{SelectedGuestAccountId}", 0, false, false, false, txtEmail.Text, LocationId);
            ObfuscateGuestAccount(guestAccount);
            Response.Redirect(Request.RawUrl);
        }

        private void ObfuscateGuestAccount(GuestAccount guestAccount)
        {
            if (CurrentUser.IsSuperUser)
            {
                Obfuscate obf = new Obfuscate(guestAccount, CurrentCompany.CompanyId, PhoneNumbersOnAccount, ddlHisAccountType.SelectedValue);
                obf.ObfuscateGuestAccount();
            }
        }

        /// <summary>
        /// Determine and display the count of registered and unregistered guest accounts
        /// </summary>
        private void CalculateRewardsRegistrationCounts()
        {
            int allCount = 0;
            int registeredCount = 0;
            int unregisteredCount = 0;
            List<GuestAccountRewardsRegistration> galDS = new List<GuestAccountRewardsRegistration>();

            try
            {
                UnregisteredAccountsToResend.Clear();

                // collect all of the registered/unregistered guest accounts with a phone number based on the selected rewards type and date
                galDS = GuestAccountRewardsRegistration.GetByTypeAndDate(CurrentCompany.CompanyIdentifier, ddlRewardsAccounts.LocalTypeId.GetValueOrDefault(), txtLookupDate.SelectedDate.GetValueOrDefault());

                allCount = galDS.Count;
                // filter out the unregistred guest accounts
                var unregistered = from GuestAccountRewardsRegistration gal in galDS
                                   where gal.Status == StatusType.PendingActivation
                                   select gal;
                // create a list to use for the send
                foreach (GuestAccountRewardsRegistration guestAccountLocal in unregistered)
                {
                    UnregisteredAccountsToResend.Add(guestAccountLocal);
                }

                // determine and display the counts
                unregisteredCount = UnregisteredAccountsToResend.Count;
                if (unregisteredCount > 0)
                {
                    registeredCount = allCount - unregisteredCount;
                }
                else
                {
                    registeredCount = allCount;
                }

                lblRegisteredCount.Text = registeredCount.ToString();
                lblUnregisteredCount.Text = unregisteredCount.ToString();
            }
            catch (Exception ex)
            {
                HandleException(ex);

            }
        }
        public string LoadApigeeAuthToken()
        {
            string apigeeToken;
            try
            {
                Apigee apigee = new Apigee(ConfigurationManager.AppSettings["apigeeIdOLO"], Database.GetMyNextepConnectionSring(), ConfigurationManager.AppSettings["apigeeUrlOLO"]);
                apigeeToken = apigee.CallApigeeApi();

            }

            catch (Exception ex)
            {
                Logger.Publish(ex);
                apigeeToken = string.Empty;
            }
            return apigeeToken;
        }

        protected void grdAllergies_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            lblAllergies.Text = $"Allergens & Dietary configured for {SelectedGuestEmail}";
            grdAllergies.DataSource = GuestAccountLocal.GetGuestAccountAllergies(CurrentCompany.CompanyIdentifier, SelectedGuestAccountId);
        }

        protected void grdDietary_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            grdDietary.DataSource = GuestAccountLocal.GetGuestAccountDietary(CurrentCompany.CompanyIdentifier, SelectedGuestAccountId);
        }

        protected void ddlAccountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            var accountType = Convert.ToInt32(ddlAccountType.SelectedValue);

            switch (accountType)
            {
                case 0:
                    // Mobile Accounts
                    btnSearch.Enabled = true;
                    lblLocationSearch.Visible = true;
                    ddlLoc.Visible = true;
                    atpSearch.LocalTypeId = null;
                    pnlChargeSearch.Visible = false;
                    txtAccountNumberSearch.Text = string.Empty;
                    divAccountNumberSearch.Visible = false;
                    divNameSearch.Visible = true;
                    divEmailSearch.Visible = true;

                    divNameSearch.Style["width"] = "295px";
                    lblNameSearch.Style["width"] = "96px";

                    divEmailSearch.Style["width"] = "290px";
                    lblEmailSearch.Style["width"] = "89px";
                    break;

                case 1:
                    // Chargeable Accounts
                    btnSearch.Enabled = atpSearch.LocalTypeId != null;
                    lblLocationSearch.Visible = false;
                    ddlLoc.SelectedIndex = 0;
                    ddlLoc.Visible = false;
                    pnlChargeSearch.Visible = true;
                    if (Modules.GetDataBaseType(CurrentCompany.CompanyId) != Modules.DataBaseType.Kiosk)
                    {
                        pnlChargeSearch.Visible = false;
                    }
                    divAccountNumberSearch.Visible = true;
                    divNameSearch.Visible = true;
                    divEmailSearch.Visible = true;

                    divNameSearch.Style["width"] = "290px";
                    lblNameSearch.Style["width"] = "89px";

                    divEmailSearch.Style.Remove("width");
                    lblEmailSearch.Style["width"] = "154px";
                    break;

                default:
                    btnSearch.Enabled = false;
                    lblLocationSearch.Visible = false;
                    ddlLoc.Visible = false;
                    pnlChargeSearch.Visible = false;
                    divAccountNumberSearch.Visible = false;
                    divNameSearch.Visible = false;
                    divEmailSearch.Visible = false;
                    break;
            }
        }
    }
}