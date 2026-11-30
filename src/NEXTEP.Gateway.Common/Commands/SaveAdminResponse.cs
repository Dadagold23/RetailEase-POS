using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NEXTEP.Log;

namespace NEXTEP.Gateway.Common.Commands
{
    public class SaveAdminResponse : BaseCommand
    {
        public override void Parse()
        {
            
            
            // Get locationMnuId here to pass as parameter in the following method.
            
            string locationMenuId = CommandXml.DocumentElement.GetAttribute("locationmenuid");
            API.Logger.Publish(Log.LogLevel.Informational, string.Format("SaveAdminResponse received for Tm for company: {0}, location: {1}, locationMenuId: {2}", CompanyIdentifier, LocationIdentifier, locationMenuId));
    
            if (string.IsNullOrEmpty(locationMenuId))
            {
                locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(Company, Location.LocationId.ToString());
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("SaveAdminResponse received  and passing locationmenuid for company: {0}, location: {1},locationIdentifier: {2} locationMenuId: {3}", CompanyIdentifier, LocationIdentifier, Location.LocationId.ToString(), locationMenuId));
            }
            //simple, udpate the waitingflag to not waiting...and make flags the menu as active
            
            API.MenuManagement.UpdateWaitingFlag(Location,locationMenuId,false, API.MenuManagement.WaitingFlagSetReasons.WebServiceReturn, DateTime.Now);
       
        }
    }
}
