using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.WebDashboard
{
    public partial class ForceUpdateDialogue : BasePage
    {
        private string _locationID;
        private string _statusType;

        protected void Page_Load(object sender, EventArgs e)
        {
            _locationID = Request.QueryString["locationid"].ToString();
            _statusType = Request.QueryString["statusType"].ToString();
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            Company comp = Company.GetCompany(base.CompanyId);
            XmlDocument xDoc = new XmlDocument();
            string action = updateList.SelectedValue;
            string message = String.Empty;

            try
            {
                switch (action)
                {
                    case "SoftwareAndMediaUpdate":
                        Logger.Publish(Log.LogLevel.Informational, "Sending ForceSoftwareUpdate Command (Software and Media) for : " + _locationID);
                        message = "<FORCESOFTWAREUPDATE mediaonly='false' location=\"" + _locationID + "\"/>";
                        //message = "<FORCESOFTWAREUPDATE mediaonly=\"" + "false" + "\"/>";
                        xDoc.LoadXml(message);
                        SendCommand(xDoc, comp.CompanyIdentifier, _locationID);
                        break;
                    case "MediaUpdate":
                        Logger.Publish(Log.LogLevel.Informational, "Sending ForceSoftwareUpdate Command (Media only) for : " + _locationID);
                        message = "<FORCESOFTWAREUPDATE mediaonly='true' location=\"" + _locationID + "\"/>";
                        //message = "<FORCESOFTWAREUPDATE mediaonly=\"" + "true" + "\"/>";
                        xDoc.LoadXml(message);
                        SendCommand(xDoc, comp.CompanyIdentifier, _locationID);
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, ex.Message); 
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OKClick", "CloseWindow();", true);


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
    }
}