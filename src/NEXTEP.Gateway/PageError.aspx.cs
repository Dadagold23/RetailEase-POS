using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway
{
    public partial class PageError : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Exception ex = Server.GetLastError();
                if (ex != null)
                {
                    AddNotificationError(ex.ToString());
                }
                else
                {
                    AddNotificationError(Resources.ErrorMessages.PageError_UnkownError);
                }
            }
            catch(Exception ex)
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