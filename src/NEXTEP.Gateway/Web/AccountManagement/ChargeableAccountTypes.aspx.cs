using NEXTEP.Gateway.Common.API.GuestAccounts;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.Exceptions;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public partial class ChargeableAccountTypes : BasePage
    {
        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Accounts_AccountTypeMaintenance; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            if (rights == Common.Enumerations.PermissionRights.ReadOnly)
            {
                grdTypes.MasterTableView.CommandItemSettings.ShowAddNewRecordButton = false;
            }

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                // if we bring in a selected Usage Type then we can also pull in the associated pay groups
                if (!string.IsNullOrWhiteSpace(ddlSearchUsage.SelectedItem.Text))
                    LoadPaymentGroups();

                // load in the RC information for the ddl search rc
                ddlSearchRC.Items.Clear();
                Common.API.UserLocations.BindLocationDropdown(ddlSearchRC, CompanyId);
                ddlSearchRC.Items.Insert(0, new ListItem(string.Empty, string.Empty));
                ddlSearchRC.SelectedIndex = 0;
            }

        }

        protected void grdTypes_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if(!Page.IsPostBack)
            {
                // Pull the full initial list.
                grdTypes.DataSource = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalType.Search(CurrentCompany.CompanyIdentifier, null, null, CurrentUser);
            }
            else
            {
                // we have some conditions to pass in
                string searchName = string.IsNullOrEmpty(txtSearchName.Text) ? null : txtSearchName.Text;
                int usageType = -1; // out of range (0 to 3)
                Guid? locationId = null;
                int? payGroupId = null;

                if(ddlSearchRC.SelectedIndex > 0)
                {
                    locationId = new Guid(ddlSearchRC.SelectedValue);
                }

                if(ddlSearchPayGroup.SelectedIndex > 0)
                {
                    payGroupId = int.Parse(ddlSearchPayGroup.SelectedValue);
                }
                
                // As long as we have a number for our Usage Type then convert the value to an Int32
                if (Int32.TryParse(ddlSearchUsage.SelectedItem.Value, out usageType))
                    usageType = Int32.Parse(ddlSearchUsage.SelectedItem.Value);

                // Call the updated Search SPROC
                grdTypes.DataSource = GuestAccountLocalType.Search(CurrentCompany.CompanyIdentifier,
                                                                    searchName,
                                                                    locationId,
                                                                    usageType,
                                                                    payGroupId,
                                                                    !cbSearchIsArchive.Checked, // flip checkbox value because we're asking if is archived and NOT if is active
                                                                    CurrentUser);
            }

            
        }

        protected void grdTypes_DeleteCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                int localTypeId = int.Parse((e.Item as GridDataItem).GetDataKeyValue("LocalTypeId").ToString());
                GuestAccountLocalType.Delete(localTypeId, CurrentCompany.CompanyId);
                grdTypes.Rebind();
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                HandleException(ex);
            }
        }

        protected void grdTypes_InsertCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                ChargeableAccountTypeEditForm userControl = (ChargeableAccountTypeEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                string error = userControl.GetValidationError();
                if (error.Length > 0)
                {
                    base.AddNotificationError(error);
                    e.Canceled = true;
                    return;
                }

                GuestAccountLocalType localType = userControl.GetAccountType();

                if (!ValidateUniqueName(localType))
                {
                    base.AddNotificationError("Name must be unique per usage type");
                    e.Canceled = true;
                    return;
                }

                AddAccountType(localType);

                grdTypes.Rebind();
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                HandleException(ex);
            }
        }

        protected void grdTypes_UpdateCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                ChargeableAccountTypeEditForm userControl = (ChargeableAccountTypeEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                string error = userControl.GetValidationError();
                if (error.Length > 0)
                {
                    base.AddNotificationError(error);
                    e.Canceled = true;
                    return;
                }

                GuestAccountLocalType localType = userControl.GetAccountType();

                if (!ValidateUniqueName(localType, true))
                {
                    base.AddNotificationError("Name must be unique per usage type");
                    e.Canceled = true;
                    return;
                }

                UpdateAccountType(localType);

                grdTypes.Rebind();
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                HandleException(ex);
            }
        }

        /// <summary>
        /// Validates Unique Name Per Type
        /// </summary>
        /// <param name="localType"></param>
        /// <returns></returns>
        private bool ValidateUniqueName(GuestAccountLocalType localType, bool update = false)
        {
            DataSet accounts = GuestAccountLocalType.Search(CurrentCompany.CompanyIdentifier, null, null, CurrentUser);

            DataTable accountsDt = accounts.Tables[0];


            foreach (DataRow row in accountsDt.Rows)
            {
                string name = row["Name"].ToString();
                string usageName = row["UsageName"].ToString();
                string localTypeId = row["LocalTypeId"].ToString();

                GuestAccountLocalUsageType usageType;
                switch(usageName.ToLower())
                {
                    case "open":
                        usageType = GuestAccountLocalUsageType.Open;
                        break;
                    case "declining":
                        usageType = GuestAccountLocalUsageType.DecliningBalance;
                        break;
                    case "inclining":
                        usageType = GuestAccountLocalUsageType.IncliningBalance;
                        break;
                    case "rewards":
                        usageType = GuestAccountLocalUsageType.RewardsOnly;
                        break;
                    case "voucher":
                        usageType = GuestAccountLocalUsageType.Voucher;
                        break;
                    default:
                        usageType = GuestAccountLocalUsageType.DecliningBalance;
                        break;
      
                }
                if ((!update && name == localType.Name && usageType == localType.UsageType))
                {
                    return false;
                }
                else if (update && name == localType.Name && usageType == localType.UsageType)
                { 
                    if(localType.LocalTypeId.ToString() != localTypeId)
                    {
                        return false;
                    }
                }


            }
            return true;
        }

        protected void grdTypes_CancelCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

        }

        private bool _cancelEdit = false;
        protected void grdTypes_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            switch (Convert.ToString(e.CommandName))
            {

                case "InitInsert":
                    grdTypes.MasterTableView.ClearEditItems();
                    break;

                case "Edit":
                    if (e.Item.Edit)
                    {
                        _cancelEdit = true;
                    }
                    e.Item.OwnerTableView.IsItemInserted = false;
                    break;
            }
            Account.ChargeableAccountTypeLocationSettingsEditForm.ClearTempImportFields();
            Account.ChargeableAccountTypeLocationSettingsEditForm.ClearTempExportFields();
            Account.ChargeableAccountTypeLocationSettingsEditForm.ClearTempVoucherImportFields();
        }

        protected void grdTypes_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (_cancelEdit && e.Item != null && e.Item.IsInEditMode)
            {
                e.Item.Edit = false;
            }
        }

        protected void grdTypes_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item != null && e.Item.IsInEditMode)
            {
                GridEditableItem editItem = (GridEditableItem)e.Item;
                if (editItem != null)
                {
                    UserControl cntrl = (UserControl)editItem.FindControl(GridEditFormItem.EditFormUserControlID);
                    ChargeableAccountTypeEditForm userControl = (ChargeableAccountTypeEditForm)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);
                    if (userControl != null)
                    {
                        userControl.SetLocalType();
                    }
                }
            }
        }

        private bool AddAccountType(GuestAccountLocalType localType)
        {
            int newLocalTypeId = 0;
            try
            {
                if (localType.UsageType == GuestAccountLocalUsageType.IncliningBalance && !(localType.UsageType > 0))
                {
                    //throw an error & don't save.  This will cause issues down the road.
                    throw new BusinessRuleException("Unable to add Inclining Balance account without a Default Balance Limit.");
                }
                else
                {
                    return GuestAccountLocalType.Insert(localType, CompanyId, out newLocalTypeId);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }

            return false;
        }

        private bool UpdateAccountType(GuestAccountLocalType localType)
        {
            try
            {
                return GuestAccountLocalType.Update(localType, CompanyId);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }

            return false;
        }

        protected void ddlSearchUsage_SelectedIndexChanged(object sender, EventArgs e)
        {
            // as long as our selected Usage Type isn't -1 (out of range)
            if(ddlSearchUsage.SelectedIndex > 0)          
                LoadPaymentGroups();
            else
            {
                // The user selected the blank option so clear the ddl and display blank
                ddlSearchPayGroup.Items.Clear();
                ddlSearchPayGroup.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // should rebind the grid of chargeable account types to whatever we want from our search criteria
            grdTypes.Rebind();  
        }
        
        private void LoadPaymentGroups()
        {
            // get the selected usage type
            GuestAccountLocalUsageType selectedUsage = (GuestAccountLocalUsageType)ddlSearchUsage.SelectedIndex - 1;
            // load in the information for the ddl search payment groups
            DataSet guestAccountLocalTypeGroup = GuestAccountLocalTypeGroup.Search(CurrentCompany.CompanyIdentifier, selectedUsage);
            if (guestAccountLocalTypeGroup != null)
            {
                ddlSearchPayGroup.Items.Clear();

                foreach(DataRow dr in guestAccountLocalTypeGroup.Tables[0].Rows)
                {
                    ddlSearchPayGroup.Items.Add(new ListItem(dr["Name"].ToString(), dr["GuestAccountLocalTypeGroupId"].ToString()));
                }
                
                ddlSearchPayGroup.Items.Insert(0, new ListItem(string.Empty, string.Empty));
                ddlSearchPayGroup.SelectedIndex = 0;

                ddlSearchPayGroup.DataBind();
            }

        }

    }
}