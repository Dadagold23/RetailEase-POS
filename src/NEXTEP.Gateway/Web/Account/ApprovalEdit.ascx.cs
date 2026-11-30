using NEXTEP.Gateway.WebControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.Web.Account
{
    public partial class ApprovalEdit : BaseUserControl
    {
        private object _dataItem = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblApprovalType.Text = $"{BasePage.RevenueCenterLabeltext} Access";
                Label2.Text = $"Requested {BasePage.RevenueCenterLabeltext}:";
            }
        }

        override protected void OnInit(EventArgs e)
        {
            this.DataBinding += new System.EventHandler(this.ApprovalEdit_DataBinding);
            base.OnInit(e);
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

        protected void ApprovalEdit_DataBinding(object sender, System.EventArgs e)
        {
            ViewState["ApprovalId"] = DataBinder.Eval(DataItem, "ApprovalId");

            if (!Common.API.Approval.IsCompanyDomainByApprovalId((Guid)DataBinder.Eval(DataItem, "ApprovalId")))
            {
                imgWarning.Visible = true;
            }

            string userFullName = DataBinder.Eval(DataItem, "UserFullName").ToString();
            string userName = DataBinder.Eval(DataItem, "UserName").ToString();
            string locationString = DataBinder.Eval(DataItem, "LocationString").ToString();
            string initiatedBy = DataBinder.Eval(DataItem, "InitiatedBy").ToString();
            string company = DataBinder.Eval(DataItem, "Company").ToString();
            object reason = DataBinder.Eval(DataItem, "Reason");
            Common.API.Approval.ApprovalResult result = (Common.API.Approval.ApprovalResult)Convert.ToInt32(DataBinder.Eval(DataItem, "Result"));

            lblUser.Text = userFullName + "<BR />" + userName;
            lblLocation.Text = locationString;

            switch (result)
            {
                case Common.API.Approval.ApprovalResult.Approved:
                case Common.API.Approval.ApprovalResult.Cancelled:
                case Common.API.Approval.ApprovalResult.Denied:
                    btnApprove.Visible = false;
                    btnDeny.Visible = false;
                    txtReason.Enabled = false;
                    break;
                case Common.API.Approval.ApprovalResult.Pending:
                    btnApprove.Visible = true;
                    btnDeny.Visible = true;
                    txtReason.Enabled = true;
                    break;
            }

            if (NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().IsNEXTEPUser)
            {
                trCustomer.Visible = true;
                trInitiated.Visible = true;

                lblCustomer.Text = company;
                lblInitiatedBy.Text = initiatedBy;
            }
            else
            {
                trCustomer.Visible = false;
                trInitiated.Visible = false;
            }
        }

        /// <summary>
        /// returns non empty if there is a validation error with the entry controls
        /// </summary>
        /// <returns></returns>
        public string GetValidationError()
        {
            if (Page.IsValid)
            {
                
            }
            else
            {
                return "invalid";
            }


            return string.Empty;
        }


        public string Reason
        {
            get
            {
                return txtReason.Text;
            }
        }

        public Guid ApprovalId
        {
            get
            {
                return Guid.Parse(ViewState["ApprovalId"].ToString());
            }
        }
    }
}