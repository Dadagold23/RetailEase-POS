using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;


namespace NEXTEP.Gateway.Common.Provider.PasswordProviders
{
    public class ActiveDirectory : BasePasswordProvider
    {
        public override bool AllowPasswordChange { get { return false; } }
        public string DomainServer { get; set; }

        public ActiveDirectory(Enumerations.AuthenticationType type, XmlElement settings)
            : base(type, settings)
        {
            XmlElement adXml = (XmlElement)settings.SelectSingleNode("AD");
            DomainServer = adXml.SelectSingleNode("DOMAIN").InnerText;
        }

        public override bool ValidateUserAndPassword(string userName, string password, UserPasswordDetails passwordDetails)
        {
            string newUserName = userName;
            bool isPasswordCorrect = false;

            try
            {
                if (!string.IsNullOrEmpty(passwordDetails.DomainUserName))
                {
                    newUserName = passwordDetails.DomainUserName;
                }
                else
                {
                    newUserName = newUserName.Split('@')[0];
                }

                System.DirectoryServices.AccountManagement.UserPrincipal userP = ADAuthentication.ValidateCredentials(newUserName, password, DomainServer);
                isPasswordCorrect = (userP != null);
            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }

            return isPasswordCorrect;
        }
    }
}
