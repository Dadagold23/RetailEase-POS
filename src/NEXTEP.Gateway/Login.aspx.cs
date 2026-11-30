using System;
using System.Configuration;
using System.Collections.Generic;
using System.Security.Claims;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.IO;
using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.Provider;
using NEXTEP.Common.MFA;
using static NEXTEP.Common.MFA.Apigee;
using static NEXTEP.Common.MFA.Okta;
using System.Net;
using NEXTEP.Common.MFA.Models;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Common.MFA.Utilities;
using System.Data.SqlClient;

namespace NEXTEP.Gateway
{
    public partial class Login : System.Web.UI.Page
    {
        private const string USER_NAME_COOKIE = "LOGIN_USERNAME";
        private const string USER_TRACKING_COOKIE = "PRIOR_LOGIN";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                //LoadWithVersioning
                Page.Header.Controls.Add(new LiteralControl($"<script type=\"text/javascript\" src=\"Scripts/common.js?{DateTime.Now.ToString("MMddyyyy")}\" /></script>"));
                Page.Header.Controls.Add(new LiteralControl($"<script type=\"text/javascript\" src=\"Scripts/login.js?{DateTime.Now.ToString("MMddyyyy")}\" /></script>"));
                Page.Header.Controls.Add(new LiteralControl($"<script type=\"text/javascript\" src=\"Scripts/bootstrap.js?{DateTime.Now.ToString("MMddyyyy")}\" /></script>"));
                Page.Header.Controls.Add(new LiteralControl($"<link rel=\"stylesheet\" href=\"Style/site2015.css?{DateTime.Now.ToString("MMddyyyy")}\" type=\"text/css\" />"));
                Page.Header.Controls.Add(new LiteralControl($"<link rel=\"stylesheet\" href=\"Style/login.css?{DateTime.Now.ToString("MMddyyyy")}\" type=\"text/css\" />"));
                Page.Header.Controls.Add(new LiteralControl($"<link rel=\"stylesheet\" href=\"Style/bootstrap.css?{DateTime.Now.ToString("MMddyyyy")}\" type=\"text/css\" />"));
                if (!Page.IsPostBack)
                {
                    if (Request.Url.AbsoluteUri.IndexOf(".axd") > 0)
                    {
                        Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Non NEXTEP resource caused redirect to login. Bail out: " + Request.Url.AbsoluteUri);
                        return;
                    }

                    //MFA Login. Duo or Okta
                    if (Request.QueryString["duo2"] != null && Session["DUOUSERNAME"] != null)
                    {
                        //validate the duo response...
                        string sigReqponse = Request.Form["sig_response"];
                        string verifyResponse = Common.Provider.Duo.DuoWeb.VerifyResponse(DuoProvider.DuoWebAPISettings.DuoIntegrationKey,
                                                                                    DuoProvider.DuoWebAPISettings.DuoSecretKey,
                                                                                    DuoProvider.DuoWebAPISettings.DuoIntegrationSecretKey,
                                                                                    sigReqponse);

                        if (!string.IsNullOrEmpty(verifyResponse) && verifyResponse == Session["DUOUSERNAME"].ToString())
                        {
                            //approved!
                            string userName = Session["DUOUSERNAME"].ToString();
                            Session["DUOUSERNAME"] = null;
                            System.Web.Security.FormsAuthentication.SetAuthCookie(userName, true);

                            LoginUserAndRedirect(userName);
                        }
                        else
                        {
                            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "DUO returned sig response of: " + sigReqponse + ", but validated user name doesn't match user name saved: " + Session["DUOUSERNAME"].ToString());
                        }
                    }
                    else if (Request.QueryString["duo1"] != null && Session["DUOUSERID"] != null)
                    {
                        pnlDuo.Visible = true;
                        pnlLogin.Visible = false;
                        Session["DUOUSERID"] = null;
                    }
                    else if (Request.QueryString["okta"] != null && Session["oktaUrl"] != null && Request.QueryString["okta"] == "true")
                    {

                        if (Session["oktaNeedSmsNumber"] != null)
                        {
                            pnlOktaPhoneAdd.Visible = true;

                            if (Session["showPhoneError"] != null)
                            {
                                txtUserPhoneError.Visible = true;
                            }
                            pnlLogin.Visible = false;
                        }
                        else
                        {
                            pnlOktaPhoneAdd.Visible = false;
                            Tuple<bool, bool> success = ProcessOktaLogin();
                            if (!success.Item1)
                            {
                                if (success.Item2)
                                {
                                    ShowError("Error Processing Multifactor Request. Your Account Is Locked. Please wait 30 minutes and try again.");
                                }
                                else
                                {
                                    ShowError("Error Processing Multifactor Request. Please Contact Support.");
                                }
                            }
                        }
                    }

                    if (Session["oktaError"] != null && (bool)Session["oktaError"] == true)
                    {
                        if (Session["oktaActivateError"] != null && (bool)Session["oktaActivateError"] == true)
                        {
                            ShowError("Error Processing Multifactor Request: You have attempted to activate your multifactor authentication five times. Please try again.");
                        }
                        else
                        {
                            ShowError("Error Processing Multifactor Request: Your account is locked due to many failed passcode attempts. Please wait 30 minutes and try agian.");
                        }
                        Session["oktaActivateError"] = null;
                        Session["oktaError"] = false;
                    }

                    try
                    {
                        XmlDocument title = new XmlDocument();
                        title.Load(Server.MapPath("~/tooltip.xml"));
                        LoginLogo.Attributes["title"] = title.SelectSingleNode("tooltip").InnerText;
                    }
                    catch (Exception)
                    {

                    }

                    if (pnlLogin.Visible)
                    {
                        //if already authenticated, go to the default page. the user shouldn't be on this page if they are already logged in!
                        if (Request.IsAuthenticated && Request.UrlReferrer == null && Session["User"] != null)
                        {
                            Response.Redirect(pnlLogin.DestinationPageUrl);
                        }

                        Session.Clear();
                    }

                    TextBox usernameControl = pnlLogin.FindControl("UserName") as TextBox;

                    if (usernameControl != null)
                    {
                        //set focus to the correct control based on the cookie setting
                        if (Request.Cookies[USER_NAME_COOKIE] != null)
                        {
                            usernameControl.Text = Request.Cookies[USER_NAME_COOKIE].Value;
                        }

                        if (usernameControl.Text.Length > 0)
                        {
                            TextBox passwordControl = pnlLogin.FindControl("Password") as TextBox;
                            CheckBox rememberMe = pnlLogin.FindControl("chkRememberMe") as CheckBox;
                            if (passwordControl != null) Page.SetFocus(passwordControl);
                            if (rememberMe != null) rememberMe.Checked = true;
                        }
                        else
                        {
                            Page.SetFocus(usernameControl);
                        }
                    }

                    if (Request.QueryString["l"] != null && Request.QueryString["l"].Length > 0)
                    {
                        if (Request.QueryString["l"] == "none")
                        {
                            ShowError(Resources.ErrorMessages.Login_NoActiveLocations);
                        }
                        else
                        {
                            int lockoutMinutes = 10;
                            int.TryParse(Request.QueryString["l"], out lockoutMinutes);
                            ShowLockoutText(lockoutMinutes);
                        }
                    }
                }
            }
            catch (System.Threading.ThreadAbortException) { }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void ShowError(string message)
        {
            Label lblLockout = pnlLogin.FindControl("lblLockout") as Label;
            Label lblError = pnlLogin.FindControl("lblError") as Label;
            Literal FailureText = pnlLogin.FindControl("FailureText") as Literal;

            lblLockout.Visible = false;
            FailureText.Visible = false;
            lblError.Visible = true;

            lblError.Text = message;
        }

        private void ShowLockoutText(int minutes)
        {
            Label lblLockout = pnlLogin.FindControl("lblLockout") as Label;
            Literal FailureText = pnlLogin.FindControl("FailureText") as Literal;
            lblLockout.Visible = true;
            FailureText.Visible = false;
            if (minutes <= 0 || minutes > (60 * 24 * 7))
            {
                lblLockout.Text = string.Format(lblLockout.Text, ". Call support to unlock.");
            }
            else
            {
                lblLockout.Text = string.Format(lblLockout.Text, " for " + minutes + " minutes.");
            }
        }

        protected void pnlLogin_LoggedIn(object sender, EventArgs e)
        {
            try
            {
                TextBox usernameControl = pnlLogin.FindControl("UserName") as TextBox;
                CheckBox rememberMe = pnlLogin.FindControl("chkRememberMe") as CheckBox;

                if (rememberMe != null && rememberMe.Checked)
                {
                    if (usernameControl != null)
                    {
                        HttpCookie cookie = new HttpCookie(USER_NAME_COOKIE, usernameControl.Text);
                        cookie.Expires = DateTime.Now.AddDays(30);
                        Response.Cookies.Add(cookie);
                    }
                }
                else
                {
                    HttpCookie cookie = new HttpCookie(USER_NAME_COOKIE, "");
                    cookie.Expires = DateTime.Now.AddDays(90);
                    Response.Cookies.Add(cookie);
                }

                Logger.Publish(NEXTEP.Log.LogLevel.Informational, "User: " + usernameControl.Text + " logged in via login screen.");

                Users user = ((Users)Membership.Provider.GetUser(usernameControl.Text, true));

                userPasswordPolicy = null;

                //Bypass Duo if user is already logged in.
                //Needed for the WPF Menu previewer to be able to log in using both IE and Chrome without multiple Duo auth.
                //User PasswordPolicy returns overide or default company. 
                if (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.FormsPlusDuo)
                {
                    //trigger the next step in the Duo authentication
                    Session["DUOCOMPANYID"] = user.Company.CompanyId;
                    Session["DUOUSERID"] = user.UserId;
                    Session["DUOUSERNAME"] = user.UserName;

                    userPasswordPolicy = user.PasswordPolicy;

                    string sigReq = Common.Provider.Duo.DuoWeb.SignRequest(DuoProvider.DuoWebAPISettings.DuoIntegrationKey,
                                                                  DuoProvider.DuoWebAPISettings.DuoSecretKey,
                                                                  DuoProvider.DuoWebAPISettings.DuoIntegrationSecretKey,
                                                                  user.UserName);
                    Session["DUOSIGREQUEST"] = sigReq;
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Performing DUO authentication step 2 for User: " + usernameControl.Text + ", sign request: " + sigReq);

                    Response.Redirect("~/Login.aspx?duo1=true");
                }
                else if (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.ActiveDirectoryAndOkta)
                {
                    Session["OktaUser"] = user;
                    Session["oktaUrl"] = ((Common.Provider.PasswordProviders.ActiveDirectoryAndOkta)user.PasswordPolicy.PasswordProvider).OktaUrl;
                    Session["apigeeUrl"] = ((Common.Provider.PasswordProviders.ActiveDirectoryAndOkta)user.PasswordPolicy.PasswordProvider).ApigeeUrl;
                    Session["UserName"] = user.UserName;
                    Session["UserSms"] = user.SMS;
                    Response.Redirect("~/Login.aspx?okta=true");
                }
                else if (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.FormsAndOkta)
                {
                    Session["OktaUser"] = user;
                    Session["oktaUrl"] = ((Common.Provider.PasswordProviders.FormsAndOkta)user.PasswordPolicy.PasswordProvider).OktaUrl;
                    Session["apigeeUrl"] = ((Common.Provider.PasswordProviders.FormsAndOkta)user.PasswordPolicy.PasswordProvider).ApigeeUrl;
                    Session["UserName"] = user.UserName;
                    Session["UserSms"] = user.SMS;
                    Response.Redirect("~/Login.aspx?okta=true");
                }
                else
                {
                    LoginUserAndRedirect(usernameControl.Text);
                }


            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void LoginUserAndRedirect(string userName)
        {

            try
            {
                Users user = ((Users)Membership.Provider.GetUser(userName, true));
                int sessionTimout = user.PasswordPolicy.SessionTimeout;
                Session.Timeout = sessionTimout; //set the session timeout based on the user's company
                Session["UserName"] = user.UserName;
                Session["User"] = user;
                Users.LogUserLogin(user, Context, Users.LoginSource.Mynextep);

                //if this is the users first log in then navigate to the "change password page"
                if (user.PasswordPolicy.PasswordProvider.Authentication == Common.Enumerations.AuthenticationType.Forms && user.ChangePasswordOnNextLogin)
                {
                    Response.Redirect("ChangePassword.aspx");
                }

                //there is a redirect then try to use it and go there.
                if (Request.QueryString["ref"] != null)
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    sb.Append("?");

                    foreach (string key in Request.QueryString.AllKeys)
                    {
                        if (key != "ref")
                        {
                            sb.Append("&");
                            sb.Append(key);
                            sb.Append("=");
                            sb.Append(Request.QueryString[key]);
                        }
                    }

                    Response.Redirect(Request.QueryString["ref"] + sb.ToString());
                }
                List<Claim> claims = new List<Claim>();
                claims.Add(new Claim(ClaimTypes.Name, user.UserName));
                claims.Add(new Claim(ClaimTypes.NameIdentifier, "userName"));
                ClaimsIdentity id = new ClaimsIdentity(claims,
                                            DefaultAuthenticationTypes.ApplicationCookie);

                IOwinContext ctx = Request.GetOwinContext();
                IAuthenticationManager authenticationManager = ctx.Authentication;

                CheckUserTrackingCookie();
                authenticationManager.SignIn(id);

                Response.Redirect("~/DEFAULT.ASPX");
            }
            catch (System.Threading.ThreadAbortException)
            {

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                if (ex is ApigeeException || ex is OktaException)
                {
                    Response.Redirect("~/LogOut.aspx");
                }
            }
        }

        private void CheckUserTrackingCookie()
        {
            bool sendCookieEmail = false;
            HttpCookie cookie = null;

            Users user = (Users)Session["User"];

            if (Request.Cookies[USER_TRACKING_COOKIE] != null)
            {
                // We need to get the cookie and update its time.
                cookie = Request.Cookies[USER_TRACKING_COOKIE];

                if (cookie == null)
                {
                    sendCookieEmail = true;
                }
                else
                {
                    // Need to check the value of the cookie to see if the emails match
                    string sUsername = StringUtility.Base64Decode(cookie.Value);

                    if (user.UserName == sUsername)
                    {
                        sendCookieEmail = false;
                    }
                    else
                    {
                        sendCookieEmail = true;
                    }
                }
            }
            else
            {
                sendCookieEmail = true;
            }

            CreateUserTrackingCookie(sendCookieEmail);
        }

        private void CreateUserTrackingCookie(bool shouldSendEmail)
        {
            string sUsername = "";
            Users user = (Users)Session["User"];

            sUsername = StringUtility.Base64Encode(user.UserName);

            HttpCookie cookie = new HttpCookie(USER_TRACKING_COOKIE, sUsername);

            cookie.Domain = Request.Url.Host;
            cookie.Expires = DateTime.Now.AddDays(90);
            cookie.HttpOnly = true;
            cookie.Secure = Request.IsSecureConnection;

            Response.Cookies.Add(cookie);

            if (shouldSendEmail)
            {
                UserAgentInfo uai = new UserAgentInfo((Users)Session["User"], Request.UserAgent, GetRequestIp());

                System.Threading.ThreadPool.QueueUserWorkItem(SendNewDeviceEmail, uai);
                //Add logic to force new mfa (new device login)
            }
        }

        private void SendNewDeviceEmail(object state)
        {
            string subject = "";
            string location = "";
            string browserOs = "";
            string emailBody = "";

            UAParser.Parser uaParser = null;

            UserAgentInfo uai = (UserAgentInfo)state;

            try
            {
                if (uai != null)
                {
                    subject = NEXTEP.Gateway.Properties.Settings.Default.USER_NEW_DEVICE_SUBJECT;
                    emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(NEXTEP.Gateway.Common.Utilities.EmailTemplate.UserNewDevice);

                    uaParser = UAParser.Parser.GetDefault();

                    if (uaParser != null)
                    {
                        UAParser.ClientInfo clInfo = uaParser.Parse(uai.UserAgent);

                        Geolocation glLocation = Geolocation.GetGeolocation(uai.IP);

                        browserOs = string.Format("{0} on {1}", clInfo.UserAgent.Family, clInfo.OS.Family);

                        // Developers running this locally will have an IP of ::1, which Geolocation will return null.
                        //      This error just puts unecessary noise in our logs.
                        if (glLocation != null)
                        {
                            location = string.Format("{0}, {1}, {2}", glLocation.city, glLocation.region_name, glLocation.country_name);
                        }

                        subject = subject.Replace("[BROWSER/OS]", browserOs);

                        emailBody = emailBody.Replace("[BROWSER/OS]", browserOs);
                        emailBody = emailBody.Replace("[EMAIL]", uai.User.UserName);
                        //emailBody = emailBody.Replace("[LOCATION]", location);
                    }

                    Common.Utilities.Email.SendEmail(NEXTEP.Gateway.Common.Utilities.Email.DefaultFromEmail, uai.User.UserName, subject, emailBody);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "SendNewDeviceEmail Failed");
                Logger.Publish(ex);
            }
        }

        private void SendLockingEmail(object state)
        {
            string subject = "";
            string location = "";
            string browserOs = "";
            string emailBody = "";

            UAParser.Parser uaParser = null;

            UserAgentInfo uai = (UserAgentInfo)state;

            try
            {
                if (uai != null)
                {
                    subject = NEXTEP.Gateway.Properties.Settings.Default.USER_LOCKED_SUBJECT;
                    emailBody = NEXTEP.Gateway.Common.Utilities.EmailTemplateManager.GetTemplate(NEXTEP.Gateway.Common.Utilities.EmailTemplate.UserLocked);

                    uaParser = UAParser.Parser.GetDefault();

                    if (uaParser != null)
                    {
                        UAParser.ClientInfo clInfo = uaParser.Parse(uai.UserAgent);

                        Geolocation glLocation = Geolocation.GetGeolocation(uai.IP);

                        browserOs = string.Format("{0} on {1}", clInfo.UserAgent.Family, clInfo.OS.Family);
                        if (glLocation != null)
                        {
                            location = string.Format("{0}, {1}, {2}", glLocation?.city, glLocation?.region_name, glLocation?.country_name);
                        }

                        subject = subject.Replace("[BROWSER/OS]", browserOs);

                        emailBody = emailBody.Replace("[BROWSER/OS]", browserOs);
                        emailBody = emailBody.Replace("[EMAIL]", uai.User.UserName);
                        //emailBody = emailBody.Replace("[LOCATION]", location);
                    }

                    Common.Utilities.Email.SendEmail(NEXTEP.Gateway.Common.Utilities.Email.DefaultFromEmail, uai.User.UserName, subject, emailBody);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "SendLockingEmail Failed");
                Logger.Publish(ex);
            }
        }

        private string GetRequestIp()
        {
            string ipList = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            //Logger.Publish(Log.LogLevel.Informational, "REMOTE_ADDR: " + Request.ServerVariables["REMOTE_ADDR"]);
            //Logger.Publish(Log.LogLevel.Informational, "HTTP_X_FORWARDED_FOR: " + Request.ServerVariables["HTTP_X_FORWARDED_FOR"]);
            //Logger.Publish(Log.LogLevel.Informational, "UserHostAddress: " + Request.UserHostAddress);

            if (!string.IsNullOrEmpty(ipList))
            {
                return ipList.Split(',')[0];
            }

            return Request.ServerVariables["REMOTE_ADDR"];
        }

        protected void pnlLogin_LoggingIn(object sender, LoginCancelEventArgs e)
        {
        }

        protected void pnlLogin_LoginError(object sender, EventArgs e)
        {
            try
            {
                TextBox usernameControl = pnlLogin.FindControl("UserName") as TextBox;

                if (Session["User_LockOutMinutes"] != null)
                {
                    int lockoutMinutes = 10;
                    int.TryParse(Session["User_LockOutMinutes"].ToString(), out lockoutMinutes);
                    ShowLockoutText(lockoutMinutes);
                    Session["User_LockOutMinutes"] = null;
                }

                try
                {
                    Users user = new Users(usernameControl.Text);
                    if (!user.IsApproved)
                    {
                        Users.LogUserFailedLogin(usernameControl.Text, Context, Users.LoginSource.Mynextep, Users.LoginFailureReason.UserNotActive);
                    }
                    else if (user.IsLockedOut)
                    {
                        UserAgentInfo uai = new UserAgentInfo(user, Request.UserAgent, GetRequestIp());

                        System.Threading.ThreadPool.QueueUserWorkItem(SendLockingEmail, uai);

                        Users.LogUserFailedLogin(usernameControl.Text, Context, Users.LoginSource.Mynextep, Users.LoginFailureReason.UserLockedOut);
                    }
                    else if (!user.AreLocationsActive)
                    {
                        Users.LogUserFailedLogin(usernameControl.Text, Context, Users.LoginSource.Mynextep, Users.LoginFailureReason.NoActiveLocations);
                        ShowError(Resources.ErrorMessages.Login_NoActiveLocations);
                    }
                    else if (user.Company == null && user.Company.SupportState != SupportStateType.Active)
                    {
                        Users.LogUserFailedLogin(usernameControl.Text, Context, Users.LoginSource.Mynextep, Users.LoginFailureReason.CompanyNotActive);
                        ShowError(Resources.ErrorMessages.Login_CompanyNotActive);
                    }
                    else
                    {
                        Users.LogUserFailedLogin(usernameControl.Text, Context, Users.LoginSource.Mynextep, Users.LoginFailureReason.InvalidUserNameOrPassword);
                    }
                }
                catch
                {
                    Users.LogUserFailedLogin(usernameControl.Text, Context, Users.LoginSource.Mynextep, Users.LoginFailureReason.InvalidUserNameOrPassword);
                }

                if (ViewState["oldname"] != null)
                {
                    usernameControl.Text = ViewState["oldname"].ToString();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void pnlLogin_Load(object sender, EventArgs e)
        {
            TextBox usernameControl = pnlLogin.FindControl("UserName") as TextBox;

            if (usernameControl.Text.Length > 0 && usernameControl.Text.IndexOf("@") == -1)
            {
                ViewState["oldname"] = usernameControl.Text;
                usernameControl.Text = usernameControl.Text + "@nextepsystems.com";
            }

            if (pnlOktaActivate.Visible)
            {
                TextBox oktaActivateInput = pnlOktaActivate.FindControl("OktaActivateInput") as TextBox;

                if (oktaActivateInput != null)
                {
                    Page.SetFocus(oktaActivateInput);
                }
            }

            if (pnlOktaVerifyChallenge.Visible)
            {
                TextBox oktaVerifyInput = pnlOktaVerifyChallenge.FindControl("OktaVerifyInput") as TextBox;

                if (oktaVerifyInput != null)
                {
                    Page.SetFocus(oktaVerifyInput);
                }
            }
        }

        protected void pnlLogin_PreRender(object sender, EventArgs e)
        {
            TextBox usernameControl = pnlLogin.FindControl("UserName") as TextBox;

            if (ViewState["oldname"] != null)
            {
                usernameControl.Text = ViewState["oldname"].ToString();
            }
        }

        private Tuple<bool, bool> ProcessOktaLogin()
        {
            try
            {
                //enrollment should be done
                pnlOktaEnrollmentStart.Visible = false;
                pnlOktaEnrollmentType.Visible = false;

                if (ConfigurationManager.AppSettings["oktaMfaEnabled"] == "true")
                {
                    AuthenticateApplicationToApigee(MfaRequestType.Login);
                    Okta.ApigeeAuthToken = Session["ApigeeToken"].ToString();
                    Tuple<HttpStatusCode, string> oktaUser = Okta.LookupOktaUserByEmail(Session["UserName"].ToString(), Session["oktaUrl"].ToString());
                    Log.Logger.Publish(Log.LogLevel.Informational, $"OKTA HTTPCODE {oktaUser.Item1}, USERID{oktaUser.Item2} ");
                    if (oktaUser.Item1 == HttpStatusCode.OK)
                    {
                        Tuple<HttpStatusCode, List<OktaFactorModel>> factorResponse = Okta.GetFactorsForUser(oktaUser.Item2, Session["oktaUrl"].ToString());
                        if (Session["ProcessOkta"] == null && factorResponse.Item2.Count == 0)
                        {
                            pnlOktaEnrollmentStart.Visible = true;
                        }
                        else if (Session["OktaRegistrationType"] == null && factorResponse.Item2.Count == 0)
                        {
                            pnlOktaEnrollmentType.Visible = true;
                        }
                        else
                        {
                            OktaProcessUserFactors(oktaUser);
                        }
                        pnlLogin.Visible = false;
                    }
                    else if (oktaUser.Item1 == HttpStatusCode.NotFound)
                    {
                        pnlLogin.Visible = false;
                        Users user = (Users)Session["OktaUser"];
                        //user not found. Registering with okta and making new factor. 

                        if (Session["ProcessOkta"] == null)
                        {
                            pnlOktaEnrollmentStart.Visible = true;
                        }
                        else
                        {
                            if (Session["OktaRegistrationType"] == null)
                            {
                                pnlOktaEnrollmentType.Visible = true;
                            }
                            else
                            {
                                oktaUser = Okta.RegisterUserWithOkta(user.FirstName, user.LastName, user.UserName, user.SMS, Session["oktaUrl"].ToString());
                                OktaProcessUserFactors(oktaUser);
                            }

                        }
                    }
                    else if (oktaUser.Item2.Contains("LOCKED_OUT"))
                    {
                        throw new OktaException("ProcessOktaLogin(): User is locked out.");
                    }
                    else
                    {
                        throw new OktaException("ProcessOktaLogin(): Error locating user in Okta.");
                    }
                }
                else
                {
                    LoginUserAndRedirect(Session["UserName"].ToString());
                }
                return new Tuple<bool, bool>(true, false);
            }
            catch (Exception ex)
            {
                //throw ex;
                Logger.Publish(ex);
                if (ex.Message.Contains("locked"))
                {
                    return new Tuple<bool, bool>(false, true);
                }
                return new Tuple<bool, bool>(false, false);
            }
        }

        protected void pdfDownload_onClick(object sender, EventArgs e)
        {
            try
            {
                string file = "Nextep Mobile Manager App Intro.pdf";
                string filePath = Server.MapPath("~/Data/" + file);

                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file);
                Response.WriteFile(filePath);

                Response.Flush();
                Response.End();
            }
            catch (Exception error)
            {
                Logger.Publish(error);
            }
        }

        #region Okta
        private void AuthenticateApplicationToApigee(MfaRequestType requestType)
        {
            Apigee apigee = new Apigee(ConfigurationManager.AppSettings["apigeeId"], Database.GetMyNextepConnectionSring(), Session["apigeeUrl"].ToString());
            string apigeeResponse = apigee.CallApigeeApi();
            if (string.IsNullOrEmpty(apigeeResponse))
            {
                throw new ApigeeException("AuthenticateToapigee()_ Failed.");
            }
            else
            {
                Session["ApigeeToken"] = apigeeResponse;
            }
        }

        private void OktaProcessUserFactors(Tuple<HttpStatusCode, string> oktaUser)
        {
            Session["oktaUserId"] = oktaUser.Item2;
            if (Session["AwaitingOktaChalengeResponse"] == null || Session["AwaitingOktaChalengeResponse"].ToString() == "false")
            {
                Tuple<HttpStatusCode, List<OktaFactorModel>> factorResponse = Okta.GetFactorsForUser(oktaUser.Item2, Session["oktaUrl"].ToString());
                if (factorResponse.Item1 == HttpStatusCode.OK)
                {
                    switch (factorResponse.Item2.Count)
                    {
                        case 0:
                            string sms = null;

                            if (Session["UserSms"] != null)
                            {
                                sms = Session["UserSms"].ToString();
                            }

                            if ((Session["OktaRegistrationType"].ToString() == "sms" && !string.IsNullOrWhiteSpace(sms) && sms.Length == 10) || (Session["OktaRegistrationType"].ToString() == "email"))
                            {
                                Tuple<HttpStatusCode, string> oktaEnrollResp = Okta.EnrollInFactor(Session["oktaUserId"].ToString(), Session["OktaRegistrationType"].ToString(), Session["oktaUrl"].ToString(), Session["UserName"].ToString(), sms);

                                Log.Logger.Publish(Log.LogLevel.Informational, $"Okta Enroll Resp: {Session["oktaUserId"].ToString()}, Responce: {oktaEnrollResp.Item2}");

                                Session["factorId"] = oktaEnrollResp.Item2;

                                Tuple<HttpStatusCode, List<OktaFactorModel>> factorEnrollResponse = Okta.GetFactorsForUser(oktaUser.Item2, Session["oktaUrl"].ToString());
                                if (factorEnrollResponse?.Item2 != null && factorEnrollResponse.Item2.Count > 0)
                                {
                                    if (Session["OktaRegistrationType"].ToString() == "sms" && factorEnrollResponse.Item2.Count > 0 && factorEnrollResponse.Item2[0].status.ToLower() == "active")
                                    {
                                        Okta.RequestFactorChallenge(Session["oktaUserId"].ToString(), factorEnrollResponse.Item2[0].id, Session["oktaUrl"].ToString());
                                        SetupResendChallengeButton(factorEnrollResponse.Item2[0]);
                                        pnlOktaVerifyChallenge.Visible = true;

                                    }
                                    else
                                    {
                                        OktaFactorModel oktaFact = new OktaFactorModel();
                                        oktaFact.id = Session["factorId"].ToString();
                                        SetupResendChallengeButton(oktaFact);
                                        pnlOktaActivate.Visible = true;
                                    }
                                }
                                else
                                {
                                    throw new OktaException("ProcessOktaLogin(): Error enrolling user.");
                                }
                            }
                            else
                            {
                                //get phone numbers
                                Session["oktaNeedSmsNumber"] = true;
                                Response.Redirect("~/Login.aspx?okta=true");
                            }
                            break;
                        case 1:
                            Session["factorId"] = factorResponse.Item2[0].id;
                            if (factorResponse.Item2[0].status.ToLower() == "pending_activation")
                            {
                                Okta.EnrollInFactor(Session["oktaUserId"].ToString(), "email", Session["oktaUrl"].ToString(), Session["UserName"].ToString());
                                SetupResendChallengeButton(factorResponse.Item2[0]);
                                pnlOktaActivate.Visible = true;
                            }
                            else
                            {
                                Okta.RequestFactorChallenge(Session["oktaUserId"].ToString(), factorResponse.Item2[0].id, Session["oktaUrl"].ToString());
                                SetupResendChallengeButton(factorResponse.Item2[0]);
                                pnlOktaVerifyChallenge.Visible = true;
                            }
                            break;
                        default:
                            bool needsActivation = false;
                            foreach (OktaFactorModel factor in factorResponse.Item2)
                            {
                                if (factor.status.ToLower() == "pending_activation")
                                {

                                    Users user = ((Users)Membership.Provider.GetUser(Session["UserName"].ToString(), true));
                                    string email = factor.factorType.ToLower() == "email" ? user.UserName : null;
                                    string smsNumber = factor.factorType.ToLower() == "sms" ? user.SMS : null;
                                    needsActivation = true;
                                    Okta.EnrollInFactor(Session["OktaUserId"].ToString(), factor.factorType, Session["OktaUrl"].ToString(), email, smsNumber);
                                    Session["factorId"] = factor.id;
                                    ActivateMessageText.InnerText = "To better secure your account, we've enrolled you in two factor authentication using your mobile number. Please enter the passcode that was sent to complete enrollment.";
                                    pnlOktaActivate.Visible = true;
                                    break;
                                }
                            }
                            if (!needsActivation)
                            {
                                foreach (OktaFactorModel factor in factorResponse.Item2)
                                {
                                    SetupChallengeRequestButtonForFactor(factor);
                                    pnlOktaRequestChallenge.Visible = true;
                                }
                            }
                            break;
                    }
                }
            }
            else
            {
                pnlOktaVerifyChallenge.Visible = true;
            }
        }

        private void SetupResendChallengeButton(OktaFactorModel factor)
        {
            Button resendChallengeBtn = pnlOktaVerifyChallenge.FindControl("oktaResendChallengeBtn") as Button;
            resendChallengeBtn.CommandArgument = factor.id;
        }

        private void SetupChallengeRequestButtonForFactor(OktaFactorModel factor)
        {
            if (factor.factorType.ToLower() == "email")
            {
                Button requestEmailChallengeBtn = pnlOktaRequestChallenge.FindControl("reqestEmailChallenge") as Button;
                requestEmailChallengeBtn.CommandArgument = factor.id;
                requestEmailChallengeBtn.Style.Add(HtmlTextWriterStyle.Display, "block");
            }
            else if (factor.factorType.ToLower() == "sms")
            {
                Button requestSmsChallengeBtn = pnlOktaRequestChallenge.FindControl("reqestSmsChallenge") as Button;
                requestSmsChallengeBtn.CommandArgument = factor.id;
                requestSmsChallengeBtn.Style.Add(HtmlTextWriterStyle.Display, "block");
            }
        }

        protected void OktaActivateFactor(object sender, EventArgs e)
        {
            try
            {
                TextBox passcodeInput = pnlOktaActivate.FindControl("OktaActivateInput") as TextBox;
                Tuple<HttpStatusCode, string> activateFactorResponse = Okta.ActivateFactorForUser(Session["oktaUserId"].ToString(), passcodeInput.Text, Session["factorId"].ToString(), Session["oktaUrl"].ToString());
                if (activateFactorResponse.Item1 == HttpStatusCode.OK)
                {
                    Session["attemptCount"] = null;
                    ClearOktaSessionVariables();
                    LoginUserAndRedirect(Session["UserName"].ToString());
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
                        Logger.Publish(Log.LogLevel.Informational, $"OktaRequestChallenge(): Five Failed Passcode Attempts for {Session["UserName"].ToString()}. Account is locked.");
                        Session["oktaError"] = true;
                        Session["oktaActivateError"] = true;
                        Response.Redirect("~/Login.aspx");
                    }

                    Session["attemptCount"] = attemptCount;


                    throw new OktaException($"OktaActivateFactor(): failed with status code {activateFactorResponse.Item1}");
                }
            }
            catch (Exception ex)
            {
                OktaActivateErrorLabel.Visible = true;
            }

        }

        protected void OktaStartEnrollment(object sender, EventArgs e)
        {
            Session["ProcessOkta"] = true;
            Response.Redirect("~/Login.aspx?okta=true");
        }

        protected void OktaRegisterEmail(object sender, EventArgs e)
        {
            Session["OktaRegistrationType"] = "email";
            Response.Redirect("~/Login.aspx?okta=true");
        }

        protected void OktaRegisterSms(object sender, EventArgs e)
        {
            Session["OktaRegistrationType"] = "sms";
            Response.Redirect("~/Login.aspx?okta=true");
        }

        protected void OktaCancelEnrollment(object sender, EventArgs e)
        {
            Logger.Publish(Log.LogLevel.Informational, $"User: {Session["UserName"].ToString()} Canceled Okta Enrollment.");

            //Clean Up Session
            Session["OktaUser"] = null;
            Session["oktaUrl"] = null;
            Session["apigeeUrl"] = null;
            Session["UserName"] = null;
            Session["ProcessOkta"] = null;
            Session["oktaNeedSmsNumber"] = null;
            Session["attemptCount"] = null;
            Session["OktaRegistrationType"] = null;
            Session["oktaError"] = null;
            Session["oktaActivateError"] = null;
            Session["UserSms"] = null;
            Response.Redirect("~/Login.aspx");
        }

        protected void OktaSavePhone(object sender, EventArgs e)
        {
            Session["showPhoneError"] = null;

            bool phoneISValid = true;
            txtUserPhoneError.Visible = false;
            if (string.IsNullOrEmpty(txtUserPhoneAreaCode.Text) ||
              string.IsNullOrEmpty(txtUserPhonePrefix.Text) ||
              string.IsNullOrEmpty(txtUserPhoneNumber.Text))
            {
                phoneISValid = false;
            }

            string phoneToSave = txtUserPhoneAreaCode.Text + txtUserPhonePrefix.Text + txtUserPhoneNumber.Text;

            if (phoneToSave.Length != 10)
            {
                phoneISValid = false;
            }


            if (phoneISValid)
            {
                //Update User
                txtUserPhoneError.Visible = false;
                Session["oktaNeedSmsNumber"] = null;
                Session["UserSms"] = phoneToSave;
                Users user = (Users)Session["OktaUser"];
                user.SMS = phoneToSave;
                user.Save();
            }
            else
            {
                Session["showPhoneError"] = true;
            }

            Response.Redirect("~/Login.aspx?okta=true");
        }

        protected void OktaRequestChallenge(object sender, EventArgs e)
        {
            try
            {
                string factorId = ((Button)sender).CommandArgument;
                if (string.IsNullOrWhiteSpace(factorId))
                {
                    factorId = Session["factorId"].ToString();
                }

                Tuple<HttpStatusCode, string> oktaResponse = Okta.RequestFactorChallenge(Session["oktaUserId"].ToString(), factorId, Session["oktaUrl"].ToString());
                if (oktaResponse.Item1 == HttpStatusCode.OK)
                {
                    Session["AwaitingOktaChalengeResponse"] = "true";
                    Session["factorId"] = factorId;
                    Response.Redirect("~/Login.aspx?okta=true");
                }
                else
                {
                    throw new OktaException($"OktaRequestChallenge(): Error obtaining challenge from Okta. Okta Returned HttpStatusCode {oktaResponse.Item1}");
                }

            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void OktaRequestResendActivation(object sender, EventArgs e)
        {
            try
            {
                string factorId = ((Button)sender).CommandArgument;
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
                    throw new OktaException($"OktaRequestChallenge(): Error obtaining challenge from Okta. Okta Returned HttpStatusCode {oktaResponse.Item1}");
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void OktaVerifyChallenge(object sender, EventArgs e)
        {
            try
            {
                TextBox passcodeInput = pnlOktaVerifyChallenge.FindControl("OktaVerifyInput") as TextBox;
                if (!string.IsNullOrEmpty(passcodeInput.Text))
                {
                    Label errorMessage = pnlOktaVerifyChallenge.FindControl("OktaVerifyErrorLabel") as Label;
                    errorMessage.Visible = false;
                    errorMessage.Text = "Invalid Code: Please reenter your code or request a new one.";
                    Button oktaResendchallengeBtn = pnlOktaVerifyChallenge.FindControl("oktaResendChallengeBtn") as Button;
                    Tuple<HttpStatusCode, string> verifyChallengeResponse = Okta.VerifyFactorChallenge(Session["oktaUserId"].ToString(), passcodeInput.Text, Session["factorId"].ToString(), Session["oktaUrl"].ToString());
                    if (verifyChallengeResponse.Item1 == HttpStatusCode.OK)
                    {
                        Session["attemptCount"] = null;
                        ClearOktaSessionVariables();
                        LoginUserAndRedirect(Session["UserName"].ToString());
                    }
                    else if (verifyChallengeResponse.Item1 == HttpStatusCode.Forbidden)
                    {
                        int attemptCount = 0;
                        if (Session["attemptCount"] != null)
                        {
                            attemptCount = (int)Session["attemptCount"];
                        }
                        attemptCount++;
                        passcodeInput.Text = "";
                        errorMessage.Visible = true;
                        oktaResendchallengeBtn.Visible = true;

                        if (attemptCount > 5)
                        {
                            Session["attemptCount"] = 0;
                            Logger.Publish(Log.LogLevel.Informational, $"OktaRequestChallenge(): Five Failed Passcode Attempts for {Session["UserName"].ToString()}. Account is locked.");
                            Session["oktaError"] = true;
                            Response.Redirect("~/Login.aspx");
                        }

                        Session["attemptCount"] = attemptCount;
                    }
                    else
                    {
                        throw new OktaException($"OktaRequestChallenge(): Error obtaining challenge from Okta. Okta Returned HttpStatusCode {verifyChallengeResponse.Item1}");
                    }
                }
                else
                {
                    Label errorMessage = pnlOktaVerifyChallenge.FindControl("OktaVerifyErrorLabel") as Label;
                    errorMessage.Text = "Passcode Required: Please Enter a Passcode.";
                    errorMessage.Visible = true;
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void ClearOktaSessionVariables()
        {
            Session["factorId"] = null;
            Session["AwaitingOktachallengeResponse"] = null;
        }
        #endregion
        private Common.Provider.Duo.IDuoProvider DuoProvider
        {
            get
            {
                Common.Provider.Duo.IDuoProvider duoProvider = null;
                if (userPasswordPolicy != null)
                {
                    duoProvider = (Common.Provider.Duo.IDuoProvider)userPasswordPolicy.PasswordProvider;
                }

                Users user = new Users(Session["DUOUSERNAME"].ToString());

                duoProvider = (Common.Provider.Duo.IDuoProvider)user.PasswordPolicy.PasswordProvider;

                return duoProvider;
            }
        }

        protected string GetDuoHost()
        {
            return DuoProvider.DuoWebAPISettings.DuoAPIHostName;
        }

        protected string GetDuoSigRequest()
        {
            return Session["DUOSIGREQUEST"].ToString();
        }

        protected string GetDuoPostAction()
        {
            return ResolveClientUrl("~/Login.aspx?duo2=" + Session["DUOSIGREQUEST"].ToString());
        }

        public PasswordPolicy userPasswordPolicy { get; set; }
    }
}