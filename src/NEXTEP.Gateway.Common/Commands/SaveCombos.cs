using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.OrderProcess;
using System.Data;
using System.Data.SqlClient;
using System.Xml;
using NEXTEP.Log;

namespace NEXTEP.Gateway.Common.Commands
{
    /// <summary>
    /// saves (replaces) the existing items database with the passed in items xml
    /// </summary>
    public class SaveCombos : BaseCommand
    {
        public override void Parse()
        {
            
            bool publish = false;
            if (!bool.TryParse(base.CommandXml.DocumentElement.GetAttribute("publish"), out publish))
            {
                publish = false;
            }

            //need to save just the item xml
            API.Logger.Publish(Log.LogLevel.Informational, string.Format("SaveCombos received for company: {0}, location: {1}, publish to licensing: {2}", CompanyIdentifier, LocationIdentifier, publish.ToString()));

            try
            {
                string conString = Utilities.Database.GetMyNextepConnectionSring();

                string locationMenuId = API.MenuManagement.FindActiveLocationMenuId(Company, Location.LocationId);

                //update combos xml
                OrderProcess.OrderProcess op = new OrderProcess.OrderProcess(Company, new Guid(Location.LocationId), locationMenuId, false, false, new Guid(Company.CompanyId));

                XmlElement combos = (XmlElement) this.CommandXml.SelectSingleNode("//COMBOS");

                if (combos != null)
                {
                    //save the objects to the db!
                    op.CombosXml = combos.OuterXml;
                    op.SaveOrderProcessRecord();

                    Common.API.Audit audit = new Common.API.Audit(Company.CompanyId, Common.API.Audit.AuditAction.Publish, "LocationMenus", new Guid(Location.LocationId), "New Combo Xml received for " + this.LocationIdentifier + " from the local server via SAVECOMBO command");
                    audit.AddDetail(API.Audit.AuditAction.Update, "CombosXml", null);
                    audit.Save();

                    if (publish)
                    {
                        //save the items to the database
                        System.Text.StringBuilder sb = new System.Text.StringBuilder();
                        System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
                        settings.OmitXmlDeclaration = true;
                        System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb, settings);

                        writer.WriteStartElement("SAVEADMIN");
                        writer.WriteAttributeString("locationid", LocationIdentifier);
                        writer.WriteAttributeString("locationmenuid", locationMenuId);
                        writer.WriteRaw(combos.OuterXml); // write combos xml

                        writer.WriteEndElement();
                        writer.Close();
                        System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                        doc.LoadXml(sb.ToString());

                        //send back to the location via the command processor
                        Common.Utilities.LicensingUtility.SendCommand(Location, "SAVEADMIN", sb.ToString());
                    }
                }
                else
                {
                    Logger.Publish(LogLevel.Informational, "The SAVECOMBOS command does not include the COMBOS element");
                }
            }
            finally
            {
            }
        }
    }
}

