using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.PromotionManagement
{
    public partial class Coupons : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                BindCouponDefinitions();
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
            //disable and hide any controls that should not be accessible when read only
            if (this.IsReadOnly)
            {
                btnGenerate.Enabled = false;
                rgCouponDefs.MasterTableView.GetColumn("CopyCol").Visible = false;
                rgCouponDefs.MasterTableView.GetColumn("VoidCol").Visible = false;
            }
        }

        #endregion

        public void BindCouponDefinitions()
        {
            try
            {
                DataSet ds = Common.API.PromotionManagement.GetCouponDefinitionsForRevenueCenter(CurrentLocation);
                rgCouponDefs.DataSource = ds;
                rgCouponDefs.DataBind();
            }
			catch (Exception ex)
			{
                HandleException(ex);
            }
        }

        protected void rgCouponDefs_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                int couponDefId = 0;

                if (e.CommandArgument.ToString().Length > 0)
                {
                    couponDefId = Convert.ToInt32(e.CommandArgument);
                }

                switch (e.CommandName)
                {
                    case "Sort":
                    case "Page":
                        break;
                    case "Export":
                        ExportCSVFile(couponDefId);
                        break;
                    case "Copy":
                        Session["couponDefId"] = couponDefId;
                        Response.Redirect("~/Web/PromotionManagement/CouponGenerate.aspx");
                        break;
                    case "History":
                        Session["couponDefId"] = couponDefId;
                        Response.Redirect("~/Web/PromotionManagement/CouponHistory.aspx");
                        break;
                    case "Void":
                        Common.API.PromotionManagement.VoidCoupons(CurrentLocation, couponDefId);
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            Session["couponDefId"] = null;
            Response.Redirect("~/Web/PromotionManagement/CouponGenerate.aspx");
        }

        private void ExportCSVFile(int couponDefId)
        {
            DataSet ds = Common.API.PromotionManagement.GetCouponsForRevenueCenter(CurrentLocation, couponDefId);
            DataTable dt = ds.Tables[0];

            string csv = string.Empty;

            foreach (DataColumn column in dt.Columns)
            {
                //Add the Header row for CSV file.
                csv += column.ColumnName + ',';
            }

            //Add new line.
            csv += "\r\n";

            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn column in dt.Columns)
                {
                    //Add the Data rows.
                    csv += row[column.ColumnName].ToString().Replace(",", ";") + ',';
                }

                //Add new line.
                csv += "\r\n";
            }

            //Download the CSV file.
            Common.Utilities.HttpUtility.SendRawToClient(Response, "CouponExport.csv", "application/text", csv);

        }
    }
}