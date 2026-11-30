using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using Telerik.Web.UI;
using NEXTEP.Common.Enumerations;
using NEXTEP.Common;
using NEXTEP.Common.MFA;
using System.Configuration;
using static NEXTEP.Common.MFA.Apigee;
using System.Net;
using static NEXTEP.Common.MFA.Okta;
using System.Net.Http;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
	public partial class Users : BaseCompanyMaintPage
	{
		private bool? _hasSales;

		private enum SearchFilter
		{
			Active,
			LockedOut,
			Inactive,
			AllUsers
		}

		private const string SUMMARY_SALES_REPORT = "Summary Sales Report By Origin";
		private const string SUMMARY_SALES_REPORT_SETTINGS = @"<SETTINGS format='Text' units='0' reportname='Summary Sales Report By Origin' emailinline='true' allowunsubcribe='true'>
												  <DATAPARAMS location='' details='' plustart='' pluend='' companyidentifier='{0}' />
												  <REPORTPARAMS  datalabels='false' />
												</SETTINGS>";


		protected void Page_Load(object sender, EventArgs e)
		{
			StateProvinceDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

			if (User.Identity.IsAuthenticated && CurrentUser.HasCustomerMaintenanceAccess())
			{
				if (!Page.IsPostBack)
				{
					FirstTimeLoading = true;
					lblMfaNotification.Visible = false;
					if (Request.QueryString["search"] == "1")
					{
						//This user search was triggered from the main search instead of searching from customer maintenance. This means there is no company specified.
						FullUserSearch = true;
					}
					else
					{
						FullUserSearch = false;
					}

					HandlePanel(pnlList);
				}
				else
				{
					FirstTimeLoading = false;
				}

				BindUsers();
			}


			// Link the Key Press and Key up events to the java script
			txtUserPhoneAreaCode.Attributes.Add("onKeyPress", "NumericOnly()");
			txtUserPhoneAreaCode.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

			// Link the Key Press and Key up events to the java script
			txtUserPhonePrefix.Attributes.Add("onKeyPress", "NumericOnly()");
			txtUserPhonePrefix.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

			// Link the Key Press and Key up events to the java script
			txtUserPhoneNumber.Attributes.Add("onKeyPress", "NumericOnly()");
			txtUserPhoneNumber.Attributes.Add("onKeyUp", "return autoTab(this, 4, event)");

			// Link the Key Press and Key up events to the java script
			txtUserSMSAreaCode.Attributes.Add("onKeyPress", "NumericOnly()");
			txtUserSMSAreaCode.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

			// Link the Key Press and Key up events to the java script
			txtUserSMSPrefix.Attributes.Add("onKeyPress", "NumericOnly()");
			txtUserSMSPrefix.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

			// Link the Key Press and Key up events to the java script
			txtUserSMSNumber.Attributes.Add("onKeyPress", "NumericOnly()");
			txtUserSMSNumber.Attributes.Add("onKeyUp", "return autoTab(this, 4, event)");
		}

		private void BindSecurityProfiles(Guid companyId)
		{
			ddlSecurityProfile.Items.Clear();
			ddlSecurityProfile.Items.Add(new ListItem(string.Empty, "-1"));
			ddlSecurityProfile.DataSource = Common.Provider.SecurityProfile.GetSecurityProfiles(companyId);
			ddlSecurityProfile.DataBind();
		}

		private void BindPasswordPolicies(Guid companyId)
		{
			ddlPasswordPolicy.Enabled = CurrentUser.IsSuperUser;
			ddlPasswordPolicy.Items.Clear();
			ddlPasswordPolicy.DataSource = Company.GetPasswordPolicies(companyId, false);
			ddlPasswordPolicy.DataBind();
			ddlPasswordPolicy.Items.Insert(0, new ListItem(string.Empty, "00000000-0000-0000-0000-000000000000"));
		}

		private void BindUsers()
		{
			//If it is not a full user search, we want to bind even if first time loading.
			//If it is a full user search, we don't want to bind if it's the first time loading.
			if ((!FirstTimeLoading && FullUserSearch) || !FullUserSearch)
			{
				Guid? companyId = null;
				//If we are searching via customer maintenance, then use the selected company id. If we are searching for all users, only use the company
				//they entered in search criteria. TODO
				if (!FullUserSearch)
				{
					companyId = SelectedCompanyId;
					dgUsers2.Columns[2].Visible = false;
				}

				bool? active = null;
				bool? lockedOut = null;
				bool? salesReps = null;
				if (chkSearchSalesReps.Checked)
				{
					salesReps = true;
				}

				try
				{
					switch ((SearchFilter)int.Parse(dlFilter.SelectedValue))
					{
						case SearchFilter.Active:
							active = true;
							break;
						case SearchFilter.Inactive:
							active = false;
							break;
						case SearchFilter.LockedOut:
							active = true;
							lockedOut = true;
							break;
					}

					dgUsers2.DataSource = Common.API.Users.GetAllUsers(companyId, txtSearch.Text.Replace("'", "''"), active, lockedOut, salesReps);
					dgUsers2.DataBind();

				}
				catch (Exception ex)
				{
					HandleException(ex);
				}
			}
		}

		protected void HandlePanel(Panel showPanel)
		{
			pnlEdit.Visible = false;
			pnlList.Visible = false;
			showPanel.Visible = true;
			if (showPanel.ID == "pnlList")
			{
				btnAddUser.Visible = !FullUserSearch;
			}
		}

		protected void LoadForm()
		{
			//start with edit tab
			HandleTab(tabEdit);
			divTabs.Visible = false;

			if (ViewState["userId"] == null)
			{
				//user id not being set in the view state means that this is add mode.
				//Add mode is disabled when doing full search, so use the customer maintenance
				//company id.
				BindSecurityProfiles(SelectedCompanyId);
				BindPasswordPolicies(SelectedCompanyId);
				trDomainUser.Visible = (SelectedCompany.CompanyPasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.ActiveDirectory
											|| SelectedCompany.CompanyPasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.Radius
											|| SelectedCompany.CompanyPasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.ActiveDirectoryAndOkta);
				btnCreateDuoByPass.Visible = (SelectedCompany.CompanyPasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.FormsPlusDuo);
				lblTitle.Text = "Add New User";
				txtUserName.Text = String.Empty;
				txtDomainUserName.Text = String.Empty;
				txtUserFirstName.Text = String.Empty;
				txtUserLastName.Text = String.Empty;
				txtUserAddressLine1.Text = String.Empty;
				txtUserAddressLine2.Text = String.Empty;
				txtUserCity.Text = String.Empty;
				txtUserPostalCode.Text = String.Empty;
				txtUserCountry.Text = String.Empty;
				txtUserPhoneAreaCode.Text = String.Empty;
				txtUserPhonePrefix.Text = String.Empty;
				txtUserPhoneNumber.Text = String.Empty;
				txtUserSMSAreaCode.Text = String.Empty;
				txtUserSMSPrefix.Text = String.Empty;
				txtUserSMSNumber.Text = String.Empty;
				chkUserActive.Checked = false;
				chkUserLockedOut.Checked = false;
				btnUserResetPassword.Visible = false;
				btnSendWelcome.Visible = false;

				ddlUserStateProvince.DataBind();

				// Insert the default item
				ddlUserStateProvince.Items.Insert(0, new ListItem("Select a state", "Select a state"));
				ddlUserStateProvince.SelectedIndex = 0;

				chkWeeklySummaryByOrigin.Checked = false;

				ddlSecurityProfile.SelectedIndex = 0;

				ddlPasswordPolicy.SelectedIndex = 0;

				txtUserName.Enabled = true;

				chkIsApprover.Checked = false;

				chkSalesRep.Checked = false;
				txtCommission.Value = null;
				divTabs.Visible = false;

				btnUserResetAllFactors.Visible = false;
				btnUserUnlockOkta.Visible = false;

			}
			else
			{
				Common.API.Users user = new Common.API.Users(ViewState["userName"].ToString());

				//Only Show Factor Reset for specific types. 
				btnUserResetAllFactors.Visible = user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.ActiveDirectoryAndOkta || user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.FormsAndOkta;
				btnUserUnlockOkta.Visible = user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.ActiveDirectoryAndOkta || user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.FormsAndOkta;
				if (SelectedCompanyId == Guid.Empty)
				{
					SelectedCompanyId = new Guid(user.CompanyId);
				}

				trDomainUser.Visible = (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.ActiveDirectory 
										|| user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.Radius
										|| user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.ActiveDirectoryAndOkta);
				btnCreateDuoByPass.Visible = (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.FormsPlusDuo);

				//user name is set in the view state when edit/copy was clicked, so we can get the correct company id from the user.
				BindSecurityProfiles(new Guid(user.CompanyId));
				BindPasswordPolicies(new Guid(user.CompanyId));
				lblTitle.Text = "Edit " + user.FirstName + " " + user.LastName;
				txtUserName.Text = user.UserName;
				txtDomainUserName.Text = (user.DomainUserName ?? string.Empty);
				txtUserFirstName.Text = user.FirstName;
				txtUserLastName.Text = user.LastName;
				txtUserAddressLine1.Text = user.AddressLine1;
				txtUserAddressLine2.Text = user.AddressLine2;
				txtUserCity.Text = user.City;
				txtUserName.Enabled = false; //user name can never be change! 

				if (user.SecurityProfileId != null)
				{
					ddlSecurityProfile.SelectedValue = user.SecurityProfileId.Value.ToString();
				}
				else
				{
					ddlSecurityProfile.SelectedIndex = 0;
				}

				if (user.PasswordPolicyId != null)
				{
					ddlPasswordPolicy.SelectedValue = user.PasswordPolicyId.Value.ToString();
				}
				else
				{
					ddlPasswordPolicy.SelectedIndex = 0;
				}

				ddlUserStateProvince.DataBind();

				// Insert the default item
				ddlUserStateProvince.Items.Insert(0, new ListItem("Select a state", "Select a state"));
				ddlUserStateProvince.SelectedIndex = 0;

				ListItem stateProvince = ddlUserStateProvince.Items.FindByValue(user.State);
				if (stateProvince != null)
					ddlUserStateProvince.SelectedValue = stateProvince.Value;
				txtUserPostalCode.Text = user.PostalCode;
				txtUserCountry.Text = user.Country;

				// Parse out the phone number parts if there is enough data
				if (user.Phone.Length >= 3)
				{
					txtUserPhoneAreaCode.Text = user.Phone.Substring(0, 3);
				}
				else
				{
					txtUserPhoneAreaCode.Text = string.Empty;
				}

				if (user.Phone.Length >= 6)
				{
					txtUserPhonePrefix.Text = user.Phone.Substring(3, 3);
				}
				else
				{
					txtUserPhonePrefix.Text = string.Empty;
				}

				if (user.Phone.Length >= 10)
				{
					txtUserPhoneNumber.Text = user.Phone.Substring(6);
				}
				else
				{
					txtUserPhoneNumber.Text = string.Empty;
				}

				// Parse out the SMS number parts if there is enough data
				if (user.SMS.Length >= 3)
				{
					txtUserSMSAreaCode.Text = user.SMS.Substring(0, 3);
				}
				else
				{
					txtUserSMSAreaCode.Text = string.Empty;
				}

				if (user.SMS.Length >= 6)
				{
					txtUserSMSPrefix.Text = user.SMS.Substring(3, 3);
				}
				else
				{
					txtUserSMSPrefix.Text = string.Empty;
				}

				if (user.SMS.Length >= 10)
				{
					txtUserSMSNumber.Text = user.SMS.Substring(6);
				}
				else
				{
					txtUserSMSNumber.Text = string.Empty;
				}

				chkUserActive.Checked = user.IsApproved;
				chkUserLockedOut.Checked = user.IsLockedOut;
				btnUserResetPassword.Visible = !IsReadOnly && (user.PasswordPolicy.PasswordProvider.AllowPasswordChange);
				btnSendWelcome.Visible = !IsReadOnly;

				DataSet scheduleReports = NEXTEP.Gateway.Common.API.Reports.GetScheduledReports(new Guid(user.UserId), SUMMARY_SALES_REPORT, new Guid(user.CompanyId));
				if (scheduleReports.Tables[0].Rows.Count > 0)
				{
					chkWeeklySummaryByOrigin.Checked = true;
				}
				else
				{
					chkWeeklySummaryByOrigin.Checked = false;
				}

				chkIsApprover.Checked = user.IsApprovalUser;

				//indicate that hte user is active, but not yet approved. 
				if (!user.IsNew && !user.AreLocationsActive && user.IsApproved)
				{
					base.AddNotificationMsg(Resources.NotificationMessages.Users_NotApprovedTitle, Resources.NotificationMessages.Users_NotApprovedMsg);
				}
				else if (user.IsNew)
				{
					base.AddNotificationMsg(Resources.NotificationMessages.Users_NewUserTitle, Resources.NotificationMessages.Users_NotApprovedMsg);
				}

				btnSendWelcome.Visible = !user.IsNew;

				chkSalesRep.Checked = user.IsSalesRep;
				txtCommission.Value = (double)user.DefaultCommission;
				divTabs.Visible = user.IsSalesRep;
				user.Dispose();
			}

			if ((SelectedCompany.CompanyIdentifier == "NEX"
				&& CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_SuperUser) != Common.Enumerations.PermissionRights.Full)
				   || CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_ApprovingUser) != Common.Enumerations.PermissionRights.Full)
			{
				chkIsApprover.Enabled = false;
			}
			else
			{
				chkIsApprover.Enabled = true;
			}

			//only show sales data to users will full rights to that permission
			bool showSales = false;
			bool showCommission = false;

			if (SelectedCompany.CompanyIdentifier == "NEX"
				&& CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_LocationSales) == Common.Enumerations.PermissionRights.Full)
			{
				showSales = true;
				showCommission = chkSalesRep.Checked;
			}

			tbSales.Visible = showSales;
			trCommission.Visible = showCommission;


		}

		protected bool SaveUser(bool navigateOnSave)
		{
			if (IsReadOnly) return false;

			Page.Validate();
			if (!Page.IsValid)
			{
				return false;
			}

			try
			{
				//save
				Common.API.Users user = new Common.API.Users();
				//If we were editing an existing user, get the company id from the user we were editing.
				if (ViewState["userName"] != null)
				{
					Common.API.Users updatingUser = new Common.API.Users(ViewState["userName"].ToString());
					user.CompanyId = updatingUser.CompanyId;
					user.IsSalesRep = updatingUser.IsSalesRep;
					user.DefaultCommission = updatingUser.DefaultCommission;
				}
				else
				{
					user.CompanyId = Session["CustomerMaintenance_CompanyId"].ToString();
				}

				user.SetUserName(txtUserName.Text);


				user.DomainUserName = txtDomainUserName.Text;

				user.FirstName = txtUserFirstName.Text;
				user.LastName = txtUserLastName.Text;
				user.AddressLine1 = txtUserAddressLine1.Text;
				user.AddressLine2 = txtUserAddressLine2.Text;
				user.City = txtUserCity.Text;
				user.State = ddlUserStateProvince.SelectedValue;
				user.Country = txtUserCountry.Text;
				user.PostalCode = txtUserPostalCode.Text;
				user.Phone = txtUserPhoneAreaCode.Text + txtUserPhonePrefix.Text + txtUserPhoneNumber.Text;
				user.SMS = txtUserSMSAreaCode.Text + txtUserSMSPrefix.Text + txtUserSMSNumber.Text;
				user.IsApproved = chkUserActive.Checked;
				user.IsLockedOut = chkUserLockedOut.Checked;
				user.ChangePasswordOnNextLogin = false;
				user.IsApprovalUser = chkIsApprover.Checked;

				//only save this value if its not a blank GUID. 
				if (ddlPasswordPolicy.SelectedValue != "00000000-0000-0000-0000-000000000000")
				{
					user.PasswordPolicyId = new Guid(ddlPasswordPolicy.SelectedValue);
				}
				else
				{
					user.PasswordPolicyId = null;
				}

				//Has to be done after the passwordpolicyid is set. 
				string tmpPwd = NEXTEP.Gateway.Common.Utilities.SecurityUtility.GenerateNewPassword(user.PasswordPolicy.MinLength, false);
				//set a default password for now, will be reset and emailed on creation
				user.Password = tmpPwd;

				if (ddlSecurityProfile.SelectedIndex > 0)
				{
					Guid sp = new Guid(ddlSecurityProfile.SelectedValue);

					if (
						(RoleProvider.GetSecurityProfileRightsForPermission(sp, Common.Enumerations.Permissions.CustomerMaintenance_SuperUser) == Common.Enumerations.PermissionRights.Full
						|| RoleProvider.GetSecurityProfileRightsForPermission(sp, Common.Enumerations.Permissions.CustomerMaintenance_LocationSales) != Common.Enumerations.PermissionRights.None //any access at all requires super user
						|| RoleProvider.GetSecurityProfileRightsForPermission(sp, Common.Enumerations.Permissions.CustomerMaintenance_PasswordPolicy) == Common.Enumerations.PermissionRights.Full)

						 && CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_SuperUser) != Common.Enumerations.PermissionRights.Full)
					{
						//fail because a user with out super user right is trying to assing a security profile that includes super user rights
						AddNotificationError("You are not authorized to assign this security profile because it contains a permission the requires the super user permission.");
						return false;
					}

					user.SecurityProfileId = sp;
				}
				else
				{
					user.SecurityProfileId = null;
				}


				if (SelectedCompany.CompanyIdentifier == "NEX"
					&& CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_LocationSales) == Common.Enumerations.PermissionRights.Full)
				{
					user.IsSalesRep = chkSalesRep.Checked;
					if (txtCommission.Value != null)
					{
						user.DefaultCommission = (decimal)txtCommission.Value.Value;
					}
				}


				bool recordSaved = false;
				bool newUser = (ViewState["userId"] == null);

				// Check to see if they selected a valid state
				if (ddlUserStateProvince.SelectedValue == "Select a state")
				{
					AddNotificationError("You must select a state.");
					ddlUserStateProvince.Focus();
				}
				else
				{
					if (newUser)
					{
						//username is changing, make sure that the new name doesn't already exist
						if (Common.API.Users.Exists(txtUserName.Text))
						{
							recordSaved = false;
							AddNotificationError("The User Name already exists. Enter a unique User Name.");
						}
						else
						{
							recordSaved = Provider.CreateUser(user, tmpPwd, null);
							user = new Common.API.Users(user.UserName, false);
							ViewState["userId"] = user.UserId.ToString();
							ViewState["userName"] = user.UserName;
						}
					}
					else
					{
						if (txtUserName.Text.ToLower() != ViewState["userName"].ToString().ToLower())
						{
							//username is changing, make sure that the new name doesn't already exist
							if (Common.API.Users.Exists(txtUserName.Text))
							{
								recordSaved = false;
								AddNotificationError("The User Name already exists. Enter a unique User Name.");
							}
						}
						else
						{
							user.UserId = ViewState["userId"].ToString();
							recordSaved = user.Save();
						}
					}

					if (recordSaved)
					{
						if (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.FormsPlusDuo)
						{
							user.SyncUserToDuo(SelectedCompany.ExternalId);
						}
						else
						{
							if (user.PasswordPolicy != null)
							{
								if (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.FormsPlusDuo)
								{
									if (SelectedCompany.ExternalId == null)
									{
										SelectedCompany.SyncWithDuo(user.PasswordPolicy, false);
									}
									user.SyncUserToDuo(SelectedCompany.ExternalId);
								}
							}
						}

						NEXTEP.Gateway.Common.API.Reports.DeleteScheduledReport(new Guid(user.UserId), "NEXTEP Weekly Summary", SUMMARY_SALES_REPORT, new Guid(user.CompanyId));
						if (chkWeeklySummaryByOrigin.Checked)
						{
							string settings = string.Format(SUMMARY_SALES_REPORT_SETTINGS, user.Company.CompanyIdentifier);

							NEXTEP.Gateway.Common.API.Scheduling.Schedule schedule = NEXTEP.Gateway.Common.API.Scheduling.Schedule.CreateWeekly(1, Common.API.Scheduling.FrequencyDayType.Monday, DateTime.Now, null);
							schedule.HourToRun = NEXTEP.Gateway.Common.API.Scheduling.Schedulers.ReportsScheduler.HourToRun();

							NEXTEP.Gateway.Common.API.Reports.AddScheduledReport(new Guid(user.UserId),
															"NEXTEP Weekly Summary",
															SUMMARY_SALES_REPORT,
															new Guid(user.CompanyId),
															schedule, user.UserName, 3, settings);
						}


						if (ViewState["copyUserId"] != null)
						{
							user.Copy(new Guid(ViewState["copyUserId"].ToString()));
							ViewState["copyUserId"] = null;
						}

						BindUsers();

						if (navigateOnSave)
						{
							HandlePanel(pnlList);
						}
					}
					else
					{
						AddNotificationError("The user record could not be saved.");
					}
				}

				user.Dispose();

				return recordSaved;
			}
			catch (NEXTEP.Gateway.Common.Provider.PasswordPolicyException ex)
			{
				System.Text.StringBuilder sb = new System.Text.StringBuilder();

				foreach (string err in ex.RuleErrors)
				{
					sb.Append(err);
					sb.Append("<br />");
				}


			}
			catch (Exception ex)
			{
				HandleException(ex);
				AddNotificationError("The user record could not be saved.");
			}

			return false;
		}

		/*
		private void DeleteUser()
		{
			if (IsReadOnly) return;

			Common.API.Users user = new Common.API.Users();
			user.UserId = ViewState["userId"].ToString();
			user.Delete();
			user.Dispose();
			BindUsers();
		}
         * */

		private void CopyUser()
		{
			//Load the form like normal, then disable the reset password and clear out the name, password, user name.
			LoadForm();
			lblTitle.Text = "Copy " + txtUserFirstName.Text + " " + txtUserLastName.Text;
			btnUserResetPassword.Visible = false;
			txtUserName.Text = string.Empty;
			txtUserFirstName.Text = string.Empty;
			txtUserLastName.Text = string.Empty;
			txtDomainUserName.Text = string.Empty;
			//Clear out the user id after storing for copy, so that the save is treated like an add.
			//Then the copy can be processed after save occurs.
			ViewState["copyUserId"] = ViewState["userId"];
			ViewState["userId"] = null;
			ViewState["userName"] = null;
			txtUserName.Enabled = true;
			HandlePanel(pnlEdit);
			txtUserName.Focus();
			btnSendWelcome.Visible = false;
		}


		protected void btnSearch_Click(object sender, EventArgs e)
		{
			BindUsers();
		}


		protected void dgUsers_RowCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				if (e.CommandName != "Page" && e.CommandName != "Sort" && e.CommandName != "SecurityProfiles")
				{
					string[] arguments = e.CommandArgument.ToString().Split(new char[] { ',' }, 2);
					this.ViewState["userId"] = arguments[0].ToString();
					this.ViewState["userName"] = arguments[1].ToString();
					if (FullUserSearch)
					{
						FullUserSearchSelectedUser = new Common.API.Users(arguments[1].ToString());
					}

				}

				ViewState["copyUserId"] = null;

				switch (e.CommandName)
				{
					case "UserRoles":
						Session["CustomerMaintenance_UserId"] = ViewState["userId"].ToString();
						Session["CustomerMaintenance_UserName"] = ViewState["userName"].ToString();
						Session["CustomerMaintenance_SecurityProfileId"] = null;
						if (!FullUserSearch)
						{
							Response.Redirect("~/Web/CustomerMaintenance/UserRoles.aspx");
						}
						else
						{
							Response.Redirect("~/Web/CustomerMaintenance/UserRoles.aspx?search=1");
						}

						break;
					case "UserLocations":
						Session["CustomerMaintenance_UserId"] = ViewState["userId"].ToString();
						Session["CustomerMaintenance_UserName"] = ViewState["userName"].ToString();
						if (!FullUserSearch)
						{
							Response.Redirect("~/Web/CustomerMaintenance/UserLocations.aspx");
						}
						else
						{
							Response.Redirect("~/Web/CustomerMaintenance/UserLocations.aspx?search=1");
						}
						break;
					case "EditUser":
						LoadForm();
						HandlePanel(pnlEdit);
						break;
					/*
				case "DeleteUser":
					//DeleteUser();
					break;
					 * */
					case "CopyUser":
						CopyUser();
						break;
					case "SecurityProfiles":
						Session["CustomerMaintenance_UserId"] = null;
						Session["CustomerMaintenance_UserName"] = null;
						Session["CustomerMaintenance_SecurityProfileId"] = e.CommandArgument.ToString();
						Response.Redirect("~/Web/CustomerMaintenance/UserRoles.aspx");
						break;
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnAddUser_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;
			ViewState["userId"] = null;
			ViewState["userName"] = null;
			LoadForm();
			HandlePanel(pnlEdit);
		}

		protected void btnUserSave_Click(object sender, EventArgs e)
		{
			SaveUser(true);
		}

		protected void btnUserCancel_Click(object sender, EventArgs e)
		{
			HandlePanel(pnlList);
		}


		protected void btnSendWelcome_Click(object sender, EventArgs e)
		{
			try
			{
				if (SaveUser(true))
				{
					Common.API.Users user = new Common.API.Users(txtUserName.Text);
					Common.API.Users.SendWelcomEmail(user);
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnUserResetPassword_Click(object sender, EventArgs e)
		{
			if (IsReadOnly) return;
			lblMfaNotification.Visible = false;
			try
			{

				Common.API.Users user = new Common.API.Users(ViewState["userName"].ToString());
				if (!user.PasswordPolicy.PasswordProvider.AllowPasswordChange) return;
				string userName = user.UserName;
				string password = string.Empty;
				if (user.PasswordPolicy.PasswordProvider.AllowPasswordChange)
				{
					password = base.Provider.ResetPassword(user, null);
					user.ChangePasswordOnNextLogin = true;
					Common.API.Users.LogUserResetPassword(user, Context, Common.API.Users.LoginSource.Mynextep);
				}
				user.Save();
				Email.EmailPassword(userName, password);
				user.Dispose();
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnUserResetAllFactors_Click(object sender, EventArgs e)
		{
			lblMfaNotification.Visible = false;
			try
			{
				Common.API.Users user = new Common.API.Users(ViewState["userName"].ToString());
				string oktaUrl = string.Empty;
				string apigeeUrl = string.Empty;
				if (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.ActiveDirectoryAndOkta)
				{
					oktaUrl = ((Common.Provider.PasswordProviders.ActiveDirectoryAndOkta)user.PasswordPolicy.PasswordProvider).OktaUrl;
					apigeeUrl = ((Common.Provider.PasswordProviders.ActiveDirectoryAndOkta)user.PasswordPolicy.PasswordProvider).ApigeeUrl;
				}
				else if (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.FormsAndOkta)
				{
					oktaUrl = ((Common.Provider.PasswordProviders.FormsAndOkta)user.PasswordPolicy.PasswordProvider).OktaUrl;
					apigeeUrl = ((Common.Provider.PasswordProviders.FormsAndOkta)user.PasswordPolicy.PasswordProvider).ApigeeUrl;
				}
				if (!string.IsNullOrWhiteSpace(oktaUrl) && !string.IsNullOrWhiteSpace(apigeeUrl))
				{
					Apigee apigee = new Apigee(ConfigurationManager.AppSettings["apigeeId"], Database.GetMyNextepConnectionSring(), apigeeUrl);
					string apigeeResponse = apigee.CallApigeeApi();
					if (string.IsNullOrEmpty(apigeeResponse))
					{
						throw new ApigeeException("AuthenticateToapigee()_ Failied.");
					}
					else
					{
						Okta.ApigeeAuthToken = apigeeResponse;
					}
					Tuple<HttpStatusCode, string, string> oktaUser = Okta.LookupOktaUserByEmailWithOktaStatus(user.UserName, oktaUrl);
					if (oktaUser.Item1 == HttpStatusCode.OK && !string.IsNullOrEmpty(oktaUser.Item2))
					{
						Okta.ResetAllFactorsForUser(oktaUser.Item2, oktaUrl, HttpMethod.Post);
						lblMfaNotification.Visible = true;
						lblMfaNotification.Text = "MFA Account Factors Reset.";
					}
					else
					{
						throw new OktaException($"LookupOktaUserByEmail() failed with code {oktaUser.Item1}");
					}
				}
				else
				{
					throw new Exception("Okta or Apigee Url Not Found for Password Policy");
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void btnUserUnlockOkta_Click(object sender, EventArgs e)
		{
			lblMfaNotification.Visible = false;
			try
			{
				Common.API.Users user = new Common.API.Users(ViewState["userName"].ToString());
				string oktaUrl = string.Empty;
				string apigeeUrl = string.Empty;
				if (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.ActiveDirectoryAndOkta)
				{
					oktaUrl = ((Common.Provider.PasswordProviders.ActiveDirectoryAndOkta)user.PasswordPolicy.PasswordProvider).OktaUrl;
					apigeeUrl = ((Common.Provider.PasswordProviders.ActiveDirectoryAndOkta)user.PasswordPolicy.PasswordProvider).ApigeeUrl;
				}
				else if (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.FormsAndOkta)
				{
					oktaUrl = ((Common.Provider.PasswordProviders.FormsAndOkta)user.PasswordPolicy.PasswordProvider).OktaUrl;
					apigeeUrl = ((Common.Provider.PasswordProviders.FormsAndOkta)user.PasswordPolicy.PasswordProvider).ApigeeUrl;
				}
				if (!string.IsNullOrWhiteSpace(oktaUrl) && !string.IsNullOrWhiteSpace(apigeeUrl))
				{
					Apigee apigee = new Apigee(ConfigurationManager.AppSettings["apigeeId"], Database.GetMyNextepConnectionSring(), apigeeUrl);
					string apigeeResponse = apigee.CallApigeeApi();
					if (string.IsNullOrEmpty(apigeeResponse))
					{
						throw new ApigeeException("AuthenticateToapigee()_ Failied.");
					}
					else
					{
						Okta.ApigeeAuthToken = apigeeResponse;
					}
					Tuple<HttpStatusCode, string, string> oktaUser = Okta.LookupOktaUserByEmailWithOktaStatus(user.UserName, oktaUrl);
					if (oktaUser.Item1 == HttpStatusCode.OK && !string.IsNullOrEmpty(oktaUser.Item2))
					{
						Okta.UnlockUserAccount(oktaUser.Item2, oktaUrl);
						lblMfaNotification.Visible = true;
						lblMfaNotification.Text = "MFA Account Unlocked";
					}
					else
					{
						throw new OktaException($"LookupOktaUserByEmail() failed with code {oktaUser.Item1}");
					}
				}
				else
				{
					throw new Exception("Okta or Apigee Url Not Found for Password Policy");
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void lnkUserSMS_Click(object sender, EventArgs e)
		{
			lblMfaNotification.Visible = false;
			Common.API.Users user = new Common.API.Users(ViewState["userName"].ToString());

			SmsProvider sms = new SmsProvider();
			sms.SendSMS($"{txtUserSMSAreaCode.Text}{txtUserSMSPrefix.Text}{txtUserSMSNumber.Text}", "This is a test message");
			string connString = Database.GetTransDBConnectionString(user.CompanyId);
			WriteSmsToDatabase smsWriter = new WriteSmsToDatabase(CurrentLocation.LocationId, SmsContext.LocationMessages, "Sent", string.Empty, connString);
			smsWriter.Save();
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			btnAddUser.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnSendWelcome.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
			btnUserSave.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
		}


		//This is used to not run a full search when page is loaded for the first time
		//and they are doing a full user search (so company is not a filter criteria at first)
		//Otherwise when sort is called due to default sort being set, the search would be fired
		protected bool FirstTimeLoading
		{
			get
			{
				if (ViewState["FirstTimePageLoadingUserSearch"] != null)
				{
					return (bool)ViewState["FirstTimePageLoadingUserSearch"];
				}
				else
				{
					return false;
				}
			}
			set
			{
				ViewState["FirstTimePageLoadingUserSearch"] = value;
			}
		}

		protected NEXTEP.Gateway.Common.API.Users FullUserSearchSelectedUser
		{
			get
			{
				if (Session["FullUserSearchSelectedUser"] != null)
				{
					return (NEXTEP.Gateway.Common.API.Users)Session["FullUserSearchSelectedUser"];
				}
				else
				{
					return null;
				}
			}
			set
			{
				Session["FullUserSearchSelectedUser"] = value;
			}
		}

		protected void dgUsers_PreRender(object sender, EventArgs e)
		{
			if (FullUserSearch)
			{
				dgUsers2.Columns.FindByUniqueName("SecurityProfile").Visible = false;
			}

		}

		/// <summary>
		/// if the selected user's company is using Duo security. this will create a bypass code that will allow the selected user to log in without a phone
		/// </summary>
		protected void btnCreateDuoByPass_Click(object sender, EventArgs e)
		{
			try
			{
				lblMfaNotification.Visible = false;
				Common.API.Users user = new Common.API.Users(ViewState["userName"].ToString());
				string bypassCode = user.CreateDuoBypassCode();
				if (string.IsNullOrEmpty(bypassCode))
				{
					base.AddNotificationError(Resources.ErrorMessages.Users_DuoBypassCodeNotCreated);
				}
				else
				{
					base.AddNotificationMsg(Resources.NotificationMessages.Users_NewBypassCode_Title, string.Format(Resources.NotificationMessages.Users_NewBypassCode, user.UserName));

					string emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(Common.Utilities.EmailTemplate.DuoBypassCode);
					string emailSubject = Resources.NotificationMessages.Users_DuoByPasssEmailSubject;

					emailBody = emailBody.Replace("FIRSTNAME", user.FirstName);
					emailBody = emailBody.Replace("LASTNAME", user.LastName);
					emailBody = emailBody.Replace("DUOBYPASS", bypassCode);

					Common.Utilities.Email.SendEmail(Common.Utilities.Email.DefaultFromEmail, user.UserName, emailSubject, emailBody);
				}
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		protected void chkSalesRep_CheckedChanged(object sender, EventArgs e)
		{
			trCommission.Visible = chkSalesRep.Checked;
			divTabs.Visible = chkSalesRep.Checked;
		}



		protected bool HasSalesPermission()
		{
			if (_hasSales == null)
			{
				_hasSales = CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_LocationSales) != Common.Enumerations.PermissionRights.None;
			}

			return _hasSales.Value;
		}

		protected void btnUserTab_Click(object sender, EventArgs e)
		{
			HandleTab(tabEdit);
		}

		#region Location SALES table logic

		protected void grdSales_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
		{
			try
			{
				if (btnSalesTab.Visible && ViewState["userId"] != null)
				{
					grdSales.DataSource = Common.API.UserSalesQuota.GetQuotas(new Guid(ViewState["userId"].ToString()), null);
				}
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		protected void grdSales_DeleteCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				SalesRepQuotaEdit userControl = null;
				if (e.Item is GridDataItem)
				{
					userControl = (SalesRepQuotaEdit)((GridDataItem)e.Item).EditFormItem.FindControl(GridEditFormItem.EditFormUserControlID);
				}
				else
				{
					userControl = (SalesRepQuotaEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);
				}

				if (userControl.UserSalesQuotaId != null)
				{
					Common.API.UserSalesQuota.Delete(userControl.UserSalesQuotaId.Value);
				}

				grdSales.Rebind();
				e.Item.Edit = false;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		protected void grdSales_InsertCommand(object sender, GridCommandEventArgs e)
		{
			SaveSales(e);
		}

		protected void grdSales_UpdateCommand(object sender, GridCommandEventArgs e)
		{
			SaveSales(e);
		}

		private void SaveSales(GridCommandEventArgs e)
		{
			try
			{
				if (this.IsReadOnly)
				{
					e.Canceled = true;
					return;
				}
				GridEditableItem editedItem = e.Item as GridEditableItem;
				SalesRepQuotaEdit userControl = (SalesRepQuotaEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

				string error = userControl.GetValidationError();
				if (error.Length > 0)
				{
					base.AddNotificationError(error);
					e.Canceled = true;
					return;
				}

				userControl.Save(new Guid(ViewState["userId"].ToString()));
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		protected void grdSales_ItemCommand(object sender, GridCommandEventArgs e)
		{
			try
			{
				if (grdSales.EditItems.Count > 0 && e.CommandName == "InitInsert")
				{
					e.Canceled = true;
				}
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		protected void btnSalesTab_Click(object sender, EventArgs e)
		{
			try
			{
				if (CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_LocationSales) == Common.Enumerations.PermissionRights.None)
				{
					//sanity
					btnSalesTab.Visible = false;
					tabSales.Visible = false;
				}
				else
				{

					bool saved = true;
					if (ViewState["userId"] == null)
					{
						saved = SaveUser(false);
					}


					if (saved)
					{
						grdSales.Rebind(); //always bind on show.
						HandleTab(tabSales);
						//    tdLocationSaveCancelButtons.Visible = true;
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
			}
		}

		#endregion

		protected void HandleTab(Panel showTab)
		{
			if (showTab.ClientID == tabEdit.ClientID)
			{
				lblTitle.Text = "Edit User";
			}
			else if (showTab.ClientID == tabSales.ClientID)
			{
				lblTitle.Text = "Sales Quotas";
			}
			tabEdit.Visible = false;
			tabSales.Visible = false;
			showTab.Visible = true;
			lblMfaNotification.Visible = false;
		}


	}
}
