using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class LocationStatementOfWork : System.Web.UI.UserControl
    {
        private object _dataItem = null;

        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += new System.EventHandler(this.LocationStatementOfWork_DataBinding);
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


        public Guid LocationStatementOfWorkId
        {
            get
            {
                return Guid.Parse(ViewState["LocationStatementOfWorkId"].ToString());
            }
        }

        private void PopulateTerms()
        {
            ddlMynextepTerm.Items.Clear();
            ddlHardwareMaintTerm.Items.Clear();
            ddlOOTerm.Items.Clear();
            ddlSoftwareMaintTerm.Items.Clear();
            ddlSoftwareSubTerm.Items.Clear();


            DataTable terms = new DataTable();
            terms.Columns.Add("termname", typeof(string));
            terms.Columns.Add("term", typeof(string));

            terms.Rows.Add("12 Months", "12");
            terms.Rows.Add("36 Months", "36");
            terms.Rows.Add("60 Months", "60");

            ddlMynextepTerm.DataSource = terms;
            ddlHardwareMaintTerm.DataSource = terms;
            ddlOOTerm.DataSource = terms;
            ddlSoftwareMaintTerm.DataSource = terms;
            ddlSoftwareSubTerm.DataSource = terms;

            ddlMynextepTerm.DataBind();
            ddlHardwareMaintTerm.DataBind();
            ddlOOTerm.DataBind();
            ddlSoftwareMaintTerm.DataBind();
            ddlSoftwareSubTerm.DataBind();


        }


        protected void LocationStatementOfWork_DataBinding(object sender, System.EventArgs e)
        {
            object statementOfWork = DataBinder.Eval(DataItem, "StatementOfWork");

            PopulateTerms();

            if (statementOfWork != DBNull.Value)
            {
                Common.API.LocationStatementOfWork sow = new Common.API.LocationStatementOfWork((System.Data.DataRowView)DataItem);

                if (sow.StatementOfWork != null)
                {
                    txtSOW.Text = sow.StatementOfWork;
                }

                rdpDelivery.SelectedDate = sow.DeliveryDate;
                rdpHardwareExp.SelectedDate = sow.HardwareExpirationDate;
                rdpSoftExp.SelectedDate = sow.SoftwareExpirationDate;

                chkSoftwareExempt.Checked = sow.IsSoftwareExempt;

                rnMynextepFee.Value = (double?)sow.MynextepFee;
                rnHardwareMaintFee.Value = (double?)sow.HardwareMaintenanceFee;
                rnOOFee.Value = (double?)sow.OnlineOrderingFee;
                rnSoftwareMaintFee.Value = (double?)sow.SoftwareMaintenanceFee;
                rnSoftwareSubFee.Value = (double?)sow.SoftwareSubscriptionFee;

                ddlHardwareMaintTerm.SelectedValue = sow.HardwareMaintenanceTerm.ToString();
                ddlMynextepTerm.SelectedValue = sow.MynextepTerm.ToString();
                ddlOOTerm.SelectedValue = sow.OnlineOrderingTerm.ToString();
                ddlSoftwareMaintTerm.SelectedValue = sow.SoftwareMaintenanceTerm.ToString();
                ddlSoftwareSubTerm.SelectedValue = sow.SoftwareSubscriptionTerm.ToString();

                trSoftSub.Visible = ((Locations)Page).IsSubscription;

                txtNotes.Text = sow.Notes;

                ViewState["StatementOfWork"] = statementOfWork.ToString();
                btnSave.CommandName = "Update";
            }
            else
            {
                btnSave.CommandName = "PerformInsert";
            }
        }

        public string GetValidationError()
        {
            if (txtSOW.Text.Trim().Length == 0)
            {
                return "Statement of work is requried";
            }

            return string.Empty;
        }

        public Common.API.LocationStatementOfWork GetSOW()
        {
            Common.API.LocationStatementOfWork sow = new Common.API.LocationStatementOfWork();

            sow.StatementOfWork = txtSOW.Text;
            sow.DeliveryDate = rdpDelivery.SelectedDate;
            sow.HardwareExpirationDate = rdpHardwareExp.SelectedDate;
            sow.SoftwareExpirationDate = rdpSoftExp.SelectedDate;

            sow.IsSoftwareExempt = chkSoftwareExempt.Checked;

            sow.MynextepFee = (decimal?)rnMynextepFee.Value;
            sow.HardwareMaintenanceFee = (decimal?)rnHardwareMaintFee.Value;
            sow.OnlineOrderingFee = (decimal?)rnOOFee.Value;
            sow.SoftwareMaintenanceFee = (decimal?)rnSoftwareMaintFee.Value;
            sow.SoftwareSubscriptionFee = (decimal?)rnSoftwareSubFee.Value;

            sow.HardwareMaintenanceTerm = int.Parse(ddlHardwareMaintTerm.SelectedValue);
            sow.MynextepTerm = int.Parse(ddlMynextepTerm.SelectedValue);
            sow.OnlineOrderingTerm = int.Parse(ddlOOTerm.SelectedValue);
            sow.SoftwareMaintenanceTerm = int.Parse(ddlSoftwareMaintTerm.SelectedValue);
            sow.SoftwareSubscriptionTerm = int.Parse(ddlSoftwareSubTerm.SelectedValue);

            sow.Notes = txtNotes.Text;

            if (!((Locations)Page).IsSubscription)
            {
                sow.SoftwareSubscriptionFee = 0.0m;
                sow.SoftwareSubscriptionTerm = 12;
            }

            return sow;
        }

        protected void ddlSoftwareMaintTerm_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


    }
}