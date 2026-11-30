using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;
using System.Xml;
using System.Data;

namespace NEXTEP.Gateway.Web.SystemManagement
{
	public partial class SystemSettings : BasePage
	{
		public override bool AllowCompanyChange
		{
			get
			{
				return false;
			}
		}


		protected void Page_Load(object sender, EventArgs e)
		{
            if (Request.Browser.Type.Contains("InternetExplorer11")) // replace with your check
            {
                nsmframe.Visible = false;
                IEWarning.Visible = true;
            }
            else
            {
                Common.API.Configuration config = new Common.API.Configuration(ConfigurationFileType.TMProfile, CurrentLocation);
                XmlDocument tmprofile = config.Get();

                if (tmprofile.DocumentElement == null)
                {
                    AddNotificationError("Server Profile Does Not Exist!");
                    nsmframe.Visible = false;
                }


                if (Request.Cookies["customerid"] == null)
                {
                    Response.Cookies.Add(new HttpCookie("customerid", CurrentCompany.CompanyId));
                }
                else if (Request.Cookies["customerid"].Value != CurrentCompany.CompanyId)
                {
                    Response.Cookies["customerid"].Value = CurrentCompany.CompanyId;
                }

                if (Request.Cookies["customer"] == null)
                {
                    Response.Cookies.Add(new HttpCookie("customer", CurrentCompany.CompanyIdentifier));
                }
                else if (Request.Cookies["customer"].Value != CurrentCompany.CompanyIdentifier)
                {
                    Response.Cookies["customer"].Value = CurrentCompany.CompanyIdentifier;
                }

                if (Request.Cookies["ServerLocationid"] == null)
                {
                    Response.Cookies.Add(new HttpCookie("ServerLocationid", CurrentLocation.LocationId));
                }
                else if (Request.Cookies["ServerLocationid"].Value != CurrentLocation.LocationId)
                {
                    Response.Cookies["ServerLocationid"].Value = CurrentLocation.LocationId;
                }

                if (Request.Cookies["ServerLocation"] == null)
                {
                    Response.Cookies.Add(new HttpCookie("ServerLocation", CurrentLocation.LocationIdentifier));
                }
                else if (Request.Cookies["ServerLocation"].Value != CurrentLocation.LocationIdentifier)
                {
                    Response.Cookies["ServerLocation"].Value = CurrentLocation.LocationIdentifier;
                }

                //set database type
                if (Modules.GetDataBaseType(CurrentCompany.CompanyId) == Modules.DataBaseType.Kiosk)
                {
                    Response.Cookies.Add(new HttpCookie("DBType", "Foundation"));
                }
                else
                {
                    Response.Cookies.Add(new HttpCookie("DBType", "Deli"));
                }

                if (CurrentUser.GetRights(Common.Enumerations.Permissions.SystemManagement_Access) == Common.Enumerations.PermissionRights.Full)
                {
                    Response.Cookies.Add(new HttpCookie("isSysMg", "true"));
                }
                else
                {
                    Response.Cookies.Add(new HttpCookie("isSysMg", "false"));
                }

                DataSet galt = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalType.Search(CurrentCompany.CompanyIdentifier, null, null, CurrentUser);
            }
		}
		
		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.SystemManagement_Access; }
		}
		
		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{

		}
	}
}