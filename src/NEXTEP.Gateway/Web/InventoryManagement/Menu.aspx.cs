using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Provider;

namespace NEXTEP.Gateway.Web.InventoryManagement
{
    public partial class Menu : BasePage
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
            if (!Page.IsPostBack)
            {
                Common.API.Users.SetLastModule(User.Identity.Name, "InventoryManagement");
            }
        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    SetInventory();
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private enum InventoryManagementArea
        {
            InventoryClasses,
            ReceiveInventory,
            ReconcileInventory,
            InventoryException,
            EditInventory,
            OrderInventory,
            PurchaseOrders
        }

        protected void btnInventoryClasses_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(InventoryManagementArea.InventoryClasses);
        }

        protected void lnkInventoryClasses_Click(object sender, EventArgs e)
        {
            Navigate(InventoryManagementArea.InventoryClasses);
        }

        protected void btnReceiveInventory_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(InventoryManagementArea.ReceiveInventory);
        }

        protected void lnkReceiveInventory_Click(object sender, EventArgs e)
        {
            Navigate(InventoryManagementArea.ReceiveInventory);
        }

        protected void btnReconcileInventory_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(InventoryManagementArea.ReconcileInventory);
        }

        protected void lnkReconcileInventory_Click(object sender, EventArgs e)
        {
            Navigate(InventoryManagementArea.ReconcileInventory);
        }

        protected void btnInventoryException_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(InventoryManagementArea.InventoryException);
        }

        protected void lnkInventoryException_Click(object sender, EventArgs e)
        {
            Navigate(InventoryManagementArea.InventoryException);
        }

        protected void btnEditInventory_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(InventoryManagementArea.EditInventory);
        }

        protected void lnkEditInventory_Click(object sender, EventArgs e)
        {
            Navigate(InventoryManagementArea.EditInventory);
        }

        protected void lnkOrderInventory_Click(object sender, EventArgs e)
        {
            Navigate(InventoryManagementArea.OrderInventory);
        }

        protected void btnOrderInventory_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(InventoryManagementArea.OrderInventory);
        }

        protected void btnPurchaseOrders_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(InventoryManagementArea.PurchaseOrders);
        }

        protected void lnkPurchaseOrders_Click(object sender, EventArgs e)
        {
            Navigate(InventoryManagementArea.PurchaseOrders);
        }


        private void Navigate(InventoryManagementArea area)
        {
            switch (area)
            {
                case InventoryManagementArea.InventoryClasses:
                    Response.Redirect("~/Web/InventoryManagement/InventoryClasses.aspx");
                    break;
                case InventoryManagementArea.ReceiveInventory:
                    Response.Redirect("~/Web/InventoryManagement/ReceiveInventory.aspx");
                    break;
                case InventoryManagementArea.ReconcileInventory:
                    Response.Redirect("~/Web/InventoryManagement/ReconcileInventory.aspx");
                    break;
                case InventoryManagementArea.InventoryException:
                    Response.Redirect("~/Web/InventoryManagement/InventoryException.aspx");
                    break;
                case InventoryManagementArea.EditInventory:
                    Response.Redirect("~/Web/InventoryManagement/EditInventory.aspx");
                    break;
                case InventoryManagementArea.OrderInventory:
                    Response.Redirect("~/Web/InventoryManagement/OrderInventory.aspx");
                    break;
                case InventoryManagementArea.PurchaseOrders:
                    Response.Redirect("~/Web/InventoryManagement/PurchaseOrders.aspx");
                    break;
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.InventoryManagement_Access; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //The purchase order management has different rights than the other options, check here to hide. We still will check rights inside each of PO the pages.
            if (RoleProvider.GetRightsForPermission(CurrentUser, Common.Enumerations.Permissions.PurchaseOrderManagement_Access) == Common.Enumerations.PermissionRights.None)
            {
                div5.Visible = false;
                div6.Visible = false;
            }
        }

        public override void CompanyChanged()
        {
            //already files locationchanged when the company changes
        }

        public override void LocationChanged()
        {
            if (IsPostBack)
            {
                SetInventory();
            }
        }

        private void SetInventory()
        {
            //pull the locationmasterid for the current location...
            System.Data.DataRow dr = CurrentLocation.GetLocationValuesFromTransDB();

            if (dr == null || dr["LocationMasterId"] == DBNull.Value || dr["LocationMasterId"].ToString().Length == 0)
            {
                pnlMain.Visible = false;
                AddNotificationMsg(Resources.NotificationMessages.Inventory_NotAvailableTitle, Resources.NotificationMessages.Inventory_LocationNotAvailable);
            }
            else if (InventoryAction.GetAllActions(CompanyId).Tables[0].Rows.Count <= 0)
            {
                pnlMain.Visible = false;
                AddNotificationMsg(Resources.NotificationMessages.Inventory_NotAvailableTitle, Resources.NotificationMessages.Inventory_NoInventoryActions);
            }
            else
            {
                pnlMain.Visible = true;
                Session["LocationMasterId"] = new Guid(dr["LocationMasterId"].ToString());
            }
        }
    }
}
