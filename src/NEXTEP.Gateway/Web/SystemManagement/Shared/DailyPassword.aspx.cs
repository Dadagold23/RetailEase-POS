using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NEXTEP.Gateway.Web.SystemManagement.Shared
{
    

    public partial class DailyPassword : BasePage
    {
        

        protected void Page_Load(object sender, EventArgs e)
        {
            lblPassword.Text = NEXTEP.Common.Cryptography.DailyPassword.GetPassword(DateTime.Now).ToString();
        }
        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.SysMgt_Management_Access; }
        }
        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            //compiler wanted this section because this page inherits from BasePage
        }

    }
}