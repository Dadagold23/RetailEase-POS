using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.ComponentModel;

namespace NEXTEP.Gateway.WebServices
{
    /// <summary>
    /// Summary description for CommandProcessor
    /// </summary>
    [WebService(Namespace = "http://mynextep.net/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationCommands : System.Web.Services.WebService
    {
        [WebMethod]
        public NEXTEP.Gateway.Common.Commands.CommandResult Execute(string customerId, string locationId, string themeId, string commandXml)
        {
            try
            {
                NEXTEP.Gateway.Common.Commands.CommandResult result = null;
                
                if (string.IsNullOrEmpty(customerId))
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, "No customerid passed for command: " + GetCommandForLog(commandXml));
                    result = new Common.Commands.CommandResult();
                    result.Success = false;
                    result.ExceptionMessage = string.Empty;
                    result.ErrorCode = 1;
                    return result;
                }

                Common.API.Company comp = Common.API.Company.GetCompanyFromCompanyIdentifier(customerId);
                if (comp == null)
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, "Invalid or archived customerid passed for command. id: {0}, location: {1}, commandxml: {2}" , 
                                    (customerId ?? "NULL"),
                                    (locationId ?? "NULL"),
                                    (GetCommandForLog(commandXml)));

                    result = new Common.Commands.CommandResult();
                    result.Success = false;
                    result.ExceptionMessage = string.Empty;
                    result.ErrorCode = 1;
                    return result;
                }

                Common.API.Locations loc = Common.API.Locations.GetLocation(comp.CompanyId, locationId);
                if (loc == null)
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, "Invalid or archived locationid passed for command. id: {0}, location: {1}, commandxml: {2}",
                                    (customerId ?? "NULL"),
                                    (locationId ?? "NULL"),
                                    (GetCommandForLog(commandXml)));

                    result.Success = false;
                    result.ExceptionMessage = string.Empty;
                    result.ErrorCode = 1;
                    return result;
                }
                

                //route the command to the command factory, log and bail if command is not found.
                return NEXTEP.Gateway.Common.Commands.CommandFactory.ExecuteCommand(customerId, locationId, themeId, commandXml);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Exception executing command for customer: {0}, location: {1}, commandxml: {2}",
                                    (customerId ?? "NULL"),
                                    (locationId ?? "NULL"),
                                    (GetCommandForLog(commandXml)));

                Log.Logger.Publish(ex);
                throw;
            }
        }


        private static string GetCommandForLog(string commandXml)
        {
            if (string.IsNullOrWhiteSpace(commandXml))
            {
                return "NULL";
            }

            if (commandXml.Length > 101)
            {
                return commandXml.Substring(0, 100);
            }

            return commandXml;
        }
    }
}