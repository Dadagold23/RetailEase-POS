using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using System.Data;
using Telerik.Web.UI;
using System.Collections;
namespace NEXTEP.Gateway.Web.InventoryManagement
{
    public partial class InventoryClasses : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindInventoryClasses();

                SelectedInventoryClassId = null;
            }

            lblError.Text = string.Empty;
        }


        public Guid? SelectedInventoryClassId
        {
            get
            {
                if (ViewState["SelectedInventoryClassId"] != null && ViewState["SelectedInventoryClassId"].ToString().Length > 0)
                {
                    return new Guid(ViewState["SelectedInventoryClassId"].ToString());
                }

                return null;
            }
            set
            {
                ViewState["SelectedInventoryClassId"] = value;
            }
        }

        public string SelectedInventoryName
        {
            get
            {
                if (ViewState["SelectedInventoryName"] != null && ViewState["SelectedInventoryName"].ToString().Length > 0)
                {
                    return ViewState["SelectedInventoryName"].ToString();
                }

                return null;
            }
            set
            {
                ViewState["SelectedInventoryName"] = value;
            }
        }

        

        protected void btnDetail_Click(object sender, EventArgs e)
        {
            HandleTab(tabDetails);
        }

        protected void btnAlternates_Click(object sender, EventArgs e)
        {
            HandleTab(tabAlternates);
            AlternatesGrid.Visible = true;
            AlternatesGrid.Rebind();
            txtAlternateValue.Focus();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            InventoryClassAlternate ica = new InventoryClassAlternate(SelectedInventoryClassId.Value, CompanyId);
            ica.InventoryClassAlternateId = new Guid();
            if (txtAlternateValue.Text != null)
            {
                ica.InventoryClassAlternateValue = txtAlternateValue.Text;
            }
            if (txtAlternateDescription.Text != null)
            {
                ica.InventoryClassAlternateDescription = txtAlternateDescription.Text;
            }
            if (ProcessSave(ica))
            {
                AlternatesGrid.Rebind();
                txtAlternateValue.Text = string.Empty;
                txtAlternateDescription.Text = string.Empty;
            }
            txtAlternateValue.Focus();
            btnHistory.Visible = false;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindInventoryClasses();
        }

        protected void btnAddInventoryClass_Click(object sender, EventArgs e)
        {
            // Clean form.
            ShowEditor(null);

        }

        protected void rgInventoryClasses_ItemCommand(object sender, GridCommandEventArgs e)
        {
            string inventoryClassId = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "ShowEd":
                    ShowEditor(inventoryClassId);
                    break;
                case "Remove":
                    RemoveItem(inventoryClassId);
                    break;
            }
        }

        protected void btnSaveInventoryClass_Click(object sender, EventArgs e)
        {
            if (SaveInventoryClass())
            {
                ShowList();
            }
        }

        protected void btnCancelInventoryClass_Click(object sender, EventArgs e)
        {
            ShowList();
        }

        protected void ddlReceiveUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            InventoryUnit iunit = null;
            // Update lblSubRatio AND lblThresoldUnit texts.
            if (ddlSubUnit.SelectedValue != "0")
            {
                iunit = GetInventoryUnit(ddlSubUnit.SelectedValue);
                lblSubRatio.Text = string.Format("<b>{0}</b> Per <b>{1}</b>", iunit.Plural, ddlReceiveUnit.Items[ddlReceiveUnit.SelectedIndex]);
            }

            iunit = GetInventoryUnit(ddlReceiveUnit.SelectedValue);
            lblThresoldUnit.Text = string.Format("<b>{0}</>", iunit.Plural);
            EnableOverrides();
        }

        protected void ddlSubUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Update lblSubRatio AND lblUseRatio texts.
            DropDownList ddlSender = (DropDownList)sender;
            if (ddlSender.SelectedValue != "0")
            {
                InventoryUnit iunit = GetInventoryUnit(ddlSender.SelectedValue);
                lblSubRatio.Text = string.Format("<b>{0}</b> Per <b>{1}</b>", iunit.Plural, ddlReceiveUnit.Items[ddlReceiveUnit.SelectedIndex]);
                lblSubRatio.Visible = true;
                txtSubRatio.Visible = true;
            }
            else
            {
                lblSubRatio.Text = string.Empty;
                lblSubRatio.Visible = false;
                txtSubRatio.Visible = false;
            }
            if (ddlUseUnit.SelectedValue != "0")
            {
                InventoryUnit iunit = GetInventoryUnit(ddlUseUnit.SelectedValue);
                if (ddlSender.SelectedValue == "0")
                {
                    lblUseRatio.Text = string.Format("<b>{0}</b> Per <b>{1}</b>", iunit.Plural, ddlReceiveUnit.Items[ddlReceiveUnit.SelectedIndex]);
                }
                else
                {
                    lblUseRatio.Text = string.Format("<b>{0}</b> Per <b>{1}</b>", iunit.Plural, ddlSender.Items[ddlSender.SelectedIndex]);
                }
            }

            EnableOverrides();
        }

        protected void ddlUseUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Update lblUseRatio text.
            DropDownList ddlSender = (DropDownList)sender;
            if (ddlSender.SelectedValue != "0")
            {
                InventoryUnit iunit = GetInventoryUnit(ddlSender.SelectedValue);
                if (ddlSubUnit.SelectedValue == "0")
                {
                    lblUseRatio.Text = string.Format("<b>{0}</b> Per <b>{1}</b>", iunit.Plural, ddlReceiveUnit.Items[ddlReceiveUnit.SelectedIndex]);
                }
                else
                {
                    lblUseRatio.Text = string.Format("<b>{0}</b> Per <b>{1}</b>", iunit.Plural, ddlSubUnit.Items[ddlSubUnit.SelectedIndex]);
                }
                lblUseRatio.Visible = true;
                txtUseRatio.Visible = true;
            }
            else
            {
                lblUseRatio.Text = string.Empty;
                lblUseRatio.Visible = false;
                txtUseRatio.Visible = false;
            }

            EnableOverrides();
        }


        private bool ValidDecimalPlaces(decimal valueToCheck)
        {
            string value = valueToCheck.ToString();
            if (value.Contains(".") && value.Substring(value.IndexOf(".")).Length > 3)
            {
                return false;
            }
            else
            {
                return true;
            }

        }

        protected void cvrSubRatio_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (ddlSubUnit.SelectedValue == "0")
                return;

            string error = GetRatioError(txtSubRatio, "Sub Ratio");
            if (error != null)
            {
                args.IsValid = false;
                cvrSubRatio.ErrorMessage = error;

            }
        }

        protected void cvrUseRatio_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (ddlUseUnit.SelectedValue == "0")
                return;

            string error = GetRatioError(txtUseRatio, "Use Ratio");
            if (error != null)
            {
                args.IsValid = false;
                cvrUseRatio.ErrorMessage = error;
            }
        }

        protected void cvrSubRatioOverride_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (ddlSubUnit.SelectedValue == "0")
                return;

            string error = GetRatioError(txtSubRatioOverride, "Sub Ratio Override");
            if (error != null)
            {
                args.IsValid = false;
                cvrSubRatioOverride.ErrorMessage = error;

            }
        }

        protected void cvrUseRatioOverride_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (ddlUseUnit.SelectedValue == "0")
                return;

            string error = GetRatioError(txtUseRatioOverride, "Use Ratio Override");
            if (error != null)
            {
                args.IsValid = false;
                cvrUseRatioOverride.ErrorMessage = error;
            }
        }

        protected string GetRatioError(TextBox ratioBox, string name)
        {
            decimal result = 0;

            string errorMessage = null;

            if (ratioBox.Text == string.Empty)
            {
                errorMessage = name + " must be provided.";
                ratioBox.Focus();
            }
            else if (!decimal.TryParse(ratioBox.Text, out result))
            {
                errorMessage = name + " has incorrect format.";
                ratioBox.Focus();
            }
            else if (result < 1)
            {
                errorMessage = name + " must be 1 or greater.";
                ratioBox.Focus();
            }
            else if (!ValidDecimalPlaces(result))
            {
                errorMessage = name + " may only have two decimal places.";
                ratioBox.Focus();
            }

            return errorMessage;
        }

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.InventoryManagement_Access; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            if (!HasFullInventoryClassRights || rights == Common.Enumerations.PermissionRights.ReadOnly)
            {
                btnAddInventoryClass.Visible = false;
                btnAdd.Visible = false;

                txtProductId.Enabled = false;
                txtName.Enabled = false;
                ddlReceiveUnit.Enabled = false;
                ddlSubUnit.Enabled = false;
                ddlUseUnit.Enabled = false;
                txtShrinkageFactor.Enabled = false;
                txtSubRatio.Enabled = false;
                txtUseRatio.Enabled = false;
                chkIsActive.Enabled = false;
            }

            if (rights == Common.Enumerations.PermissionRights.ReadOnly)
            {
                btnAddInventoryClass.Visible = false;
                btnSaveInventoryClass.Visible = false;
                btnAdd.Visible = false;
                icap.ReadOnly = true;
            }

        }

        #endregion

        private void BindInventoryClasses()
        {
            rgInventoryClasses.DataSource = InventoryClass.GetAllInventoryClasses(base.CompanyId, base.CurrentLocation.LocationIdentifier, chkIncludeInactive.Checked, txtSearch.Text, 2000, null);
            rgInventoryClasses.DataBind();
        }

        protected void AlternatesGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (SelectedInventoryClassId != null)
            {
                AlternatesGrid.DataSource = InventoryClassAlternate.GetAllInventoryClassAlternates(SelectedInventoryClassId.Value, CompanyId);
            }
        }

        protected void AlternatesGrid_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == RadGrid.UpdateCommandName)
                {
                    if (e.Item is GridEditFormItem)
                    {
                        GridEditableItem item = e.Item as GridEditableItem;
                        Guid inventoryClassAlternateID = new Guid(item.GetDataKeyValue("InventoryClassAlternateId").ToString());

                        TextBox txtAlternateValue =
                            (TextBox)item.FindControl("txtAlternateValue");
                        TextBox txtAlternateDescription =
                            (TextBox)item.FindControl("txtAlternateDescription");

                        InventoryClassAlternate ica = new InventoryClassAlternate(SelectedInventoryClassId.Value, CompanyId);
                        ica.InventoryClassAlternateId = inventoryClassAlternateID;
                        if (txtAlternateValue.Text != null)
                        {
                            ica.InventoryClassAlternateValue = txtAlternateValue.Text;
                        }
                        if (txtAlternateDescription.Text != null)
                        {
                            ica.InventoryClassAlternateDescription = txtAlternateDescription.Text;
                        }
                        ProcessSave(ica, e);

                    }
                }
            }

            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }
        }

        private bool ProcessSave(InventoryClassAlternate ica, GridCommandEventArgs e = null)
        {
            InventoryClassAlternate.SaveResults results = ica.Save();

            if (results != InventoryClassAlternate.SaveResults.Success)
            {

                switch (results)
                {
                    case InventoryClassAlternate.SaveResults.AlternateRequired:
                        AddNotificationError("Alternate value is required.");
                        break;

                    case InventoryClassAlternate.SaveResults.DuplicateAlternate:
                        AddNotificationError("The alternate value already exists.");
                        break;

                    case InventoryClassAlternate.SaveResults.Fail_Other:
                        AddNotificationError("Save failed.");
                        break;

                    default:
                        AddNotificationError("Error saving alternate.");
                        break;
                }
                if (e != null)
                {
                    e.Canceled = true;
                }
                return false;
            }
            return true;
        }

        protected void AlternatesGrid_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                GridEditableItem item = e.Item as GridEditableItem;
                Hashtable values = new Hashtable();
                item.ExtractValues(values);
                InventoryClassAlternate ica = new InventoryClassAlternate(SelectedInventoryClassId.Value, CompanyId);
                if (values["InventoryClassAlternateValue"] != null)
                {
                    ica.InventoryClassAlternateValue = values["InventoryClassAlternateValue"].ToString();
                }
                if (values["InventoryClassAlternateDescription"] != null)
                {
                    ica.InventoryClassAlternateDescription = values["InventoryClassAlternateDescription"].ToString();
                }
                ProcessSave(ica, e);

            }
            catch (Exception ex)
            {
                {
                    e.Canceled = true;
                    AddNotificationError(ex.ToString());
                }
            }
        }

        protected void AlternatesGrid_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                Guid inventoryClassAlternateID = new Guid((e.Item as GridDataItem).GetDataKeyValue("InventoryClassAlternateId").ToString());
                InventoryClassAlternate.DeleteInventoryClassAlternate(inventoryClassAlternateID, CompanyId);
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                AddNotificationError(ex.ToString());
            }

        }

        protected void AlternatesGrid_CancelCommand(object sender, GridCommandEventArgs e)
        {
            btnDetail.Enabled = true;
            btnAlternateIds.Enabled = true;

        }


        private void ShowEditor(string inventoryClassId)
        {
            lblPageError.Text = string.Empty;
            pnlList.Visible = false;
            pnlEditParent.Visible = true;
            tabDetails.Visible = true;

            BindInventoryUnits();

            ResetEditorLayoutAndContent();

            if (inventoryClassId == null)
            {
                lblQtyTitle.Visible = false;
                lblQtyValue.Visible = false;
                lblReservedQtyTitle.Visible = false;
                lblReservedQtyValue.Visible = false;
                btnAlternateIds.Enabled = false;
                btnHistory.Visible = false;

                txtSubRatioOverride.Enabled = true;
                txtUseRatioOverride.Enabled = true;
                ddlReceiveUnit.Enabled = true;
                ddlUseUnit.Enabled = true;
                ddlSubUnit.Enabled = true;
                txtUseRatio.Enabled = true;
                txtSubRatio.Enabled = true;
            }
            else
            {
                txtEnd.SelectedDate = DateTime.Now.Date;
                txtStart.SelectedDate = DateTime.Now.Date.AddDays(-14);

                btnHistory.Visible = true;
                btnAlternateIds.Enabled = true;
                lblQtyTitle.Visible = true;
                lblQtyValue.Visible = true;
                lblReservedQtyTitle.Visible = true;
                lblReservedQtyValue.Visible = true;

                SelectedInventoryClassId = new Guid(inventoryClassId);
                
                // Load the inventory class data.
                InventoryClass inventory = new InventoryClass(new Guid(inventoryClassId), base.CurrentLocation);
                txtName.Text = inventory.Name;
                SelectedInventoryName = inventory.Name;
                txtProductId.Text = inventory.ProductId;
                ddlReceiveUnit.SelectedValue = inventory.ReceiveUnitId.ToString();
                ddlSubUnit.SelectedValue = inventory.SubUnitId > 0 ? inventory.SubUnitId.ToString() : "0";
                ddlUseUnit.SelectedValue = inventory.UseUnitId > 0 ? inventory.UseUnitId.ToString() : "0";
                txtSubRatio.Text = inventory.ClassSubRatio.ToString("#.00");
                txtUseRatio.Text = inventory.ClassUseRatio.ToString("#.00");
                txtShrinkageFactor.Text = inventory.ShrinkageFactor > 0 ? inventory.ShrinkageFactor.ToString("#.00") : "0.00";
                txtOrderThreshold.Text = inventory.InventoryLocation.OrderThreshold > 0 ? inventory.InventoryLocation.OrderThreshold.ToString("#.00") : "0.00";

                lblThresoldUnit.Text = ddlReceiveUnit.Items[ddlReceiveUnit.SelectedIndex].Text;

                chkIsActive.Checked = inventory.IsActive;
                
                InventoryUnit iunit = null;

                
                if (ddlReceiveUnit.SelectedItem != null)
                {
                    iunit = GetInventoryUnit(ddlReceiveUnit.SelectedValue);
                    lblQtyValue.Text = inventory.InventoryLocation.ReceivedUnitsQuantity.ToString("###,###,###.00") + " " + iunit.Plural;
                }
                else
                {
                    lblQtyValue.Text = "0.00";
                }

                if (ddlReceiveUnit.SelectedItem != null)
                {
                    iunit = GetInventoryUnit(ddlReceiveUnit.SelectedValue);
                    lblReservedQtyValue.Text = inventory.InventoryLocation.ReservedUnitsQuantity.ToString("###,###,###.00") + " " + iunit.Plural;
                }
                else
                {
                    lblReservedQtyValue.Text = "0.00";
                }
                if (inventory.SubUnitId > 0)
                {
                    iunit = GetInventoryUnit(ddlSubUnit.SelectedValue);
                    lblSubRatio.Text = string.Format("<b>{0}</b> Per <b>{1}</b>", iunit.Plural, ddlReceiveUnit.Items[ddlReceiveUnit.SelectedIndex]);
                    lblSubRatio.Visible = true;
                    txtSubRatio.Visible = true;
                }
                if (inventory.UseUnitId > 0)
                {
                    iunit = GetInventoryUnit(ddlUseUnit.SelectedValue);
                    if (inventory.SubUnitId > 0)
                    {
                        lblUseRatio.Text = string.Format("<b>{0}</b> Per <b>{1}</b>", iunit.Plural, ddlSubUnit.Items[ddlSubUnit.SelectedIndex]);
                    }
                    else
                    {
                        lblUseRatio.Text = string.Format("<b>{0}</b> Per <b>{1}</b>", iunit.Plural, ddlReceiveUnit.Items[ddlReceiveUnit.SelectedIndex]);
                    }
                    lblUseRatio.Visible = true;
                    txtUseRatio.Visible = true;
                }
                if (inventory.InventoryLocation.InventoryClassAreaId != null)
                {
                    icap.InventoryClassAreaId = inventory.InventoryLocation.InventoryClassAreaId.Value;
                }
                else
                {
                    icap.InventoryClassAreaId = Guid.Empty;
                }

                if (inventory.InventoryLocation.SubRatio != null)
                {
                    chkOverrideRatios.Checked = true;
                    txtSubRatioOverride.Text = inventory.InventoryLocation.SubRatio.Value.ToString("#.00");
                }

                if (inventory.InventoryLocation.UseRatio != null)
                {
                    chkOverrideRatios.Checked = true;
                    txtUseRatioOverride.Text = inventory.InventoryLocation.UseRatio.Value.ToString("#.00");
                }

                txtSubRatioOverride.Enabled = !inventory.InventoryLocation.HasReceives;
                txtUseRatioOverride.Enabled = !inventory.InventoryLocation.HasReceives;

                ddlReceiveUnit.Enabled = !inventory.HasReceives;
                ddlUseUnit.Enabled = !inventory.HasReceives;
                ddlSubUnit.Enabled = !inventory.HasReceives;
                txtUseRatio.Enabled = !inventory.HasReceives;
                txtSubRatio.Enabled = !inventory.HasReceives;
            }
            txtProductId.Focus();


            EnableOverrides();
            HandleTab(tabDetails);
            
        }

        private void BindInventoryUnits()
        {
            // Bind once.
            if (ddlReceiveUnit.Items.Count > 0 && ddlSubUnit.Items.Count > 1 && ddlUseUnit.Items.Count > 1)
                return;


            ddlReceiveUnit.DataSource = GetUnits();
            ddlSubUnit.DataSource = GetUnits();
            ddlUseUnit.DataSource = GetUnits();

            ddlReceiveUnit.DataBind();
            ddlSubUnit.DataBind();
            ddlUseUnit.DataBind();
        }

        DataTable _dsUnits = null;

        private DataTable GetUnits()
        {
            if (_dsUnits == null)
            {
                _dsUnits = InventoryUnit.GetUnitsByLocation(base.CompanyId, base.CurrentLocation.LocationIdentifier).Tables[0];
            }

            return _dsUnits;
        }

        private InventoryUnit GetInventoryUnit(string inventoryUnitId)
        {
            DataTable dt = GetUnits();
            DataView dv = dt.DefaultView;
            dv.RowFilter = "InventoryUnitId = " + inventoryUnitId;

            if (dv.Count > 0)
            {
                return new InventoryUnit(dv[0]);
            }

            return null;
        }

        private void ResetEditorLayoutAndContent()
        {
            lblError.Text = string.Empty;
            txtName.Text = string.Empty;
            txtProductId.Text = string.Empty;
            if (ddlReceiveUnit.Items.Count > 0)
            {
                ddlReceiveUnit.SelectedIndex = 0;
                InventoryUnit iunit = GetInventoryUnit(ddlReceiveUnit.SelectedValue);
                lblThresoldUnit.Text = string.Format("<b>{0}</>", iunit.Plural);
            }
            else
            {
                lblError.Text = "No Units were set for this Revenue Center.";
                lblThresoldUnit.Text = string.Empty;
            }
            ddlSubUnit.SelectedValue = "0";
            ddlUseUnit.SelectedValue = "0";
            txtSubRatio.Text = string.Empty;
            txtUseRatio.Text = string.Empty;
            txtShrinkageFactor.Text = "0.00";
            txtOrderThreshold.Text = "0";
            chkIsActive.Checked = true;
            //
            lblSubRatio.Visible = false;
            txtSubRatio.Visible = false;
            lblUseRatio.Visible = false;
            txtUseRatio.Visible = false;

            txtUseRatioOverride.Text = string.Empty;
            txtSubRatioOverride.Text = string.Empty;

            chkOverrideRatios.Checked = false;
            EnableOverrides();
        }

        private void RemoveItem(string inventoryClassId)
        {
            if (IsReadOnly)
            {
                return;
            }

            try
            {
                lblPageError.Text = string.Empty;
                Guid inventoryClassGuid = new Guid(inventoryClassId);
                InventoryClass.SQLResults result = InventoryClass.Delete(inventoryClassGuid, base.CompanyId);
                if (result == InventoryClass.SQLResults.DeleteFail_InventoryClassTiedToInventory)
                {
                    string productId = InventoryClass.GetProductId(inventoryClassGuid, base.CompanyId);
                    lblPageError.Text = string.Format("\"{0}\" is tied to an inventory storage and cannot be deleted.", productId);
                }

                // Bind regardless the selected inventory class could be removed.
                BindInventoryClasses();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private bool SaveInventoryClass()
        {
            // Sanity check to prevent bad save.
            if (IsReadOnly)
            {
                return false;
            }

            try
            {
                lblError.Text = string.Empty;
                Page.Validate();
                if (!Page.IsValid)
                {
                    return false;
                }
                if (ddlReceiveUnit.Items.Count <= 0)
                {
                    lblError.Text = "No Units were set for this Revenue Center.";
                    return false;
                }
                if (int.Parse(ddlSubUnit.SelectedValue) > 0 && int.Parse(ddlUseUnit.SelectedValue) == 0)
                {
                    lblError.Text = "Specify Use Unit instead of Sub Unit, OR specify also Sub Unit.";
                    return false;
                }

                InventoryClass inventory = null;

                if (SelectedInventoryClassId == null)
                {
                    // Add.
                    inventory = new InventoryClass(base.CurrentLocation);
                }
                else
                {
                    // Update.
                    inventory = new InventoryClass(SelectedInventoryClassId.Value, base.CurrentLocation);
                }

                // Set properties from controls values.
                inventory.ProductId = txtProductId.Text;
                inventory.Name = txtName.Text;
                inventory.ReceiveUnitId = int.Parse(ddlReceiveUnit.SelectedValue);
                inventory.SubUnitId = int.Parse(ddlSubUnit.SelectedValue);
                inventory.UseUnitId = int.Parse(ddlUseUnit.SelectedValue);
                inventory.ClassSubRatio = (inventory.SubUnitId > 0) ? decimal.Parse(txtSubRatio.Text) : 1;
                inventory.ClassUseRatio = (inventory.UseUnitId > 0) ? decimal.Parse(txtUseRatio.Text) : 1;
                inventory.ShrinkageFactor = txtShrinkageFactor.Text == string.Empty ? 0 : decimal.Parse(txtShrinkageFactor.Text);
                inventory.IsActive = chkIsActive.Checked;

                InventoryClass.SQLResults result = inventory.Save(new Guid(Session["LocationMasterId"].ToString()));
                if (result == InventoryClass.SQLResults.SaveFail_DuplicateProductNumber)
                {
                    lblError.Text = string.Format("The ID \"{0}\" is already assigned to another inventory class.", inventory.ProductId);
                    return false;
                }
                else if (result == InventoryClass.SQLResults.Fail_Other)
                {
                    lblError.Text = "Error On Save.";
                    return false;
                }
                else
                {
                    InventoryLocation il = inventory.InventoryLocation;
                    il.OrderThreshold = txtOrderThreshold.Text == string.Empty ? 0 : decimal.Parse(txtOrderThreshold.Text);
                    if (icap.InventoryClassAreaId != Guid.Empty)
                    {
                        il.InventoryClassAreaId = icap.InventoryClassAreaId;
                    }
                    else
                    {
                        il.InventoryClassAreaId = null;
                    }

                    il.SubRatio = null;
                    il.UseRatio = null;

                    //only save the overrides if checked
                    if (chkOverrideRatios.Checked)
                    {
                        if (inventory.SubUnitId > 0 && txtSubRatioOverride.Text.Length > 0)
                        {
                            il.SubRatio = decimal.Parse(txtSubRatioOverride.Text);
                        }
                        if (inventory.UseUnitId > 0 && txtUseRatioOverride.Text.Length > 0)
                        {
                            il.UseRatio = decimal.Parse(txtUseRatioOverride.Text);
                        }
                    }

                    return il.Update();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                lblError.Text = string.Format("Error On Save: {0}", ex.Message);
            }

            return false;
        }

        private void ShowList()
        {
            SelectedInventoryClassId = null;
            pnlList.Visible = true;
            pnlEditParent.Visible = false;
            BindInventoryClasses();
        }

        protected void HandleTab(Panel showTab)
        {
            lblTitle.Text = showTab.ID.Replace("tab", "");
            tabDetails.Visible = false;
            tabAlternates.Visible = false;
            tabHistory.Visible = false;
            showTab.Visible = true;
            if (showTab.ID == "tabAlternates")
            {
                lblTitle.Text = "Alternates";
            }
            else if (showTab.ID == "tabDetails")
            {
                lblTitle.Text = "Details";
                if (SelectedInventoryClassId == null)
                {
                    lblTitle.Text = "Add Inventory Class";
                }
            }
            else if (showTab.ID == "tabHistory")
            {
                lblTitle.Text = "History";
            }

            if (SelectedInventoryClassId != null)
            {
                lblTitle.Text = lblTitle.Text + " - " + SelectedInventoryName;
            }
        }

        protected void chkOverrideRatios_CheckedChanged(object sender, EventArgs e)
        {
            EnableOverrides();
        }

        private void EnableOverrides()
        {
            trSubRatio.Visible = chkOverrideRatios.Checked && txtSubRatio.Visible && (ddlSubUnit.SelectedIndex > 0);
            trUseRatio.Visible = chkOverrideRatios.Checked && txtUseRatio.Visible && (ddlUseUnit.SelectedIndex > 0);
            trCheckOverride.Visible = (ddlSubUnit.SelectedIndex > 0 || ddlUseUnit.SelectedIndex > 0);

            lblUseRatioOverride.Text = lblUseRatio.Text;
            lblSubRatioOverride.Text = lblSubRatio.Text;
        }

        public bool HasFullInventoryClassRights
        {
            get
            {
                return (CurrentUser.GetRights(Common.Enumerations.Permissions.InventoryManagement_InventoryClass) == Common.Enumerations.PermissionRights.Full);
            }
        }

        protected void AlternatesGrid_PreRender(object sender, EventArgs e)
        {
            if (!HasFullInventoryClassRights)
            {
                AlternatesGrid.Columns[3].Visible = false;
                AlternatesGrid.Columns[4].Visible = false;
            }
        }

        protected void btnHistory_Click(object sender, EventArgs e)
        {
            HandleTab(tabHistory);
            grdHistory.Rebind();
        }

        protected void grdHistory_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (ddlReceiveUnit.SelectedItem != null)
            {
                grdHistory.Columns.FindByUniqueName("RecQuantity").HeaderText = "Quantity<br />(" + ddlReceiveUnit.SelectedItem.Text + ")";
            }

            if (tabHistory.Visible && txtStart.SelectedDate != null && txtEnd.SelectedDate != null && SelectedInventoryClassId != null)
            {
                grdHistory.DataSource = InventoryLocation.SeachTransHistory(CurrentLocation, null, SelectedInventoryClassId.Value, txtStart.SelectedDate.Value, txtEnd.SelectedDate.Value.Date.AddDays(1));
            }
        }

        protected void grdHistory_ItemCommand(object sender, GridCommandEventArgs e)
        {

        }

        protected void btnSearchHistory_Click(object sender, EventArgs e)
        {
            grdHistory.Rebind();
        }

        protected void rgInventoryClasses_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            BindInventoryClasses();
        }
    }
}
