using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Provider.Duo
{
    public interface IDuoProvider
    {
        DuoSettings DuoWebAPISettings { get; }
        DuoSettings DuoAdminAPISettings { get; }
    }

    public class DuoSettings
    {
        public string DuoSecretKey { get; set; }
        public string DuoIntegrationKey { get; set; }
        public string DuoIntegrationSecretKey { get; set; }
        public string DuoAPIHostName { get; set; }

        public DuoSettings(XmlElement duoSettingsXml)
        {
            DuoSecretKey = duoSettingsXml.SelectSingleNode("SECRETKEY").InnerText;
            DuoIntegrationKey = duoSettingsXml.SelectSingleNode("INTEGRATIONKEY").InnerText;
            DuoIntegrationSecretKey = duoSettingsXml.SelectSingleNode("INTEGRATIONSECRETKEY").InnerText;
            DuoAPIHostName = duoSettingsXml.SelectSingleNode("HOSTNAME").InnerText;
        }
    }
}
