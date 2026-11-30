using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Rewards.Programs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.Rewards;
using NEXTEP.Gateway.Common.API.GuestAccountLocalVouchers;
using static NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocal;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public partial class ChargeableAccountEditForm : NEXTEP.Gateway.WebControls.BaseUserControl
    {
        private object _dataItem = null;
        private const string DELETE_COMMAND = "DeleteAttribute";
        private const string UPDATE_COMMAND = "Update";
        private const string CREATE_COMMAND = "CREATE";
        private const string EDIT_COMMAND = "Edit";

        public object DataItem
        {
            get
            {
                return this._dataItem;
            }
            set
            {
                this._dataItem = value;
            }
        }

        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += ChargeableAccountEditForm_DataBinding;
            base.OnInit(e);
        }

        public int GuestAccountId
        {
            get
            {
                return ((GuestAccounts)this.Page).SelectedGuestAccountId;
            }
        }

        public string GuestEmail
        {
            get
            {
                return ((GuestAccounts)this.Page).SelectedGuestEmail;
            }
        }

        protected int GuestAccountLocalId
        {
            get
            {
                int id = 0;
                if (ViewState["GuestAccountLocalId"] != null)
                {
                    id = int.Parse(ViewState["GuestAccountLocalId"].ToString());
                }

                return id;
            }
            set
            {
                ViewState["GuestAccountLocalId"] = value.ToString();
            }
        }

        public int LocalTypeId
        {
            get
            {
                int id = 0;
                if (ViewState["LocalTypeId"] != null)
                {
                    id = int.Parse(ViewState["LocalTypeId"].ToString());
                }

                return id;
            }
            set
            {
                ViewState["LocalTypeId"] = value.ToString();
            }
        }

        private void ChargeableAccountEditForm_DataBinding(object sender, EventArgs e)
        {
            ShowUsageControls(null);
            object guestAccountLocalId = DataBinder.Eval(DataItem, "GuestAccountLocalId");

            if (guestAccountLocalId != DBNull.Value)
            {
                btnMigrate.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountTransfer) == Common.Enumerations.PermissionRights.Full);
                btnSave.CommandName = "Update";
                GuestAccountLocalId = int.Parse(guestAccountLocalId.ToString());
                Common.API.GuestAccounts.GuestAccountLocal localAccount = Common.API.GuestAccounts.GuestAccountLocal.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalId);
                txtNumber.Text = localAccount.AccountNumber;
                txtPin.Text = localAccount.Pin;
                txtExpirationDate.SelectedDate = localAccount.ExpirationDate;
                int status = (int)localAccount.Status;
                ddlStatus.SelectedValue = status.ToString();

                txtIncBalanceLimit.Value = null;

                if (localAccount.UsageType == Common.API.GuestAccounts.GuestAccountLocalUsageType.IncliningBalance)
                {
                    txtIncBalanceLimit.Value = (double?)localAccount.UsageAmount;

                    if (localAccount.TypeUsageAmount != null)
                    {
                        lblIncLImit.Text = localAccount.NoDefaultLimit ? "No Limit" : localAccount.TypeUsageAmount.Value.ToString("C");
                    }

                    //get the current balance for this inclining balance account...
                    UsagesValues usageValues = Common.API.GuestAccounts.GuestAccountLocal.GetCurrentIncliningBalanceUsage(CurrentCompany.CompanyIdentifier, GuestAccountLocalId, null, true);
                    lblIncCUrrentBalance.Text = string.Format("{0:C}", (usageValues.TotalUsage == null ? 0.00m : usageValues.TotalUsage.Value));
                }
                else if (localAccount.UsageType == Common.API.GuestAccounts.GuestAccountLocalUsageType.DecliningBalance)
                {
                    lblDecliningCurrentBalance.Text = string.Format("{0:C}", Common.API.GuestAccounts.GuestAccountLocal.GetCurrentDecliningBalanceUsage(CurrentCompany.CompanyIdentifier, GuestAccountLocalId));
                    txtUsageAmount.Value = (double?)localAccount.UsageAmount;

                    if (localAccount.TypeUsageAmount != null)
                    {
                        lblDecliningLimit.Text = localAccount.TypeUsageAmount.Value.ToString("C");
                        lblDecliningLimit2.Text = localAccount.TypeUsageAmount.Value.ToString("C");
                    }
                    else
                    {
                        lblDecliningLimit.Text = "No Limit";
                        lblDecliningLimit2.Text = "No Limit";
                    }
                }

                if (localAccount.IsSecondaryAccountType)
                {
                    UpdateDisplayForSecondaryAccountType();
                }
                else
                {
                    divEditorFooter.Style.Add("display", "block");
                    dgAttributes.Visible = true;
                    dgSecondaryAttributes.Visible = false;
                }

                LocalTypeId = localAccount.LocalTypeId;
                atpType.DisbleDropDown = true;
                ShowUsageControls(localAccount.UsageType);
                dgAttributes.Rebind();

                BindRewards(localAccount);


            }
            else
            {
                // new record! init everything
                GuestAccountLocalId = 0;
                btnSave.CommandName = "PerformInsert";
                btnMigrate.Visible = false;
                pnlPointAdjustment.Visible = false;
            }

            btnSave.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountMaintenance) == Common.Enumerations.PermissionRights.Full);

        }

        private void UpdateDisplayForSecondaryAccountType()
        {
            txtNumber.ReadOnly = true;
            txtNumber.Enabled = false;
            txtPin.ReadOnly = true;
            txtPin.Enabled = false;
            ddlStatus.Enabled = false;
            txtAttributeName.Visible = false;
            txtAttributeValue.Visible = false;
            Label16.Visible = false;
            Label18.Visible = false;
            btnAddAttribute.Visible = false;
            divEditorFooter.Style.Add("display", "none");
            txtExpirationDate.Enabled = false;

            dgAttributes.Visible = false;
            dgSecondaryAttributes.Visible = true;
            dgSecondaryAttributes.Rebind();

            btnMigrate.Visible = false;
        }

        private void BindRewards(GuestAccountLocal localAccount)
        {
            try
            {
                BaseRewardsProgram rewards = GuestAccountLocalType.GetRewardsProgramForLocalId(CurrentCompany.CompanyIdentifier, localAccount.GuestAccountLocalId);

                if (rewards != null)
                {
                    RewardOffers.Visible = true;
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
                    settings.OmitXmlDeclaration = true;
                    System.Xml.XmlWriter writer = System.Xml.XmlWriter.Create(sb, settings);
                    writer.WriteStartDocument();
                    writer.WriteStartElement("Root");
                    bool rewardsEh = rewards.WriteOffersToXml(localAccount.GuestAccountLocalId, writer, null, string.Empty);
                    writer.WriteEndElement();
                    writer.WriteEndDocument();
                    writer.Close();
                    XmlDocument xmlOffers = new XmlDocument();
                    xmlOffers.LoadXml(sb.ToString());
                    lblCurrentPoints.Text = rewards.GetPoints(localAccount.GuestAccountLocalId).ToString("#,##0.00");
                    XmlNodeList offerNodes = xmlOffers.SelectNodes("Root/OFFER");
                    rptRewardOffers.DataSource = offerNodes;
                    rptRewardOffers.DataBind();

                    if (CurrentUser.CanAdjustRewardsPoints())
                    {
                        pnlPointAdjustment.Visible = true;
                    }
                    else
                    {
                        pnlPointAdjustment.Visible = false;
                    }
                }
                else
                {
                    RewardOffers.Visible = false;
                    pnlPointAdjustment.Visible = false;
                }
            }
            catch (Exception ex)
            {
                RewardOffers.Visible = false;
                Common.API.Logger.Publish(ex);
            }

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            RewardOffers.Visible = false;
            atpType.AutoPostBacK = true;
            object guestAccountLocalId = DataBinder.Eval(DataItem, "GuestAccountLocalId");
            if (guestAccountLocalId != null)
            {
                if (GuestAccountLocalId == 0 && guestAccountLocalId.GetType().GetProperties().Any())
                {
                    GuestAccountLocalId = int.Parse(guestAccountLocalId.ToString());
                }
            }
        }

        public string GetValidationError()
        {
            if (Page.IsValid)
            {
                if (atpType.LocalTypeId == null)
                {
                    return "Chargeable Account Type is required";
                }
            }
            else
            {
                return "invalid";
            }

            return string.Empty;
        }

        public decimal? GetAdjustmentPoints()
        {
            decimal adjustment = 0.0m;
            if (decimal.TryParse(txtPointsToAdjust.Text, out adjustment))
            {
                return adjustment;
            }

            return null;
        }

        public string GetAdjustmentNotes()
        {
            return txtPointsAdjustmentNotes.Text;
        }

        public GuestAccountLocal GetAccount(int guestAccountId)
        {
            GuestAccountLocal localAccount = new GuestAccountLocal(guestAccountId)
            {
                GuestAccountLocalId = GuestAccountLocalId,
                Pin = txtPin.Text.Trim(),
                AccountNumber = txtNumber.Text.Trim(),
                LocalTypeId = atpType.LocalTypeId.Value,
                Status = (StatusType)int.Parse(ddlStatus.SelectedValue),
                ExpirationDate = txtExpirationDate.SelectedDate
            };
            localAccount.Pin = txtPin.Text.Trim();

            GuestAccountLocalType lt = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, atpType.LocalTypeId.Value);

            if (lt.UsageType == GuestAccountLocalUsageType.IncliningBalance)
            {
                localAccount.UsageAmount = (decimal?)txtIncBalanceLimit.Value;
                localAccount.NoDefaultLimit = lblIncLImit.Text == "No Limit" ? true : false;
            }
            else if (lt.UsageType == GuestAccountLocalUsageType.DecliningBalance)
            {
                decimal? usageAmount = (decimal?)txtUsageAmount.Value;
                if (string.IsNullOrWhiteSpace(usageAmount.ToString()) || usageAmount <= 0)
                {
                    localAccount.UsageAmount = null;
                }
                else
                {
                    localAccount.UsageAmount = usageAmount;
                }

                localAccount.AutoFundEnabled = chkAutoFundEnabled.Checked;
            }

            if (lt.IsPrimaryType)
            {
                localAccount.IsPrimaryAccountType = true;
            }

            return localAccount;
        }

        protected void atpType_OnSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //show th
            if (atpType.LocalTypeId != null)
            {
                Common.API.GuestAccounts.GuestAccountLocalType lt = Common.API.GuestAccounts.GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, atpType.LocalTypeId.Value);
                ShowUsageControls(lt.UsageType);
                if (lt.UsageType == Common.API.GuestAccounts.GuestAccountLocalUsageType.IncliningBalance)
                {
                    lblIncLImit.Text = lt.NoDefaultLimit ? "No Limit" : string.Format("{0:C}", lt.UsageAmount.Value);
                }
                else if (lt.UsageType == Common.API.GuestAccounts.GuestAccountLocalUsageType.DecliningBalance)
                {
                    if (lt.UsageAmount != null)
                    {
                        lblDecliningLimit.Text = lt.UsageAmount.Value.ToString("C");
                        lblDecliningLimit2.Text = lt.UsageAmount.Value.ToString("C");
                    }
                    else
                    {
                        lblDecliningLimit.Text = "No Limit";
                        lblDecliningLimit2.Text = "No Limit";
                    }
                }
            }
            else
            {
                ShowUsageControls(null);
            }
        }

        /// <summary>
        /// shows/hide usage specific controls. 
        /// </summary>
        /// <param name="localType"></param>
        private void ShowUsageControls(Common.API.GuestAccounts.GuestAccountLocalUsageType? usageType)
        {
            pnlInclining.Visible = false;
            pnlDeclining_edit.Visible = false;
            pnlDeclining_new.Visible = false;
            pnlDeclining_AutoFund.Visible = false;
            pnlVoucher.Visible = false;
            if (usageType != null)
            {
                switch (usageType.Value)
                {
                    case GuestAccountLocalUsageType.Open:
                        //the default usage is open. there are no amounts or UI fields to set for open accounts
                        break;
                    case GuestAccountLocalUsageType.IncliningBalance:
                        //inclining balance accounts have a default limit and optional limit override
                        //also will show how close the guest is to hitting the limit for this account
                        pnlInclining.Visible = true;


                        if (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountIncliningBalanceCredit) == Common.Enumerations.PermissionRights.Full)
                        {
                            pnlIncliningCredit.Visible = (GuestAccountLocalId > 0);
                        }
                        else
                        {
                            pnlIncliningCredit.Visible = false;
                        }

                        break;
                    case GuestAccountLocalUsageType.DecliningBalance:

                        pnlDeclining_new.Visible = (GuestAccountLocalId <= 0);
                        pnlDeclining_edit.Visible = (GuestAccountLocalId > 0);

                        if (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountDecliningBalanceAdjust) == Common.Enumerations.PermissionRights.Full)
                        {
                            //txtDecliningInitial.Visible = true;
                            txtDecliningNewBalanceNotes.Visible = true;
                            txtDecliningNewBalance.Visible = true;
                            btnDecliningNewBalance.Visible = true;
                            tbDecliningAdjust.Visible = true;
                            if (GuestAccountLocalId > 0)
                            {
                                GuestAccountLocal gal = GuestAccountLocal.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalId);

                                if (gal.AutoFundEnabled)
                                {
                                    btnMigrate.Visible = false;//can't migrate if auto funding!
                                    GuestAccountLocalAutoFunding afData = gal.GetAutoFundingData(CurrentCompany.CompanyIdentifier);
                                    pnlDeclining_AutoFund.Visible = true;
                                    lblAutoFundThreshold.Text = afData.Threshold.ToString("c");
                                    lblAutoFundAmount.Text = afData.Amount.ToString("c");
                                    chkAutoFundEnabled.Checked = true;
                                }
                                else
                                {
                                    pnlDeclining_AutoFund.Visible = false;
                                }
                            }
                        }
                        else
                        {
                            tbDecliningAdjust.Visible = false;
                            txtDecliningNewBalance.Visible = false;
                            txtDecliningNewBalanceNotes.Visible = false;
                            btnDecliningNewBalance.Visible = false;
                        }
                        break;
                    case GuestAccountLocalUsageType.Voucher:
                        txtStartDate.SelectedDate = DateTime.Today;
                        txtEndDate.SelectedDate = DateTime.Today.AddDays(1);
                        pnlVoucher.Visible = true;
                        dgVouchers.Rebind();
                        break;
                }
            }
        }

        protected void btrIncCreditAccount_Click(object sender, EventArgs e)
        {
            try
            {
                Common.API.GuestAccounts.GuestAccountLocal.UsagesValues usageValues = Common.API.GuestAccounts.GuestAccountLocal.GetCurrentIncliningBalanceUsage(CurrentCompany.CompanyIdentifier, GuestAccountLocalId, null, true);
                decimal currentBalance = usageValues.TotalUsage.Value;
                decimal payoffAmount = 0m;

                if (txtInclCreditAmount.Value == null || txtInclCreditAmount.Value.Value <= 0)
                {
                    BasePage.AddNotificationError("Amount to credit must be greater than $0.00");
                    return;
                }

                payoffAmount = (decimal)txtInclCreditAmount.Value.Value;

                if (payoffAmount > currentBalance)
                {
                    BasePage.AddNotificationError($"Amount to credit must be less than or equal to the current balance of { currentBalance.ToString("C") }");
                    return;
                }

                Common.API.GuestAccounts.GuestAccountLocalActivity.AddActivity(CurrentCompany.CompanyIdentifier, GuestAccountLocalId, Common.API.GuestAccounts.GuestAccountLocalActivityType.IncliningBalance_PartialPayoff, payoffAmount, txtInclNotes.Text, Common.API.GuestAccounts.ActivitySourceType.UserInterface, null, null);

                lblIncCUrrentBalance.Text = "$" + Common.API.GuestAccounts.GuestAccountLocal.GetCurrentIncliningBalanceUsage(CurrentCompany.CompanyIdentifier, GuestAccountLocalId, null, true).TotalUsage.Value.ToString("0.00");
                txtInclCreditAmount.Text = string.Empty;
                txtInclNotes.Text = string.Empty;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        public void SetLocalType()
        {
            if (LocalTypeId > 0)
            {
                atpType.LocalTypeId = LocalTypeId;
            }
        }

        protected void btnAdjustPoints_Click(object sender, EventArgs e)
        {
            decimal? pointsToAdjust = GetAdjustmentPoints();
            string notes = GetAdjustmentNotes();
            GuestAccountLocal account = GetAccount(GuestAccountLocalId);
            if (pointsToAdjust.HasValue && pointsToAdjust != 0)
            {
                Guid userId = Guid.Empty;
                Guid.TryParse(CurrentUser.UserId, out userId);

                decimal currentPoints = RewardsProgramManager.RewardsPoints(CurrentCompany.CompanyIdentifier, account.GuestAccountLocalId);
                if (currentPoints + pointsToAdjust < 0)
                {
                    BasePage.AddNotificationError("Unable to adjust points to a negative value");
                }
                else
                {
                    account.AdjustRewardPoints(LocationId, pointsToAdjust.Value, notes, userId);
                    txtPointsToAdjust.Text = string.Empty;
                    txtPointsAdjustmentNotes.Text = string.Empty;
                }
            }
            else
            {
                BasePage.AddNotificationError("You must enter a number of points to adjust");
            }

            BindRewards(account);
        }

        protected void btnDecliningNewBalance_Click(object sender, EventArgs e)
        {
            if (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountDecliningBalanceAdjust) != Common.Enumerations.PermissionRights.Full)
            {
                return;
            }

            try
            {
                Common.API.GuestAccounts.GuestAccountLocalType localType = atpType.GetAccountType();
                if (txtDecliningNewBalance.Value == null)
                {
                    BasePage.AddNotificationError($"Enter a valid amount for the new balance");
                    return;
                }

                double? maxBalance = 0;

                Common.API.GuestAccounts.GuestAccountLocal localAccount = Common.API.GuestAccounts.GuestAccountLocal.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalId);

                if (localAccount.UsageAmount != null)
                {
                    maxBalance = (double?)localAccount.UsageAmount;
                }
                else
                {
                    maxBalance = (double?)localType.UsageAmount.Value;
                }

                if (localType.UsageAmount != null
                    && txtDecliningNewBalance.Value.Value > maxBalance)
                {
                    BasePage.AddNotificationError($"New balance cannot exceed the maximum balance");
                    return;
                }

                decimal newBalance = (decimal)txtDecliningNewBalance.Value.Value;
                Common.API.GuestAccounts.GuestAccountLocalActivity.AddActivity(CurrentCompany.CompanyIdentifier, GuestAccountLocalId, Common.API.GuestAccounts.GuestAccountLocalActivityType.DecliningBalance_Reset, newBalance, txtDecliningNewBalanceNotes.Text, Common.API.GuestAccounts.ActivitySourceType.UserInterface, null, null);

                lblDecliningCurrentBalance.Text = "$" + Common.API.GuestAccounts.GuestAccountLocal.GetCurrentDecliningBalanceUsage(CurrentCompany.CompanyIdentifier, GuestAccountLocalId).ToString("0.00");
                txtDecliningNewBalance.Text = string.Empty;
                txtDecliningNewBalanceNotes.Text = string.Empty;

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void dgAttributes_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (GuestAccountLocalId > 0)
            {
                DataTable attributes = GuestAccountLocalAttribute.Search(CurrentCompany.CompanyIdentifier, GuestAccountLocalId);
                dgAttributes.DataSource = attributes;
            }
            else
            {
                dgAttributes.DataSource = null;
            }
        }

        protected void dgSecondaryAttributes_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (GuestAccountLocalId > 0)
            {
                DataTable attributes = GuestAccountLocalAttribute.Search(CurrentCompany.CompanyIdentifier, GuestAccountLocalId);
                dgSecondaryAttributes.DataSource = attributes;
            }
            else
            {
                dgSecondaryAttributes.DataSource = null;
            }
        }

        protected void dgAttributes_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == DELETE_COMMAND)
            {
                if (GetAttributeId(e) > 0)
                {
                    DeleteAttribute(e);
                }
            }
            else if (e.CommandName == EDIT_COMMAND && e.Item.IsInEditMode)
            {
                EditAttribute(e);
            }
            else if (e.CommandName == UPDATE_COMMAND)
            {
                UpdateAttribute(e);
            }
        }

        private void DeleteAttribute(GridCommandEventArgs e)
        {
            ApplyAttributeChangesToLinkedAccounts(DELETE_COMMAND, GetAttributeName(e, DELETE_COMMAND), GetAttributeValue(e, DELETE_COMMAND));
            GuestAccountLocalAttribute.Delete(CurrentCompany.CompanyIdentifier, GuestAccountLocalId, GetAttributeId(e), string.Empty, string.Empty);
            dgAttributes.Rebind();
        }
        private void EditAttribute(GridCommandEventArgs e)
        {
            GridEditableItem editedItem = e.Item as GridEditableItem;
            TextBox attributeNameTextBox = editedItem["Name"].Controls[0] as TextBox;
            attributeNameTextBox.ReadOnly = true;
        }
        private void UpdateAttribute(GridCommandEventArgs e)
        {
            GuestAccountLocalAttribute.Update(CurrentCompany.CompanyIdentifier, GuestAccountLocalId, GetAttributeId(e), GetAttributeName(e, UPDATE_COMMAND), GetAttributeValue(e, UPDATE_COMMAND));
            ApplyAttributeChangesToLinkedAccounts(UPDATE_COMMAND, GetAttributeName(e, UPDATE_COMMAND), GetAttributeValue(e, UPDATE_COMMAND));
            dgAttributes.Rebind();
        }

        private int GetAttributeId(GridCommandEventArgs e)
        {
            int guestAccountLocalAttributeId;
            string value = e.Item.OwnerTableView.DataKeyValues[e.Item.DataSetIndex]["GuestAccountLocalAttributeId"].ToString();
            int.TryParse(value, out guestAccountLocalAttributeId);
            return guestAccountLocalAttributeId;
        }
        private string GetAttributeName(GridCommandEventArgs e, string command)
        {
            if (command == DELETE_COMMAND)
            {
                GridDataItem item = e.Item as GridDataItem;
                return item["Name"].Text;
            }

            GridEditableItem editedItem = e.Item as GridEditableItem;
            TextBox attributeNameTextBox = editedItem["Name"].Controls[0] as TextBox;
            return attributeNameTextBox.Text;
        }
        private string GetAttributeValue(GridCommandEventArgs e, string command)
        {
            if (command == DELETE_COMMAND)
            {
                GridDataItem item = e.Item as GridDataItem;
                return item["Value"].Text;
            }

            GridEditableItem editedItem = e.Item as GridEditableItem;
            TextBox attributeValueTextBox = editedItem["Value"].Controls[0] as TextBox;
            return attributeValueTextBox.Text;
        }

        protected void btnAddAttribute_Click(object sender, EventArgs e)
        {
            string attributeName = txtAttributeName.Text;
            string attributeValue = txtAttributeValue.Text;
            if (attributeName.Length > 0 && attributeValue.Length > 0)
            {
                DatabaseSPResult result = GuestAccountLocalAttribute.Insert(CurrentCompany.CompanyIdentifier, GuestAccountLocalId, attributeName, attributeValue);
                UpdateDisplayAfterAttrCreation(result);

                ApplyAttributeChangesToLinkedAccounts(CREATE_COMMAND, attributeName, attributeValue);
            }
        }
        private void UpdateDisplayAfterAttrCreation(DatabaseSPResult result)
        {
            switch (result)
            {
                case DatabaseSPResult.Success:
                    txtAttributeName.Text = "";
                    txtAttributeValue.Text = "";
                    lblErrorText.Text = "";
                    lblErrorText.Visible = false;
                    dgAttributes.Rebind();
                    break;
                case DatabaseSPResult.FailureUnknown:
                    lblErrorText.Text = "An error occurred when adding this attribute.  Please try again.";
                    lblErrorText.Visible = true;
                    break;
                case DatabaseSPResult.UniqueConstraintViolation:
                    lblErrorText.Text = "An attribute with this name already exists";
                    lblErrorText.Visible = true;
                    break;
            }
        }
        private void ApplyAttributeChangesToLinkedAccounts(string command, string attributeName, string attributeValue)
        {
            GuestAccountLocal currentAccount = GuestAccountLocal.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalId);
            if (currentAccount.IsPrimaryAccountType)
            {
                List<GuestAccountLocal> linkedSecondaryAccount = GuestAccountLocal.GetLinkedSecondaryAccounts(CurrentCompany.CompanyIdentifier, currentAccount);
                foreach (GuestAccountLocal gal in linkedSecondaryAccount)
                {
                    switch (command)
                    {
                        case CREATE_COMMAND:
                            GuestAccountLocalAttribute.Insert(CurrentCompany.CompanyIdentifier, gal.GuestAccountLocalId, attributeName, attributeValue);
                            break;
                        case UPDATE_COMMAND:
                            GuestAccountLocalAttribute.Update(CurrentCompany.CompanyIdentifier, gal.GuestAccountLocalId, -1, attributeName, attributeValue);
                            break;
                        case DELETE_COMMAND:
                            GuestAccountLocalAttribute.Delete(CurrentCompany.CompanyIdentifier, gal.GuestAccountLocalId, -1, attributeName, attributeValue);
                            break;
                    }
                }
            }
        }

        protected void dgVouchers_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (GuestAccountLocalId > 0)
            {
                GuestAccount guestAccount = GuestAccount.GetById(CurrentCompany.CompanyIdentifier, $"{GuestAccountLocalId}", 0, false, false, false, GuestEmail, LocationId);
                GuestAccountLocalVoucherRepo repo = new GuestAccountLocalVoucherRepo();
                dgVouchers.DataSource = repo.SearchForVouchers(CurrentCompany.CompanyIdentifier,
                                                                GuestEmail,
                                                                LocalTypeId,
                                                                ddlVoucherStatus.SelectedIndex,
                                                                string.Empty,
                                                                (DateTime)txtStartDate.SelectedDate,
                                                                (DateTime)txtEndDate.SelectedDate);
            }
            else
            {
                dgVouchers.DataSource = null;
            }
        }

        protected void dgVouchers_FilterChange(object sender, EventArgs e)
        {
            dgVouchers.Rebind();
        }
    }
}