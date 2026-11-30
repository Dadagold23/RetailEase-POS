using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Web.PromotionManagement
{
    public partial class CouponGenerate : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCouponTypes();

                if (Session["couponDefId"] != null)
                {
                    int couponCopyId = Convert.ToInt32(Session["couponDefId"]);

                    BindExistingCouponDefinition(couponCopyId);
                }
                else
                {
                    txtCouponCount.Text = "1";
                }
            }
        }

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Promotions_Promotions; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //no read only view so move along...
        }

        #endregion

        /// <summary>
        /// fill the dropdown with the available coupon types
        /// </summary>
        public void BindCouponTypes()
        {
            try
            {
                DataSet ds = Common.API.PromotionManagement.GetCouponTypes(CurrentLocation);
                ddlType.DataSource = ds;
                ddlType.DataTextField = "Description";
                ddlType.DataValueField = "CouponTypeId";
                ddlType.DataBind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        /// <summary>
        /// fill the fields with previously saved coupon data
        /// </summary>
        public void BindExistingCouponDefinition(int couponDefId)
        {
            try
            {
                DataSet ds = Common.API.PromotionManagement.GetCouponDefinitionById(CurrentLocation, couponDefId);

                if (ds.Tables[0].Rows.Count != 0)
                {
                    foreach(DataRow dr in ds.Tables[0].Rows)
                    {
                        txtName.Text = dr["Name"].ToString();
                        ddlType.SelectedValue = dr["Type"].ToString();
                        SetCouponType((CouponDeductionType)Enum.Parse(typeof(CouponDeductionType), ddlType.SelectedValue.ToString()));
                        txtAmount.Text = dr["Amount"].ToString();
                        txtExpirationDate.SelectedDate = Convert.ToDateTime(dr["ExpirationDate"]);
                        txtCouponCount.Text = dr["Count"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        /// <summary>
        /// save the new coupon definition and generate the specified number of coupons
        /// </summary>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string name = string.Empty;
                int type = 0;
                int count = 0;
                decimal amount = 0;
                DateTime expiration;

                name = txtName.Text;
                type = Convert.ToInt32(ddlType.SelectedValue);
                expiration = Convert.ToDateTime(txtExpirationDate.SelectedDate);
                count = Convert.ToInt32(txtCouponCount.Text);
                amount = Convert.ToDecimal(txtAmount.Text);

                Common.API.PromotionManagement.SaveCouponDefinition(name, type, count, amount, expiration, CurrentLocation, CurrentUser.UserId);
                Response.Redirect("~/Web/PromotionManagement/Coupons.aspx");
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/PromotionManagement/Coupons.aspx");
        }

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetCouponType((CouponDeductionType)Enum.Parse(typeof(CouponDeductionType), ddlType.SelectedValue.ToString()));
        }

        /// <summary>
        /// fill the textbox with descriptive text
        /// </summary>
        private void SetCouponType(CouponDeductionType type)
        {
            switch (type)
            {
                case CouponDeductionType.Percentage:
                    txtAmount.Type = Telerik.Web.UI.NumericType.Percent;
                    txtAmount.EmptyMessage = "Enter percentage";
                    break;
                default:
                    txtAmount.Type = Telerik.Web.UI.NumericType.Currency;
                    txtAmount.EmptyMessage = "Enter dollar amount";
                    break;
            }
        }
    }
}