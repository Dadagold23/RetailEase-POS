using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Data;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.Commands
{
    /// <summary>
    /// returns the requested location xml files (menus.xml, items.xml, etc...)
    /// </summary>
    class RequestLocationXml : BaseCommand 
    {
  
        
        public override void Parse()
        {
            bool requestItems = false;
            bool requestMenus = false;
            bool requestMenuBoards = false;
            bool requestEOSMenus = false;
            bool requestDDMD = false;
            bool requestDayparts = false;
            bool requestItemClass = false;
            bool requestPromotion = false;
            bool requestEmployees = false;
            bool requestEmployeeSchedules = false;
            bool requestEmployeeRoles = false;
            bool requestDiscounts = false;
            bool requestAccounts = false;
            bool requestPrintRules = false;
            bool requestDevices = false;
            bool requestLTOBucket = false;
            bool requestCombos = false;
            bool requestSystem = false;
            bool requestVouchers = false;

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("ltobucket"), out requestLTOBucket))
            {
                requestLTOBucket = false;
            }
            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("items"), out requestItems))
            {
                requestItems = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("menus"), out requestMenus))
            {
                requestMenus = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("menuboards"), out requestMenuBoards))
            {
                requestMenuBoards = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("eosmenus"), out requestEOSMenus))
            {
                requestEOSMenus = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("ddmds"), out requestDDMD))
            {
                requestDDMD = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("dayparts"), out requestDayparts))
            {
                requestDayparts = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("itemclass"), out requestItemClass))
            {
                requestItemClass = false;
            }
            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("promotion"), out requestPromotion))
            {
                requestPromotion = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("employees"), out requestEmployees))
            {
                requestEmployees = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("employeeschedules"), out requestEmployeeSchedules))
            {
                requestEmployeeSchedules = false;
            }
 
            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("employeeroles"), out requestEmployeeRoles))
            {
                requestEmployeeRoles = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("discounts"), out requestDiscounts))
            {
                requestDiscounts = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("accounts"), out requestAccounts))
            {
                requestAccounts = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("printrules"), out requestPrintRules))
            {
                requestPrintRules = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("devices"), out requestDevices))
            {
                requestDevices = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("combos"), out requestCombos))
            {
                requestCombos = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("system"), out requestSystem))
            {
                requestSystem = false;
            }

            if (!bool.TryParse(CommandXml.DocumentElement.GetAttribute("vouchers"), out requestVouchers))
            {
                requestVouchers = false;
            }

            ResultsWriter.WriteStartElement("LOCATIONXMLS");


            if (requestItems || requestMenus || requestMenuBoards || requestEOSMenus || requestDDMD || requestDayparts)
            {
                string locationMenuId = API.MenuManagement.FindActiveLocationMenuId(Location.Company, this.Location.LocationId);
                API.MenuManagement mm = new API.MenuManagement(Location.Company, Location.LocationId, locationMenuId, API.MenuManagement.MenuManagementSource.LastPublished);

                if (requestItems && mm.ItemsXml != null)
                {
                    API.Logger.Publish(Log.LogLevel.Informational, string.Format("New items.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                    ResultsWriter.WriteRaw(mm.ItemsXml); //no need to pull from the order process because the calculated items.xml is already there 
                }
                if (requestMenus && mm.MenusXml != null)
                {
                    API.Logger.Publish(Log.LogLevel.Informational, string.Format("New menus.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));

                    string publishMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(Location.LocationId, mm.MenusXml, mm.ItemsXml, locationMenuId);
                    if (String.IsNullOrEmpty(publishMenus))
                    {
                        publishMenus = mm.MenusXml;
                    }
                    ResultsWriter.WriteRaw(publishMenus);
                }
                if (requestMenuBoards && mm.MenuBoardsXml != null)
                {
                    API.Logger.Publish(Log.LogLevel.Informational, string.Format("New menuboards.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                    
                    string publishMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenuBoardXML(Location.LocationId, mm.MenuBoardsXml, mm.ItemsXml, locationMenuId);
                    if (String.IsNullOrEmpty(publishMenus))
                    {
                        publishMenus = mm.MenuBoardsXml;
                    }
                    ResultsWriter.WriteRaw(publishMenus);
                }
                if (requestEOSMenus && mm.EOSMenusXml != null)
                {
                    API.Logger.Publish(Log.LogLevel.Informational, string.Format("New eosmenus.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));

                    string publishMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(Location.LocationId, mm.EOSMenusXml, mm.ItemsXml, locationMenuId);
                    if (String.IsNullOrEmpty(publishMenus))
                    {
                        publishMenus = mm.EOSMenusXml;
                    }
                    if (requestMenus && requestEOSMenus)
                    {
                        publishMenus = "<EOSMENUS>" + publishMenus + "</EOSMENUS>";
                    }
                    ResultsWriter.WriteRaw(publishMenus);
                    
                }
                if (requestDDMD && mm.DDMDXml != null)
                {
                    API.Logger.Publish(Log.LogLevel.Informational, string.Format("New ddmd.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                    ResultsWriter.WriteRaw(mm.DDMDXml);
                }
                if (requestDayparts && mm.DayPartsXml != null)
                {
                    API.Logger.Publish(Log.LogLevel.Informational, string.Format("New Dayparts.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                    ResultsWriter.WriteRaw(mm.DayPartsXml);
                }
            }

            if (requestPromotion)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New promotion.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                API.Configuration promotionXml = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PromotionXML, Location);
                if (promotionXml.CheckIntegrity())
                {
                    ResultsWriter.WriteRaw(promotionXml.GetConfiguration());
                }
            }

            if (requestDiscounts)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New discounts.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                API.Configuration discountsXml = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.DiscountXML, Location);
                if (discountsXml.CheckIntegrity())
                {
                    ResultsWriter.WriteRaw(discountsXml.GetConfiguration());
                }
            }

            if (requestEmployees)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New employees.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                NEXTEP.Gateway.Common.API.Employee.WriteXml(ResultsWriter, Company.CompanyId, LocationIdentifier);
            }

            if (requestAccounts || requestVouchers)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New guest accounts.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                API.GuestAccounts.GuestAccountLocal.PublishAccount(null, Location.LocationId, Company.CompanyIdentifier);
                //List<string> emptyLocation = new List<string>();
                //NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocal.WriteAccountsXml(ResultsWriter, Company.CompanyIdentifier, null, Location.LocationId, emptyLocation);
            }

            if (requestEmployeeSchedules)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New employeeschedules.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                NEXTEP.Gateway.Common.API.EmployeeSchedule.WriteXml(ResultsWriter, Company.CompanyId, LocationIdentifier);
            }

            if (requestEmployeeRoles)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New employeeroles.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                NEXTEP.Gateway.Common.API.EmployeeRole.WriteXml(ResultsWriter, Location);
            }

            if (requestLTOBucket)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New ltobucket.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                
                API.Configuration ltobucketXML = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.LTOBucket, Location);
                if (ltobucketXML.CheckIntegrity())
                {
                    ResultsWriter.WriteRaw(ltobucketXML.GetConfiguration());
                }
            }
            if (requestItemClass)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New itemclass.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                ResultsWriter.WriteRaw(API.ItemClass.GetItemClassesXml(Company.CompanyId, LocationIdentifier));
            }

            if (requestPrintRules)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New print-rules.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                API.Configuration printRuleXml = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PrintJobs, Location);
                if (printRuleXml.CheckIntegrity())
                {
                    ResultsWriter.WriteRaw(printRuleXml.GetConfiguration());
                }
            }

            if(requestDevices)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New kiosk.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));

                // the TM profile contains the latest version of kiosk.xml for all locations hosted by a TM; the kiosk configuration
                // store by location is only a subset of the devices
                API.Configuration tmProfileConfig = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, Location);
                if (tmProfileConfig.CheckIntegrity())
                {
                    XmlDocument tmProfileXml = new XmlDocument();
                    tmProfileXml.LoadXml(tmProfileConfig.GetConfiguration());

                    if(tmProfileXml.DocumentElement != null)
                    {
                        XmlElement kioskXml = (XmlElement) tmProfileXml.DocumentElement.SelectSingleNode("./FILE[@name='kiosk.xml']/kiosks");
                        ResultsWriter.WriteRaw(kioskXml.OuterXml);
                    }
                }
            }

            if (requestCombos)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New combos.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                API.Configuration combosXml = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.CombosXml, Location);
                if (combosXml.CheckIntegrity())
                {
                    ResultsWriter.WriteRaw(combosXml.GetConfiguration());
                }
            }

            if (requestSystem)
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("New system.xml requested for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));
                API.Configuration systemXml = new API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, Location);
                if (systemXml.CheckIntegrity())
                {
                    ResultsWriter.WriteRaw(systemXml.GetConfiguration());
                }
            }

            ResultsWriter.WriteEndElement();
            ResultsWriter.Close();
        }
    }
}
