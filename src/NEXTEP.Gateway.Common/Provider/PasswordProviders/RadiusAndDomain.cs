using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Provider.PasswordProviders
{
    public class RadiusAndDomain : BasePasswordProvider
    {
        /// <summary>
        /// The IP of the RADIUS server if Radius authentication is being used. 
        /// Radius authentication will fall back to domain authentication if the Radius server is not available AND 
        /// and if the domain server is setup for the policy
        /// </summary>
        public string RadiusServer { get; set; }
        public string RadiusPort { get; set; }
        public string RadiusSharedSecret { get; set; }
        public int RadiusTimeout { get; set; }

        public string DomainServer { get; set; }

        public override bool AllowPasswordChange { get { return false; } }

        public RadiusAndDomain(Enumerations.AuthenticationType type, XmlElement settings)
            : base(type, settings)
        {
            XmlElement radiusXml = (XmlElement)settings.SelectSingleNode("RADIUS");
            RadiusServer = radiusXml.SelectSingleNode("IPADDRESS").InnerText;
            RadiusPort = radiusXml.SelectSingleNode("PORT").InnerText;
            RadiusSharedSecret = radiusXml.SelectSingleNode("SHAREDSECRET").InnerText;
            RadiusTimeout = int.Parse(radiusXml.SelectSingleNode("TIMEOUT").InnerText);
            DomainServer = radiusXml.SelectSingleNode("DOMAINBACKUP").InnerText;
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

                API.Company company = API.Company.GetCompany(passwordDetails.CompanyId);

                Radius.RadiusClient radiusClient = new Radius.RadiusClient(RadiusServer, RadiusSharedSecret, newUserName, password, RadiusTimeout);
                radiusClient.Port = int.Parse(RadiusPort);
                Radius.RadiusClient.AuthenticationResponseType radiusResponse = radiusClient.Authenticate();
                if (radiusResponse == Radius.RadiusClient.AuthenticationResponseType.Success)
                {
                    isPasswordCorrect = true;
                }
                else if (radiusResponse == Radius.RadiusClient.AuthenticationResponseType.UnableToConnect && !string.IsNullOrWhiteSpace(DomainServer))
                {
                    //radius was unable to connect, but a fall back domain server is setup to authenticate against. 
                    System.DirectoryServices.AccountManagement.UserPrincipal userP = ADAuthentication.ValidateCredentials(newUserName, password, DomainServer);
                    isPasswordCorrect = (userP != null);
                }

            }
            catch(Exception ex)
            {
                API.Logger.Publish(ex);
            }

            return isPasswordCorrect;
        }
    }
}
