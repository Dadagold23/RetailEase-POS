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
    public partial class SalesRepQuotaEdit : WebControls.BaseUserControl
    {
        private object _dataItem = null;

        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += new System.EventHandler(SalesRepQuotaEdit_DataBinding);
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


        public int? UserSalesQuotaId
        {
            get
            {
                int id;
                if (ViewState["UserSalesQuotaId"] != null && int.TryParse(ViewState["UserSalesQuotaId"].ToString(), out id))
                {
                    return id;
                }

                return null;
            }
            set
            {
                ViewState["UserSalesQuotaId"] = value;
            }
        }

        protected void SalesRepQuotaEdit_DataBinding(object sender, System.EventArgs e)
        {
            object userSalesQuotaIdObj = DataBinder.Eval(DataItem, "UserSalesQuotaId");

        
            if (userSalesQuotaIdObj != DBNull.Value)
            {
                UserSalesQuotaId = int.Parse(userSalesQuotaIdObj.ToString());
                Common.API.UserSalesQuota usq = Common.API.UserSalesQuota.GetById(UserSalesQuotaId.Value);

                txtJan.Value = (double)usq.January;
                txtFeb.Value = (double)usq.February;
                txtMar.Value = (double)usq.March;
                txtApr.Value = (double)usq.April;
                txtMay.Value = (double)usq.May;
                txtJun.Value = (double)usq.June;
                txtJuly.Value = (double)usq.July;
                txtAug.Value = (double)usq.August;
                txtSept.Value = (double)usq.September;
                txtOct.Value = (double)usq.October;
                txtNov.Value = (double)usq.November;
                txtDec.Value = (double)usq.December;

                radYear.Value = usq.Year;
                radYear.Enabled = false;
                btnSave.CommandName = "Update";

                lblTotalQuota.Text = "$" + usq.TotalQuota().ToString("###,###,###,##0");
            }
            else
            {
                btnSave.CommandName = "PerformInsert";

                radYear.Value = DateTime.Now.Year;
                radYear.Enabled = true;

                txtJan.Value = 0;
                txtFeb.Value = 0;
                txtMar.Value = 0;
                txtApr.Value = 0;
                txtMay.Value = 0;
                txtJun.Value = 0;
                txtJuly.Value = 0;
                txtAug.Value = 0;
                txtSept.Value = 0;
                txtOct.Value = 0;
                txtNov.Value = 0;
                txtDec.Value = 0;
            }
        }

        public string GetValidationError()
        {
            //todo: any validation? 
            return string.Empty;
        }


        public void Save(Guid userId)
        {
            Common.API.UserSalesQuota usq;

            if (UserSalesQuotaId == null)
            {
                usq = new Common.API.UserSalesQuota();
                usq.UserId = userId;
            }
            else
            {
                usq = Common.API.UserSalesQuota.GetById(UserSalesQuotaId.Value);
            }

            usq.Year = radYear.Value == null ? DateTime.Now.Year : (int)radYear.Value.Value;
            usq.January = txtJan.Value == null ? 0m : (decimal)txtJan.Value.Value;
            usq.February = txtFeb.Value == null ? 0m : (decimal)txtFeb.Value.Value;
            usq.March = txtMar.Value == null ? 0m : (decimal)txtMar.Value.Value;
            usq.April = txtApr.Value == null ? 0m : (decimal)txtApr.Value.Value;
            usq.May = txtMay.Value == null ? 0m : (decimal)txtMay.Value.Value;
            usq.June = txtJun.Value == null ? 0m : (decimal)txtJun.Value.Value;
            usq.July = txtJuly.Value == null ? 0m : (decimal)txtJuly.Value.Value;
            usq.August = txtAug.Value == null ? 0m : (decimal)txtAug.Value.Value;
            usq.September = txtSept.Value == null ? 0m : (decimal)txtSept.Value.Value;
            usq.October = txtOct.Value == null ? 0m : (decimal)txtOct.Value.Value;
            usq.November = txtNov.Value == null ? 0m : (decimal)txtNov.Value.Value;
            usq.December = txtDec.Value == null ? 0m : (decimal)txtDec.Value.Value;

            usq.Save();

            UserSalesQuotaId = usq.UserSalesQuotaId;
        }
    }
}