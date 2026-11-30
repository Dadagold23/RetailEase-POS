using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.Commands
{
    public class RequestSystemRestore : BaseCommand
    {
        public override void Parse()
        {
            string lastPublish = "SystemXml";
            Log.Logger.Publish(Log.LogLevel.Informational, "Request for system restore from location " + LocationIdentifier + " customer id " + Location.CompanyIdentifier);
            NEXTEP.Gateway.Common.API.Configuration config = null;

            Common.Utilities.LicensingUtility.SendLogToTM(base.Location, $"Request System Restore from mynextep started. mynextep time: {DateTime.Now.ToString("yyyy-MM-DD HH:mm:ss.fff")}");

            try
            {
                //Save System Xml
                config = new NEXTEP.Gateway.Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, Location);
                PublishConfig(config, "SystemXml");
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during system restore publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }


            try
            {
                //Discounts
                lastPublish = "Discounts";
                config = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DiscountXML, Location);
                PublishConfig(config, "Discounts");
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during system restore publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }

            try
            {
                //Promotions
                lastPublish = "Promotions";
                config = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PromotionXML, Location);
                PublishConfig(config, "Promotions");
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during system restore publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }

            try
            {
                //Employee Schedule
                lastPublish = "Employee Schedule";
                NEXTEP.Gateway.Common.API.EmployeeSchedule.PublishToServer(Location.CompanyId, LocationIdentifier);
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during system restore publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }

            try
            {
                //Employees
                lastPublish = "Employees";
                NEXTEP.Gateway.Common.API.Employee.PublishEmployees(Location.CompanyId, LocationIdentifier);
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during system restore publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }

            try
            {
                //Employee Security
                lastPublish = "Employee Security";
                NEXTEP.Gateway.Common.API.EmployeeRole.PublishRoles(Location);
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during system restore publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }

            try
            {
                //Order Info
                lastPublish = "Order Info";
                NEXTEP.Gateway.Common.API.OrderInfo.PublishOrderInfo(Location);
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during system restore publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }

            try
            {
                //Menus & Items
                lastPublish = "Save admin";
                SendSaveAdmin();
            }
            catch(Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during system restore publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }

            try
            {
                //Print Rules
                lastPublish = "Print Rules";
                PublishPrintJobs();
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during system restore publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }

            try
            {
                //accounts
                lastPublish = "Accounts";
                API.GuestAccounts.GuestAccountLocal.PublishAccount(null, Location.LocationId, Location.CompanyIdentifier);
                //API.Account.PublishAccounts(Company.CompanyId, Location.LocationId,  null);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during system restore publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
            }

            try
            {
                //TM Profile
                lastPublish = "TMProfile";
                config = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, Location);
                PublishConfig(config, "TMProfile");
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Error during system restore publishing for location" + LocationIdentifier + " attempted to publish " + lastPublish);
                Log.Logger.Publish(ex);
                //logged the failure, don't let it bother the next publish
            }

            Common.Utilities.LicensingUtility.SendCommand(Location, "SYSTEMPUBLISHCOMPLETE", $"<SYSTEMPUBLISHCOMPLETE source='REQUESTSYSTEMRESTORE' locationid='{LocationIdentifier}' ts='{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}' tm='true' user='none' />", null);

        }

        public void PublishConfig(API.Configuration config, string type)
        {
            if (config != null)
            {
                if (config.Publish() != API.Configuration.ConfigurationPublishResults.Success)
                {
                    throw new Exception("publish failed for " + type + " " + Location.LocationIdentifier.ToString());
                }
            }
            else
            {
                throw new Exception("Config null for type " + type + " location " + Location.LocationIdentifier);
            }
        }

        public void SendSaveAdmin()
        {

            Guid locationId = new Guid(Location.LocationId);
            string locationMenuId = API.MenuManagement.FindActiveLocationMenuId(Location.Company, Location.LocationId);
            Common.API.MenuManagement.ChangedXmlFiles changedFiles = Common.API.MenuManagement.GetChangedXml(Location.Company, locationId, locationMenuId);

            string menuBoards = null;
            NEXTEP.Gateway.Common.API.MenuManagement menuManager = new API.MenuManagement(Location.Company, Location.LocationId, API.MenuManagement.MenuManagementSource.LastPublished);
            
            if (!String.IsNullOrEmpty(menuManager.MenuBoardsXml))
            {
                menuBoards = menuManager.MenuBoardsXml;
                string tempMenuBoards = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenuBoardXML(locationId.ToString(), menuBoards, menuManager.ItemsXml, locationMenuId);
                if (!String.IsNullOrEmpty(tempMenuBoards))
                {
                    menuBoards = tempMenuBoards;
                }
            }

            string publishMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(locationId.ToString(), menuManager.MenusXml, menuManager.ItemsXml, locationMenuId);
            if (String.IsNullOrEmpty(publishMenus))
            {
                publishMenus = menuManager.MenusXml;
            }

            string publishEOSMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(locationId.ToString(), menuManager.EOSMenusXml, menuManager.ItemsXml, locationMenuId);
            if (String.IsNullOrEmpty(publishEOSMenus))
            {
                publishEOSMenus = menuManager.EOSMenusXml;
            }

            // Send the command down to the kiosk with the new xml
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb, settings);

            writer.WriteStartElement("SAVEADMIN");
            writer.WriteAttributeString("locationid", Location.LocationIdentifier);
            writer.WriteAttributeString("locationmenuid", locationMenuId);
            writer.WriteAttributeString("source", "0"); //0 source is for mynextep
            writer.WriteAttributeString("sourcetext", "Location publish by RequestSystemRestore command");

            if (!string.IsNullOrWhiteSpace(publishMenus))
            {
                writer.WriteRaw(publishMenus);
            }

            if (!String.IsNullOrEmpty(menuBoards))
            {
                writer.WriteRaw(menuBoards);
            }
            writer.WriteRaw(menuManager.ItemsXml);
            writer.WriteRaw(menuManager.DayPartsXml);
            writer.WriteRaw(menuManager.PriceLevelsXml);
            if (!String.IsNullOrEmpty(menuManager.DDMDXml))
            {
                writer.WriteRaw(menuManager.DDMDXml);
            }

            if (!String.IsNullOrEmpty(publishEOSMenus))
            {
                writer.WriteRaw("<EOSMENUS>" + publishEOSMenus + "</EOSMENUS>");
            }

            //write out the item classes as well in the publish
            writer.WriteRaw(API.ItemClass.GetItemClassesXml(Location.CompanyId, Location.LocationIdentifier));

            writer.WriteEndElement();
            writer.Close();
            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
            doc.LoadXml(sb.ToString());

            //send via command processor
            Common.Utilities.LicensingUtility.SendCommand(Location, "SAVEADMIN", sb.ToString());
           
        }

        private void PublishPrintJobs()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb);
            writer.WriteStartElement("SAVEPRINTRULES");
            writer.WriteAttributeString("locationid", Location.LocationIdentifier);
            writer.WriteRaw(Common.API.SystemManagement.GetPrintRules(Location.CompanyId, Location.LocationId));
            writer.WriteEndElement();
            writer.Close();
            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
            doc.LoadXml(sb.ToString());

            NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(Location.CompanyIdentifier, Location.LocationIdentifier, doc.DocumentElement);
        }
    }
}
