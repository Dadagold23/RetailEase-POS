using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Licensing.Common;
using NEXTEP.Gateway.Common.Licensing.Commands;
using NEXTEP.Gateway.Common.Properties;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class LicensingUtility
    {		
		static LicensingUtility()
        {
            //set the license key used for all calls 
            WebServiceUtility.SetLicenseKey(Properties.Settings.Default.Licensing_Key);
        }

        public static string LicenseKey
        {
            get
            {
                return Properties.Settings.Default.Licensing_Key;
            }
        }

        /// <summary>
        /// Call the licensing send command server with a secure license key attached
        /// </summary>
        public static bool SendCommand(API.Locations location, string commandName, string commandXml, DateTime? commandAvailability = null)
        {
            bool result = false;
            try
            {
                if (IsCompanyOKToPublishTo(location.CompanyIdentifier))
                {
                    ProcessCommands processor = new ProcessCommands();
                    string executeXml = WebServiceUtility.FormatCommand(location.CompanyIdentifier, location.LocationIdentifier, location.Theme.ThemeName, commandName, commandXml, 0, commandAvailability, WebServiceUtility.GetLicenseKey());
					//processor.ClientCertificates.Add(WebServiceUtility.GetClientCertificate());

					API.Logger.Publish(Log.LogLevel.Informational, string.Format("Sending Command {0} to Customer: {1}, Location {2}. Command Length: {3}", commandName, location.CompanyIdentifier, location.LocationIdentifier, executeXml.Length));

                    processor.Execute(executeXml);
                    result = true;
           
                    processor.Dispose();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            return result;
        }

        public static bool SendCommand(string customerIdentifier, string locationIdentifier, string themeId, XmlElement commandXml)
        {
            bool result = false;
            try
            {
                if (IsCompanyOKToPublishTo(customerIdentifier))
                {
                    ProcessCommands processor = new ProcessCommands();
                    string executeXml = WebServiceUtility.FormatCommand(customerIdentifier, locationIdentifier, themeId, commandXml);
					//processor.ClientCertificates.Add(WebServiceUtility.GetClientCertificate());

					API.Logger.Publish(Log.LogLevel.Informational, string.Format("Sending Command {0} to Customer: {1}, Location {2}, Theme: {3}. Command Length: {4}", commandXml.Name, customerIdentifier, locationIdentifier, themeId, executeXml.Length));

                    processor.Execute(executeXml);
                    result = true;
                    processor.Dispose();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            return result;
        }

        public static bool SendCommand(string customerIdentifier, string locationIdentifier, XmlElement commandXml)
        {
            bool result = false;
            try
            {
                if (IsCompanyOKToPublishTo(customerIdentifier))
                {
                    ProcessCommands processor = new ProcessCommands();
                    string executeXml = WebServiceUtility.FormatCommand(customerIdentifier, locationIdentifier, string.Empty, commandXml);
					//processor.ClientCertificates.Add(WebServiceUtility.GetClientCertificate());

					API.Logger.Publish(Log.LogLevel.Informational, string.Format("Sending Command {0} to Customer: {1}, Location {2}. Command Length: {3}", commandXml.Name, customerIdentifier, locationIdentifier, executeXml.Length));

                    processor.Execute(executeXml);
                    result = true;
                    processor.Dispose();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            return result;
        }

        public static string SendCommand(string customerIdentifier, string locationIdentifier, string themeId, string commandXml, bool returnString = true)
        {
            string result = string.Empty;
            try
            {
                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.LoadXml(commandXml);
                if (IsCompanyOKToPublishTo(customerIdentifier))
                {
                    ProcessCommands processor = new ProcessCommands();
                    string executeXml = WebServiceUtility.FormatCommand(customerIdentifier, locationIdentifier, themeId, doc.DocumentElement);
					//processor.ClientCertificates.Add(WebServiceUtility.GetClientCertificate());

					API.Logger.Publish(Log.LogLevel.Informational, string.Format("Sending Command {0} to Customer: {1}, Location {2}, Theme: {3}. Command Length: {4}", doc.DocumentElement.LocalName, customerIdentifier, locationIdentifier, themeId, executeXml.Length));

                    result = processor.Execute(executeXml);
                    processor.Dispose();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            return result;
        }

        public static void SendCommandAsync(string customerIdentifier, string locationIdentifier, string themeId, string commandXml, bool returnString = true)
        {
            string result = string.Empty;
            try
            {
                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.LoadXml(commandXml);
                if (IsCompanyOKToPublishTo(customerIdentifier))
                {
                    ProcessCommands processor = new ProcessCommands();
                    string executeXml = WebServiceUtility.FormatCommand(customerIdentifier, locationIdentifier, themeId, doc.DocumentElement);

                    API.Logger.Publish(Log.LogLevel.Informational, string.Format("Sending Command {0} to Customer: {1}, Location {2}, Theme: {3}. Command Length: {4}", doc.DocumentElement.LocalName, customerIdentifier, locationIdentifier, themeId, executeXml.Length));

                    processor.ExecuteAsync(executeXml);
                    processor.Dispose();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            
        }

        public static bool SendCommand(string customerIdentifier, string locationIdentifier, string themeIdentifier, string commandXml)
        {
            bool result = false;
            try
            {
                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.LoadXml(commandXml);
                SendCommand(customerIdentifier, locationIdentifier, themeIdentifier, doc.DocumentElement);
                result = true;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            return result;
        }

        public static bool SendCommand(string customerIdentifier, string locationIdentifier, string commandXml)
        {
            bool result = false;
            try
            {
                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.LoadXml(commandXml);
                SendCommand(customerIdentifier, locationIdentifier, doc.DocumentElement);
                result = true;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

            return result;
        }

        /// <summary>
        /// sends a command to the licensing admin service. this only handles a small subset of commands for administrative purposes. 
        /// such as for creating new customers or themes.
        /// </summary>
        public static string SendCommandToAdminService(string customerIdentifier, string locationIdentifier, string themeId, string commandName, string commandXml, bool extendedTimeout = false)
        {
            API.Logger.Publish(Log.LogLevel.Informational, string.Format("Sending Licensing ADMIN service Command {0} to Customer: {1}, Location {2}.", commandName, customerIdentifier, locationIdentifier));
            
            string executeXml = WebServiceUtility.FormatCommand(customerIdentifier, locationIdentifier, themeId, commandName, commandXml);

            if (Properties.Settings.Default.UseLicenseAdminWebService)
            {
                // use of the web service interface is for backwards compatibility; can be removed once the new REST API is live
                NEXTEP.Gateway.Common.Licensing.Admin.Commands.ProcessCommands processor = new Licensing.Admin.Commands.ProcessCommands();
                if (extendedTimeout)
                {
                    processor.Timeout = 600000;
                }

                return processor.Execute(executeXml);
            }
            else
            {
                HttpClient adminClient = new HttpClient();
                adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Properties.Settings.Default.Licensing_Key);
                Task<HttpResponseMessage> response = adminClient.PostAsXmlAsync($"{Settings.Default.LicenseAdminApiUri}/processcommands", XElement.Parse(executeXml));
                if (extendedTimeout)
                {
                    response.Wait(600000);
                }
                else
                {
                    response.Wait(); // default timeout;
                }

                if ((response.Result.StatusCode != HttpStatusCode.OK) && (response.Result.StatusCode != HttpStatusCode.NoContent))
                {
                    Task<string> errorMessage = response.Result.Content.ReadAsStringAsync();
                    errorMessage.Wait();
                    throw new Exception(errorMessage.Result);
                }
                else
                {
                    Task<string> postResult = response.Result.Content.ReadAsStringAsync();
                    postResult.Wait();
                    return postResult.Result;
                }
            }           
        }


        public static bool IsCompanyOKToPublishTo(string companyIdentifier)
        {
            if (NEXTEP.Gateway.Common.Properties.Settings.Default.PublishCompanies.Trim().Length > 0)
            {
                if (NEXTEP.Gateway.Common.Properties.Settings.Default.PublishCompanies.IndexOf(companyIdentifier) < 0)
                {
                    API.Logger.Publish(Log.LogLevel.Informational, "mynextep.net will not send commands to company: " + companyIdentifier + " due to publish settings in the web.config");
                    return false;
                }
            }

            return true;
        }


        /// <summary>
        /// will send a WRITETOLOG message to licensing which the location's local TM will pick up
        /// The message will be written to the TM's current log file exactly as passed
        /// </summary>
        public static void SendLogToTM(Locations location, string message)
        {
            try
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                System.Xml.XmlWriter writer = System.Xml.XmlWriter.Create(sb, settings);
                writer.WriteStartElement("WRITETOLOG");
                writer.WriteAttributeString("loglevel", "Informational");
                writer.WriteAttributeString("source", "MyNextep");
                writer.WriteAttributeString("message", message);
                Users currentUser = Users.GetCurrentLoggedInUser();
                if (currentUser != null)
                {
                    writer.WriteAttributeString("user", currentUser.Email);
                }
                writer.WriteEndElement();
                writer.Close();

                Utilities.LicensingUtility.SendCommand(location.CompanyIdentifier, location.LocationIdentifier, location.ThemeId, sb.ToString());
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
          
        }
    }
}
