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
using NEXTEP.Gateway.Common.Enumerations;
using static NEXTEP.Common.MFA.Apigee;
using NEXTEP.Common.MFA;
using NEXTEP.Gateway.Common.Utilities;
using System.Collections.Generic;
using NEXTEP.Common.MFA.Models;
using System.Data.SqlClient;
using System.Net.Http;
using System.Net;

namespace NEXTEP.Gateway.Web.Account
{
    public partial class AccountSettings : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            StateProvinceDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();

            if (!IsPostBack)
            {
                LoadControls();
                btnChangePassword.Visible = (CurrentUser.PasswordPolicy.PasswordProvider.AllowPasswordChange);
                tblSettings.Visible = true;
                tblMFA.Visible = false;
            }
            if (CurrentUser.PasswordPolicy.PasswordProvider.Authentication == AuthenticationType.ActiveDirectoryAndOkta || CurrentUser.PasswordPolicy.PasswordProvider.Authentication == AuthenticationType.FormsAndOkta)
            {
                GetFactorStatusForUser();
                standardNav.Visible = true;
                tblMFA.Visible = false;
            }
            else
            {
                standardNav.Visible = false;
            }

            if (Session["mfaEnrollment"] != null && (bool)Session["mfaEnrollment"] == true)
            {
                tblMFA.Visible = false;
                tblSettings.Visible = false;
                tblActivate.Visible = true;
                btnUserSave.Visible = false;
                lblTitle.Text = "Complete Your Activation";
                if (Session["attemptCount"] != null && (int)Session["attemptCount"] > 0)
                {
                    OktaActivateErrorLabel.Visible = true;
                }
            }
            else
            {
                btnUserSave.Visible = true;
                lblTitle.Text = "Edit Your Account Settings";
            }

        }

        private void LoadControls()
        {
            txtUserFirstName.Text = CurrentUser.FirstName;
            txtUserLastName.Text = CurrentUser.LastName;
            txtUserAddressLine1.Text = CurrentUser.AddressLine1;
            txtUserAddressLine2.Text = CurrentUser.AddressLine2;
            txtUserCity.Text = CurrentUser.City;
            ddlUserStateProvince.DataBind();

            ListItem stateProvince = ddlUserStateProvince.Items.FindByValue(CurrentUser.State);
            if (stateProvince != null)
                ddlUserStateProvince.SelectedValue = stateProvince.Value;
            txtUserPostalCode.Text = CurrentUser.PostalCode;
            txtUserCountry.Text = CurrentUser.Country;

            // Parse out the phone number parts if there is enough data
            if (CurrentUser.Phone.Length >= 3)
            {
                txtUserPhoneAreaCode.Text = CurrentUser.Phone.Substring(0, 3);
            }
            else
            {
                txtUserPhoneAreaCode.Text = string.Empty;
            }

            if (CurrentUser.Phone.Length >= 6)
            {
                txtUserPhonePrefix.Text = CurrentUser.Phone.Substring(3, 3);
            }
            else
            {
                txtUserPhonePrefix.Text = string.Empty;
            }

            if (CurrentUser.Phone.Length >= 10)
            {
                txtUserPhoneNumber.Text = CurrentUser.Phone.Substring(6);
            }
            else
            {
                txtUserPhoneNumber.Text = string.Empty;
            }

            if (CurrentUser.SMS.Length >= 3)
            {
                txtUserSMSAreaCode.Text = CurrentUser.SMS.Substring(0, 3);
            }
            else
            {
                txtUserSMSAreaCode.Text = string.Empty;
            }
            if (CurrentUser.SMS.Length >= 6)
            {
                txtUserSMSPrefix.Text = CurrentUser.SMS.Substring(3, 3);
            }
            else
            {
                txtUserSMSPrefix.Text = string.Empty;
            }

            if (CurrentUser.SMS.Length >= 10)
            {
                txtUserSMSNumber.Text = CurrentUser.SMS.Substring(6);
            }
            else
            {
                txtUserSMSNumber.Text = string.Empty;
            }
        }

        private void GetFactorStatusForUser()
        {
            try
            {
                GetApigeeAuthtoken();
                List<OktaFactorModel> userFactors = GetFactorsForUser();
                SetupFactorControls(userFactors);
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(Log.LogLevel.Informational, $"GetFactorStatusForUser(): Error getting factors for user: {CurrentUser.UserName}");
                Common.API.Logger.Publish(ex);
            }
        }

        private List<OktaFactorModel> GetFactorsForUser()
        {
            string oktaUrl = GetOktaUrl();
            string oktaUserId = Okta.LookupOktaUserByEmail(CurrentUser.UserName, oktaUrl).Item2;
            List<OktaFactorModel> userFactors = Okta.GetFactorsForUser(oktaUserId, oktaUrl).Item2;
            return userFactors;
        }

        private void GetApigeeAuthtoken()
        {
            string apigeeUrl = string.Empty;

            if (CurrentUser.PasswordPolicy.PasswordProvider.Authentication == AuthenticationType.ActiveDirectoryAndOkta)
            {
                apigeeUrl = ((Common.Provider.PasswordProviders.ActiveDirectoryAndOkta)CurrentUser.PasswordPolicy.PasswordProvider).ApigeeUrl;
            }
            else if (CurrentUser.PasswordPolicy.PasswordProvider.Authentication == AuthenticationType.FormsAndOkta)
            {
                apigeeUrl = ((Common.Provider.PasswordProviders.FormsAndOkta)CurrentUser.PasswordPolicy.PasswordProvider).ApigeeUrl;
            }

            Apigee apigee = new Apigee(ConfigurationManager.AppSettings["apigeeId"], Database.GetMyNextepConnectionSring(), apigeeUrl);
            Okta.ApigeeAuthToken = apigee.CallApigeeApi();
        }

        private void SetupFactorControls(List<OktaFactorModel> userFactors)
        {
            if (userFactors.Count > 0)
            {
                foreach (OktaFactorModel factor in userFactors)
                {
                    ProcessFactorControlSettings(factor);
                }
            }
            else
            {
                EmailFactorStatus.Text = "INACTIVE";
                SmsFactorStatus.Text = "INACTIVE";
                EmailFactorStatus.ForeColor = System.Drawing.Color.Red;
                SmsFactorStatus.ForeColor = System.Drawing.Color.Red;
                ResetEmailFactorBtn.Visible = false;
                ResetSmsFactorBtn.Visible = false;
                EnrollEmailFactorBtn.Visible = true;
                EnrollSmsFactorBtn.Visible = true;
            }
        }

        private void ProcessFactorControlSettings(OktaFactorModel factor)
        {
            EnrollEmailFactorBtn.CommandArgument = "email";
            EnrollSmsFactorBtn.CommandArgument = "sms";
            switch (factor.factorType.ToLower())
            {
                case "email":
                    EmailFactorStatus.Text = factor.status;
                    if (factor.status.ToLower() == "active" || factor.status.ToLower() == "pending_activation")
                    {
                        EmailFactorStatus.ForeColor = System.Drawing.Color.Green;
                        ResetEmailFactorBtn.Visible = true;
                        EnrollEmailFactorBtn.Visible = false;
                        ResetEmailFactorBtn.CommandArgument = factor.id;
                    }
                    else
                    {
                        EmailFactorStatus.ForeColor = System.Drawing.Color.Red;
                        ResetEmailFactorBtn.Visible = false;
                        EnrollEmailFactorBtn.Visible = true;
                    }
                    break;
                case "sms":
                    SmsFactorStatus.Text = factor.status;
                    if (factor.status.ToLower() == "active" || factor.status.ToLower() == "pending_activation")
                    {
                        SmsFactorStatus.ForeColor = System.Drawing.Color.Green;
                        ResetSmsFactorBtn.Visible = true;
                        EnrollSmsFactorBtn.Visible = false;
                        ResetSmsFactorBtn.CommandArgument = factor.id;
                    }
                    else
                    {
                        SmsFactorStatus.ForeColor = System.Drawing.Color.Red;
                        ResetSmsFactorBtn.Visible = false;
                        EnrollSmsFactorBtn.Visible = true;
                    }
                    break;
                default:
                    break;
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            //no security required to get here. just need be logged in.
            get { return Common.Enumerations.Permissions.None; }
        }

        protected void btnUserSave_Click(object sender, EventArgs e)
        {
            try
            {
                bool smsChanged = CurrentUser.SMS != txtUserSMSAreaCode.Text + txtUserSMSPrefix.Text + txtUserSMSNumber.Text;
                CurrentUser.FirstName = txtUserFirstName.Text;
                CurrentUser.LastName = txtUserLastName.Text;
                CurrentUser.AddressLine1 = txtUserAddressLine1.Text;
                CurrentUser.AddressLine2 = txtUserAddressLine2.Text;
                CurrentUser.City = txtUserCity.Text;
                CurrentUser.State = ddlUserStateProvince.SelectedValue;
                CurrentUser.Country = txtUserCountry.Text;
                CurrentUser.PostalCode = txtUserPostalCode.Text;
                CurrentUser.Phone = txtUserPhoneAreaCode.Text + txtUserPhonePrefix.Text + txtUserPhoneNumber.Text;
                CurrentUser.SMS = txtUserSMSAreaCode.Text + txtUserSMSPrefix.Text + txtUserSMSNumber.Text;
                CurrentUser.Save();

                if (CurrentUser.PasswordPolicy.PasswordProvider.Authentication == AuthenticationType.ActiveDirectoryAndOkta || CurrentUser.PasswordPolicy.PasswordProvider.Authentication == AuthenticationType.FormsAndOkta)
                {
                    string oktaUrl = GetOktaUrl();

                    string oktaUserId = Okta.LookupOktaUserByEmail(CurrentUser.UserName, oktaUrl).Item2;
                    List<OktaFactorModel> userFactors = GetFactorsForUser();
                    foreach (OktaFactorModel factor in userFactors)
                    {
                        if (factor.factorType.ToLower() == "sms")
                        {
                            if (string.IsNullOrEmpty(CurrentUser.SMS) || smsChanged)
                            {
                                Okta.ResetSingleFactor(oktaUserId, factor.id, oktaUrl, HttpMethod.Delete);
                                userFactors = GetFactorsForUser();
                                if (userFactors.Count == 0)
                                {
                                    Response.Redirect("~/LogOut.aspx");
                                }
                            }
                            Okta.UpdateOktaUserProfile(CurrentUser.FirstName, CurrentUser.LastName, CurrentUser.UserName, CurrentUser.SMS, oktaUrl);
                        }
                    }
                }

                Response.Redirect("../../Default.aspx", true);

            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            Response.Redirect("../../ChangePassword.aspx?back=web/account/accountsettings.aspx", true);
        }

        protected void ResetAllFactors_Click(object sender, EventArgs e)
        {
            try
            {
                GetApigeeAuthtoken();
                string oktaUrl = GetOktaUrl();

                string oktaUserId = Okta.LookupOktaUserByEmail(CurrentUser.UserName, oktaUrl).Item2;
                Okta.ResetAllFactorsForUser(oktaUserId, oktaUrl, HttpMethod.Post);
                Response.Redirect("~/LogOut.aspx");
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(Log.LogLevel.Informational, $"ResetAllFactors_click() Failed for user {CurrentUser.UserName}");
                Common.API.Logger.Publish(ex);
            }
        }

        protected void ResetSingleFactorForUser(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string factorId = btn.CommandArgument;
            GetApigeeAuthtoken();
            string oktaUrl = GetOktaUrl();

            string oktaUserId = Okta.LookupOktaUserByEmail(CurrentUser.UserName, oktaUrl).Item2;
            List<OktaFactorModel> userFactors = GetFactorsForUser();
            foreach (OktaFactorModel factor in userFactors)
            {
                if (factor.id == factorId)
                {
                    Okta.ResetSingleFactor(oktaUserId, factor.id, oktaUrl, HttpMethod.Delete);
                }
            }

            userFactors = GetFactorsForUser();
            if (userFactors.Count == 0) //If the user deactived their last factor. They need to be logged out and reenroll. 
            {
                Response.Redirect("~/LogOut.aspx");
            }

            Response.Redirect("~/Web/Account/AccountSettings.aspx");
        }

        protected void EnrollFactorForUser(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string factorType = btn.CommandArgument;
            string email = CurrentUser.UserName;
            string sms = CurrentUser.SMS;
            GetApigeeAuthtoken();
            string oktaUrl = GetOktaUrl();
            string oktaUserId = Okta.LookupOktaUserByEmail(CurrentUser.UserName, oktaUrl).Item2;
            Tuple<HttpStatusCode, string, string> oktaResp = null;
            if (factorType.ToLower() == "sms")
            {
                if (string.IsNullOrEmpty(CurrentUser.SMS) || CurrentUser.SMS.Length != 10)
                {
                    SmsEnrollError.Visible = true;
                }
                else
                {
                    oktaResp = Okta.EnrollInFactorWithStatusReturn(oktaUserId, factorType, oktaUrl, null, CurrentUser.SMS);
                }
            }
            else if (factorType.ToLower() == "email")
            {
                oktaResp = Okta.EnrollInFactorWithStatusReturn(oktaUserId, factorType, oktaUrl, CurrentUser.UserName);
            }

            if (oktaResp != null && oktaResp.Item1 == HttpStatusCode.OK)
            {
                if (oktaResp.Item3.ToLower() == "active")
                {
                    Response.Redirect("~/Web/Account/AccountSettings.aspx");
                }
                else
                {
                    tblMFA.Visible = false;
                    tblActivate.Visible = true;
                    Session["mfaEnrollment"] = true;
                    Session["oktaEnrollFactor"] = oktaResp.Item2;
                    if (factorType.ToLower() == "email")
                    {
                        lblActivate.Text = "Please Check Your Email For the Code.";
                    }
                    else
                    {
                        lblActivate.Text = "Please Check Your Cell Phone For the Code.";
                    }
                }
            }
            else
            {
                Common.API.Logger.Publish(Log.LogLevel.Informational, $"Error Activating Factor for {CurrentUser.UserName} factor type {factorType.ToLower()}");
            }

            Response.Redirect("~/Web/Account/AccountSettings.aspx");
        }

        protected void OktaActivateFactor(object sender, EventArgs e)
        {
            try
            {
                TextBox passcodeInput = tblActivate.FindControl("OktaActivateInput") as TextBox;

                string oktaUrl = GetOktaUrl();
                string oktaUserId = Okta.LookupOktaUserByEmail(CurrentUser.UserName, oktaUrl).Item2;
                Tuple<HttpStatusCode, string> activateFactorResponse = Okta.ActivateFactorForUser(oktaUserId, passcodeInput.Text, Session["oktaEnrollFactor"].ToString(), oktaUrl);
                if (activateFactorResponse.Item1 == HttpStatusCode.OK)
                {
                    Session["mfaEnrollment"] = false;
                    Session["oktaEnrollFactor"] = null;
                    Session["attemptCount"] = null;
                }
                else
                {
                    int attemptCount = 0;
                    if (Session["attemptCount"] != null)
                    {
                        attemptCount = (int)Session["attemptCount"];
                    }
                    attemptCount++;
                    passcodeInput.Text = "";

                    if (attemptCount > 5)
                    {
                        Session["attemptCount"] = 0;
                        Common.API.Logger.Publish(Log.LogLevel.Informational, $"Error Activating Factor:  Five Failed Passcode Attempts for {Session["UserName"].ToString()}. Account is locked.");
                        Session["oktaError"] = true;
                        Session["oktaActivateError"] = true;
                        Response.Redirect("~/LogOut.aspx");
                    }

                    Session["attemptCount"] = attemptCount;

                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"Error Activating Factor for {CurrentUser.UserName} ");
                }
            }
            catch (Exception ex)
            {
                OktaActivateErrorLabel.Visible = true;
                Common.API.Logger.Publish(ex);
                Response.Redirect("~/Web/Account/AccountSettings.aspx");
            }
            Response.Redirect("~/Web/Account/AccountSettings.aspx");
        }

        protected void OktaRequestResendActivation(object sender, EventArgs e)
        {
            try
            {
                string factorId = Session["oktaEnrollFactor"].ToString();
                if (string.IsNullOrWhiteSpace(factorId))
                {
                    factorId = Session["factorId"].ToString();
                }

                Tuple<HttpStatusCode, string> oktaResponse = Okta.ResendEnrollment(Session["oktaUserId"].ToString(), factorId, Session["oktaUrl"].ToString());
                if (oktaResponse.Item1 == HttpStatusCode.OK)
                {
                    Session["AwaitingOktaChalengeResponse"] = "false";
                    Session["factorId"] = factorId;
                    Response.Redirect("~/Login.aspx?okta=true");
                }
                else
                {
                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"OktaRequestChallenge(): Error obtaining challenge from Okta. Okta Returned HttpStatusCode {oktaResponse.Item1}");
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {

        }

        protected void btnSettings_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Edit Your Account Settings";
            tblSettings.Visible = true;
            tblMFA.Visible = false;
        }

        protected void btnMFA_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Passcode Delivery Options";
            tblSettings.Visible = false;
            tblMFA.Visible = true;
        }

        private string GetOktaUrl()
        {
            string oktaUrl = string.Empty;
            if (CurrentUser.PasswordPolicy.PasswordProvider.Authentication == AuthenticationType.ActiveDirectoryAndOkta)
            {
                oktaUrl = ((Common.Provider.PasswordProviders.ActiveDirectoryAndOkta)CurrentUser.PasswordPolicy.PasswordProvider).OktaUrl;
            }
            else if (CurrentUser.PasswordPolicy.PasswordProvider.Authentication == AuthenticationType.FormsAndOkta)
            {
                oktaUrl = ((Common.Provider.PasswordProviders.FormsAndOkta)CurrentUser.PasswordPolicy.PasswordProvider).OktaUrl;
            }
            return oktaUrl;
        }
    }
}
