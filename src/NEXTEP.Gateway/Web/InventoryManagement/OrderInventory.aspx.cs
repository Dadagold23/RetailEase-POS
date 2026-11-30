using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using Telerik.Web.UI;
using System.Text;

namespace NEXTEP.Gateway.Web.InventoryManagement
{
    public partial class OrderInventory : BasePage
    {
        private const string ORDER_INVENTORY_TABLE = "OrderInventoryTable";
     
        #region Event Handlers

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["LocationMasterId"] == null)
                {
                    SetLocationMaster(Resources.NotificationMessages.Vendor_LocationNotAvailable, Resources.NotificationMessages.Vendor_LocationNotAvailable);
                }

                ViewState[ORDER_INVENTORY_TABLE] = InventoryManager.InitializeOrderInventory();
                
                grdOrderInventory.DataSource = ViewState[ORDER_INVENTORY_TABLE];
                grdOrderInventory.DataBind();
                
                // No action on this page until inventory actions are set.
                if (InventoryAction.GetAllActions(CompanyId).Tables[0].Rows.Count <= 0)
                {
                    AddNotificationError("No Inventory Actions have been set yet.");
                    btnAddOrderInventory.Enabled = false;
                    btnGeneratePurchaseOrders.Enabled = false;
                }
                btnGeneratePurchaseOrders.Enabled = false;
            }
        }

        public void dgtxtCost_TextChanged(Object sender, EventArgs e)
        {
            try
            {
                //pull out the cost
                RadNumericTextBox txt = (RadNumericTextBox)sender;
                int rowIndex = ((GridDataItem)txt.NamingContainer).ItemIndex;
                System.Data.DataRow dr = ((System.Data.DataTable)ViewState[ORDER_INVENTORY_TABLE]).Rows[rowIndex];
                decimal cost;
                if (!decimal.TryParse(txt.Text, out cost))
                {
                    cost = 0m;
                }
                decimal quantity;
                if (!decimal.TryParse(dr["OrderQuantity"].ToString(), out quantity))
                {
                    quantity = 0m;
                }
                dr["Cost"] = cost;
                dr["CostForClassId"] = cost * quantity;
                RefreshScreen();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void RefreshScreen()
        {
            grdOrderInventory.DataSource = ViewState[ORDER_INVENTORY_TABLE];
            grdOrderInventory.DataBind();
        }

        public void dgtxtOrderQuantity_TextChanged(Object sender, EventArgs e)
        {
            try
            {
                RadNumericTextBox txt = (RadNumericTextBox)sender;
                int rowIndex = ((GridDataItem)txt.NamingContainer).ItemIndex;
                System.Data.DataRow dr = ((System.Data.DataTable)ViewState[ORDER_INVENTORY_TABLE]).Rows[rowIndex];
                decimal qty;
                if (!decimal.TryParse(txt.Text, out qty))
                {
                    qty = 0m;
                }
                decimal cost;
                if (!decimal.TryParse(dr["Cost"].ToString(), out cost))
                {
                    cost = 0m;
                }
                dr["OrderQuantity"] = qty;
                dr["CostForClassId"] = cost * qty;
                RefreshScreen();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void icpSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (e.Value.Length > 0)
            {
                txtOrderCost.Value = InventoryManager.GetLastInventoryCost(e.Value, CompanyId, CurrentLocation.LocationId);
                LoadVendorsForInventoryClass(e.Value);
                ddlVendors.Focus();

                PurchaseOrderItem poItem = new PurchaseOrderItem();
                poItem.CompanyId = CompanyId;
                poItem.LocationId = new Guid(LocationId);
                poItem.InventoryClassId = new Guid(e.Value);
                txtOrderQuantity.Value = poItem.GetMostRecentQuantity();
            }
            else
            {
                txtOrderCost.Value = 0.0;
                ddlVendors.Items.Clear();
                txtOrderQuantity.Value = 0;
            }
        }

        private void LoadVendorsForInventoryClass(string inventoryClassId)
        {
            ddlVendors.Items.Clear();
            SetLocationMaster(Resources.NotificationMessages.Vendor_LocationNotAvailable, Resources.NotificationMessages.Vendor_LocationNotAvailable);
            if(Session["LocationMasterId"] != null)
            {
                ddlVendors.DataSource = Vendor.GetVendorsForInventoryClass(this.CompanyId, Session["LocationMasterId"].ToString(), inventoryClassId);
                ddlVendors.DataBind();
            }
        }

        private bool CheckBusinessRules()
        {
            bool returnValue = true;

            if (icp.SelectedInventory == null)
            {
                AddNotificationError("Select an inventory class.");
                returnValue = false;
            }

            if (ddlVendors.SelectedItem == null)
            {
                AddNotificationError("Select a vendor.");
                returnValue = false;
            }

            return returnValue;
        }

        protected void btnAddOrderInventory_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    return;
                }

                if (CheckBusinessRules())
                {
                    DataTable rt = (DataTable)ViewState[ORDER_INVENTORY_TABLE];

                    decimal quantity;
                    if (!decimal.TryParse(txtOrderQuantity.Text, out quantity))
                    {
                        quantity = 0m;
                    }

                    decimal cost;
                    if (!decimal.TryParse(txtOrderCost.Text, out cost))
                    {
                        cost = 0m;
                    }

                    Vendor vendor = new Vendor(ddlVendors.SelectedValue, this.CompanyId);

                    if (InventoryManager.AddOrderInventory(rt, icp.SelectedInventory, vendor, quantity, cost))
                    {
                        txtOrderQuantity.Text = string.Empty;
                        txtOrderCost.Text = "0";
                        grdOrderInventory.DataSource = rt;
                        grdOrderInventory.DataBind();
                        if (btnGeneratePurchaseOrders.Enabled == false)
                        {
                            btnGeneratePurchaseOrders.Enabled = true;
                        }
                    }

                    icp.ClearInventoryClass();
                    ddlVendors.Items.Clear();
                    
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnGeneratePurchaseOrders_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsReadOnly)
                {
                    return;
                }

                List<Guid> createdPurchaseOrders = new List<Guid>();

                if(ViewState[ORDER_INVENTORY_TABLE] != null)
                {
                    DataTable orderInventory = (DataTable)ViewState[ORDER_INVENTORY_TABLE];
                    PurchaseOrder poManager = new PurchaseOrder();
                    createdPurchaseOrders = poManager.Create(this.CurrentLocation, orderInventory, new Guid(this.CurrentUser.UserId));
                }

                string purchaseOrders = string.Join(",", createdPurchaseOrders.ToArray());

                //Redirect to Purchase Order search screen.
                StringBuilder sb = new StringBuilder();
                sb.Append("~/Web/InventoryManagement/PurchaseOrders.aspx?PurchaseOrderIds=");
                sb.Append(purchaseOrders);

                Response.Redirect(sb.ToString() , false);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("~/Web/InventoryManagement/Menu.aspx", false);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        #endregion

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.PurchaseOrderManagement_Access; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            if (rights == Common.Enumerations.PermissionRights.ReadOnly)
            {
                btnGeneratePurchaseOrders.Visible = false;
                btnAddOrderInventory.Visible = false;
            }
        }

        #endregion

        #region Properties

        public bool AllowEdit
        {
            get
            {
                if (Session["AllowEdit"] != null)
                {
                    return (bool)Session["AllowEdit"];
                }
                
                return true;
            }
            set
            {
                Session["AllowEdit"] = value;
            }
        }

        #endregion

        #region Private Methods

        #endregion

        #region Private

        #endregion

    }
}
