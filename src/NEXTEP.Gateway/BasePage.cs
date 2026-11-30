using System;
using System.Data;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Microsoft.Owin;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Provider;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway
{
	/// <summary>
	/// All content pages (pages that use a master page) should inherit from BasePage.
	/// 
	/// Some Rules:
	/// 1. Child pages must implement the RequiredRoleForView property
	/// 2. Child page should NOT override OnInit or OnLoad, use the Page_Init and Page_Load events
	/// </summary>
	public abstract class BasePage : System.Web.UI.Page
	{
		private const string COMPANY_ID = "CompanyId";
		private const string LOCATION_ID = "LocationId";
		private const string ALT_LOCATION_ID = "AltLocationId";
		private const string USER = "User";
		private const string USER_ID = "UserId";
		private const string USER_NAME = "UserName";
		private const string USER_FULL_NAME = "UserFullName";

		#region Fields

        private PermissionRights _rights = PermissionRights.None;
        private bool _locationChanged = false;

		#endregion
   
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
		/// Gets a reference to the abstract master page
		/// </summary>
		public BaseMaster MasterPage
		{
			get
			{
				return (BaseMaster)Master;
			}
		}

		#endregion


		/// <summary>
		/// using preinit to set the custom theme for the curreomt company. if there is no custom theme then the default NEXTEP theme is used
		/// </summary>
		/// <param name="e"></param>
		protected override void OnPreInit(EventArgs e)
		{
			base.OnPreInit(e);

			try
			{
				//used for testing out new master page file.
				if (MasterPageFile != null && MasterPageFile.Length > 0)
				{
					MasterPageFile = "~/MynextepPage.master";
				}

				Page.Theme = "NEXTEP";

				if (CurrentCompany == null)
				{
					return;
				}

				//always show custom theme for customer logins
				if (CurrentUser != null && CurrentUser.Company != null && CurrentUser.Company.WebsiteTheme != null && CurrentUser.Company.WebsiteTheme.Length > 0)
				{
					Page.Theme = CurrentUser.Company.WebsiteTheme;
				}
				else
				{
					//check for a custom theme and show if showing the theme is selected
					if (CurrentCompany != null && CurrentCompany.WebsiteTheme != null && CurrentCompany.WebsiteTheme.Length > 0 )
					{
						bool showTheme = ShowCompanyTheme;
						if (Request.Form.HasKeys() && Request.Form["__EVENTTARGET"] != null)
						{
							if (Request.Form["__EVENTTARGET"] == "ctl00$lnkShowTheme")
							{
								showTheme = !showTheme;
							}
							else if (Request.Form["__EVENTTARGET"] == "ctl00_cdd_btnSelect")
							{
								//the company is changing so turn off the theme.
								showTheme = false;
								this.ShowCompanyTheme = false;
							}
						}

						if (showTheme)
						{
							Page.Theme = CurrentCompany.WebsiteTheme;
						}
						else
						{
							Page.Theme = "NEXTEP";
						}
					}
					else
					{
						Page.Theme = "NEXTEP";
						this.ShowCompanyTheme = false;
					}
				}
               
			}
			catch (Exception ex)
			{
                HandleError(ex);
				Page.Theme = "NEXTEP";
			}
		}

		/// <summary>
		/// Don NOT override this method in the child classes. Use Page_Intit() instead.
		/// </summary>
		/// <param name="e"></param>
		protected sealed override void OnInit(EventArgs e)
		{
            try
            {
                // If the user is not logged in, this will direct them to the login page.
                ValidateUserLogin();

                // Next step is to validate that the user has view rights to the page.
                ValidateRoleForView();

                // This causes the Page_Init()'s child page method (if defined) to be called.
                base.OnInit(e);
            }
            catch (System.Threading.ThreadAbortException) { } //redirects can happen in the validates so thread abort can be called. in this case these are OK
            catch (Exception ex)
            {
                HandleError(ex);
            }
		}
        private System.Collections.Generic.Dictionary<string,string> RevenueCenterTexts = null;
        private string GetRevenueCenterReplacementText(string whatToReplace)
        {
            //TODO: Maybe have this read from a config file or the database?
            if (RevenueCenterTexts==null)
            {
                RevenueCenterTexts = new System.Collections.Generic.Dictionary<string, string>();
                RevenueCenterTexts.Add("Location", "Location");
                RevenueCenterTexts.Add("RevCenter", "Revenue Center");
            }
            string final = whatToReplace;
            foreach (string whatToLookfor in RevenueCenterTexts.Values)
            {
               
                var textInfo = new System.Globalization.CultureInfo("en-US").TextInfo;
                var titleCaseStr = textInfo.ToTitleCase(whatToLookfor);
                //looks odd , but basically this will translate back if they switch between deli and kiosk etc
                if (final == null)
                {
                    final = titleCaseStr;
                }
                else
                {
                    final = final.Replace(titleCaseStr, this.RevenueCenterLabeltext).Replace(whatToLookfor.ToLower(), this.RevenueCenterLabeltext).Replace(whatToLookfor.ToUpper(), this.RevenueCenterLabeltext.ToUpper());
                }
            }
            
            return final;   
        }
     

		/// <summary>
		/// Don NOT override this method in the child classes. Use Page_Load() instead.
		/// </summary>
		/// <param name="e"></param>
		protected  override void OnLoad(EventArgs e)
		{
			try
			{
                
                // This causes the Page_Load()'s child page method (if defined) to be called,
                // which may cause exception to be thrown.
                base.OnLoad(e);
                






            }
            catch (Exception ex)
			{
                HandleError(ex);
			}
		}

		protected override void OnLoadComplete(EventArgs e)
		{
			try{
				base.OnLoadComplete(e);
			}
			catch (Exception ex)
			{
                HandleError(ex);
			}
		}

        protected override void OnPreRender(EventArgs e)
        {

            try
            {
                base.OnPreRender(e);

                if ((_locationChanged || !Page.IsPostBack) && IsPageTracked)
                {
                    if (CurrentUser.LastVisitedTrackedPage == null ||
                        CurrentUser.LastVisitedTrackedPage != Request.Url.AbsolutePath + CurrentLocation.LocationIdentifier)
                    {
                        CurrentUser.LastVisitedTrackedPage = Request.Url.AbsolutePath + CurrentLocation.LocationIdentifier;
                        CurrentUser.WriteToGlobalLog(SiteMap.CurrentNode.Title + " accessed");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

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
		/// override in child class to take any required action (disabling buttons, hiding controls) based on the rights this user has for the page's required role
		/// </summary>
		protected abstract void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights);

		/// <summary>
		/// Validates that the user is logged in. Will redirect to login.aspx if the user is not logged in.
		/// </summary>
		private void ValidateUserLogin()
		{
			try
			{
				//user must be logged in from the login screen before any page will work! no exceptions! once your session times out you are logged out
				if (CurrentUser == null)
				{
					LogOut();
				}

                //as a bonus check, if the auth ticket expires then logout the session as well. this shouldn't really happen since the auth ticket cookie
                //has sliding expiration and has a longer TTL than the session cookie
                HttpCookie authCookie = HttpContext.Current.Request.Cookies[FormsAuthentication.FormsCookieName];
                FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);

				// Determine if the user exists before proceeding.
				// user id is only set in base page, so do one time checking here...
				if (Session[USER_ID] == null)
				{
					bool bail = false;
					
					if (!CurrentUser.IsApproved || CurrentUser.IsLockedOut)
					{
						Logger.Publish(NEXTEP.Log.LogLevel.Informational, "User: " + CurrentUser.UserName + " is not approved or locked out. Removing login cookie and signing out user");
						bail = true;
					}
					else if (!CurrentUser.AreLocationsActive)
					{
						Logger.Publish(NEXTEP.Log.LogLevel.Informational, "All Revenue Centers for this users are either not active or are on support hold. Signing out user: " + CurrentUser.UserName);
						bail = true;
					}

					if (bail)
					{
						LogOut();
						CurrentUser = null;
						return;
					}

					authTicket = FormsAuthentication.RenewTicketIfOld(authTicket);

					UserId = CurrentUser.UserId;

					string lastCompId = (CurrentUser.GetLastCompanyId() ?? string.Empty);
                    string lastLocId = (CurrentUser.GetLastLocationId() ?? string.Empty);

					// Make sure a company was found (and is still active)
                    if (lastCompId == string.Empty)
					{
						CompanyId = CurrentUser.CompanyId;
					}
					else
					{
						Company comp = Company.GetCompany(lastCompId);
						if (comp != null)
						{
							CompanyId = lastCompId;
						}
						else
						{
							CompanyId = CurrentUser.CompanyId;
						}
					}

					// Make sure a location was found.
                    if (lastLocId == string.Empty)
					{
						LocationId = "";
					}
					else
					{
						Locations loc = Locations.GetLocation(lastLocId);
						if (loc != null)
						{
							LocationId = lastLocId;
						}
					}

					//if a starting location was not set or found then use the first location for the company... the location prompt will sort of out it if available
					if (CurrentLocation == null || CurrentLocation.CompanyId != CurrentCompany.CompanyId)
					{
						//then set to the first available location for this user...
						DataSet locations = UserLocations.GetLocationsForUserAndCompany(CurrentUser, CurrentCompany);
						if (locations.Tables[0].Rows.Count > 0)
						{
							LocationId = locations.Tables[0].Rows[0]["LocationId"].ToString();
						}
					}

					string userFullName = CurrentUser.FirstName + " " + CurrentUser.LastName;

					// Make sure the full name is set to something
					// even if it is the user name.
					if (userFullName.Length <= 1)
					{
						userFullName = CurrentUser.UserName;
					}

					UserFullName = userFullName;

					CheckForPasswordChange();
				}
			}
			catch (System.Threading.ThreadAbortException)
			{
				// Catch because this exception is thrown when Response.Redirect() is called.
			}
			catch (Exception ex)
			{
                HandleError(ex);
				LogOut();
			}
		}

		public void LogOut()
		{
            //Delete Owin generated auth cookie with signout
		    IOwinContext context = Request.GetOwinContext();
            context.Authentication.SignOut();

            if (Response != null)
			{
				Response.Cookies.Clear();
			}

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
			
			bool isLockedOut = (CurrentUser != null && CurrentUser.IsLockedOut && CurrentUser.IsApproved && CurrentUser.AreLocationsActive);
			if (isLockedOut)
			{
             	int minutes = 0;
				minutes = CurrentUser.PasswordPolicy.LockOutDuration;
				sb.Append("l=");
                sb.Append(minutes.ToString());
			}
			else if (CurrentUser != null && !CurrentUser.AreLocationsActive)
			{
				sb.Append("l=none");
			}

			FormsAuthentication.SignOut();
			Session.Clear();
			Session.Abandon();

            if (!Page.IsPostBack && RedirectBackOnLogin())
            {
                try
                {
                    if (sb.Length > 0)
                    {
                        sb.Append("&");
                    }

                    sb.Append("ref=");
                    sb.Append(Page.Request.Url.AbsoluteUri.Replace('?', '&'));
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
            }
            
			Response.Redirect("~/Login.aspx?" + sb.ToString());
		}

	  
		protected virtual void CheckForPasswordChange()
		{
			if (CurrentUser != null)
			{
                //only worry about password mgmt if the password is being saved into mynextep for this company
                if (CurrentUser.PasswordPolicy.PasswordProvider.AllowPasswordChange)
                {
                    // Force change password if bit is set.
                    if (CurrentUser.ChangePasswordOnNextLogin)
                    {
                        Response.Redirect("~/ChangePassword.aspx");
                    }
                    else
                    {
                        DateTime current = DateTime.UtcNow;
                        int maxAge = CurrentUser.PasswordPolicy.Expiration;
                        double daysDiff = current.Subtract(CurrentUser.LastPasswordChangedDate).TotalDays;
                        if (daysDiff >= maxAge)
                        {
                            Logger.Publish(Log.LogLevel.Informational, "User's password has expired. they will not be allowed to log in until the password is change. User: " + CurrentUser.UserName + ", Company: " + CurrentUser.Company.CompanyIdentifier);
                            CurrentUser.ChangePasswordOnNextLogin = true;
                            Response.Redirect("~/ChangePassword.aspx?reason=1");
                        }
                        else if ((maxAge - daysDiff) < 7)
                        {
                            //could show a message when the password is about to expire... or maybe a flashing icon?
                            //AddNotificationError("You password will expire in " + ((int)daysDiff).ToString() + " days. Click on the My Account link to change your password now");
                        }
                    }
                }
			}
		}

		protected void Page_Error(object sender, EventArgs e)
		{
			Common.API.Logger.Publish(Server.GetLastError());
		}
	

		/// <summary>
		/// Pass all exceptions to this method. BasePage will determine the proper handling of the error message and will optionally display  message to the user.
		/// </summary>
		public void HandleError(Exception ex)
		{
			try
			{
				// Only log if this is not the thread abort exception (happens as designed on redirects).
				if (!(ex is System.Threading.ThreadAbortException))
				{
					Common.API.Logger.Publish(ex);
				}
			}
			catch (Exception)
			{
				// Do nothing unable to log the message.
			}
		}

		/// <summary>
		/// new way of global exception handling. pass exceptions here, exception text will be display in the notification window
		/// </summary>
		public void HandleException(Exception ex)
		{
			try
			{
				if (ex is System.Threading.ThreadAbortException)
				{
				}
				else if (ex is Common.Exceptions.BusinessRuleException)
				{
					foreach (string error in (ex as Common.Exceptions.BusinessRuleException).RuleErrors)
					{
						AddNotificationError(error);
					}
				}
				else
				{
					AddNotificationError(string.Format(Resources.ErrorMessages.GenericException, ex.Message));
					Common.API.Logger.Publish(ex);
				}
			}
			catch (Exception)
			{
				// Do nothing unable to log the message.
			}
		}

		/// <summary>
		/// show a one time error notifcation to the user
		/// </summary>
		/// <param name="errorMessage"></param>
		public virtual void AddNotificationError(string errorMessage)
		{
			MasterPage.NotificationPrompt.AddNotificationError(errorMessage);
		}

		/// <summary>
		/// show a one time non-error notification message to the user
		/// </summary>
		public virtual void AddNotificationMsg(string title, string msg)
		{
            title = GetRevenueCenterReplacementText(title);
            msg = GetRevenueCenterReplacementText(msg);
            MasterPage.NotificationPrompt.AddNotificationMsg(title, msg);
		}

        public virtual void AddNotificationMsg(string title, string msg, bool isLocked)
        {
            title = GetRevenueCenterReplacementText(title);
            msg = GetRevenueCenterReplacementText(msg);
            MasterPage.NotificationPrompt.AddNotificationMsg(title, msg, isLocked);
        }

		/// <summary>
		/// override in child and return true if the page can handle the company to be changed
		/// </summary>
		public virtual bool AllowCompanyChange
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// override in child and return true if the page can handle the location to be changed
		/// </summary>
		public virtual bool AllowLocationChange
		{
			get
			{
				return AllowCompanyChange;
			}
		}

		public virtual bool ShowCompanyChange
		{
			get
			{
				return true;
			}
		}

		public virtual bool ShowLocationChange
		{
			get
			{
				return true;
			}
		}

		public virtual bool ShowWarningOnLocationChange
		{
			get
			{
				return false;
			}
		}

		public virtual Common.API.CompanyNotes.CompanyNotesApplicationType DefaultCompanyNotesType
		{
			get
			{
				return Common.API.CompanyNotes.CompanyNotesApplicationType.MenuManagement;
			}
		}


		public void ChangeCompany(string companyId)
		{
			if (!AllowCompanyChange)
			{
				return;
			}

            if (MasterPage?.GetSiteMapPath() != null)
            {
                MasterPage.GetSiteMapPath().ClearAllSiteMapTitles();
            }

			CompanyChanged();
		}

		/// <summary>
		/// override in child class to handle cases when the company has been changed
		/// CurrentCompany will already be the vlaue that the company was changed to.
		/// </summary>
		public virtual void CompanyChanged()
		{

		}

        
		public void ChangeLocation()
		{
			if (!AllowLocationChange)
			{
				return;
			}

            //clear out any custom sitemap paths titles when location changes! 
            if (MasterPage?.GetSiteMapPath() != null)
            {
                MasterPage.GetSiteMapPath().ClearAllSiteMapTitles();
            }

            _locationChanged = true;
			LocationChanged();
		}


		/// <summary>
		/// override in child class to handle cases when the location has been changed
		/// CurrentLocation will already be the vlaue that the location was changed to.
		/// </summary>
		public virtual void LocationChanged()
		{
            
            
        }

        /// <summary>
        /// returns the default location available for the user to select on this page. 
        /// override if a page allows for a smaller subset of Revenue Centers than are normally available
        /// </summary>
        /// <returns></returns>
        public virtual DataTable GetLocationsForPage(bool useCompany = false)
		{
			DataSet locations = UserLocations.GetLocationsForUserAndCompany(CurrentUser, CurrentCompany, useCompany);
			return locations.Tables[0];
		}


		protected virtual bool SetLocationMaster(string noLocationMasterNotificationTitle, string noLocationMasterNotificationMessage)
		{
			//pull the locationmasterid for the current location...
			System.Data.DataRow dr = CurrentLocation.GetLocationValuesFromTransDB();

			if (dr == null || dr["LocationMasterId"] == DBNull.Value || dr["LocationMasterId"].ToString().Length == 0)
			{
				if (noLocationMasterNotificationMessage.Length > 0 && noLocationMasterNotificationMessage.Length > 0)
				{
					AddNotificationMsg(noLocationMasterNotificationTitle, noLocationMasterNotificationMessage);
				}
				Session["LocationMasterId"] = null;
				return false;
			}
			else
			{
				Session["LocationMasterId"] = new Guid(dr["LocationMasterId"].ToString());
				return true;
			}
		}

        /// <summary>
        /// override in child page and return true if the login.aspx should navigate back to this page on login
        /// The page's query string will be passed back the page on successful log in
        /// </summary>
        protected virtual bool RedirectBackOnLogin()
        {
            return false;
        }




	}
}
