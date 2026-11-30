using System;
using System.Collections.Generic;
using System.Web.UI;
using Telerik.Web.UI;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.InventoryManagement
{
    public partial class PurchaseOrderItemEditForm : NEXTEP.Gateway.WebControls.BaseUserControl
    {
        private object _dataItem = null;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += new System.EventHandler(this.PurchaseOrderItemEditForm_DataBinding);
            base.OnInit(e);
        }

        #endregion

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


        public Guid PurchaseOrderItemId
        {
            get
            {
                return Guid.Parse(ViewState["purchaseOrderItemId"].ToString());
            }
        }

        protected void icpSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (e.Value.Length > 0)
            {
                PurchaseOrderItem poItem = new PurchaseOrderItem();
                poItem.InventoryClassId = new Guid(e.Value);
                poItem.LocationId = new Guid(this.LocationId);
                poItem.CompanyId = this.CompanyId;

                txtOrderQuantity.Value = poItem.GetMostRecentQuantity();
                txtCost.Value = InventoryManager.GetLastInventoryCost(e.Value, CompanyId, CurrentLocation.LocationId);
                
                txtOrderQuantity.Focus();
                
            }
            else
            {
                txtCost.Value = 0.0;
                txtOrderQuantity.Value = 0;
            }
        }

        protected void PurchaseOrderItemEditForm_DataBinding(object sender, System.EventArgs e)
        {
            object purchaseOrderItemId = DataBinder.Eval(DataItem, "PurchaseOrderItemId");
            object inventoryClassId = DataBinder.Eval(DataItem, "InventoryClassId");
            object cost = DataBinder.Eval(DataItem, "Cost");
            object quantity = DataBinder.Eval(DataItem, "Quantity");

            if (inventoryClassId != DBNull.Value)
            {
                icpInventory.InventoryClassId = (Guid)inventoryClassId;
            }

            if (cost != DBNull.Value)
            {
                double costAfterCast;
                if(double.TryParse(cost.ToString(), out costAfterCast))
                {
                    txtCost.Value = costAfterCast;    
                }
            }

            if (quantity != DBNull.Value)
            {
                double quantityAfterCast;
                if (double.TryParse(quantity.ToString(), out quantityAfterCast))
                {
                    txtOrderQuantity.Value = quantityAfterCast;
                }
            }

            if (purchaseOrderItemId != DBNull.Value)
            {
                ViewState["purchaseOrderItemId"] = Guid.Parse(purchaseOrderItemId.ToString());
                btnSave.CommandName = "Update";
            }
            else
            {
                btnSave.CommandName = "PerformInsert";
            }
        }

        /// <summary>
        /// returns non empty if there is a validation error with the entry controls
        /// </summary>
        /// <returns></returns>
        public List<string> GetValidationError()
        {
            List<string> errors = new List<string>();
            if (Page.IsValid)
            {
                if (icpInventory.InventoryClassId == null)
                {
                    errors.Add("Inventory class is required.");
                }
            }
            else
            {
                errors.Add("invalid");
            }

            return errors;
        }

        public decimal Cost
        {
            get
            {
                decimal cost;
                if (!decimal.TryParse(txtCost.Text, out cost))
                {
                    cost = 0m;
                }
                return cost;
            }
        }

        public decimal Quantity
        {
            get
            {
                decimal quantity;
                if (!decimal.TryParse(txtOrderQuantity.Text, out quantity))
                {
                    quantity = 0m;
                }
                return quantity;
            }
        }

        public Guid InventoryClassId
        {
            get
            {
                return icpInventory.InventoryClassId.Value;
            }
        } 
    }
}