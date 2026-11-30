using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using NEXTEP.Gateway.Common.API;


namespace NEXTEP.Gateway.Web.CustomerMaintenance.Audits
{
	public partial class ConfigurationXml : BasePage
    {
        private Guid _auditHeaderId;
        private Common.API.Audit _auditHeader;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _auditHeaderId = new Guid(Request.QueryString["auditheaderid"].ToString());
				_auditHeader = Common.API.Audit.GetAuditHeader(CurrentCompany.CompanyId, _auditHeaderId);
				bool hasRecords = Common.API.Configuration.AuditHasBackups(_auditHeaderId.ToString(), CurrentCompany.CompanyId);

				trNo.Visible = !hasRecords;
				trYes.Visible = hasRecords;
				btnOk.Visible = hasRecords;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                trNo.Visible = true;
            }
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            if (this.IsReadOnly)
            {
                return;
            }

            if (!Page.IsValid)
            {
                return;
            }

            try
            {

				foreach (string locationNumber in Common.API.Configuration.GetLocationsFromTM(CurrentCompany.CompanyId, CurrentLocation.LocationId))
				{
					Common.API.Locations loc = Common.API.Locations.GetLocation(CurrentCompany.CompanyId, locationNumber);
					Common.API.Audit locAudit = new Common.API.Audit(CurrentCompany.CompanyId, Common.API.Audit.AuditAction.Informational, "ConfigurationXml", new Guid(loc.LocationId), "Revert Publish from " + _auditHeader.TimeStamp.ToString("MM/dd/yyyy hh:mm:ss tt"));

					if (locationNumber == CurrentLocation.LocationIdentifier)
					{
                        Common.API.Configuration.RevertConfigurationFilesFromAudit(_auditHeader.AuditId.ToString(), CurrentCompany.CompanyId);
					}

					locAudit.AddDetail(Common.API.Audit.AuditAction.Informational, null, "Restore Reason: " + txtReason.Text);
					locAudit.Save();
				}

                Common.API.Configuration.CleanOldConfiguraitonBackups(CurrentCompany.CompanyId);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            ScriptManager.RegisterStartupScript(this, this.GetType(), "OKClick", "CancelEdit();", true);
        }


        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return NEXTEP.Gateway.Common.Enumerations.Permissions.CustomerMaintenance_Access; }
        }

        protected override void SetControlsForPageRights(Common.Enumerations.PermissionRights rights)
        {
            if (rights != Common.Enumerations.PermissionRights.Full)
            {
                btnOk.Visible = false;
            }
        }

        protected void cv_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = false;
            //give a reason
            if (txtReason.Text.Trim().Length > 6 && txtReason.Text.Trim().Contains(' '))
            {
                args.IsValid = true;
            }
        }
    }
}