using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Web.mySystem
{
    public partial class Tenders : BasePage
    {
        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.MySystem_Access; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            pageRightHidden.Value = CheckUserPermissionForControl(Permissions.MySystem_Tenders, new List<PermissionRights>() { PermissionRights.Full }).ToString();
            isMysystemHidden.Value = "true";
        }

        private bool CheckUserPermissionForControl(Permissions permissionToCheck, List<PermissionRights> permissionRights)
        {
            bool hasPermission = false;
            if (CurrentUser.IsNEXTEPUser)
            {
                return true;
            }
            else
            {
                foreach (PermissionRights pr in permissionRights)
                {
                    if (CurrentUser.GetRights(permissionToCheck) == pr)
                        hasPermission = true;
                }
                return hasPermission;
            }
        }
    }
}