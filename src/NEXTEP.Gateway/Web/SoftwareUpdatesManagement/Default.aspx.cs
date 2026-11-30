using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Web.SoftwareUpdatesManagement
{
    public partial class Default : BasePage
    {
        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.Software_Updates_Access; 
            }
        }

        public override bool IsPageTracked
        {
            get
            {                
                return true;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                Users.SetLastModule(User.Identity.Name, "SoftwareUpdates");
            }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {         
        }
    }
}