using NEXTEP.Gateway.Common.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class EditOnlineOrderingURL : BaseCompanyMaintPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                string urltoshow = Common.API.Themes.GetCompanyThemeSetting(Company.CompanyId, this.CurrentLocation.Theme.ThemeName, Themes.CompanyThemeSettings.OnlineOrderingUrl);
                if (urltoshow?.Length > 0)
                {
                    txtUserInput.Text = urltoshow;
                }
            }
        }
        private Common.API.Company Company
        {
            get
            {
                return Common.API.Company.GetCompany(Session["CustomerMaintenance_CompanyId"].ToString());
            }
        }
        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        
        }
        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.CustomerMaintenance_Access; }

        }

        protected void Button1_Command(object sender, CommandEventArgs e)
        {
            if (txtUserInput.Text.Length == 0||txtUserInput.Text.ToUpper()=="NONE")
            {
                //ability to blank out values
                Common.API.Themes.UpdateCompanyThemeSetting(Company.CompanyId, this.HiddenValue.Value, Themes.CompanyThemeSettings.OnlineOrderingUrl, txtUserInput.Text);
                Page.ClientScript.RegisterStartupScript(this.GetType(), "returnkey", "returnArg();", true);
                return;
            }
            errordiv.Visible = false;
            string pattern = @"^(http|https|)\://|[a-zA-Z0-9\-\.]+\.[a-zA-Z](:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;%\$#\=~])*[^\.\,\)\(\s]$";
            System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex(pattern, System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (reg.IsMatch(txtUserInput.Text))
            {
                if (!txtUserInput.Text.ToLower().StartsWith("http"))
                {
                    txtUserInput.Text = "http://" + txtUserInput.Text;
                    if (!reg.IsMatch(txtUserInput.Text))
                    {
                        errorpanel.Text = "Error validating URL";
                        errordiv.Visible = true;
                        errorpanel.Text = $"Error validating URL\n{txtUserInput.Text}";
                        return;
                    }
                }
                txtUserInput.Text = txtUserInput.Text.ToLower();
                Common.API.Themes.UpdateCompanyThemeSetting(Company.CompanyId, this.HiddenValue.Value, Themes.CompanyThemeSettings.OnlineOrderingUrl, txtUserInput.Text);
                Page.ClientScript.RegisterStartupScript(this.GetType(), "returnkey", "returnArg();", true);
            }
            else
            {
                
                errorpanel.Text = $"Error validating URL\n{txtUserInput.Text}";
                errordiv.Visible = true;
                return;
            }

        }
    }
}