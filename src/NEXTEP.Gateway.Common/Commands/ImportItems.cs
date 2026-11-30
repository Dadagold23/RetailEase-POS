using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;


namespace NEXTEP.Gateway.Common.Commands
{
    public class ImportItems : BaseCommand
    {
        public override void Parse()
        {
            try
            {
                API.Logger.Publish(Log.LogLevel.Informational, string.Format("ImportItems received for company: {0}, location: {1}", CompanyIdentifier, LocationIdentifier));

                /* sample xml:
                <IMPORTITEMS locationid="00000073" conflictresolution="addandupdate">
                  <ITEM posid="123" itemtype="item" price="8.99" alcohol="false" enabled ="true">
                    <TEXT languageid="English" button="Organic Meal" receipt="Organic Meal" kitchen="Organic Meal" description="A satisfying and nutritious meal that contains no preservatives, pesticides, or additives of any kind. Gluten and worry free." menuboard="A satisfying and nutritious meal, gluten and worry free." menuboarddescription="Are you ready for healthy? This meal includes living and uncooked organic vegetarian foods, and will help you retain a higher level of enzymes, vitamins, minerals, and fibers." />
                    <ATTRIBUTE name="Spicy" value="false" />
                    <ATTRIBUTE name="Gluten" value="false" />
                  </ITEM>
                </IMPORTITEMS>
                */

                if (CommandXml.DocumentElement.SelectNodes("./ITEM").Count == 0)
                {
                    SetErrorResult(1, "No items found");
                    return;
                }

                string conflitRes = CommandXml.DocumentElement.GetAttribute("conflictresolution");
                ItemXmlImportParser parser = new ItemXmlImportParser(CommandXml.DocumentElement);

                Import.ConflictResolution resolution = Import.ConflictResolution.AddOnly;
                switch (conflitRes)
                {
                    case "addonly":
                        resolution = Import.ConflictResolution.AddAndUpdate;
                        break;
                    case "updateonly":
                        resolution = Import.ConflictResolution.AddAndUpdate;
                        break;
                    case "addandupdate":
                    case "":
                    default:
                        resolution = Import.ConflictResolution.AddAndUpdate;
                        break;
                }

                XmlDocument existingItemXml = new XmlDocument();
                string itemXmlString;

                string locationMenuId = API.MenuManagement.FindActiveLocationMenuId(Location.Company, Location.LocationId);
                //pull the existing item xml from the order process
                OrderProcess.OrderProcess op = new OrderProcess.OrderProcess(Location.Company, new Guid(base.Location.LocationId), locationMenuId, false, true);
                itemXmlString = op.Items.Serialize();
                existingItemXml.LoadXml(itemXmlString);

                //do the import! 
                NEXTEP.Import.Importer importer = new Import.Importer(Import.ImportType.Items, Import.SourceFileType.Object, null,System.Web.HttpContext.Current.Server.MapPath("~"), null, parser);
                importer.Convert();
                importer.Validate();
                importer.Merge(resolution, existingItemXml);

                SaveAndPublishChangesDown(op, existingItemXml.DocumentElement, locationMenuId);

                ResultsWriter.WriteStartElement("IMPORTSTATUS");
                ResultsWriter.WriteAttributeString("itemsimported", parser.ImportCount.ToString());
                ResultsWriter.WriteEndElement();
            }
            catch (Exception ex)
            {
                SetErrorResult(2, "Unable to map data");
                API.Logger.Publish(ex);
            }
        }

        private void SaveAndPublishChangesDown(OrderProcess.OrderProcess liveOP, XmlElement resultItemsXml, string locationMenuId)
        {
            //after a successful import. merge the results back into the database of items and publish the changes down to the local server
            OrderProcess.OrderProcess opFromXml = new OrderProcess.OrderProcess(Location.Company, new Guid(base.Location.LocationId), locationMenuId, false, false);
            opFromXml.Items.Deserialize(resultItemsXml.OuterXml);

            liveOP.MergeOrderProcess(opFromXml);
            liveOP.SaveTrackedItems();


            //now, push the item change down to the POP server by callign save admin
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriterSettings settings = new System.Xml.XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb, settings);

            writer.WriteStartElement("SAVEADMIN");
            writer.WriteAttributeString("locationid", LocationIdentifier);
            writer.WriteAttributeString("source", "1"); //source 1 is from custom
            writer.WriteAttributeString("sourcetext", "IMPORTITEMS Publish");
            writer.WriteRaw(liveOP.Items.Serialize());

            string itemXmlString = opFromXml.Items.Serialize();

            NEXTEP.Gateway.Common.API.MenuManagement mm = new Common.API.MenuManagement(Company, Location.LocationId, locationMenuId, Common.API.MenuManagement.MenuManagementSource.LastPublished);
            string tempMenuBoards = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenuBoardXML(Location.LocationId.ToString(), mm.MenuBoardsXml, itemXmlString, locationMenuId);
            if (tempMenuBoards != string.Empty)
            {
                writer.WriteRaw(tempMenuBoards);
            }

            string tmpMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(Location.LocationId.ToString(), mm.MenusXml, itemXmlString, locationMenuId);
            if (!string.IsNullOrWhiteSpace(tmpMenus))
            {
                writer.WriteRaw(tmpMenus);
            }

            tmpMenus = NEXTEP.Gateway.Common.API.MenuManagement.FormatMenusXml(Location.LocationId.ToString(), mm.EOSMenusXml, itemXmlString, locationMenuId);
            if (!string.IsNullOrWhiteSpace(tmpMenus))
            {
                writer.WriteRaw("<EOSMENUS>" + tmpMenus + "</EOSMENUS>");
            }


            writer.WriteEndElement();
            writer.Close();
            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
            doc.LoadXml(sb.ToString());

            //send back to the location via the command processor
            Common.Utilities.LicensingUtility.SendCommand(Location, "SAVEADMIN", sb.ToString());
        }
    }
}
