using System.Xml;
using System.Xml.XPath;

namespace NEXTEP.Gateway.Common.API
{
    /// <summary>
    /// The sole purpose of this class is to work with the PrintJob XML settings.
    /// </summary>
    public class PrintJobSettings
    {
        private readonly XmlNode _printJob;

        /// <summary>
        /// Constructor that takes the XML element of the print job we are working with.
        /// </summary>
        /// <param name="printJob"></param>
        public PrintJobSettings(IXPathNavigable printJob)
        {
            // Use IXPathNavigable and safe cast to XmlNode to accept other XML representations
            // of the print job if needed.
            _printJob = printJob as XmlNode;
        }

        /// <summary>
        /// If the print job is enabled, disable it; otherwise, enable it.
        /// </summary>
        /// <returns>Whether or not the print job is enabled after the toggle.</returns>
        public bool TogglePrintJob()
        {
            var result = false;
            if (IsEnabled())
            {
                SetPrintJob("false");
            }
            else
            {
                SetPrintJob("true");
                result = true;
            }
            return result;
        }

        #region XML Manipulation

        /// <summary>
        /// Set the "enabled" attribute on the print job.
        /// </summary>
        /// <param name="value"></param>
        private void SetPrintJob(string value)
        {
            var printJobElement = (XmlElement) _printJob;
            printJobElement.SetAttribute("enabled", value);
        }


        /// <summary>
        /// Check if the print job settings are set to enabled or not. 
        /// </summary>
        /// <returns>
        /// False if it is set to "false". 
        /// If it is set to true, not specified, or some unexpected value (e.g. empty string) return true.
        /// </returns>
        private bool IsEnabled() 
        {
            // Default to true.
            var result = true;

            if (_printJob != null && _printJob.Attributes != null && _printJob.Attributes["enabled"] != null)
            {
                var printJobElement = (XmlElement) _printJob;
                var value = printJobElement.GetAttribute("enabled");

                // Override the default case if the attribute is set to "false".
                if (value == "false")
                {
                    result = false;
                }
            }

            return result;
        }

        #endregion
    }
}
