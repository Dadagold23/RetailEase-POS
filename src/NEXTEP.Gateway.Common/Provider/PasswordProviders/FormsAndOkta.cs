using NEXTEP.Common.MFA;
using NEXTEP.Common.MFA.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Provider.PasswordProviders
{
    public class FormsAndOkta : BasePasswordProvider
    {
        public override bool AllowPasswordChange { get { return true; } }
        public string DomainServer { get; set; }
        public string OktaUrl { get; set; }
        public string ApigeeUrl { get; set; }
        public List<OktaFactorModel> EnrolledFactors {get;set;}

        public FormsAndOkta(Enumerations.AuthenticationType type, XmlElement settings)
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
            string encodedPasswd = MynextepDatabase.EncodePassword(password, passwordDetails.PasswordSalt);
            bool isPasswordCorrect = passwordDetails.Password.Equals(encodedPasswd);
            return isPasswordCorrect;
        }

        public static string EncodePassword(string pass, string salt)
        {
            byte[] bIn = Encoding.Unicode.GetBytes(pass);
            byte[] bSalt = Convert.FromBase64String(salt);
            byte[] bAll = new byte[bSalt.Length + bIn.Length];
            byte[] bRet = null;

            Buffer.BlockCopy(bSalt, 0, bAll, 0, bSalt.Length);
            Buffer.BlockCopy(bIn, 0, bAll, bSalt.Length, bIn.Length);
            // MembershipPasswordFormat.Hashed
            HashAlgorithm s = HashAlgorithm.Create("SHA1"); // Membership.HashAlgorithmType);
            bRet = s.ComputeHash(bAll);

            string hashedPassword = Convert.ToBase64String(bRet);

            if (hashedPassword.Length > 128)
            {
                hashedPassword = hashedPassword.Substring(0, 128);
            }

            return hashedPassword;
        }
    }
}
