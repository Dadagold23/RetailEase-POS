using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace NEXTEP.Gateway.Web.InventoryManagement
{
    public partial class InventoryException : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUnits();

                ddlReason.DataSource = Common.API.InventoryReason.GetAllInventoryReasons(CurrentLocation, Common.API.InventoryReasons.Exception);
                ddlReason.DataBind();

                ViewState["ResetReasonIndex"] = ddlReason.Items.Count;
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.InventoryManagement_InventoryResetException) == Common.Enumerations.PermissionRights.Full)
                {
                    DataTable dt = Common.API.InventoryReason.GetAllInventoryReasons(CurrentLocation, Common.API.InventoryReasons.Reset);
                    foreach(DataRow dr in dt.Rows)
                    {
                        ddlReason.Items.Add(new ListItem(dr["Description"].ToString(), dr["InventoryReasonId"].ToString()));
                    }
                }

                if (ddlReason.Items.Count > 0)
                {
                    ddlReason.SelectedIndex = 0;
                    ShowProperControls();
                }
            }

            icp.SelectedIndexChanged += new Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventHandler(icp_SelectedIndexChanged);
        }

        void icp_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BindUnits();
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {

            get { return Common.Enumerations.Permissions.InventoryManagement_Access; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            btnOK.Visible = (rights == Common.Enumerations.PermissionRights.Full);
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            //commit exception to database. 
            WriteException();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //do something? refresh or go back to the main menu?
            RedirectBackToDefault();
        }

        private void RedirectBackToDefault()
        {
            Response.Redirect("~/Web/InventoryManagement/Menu.aspx");
        }

        private void WriteException()
        {
            if (IsReadOnly) return; //sanity

            try
            {
                Page.Validate();
                if (!Page.IsValid)
                {
                    return;
                }

                Common.API.InventoryClass ic = icp.SelectedInventory;

                decimal? useQuantity = null;
                decimal? newReceiveQty = null;
                decimal? newReceiveCost = null;
                bool isReset = IsReset;
                if (isReset)
                {
                    newReceiveQty = (decimal)txtAmount.Value.Value;
                    newReceiveCost = (decimal)txtTotalCost.Value.Value;
                    ConvertToUseAmount(ref newReceiveQty);
                }
                else
                {
                    useQuantity = (decimal)txtAmount.Value.Value;
                    ConvertToUseAmount(ref useQuantity);
                }

                //nothing to do on 0...
                if ((!isReset && (useQuantity == null || useQuantity.Value == 0m ))
                    ||
                    (isReset && newReceiveQty == null)
                    )
                {
                    RedirectBackToDefault();
                }

                int reason = int.Parse(ddlReason.SelectedValue);
                if (Common.API.InventoryManager.InventoryException(icp.SelectedInventory, CurrentLocation, CurrentUser, useQuantity, reason, newReceiveQty, newReceiveCost))
                {
                    RedirectBackToDefault();
                }
                else
                {
                    AddNotificationError("Inventory Exception not created. ensure that this inventory has been received at least once.");
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void ConvertToUseAmount(ref decimal? amount)
        {
            Common.API.InventoryClass ic = icp.SelectedInventory;

            if (ddlUnit.SelectedItem.Text == ic.ReceiveUnitName)
            {
                amount = amount * ic.LocationSubRatio * ic.LocationUseRatio;
            }
            else if (ddlUnit.SelectedItem.Text == ic.SubUnitName)
            {
                amount = amount * ic.LocationUseRatio;
            }
        }

        private void BindUnits()
        {
            ddlUnit.Items.Clear();
            btnOK.Enabled = false;

            Common.API.InventoryClass ic = icp.SelectedInventory;
            if (ic != null)
            {
                if (ic.ReceiveUnitName.Length > 0)
                {
                    ddlUnit.Items.Add(ic.ReceiveUnitName);
                }
                if (ic.SubUnitName.Length > 0)
                {
                    ddlUnit.Items.Add(ic.SubUnitName);
                }
                if (ic.UseUnitName.Length > 0)
                {
                    ddlUnit.Items.Add(ic.UseUnitName);
                }

                btnOK.Enabled = (ddlUnit.Items.Count > 0);
            }
            else
            {
                ddlUnit.Items.Add("none");
            }
        }

        protected void cvInventoryClass_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = (icp.SelectedInventory != null);
        }

        protected void ddlReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowProperControls();
        }

        private bool IsReset
        {
            get
            {
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.InventoryManagement_InventoryResetException) == Common.Enumerations.PermissionRights.Full)
                {
                    int resetIndex = (int)ViewState["ResetReasonIndex"];
                    return (ddlReason.SelectedIndex >= resetIndex);
                }

                return false;
            }
        }

        private void ShowProperControls()
        {
            if (IsReset)
            {
                rowNewCost.Visible = true;
                lblAmount.Visible = false;
                lblNewAmount.Visible = true;
                lblResetWarning.Visible = true;
            }
            else
            {
                rowNewCost.Visible = false;
                lblAmount.Visible = true;
                lblNewAmount.Visible = false;
                lblResetWarning.Visible = false;
            }
        }
    }
}