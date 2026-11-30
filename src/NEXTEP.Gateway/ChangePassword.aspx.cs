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
using System.Xml;

namespace NEXTEP.Gateway
{
    public partial class ChangePassword : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //LoadWithVersioning
            Page.Header.Controls.Add(new LiteralControl($"<script type=\"text/javascript\" src=\"Scripts/common.js?{DateTime.Now.ToString("MMddyyyy")}\" /></script>"));
            Page.Header.Controls.Add(new LiteralControl($"<script type=\"text/javascript\" src=\"Scripts/login.js?{DateTime.Now.ToString("MMddyyyy")}\" /></script>"));
            Page.Header.Controls.Add(new LiteralControl($"<script type=\"text/javascript\" src=\"Scripts/bootstrap.js?{DateTime.Now.ToString("MMddyyyy")}\" /></script>"));
            Page.Header.Controls.Add(new LiteralControl($"<link rel=\"stylesheet\" href=\"Style/site2015.css?{DateTime.Now.ToString("MMddyyyy")}\" type=\"text/css\" />"));
            Page.Header.Controls.Add(new LiteralControl($"<link rel=\"stylesheet\" href=\"Style/bootstrap.css?{DateTime.Now.ToString("MMddyyyy")}\" type=\"text/css\" />"));
            try
            {
                if (!Page.IsPostBack)
                {
                    if (Request.QueryString["reason"] != null && Request.QueryString["reason"] == "1")
                    {
                        Common.Provider.PasswordPolicy policy = CurrentUser.PasswordPolicy;
                        InfoText.Visible = true;
                        InfoText.Text = string.Format(InfoText.Text, policy.Expiration, policy.UniqueHistory);
                    }
                }
            }
            catch (Exception ex)
            {

                Common.API.Logger.Publish(ex);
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
        }

        protected override void CheckForPasswordChange()
        {
            //do nothing since this is the page the password changes go to.    
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.None; }
        }


        protected void CancelPushButton_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack && Session["User"] != null)
                {
                    //hide the cancel button if this is the user's first login
                    Common.API.Users user = (Common.API.Users)Session["User"]; 
                    if (user.ChangePasswordOnNextLogin)
                    {
                        ((Control)sender).Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void LoginStatus1_LoggingOut(object sender, LoginCancelEventArgs e)
        {

        }

        protected void LoginStatus1_LoggedOut(object sender, EventArgs e)
        {
           Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "User Logged out: " + Context.User.Identity.Name);
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.RedirectToLoginPage();
        }

        protected void lblcurrentlogin_Load(object sender, EventArgs e)
        {
            if (Session["User"] != null)
            {
                Common.API.Users user = (Common.API.Users)Session["User"];
                ((Label)sender).Text = ((Label)sender).Text + user.UserName;
            }
        }

        protected void LoginView1_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Session["User"] != null)
                {
                    //hide the cancel button if this is the user's first login
                    Common.API.Users user = (Common.API.Users)Session["User"];
                    ((Control)sender).Visible = user.ChangePasswordOnNextLogin;
                }
                else
                {
                    ((Control)sender).Visible = false;
                }
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }

        protected void ChangePasswordPushButton_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate();
                if (!Page.IsValid || base.CurrentUser == null)
                {
                    return;
                }

                if (CurrentUser.PasswordPolicy.PasswordProvider.AllowPasswordChange)
                {

                    if (CurrentPassword.Text == NewPassword.Text)
                    {
                        throw new Common.Provider.PasswordPolicyException(Resources.ErrorMessages.ChangePassword_PasswordMatchError);
                    }

                    if (Provider.ChangePassword(CurrentUser, CurrentPassword.Text, NewPassword.Text))
                    {
                        if (CurrentUser.ChangePasswordOnNextLogin)
                        {
                            CurrentUser.ChangePasswordOnNextLogin = false;
                            CurrentUser.Save();
                        }

                        //change the password then redirect
                        GoToBackPage();
                    }
                }
                else
                {
                    InfoText.Text = "Unable to change password. Passwords for your organization are not controlled by mynextep.net.";
                }
            }
            catch (Common.Provider.PasswordPolicyException ex)
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();

                foreach (string err in ex.RuleErrors)
                {
                    sb.Append(err);
                    sb.Append("<br />");
                }

                FailureText.Text = sb.ToString();
            }
            catch (System.Threading.ThreadAbortException)
            {
                //on redirect
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void CancelPushButton_Click(object sender, EventArgs e)
        {
            try
            {
                GoToBackPage();
            }
            catch (System.Threading.ThreadAbortException)
            {
                //on redirect
            }
            catch (Exception ex)
            {

                Common.API.Logger.Publish(ex);
            }
        }

        private void GoToBackPage()
        {
            string backPage = "~/default.aspx";
            if (Request.QueryString["back"] != null && Request.QueryString["back"] != String.Empty)
            {
                backPage = Request.QueryString["back"];
            }

            Response.Redirect(backPage, true);
        }
    }
}
