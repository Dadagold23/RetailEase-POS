using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API.DataSharing
{
    public class DataSharingSettings
    {
        /*
         * Example Data
         * <DATASHARING>
         *    <POLL url="https://datatasharing.localhost/compass/getdata/cmp/vznbskrg" method="POST" datasharingtype="1" apikey="83227B65A52F4AFE9F7771CD608A5811"/>
         *    <PUBLISH url="ftp.mynextep.net" directory="/" username="" password="" usesecureftp="true" filename="" />
         * </DATASHARING>
         */
        public DataSharingSettings()
        { }
        
        public DataSharingSettings(XElement customXML)
        {
            CustomXML = customXML;
            PollingXML = customXML.Element("POLL");
            PublishingXML = customXML.Element("PUBLISH");
            CustomXML = customXML;
        }

        [JsonIgnore]
        public XElement CustomXML { get; set; }
        [JsonIgnore]
        public XElement PollingXML { get; set; }
        [JsonIgnore]
        public XElement PublishingXML { get; set; }

        #region Polling Data
        public DataSharingType PollingDataSharingType { get; set; }

        public Guid PollingApiKey { get; set; }

        public string PollingMethod { get; set; }

        public string PollingUrl { get; set; }

        #endregion Polling Data
        #region Publishing Data
        public string PublishingUrl { get; set; }

        public string PublishingUsername { get; set; }

        public string PublishingPassword { get; set; }

        public bool PublishingUseSecureFTP { get; set; }

        public string PublishingDirectory { get; set; }

        public string PublishingFilename { get; set; }

        #endregion

        public DataSharingRequest Request { get; set; }

        public void Init()
        {
            int dataSharingType = 0;
            if (PollingXML.Attribute("datasharingtype") != null)
            {
                if (int.TryParse(PollingXML.Attribute("datasharingtype").Value, out dataSharingType))
                {
                    PollingDataSharingType = (DataSharingType)Enum.Parse(typeof(DataSharingType), dataSharingType.ToString());
                }
                else
                {
                    PollingDataSharingType = DataSharingType.None;
                }
            }
            else
            {
                PollingDataSharingType = DataSharingType.None;
            }

            if (PollingXML.Attribute("apikey") != null && PollingXML.Attribute("apikey").Value.Length == 32)
            {
                Guid apikey = Guid.Empty;
                if (!Guid.TryParse(PollingXML.Attribute("apikey").Value, out apikey))
                {
                    PollingApiKey = Guid.Empty;
                }
                else
                {
                    PollingApiKey = apikey;
                }
            }
            else
            {
                PollingApiKey = Guid.Empty;
            }

            if (PollingXML.Attribute("method") != null)
            {
                PollingMethod = PollingXML.Attribute("method").Value.ToUpper();
            }
            else
            {
                PollingMethod = "GET";
            }

            if(PollingXML.Attribute("url") != null)
            {
                PollingUrl = PollingXML.Attribute("url").Value;
            }

            if (PublishingXML.Attribute("url") != null)
            {
                PublishingUrl = PublishingXML.Attribute("url").Value;
            }
            else
            {
                PublishingUrl = string.Empty;
            }

            if (PublishingXML.Attribute("username") != null)
            {
                PublishingUsername = PublishingXML.Attribute("username").Value;
            }
            else
            {
                PublishingUsername = string.Empty;
            }

            if (PublishingXML.Attribute("password") != null)
            {
                PublishingPassword = PublishingXML.Attribute("password").Value;
            }
            else
            {
                PublishingPassword = string.Empty;
            }

            if (PublishingXML.Attribute("usesecureftp") != null)
            {
                bool useSecureFTP = false;
                if (!bool.TryParse(PublishingXML.Attribute("usesecureftp").Value, out useSecureFTP))
                {
                    PublishingUseSecureFTP = false;
                }
                else
                {
                    PublishingUseSecureFTP = useSecureFTP;
                }
            }
            else
            {
                PublishingUseSecureFTP = false;
            }

            if (PublishingXML.Attribute("directory") != null)
            {
                PublishingDirectory = PublishingXML.Attribute("directory").Value;
            }
            else
            {
                PublishingDirectory = string.Empty;
            }

            if (PublishingXML.Attribute("filename") != null)
            {
                PublishingFilename = PublishingXML.Attribute("filename").Value;
            }
            else
            {
                PublishingFilename = string.Empty;
            }
        }

        public bool IsValidSettings()
        {
            bool isValid = true;
            if(CustomXML == null) { isValid = false; }
            
            //validate polling required data.
            if (string.IsNullOrWhiteSpace(this.PollingUrl) || 
                this.PollingDataSharingType == DataSharingType.None ||
                string.IsNullOrWhiteSpace(this.PollingApiKey.ToString())) { isValid = false; }

            //validate publishing required data
            if(string.IsNullOrWhiteSpace(this.PublishingUrl) || 
                string.IsNullOrWhiteSpace(this.PublishingUsername) ||
                string.IsNullOrWhiteSpace(this.PublishingPassword) ||
                string.IsNullOrWhiteSpace(this.PublishingFilename)) { isValid = false; }

            return isValid;
        }
    }
}
