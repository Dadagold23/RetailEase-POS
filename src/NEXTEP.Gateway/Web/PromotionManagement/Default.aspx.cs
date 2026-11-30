using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Web.MenuManagement;

namespace NEXTEP.Gateway.Web.PromotionManagement
{
    public partial class Menu : BasePage
    {

        private enum PromotionManagementArea
        {
            Promotions = 0,
            Discounts = 1,
            Coupons = 2
        }


        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

        #region Event Handlers

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Common.API.Users.SetLastModule(User.Identity.Name, "PromotionManagement");
            }

        }

        private void DoLoadLocation()
        {

            if (CurrentLocation.IsPreview && CurrentUser.Company.CompanyIdentifier != "NEX")
            {
                //don't allow edit on preview locations for nex customers
                AddNotificationMsg(Resources.NotificationMessages.Location_NA_Title, Resources.NotificationMessages.Location_NA_LocationIsPreview);
            }
            else
            {
                //if this location is not allowed then show error
                Common.API.Locations.LocationMenuStatus status = CurrentLocation.GetLocationMenuStatus();
                CurrentMenuValues.LoadUpMenu(CurrentCompany, LocationId, null, false, status.MenuSaveExists);
            }
        }

        public override void CompanyChanged()
        {
            CurrentMenuValues.ClearCurrentMenus();
            DoLoadLocation();
        }

        public override void LocationChanged()
        {
            CurrentMenuValues.ClearCurrentMenus();
            DoLoadLocation();
        }

        protected void btnDiscounts_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(PromotionManagementArea.Discounts);
        }

        protected void btnPromotions_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(PromotionManagementArea.Promotions);
        }

        
        #endregion

        #region BasePage Methods Implementation

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Promotions_Access; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //no read only view so move along...
        }

        #endregion

        private void Navigate(PromotionManagementArea area)
        {
            if (Session["Promotion_Location"] == null || (Locations)Session["Promotion_Location"] != CurrentLocation)
            {
                Session["promotionsXML"] = null;
                Session["Promotion_Promotion"] = null;
                Session["promotionEditId"] = null;
                Session["Promotion_PromotionItems"] = null;
                Session["Promotion_ItemList"] = null;
                Session["Discount_ItemList"] = null;
                Session["Discount_DiscountedItems"] = null;
                Session["Discount_Discount"] = null;
                Session["discountsXML"] = null;
                Session["discountEditId"] = null;
                Session["couponDefId"] = null;
            }
            Session["Promotion_Location"] = CurrentLocation;
            try
            {
                switch (area)
                {
                    case PromotionManagementArea.Discounts:
                        Response.Redirect("~/Web/PromotionManagement/Discounts.aspx");
                        break;
                    case PromotionManagementArea.Promotions:
                        Response.Redirect("~/Web/PromotionManagement/Promotions.aspx");
                        break;
                    case PromotionManagementArea.Coupons:
                        Response.Redirect("~/Web/PromotionManagement/Coupons.aspx");
                        break;
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
        }

        protected void lnkPromotions_Click(object sender, EventArgs e)
        {
            Navigate(PromotionManagementArea.Promotions);
        }

        protected void lnkDiscounts_Click(object sender, EventArgs e)
        {
            Navigate(PromotionManagementArea.Discounts);
        }

        protected void lnkCoupons_Click(object sender, EventArgs e)
        {
            Navigate(PromotionManagementArea.Coupons);
        }

        protected void btnCoupons_Click(object sender, ImageClickEventArgs e)
        {

        }
    }
}
