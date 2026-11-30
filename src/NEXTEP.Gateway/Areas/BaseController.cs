using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.Licensing.SoftwareLicensing;

namespace NEXTEP.Gateway.Areas
{

    public abstract class BaseController : Controller
    {
        private PermissionRights _rights;
        private const string COMPANY_ID = "CompanyId";
        private const string LOCATION_ID = "LocationId";
        private const string ALT_LOCATION_ID = "AltLocationId";
        private const string USER = "User";
        private const string USER_ID = "UserId";
        private const string USER_NAME = "UserName";
        private const string USER_FULL_NAME = "UserFullName";

        #region Properties

        /// <summary>
        /// easy reference to the mynextep.net membership provider
        /// </summary>
        public NEXTEP.Gateway.Common.Provider.NextepMembershipProvider Provider
        {
            get
            {
                return (NEXTEP.Gateway.Common.Provider.NextepMembershipProvider)Membership.Provider;
            }
        }

        /// <summary>
        /// easy reference to the mynextep.net role provider
        /// </summary>
        public static NEXTEP.Gateway.Common.Provider.NextepRoleProvider RoleProvider
        {
            get
            {
                return (NEXTEP.Gateway.Common.Provider.NextepRoleProvider)Roles.Provider;
            }
        }

        /// <summary>
        /// All child pages must override this method.
        /// return the permissions that are need to view this page.
        /// </summary>
        protected abstract Permissions RequiredPermissionForView
        {
            get;
        }

        protected virtual Permissions[] AllPermissionForView
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// Gets whether this page is read-only.
        /// </summary>
        public virtual bool IsReadOnly
        {
            get
            {
                return (PageRights() == PermissionRights.ReadOnly);
            }
        }

        /// <summary>
        /// Gets whether this page can be viewed only as a read-only page.
        /// </summary>
        public virtual bool CanViewInReadyOnly
        {
            get
            {
                return true;
            }
        }

        public virtual bool IsPageTracked
        {
            get
            {
                return (SiteMap.CurrentNode != null && SiteMap.CurrentNode.ParentNode != null && SiteMap.CurrentNode.ParentNode.Title == "Home");
            }
        }

        /// <summary>
        /// Gets or sets the curent user of this page.
        /// </summary>
        public Common.API.Users CurrentUser
        {
            get
            {
                return (Users)Session[USER];
            }
            set
            {
                Session[USER] = value;
            }
        }

        /// <summary>
        /// Gets the current Company instance this page is working with.
        /// </summary>
        public Common.API.Company CurrentCompany
        {
            get
            {
                if (CompanyId.Length > 0)
                {
                    return Common.API.Company.GetCompany(CompanyId);
                }

                return null;
            }
        }

        /// <summary>
        /// Gets or sets the company id (as GUID string) of this page.
        /// </summary>
        public string CompanyId
        {
            get
            {
                if (Session[COMPANY_ID] != null)
                {
                    return Session[COMPANY_ID].ToString();
                }

                return string.Empty;
            }
            set
            {
                Session[COMPANY_ID] = value;
            }
        }


        /// <summary>
        /// Gets or sets the user id (as GUID string) of this page.
        /// </summary>
        public string UserId
        {
            get
            {
                return Session[USER_ID].ToString();
            }
            set
            {
                Session[USER_ID] = value;
            }
        }

        /// <summary>
        /// Gets or sets the user full name of this page.
        /// </summary>
        public string UserFullName
        {
            get
            {
                return Session[USER_FULL_NAME].ToString();
            }
            set
            {
                Session[USER_FULL_NAME] = value;
            }
        }

        /// <summary>
        /// Gets or sets the location id (as GUID string) of this page.
        /// </summary>
        public string LocationId
        {
            get
            {
                return Session[LOCATION_ID].ToString();
            }
            set
            {
                Session[LOCATION_ID] = value;
            }
        }

        /// <summary>
        /// Get locations for location id
        /// </summary>
        public Locations Locations => Locations.GetLocation(Session[LOCATION_ID].ToString());

        public ApplicationType ApplicationType
        {
           get
            {
                return ApplicationType.KioskAndOnlineOrdering;
            }
        }

    /// <summary>
    /// if true the nthe selected company's current theme will be shown if available to NEX users
    /// </summary>
    public bool ShowCompanyTheme
        {
            get
            {
                if (Session["ShowCompanyTheme"] == null)
                {
                    return false;
                }
                else
                {
                    return (bool)(Session["ShowCompanyTheme"]);
                }
            }
            set
            {
                Session["ShowCompanyTheme"] = value;
            }
        }

        public string RevenueCenterLabeltextPlural
        {
            get
            {
                return RevenueCenterLabeltext + "s";
            }
        }

        public string RevenueCenterLabeltext
        {
            get
            {
                try
                {
                    switch (Modules.GetDataBaseTypeByCompanyIdentifier(CurrentCompany.CompanyIdentifier))
                    {
                        case Modules.DataBaseType.Deli:
                            Session["RevenueCenterLabeltext"] = "Location"; //added for javascript code to be able to reference this easier.
                            return "Location";
                        case Modules.DataBaseType.Kiosk:
                            Session["RevenueCenterLabeltext"] = "Revenue Center";
                            return "Revenue Center";
                        default:
                            Session["RevenueCenterLabeltext"] = "Revenue Center";
                            return "Revenue Center";
                    }
                }
                catch
                { }
                return "Revenue Center";//in case we hit an error....

            }
        }

        /// <summary>
        /// Gets the current Location instance this page is working with.
        /// </summary>
        public Common.API.Locations CurrentLocation
        {
            get
            {
                //there may not be a current location if the id isn't set.
                if (LocationId == null || LocationId.Length < 10)
                {
                    return null;
                }

                return Common.API.Locations.GetLocation(LocationId);
            }
        }

        /// <summary>
        /// Returns the location name based on teh location id.
        /// </summary>
        /// <param name="locationId"></param>
        /// <returns></returns>
        public string LocationName(string locationId)
        {
            return Common.API.Locations.GetLocation(LocationId).Name;
        }

        ///// <summary>
        ///// Gets a reference to the abstract master page
        ///// </summary>
        //public BaseMaster MasterPage
        //{
        //    get
        //    {
        //        return (BaseMaster)Master;
        //    }
        //}

        #endregion

        /// <summary>
		/// returns the rights the current user has on this page. Only valid after page init has fired
		/// </summary>
		/// <returns></returns>
        protected virtual PermissionRights PageRights()
        {
            return _rights;
        }

        /// <summary>
		/// Validates whether the user has the roles that the child page declares are required for viewing it.
		/// </summary>
		internal virtual void ValidateRoleForView()
        {
            _rights = PermissionRights.None;

            //empty string denotes that this page does not require any user role
            if (RequiredPermissionForView == Permissions.None)
            {
                _rights = PermissionRights.Full;
                return;
            }

            try
            {
                bool authorized = false;
                PermissionRights rights;

                Permissions[] permissionsToAuth = null;
                if (AllPermissionForView != null)
                {
                    permissionsToAuth = AllPermissionForView;
                }
                else
                {
                    permissionsToAuth = new Permissions[1];
                    permissionsToAuth[0] = RequiredPermissionForView;
                }

                foreach (Permissions permission in permissionsToAuth)
                {
                    rights = RoleProvider.GetRightsForPermission(CurrentUser, permission);

                    if (rights == PermissionRights.Full)
                    {
                        authorized = true;
                        _rights = rights;
                        break;
                    }
                    if (rights == PermissionRights.ReadOnly)
                    {
                        authorized = true;
                        if (_rights == PermissionRights.None)
                        {
                            _rights = rights;
                        }
                    }
                }


                // If not customer maint and is read only and is a NEXTEP cutomer, then switch read only to full.
                if (RequiredPermissionForView != Permissions.CustomerMaintenance_Access
                    && _rights == PermissionRights.ReadOnly && "NQA,NEX,NDE,NHT".Contains(Common.API.Company.GetCompany(this.CompanyId).CompanyIdentifier))
                {
                    _rights = PermissionRights.Full;
                }

                if (authorized && _rights == PermissionRights.ReadOnly && !CanViewInReadyOnly)
                {
                    // Not allowed to view this page with only read only rights!!
                    Response.Redirect("~/NotAuthorized.aspx?permission=" + RequiredPermissionForView);
                }

                if (!authorized)
                {
                    Response.Redirect("~/NotAuthorized.aspx?permission=" + RequiredPermissionForView);
                }

                // Force all pages to think about what rights the user has.
                SetControlsForPageRights(PageRights());
            }
            catch (System.Threading.ThreadAbortException)
            {
                // This is to catch the ThreadAbortException being risen any time an authenticated user is redirected to another page. This behavior is as designed.
            }
        }

        /// <summary>
        /// This is Bad!  todo: Use ASP identity instead of above code.
        /// </summary>
        /// <param name="filterContext"></param>
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            ViewBag.IsReadOnly = IsReadOnly;
            base.OnActionExecuting(filterContext);
        }


        /// <summary>
        /// override in child class to take any required action (disabling buttons, hiding controls) based on the rights this user has for the page's required role
        /// </summary>
        protected abstract void SetControlsForPageRights(PermissionRights rights);
    }
}