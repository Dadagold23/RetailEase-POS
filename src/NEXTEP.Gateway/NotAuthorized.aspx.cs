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

namespace NEXTEP.Gateway
{
    public partial class NotAuthorized : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Request.QueryString["role"] != null && Request.QueryString["role"].Length > 0)
            {
                string roleMessage;
                string rolesToShow = String.Empty;
                string[] roles = Request.QueryString["role"].Split(',');
                if (roles.GetUpperBound(0) > 0)
                {
                    for(int i=0; i<roles.GetUpperBound(0)+1;i++)
                    {
                        string role = roles[i];

                        if (i > 0)
                        {
                            rolesToShow += " and ";
                        }
                        rolesToShow += role;
                    }
                }
                else
                {
                    rolesToShow = roles[0];
                }

                roleMessage = "Access to  " + rolesToShow + " is denied.";


                lblNotAuthorized.Text = string.Empty;// "You are not authorized to view the requested resource.<br><br><br>" + roleMessage;
            }
            else
            {
                lblNotAuthorized.Text = string.Empty;//"You are not authorized to view the requested resource.";
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.None; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
        }
    }
}
