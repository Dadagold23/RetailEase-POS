using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Provider.PasswordProviders
{
    public class ProviderFactory
    {

        public static BasePasswordProvider GetProvider(Enumerations.AuthenticationType type, XmlElement settings)
        {
            BasePasswordProvider provider = null;
            switch(type)
            {
                case Enumerations.AuthenticationType.Forms:
                    provider = new MynextepDatabase(type, settings);
                    break;
                case Enumerations.AuthenticationType.Radius:
                    provider = new RadiusAndDomain(type, settings);
                    break;
                case Enumerations.AuthenticationType.ActiveDirectory:
                    provider = new ActiveDirectory(type, settings);
                    break;
                case Enumerations.AuthenticationType.FormsPlusDuo:
                    provider = new MyNextepDuo(type, settings);
                    break;
                case Enumerations.AuthenticationType.ActiveDirectoryAndOkta:
                    provider = new ActiveDirectoryAndOkta(type, settings);
                    break;
                case Enumerations.AuthenticationType.FormsAndOkta:
                    provider = new FormsAndOkta(type, settings);
                    break;
            }

            if (provider == null)
            {
                provider = new MynextepDatabase(type, settings);
            }

            return provider;
        }
    }
}
