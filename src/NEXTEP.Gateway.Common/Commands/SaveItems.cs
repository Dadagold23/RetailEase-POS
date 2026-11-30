using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.OrderProcess;
using System.Data;
using System.Data.SqlClient;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    /// <summary>
    /// saves (replaces) the existing items database with the passed in items xml
    /// </summary>
    public class SaveItems : BaseCommand
    {
        public override void Parse()
        {
            
            bool publish = false;
            if (!bool.TryParse(base.CommandXml.DocumentElement.GetAttribute("publish"), out publish))
            {
                publish = false;
            }

            //need to save just the item xml
            API.Logger.Publish(Log.LogLevel.Informational, string.Format("SaveItems received for company: {0}, location: {1}, publish to licensing: {2}", CompanyIdentifier, LocationIdentifier, publish.ToString()));

            try
            {
                string conString = Utilities.Database.GetTransDBConnectionStringByIdentifier(CompanyIdentifier);

                string locationMenuId = API.MenuManagement.FindActiveLocationMenuId(Company, Location.LocationId);

                //upadate the items xml
                OrderProcess.OrderProcess op = OrderProcess.OrderProcess.DeserializeAndMerge(Company, new Guid(Location.LocationId), CommandXmlString, locationMenuId);
                //save the objects to the db!
                op.SaveTrackedItems();

                //save to the locationmenus table
                string itemXmlString = op.Items.Serialize();

                Common.API.Audit audit = new Common.API.Audit(Company.CompanyId, Common.API.Audit.AuditAction.Publish, "LocationMenus", new Guid(Location.LocationId), "New Item Xml received for " + this.LocationIdentifier + " from the local server via SAVEITEM command");
                audit.AddDetail(API.Audit.AuditAction.Update, "ItemsXml", null);
                audit.Save();
                API.MenuManagement.SaveLocationItemXmlToLive(Company, Location.LocationId, itemXmlString, audit.AuditId, locationMenuId);

                //finally, udpate the waitingflag to not waiting...
                API.MenuManagement.UpdateWaitingFlag(Location,locationMenuId, false, API.MenuManagement.WaitingFlagSetReasons.WebServiceReturn, DateTime.Now);
                
                if (publish)
                {
                    //always push updates chagnes to licensing. this will push to the FTP and OO. publish to licensing (will save to the FTP)
                    NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdate webService = new NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate.PublishSoftwareUpdate();
                    webService.PublishItems(Location.CompanyIdentifier, Location.LocationIdentifier, Location.Theme.ThemeName, itemXmlString, DateTime.Now);
                }
            }
            finally
            {
            }
        }
    }
}

