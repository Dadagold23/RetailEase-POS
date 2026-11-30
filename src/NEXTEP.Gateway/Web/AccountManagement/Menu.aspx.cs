using NEXTEP.Gateway.Common.API;
using System;
using System.Web.UI;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public partial class Menu : BasePage
    {
        private enum AccountManagementArea
        {
            GuestAccounts,
            ChargeableAccountTypes,
            Import,
            ViewVouchers
        }

        public override bool AllowCompanyChange => true;
        public override bool AllowLocationChange => false;
        public override bool ShowLocationChange => false;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Common.API.Users.SetLastModule(User.Identity.Name, "AccountManagement");
                chargeDiv.Visible = (Modules.GetDataBaseType(CompanyId) == Modules.DataBaseType.Kiosk);
            }
        }

        public override void CompanyChanged()
        {
            chargeDiv.Visible = (Modules.GetDataBaseType(CompanyId) == Modules.DataBaseType.Kiosk);
            voucherDiv.Visible = (Modules.GetDataBaseType(CompanyId) == Modules.DataBaseType.Kiosk);
            base.CompanyChanged();
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Accounts_Access; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            if (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_Import) == Common.Enumerations.PermissionRights.None)
            {
                importDiv.Visible = false;
            }

            if (CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountMaintenance) == Common.Enumerations.PermissionRights.None)
            {
                chargeDiv.Visible = false;
            }

            if(!CurrentUser.IsNEXTEPUser && CurrentUser.GetRights(Common.Enumerations.Permissions.Accounts_ViewVouchers) == Common.Enumerations.PermissionRights.None)
            {
                voucherDiv.Visible = false;
            }

            //if you can't do the other features just skip to the grid
            if (!importDiv.Visible && !chargeDiv.Visible)
            {
                Navigate(AccountManagementArea.GuestAccounts);
            }
        }

        private void Navigate(AccountManagementArea area)
        {
            switch (area)
            {
                case AccountManagementArea.GuestAccounts:
                    Response.Redirect("~/Web/AccountManagement/GuestAccounts.aspx");
                    break;
                case AccountManagementArea.ChargeableAccountTypes:
                    Response.Redirect("~/Web/AccountManagement/ChargeableAccountTypes.aspx");
                    break;
                case AccountManagementArea.Import:
                    Response.Redirect("~/Web/AccountManagement/GuestAccountsImport.aspx");
                    break;
                case AccountManagementArea.ViewVouchers:
                    Response.Redirect("~/Web/AccountManagement/ViewVouchers.aspx");
                    break;
            }
        }

        protected void lnkImport_Click(object sender, EventArgs e)
        {
            Navigate(AccountManagementArea.Import);
        }

        protected void btnImport_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(AccountManagementArea.Import);
        }

        protected void btnGuestAccounts_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(AccountManagementArea.GuestAccounts);
        }

        protected void lnkGuestAccounts_Click(object sender, EventArgs e)
        {
            Navigate(AccountManagementArea.GuestAccounts);
        }

        protected void btnChargeable_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(AccountManagementArea.ChargeableAccountTypes);
        }

        protected void lnkCharge_Click(object sender, EventArgs e)
        {
            Navigate(AccountManagementArea.ChargeableAccountTypes);

        }

        protected void btnVoucher_Click(object sender, EventArgs e)
        {
            Navigate(AccountManagementArea.ViewVouchers);
        }

        protected void lnkVoucher_Click(object sender, EventArgs e)
        {
            Navigate(AccountManagementArea.ViewVouchers);
        }
    }
}
