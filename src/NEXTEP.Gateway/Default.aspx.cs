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
using NEXTEP.Gateway;
using NEXTEP.Gateway.Common.API;
using System.Web.Services;
using System.Web.Script.Services;

namespace NEXTEP.Gateway
{
    public partial class Default : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["error"] != null)
            {
                string errorText = String.Empty;
                switch (Request.QueryString["error"].ToString())
                {
                    case "noactivelocations":
                        errorText = "";
                        break;
                    case "unabletouploadfile":
                        errorText = "Unable to upload media, please contact support.";
                        break;
                    default:
                        errorText = "A critical error has occurred, please try again later.";
                        break;
                }
                this.lblError.Text = errorText;
            }
            else
            {
                string lastUrl = string.Empty;
                string fileName = Server.MapPath("~") + @"\web\CustomPages\CustomPages.xml";

                // Check to see if there is a CustomPages.xml file.  If there
                // is then we need to load it and see if the selected page
                // has a custom page.
                if (System.IO.File.Exists(fileName) == true)
                {
                    try
                    {
                        string Name = Common.API.Users.GetLastModule(User.Identity.Name.ToUpper().Replace(" ", ""));
                        
                        DataSet ds = new DataSet();
                        ds.ReadXml(fileName);

                        foreach (DataRow dr in ds.Tables["CustomPage"].Select("CompanyIdentifier = '" +
                            CurrentCompany.CompanyIdentifier + "' and TargetName = '" + Name + "'"))
                        {
                            lastUrl = "~/web" + dr["OverridePage"].ToString();
                        }
                    }
                    catch (Exception)
                    {
                        // Do nothing something was not setup correctly or there is no override page so 
                        // we will allow it to continue with the normal code.
                    }
                }

                if (lastUrl != string.Empty)
                {
                    Response.Redirect(lastUrl);
                }
                else
                {
                    switch (Common.API.Users.GetLastModule(User.Identity.Name))
                    {
                        case "CustomerMaintenance":
                            Response.Redirect("~/Web/CustomerMaintenance/Default.aspx");
                            break;
                        case "Reporting":
                            Response.Redirect("~/Web/Reporting/Default.aspx");
                            break;
                        case "Dashboard":
                            Response.Redirect("~/Web/WebDashboard/Default.aspx");
                            break;
                        case "MediaManagement":
                            Response.Redirect("~/Web/MediaManagement/Default.aspx");
                            break;
                        case "OrderManagement":
                            Response.Redirect("~/Web/OrderManagement/Default.aspx");
                            break;
                        case "PriceManagement":
                            Response.Redirect("~/Web/PriceManagement/Items.aspx");
                            break;
                        case "MenuManagement":
                            Response.Redirect("~/Web/MenuManagement/Menu.aspx");
                            break;
                        case "Diagnostics":
                            Response.Redirect("~/Web/Diagnostics/Default.aspx");
                            break;
                        case "TrainingMaterials":
                            Response.Redirect("~/Web/TrainingMaterials/TrainingMaterials.aspx");
                            break;
                        case "SystemManagement":
                            Response.Redirect("~/Web/SystemManagement/Menu.aspx");
                            break;
                        case "Support":
                            Response.Redirect("~/Web/Support/Default.aspx");
                            break;
                        case "LaborManagement":
                            Response.Redirect("~/Web/LaborManagement/Menu.aspx");
                            break;
                        case "InventoryManagement":
                            Response.Redirect(  "~/Web/InventoryManagement/Menu.aspx");
                            break;
                        case "ComingSoon":
                            Response.Redirect("~/Web/MenuManagement/Preview/PreviewLocations.aspx");
                            break;
                        case "LocationMaintenance":
                            Response.Redirect("~/Web/LocationMaintenance/LocationMaintenance.aspx");
                            break;
                        case "CustomerManagement":
                            Response.Redirect("~/Web/CustomerManagement/CustomerManagement.aspx");
                            break;
                        case "AccountManagement":
                            Response.Redirect("~/Web/AccountManagement/Menu.aspx");
                            break;
                        case "mySystem":
                            Response.Redirect("~/Web/mySystem/Default.aspx");
                            break;
						case "myLogBook":
							Response.Redirect("~/Web/LocationMaintenance/logbook.aspx");
							break;
						case "SalesAdmin":
                            Response.Redirect("~/Web/CustomerMaintenance/Sales/SalesAdmin.aspx");
                            break;
                        case "SalesDashboard":
                            Response.Redirect("~/Web/CustomerMaintenance/Sales/SalesDashboard.aspx");
                            break;
                        case "SoftwareUpdates":
                            Response.Redirect("~/Web/SoftwareUpdatesManagement/Default.aspx");
                            break;
                        case "LocationMenuImages":
                            Response.Redirect("~/Web/LocationMaintenance/MenuImagesManagement.aspx");
                            break;
                        case "LocationSavedSurveys":
                            Response.Redirect("~/Web/LocationMaintenance/SurveysManagement.aspx");
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        [WebMethod(true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string HasEditPermissions()
        {
            try
            {
                if (Users.GetCurrentLoggedInUser().GetRights(Common.Enumerations.Permissions.SysMgt_ShowSavePayment_Access) != Common.Enumerations.PermissionRights.None)
                {
                    return "true";
                }

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            return "false";
        }
        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.None; }
        }
    }
}
