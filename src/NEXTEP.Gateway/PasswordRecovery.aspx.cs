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
    public partial class PasswordRecovery : Page 
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //LoadWithVersioning
            Page.Header.Controls.Add(new LiteralControl($"<script type=\"text/javascript\" src=\"Scripts/common.js?{DateTime.Now.ToString("MMddyyyy")}\" /></script>"));
            Page.Header.Controls.Add(new LiteralControl($"<script type=\"text/javascript\" src=\"Scripts/bootstrap.js?{DateTime.Now.ToString("MMddyyyy")}\" /></script>"));
            Page.Header.Controls.Add(new LiteralControl($"<link rel=\"stylesheet\" href=\"Style/site2015.css?{DateTime.Now.ToString("MMddyyyy")}\" type=\"text/css\" />"));
            Page.Header.Controls.Add(new LiteralControl($"<link rel=\"stylesheet\" href=\"Style/login.css?{DateTime.Now.ToString("MMddyyyy")}\" type=\"text/css\" />"));
            Page.Header.Controls.Add(new LiteralControl($"<link rel=\"stylesheet\" href=\"Style/bootstrap.css?{DateTime.Now.ToString("MMddyyyy")}\" type=\"text/css\" />"));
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

        protected void SubmitButton_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate();
                if (!Page.IsValid)
                {
                    return;
                }

                Common.API.Users user = new Common.API.Users(UserName.Text);
                if (user != null)
                {
                    if (user.PasswordPolicy.PasswordProvider.AllowPasswordChange)
                    {
                        string password = (Membership.Provider as Common.Provider.NextepMembershipProvider).ResetPassword(user, null);
                        user.ChangePasswordOnNextLogin = true;
                        user.Save();
                        Common.Utilities.Email.EmailPassword(user.UserName, password);
                        FailureText.Text = "Your password has been reset and an email was sent to: " + UserName.Text;

                        Common.API.Users.LogUserResetPassword(user, Context, Common.API.Users.LoginSource.Mynextep);
                    }
                    else
                    {
                        FailureText.Text = "Unable to change password. Passwords for your organization are not controlled by mynextep.net.";
                    }
                    user.Dispose();
                }
            }
            catch (Exception ex)
            {
                FailureText.Text = "Unable to reset your password";
                Common.API.Logger.Publish(ex);
            }
        }
    }
}
