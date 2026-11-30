using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.Provider;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class Menu : BaseCompanyMaintPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Session["CustomerMaintenance_SecurityProfileId"] = null;
                Session["CustomerMaintenance_UserId"] = null;
                Session["CustomerMaintenance_UserName"] = null;
                Session["CustomerMaintenance_LocationId"] = null;

                if (!Page.IsPostBack)
                {
                    //set the current breadcrumb to the current company
                    Common.API.Company comp = new Company(Session["CustomerMaintenance_CompanyId"].ToString());
                    base.MasterPage.SetCurrentSiteMapNodeTitle(comp.Name);
                }

                if (((NextepRoleProvider)Roles.Provider).GetRightsForPermission(CurrentUser, Permissions.LicenseKeyMaintenance) != PermissionRights.None)
                {
                    licenseKeyMaintenanceMenuItem.Visible = true;
                }

                if (((NextepRoleProvider)Roles.Provider).GetRightsForPermission(CurrentUser, Permissions.LicenseKeyCreation) != PermissionRights.None)
                {
                    generateLicenseKeyMenuItem.Visible = true;
                }

                if (((NextepRoleProvider)Roles.Provider).GetRightsForPermission(CurrentUser, Permissions.MobileApp_AppView) != PermissionRights.None)
                {
                    mobileAppsMenuItem.Visible = true;
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                //from redirect
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private enum CompanyMaintenanceArea
        {
            Locations,
            Reports,
            Users,
            Settings,
            TrainingMaterials,
            CorporateItems,
            ThemeMaintenance,
            SecurityProfiles,
            SoftwareUpdates,
            LicenseKeyMaintenance,
            LicenseKeyGenerator,
            MobileApps
        }

        private void Navigate(CompanyMaintenanceArea area)
        {
            switch (area)
            {
                case CompanyMaintenanceArea.Locations:
                    Response.Redirect("~/Web/CustomerMaintenance/Locations.aspx");
                    break;
                case CompanyMaintenanceArea.Reports:
                    Response.Redirect("~/Web/CustomerMaintenance/Reports.aspx");
                    break;
                case CompanyMaintenanceArea.Settings:
                    Response.Redirect("~/Web/CustomerMaintenance/Settings.aspx");
                    break;
                case CompanyMaintenanceArea.Users:
                    Response.Redirect("~/Web/CustomerMaintenance/Users.aspx");
                    break;
                case CompanyMaintenanceArea.TrainingMaterials:
                    Response.Redirect("~/Web/CustomerMaintenance/TrainingMaterials.aspx");
                    break;
                case CompanyMaintenanceArea.CorporateItems:
                    Response.Redirect("~/Web/CustomerMaintenance/CorporateItems.aspx");
                    break;
                case CompanyMaintenanceArea.ThemeMaintenance:
                    Response.Redirect("~/Web/CustomerMaintenance/ThemeMaintenance.aspx");
                    break;
                case CompanyMaintenanceArea.SecurityProfiles:
                    Response.Redirect("~/Web/CustomerMaintenance/SecurityProfiles.aspx");
                    break;
                case CompanyMaintenanceArea.SoftwareUpdates:
                    Response.Redirect("~/Web/CustomerMaintenance/SoftwareUpdates.aspx");
                    break;
                case CompanyMaintenanceArea.LicenseKeyGenerator:
                    Response.Redirect("~/Web/CustomerMaintenance/LicenseKeyGenerator.aspx");
                    break;
                case CompanyMaintenanceArea.LicenseKeyMaintenance:
                    Response.Redirect("~/Web/CustomerMaintenance/LicenseKeyMaintenance.aspx");
                    break;
                case CompanyMaintenanceArea.MobileApps:
                    Response.Redirect("~/Web/CustomerMaintenance/MobileApps.aspx");
                    break;
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }

        protected void btnCompanyLocations_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.Locations);
        }

        protected void btnCompanyReports_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.Reports);
        }

        protected void btnCompanyUsers_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.Users);
        }

        protected void btnCompanySettings_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.Settings);
        }

        protected void lnkCompanyLocations_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.Locations);
        }

        protected void lnkCompanyReports_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.Reports);
        }

        protected void lnkCompanyUsers_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.Users);
        }

        protected void lnkCompanySettings_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.Settings);
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.TrainingMaterials);
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.TrainingMaterials);
        }

        protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.CorporateItems);
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.CorporateItems);
        }

        protected void lnkThemeMaintenance_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.ThemeMaintenance );
        }

        protected void btnThemeMaint_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.ThemeMaintenance);
        }

        protected void lnkSecurityprofiles_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.SecurityProfiles);
        }

        protected void btnSecurityprofiles_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.SecurityProfiles);
        }

        protected void lnkSoftwareUpdates_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.SoftwareUpdates);
        }

        protected void btnSoftwareUpdates_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.SoftwareUpdates);
        }

        protected void lnkGenerateLicenseKeys_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.LicenseKeyGenerator);
        }

        protected void btnGenerateLicenseKeys_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.LicenseKeyGenerator);
        }

        protected void lnkLicenseKeyMaintenance_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.LicenseKeyMaintenance);
        }

        protected void btnLicenseKeyMaintenance_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.LicenseKeyMaintenance);
        }

        protected void btnMobileApps_Click(object sender, EventArgs e)
        {
            Navigate(CompanyMaintenanceArea.MobileApps);
        }

        protected void btnMobileApps_Click(object sender, ImageClickEventArgs e)
        {
            Navigate(CompanyMaintenanceArea.MobileApps);
        }
    }
}
