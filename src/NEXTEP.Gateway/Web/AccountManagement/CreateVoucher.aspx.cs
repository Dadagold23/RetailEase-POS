using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Log;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using Telerik.Web.UI;
using Telerik.Web.UI.Calendar;

namespace NEXTEP.Gateway.Web.AccountManagement
{
      public partial class CreateVoucher : BasePage
    {
        public DataTable accounts;

        public override bool ShowLocationChange
        {
            get
            {
                return false;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ViewState["accountPrefix"] = null;
                ViewState["existingNewAccount"] = null;

                dpStartDateTime.SelectedDate = DateTime.Today;
                dpExpDateTime.SelectedDate = DateTime.Today;
                tpValidFromTime.SelectedDate = DateTime.Today;
                tpValidToTime.SelectedDate = DateTime.Today.AddDays(1).AddSeconds(-1);

                if (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_VoucherEmailSettings) == Common.Enumerations.PermissionRights.Full)
                {
                    divEmailDetails.Visible = true;
                    txtEmailSubject.Text = GuestAccountLocalVoucher.DEFAULT_EMAIL_SUBJECT;
                    txtEmailBody.Text = GuestAccountLocalVoucher.DEFAULT_EMAIL_BODY;
                }
                else
                {
                    divEmailDetails.Visible = false;
                }

                bool limitValidTime = chkLimitValidTime.Checked;
                divValidFromTime.Visible = limitValidTime;
                divValidToTime.Visible = limitValidTime;

                grdAccounts.DataSource = new List<GuestAccount>() { };
                grdAccounts.DataBind(); // binding now will show the table headers on initial load

                divAddNewExistingInfo.Visible = false;
            }

            if (IsPostBack && ViewState["accounts"] == null)
            {
                accounts = new DataTable();
                accounts.Columns.Add(new DataColumn("AccountNumber", typeof(string)));
                accounts.Columns.Add(new DataColumn("Email", typeof(string)));
                accounts.Columns.Add(new DataColumn("Name", typeof(string)));
                accounts.Columns.Add(new DataColumn("FirstName", typeof(string)));
                accounts.Columns.Add(new DataColumn("LastName", typeof(string)));
                accounts.Columns.Add(new DataColumn("Phone", typeof(string)));
                accounts.Columns.Add(new DataColumn("GuestAccountLocalId", typeof(string)));
            }
            else
            {
                accounts = (DataTable)ViewState["accounts"];
            }
        }

        protected override Permissions RequiredPermissionForView
        {
            get { return Permissions.Accounts_ViewVouchers; }
        }

        protected void ValidateDates(object sender, SelectedDateChangedEventArgs e)
        {
            ValidateDates();
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
        }

        protected void chkLimitValidTime_Changed(object sender, EventArgs e)
        {
            bool limitValidTime = ((System.Web.UI.WebControls.CheckBox)sender).Checked;
            divValidFromTime.Visible = limitValidTime;
            divValidToTime.Visible = limitValidTime;
        }

        protected void btnPreviewEmail_Click(object sender, EventArgs e)
        {
            GuestAccountLocalVoucher voucher = new GuestAccountLocalVoucher
            {
                StartDate = (DateTime)dpStartDateTime.SelectedDate,
                ExpirationDate = ((DateTime)dpExpDateTime.SelectedDate).AddDays(1).AddSeconds(-1),
                Value = (decimal)ntbVoucherAmount.Value,
                Type = (VoucherType)Convert.ToInt32(ddlUsage.SelectedValue),
                ReasonCodeId = Convert.ToInt32(ddlReasonCode.SelectedValue),
                LocalTypeId = ddlVoucherAccountType.LocalTypeId ?? 0,
                Status = VoucherStatus.Active,
                Notes = txtNotes.Text
            };

            if (chkLimitValidTime.Checked)
            {
                voucher.ValidFromTime = ((DateTime)tpValidFromTime.SelectedDate).TimeOfDay;
                voucher.ValidToTime = ((DateTime)tpValidToTime.SelectedDate).TimeOfDay;
            }

            if (divEmailDetails.Visible)
            {
                // Only add the custom email info if it's been changed, null will prevent the default from being saved
                if (!string.IsNullOrWhiteSpace(txtEmailSubject.Text)
                    && txtEmailSubject.Text != GuestAccountLocalVoucher.DEFAULT_EMAIL_SUBJECT)
                {
                    voucher.EmailSubject = txtEmailSubject.Text;
                }
                
                if (!string.IsNullOrWhiteSpace(txtEmailBody.Text)
                    && txtEmailBody.Text != GuestAccountLocalVoucher.DEFAULT_EMAIL_BODY)
                {
                    voucher.EmailBody = txtEmailBody.Text;
                }
            }

            GuestAccountLocalVoucher.SendBarcodeAsEmail("SampleVoucher", CurrentUser.Email ?? CurrentUser.UserName, voucher);
        }

        protected void ddlVoucherAccountType_IsLoaded(object sender, EventArgs e)
        {
            LoadReasonCodes();
            LoadAccountPrefix();
            cmbGuestAccount.LocalTypeId = ddlVoucherAccountType.LocalTypeId ?? 0;
            cmbGuestAccount.ShowAnonymousAccounts = false;
        }

        protected void ddlVoucherAccountType_OnSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            LoadReasonCodes();
            LoadAccountPrefix();
            accounts.Clear();
            ViewState["accounts"] = accounts;
            grdAccounts.Rebind();
            cmbGuestAccount.ClearSelection();
            cmbGuestAccount.LocalTypeId = Convert.ToInt32(e.Value);
        }

        protected void chkSelectExistingAccountAnonymous_Changed(object sender, EventArgs e)
        {
            grdAccounts.Rebind();
            cmbGuestAccount.ClearSelection();
            cmbGuestAccount.ShowAnonymousAccounts = ((System.Web.UI.WebControls.CheckBox)sender).Checked;
        }

        protected void btnExistingAdd_Click(object sender, EventArgs e)
        {
            try
            {
                GuestAccountAndLocal selectedAccount = cmbGuestAccount.SelectedItem;
                if (selectedAccount != null)
                {
                    bool foundExisting = false;
                    foreach (DataRow dr in accounts.Rows)
                    {
                        if (dr["Email"].ToString() == selectedAccount.Email)
                        {
                            foundExisting = true;
                            break;
                        }
                    }

                    if (!foundExisting)
                    {
                        lblAddExistingError.Text = "";
                        DataRow account = accounts.NewRow();
                        account["AccountNumber"] = selectedAccount.AccountNumber;
                        account["GuestAccountLocalId"] = selectedAccount.GuestAccountLocalId;
                        account["Email"] = selectedAccount.Email;
                        account["Name"] = selectedAccount.Name;
                        account["FirstName"] = selectedAccount.FirstName;
                        account["LastName"] = selectedAccount.LastName;
                        account["Phone"] = string.Empty;
                        accounts.Rows.Add(account);

                        ViewState["accounts"] = accounts;
                        grdAccounts.Rebind();
                        cmbGuestAccount.ClearSelection();
                    }
                    else
                    {
                        lblAddExistingError.Text = "An account for this email has already been added to the list.";
                    }
                }
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnNewAdd_Click(object sender, EventArgs e)
        {
            try
            {
                bool foundError = false;
                if (string.IsNullOrWhiteSpace(txtEmail.Text) || !NEXTEP.Common.Utilities.Email.ValidateEmailAddress(txtEmail.Text))
                {
                    lblEmailError.Text = "Please enter a valid email address.";
                    lblEmailError2.Text = "Please enter a valid email address.";
                    foundError = true;
                }
                else
                {
                    lblEmailError.Text = "";
                    lblEmailError2.Text = "";
                }

                if (txtPhone.Text.Length != 10 && txtPhone.Text.Length != 0)
                {
                    lblPhoneError.Text = "Please enter a valid phone number.";
                    lblPhoneError2.Text = "Please enter a valid phone number.";
                    foundError = true;
                }
                else
                {
                    lblPhoneError.Text = "";
                    lblPhoneError2.Text = "";
                }


                if (!foundError)
                {
                    bool foundExisting = false;
                    foreach (DataRow dr in accounts.Rows)
                    {
                        if (dr["Email"].ToString() == txtEmail.Text)
                        {
                            foundExisting = true;
                            break;
                        }
                    }

                    bool existingAccountModified = false;
                    string existingAccountDifferences = string.Empty;
                    if (!foundExisting)
                    {
                        lblAddNewError.Text = "";

                        DataTable guestAccountLocal = GuestAccountLocal.GetByTypeAndEmail(CurrentCompany.CompanyIdentifier, ddlVoucherAccountType.LocalTypeId ?? 0, txtEmail.Text);
                        DataRow account = accounts.NewRow();
                        if (guestAccountLocal.Rows.Count > 0)
                        {
                            DataRow dr = guestAccountLocal.Rows[0];
                            if ((bool)dr["IsForAnonymousGuest"] == true)
                            {
                                account["AccountNumber"] = dr["AccountNumber"];
                                account["GuestAccountLocalId"] = dr["GuestAccountLocalId"];
                                account["Email"] = dr["Email"];
                                account["Name"] = dr["Name"];
                                account["FirstName"] = dr["FirstName"];
                                if (txtFirstName.Text != dr["FirstName"].ToString())
                                {
                                    existingAccountModified = true;
                                    existingAccountDifferences += $"First Name: {dr["FirstName"]} => {txtFirstName.Text}<br />";
                                }
                                account["LastName"] = dr["LastName"];
                                if (txtLastName.Text != dr["LastName"].ToString())
                                {
                                    existingAccountModified = true;
                                    existingAccountDifferences += $"Last Name: {dr["LastName"]} => {txtLastName.Text}<br />";
                                }
                                account["Phone"] = string.Empty;

                                if (existingAccountModified)
                                {
                                    ViewState["existingNewAccountEmail"] = txtEmail.Text;
                                    txtEmail.Enabled = false;
                                    txtFirstName.Enabled = false;
                                    txtLastName.Enabled = false;
                                    txtPhone.Enabled = false;
                                    btnNewAdd.Visible = false;
                                    divAddNewExistingInfo.Visible = true;
                                    btnAddNewUpdate.Visible = true;
                                    lblAddNewInfoUpdate.Text = $"An existing account was found for {txtEmail.Text}, would you like to save your changes or add the existing account? The following information would be updated:<br />" + existingAccountDifferences + "<br />Note: Phone number cannot be updated here.";
                                }
                            }
                            else
                            {
                                existingAccountModified = true;
                                ViewState["existingNewAccountEmail"] = txtEmail.Text;
                                txtEmail.Enabled = false;
                                txtFirstName.Enabled = false;
                                txtLastName.Enabled = false;
                                txtPhone.Enabled = false;
                                btnNewAdd.Visible = false;
                                divAddNewExistingInfo.Visible = true;
                                btnAddNewUpdate.Visible = false;
                                lblAddNewInfoUpdate.Text = $"An existing guest account was found for {txtEmail.Text}, changes to this account will not be saved if added here.";

                            }
                        }
                        else
                        {
                            account["AccountNumber"] = "[New]";
                            account["GuestAccountLocalId"] = "-1";
                            account["Email"] = txtEmail.Text;
                            account["Name"] = txtFirstName.Text + " " + txtLastName.Text;
                            account["FirstName"] = txtFirstName.Text;
                            account["LastName"] = txtLastName.Text;
                            account["Phone"] = txtPhone.Text;
                        }

                        if (!existingAccountModified)
                        {
                            ViewState["existingNewAccountEmail"] = null;
                            accounts.Rows.Add(account);
                            ViewState["accounts"] = accounts;
                            grdAccounts.Rebind();
                        }
                    }
                    else
                    {
                        lblAddNewError.Text = "An account for this email has already been added to the list.";
                    }

                    if (!existingAccountModified)
                    {
                        txtEmail.Text = "";
                        txtFirstName.Text = "";
                        txtLastName.Text = "";
                        txtPhone.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnNewAddUpdate_Click(object sender, EventArgs e)
            {
                DataTable guestAccountLocal = GuestAccountLocal.GetByTypeAndEmail(CurrentCompany.CompanyIdentifier, ddlVoucherAccountType.LocalTypeId ?? 0, ViewState["existingNewAccountEmail"].ToString());
                DataRow dr = guestAccountLocal.Rows[0];
                DataRow account = accounts.NewRow();
                account["AccountNumber"] = dr["AccountNumber"];
                account["GuestAccountLocalId"] = dr["GuestAccountLocalId"];
                account["Email"] = dr["Email"];
            
                account["FirstName"] = dr["FirstName"];
                if (txtFirstName.Text != dr["FirstName"].ToString()) { account["FirstName"] = txtFirstName.Text; }
            
                account["LastName"] = dr["LastName"];
                if (txtLastName.Text != dr["LastName"].ToString()) { account["LastName"] = txtLastName.Text; }
            
                account["Name"] = account["FirstName"] + " " + account["LastName"];

                account["Phone"] = string.Empty;
                accounts.Rows.Add(account);
                ViewState["accounts"] = accounts;
                grdAccounts.Rebind();

                cleanExistingAccountInfo();
            }

            protected void btnNewAddExisting_Click(object sender, EventArgs e)
            {
                DataTable guestAccountLocal = GuestAccountLocal.GetByTypeAndEmail(CurrentCompany.CompanyIdentifier, ddlVoucherAccountType.LocalTypeId ?? 0, ViewState["existingNewAccountEmail"].ToString());
                DataRow dr = guestAccountLocal.Rows[0];
                DataRow account = accounts.NewRow();
                account["AccountNumber"] = dr["AccountNumber"];
                account["GuestAccountLocalId"] = dr["GuestAccountLocalId"];
                account["Email"] = dr["Email"];
                account["Name"] = dr["Name"];
                account["FirstName"] = dr["FirstName"];
                account["LastName"] = dr["LastName"];
                account["Phone"] = string.Empty;
                accounts.Rows.Add(account);
                ViewState["accounts"] = accounts;
                grdAccounts.Rebind();

                cleanExistingAccountInfo();
            }

            protected void btnDelimitedAdd_Click(object sender, EventArgs e)
            {
            string[] emailArray = txtDelimitedEmail.Text.Split(new char[]
                            { ',', ';' }, System.StringSplitOptions.RemoveEmptyEntries);
            string errorText = string.Empty;

            try
            {
                bool foundError = false;
                if (string.IsNullOrEmpty(txtDelimitedEmail.Text))
                {
                    foundError = true;
                    errorText = "Delimited List is Required";
                }
                else
                {
                    errorText = "There was a problem importing the list:";
                    foreach (string splitEmail in emailArray)
                    {
                        if (string.IsNullOrWhiteSpace(splitEmail) || !NEXTEP.Common.Utilities.Email.ValidateEmailAddress(splitEmail))
                        {
                            foundError = true;
                            errorText += $"<br/>{splitEmail} is not a valid email and was not added";
                        }
                        else
                        {
                            bool foundExisting = false;
                            foreach (DataRow dr in accounts.Rows)
                            {
                                if (dr["Email"].ToString() == splitEmail)
                                {
                                    foundExisting = true;
                                    break;
                                }
                            }

                            if (!foundExisting)
                            {
                                lblAddNewError.Text = "";

                                DataTable guestAccountLocal = GuestAccountLocal.GetByTypeAndEmail(CurrentCompany.CompanyIdentifier, ddlVoucherAccountType.LocalTypeId ?? 0, splitEmail);
                                DataRow account = accounts.NewRow();
                                if (guestAccountLocal.Rows.Count > 0)
                                {
                                    DataRow dr = guestAccountLocal.Rows[0];
                                    account["AccountNumber"] = dr["AccountNumber"];
                                    account["GuestAccountLocalId"] = dr["GuestAccountLocalId"];
                                    account["Email"] = dr["Email"];
                                    account["Name"] = dr["Name"];
                                    account["FirstName"] = dr["FirstName"];
                                    account["LastName"] = dr["LastName"];
                                    account["Phone"] = string.Empty;
                                }
                                else
                                {
                                    account["AccountNumber"] = "[New]";
                                    account["GuestAccountLocalId"] = "-1";
                                    account["Email"] = splitEmail;
                                    account["Name"] = "";
                                    account["FirstName"] = "";
                                    account["LastName"] = "";
                                    account["Phone"] = "";
                                }

                                accounts.Rows.Add(account);
                            }
                            else
                            {
                                foundError = true;
                                errorText += $"<br/>{splitEmail} has already been added to the list.";
                            }
                        }
                    }

                    ViewState["accounts"] = accounts;
                    grdAccounts.Rebind();
                }

                if (!foundError)
                {
                    errorText = string.Empty;
                }
                lblDelimitedError.Text = errorText;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnNewAddCancel_Click(object sender, EventArgs e)
        {
            cleanExistingAccountInfo();
        }

        protected void cleanExistingAccountInfo()
        {
            txtEmail.Text = "";
            txtEmail.Enabled = true;
            txtFirstName.Text = "";
            txtFirstName.Enabled = true;
            txtLastName.Text = "";
            txtLastName.Enabled = true;
            txtPhone.Text = "";
            txtPhone.Enabled = true;
            btnNewAdd.Visible = true;
            divAddNewExistingInfo.Visible = false;
            ViewState["existingNewAccountEmail"] = null;
        }

        protected void txtEmail_TextChanged(object sender, EventArgs e)
        {
            
        }

        protected void grdAccounts_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            ViewState["accounts"] = accounts;
            accounts = (DataTable)ViewState["accounts"];
            grdAccounts.DataSource = accounts;
        }

        protected void grdAccounts_ItemCommand(object sender, GridCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "DeleteGuestAccount":
                    RemoveGuestAccount(e.CommandArgument.ToString());
                    break;
            }
        }

        private bool ValidateDates()
        {
            hfDatesValid.Value = "true";
            lblStartDateError.Text = "";
            lblExpDateError.Text = "";
            lblStartDateError2.Text = "";
            lblExpDateError2.Text = "";

            var span = dpExpDateTime.SelectedDate - dpStartDateTime.SelectedDate;
            if (dpStartDateTime.SelectedDate.Value.Date < DateTime.Now.Date)
            {
                lblStartDateError.Text = "The start date cannot be in the past.";
                lblStartDateError2.Text = "The start date cannot be in the past.";
                hfDatesValid.Value = "false";
                return false;
            }
            else if (dpStartDateTime.SelectedDate > dpExpDateTime.SelectedDate)
            {
                lblExpDateError.Text = "The expiration date cannot be before the start date.";
                lblExpDateError2.Text = "The expiration date cannot be before the start date.";
                hfDatesValid.Value = "false";
                return false;
            }
            else if (span.Value.TotalMinutes > 129600)
            {
                lblExpDateError.Text = "Date range cannot exceed 90 days.";
                lblExpDateError2.Text = "Date range cannot exceed 90 days.";
                hfDatesValid.Value = "false";
                return false;
            }

            //validate LimitValidTime
            lblValidFromError.Text = "";
            lblValidFromError2.Text = "";
            lblValidToError.Text = "";
            lblValidToError2.Text = "";

            if (chkLimitValidTime.Checked)
            {
                if (tpValidFromTime.SelectedDate == null)
                {
                    lblValidFromError.Text = "Valid From cannot be blank if using valid limit.";
                    lblValidFromError2.Text = "Valid From cannot be blank if using valid limit.";
                    hfDatesValid.Value = "false";
                    return false;
                }
                else if (tpValidToTime.SelectedDate == null)
                {
                    lblValidToError.Text = "Valid To cannot be blank if using valid limit.";
                    lblValidToError2.Text = "Valid To cannot be blank if using valid limit.";
                    hfDatesValid.Value = "false";
                    return false;
                }

                if (tpValidFromTime.SelectedDate > tpValidToTime.SelectedDate)
                {
                    lblValidFromError.Text = "Valid To cannot be earlier than Valid From.";
                    lblValidFromError2.Text = "Valid To cannot be earlier than Valid From.";
                    hfDatesValid.Value = "false";
                    return false;
                }
                else if (tpValidFromTime.SelectedDate == tpValidToTime.SelectedDate)
                {
                    lblValidToError.Text = "Valid To cannot be the same as Valid From.";
                    lblValidToError2.Text = "Valid To cannot be the same as Valid From.";
                    hfDatesValid.Value = "false";
                    return false;
                }
            }

            return true;
        }

        private void LoadReasonCodes()
        {
            if (ddlVoucherAccountType.LocalTypeId != null)
            {
                GuestAccountLocalType type = new GuestAccountLocalType();
                List<GuestAccountLocalTypeReasonCode> reasonCodes = new List<GuestAccountLocalTypeReasonCode>();
                reasonCodes.Add(CreateBlankCodeOption());
                reasonCodes.AddRange(type.GetLocalTypeReasonCodes(CurrentCompany.CompanyIdentifier, ddlVoucherAccountType.LocalTypeId ?? 0));
                ddlReasonCode.DataSource = reasonCodes;
                ddlReasonCode.DataBind();
            }
            else
            {
                ddlReasonCode.Items.Clear();
                ddlReasonCode.DataSource = new List<GuestAccountLocalTypeReasonCode>() { CreateBlankCodeOption() };
                ddlReasonCode.DataBind();
            }
        }

        private void LoadAccountPrefix()
        {
            if (ddlVoucherAccountType.LocalTypeId != null)
            {
                GuestAccountLocalType type = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, (int)ddlVoucherAccountType.LocalTypeId);
                if (!string.IsNullOrWhiteSpace(type.AccountPrefix))
                {
                    ViewState["accountPrefix"] = type.AccountPrefix;
                    lblAccountPrefix.Text = $"All guest vouchers will have an account number starting with &quot;{type.AccountPrefix}&quot;";
                }
                else
                {
                    ViewState["accountPrefix"] = null;
                    lblAccountPrefix.Text = "";
                }
            }
            else
            {
                lblAccountPrefix.Text = "";
            }
        }

        private GuestAccountLocalTypeReasonCode CreateBlankCodeOption()
        {
            var reasonCode = new GuestAccountLocalTypeReasonCode()
            {
                Code = ""
            };
            return reasonCode;
        }

        private void RemoveGuestAccount(string email)
        {
            foreach (DataRow dr in accounts.Rows)
            {
                if (dr["Email"].ToString() == email)
                {
                    accounts.Rows.Remove(dr);
                    ViewState["accounts"] = accounts;
                    grdAccounts.Rebind();
                    break;
                }
            }
        }

        protected void btnCreateVouchers_Click(object sender, EventArgs e)
        {
            try
            {
                if (WeHaveAValidFormToSubmit())
                {
                    if (accounts.Rows.Count > 0)
                    {
                        lblError.Text = "";

                        GuestAccountLocalVoucher voucher = new GuestAccountLocalVoucher
                        {
                            StartDate = (DateTime)dpStartDateTime.SelectedDate,
                            ExpirationDate = ((DateTime)dpExpDateTime.SelectedDate).AddDays(1).AddSeconds(-1),
                            Value = (decimal)ntbVoucherAmount.Value,
                            Type = (VoucherType)Convert.ToInt32(ddlUsage.SelectedValue),
                            ReasonCodeId = Convert.ToInt32(ddlReasonCode.SelectedValue),
                            LocalTypeId = ddlVoucherAccountType.LocalTypeId ?? 0,
                            Status = VoucherStatus.Active,
                            Notes = txtNotes.Text
                        };

                        if (chkLimitValidTime.Checked)
                        {
                            voucher.ValidFromTime = ((DateTime)tpValidFromTime.SelectedDate).TimeOfDay;
                            voucher.ValidToTime = ((DateTime)tpValidToTime.SelectedDate).TimeOfDay;
                        }

                        if (divEmailDetails.Visible)
                        {
                            // Only add the custom email info if it's been changed, null will prevent the default from being saved
                            if (txtEmailSubject.Text != GuestAccountLocalVoucher.DEFAULT_EMAIL_SUBJECT)
                            {
                                voucher.EmailSubject = txtEmailSubject.Text;
                            }

                            if (txtEmailBody.Text != GuestAccountLocalVoucher.DEFAULT_EMAIL_BODY)
                            {
                                voucher.EmailBody = txtEmailBody.Text;
                            }
                        }

                        List<GuestAccountLocalVoucher> vouchers = GuestAccountLocalVoucher.CreateVouchers(CurrentCompany.CompanyIdentifier, voucher, accounts, ViewState["accountPrefix"]?.ToString(), chkEmailOnCreation.Checked, chkEmailMe.Checked, true, 0);

                        if (vouchers.Count > 0)
                        {
                            GuestAccountLocalVoucher.PublishVouchers(vouchers, null, CurrentCompany.CompanyIdentifier);
                        }

                        try
                        {
                            Response.Redirect("ViewVouchers.aspx");
                        }
                        catch (Exception)
                        {
                            //no biggie....it's just a thing that happens
                        }
                    }
                    else
                    {
                        lblError.Text = "Please add at least one account.";
                    }
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            } 
        }

        private bool WeHaveAValidFormToSubmit()
        {
            return ValidateDates() && !string.IsNullOrWhiteSpace(ntbVoucherAmount.Value.ToString());
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewVouchers.aspx");
        }
    }
}