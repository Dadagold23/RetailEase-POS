using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace NEXTEP.Gateway.Common.Commands
{
    class MyNextepGetUser : BaseCommand
    {

        public override void Parse()
        {
            //parse out the send user name and password...
            string userName = CommandXml.DocumentElement.GetAttribute("username");
            string userId = CommandXml.DocumentElement.GetAttribute("userid");
            string getlocations = CommandXml.DocumentElement.GetAttribute("getlocations");
            
            System.Web.Security.MembershipUser muser = null;

            if (userName.Length > 0)
            {
                muser = System.Web.Security.Membership.Provider.GetUser(userName, true);
            }
            else if (userId.Length > 0)
            {
                Guid id = new Guid(userId);
                muser = System.Web.Security.Membership.Provider.GetUser(id, true);
            }

            
            if (muser != null)
            {
                API.Users user = new API.Users(muser.UserName);
                if (user.IsApproved && !user.IsLockedOut && user.AreLocationsActive && user.Company.CompanyIdentifier == CompanyIdentifier)
                {
                    base.ResultsWriter.WriteStartElement("GETUSER");
                    ResultsWriter.WriteAttributeString("result", "true");

                    ResultsWriter.WriteStartElement("USER");
                    ResultsWriter.WriteAttributeString("username", user.UserName);
                    ResultsWriter.WriteAttributeString("userid", user.UserId);
                    ResultsWriter.WriteAttributeString("firstname", user.FirstName);
                    ResultsWriter.WriteAttributeString("lastname", user.LastName);
                    if (user.SecurityProfileId != null)
                    {
                        ResultsWriter.WriteAttributeString("securityprofile", user.SecurityProfile.Name);
                    }
                    ResultsWriter.WriteEndElement();

                    if (getlocations.ToLower() == "true")
                    {
                        DataSet ds = API.Users.GetAllUserLocations(user.UserId);

                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ResultsWriter.WriteStartElement("LOCATION");
                            ResultsWriter.WriteAttributeString("name", dr["Name"].ToString());
                            ResultsWriter.WriteAttributeString("id", dr["LocationIdentifier"].ToString());
                            ResultsWriter.WriteEndElement();
                        }
                    }

                    ResultsWriter.WriteEndElement();
                    return;
                }
            }

            base.ResultString = "<GETUSER result='false' />";
        }
    }
}
