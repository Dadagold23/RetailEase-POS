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
    public partial class LocationMenus : BasePage
    {
        private Guid _auditHeaderId;
        private Common.API.Audit _auditHeader;
        private Common.API.MenuManagement _mm;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _auditHeaderId = new Guid(Request.QueryString["auditheaderid"].ToString());

                //Figure out if a restore is possible by searching for the restore xml based on the audit header id.
                _mm = new Common.API.MenuManagement(CurrentLocation.Company, new Guid(CurrentLocation.LocationId), _auditHeaderId);

                if (_mm.HasData)
                {
                    _auditHeader = Common.API.Audit.GetAuditHeader(CurrentCompany.CompanyId, _auditHeaderId);
                }

                if (_auditHeader != null)
                {
                    lblMsg.Text = string.Format(Resources.NotificationMessages.Menus_RollbackMessage, _auditHeader.TimeStamp, _auditHeader.LastSavedUserName);
                }

                trNo.Visible = !_mm.HasData;
                trYes.Visible = _mm.HasData;
                btnOk.Visible = _mm.HasData;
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
                //create an audit with why this happened:
                Common.API.Audit a = new Common.API.Audit(CurrentCompany.CompanyId, Common.API.Audit.AuditAction.Informational, "LocationMenus", new Guid(CurrentLocation.LocationId),
                                    "Menu was restored back to the version from " + _auditHeader.TimeStamp.ToString("MM/dd/yyyy hh:mm:ss tt") + " that was changed by user: " + _auditHeader.LastSavedUserName);

                //execute! the revert. two step process. first update the xml (easy part) then update the item database with any needed changes

                //Passes the current locationMenuid to save in database
                string locationMenuId = MenuManagement.CurrentMenuValues.CurrentOrderProcess.LocationMenuId;

                Common.API.MenuManagement.SaveToSavedCopy(CurrentLocation.Company, locationMenuId, CurrentLocation.LocationId, _mm.MenusXml, _mm.ItemsXml, _mm.DayPartsXml,
                                                                _mm.UDFXml, "<SYSTEM />", _mm.PriceLevelsXml, _mm.MenuBoardsXml
                                                                , _mm.EOSMenusXml, _mm.DDMDXml, null);

                OrderProcess.OrderProcess opFromXml = new OrderProcess.OrderProcess(CurrentCompany, new Guid(CurrentLocation.LocationId), locationMenuId, false, false);
                opFromXml.Items.Deserialize(_mm.ItemsXml);
                MenuManagement.CurrentMenuValues.CurrentOrderProcess.MergeOrderProcess(opFromXml);
                

                MenuManagement.CurrentMenuValues.CurrentOrderProcess.SaveTrackedItems();

                a.AddDetail(Common.API.Audit.AuditAction.Informational, null, "Restore Reason: " + txtReason.Text);
                a.Save();

                //reload it all
                MenuManagement.CurrentMenuValues.ClearCurrentMenus();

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