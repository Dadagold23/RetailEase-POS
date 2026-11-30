using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.LocationMaintenance
{
    public partial class RevenueCenter : BasePage
    {
        private enum RevenueCenterManagementArea
        {
            Menus = 0,
            RevenueCenter,
            DrawerManagement,
            LogBook,
            MenuImages,
            Surveys
        }

        public override bool AllowLocationChange
        {
            get
            {
                return true;
            }
        }

        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get
            {
                //this doesn't matter because AllPermissionForView is being returned
                return Common.Enumerations.Permissions.LocationMaintenance_Access;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {

        }
        protected void btnRevenueCenter_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(RevenueCenterManagementArea.RevenueCenter);
        }

        protected void lnkRevenueCenter_Click(object sender, EventArgs e)
        {
            Navigate(RevenueCenterManagementArea.RevenueCenter);
        }

        protected void btnDrawerManagement_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(RevenueCenterManagementArea.DrawerManagement);
        }

        protected void lnkDrawerManagement_Click(object sender, EventArgs e)
        {
            Navigate(RevenueCenterManagementArea.DrawerManagement);
        }

        protected void btnLogBook_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(RevenueCenterManagementArea.LogBook);
        }

        protected void lnkLogBook_Click(object sender, EventArgs e)
        {
            Navigate(RevenueCenterManagementArea.LogBook);
        }

        protected void btnMenuImages_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(RevenueCenterManagementArea.MenuImages);
        }

        protected void lnkMenuImages_Click(object sender, EventArgs e)
        {
            Navigate(RevenueCenterManagementArea.MenuImages);
        }

        protected void btnSurveys_Click(object sender, EventArgs e)
        {
            Navigate(RevenueCenterManagementArea.Surveys);
        }

        private void Navigate(RevenueCenterManagementArea area)
        {
            switch (area)
            {
                case RevenueCenterManagementArea.Menus:
                    Response.Redirect("~/Web/MenuManagement/Menus.aspx");
                    break;
                case RevenueCenterManagementArea.RevenueCenter:
                    Response.Redirect("~/Web/LocationMaintenance/LocationMaintenance.aspx");
                    break;
                case RevenueCenterManagementArea.DrawerManagement:
                    Response.Redirect("~/Web/LocationMaintenance/DrawerManagement.aspx");
                    break;
                case RevenueCenterManagementArea.LogBook:
                    Response.Redirect("~/Web/LocationMaintenance/LogBook.aspx");
                    break;
                case RevenueCenterManagementArea.MenuImages:
                    Response.Redirect("~/Web/LocationMaintenance/MenuImagesManagement.aspx");
                    break;
                case RevenueCenterManagementArea.Surveys:
                    Response.Redirect("~/Web/LocationMaintenance/SurveysManagement.aspx");
                    break;
                default:
                    Response.Redirect("~/Web/MenuManagement/Menus.aspx");
                    break;
            }
        }
    }
}