using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Xml.Linq;
using System.Web;
using System.Web.Profile;
using System.Web.Management;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml;
using System.Drawing;

using Microsoft.Reporting.WebForms;

using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Licensing.SoftwareLicensing;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.WebServices;


namespace NEXTEP.Gateway.Web.WebDashboard
{
    public partial class ActivateTM : BasePage
    {
        private string _deviceID;
        private string _locationID;
        private string _statusType;
        private string _deviceStatus;
        private string _locationIdentifier;

        protected void Page_Load(object sender, EventArgs e)
        {
            _locationID = Request.QueryString["locationid"].ToString();
            _deviceID = Request.QueryString["tmid"].ToString().ToUpper();
            _statusType = Request.QueryString["statusType"].ToString();
            _deviceStatus = Request.QueryString["deviceStatus"].ToString();
            if (Request.QueryString["locationIdentifier"] != null)
            {
                _locationIdentifier = Request.QueryString["locationIdentifier"].ToString(); //comes from the new Dashboard.  This is for when the CP is overridden by a location other than the base.
            }

            List<string> reasons = RestartLogging.GetReasons();
            if (reasonDropdown.Items.Count != reasons.Count)
            {
                reasonDropdown.Items.Clear();
                foreach (string reason in reasons)
                {
                    reasonDropdown.Items.Add(reason);
                }
            }

            reasonBox.Visible = false;
            lblReason.Visible = false;

            if(_deviceID.Length > 0)
            {
                lblActiveTM.Text = string.Format("Would you like to make {0} the active TM?", _deviceID);
            }

            if(_deviceStatus == "red")
            {
                chkActivateTM.Text = "Activate - WARNING: Activating a TM when the active TM is not available may result in data lost.";
            }
            else if(_deviceStatus == "notenabled")
            {
                chkActivateTM.Text = "Activate - WARNING: Redundancy is not setup at this location therefore transactions have not been synced. This should only be performed when the location is closed. Please verify the TM is available.";
            }

            // load the error grid with any Secondary TM conflicts
            DataTable dt = Common.API.Configuration.GetPrimarySecondaryTMConflicts(CurrentCompany.CompanyId, base.CurrentLocation.LocationIdentifier);

            if (dt != null && dt.Rows.Count > 0)
            {
                gvSTMConflictErrors.DataSource = dt;
                gvSTMConflictErrors.DataBind();
                lblSTMConflictErrors.Visible = true;
                gvSTMConflictErrors.Visible = true;
            }
            else
            {
                lblSTMConflictErrors.Visible = false;
                gvSTMConflictErrors.Visible = false;
            }
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            ListItem reasonFindItem = reasonDropdown.Items.FindByValue(reasonBox.Text);
            if ( reasonFindItem != null)
            {
                reasonDropdown.SelectedValue = reasonBox.Text;
            }

			if (!(reasonDropdown.SelectedIndex == 0) && (reasonDropdown.SelectedIndex != (reasonDropdown.Items.Count - 1) || (reasonBox.Text.Length != 0)))
            {
                try
                {
                    if (chkActivateTM.Checked)
                    {
                        Company comp = Company.GetCompany(base.CompanyId);
                        XmlDocument xDoc = new XmlDocument();

                        // send activate TM command
                        // If Tm is hosting multiple locations, need to add LocationIds of all
                        XDocument commandDoc = new XDocument();
                        XElement rootelement = new XElement("ACTIVATETM");
                        if (_locationIdentifier == null)
                        {
                            rootelement.SetAttributeValue("location", base.CurrentLocation.LocationIdentifier);
                        }
                        else
                        {
                            rootelement.SetAttributeValue("location", _locationIdentifier.ToUpper());
                        }
                        rootelement.SetAttributeValue("tmid", _deviceID);
                        commandDoc.Add(rootelement);
                        if (_locationIdentifier == null)
                        {
                            Common.Utilities.LicensingUtility.SendCommand(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, commandDoc.ToString());
                        }
                        else
                        {
                            Common.Utilities.LicensingUtility.SendCommand(CurrentCompany.CompanyIdentifier, _locationIdentifier.ToUpper(), commandDoc.ToString());
                        }

                        RestartLogging.LogRestart(new Guid(base.CurrentLocation.LocationId), _deviceID, (int) RestartActions.ActivateTM, new Guid(UserId), reasonDropdown.SelectedValue, reasonBox.Text);
                    }
				}
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OKClick", "CancelEdit();", true);
            }            
        }

        private void SendCommand(XmlDocument xDoc, string companyId, string locationId)
        {
            NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(companyId, locationId, xDoc.DocumentElement);
        }


        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Dashboard_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            if (rights == Common.Enumerations.PermissionRights.ReadOnly)
            {
                btnOk.Enabled = false;
            }
        }

        protected void reasonDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (reasonDropdown.SelectedValue == "Other")
            {
                reasonBox.Visible = true;
                lblReason.Visible = true;
            }
            else
            {
                reasonBox.Visible = false;
                lblReason.Visible = false;
            }
        }
    }
}