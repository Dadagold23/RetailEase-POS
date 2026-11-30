using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Xml;

namespace NEXTEP.Gateway.Common.Provider.PasswordProviders
{
    public class MynextepDatabase : BasePasswordProvider
    {
        public override bool AllowPasswordChange { get { return true; } }

        public MynextepDatabase(Enumerations.AuthenticationType type, XmlElement settings) : base(type, settings)
        {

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
