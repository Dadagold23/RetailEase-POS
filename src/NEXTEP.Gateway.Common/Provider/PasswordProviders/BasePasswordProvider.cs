using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Provider.PasswordProviders
{
    public abstract class BasePasswordProvider
    {
        public Enumerations.AuthenticationType Authentication{ get; set; }
        public XmlElement SettingsXml { get; set; }
        public abstract bool AllowPasswordChange { get; }

        public BasePasswordProvider(Enumerations.AuthenticationType type, XmlElement settings)
        {
            Authentication = type;
            SettingsXml = settings;
        }

        public abstract bool ValidateUserAndPassword(string userName, string password, UserPasswordDetails passwordDetails);
    }
}
