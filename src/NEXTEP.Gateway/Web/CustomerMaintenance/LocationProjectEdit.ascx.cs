using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class LocationProjectEdit : WebControls.BaseUserControl
    {
        private object _dataItem = null;

        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += new System.EventHandler(LocationProjectEdit_DataBinding);
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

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


        public int? LocationProjectId
        {
            get
            {
                int id;
                if (ViewState["LocationProjectId"] != null && int.TryParse(ViewState["LocationProjectId"].ToString(), out id))
                {
                    return id;
                }

                return null;
            }
            set
            {
                ViewState["LocationProjectId"] = value;
            }
        }

        private void PopulateDropdowns()
        {
            Common.API.Location.LocationProjectType.BindDropdown(ddlType);
            Common.API.Location.LocationProjectVertical.BindDropdown(ddlVertical);
            Common.API.Users.BindSalesRepsToDropdown(ddlSalesRep);
        }


        protected void LocationProjectEdit_DataBinding(object sender, System.EventArgs e)
        {
            object locationProjectIdObj = DataBinder.Eval(DataItem, "LocationProjectId");

            PopulateDropdowns();

            if (locationProjectIdObj != DBNull.Value)
            {
                LocationProjectId = int.Parse(locationProjectIdObj.ToString());
                Common.API.Location.LocationProject lp = Common.API.Location.LocationProject.GetById(LocationProjectId.Value);

                txtProjectId.Text = lp.ProjectId;
                ddlType.SelectedValue = lp.LocationProjectTypeId.ToString();
                txtDescription.Text = lp.Description;
                rdpClosedDate.SelectedDate = lp.ClosedDate;
                ddlVertical.SelectedValue = lp.LocationProjectVerticalId.ToString();
                ddlSalesRep.SelectedValue = lp.SalesRepUserId.ToString();
                txtOneTimeFee.Value = (double)lp.OneTimeFee;
                txtOneTimeDiscount.Value = (double)lp.OneTimeDiscount;
                txtAnnualFee.Value = (double)lp.AnnualFee;
                txtAnnualDiscount.Value = (double)lp.AnnualDiscount;
                txtCommission.Value = (double)lp.Commission;
                btnSave.CommandName = "Update";

                lblOneTimeSubtotal.Text = "$" + ((decimal)(lp.OneTimeFee - lp.OneTimeDiscount)).ToString("#,###,###,##0");
                lblAnnualSubtotal.Text = "$" + ((decimal)(lp.AnnualFee - lp.AnnualDiscount)).ToString("#,###,###,##0");
            }
            else
            {
                btnSave.CommandName = "PerformInsert";

                txtProjectId.Text = string.Empty;
                ddlType.SelectedIndex = 0;
                txtDescription.Text = string.Empty;
                rdpClosedDate.SelectedDate = DateTime.Now.Date;
                ddlVertical.SelectedIndex = 0;
                ddlSalesRep.SelectedIndex = 0;
                txtOneTimeFee.Value = null;
                txtOneTimeDiscount.Value = 0.0;
                txtAnnualFee.Value = null;
                txtAnnualDiscount.Value = 0.0;

                if (ddlSalesRep.Items.Count > 0)
                {
                    ddlSalesRep_SelectedIndexChanged(null, null);
                }

            }

            grdInvoices.DataSource = null;
            grdInvoices.Rebind();
        }

        public string GetValidationError()
        {
            if (txtProjectId.Text.Trim().Length == 0)
            {
                return "Project ID is required";
            }
            if (rdpClosedDate.SelectedDate == null)
            {
                return "Closed date is required";
            }
            if (ddlSalesRep.SelectedValue == string.Empty)
            {
                return "Sales rep is required";
            }
            if (txtOneTimeFee.Value == null)
            {
                return "One-Time fee is required";
            }
            if (txtAnnualFee.Value == null)
            {
                return "Annual fee is required";
            }
            if (txtCommission.Value == null)
            {
                return "Commission percent is required";
            }

            return string.Empty;
        }


        public void Save(string locationId)
        {
            Common.API.Location.LocationProject lp;

            if (LocationProjectId == null)
            {
                lp = new Common.API.Location.LocationProject();
            }
            else
            {
                lp = Common.API.Location.LocationProject.GetById(LocationProjectId.Value);
            }

            lp.LocationId = new Guid(locationId);
            lp.ProjectId = txtProjectId.Text;
            lp.LocationProjectTypeId = int.Parse(ddlType.SelectedValue);
            lp.Description = txtDescription.Text;

            lp.ClosedDate = rdpClosedDate.SelectedDate == null ? DateTime.Now.Date : rdpClosedDate.SelectedDate.Value;
            lp.LocationProjectVerticalId = int.Parse(ddlVertical.SelectedValue);
            lp.SalesRepUserId = new Guid(ddlSalesRep.SelectedValue);

            lp.OneTimeFee = txtOneTimeFee.Value == null ? 0m : (decimal)txtOneTimeFee.Value.Value;
            lp.OneTimeDiscount = txtOneTimeDiscount.Value == null ? 0m : (decimal)txtOneTimeDiscount.Value.Value;
            lp.AnnualFee = txtAnnualFee.Value == null ? 0m : (decimal)txtAnnualFee.Value.Value;
            lp.AnnualDiscount = txtAnnualDiscount.Value == null ? 0m : (decimal)txtAnnualDiscount.Value.Value;

            lp.Commission = txtCommission.Value == null ? 0m : (decimal)txtCommission.Value.Value;
            lp.Save();

            LocationProjectId = lp.LocationProjectId;
        }

        protected void ddlSalesRep_SelectedIndexChanged(object sender, EventArgs e)
        {
            //set  default commission for selected sales rep:
            Guid id = new Guid(ddlSalesRep.SelectedValue);
            Common.API.Users u = new Common.API.Users(id);
            txtCommission.Value = (double)u?.DefaultCommission;
        }

        protected void grdInvoices_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (LocationProjectId != null)
            {
                grdInvoices.DataSource = Common.API.Location.LocationProjectInvoice.GetInvoices(LocationProjectId.Value);
            }
            else
            {
                grdInvoices.DataSource = Common.API.Location.LocationProjectInvoice.GetInvoices(0);
            }
        }

        protected void grdInvoices_DeleteCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            LocationProjectInvoiceEdit userControl = null;
            if (e.Item is GridDataItem)
            {
                userControl = (LocationProjectInvoiceEdit)((GridDataItem)e.Item).EditFormItem.FindControl(GridEditFormItem.EditFormUserControlID);
            }
            else
            {
                userControl = (LocationProjectInvoiceEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);
            }

            if (userControl.LocationProjectInvoiceId != null)
            {
                Common.API.Location.LocationProjectInvoice.Delete(userControl.LocationProjectInvoiceId.Value);
            }

            grdInvoices.Rebind();
            e.Item.Edit = false;
        }

        protected void grdInvoices_InsertCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            SaveInvoice(e);
        }

        protected void grdInvoices_UpdateCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            SaveInvoice(e);
        }

        protected void grdInvoices_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

            if (e.CommandName == "InitInsert" && LocationProjectId == null)
            {
                string error = GetValidationError();
                if (string.IsNullOrEmpty(error))
                {
                    Save(((Locations)base.BasePage).SelectedLocationId);
                }
                else
                {
                    base.BasePage.AddNotificationError(error);
                    e.Canceled = true;
                }
            }

            if (grdInvoices.EditItems.Count > 0 && e.CommandName == "InitInsert")
            {
                e.Canceled = true;
            }
        }

        private void SaveInvoice(Telerik.Web.UI.GridCommandEventArgs e)
        {
            try
            {
                if (this.BasePage.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }

                GridEditableItem editedItem = e.Item as GridEditableItem;
                LocationProjectInvoiceEdit userControl = (LocationProjectInvoiceEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                string error = userControl.GetValidationError();
                if (error.Length > 0)
                {
                    BasePage.AddNotificationError(error);
                    e.Canceled = true;
                    return;
                }

                userControl.Save(LocationProjectId.Value);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void grdInvoices_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditFormInsertItem)
            {
                LocationProjectInvoiceEdit  userControl = (LocationProjectInvoiceEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);
                if (userControl != null && txtCommission.Value != null)
                {
                    userControl.Commission = (decimal)txtCommission.Value.Value;
                }
            }
            
        }


    }
}