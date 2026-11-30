using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Security;

namespace NEXTEP.Gateway.Common.Commands
{
    class MyNextepUpdateUser : BaseCommand
    {
        //for reseting password and disabling... and updating whatever we allow to update
        public override void Parse()
        {
            bool changePassword;
            bool deleteUser;

            string userName = CommandXml.DocumentElement.GetAttribute("username");
            string userId = CommandXml.DocumentElement.GetAttribute("userid");
            string newPassword = CommandXml.DocumentElement.GetAttribute("newpassword");


            API.Users user = new API.Users(userName);
            if (user.IsApproved && !user.IsLockedOut && user.AreLocationsActive && user.Company.CompanyIdentifier == CompanyIdentifier)
            {
                //user found, make requested change...
                if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("deleteuser"), out deleteUser))
                {
                    deleteUser = false;
                }
                if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("deleteuser"), out changePassword))
                {
                    changePassword = false;
                }

                if (deleteUser)
                {
                    user.IsApproved = false;
                    if (user.Save())
                    {
                        ResultString = "<UPDATEUSER result='true' />";
                        return;
                    }
                }
                else if (changePassword)
                {
                    string tempPassword = Membership.Provider.ResetPassword(userName, null);

                    if (newPassword.Length > 0)
                    {
                        if (Membership.Provider.ChangePassword(userName, tempPassword, newPassword))
                        {
                            user.ChangePasswordOnNextLogin = true;
                            user.Save();
                            ResultString = "<UPDATEUSER result='true' />";
                            return;
                        }
                    }
                    else
                    {
                        user.ChangePasswordOnNextLogin = true;
                        user.Save();
                        ResultString = "<UPDATEUSER result=\"true\" newpassword=\"" + tempPassword + "\" />";
                    }
                }
            }

            ResultString = "<UPDATEUSER result='false' />";

        }
    }
}
