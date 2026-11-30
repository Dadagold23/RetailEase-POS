using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using System.Xml.Serialization;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public partial class LicenseKeyGenerator : BaseCompanyMaintPage
    {
        #region Base Class Overrides
        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.LicenseKeyCreation;
            }
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {

        }
        #endregion Base Class Overrides
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        #region Form Actions
        protected void btnGenerateKeys_Click(object sender, EventArgs e)
        {
            int clientCount = 0;
            int primaryTMCount = 0;
            int secondaryTMCount = 0;
            int apiCount = 0;
            string notes = "";

            int.TryParse(txtClientCount.Text, out clientCount);
            int.TryParse(txtPTMCount.Text, out primaryTMCount);
            int.TryParse(txtSTMCount.Text, out secondaryTMCount);
            int.TryParse(txtAPIKeyCount.Text, out apiCount);
            notes = NEXTEP.Gateway.Common.Utilities.SqlHelper.CleanTextForDB(txtContractNumber.Text);

            List<string> clientKeys = new List<string>();
            List<string> ptmKeys = new List<string>();
            List<string> stmKeys = new List<string>();
            List<string> apiKeys = new List<string>();

            if (clientCount > 0 || primaryTMCount > 0 || secondaryTMCount > 0 || apiCount > 0)
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
                writer.WriteStartElement("ISSUELICENSEKEYS");
                writer.WriteAttributeString("notes", notes);
                writer.WriteAttributeString("client", clientCount.ToString());
                writer.WriteAttributeString("ptm", primaryTMCount.ToString());
                writer.WriteAttributeString("stm", secondaryTMCount.ToString());
                writer.WriteAttributeString("api", apiCount.ToString());
                writer.WriteAttributeString("useremail", NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser().Email);
                writer.WriteEndElement();
                writer.Close();

                Guid companyID = Guid.Parse(Session["CustomerMaintenance_CompanyId"].ToString());
                Company company = NEXTEP.Gateway.Common.API.Company.GetCompany(companyID.ToString());
                string companyIdentifier = company.CompanyIdentifier;

                string message = sb.ToString();

                string response = NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(companyIdentifier, "LocationId", "ThemeId", "IssueLicenseKeys", message);

				if (response != null)
                {
                    XmlDocument xDoc = new XmlDocument();
                    xDoc.LoadXml(response);

                    XmlElement licenseAdminElement = xDoc["LICENSEADMIN"];
                    
                    XmlElement licensesElement = licenseAdminElement["LICENSES"];//this may return a null element if issue occurs during web service call

                    if (licensesElement != null)
                    {
                        if (licensesElement.HasChildNodes)
                        {
                            foreach (XmlNode xnode in licensesElement.ChildNodes)
                            {
                                string licenseType = xnode.Attributes["type"].Value;
                                string licenseKey = xnode.Attributes["key"].Value;
                                switch (licenseType)
                                {
                                    case "client":
                                        clientKeys.Add(formatLicenseKey(licenseKey));
                                        break;
                                    case "ptm":
                                        ptmKeys.Add(formatLicenseKey(licenseKey));
                                        break;
                                    case "stm":
                                        stmKeys.Add(formatLicenseKey(licenseKey));
                                        break;
                                    case "api":
                                        apiKeys.Add(formatLicenseKey(licenseKey));
                                        break;
                                }
                            }

                            // We need to refresh the license keys now.
                            Logger.Publish(Log.LogLevel.Informational, "Preparing to reset the license key cache.");
                            ResetLicenseKeyCache();

                            lblLicenseeContract.Text = string.Format("{0} (Contract #: {1})", company.Name, notes);

                            clientRepeater.Visible = clientKeys.Count > 0;
                            clientRepeater.DataSource = clientKeys;
                            clientRepeater.DataBind();

                            ptmRepeater.Visible = ptmKeys.Count > 0;
                            ptmRepeater.DataSource = ptmKeys;
                            ptmRepeater.DataBind();

                            stmRepeater.Visible = stmKeys.Count > 0;
                            stmRepeater.DataSource = stmKeys;
                            stmRepeater.DataBind();

                            apiKeyRepeater.Visible = apiKeys.Count > 0;
                            apiKeyRepeater.DataSource = apiKeys;
                            apiKeyRepeater.DataBind();

                            //reset textboxes to 0 to prevent re-issuance of new keys.
                            txtContractNumber.Text = "";
                            txtClientCount.Text = "0";
                            txtPTMCount.Text = "0";
                            txtSTMCount.Text = "0";
                            txtAPIKeyCount.Text = "0";

                            lblLicenseeLabel.Visible = true;
                            lblNoLicenses.Visible = false;
                        }
                        else
                        {
                            //SP did not generate any licenses.  Unknown cause.
                            lblLicenseeLabel.Visible = false;
                            lblNoLicenses.Visible = true;
                        }

                        pnlKeys.Visible = true;
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('Unable to assign License Keys to " + company.Name + "');", true);
                        //Error occurred during Execution of SOAP Service.  Most likely cause is change in SP.  
                        lblNoLicenses.Visible = true;
                    }
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('Error occurred while requesting Web Service');", true);
                    //response returned null.  Problem processing command.  Most likely malformed XML which was unable to be parsed or configuration setting on SOAP Services.
                    lblNoLicenses.Visible = true;
                }
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('No Licenses Requested');", true);
                //Nothing requested
                lblNoLicenses.Visible = true;
            }
        }
        #endregion Form Actions

        public void ResetLicenseKeyCache()
        {
            bool bReturn = false;

            string sMessage = "";
            string sResponse = "";
            string sCompanyIdentifier = "";

            Guid companyID = Guid.Parse(Session["CustomerMaintenance_CompanyId"].ToString());
            Company company = NEXTEP.Gateway.Common.API.Company.GetCompany(companyID.ToString());

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb, new XmlWriterSettings() { OmitXmlDeclaration = true });
            writer.WriteStartElement("RESETLICENSEKEYCACHE");
            writer.WriteEndElement();
            writer.Close();

            sCompanyIdentifier = company.CompanyIdentifier;

            sMessage = sb.ToString();

            sResponse = Common.Utilities.LicensingUtility.SendCommand(sCompanyIdentifier, "LocationId", "themeId", sMessage, bReturn);

            if (!string.IsNullOrEmpty(sResponse))
            {
                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(sResponse);

                XmlNodeList xlResults = xDoc.SelectNodes("/RESULT/LICENSE/RESETLICENSEKEYCACHERESPONSE");

                if (xlResults != null && xlResults.Count > 0)
                {
                    // We are good.
                    Logger.Publish(Log.LogLevel.Informational, "Successfully reset the License Key Cache");
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, "FAILED reset the License Key Cache: Proper Node List was not present");
                }
            }
            else
            {
                Logger.Publish(Log.LogLevel.Informational, "FAILED reset the License Key Cache: Response was NULL or EMPTY");
            }
        }

        #region Formatting
        private string formatLicenseKey(string licenseKey)
        {
            return string.Format("{0}-{1}-{2}-{3}", licenseKey.Substring(0, 8), licenseKey.Substring(8, 8), licenseKey.Substring(16, 8), licenseKey.Substring(24, 8));
        }
        #endregion Formatting
    }
}