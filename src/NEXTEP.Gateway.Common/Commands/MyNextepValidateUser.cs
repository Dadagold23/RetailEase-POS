using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class MyNextepValidateUser : BaseCommand
    {
        public override void Parse()
        {
            //parse out the send user name and password...
            string userName = CommandXml.DocumentElement.GetAttribute("username");
            string password = CommandXml.DocumentElement.GetAttribute("password");

            bool islockedout = false;
            bool noactivelocations = false;

            if (System.Web.Security.Membership.Provider.ValidateUser(userName, password))
            {

                //user must be active and be attached to an active location and must be tied to the company makign the request
                API.Users user = new API.Users(userName);
                if (user.IsApproved && !user.IsLockedOut && user.AreLocationsActive && user.Company.CompanyIdentifier == CompanyIdentifier)
                {
                    ResultString = "<VALIDATEUSER result='true' />";
                    return;
                }

                islockedout = user.IsLockedOut;
                noactivelocations = user.AreLocationsActive;

            }
            else if (API.Users.Exists(userName))
            {
                //if the passwored was correct and the user exists, check to see if it is a lock out situation
                API.Users user = new API.Users(userName);
                string tempPass = Provider.PasswordProviders.MynextepDatabase.EncodePassword(password, user.PasswordSalt);
                if (tempPass == user.Password && user.IsApproved)
                {
                    islockedout = user.IsLockedOut;
                    noactivelocations = user.AreLocationsActive;
                }
            }

            if (islockedout)
            {
                ResultString = "<VALIDATEUSER result='false' msg='User is locked out' />";
            }
            else if (noactivelocations)
            {
                ResultString = "<VALIDATEUSER result='false' msg='User has no active locations' />";
            }
            else
            {
                ResultString = "<VALIDATEUSER result='false' msg='Invalid user name or password' />";
            }
        }
    }
}