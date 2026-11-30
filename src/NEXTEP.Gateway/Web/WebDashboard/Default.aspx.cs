using System;
using System.Web;
using System.Web.Profile;
using System.Web.Management;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Web.WebDashboard
{
    public partial class DefaultMVC : BasePage
    {
        protected override Permissions RequiredPermissionForView
        {
            get { return Permissions.None; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public override bool AllowLocationChange
        {
            get
            {
                return true;
            }
        }

        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
        }
    }
}