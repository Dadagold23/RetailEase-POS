using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.Web.PromotionManagement
{
    public partial class CouponHistory : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["couponDefId"] != null)
                {
                    int couponCopyId = Convert.ToInt32(Session["couponDefId"]);

                    BindCouponHistory(couponCopyId);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Promotions_Promotions; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
        }

        #endregion

        public void BindCouponHistory(int couponDefId)
        {
            try
            {
                DataSet ds = Common.API.PromotionManagement.GetCouponHistory(CurrentLocation, couponDefId);
                rgCouponHistory.DataSource = ds;
                rgCouponHistory.DataBind();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    lblName.Text = "NAME: " + dr["Name"].ToString();
                    if (Convert.ToInt16(dr["Type"]) == 1)
                    {
                        lblAmount.Text = "AMOUNT: " + string.Format("${0:#.00}", Convert.ToDecimal(dr["Amount"]));
                    }
                    else
                    {
                        lblAmount.Text = "AMOUNT: " + string.Format("{0:P2}", Convert.ToDecimal(dr["Amount"]) / 100);
                        
                    }

                    lblExpiration.Text = "EXPIRATION DATE: " + Convert.ToDateTime(dr["ExpirationDate"]).ToShortDateString();
                }

            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }
    }
}