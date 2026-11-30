using System;
using System.Text;
using System.Xml;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// Utility class for data access functions, getting files from servers, etc.
    /// </summary>
    public class PaymentButtonUtility
    { 
        // Constants
        private const string _KIOSK_TEXT_FOLDERPATH = "Text";
        private const string _KIOSK_TEXT_FILENAME = "KioskText.xml";
        private const string _EXCEPTION_READ_LOCATION = "Exception trying to read the location from cache or the database.";
        
        // Location property
        private readonly Locations _location;

        // Constructor
        public PaymentButtonUtility(string locationId)
        {
            _location = ReadLocation(locationId);

        }

        /// <summary>
        /// Read location information. Will throw an exception if the database is
        /// not available, and the location isn't already cached.
        /// </summary>
        /// <returns></returns>
        private static Locations ReadLocation(string locationId)
        {
            Locations result;
            try
            {
                result = Locations.GetLocation(locationId);
            }
            catch (Exception ex)
            {
                throw new Exception(_EXCEPTION_READ_LOCATION, ex);
            }
            return result;
        }

        /// <summary>
        /// Execute the stored procedure to get the KioskTextXML. Return the results as an XML Document.
        /// </summary>
        /// <returns></returns>
        public XmlDocument ReadKioskXml()
        {
            Configuration config = new Configuration(ConfigurationFileType.KioskTextXML, _location);
            return config.Get();
        }

        /// <summary>
        /// Execute the stored procedure to get the POSPaymentButtons.
        /// </summary>
        /// <returns></returns>
        public XmlDocument ReadPaymentButtonsXml()
        {
            Configuration config = new Configuration(ConfigurationFileType.POSPaymentButtons, _location);
            return config.Get();
        }


        /// <summary>
        /// Execute the stored procedure TM XML.
        /// </summary>
        /// <returns></returns>
        public XmlDocument ReadTransactionManagerXml()
        {
            // Executes Configuration_GetTransactionManagerProfileXml
            Configuration config = new Configuration(ConfigurationFileType.TMProfile, _location);
            return config.Get();
        }

        /// <summary>
        /// Execute the stored procedure to get the discounts XML.
        /// </summary>
        /// <returns></returns>
        public XmlDocument ReadDiscountXml()
        {
            Configuration config = new Configuration(ConfigurationFileType.DiscountXML, _location);
            return config.Get();
        }


        /// <summary>
        /// Save the POS Button Layout XML.
        /// </summary>
        public int UpdateButtonsXml(XmlDocument doc, string auditNotes)
        {
            Configuration config = new Configuration(ConfigurationFileType.POSPaymentButtons, _location);
            int returnValue = config.Update(doc, auditNotes);
            return returnValue;
        }

        /// <summary>
        /// Download the payment buttons XML if it is valid.
        /// </summary>
        /// <returns></returns>
        public XmlDocument DownloadKioskTextXml(string companyIdentifier, string themeId)
        {
            // Something like ZOU and Zoup
            XmlDocument result = new XmlDocument();

            // Our hook to the license server.
            PublishSoftwareUpdateWse update = new PublishSoftwareUpdateWse();

            // Parameters to the license server.
            FileType fileType = FileType.Media;
            string folderPath = _KIOSK_TEXT_FOLDERPATH;
            string fileName = _KIOSK_TEXT_FILENAME;

            // Try to pass all the parameters to the license server.
            try
            {
                // Go out and download the file through the licensing service.
                FileTransferStream fileTransferStream = update.DownloadFile(
                    companyIdentifier,
                    themeId,
                    fileType,
                    folderPath,
                    fileName);

                // Read the stream to the end.
                Encoding encoding = Encoding.UTF8;
                string kioskText = encoding.GetString(fileTransferStream.fileData);

                // If the XML is valid, update the result.
                if (XmlUtility.IsValidXml(kioskText))
                {
                    result.LoadXml(kioskText);
                }
            }
            catch (Exception)
            {
                // This could be something like a 404 exception because the file
                // does not exist. Ignore it, and return an empty XmlDocument if
                // the file doesn't exist.
            }
            return result;
        }
    }
}
