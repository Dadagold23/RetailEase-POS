using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class PasswordPolicies : BaseCompanyMaintPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get
            {
                return Common.Enumerations.Permissions.CustomerMaintenance_PasswordPolicy;
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }

        protected override void DoCompanyTest()
        {

        }


        protected void grd_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                grd.DataSource = Common.Provider.PasswordPolicy.GetAllPasswordPolicies();
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void grd_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                PasswordPolicyEdit userControl = (PasswordPolicyEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                Common.Provider.PasswordPolicy pp = new Common.Provider.PasswordPolicy();
                pp.Name = userControl.Name;
                pp.Expiration = userControl.Expiration;
                pp.IsDefault = userControl.IsDefault;
                pp.LockOutDuration = userControl.LockOutDuration;
                pp.MaxAttempts = userControl.MaxAttempts;
                pp.MinLength = userControl.MinLength;
                pp.Regex = userControl.Regex;
                pp.RegexMessage = userControl.RegexMessage;
                pp.SessionTimeout = userControl.SessionTimeOut;
                pp.UniqueHistory = userControl.UniqueHistory;
                pp.PasswordProviderId = userControl.PasswordProviderId;
                pp.Save();
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                e.Canceled = true;
            }
        }

        protected void grd_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                PasswordPolicyEdit userControl = (PasswordPolicyEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                Common.Provider.PasswordPolicy pp = new Common.Provider.PasswordPolicy(userControl.PasswordPolicyId);
                pp.Name = userControl.Name;
                pp.Expiration = userControl.Expiration;
                pp.IsDefault = userControl.IsDefault;
                pp.LockOutDuration = userControl.LockOutDuration;
                pp.MaxAttempts = userControl.MaxAttempts;
                pp.MinLength = userControl.MinLength;
                pp.Regex = userControl.Regex;
                pp.RegexMessage = userControl.RegexMessage;
                pp.SessionTimeout = userControl.SessionTimeOut;
                pp.UniqueHistory = userControl.UniqueHistory;
                pp.PasswordProviderId = userControl.PasswordProviderId;
                pp.Save();
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
                e.Canceled = true;
            }
        }


        protected void grd_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                Guid passwordPolicyId = new Guid((e.Item as GridDataItem).GetDataKeyValue("PasswordPolicyId").ToString());
                Common.Provider.PasswordPolicy.Delete(passwordPolicyId);
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                base.HandleException(ex);
            }
        }

        protected void grd_CancelCommand(object sender, GridCommandEventArgs e)
        {

        }

        protected void grd_ItemCommand(object source, GridCommandEventArgs e)
        {
            try
            {
                switch (Convert.ToString(e.CommandName))
                {

                    case "InitInsert":
                        grd.MasterTableView.ClearEditItems();
                        break;

                    case "Edit":
                        e.Item.OwnerTableView.IsItemInserted = false;
                        break;

                    case "CopyPolicy":
                        Guid passwordPolicyId = new Guid((e.Item as GridDataItem).GetDataKeyValue("PasswordPolicyId").ToString());
                        Common.Provider.PasswordPolicy.CopyFrom(passwordPolicyId);
                        grd.Rebind();
                        break;
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

    }
}