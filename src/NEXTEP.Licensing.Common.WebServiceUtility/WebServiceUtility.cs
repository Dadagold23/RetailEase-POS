/*
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Web.Services3;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;

namespace NEXTEP.Licensing.Common
{
    public enum LicenseeType : int
    {
        Client = 0,
        Server = 1,
        Service = 3,
        ThirdParty = 4
    }

    public class WebServiceUtility
    {
        private static string POLICY_NAME = "NEXTEPSecureWebService";
        private static string LICENSE_FILE = "license.nsl";
        private static string LICENSE_TEMP = "license.tmp";

        public static void SecureService(WebServicesClientProtocol service, LicenseeType licensee)
        {
            SecureService(service, licensee, LoadLicenseKey());
        }

        public static void SecureService(WebServicesClientProtocol service, LicenseeType licensee, string key)
        {
            UsernameToken token = new UsernameToken(licensee.ToString(), key, PasswordOption.SendPlainText);
            service.SetClientCredential(token);
            service.SetPolicy(POLICY_NAME);
        }

        private static string LoadLicenseKey()
        {
            // Load the license key stored in license.nsl or license.tmp
            // license.tmp is only used when license.nsl does not exist; it is assumed that
            // that the license key does not exist yet because it is using the 
            // secured sevices for the first time
            if (File.Exists(LICENSE_FILE))
            {
                return File.ReadAllText(LICENSE_FILE);
            }
            else if (File.Exists(LICENSE_TEMP))
            {
                return File.ReadAllText(LICENSE_TEMP);
            }
            else
            {
                return string.Empty;
            }
        }

        // Methods
        public static string FormatCommand(string customerId, string locationId, string themeId, XmlElement command)
        {
            return FormatCommand(customerId, locationId, themeId, command.LocalName, command.OuterXml);
        }

        public static string FormatCommand(string customerId, string locationId, string themeId, string command, string xml)
        {
            return string.Format("<COMMAND name='{0}' customerid='{1}' locationid='{2}' themeid='{3}' >{4}</COMMAND>", new object[] { command, customerId, locationId, themeId, xml });
        }
    }
}

*/
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Web.Services3;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Linq;

namespace NEXTEP.Licensing.Common
{


    public class WebServiceUtility
    {
        private static string POLICY_NAME = "NEXTEPSecureWebService";
        private static string LICENSE_FILE = "license.nsl";
        private static string LICENSE_TEMP = "license.tmp";

        private static string _licenseKey = null;

        static WebServiceUtility()
        {
            _licenseKey = LoadLicenseKey();
        }
        
        
        /// <summary>
        /// only call this method when calling WSE 2.0 secured web services in licensing
        /// </summary>
        public static void SecureService(WebServicesClientProtocol service)
        {
            SecureService(service, LoadLicenseKey());
        }

        /// <summary>
        /// only call this method when calling WSE 2.0 secured web services in licensing
        /// </summary>
        /// <param name="service"></param>
        public static void SecureService(WebServicesClientProtocol service, string key)
        {
            UsernameToken token = new UsernameToken(key, key, PasswordOption.SendPlainText);
            service.SetClientCredential(token);
            service.SetPolicy(POLICY_NAME);
        }
        
        
        private static string LoadLicenseKey()
        {
            // Load the license key stored in license.nsl or license.tmp
            // license.tmp is only used when license.nsl does not exist; it is assumed that
            // that the license key does not exist yet because it is using the 
            // secured sevices for the first time
            if (File.Exists(LICENSE_FILE))
            {
                return File.ReadAllText(LICENSE_FILE);
            }
            else if (File.Exists(LICENSE_TEMP))
            {
                return File.ReadAllText(LICENSE_TEMP);
            }
            else
            {
                return string.Empty;
            }
        }
        

        /// <summary>
        /// If the license key is not saved in a license file then use this method to set it. call this before calling FormatCommand(...)
        /// </summary>
        /// <param name="licenseKey"></param>
        public static void SetLicenseKey(string licenseKey)
        {
            _licenseKey = licenseKey;
        }

        /// <summary>
        /// returns the current license key 
        /// </summary>
        public static string GetLicenseKey()
        {
            return _licenseKey;
        }

        /// <summary>
        /// return the formatted execute xml that must be passed to the http://license.mynextep.net/services/processcommands.asmx service
        /// </summary>
        public static string FormatCommand(string customerId, string locationId, string themeId, XmlElement command)
        {
            return FormatCommand(customerId, locationId, themeId, command.LocalName, command.OuterXml);
        }

        /// <summary>
        /// return the formatted execute xml that must be passed to the http://license.mynextep.net/services/processcommands.asmx service
        /// </summary>
        public static string FormatCommand(string customerId, string locationId, string themeId, string command, string xml)
        {
            return FormatCommand(customerId, locationId, themeId, command, xml, -1, DateTime.MinValue, _licenseKey);
        }

        /// <summary>
        /// return the formatted execute xml that must be passed to the http://license.mynextep.net/services/processcommands.asmx service
        /// </summary>
        public static string FormatCommand(string customerId, string locationId, string themeId, string command, string xml, int expiration, DateTime? availability, string licenseKey)
        {
            StringBuilder sb = new StringBuilder();
            XmlTextWriter writer = new XmlTextWriter(new StringWriter(sb));

            writer.WriteStartElement("EXECUTE");
            if (expiration > 0) writer.WriteAttributeString("expiration", expiration.ToString());
            if ((availability != null) && (availability.Value > DateTime.MinValue)) writer.WriteAttributeString("availability", availability.Value.ToString("yyyy-MM-dd HH:mm:ss"));

            // CUSTOMER XML
            writer.WriteStartElement("CUSTOMER");
            writer.WriteAttributeString("id", customerId);
            writer.WriteAttributeString("locationid", locationId);
            writer.WriteAttributeString("themeid", themeId);
            writer.WriteAttributeString("licensekey", licenseKey);
            writer.WriteEndElement();

            // COMMAND XML
            writer.WriteStartElement("COMMAND");
            writer.WriteAttributeString("name", command);
            writer.WriteRaw(xml);
            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.Close();

            return sb.ToString();
        }

        public static string FormatCommand(CommandProperties properties)
        {
            return FormatCommand(properties.CustomerId, properties.LocationId, properties.ThemeId, properties.CommandName, properties.CommandXml, properties.Expiration, properties.Availablility, properties.LicenseKey);
        }

        /// <summary>
        /// return the formatted execute xml that must be passed to the http://license.mynextep.net/services/processcommands.asmx service
        /// </summary>
        public static string FormatCommand(string customerId, string locationId, string themeId, string command, string xml, string licenseKey)
        {
            return FormatCommand(customerId, locationId, themeId, command, xml, -1, DateTime.MinValue, licenseKey);
        }

        /// <summary>
        /// return the formatted execute xml that must be passed to the http://license.mynextep.net/services/processcommands.asmx service
        /// </summary>
        public static string FormatCommand(string customerId, string locationId, string themeId, XmlElement command, string licenseKey)
        {
            return FormatCommand(customerId, locationId, themeId, command.LocalName, command.OuterXml, licenseKey);
        }
	}

	public class CommandProperties
    {
        private string _customerId;
        private string _locationId;
        private string _themeId;
        private string _licenseKey;
        private string _commandName;
        private string _commandXml;
        private int _expiration;
        private DateTime _availablilty;

        public CommandProperties(string customerId, string locationId, string themeId, string commandName, string commandXml, string licenseKey)
        {
            _customerId = customerId;
            _locationId = locationId;
            _themeId = themeId;
            _commandName = commandName;
            _commandXml = commandXml;
            _licenseKey = licenseKey;
            _expiration = 0;
            _availablilty = DateTime.MinValue;
        }

        public CommandProperties(string customerId, string locationId, string themeId, XmlElement command, string licenseKey) :
            this(customerId, locationId, themeId, command.LocalName, command.OuterXml, licenseKey)
        {
        }

        public string CustomerId
        {
            get
            {
                return _customerId;
            }
        }

        public string LocationId
        {
            get
            {
                return _locationId;
            }
        }

        public string LicenseKey
        {
            get
            {
                return _licenseKey;
            }
        }

        public string ThemeId
        {
            get
            {
                return _themeId;
            }
        }

        public string CommandName
        {
            get
            {
                return _commandName;
            }
        }

        public string CommandXml
        {
            get
            {
                return _commandXml;
            }
        }

        public int Expiration
        {
            get
            {
                return _expiration;
            }
            set
            {
                _expiration = value;
            }
        }

        public DateTime Availablility
        {
            get
            {
                return _availablilty;
            }
            set
            {
                _availablilty = value;
            }
        }
    }
}


