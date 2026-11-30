using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway
{
    public partial class LogOut : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
				Common.API.UserPageActivity.RemoveUserActivity(CurrentUser.UserId);
                Common.API.Users.LogUserLogout(Session.SessionID, Common.API.Users.LoginSource.Mynextep);
                base.LogOut();
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.None; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
          
        }
    }
}