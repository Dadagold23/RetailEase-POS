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
using NEXTEP.Gateway.Common.Provider;
using NEXTEP.Gateway.Common.Enumerations;
using Telerik.Web.UI;
using System.Web.Services;
using System.Web.Script.Services;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
	public partial class UserRoles : BaseCompanyMaintPage
	{
        private enum BindingActions
        {
            None,
            GrantAll,
            DenyAll
        }

		private BindingActions _bindingAction = BindingActions.None;

		private static Guid SelectedSecurityProfileId
		{
			get
			{
				if (HttpContext.Current.Session["CustomerMaintenance_SecurityProfileId"] != null)
				{
                    return new Guid(HttpContext.Current.Session["CustomerMaintenance_SecurityProfileId"].ToString());
				}
				return Guid.Empty;
			}
		}

		private bool IsSelectedUserCurrentUser
		{
			get
			{
				if (CurrentUser.SecurityProfileId != null && SelectedSecurityProfileId != null)
				{
					return CurrentUser.SecurityProfileId == SelectedSecurityProfileId;
				}
				else
				{
					return false;
				}
			}
		}

		private bool IsNEXTEPUser()
		{
			bool nextepUser = false;

			if (FullUserSearch)
			{
				if(Session["FullUserSearchSelectedUser"] != null)
				{
					NEXTEP.Gateway.Common.API.Users user = (NEXTEP.Gateway.Common.API.Users)Session["FullUserSearchSelectedUser"];
					nextepUser = user.IsNEXTEPUser;
				}
			}
			else
			{
				nextepUser = (SelectedCompany != null && (SelectedCompany.CompanyIdentifier == "NEX" || SelectedCompany.CompanyIdentifier == "SIC"));
			}
			return nextepUser;
		}

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                RolesDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

                //check if the company is NEX, internal roles are only allowed for NEX users
                if (!IsNEXTEPUser())
                {
                    RolesDataSource.SelectCommand = @"SELECT [RoleId], [RoleName],[DisplayName], '' as Description FROM [Roles] WHERE IsInternal = 0 AND IsActive = 1 ORDER BY DisplayName ASC";
                }

                if (!Page.IsPostBack)
                {
                    Common.Provider.SecurityProfile sp = new SecurityProfile(SelectedSecurityProfileId);
                    base.MasterPage.SetCurrentSiteMapNodeTitle("Roles for Security Profile: " + sp.Name);
                    BindRoles();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

		private void PopulateUserRoles()
		{
			foreach(GridDataItem parentRow in dgRoles.Items)
			{

                if (parentRow.ChildItem == null)
                {
                    continue;
                }

                foreach (GridDataItem childRow in parentRow.ChildItem.NestedTableViews[0].Items)
                {
                    RadSlider radslider = (RadSlider)childRow["permission"].FindControl("sliderPermissions");

                    int AvailableRights = int.Parse(childRow.GetDataKeyValue("AvailableRights").ToString());

                    PermissionRights rights = PermissionRights.None;
                    Permissions permission = Permissions.None;
                    Enum.TryParse<Permissions>(childRow.GetDataKeyValue("PermissionId").ToString(), out permission);

                    switch (_bindingAction)
                    {
                        case BindingActions.DenyAll:
                            rights = PermissionRights.None;
                            RoleProvider.SetSecurityProfileRightsForPermission(SelectedSecurityProfileId, permission, rights);
                            break;
                        case BindingActions.GrantAll:
                            rights = PermissionRights.Full;
                            if (CanGrantPermission(permission))
                            {
                                RoleProvider.SetSecurityProfileRightsForPermission(SelectedSecurityProfileId, permission, rights);
                            }
                            else
                            {
                                rights = PermissionRights.None;
                            }
                            break;
                        case BindingActions.None:
                            rights = RoleProvider.GetSecurityProfileRightsForPermission(SelectedSecurityProfileId, permission);
                            break;
                    }

					if (AvailableRights == 1 || AvailableRights == 2)
					{
						if (radslider.Items.FindItemByValue("ReadOnly") == null)
						{
							radslider.Items.Add(new RadSliderItem("Read Only", "ReadOnly"));
						}
					}

					if (AvailableRights == 1 || AvailableRights == 0)
					{
						if (radslider.Items.FindItemByValue("Full") == null)
						{
							radslider.Items.Add(new RadSliderItem("Full", "Full"));
						}
					}

					

					switch (rights)
					{
						case PermissionRights.Full:
							radslider.SelectedIndex = 2;
							break;
						case PermissionRights.None:
							radslider.SelectedIndex = 0;
							break;
						case PermissionRights.ReadOnly:
							radslider.SelectedIndex = 1;
							break;
					}

                    if (IsReadOnly)
                    {
						radslider.Enabled = false;
                    }
                }
			}
		}
	  
		private void BindRoles()
		{
			RolesDataSource.DataBind();
		}

		protected void btnSearch_Click(object sender, EventArgs e)
		{
			ViewState["SearchFor"] = txtSearch.Text.Replace("'", "''");
			RolesDataSource.FilterExpression = "RoleName Like '%" + ViewState["SearchFor"].ToString() + "%'";
			RolesDataSource.DataBind();
		}

		protected void dgRoles_PreRender(object sender, EventArgs e)
		{
			try
			{
                //set the values on the radio buttons
				PopulateUserRoles();
			}
			catch (Exception ex)
			{
                base.HandleError(ex);
			}
		}


		protected void RolesDataSource_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
		{
			if (ViewState["SearchFor"] != null)
				RolesDataSource.FilterExpression = "RoleName Like '%" + ViewState["SearchFor"].ToString() + "%'";
		}


        protected override void SetControlsForPageRights(PermissionRights rights)
        {
            btnDenyAll.Visible = (rights != PermissionRights.ReadOnly || rights != PermissionRights.None);
            btnGrantAll.Visible = (rights != PermissionRights.ReadOnly || rights != PermissionRights.None);
        }

		protected void btnGrantAll_Click(object sender, EventArgs e)
		{
			_bindingAction = BindingActions.GrantAll;
			BindRoles();
		}

		protected void btnDenyAll_Click(object sender, EventArgs e)
		{
			if (!IsSelectedUserCurrentUser)
			{
				_bindingAction = BindingActions.DenyAll;
				BindRoles();
			}
		}

        protected void Permissions_PreRender(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        public bool CanGrantPermissionString(string permissionId)
        {
            Permissions perm = Permissions.None;
            Enum.TryParse<Permissions>(permissionId, out perm);
            return CanGrantPermission(perm);
        }

        // async web method to change the role permisions of the role for the user. 
        [WebMethod(true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static void ChangeRole(string permissionId, string rightsString)
        {
            try
            {
                PermissionRights rights = PermissionRights.None;
                NextepRoleProvider provider = (NextepRoleProvider)Roles.Provider;

                Permissions permission;
                Enum.TryParse<Permissions>(permissionId, out permission);

                if (rightsString == "Full")
                {
                    rights = PermissionRights.Full;
                }
                else if (rightsString == "ReadOnly")
                {
                    rights = PermissionRights.ReadOnly;
                }

                if (CanGrantPermission(permission))
                {
                    if (HttpContext.Current.Session["CustomerMaintenance_SecurityProfileId"] != null)
                    {
                        ((NextepRoleProvider)(Roles.Provider)).SetSecurityProfileRightsForPermission(SelectedSecurityProfileId, permission, rights);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }


        /// <summary>
        /// returns true if the current user can alter the passed in permission
        /// this must always be called before allowing a permission to be changed as some permission require super user access
        /// </summary>
        public static bool CanGrantPermission(Permissions permission)
        {

            switch (permission)
            {
                case Permissions.CustomerMaintenance_SuperUser:
                case Permissions.CustomerMaintenance_CustomerManagement:
                case Permissions.CustomerMaintenance_LocationServiceAgreement:
                case Permissions.CustomerMaintenance_LocationSales:
                case Permissions.Dashboard_LicenseKeyReset:
                case Permissions.SysMgt_Management_Access:
                case Permissions.CustomerMaintenance_PasswordPolicy:
                case Permissions.CustomerMaintenance_ApprovingUser:
                case Permissions.CustomerMaintenance_CrossMenuPublish:
                case Permissions.MobileApp_AppAdd:
                case Permissions.MobileApp_AppEdit:
                case Permissions.MobileApp_AppView:
                case Permissions.MobileApp_RevenueCenterAdd:
                case Permissions.MobileApp_RevenueCenterEdit:
                case Permissions.MobileApp_ThemeAdd:
                case Permissions.MobileApp_ThemeEdit:
                    //certain permission require a super user to allow access to them.
                    return Common.API.Users.GetCurrentLoggedInUser().IsSuperUser;
                default:
                    return true;
            }
        }

        protected void dgRoles_DetailTableDataBind(object sender, GridDetailTableDataBindEventArgs e)
        {
            try
            {
                //get all the permissions for this role id
                string roleId = (e.DetailTableView.ParentItem as GridDataItem).GetDataKeyValue("RoleId").ToString();
                DataTable perms = NextepRoleProvider.SearchPermissions(new Guid(roleId));
                
                //so we have the section, use it as a key to the dictionary to tell the table what to display
                e.DetailTableView.DataSource = perms;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }


	}
}
