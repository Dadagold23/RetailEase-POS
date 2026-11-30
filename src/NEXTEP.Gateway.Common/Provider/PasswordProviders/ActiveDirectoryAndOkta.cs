using NEXTEP.Common.MFA;
using NEXTEP.Common.MFA.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Xml;

namespace NEXTEP.Gateway.Common.Provider.PasswordProviders
{
    public class ActiveDirectoryAndOkta : BasePasswordProvider
    {
        public override bool AllowPasswordChange { get { return false; } }
        public string DomainServer { get; set; }
        public string OktaUrl { get; set; }
        public string ApigeeUrl { get; set; }
        public List<OktaFactorModel> EnrolledFactors {get;set;}

        public ActiveDirectoryAndOkta(Enumerations.AuthenticationType type, XmlElement settings)
            : base(type, settings)
        {
            XmlElement adXml = (XmlElement)settings.SelectSingleNode("AD");
            XmlElement oktaXml = (XmlElement)settings.SelectSingleNode("OKTA");
            XmlElement apigeeXml = (XmlElement)settings.SelectSingleNode("APIGEE");
            DomainServer = adXml.SelectSingleNode("DOMAIN").InnerText;
            OktaUrl = oktaXml.SelectSingleNode("DOMAIN").InnerText;
            ApigeeUrl = apigeeXml.SelectSingleNode("DOMAIN").InnerText;
        }

        public override bool ValidateUserAndPassword(string userName, string password, UserPasswordDetails passwordDetails)
        {
            string activeDirectoryUserName = userName;
            bool isPasswordCorrect = false;
            try
            {                
                if (!string.IsNullOrEmpty(passwordDetails.DomainUserName))
                {
                    activeDirectoryUserName = passwordDetails.DomainUserName;
                }
                else
                {
                    activeDirectoryUserName = activeDirectoryUserName.Split('@')[0];
                }

                System.DirectoryServices.AccountManagement.UserPrincipal userP = ADAuthentication.ValidateCredentials(activeDirectoryUserName, password, DomainServer);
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
