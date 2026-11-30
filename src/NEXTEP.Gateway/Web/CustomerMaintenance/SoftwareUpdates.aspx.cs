using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class SoftwareUpdates : BaseCompanyMaintPage
    {
      

        protected void Page_Load(object sender, EventArgs e)
        {
          
        }

        protected void btnFullSoftwareUpdate_Click(object sender, EventArgs e)
        {
            //TODO: DownloadLatest, and ensure the download is complete by calling CheckStatus on a timer before continuing
            SendSoftwareUpdateMessage(false);
        }

        protected void btnMediaSoftwareUpdate_Click(object sender, EventArgs e)
        {
            //TODO: DownloadLatest, and ensure the download is complete by calling CheckStatus on a timer before continuing
            SendSoftwareUpdateMessage(true);
        }

        private void SendSoftwareUpdateMessage(bool mediaOnly)
        {
            //////StringBuilder sb = new StringBuilder();
            //////XmlDocument xDoc = new XmlDocument();

            //////sb.Append("<FORCESOFTWAREUPDATE mediaonly='");
            //////sb.Append(mediaOnly.ToString());
            //////sb.Append("' />");
            //////xDoc.LoadXml(sb.ToString());
            //////NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(CurrentCompany.CompanyId, CurrentLocation.LocationId, xDoc.DocumentElement);

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.Xml.XmlWriter writer = System.Xml.XmlTextWriter.Create(sb);
            writer.WriteStartElement("FORCESOFTWAREUPDATE");
            writer.WriteAttributeString("mediaonly", mediaOnly.ToString());
            writer.WriteEndElement();
            writer.Close();
            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
            doc.LoadXml(sb.ToString());

            NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, doc.DocumentElement);


            //TODO start a timer, and update the ui with software update files as they are processed.
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            btnFullSoftwareUpdate.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
            btnMediaSoftwareUpdate.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
        }
    }
}
