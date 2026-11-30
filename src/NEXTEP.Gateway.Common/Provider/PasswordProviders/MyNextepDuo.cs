using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Provider.PasswordProviders
{
    public class MyNextepDuo : MynextepDatabase, Duo.IDuoProvider
    {
        private Duo.DuoSettings _duoWebSettings;
        private Duo.DuoSettings _duoAdminAPISettings;

        public MyNextepDuo(Enumerations.AuthenticationType type, XmlElement settings)
            : base(type, settings)
        {
            XmlElement duoXml = (XmlElement)settings.SelectSingleNode("DUOWEB");
            _duoWebSettings = new Duo.DuoSettings(duoXml);

            duoXml = (XmlElement)settings.SelectSingleNode("DUOADMIN");
            _duoAdminAPISettings = new Duo.DuoSettings(duoXml);
        }

        public Duo.DuoSettings DuoWebAPISettings
        {
            get { return _duoWebSettings; }
        }

        public Duo.DuoSettings DuoAdminAPISettings
        {
            get { return _duoAdminAPISettings;  }
        }
    }
}