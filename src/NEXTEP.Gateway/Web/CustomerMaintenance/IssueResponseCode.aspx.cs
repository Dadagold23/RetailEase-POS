using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class IssueResponseCode : BaseCompanyMaintPage
    {
        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.LicenseKeyMaintenance;
            }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            CompanyIdentifier = CurrentCompany.CompanyIdentifier;
            int softwareLicenseID = -1;
            string licenseKey = "";
            int.TryParse(Request.QueryString["SoftwareLicenseId"], out softwareLicenseID);
            licenseKey = Request.QueryString["LicenseKey"].ToString();
            if (softwareLicenseID != -1) { SoftwareLicenseID = softwareLicenseID; }
            SoftwareLicenseKey = NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(licenseKey);
            lblKey.Text = FormatLicense(NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(SoftwareLicenseKey));
        }

        private string FormatLicense(string licenseKey)
        {
            return string.Format("{0}-{1}-{2}-{3}", licenseKey.Substring(0, 8), licenseKey.Substring(8, 8), licenseKey.Substring(16, 8), licenseKey.Substring(24, 8));
        }

        protected void btnIssueResponseCode_Click(object sender, EventArgs e)
        {
            string version = NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(txtVersion.Text);
            string computerName = NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(txtComputerName.Text);
            string macAddress = NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(txtMACAddress.Text);

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
            writer.WriteStartElement("ISSUERESPONSECODE");
            writer.WriteAttributeString("softwarelicenseid", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(SoftwareLicenseID.ToString()));
            writer.WriteAttributeString("version", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(version));
            writer.WriteAttributeString("computername", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(computerName));
            writer.WriteAttributeString("macaddress", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(macAddress));
            writer.WriteAttributeString("key", NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(SoftwareLicenseKey));

            writer.WriteEndElement();
            writer.Close();
            string message = sb.ToString();

            string response = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(CompanyIdentifier, "LocationId", "ThemeId", "IssueResponseCode", message);
            //string response = "";
            //base.ResultWriter.WriteStartElement("RESPONSECODE");
            //base.ResultWriter.WriteAttributeString("code", responseCode);
            //base.ResultWriter.WriteEndElement();

            XmlDocument xDoc = new XmlDocument();
            xDoc.LoadXml(response);

            XmlElement licenseAdminElement = xDoc["LICENSEADMIN"];
            XmlElement responseCodeElement = licenseAdminElement["RESPONSECODE"];//this may return a null element if issue occurs during web service call

            string generatedKey = responseCodeElement.Attributes["code"].Value;

            lblGeneratedKey.Text = formatLicenseKey(generatedKey);
            btnIssueResponseCode.Enabled = false;
        }

        private string formatLicenseKey(string responseCode)
        {
            return string.Format(@"Response Code: <b>{0}-{1}</b>", responseCode.Substring(0, 4), responseCode.Substring(4, 4));
        }

        private string SoftwareLicenseKey
        {
            get
            {
                if (ViewState["SoftwareLicenseKey"] != null)
                    return ViewState["SoftwareLicenseKey"].ToString();
                else
                    return "";
            }
            set
            {
                ViewState["SoftwareLicenseKey"] = value;
            }
        }

        private int SoftwareLicenseID
        {
            get
            {
                if (ViewState["SoftwareLicenseID"] != null)
                    return Convert.ToInt32(ViewState["SoftwareLicenseID"]);
                else
                    return -1;
            }
            set
            {
                ViewState["SoftwareLicenseID"] = value;
            }
        }

        private string CompanyIdentifier
        {
            get
            {
                if (ViewState["CompanyIdentifier"] != null)
                    return ViewState["CompanyIdentifier"].ToString();
                else
                    return "";
            }
            set
            {
                ViewState["CompanyIdentifier"] = value;
            }
        }

    }
}