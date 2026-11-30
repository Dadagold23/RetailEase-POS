using NEXTEP.Gateway.Synchronization.Model;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to construct the SAVEADMIN message for publishing synchronization data.
    /// </summary>
    public class SaveAdminMessage
    {
        /// <summary>
        /// Construct SAVEADMIN message.
        /// </summary>
        /// <param name="saveAdminMessageParameters"></param>
        /// <returns></returns>
        public string Build(SaveAdminMessageParameters saveAdminMessageParameters) 
        {
            StringBuilder sb = new StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings
            {
                OmitXmlDeclaration = true
            };
            XmlWriter writer = XmlWriter.Create(sb, settings);

            writer.WriteStartElement("SAVEADMIN");
            writer.WriteAttributeString("locationid", saveAdminMessageParameters.LocationIdentifier);
            writer.WriteAttributeString("locationmenuid", saveAdminMessageParameters.LocationMenuId);
            writer.WriteAttributeString("source", saveAdminMessageParameters.Source);
            writer.WriteAttributeString("sourcetext", saveAdminMessageParameters.SourceText);
            writer.WriteRaw(saveAdminMessageParameters.Items);

            if (!string.IsNullOrEmpty(saveAdminMessageParameters.MenuBoards))
            {
                writer.WriteRaw(saveAdminMessageParameters.MenuBoards);
            }

            if (!string.IsNullOrEmpty(saveAdminMessageParameters.Menus))
            {
                writer.WriteRaw(saveAdminMessageParameters.Menus);
            }

            if (!string.IsNullOrEmpty(saveAdminMessageParameters.EosMenus))
            {
                writer.WriteRaw(saveAdminMessageParameters.EosMenus);
            }

            writer.WriteRaw(saveAdminMessageParameters.ItemClasses);

            writer.WriteEndElement();
            writer.Close();

            return sb.ToString();
        }
    }
}