using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class LocationProjectInvoiceEdit : WebControls.BaseUserControl
    {
        private object _dataItem = null;

        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += new System.EventHandler(this.LocationProjectInvoiceEdit_DataBinding);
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


        public int? LocationProjectInvoiceId
        {
            get
            {
                int id;
                if (ViewState["LocationProjectInvoiceId"] != null && int.TryParse(ViewState["LocationProjectInvoiceId"].ToString(), out id))
                {
                    return id;
                }

                return null;
            }
            set
            {
                ViewState["LocationProjectInvoiceId"] = value;
            }
        }

        public decimal Commission
        {
            get
            {
                decimal c = 0m;
                if (ViewState["Commission"] != null)
                {
                    decimal.TryParse(ViewState["Commission"].ToString(), out c);
                }
                return c;
            }
            set
            {
                ViewState["Commission"] = value;
            }
        }

        private int? LocationProjectId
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

        protected void LocationProjectInvoiceEdit_DataBinding(object sender, System.EventArgs e)
        {
            object locationProjectInvoiceIdObj = DataBinder.Eval(DataItem, "LocationProjectInvoiceId");

            Common.API.Location.LocationProjectInvoice lpi = null;

            if (locationProjectInvoiceIdObj != null && locationProjectInvoiceIdObj != DBNull.Value)
            {
                int locationProjectInvoiceId = int.Parse(locationProjectInvoiceIdObj.ToString());
                lpi = Common.API.Location.LocationProjectInvoice.GetById(locationProjectInvoiceId);
            }
            LoadInvioce(lpi);
        }

        public void LoadInvioce(Common.API.Location.LocationProjectInvoice lpi)
        {
            if (lpi != null)
            {
                if (lpi.LocationId != null)
                {
                    Common.API.Locations loc = Common.API.Locations.GetLocation(lpi.LocationId.ToString());
                    lblPopupTitle.Text = $"Invoice for Revenue Center: {loc.LocationIdentifier} - {loc.Name}";
                }
                LocationProjectId = lpi.LocationProjectId;
                txtAmount.Value = (double)lpi.Amount;
                txtCommisionPaid.SelectedDate = lpi.CommissionPaidDate;
                txtCommissionPercent.Value = (double)lpi.CommissionPercent;
                txtInvoiceDate.SelectedDate = lpi.InvoiceDate;
                txtNumber.Text = lpi.Number;
                txtPaidDate.SelectedDate = lpi.PaidDate;
                if (lpi.CommissionAmount != null)
                {
                    lblCommissionAmount.Text = "$" + lpi.CommissionAmount.Value.ToString("###,###,##0.00");
                }
                else
                {
                    lblCommissionAmount.Text = "$0.00";
                }

                ViewState["LocationProjectInvoiceId"] = lpi.LocationProjectInvoiceId;
                btnSave.CommandName = "Update";
            }
            else
            {
                btnSave.CommandName = "PerformInsert";

                txtAmount.Value = null;
                txtCommisionPaid.SelectedDate = null; 
                txtCommissionPercent.Value = (double)Commission;
                txtInvoiceDate.SelectedDate = null;
                txtNumber.Text = string.Empty;
                txtPaidDate.SelectedDate = null; 
                lblCommissionAmount.Text = "$0.00";
            }
        }

        public string GetValidationError()
        {
            if (txtAmount.Value == null)
            {
                return "Invoice amount is required";
            }
            if (txtCommissionPercent.Value == null)
            {
                return "Commission % is required";
            }

            return string.Empty;
        }

        public void Save(int locationProjectId)
        {
            Common.API.Location.LocationProjectInvoice lpi;

            if (LocationProjectInvoiceId == null)
            {
                lpi = new Common.API.Location.LocationProjectInvoice();
            }
            else
            {
                lpi = Common.API.Location.LocationProjectInvoice.GetById(LocationProjectInvoiceId.Value);
            }

            lpi.LocationProjectId = locationProjectId;
            lpi.InvoiceDate = txtInvoiceDate.SelectedDate;
            lpi.Number = txtNumber.Text;
            lpi.PaidDate = txtPaidDate.SelectedDate;

            lpi.Amount = txtAmount.Value == null ? 0m : (decimal)txtAmount.Value.Value;
            lpi.CommissionPercent = (decimal?)txtCommissionPercent.Value;
            lpi.CommissionPaidDate = txtCommisionPaid.SelectedDate;
            if (lpi.CommissionPercent != null)
            {
                lpi.CommissionAmount = (lpi.CommissionPercent.Value * lpi.Amount) / 100.0m;
            }
            else
            {
                lpi.CommissionAmount = 0m;
            }

            lpi.Save();
        }

        public void SetSalesAdminMode()
        {
            lnkDelete.Visible = false;
            btnSave.Click += BtnSave_Click;
            btnSave.CommandName = string.Empty;
            btnCancel.Click += BtnCancel_Click;
            btnCancel.CommandName = string.Empty;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string msg = GetValidationError();
            if (msg.Length > 0)
            {
                BasePage.AddNotificationError(msg);
                return;
            }

            try
            {
                Save(LocationProjectId.Value);
                BasePage.AddNotificationMsg("Save Complete", "Invoice " + txtNumber.Text + " saved");
                this.Visible = false;
            }
            catch (Exception ex)
            {
                base.BasePage.HandleException(ex);
            }
        }
    }
}