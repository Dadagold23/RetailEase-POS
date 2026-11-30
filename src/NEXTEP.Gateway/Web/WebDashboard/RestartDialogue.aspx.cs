using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Data.Sql;
using System.Data.SqlClient;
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
    public partial class RestartDialogue : BasePage
    {
        private string deviceID;
        private string locationID;
        private string statusType;
        private string locationIdentifier;
        private bool _hasMultiplePrintQueues = false;



        protected void Page_Load(object sender, EventArgs e)
        {
            locationID = Request.QueryString["locationid"].ToString();
            deviceID = Request.QueryString["device"].ToString();
            statusType = Request.QueryString["statusType"].ToString();
            if (Request.QueryString["locationIdentifier"] != null) { locationIdentifier = Request.QueryString["locationIdentifier"].ToString(); }

            string pcid = deviceID.ToUpper();
            Common.API.Configuration cs;

            //locationIdentifier is only passed if the new Dashboard is being used.  It is not passed from the old one.
            if (string.IsNullOrEmpty(locationIdentifier))
            {
                cs = new Common.API.Configuration(ConfigurationFileType.DeviceXml, this.CurrentLocation);
            }
            else
            {
                cs = new Common.API.Configuration(ConfigurationFileType.DeviceXml, Common.API.Locations.GetLocation(locationIdentifier));
            }

            DataTable dt = cs.GetPrintQueuesOfDevice(pcid);

            if (CurrentUser.GetRights(Common.Enumerations.Permissions.Dashboard_LicenseKeyReset) == Common.Enumerations.PermissionRights.Full)
            {
                licenseKeyReset.Visible = true;
                licenseKeyResetLbl.Visible = true;
            }
            else
            {
                licenseKeyReset.Visible = false;
                licenseKeyResetLbl.Visible = false;
            }



            switch (statusType.ToLower())
            {
                case "menuboard":
                case "ddmd":
                case "dmd":
                case "osm":
                case "ipad":
                case "ipod":
                case "kds":
                case "printer":
                    remoteSupportRow.Visible = false;
                    remoteDeviceListRow.Visible = false;
                    break;
                default:
                    remoteSupportRow.Visible = true;
                    remoteDeviceListRow.Visible = true;
                    break;
            }

            //Handle PrintQueue availability for the ui
            if (dt != null)
            {
                if (dt.Rows.Count == 0)
                {
                    restartList.Items.Remove(restartList.Items.FindByValue("PrintQueue"));
                }

                if (dt.Rows.Count > 1)
                {
                    _hasMultiplePrintQueues = true;
                }

                if (statusType == "printer")
                {
                    Label1.Visible = false;
                    lblResetPrintQueue.Text = "Reset Print Queue " + deviceID.ToUpper();
                    lblResetPrintQueue.Visible = true;
                    chkDeletePrintQueues.Visible = true;
                    restartList.Items.Remove(restartList.Items.FindByValue("UserInterface"));
                    restartList.Items.Remove(restartList.Items.FindByValue("Client"));
                    restartList.Items.Remove(restartList.Items.FindByValue("Device"));

                    licenseKeyReset.Visible = false;
                    licenseKeyResetLbl.Visible = false;

                    remoteSupportRow.Visible = false;
                    remoteDeviceListRow.Visible = false;

                }

                ddlPrintQueuesSelect.DataSource = dt;
                ddlPrintQueuesSelect.DataBind();
            }

            if (licenseKeyReset.Visible)
            {
                Common.API.Configuration tmpofile = new Common.API.Configuration(ConfigurationFileType.TMProfile, this.CurrentLocation);
                XmlDocument tmprofilexml = tmpofile.Get();

                if (tmprofilexml.DocumentElement != null)
                {
                    XmlElement kiosk = (XmlElement)tmprofilexml.DocumentElement.SelectSingleNode(string.Format("//FILE[@name='kiosk.xml']/kiosks/kiosk[@pcid='{0}']", pcid));

                    if (kiosk != null)
                    {
                        XmlElement computer = (XmlElement)kiosk.SelectSingleNode("COMPUTER-DEVICE");
                        if (computer == null)
                            computer = (XmlElement)kiosk.SelectSingleNode("computer-device");

                        if (computer != null)
                        {
                            string lk = computer.GetAttribute("license-key");
                            if (!string.IsNullOrEmpty(lk))
                            {
                                try
                                {
                                    licenseKeyReset.Text = string.Format("{0}-{1}-{2}-{3}", lk.Substring(0, 8), lk.Substring(8, 8), lk.Substring(16, 8), lk.Substring(24, 8));

                                }
                                catch (Exception)
                                {
                                    licenseKeyReset.Text = lk;
                                }

                                ViewState["licenseKey"] = lk;
                            }
                            else
                            {
                                Logger.Publish(Log.LogLevel.Informational, "Restart Dialog: license-key is NULL! Location : " + this.CurrentLocation.LocationIdentifier);
                            }
                        }
                        else
                        {
                            Logger.Publish(Log.LogLevel.Informational, "Restart Dialog: computer-device is NULL! Location : " + this.CurrentLocation.LocationIdentifier);
                        }
                    }
                    else
                    {
                        Logger.Publish(Log.LogLevel.Informational, "Restart Dialog: kiosk is NULL! Location : " + this.CurrentLocation.LocationIdentifier);
                    }
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, "Restart Dialog: TM Profile is NULL! Location : " + this.CurrentLocation.LocationIdentifier);
                }
            }

            if (!IsPostBack)
            {
                deviceList.DataSource = cs.GetClientPCIDs();
                deviceList.DataBind();
                deviceList.Items.Add(new ListItem("TM", "__server"));
                foreach (ListItem item in deviceList.Items)
                {
                    item.Selected = (item.Value.ToUpper() == pcid);
                }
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
            label3.Visible = false;
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            ListItem reasonFindItem = reasonDropdown.Items.FindByValue(reasonBox.Text);
            if (reasonFindItem != null)
            {
                reasonDropdown.SelectedValue = reasonBox.Text;
            }

            if (!(reasonDropdown.SelectedIndex == 0) && (reasonDropdown.SelectedIndex != (reasonDropdown.Items.Count - 1) || (reasonBox.Text.Length != 0)))
            {
                try
                {
                    Company comp = Company.GetCompany(base.CompanyId);
                    XmlDocument xDoc = new XmlDocument();
                    string action = restartList.SelectedValue;
                    string name = String.Empty;
                    Locations currentLocation = NEXTEP.Gateway.Common.API.Locations.GetLocation(base.CompanyId, locationID);
                    int restartAction;


                    if (licenseKeyReset.Checked)
                    {
                        restartAction = 6;
                    }
                    else if (remoteSessionCB.Checked)
                    {
                        restartAction = 9;
                    }
                    else if (action == String.Empty && statusType == "printer")
                    {
                        restartAction = 5;
                    }
                    else
                    {
                        try
                        {

                            restartAction = (int)((RestartActions)Enum.Parse(typeof(RestartActions), action));//calling newly created external enum RestartActions 

                        }
                        catch (Exception)
                        {
                            return;
                        }
                    }



                    RestartLogging.LogRestart(new Guid(currentLocation.LocationId), deviceID, restartAction, new Guid(UserId), reasonDropdown.SelectedValue, reasonBox.Text);

                    if (licenseKeyReset.Checked)
                    {
                        if (ViewState["licenseKey"] != null && !string.IsNullOrEmpty(ViewState["licenseKey"].ToString()))
                        {

                            string message = string.Format("<RESETLICENSEKEY key='{0}' />", ViewState["licenseKey"].ToString());
                            NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(comp.CompanyIdentifier, currentLocation.LocationIdentifier, currentLocation.ThemeId, "ResetLicenseKey", message);
                        }
                        else
                        {
                            Logger.Publish(Log.LogLevel.Informational, string.Format("License Key is null, could not reset on device: {0}, Locations: {1}", deviceID, locationID));
                        }
                    }
                    else if (remoteSessionCB.Checked)
                    {
                        string targetpcid = deviceList.SelectedValue;
                        string message = string.Format("<REMOTESUPPORT pcid='{0}' targetpcid='{1}' />", deviceID, targetpcid);
                        NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(comp.CompanyIdentifier, currentLocation.LocationIdentifier, message);
                    }
                    else
                    {

                        switch (action)
                        {
                            case "":  //restartlist does not exist if we are reseting a server printer
                                {
                                    name = "__server";
                                    if (!chkDeletePrintQueues.Checked)
                                    {
                                        action = "ResetPrintQueue";
                                    }
                                    else
                                    {
                                        action = "ResetPrintQueueAndDeletePending";
                                    }

                                    Common.API.Configuration cs = new Common.API.Configuration(ConfigurationFileType.DeviceXml, this.CurrentLocation);
                                    string queueName = cs.GetPrintQueueOfPrinter(deviceID.ToUpper());

                                    string message = "<RESETPRINTQUEUE locationid=\"" + locationID + "\" name=\"" + name + "\" action=\"" + action + "\" pcid=\"" + queueName + "\"/>";
                                    xDoc.LoadXml(message);
                                    SendCommand(xDoc, comp.CompanyIdentifier, locationID);
                                    break;
                                }
                            case "PrintQueue":
                                {
                                    name = ddlPrintQueuesSelect.SelectedValue.ToString();
                                    if (!chkDeletePrintQueues.Checked)
                                    {
                                        action = "ResetPrintQueue";
                                    }
                                    else
                                    {
                                        action = "ResetPrintQueueAndDeletePending";
                                    }
                                    string message = "<RESETPRINTQUEUE locationid=\"" + locationID + "\" name=\"" + name + "\" action=\"" + action + "\" pcid=\"" + deviceID + "\"/>";
                                    xDoc.LoadXml(message);
                                    SendCommand(xDoc, comp.CompanyIdentifier, locationID);
                                    break;
                                }
                            default:
                                {
                                    string message = "<RESTART locationid=\"" + locationID + "\" action=\"" + action + "\" pcid=\"" + deviceID + "\"/>";
                                    xDoc.LoadXml(message);
                                    SendCommand(xDoc, comp.CompanyIdentifier, locationID);
                                    break;
                                }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }


            }

            ScriptManager.RegisterStartupScript(this, this.GetType(), "OKClick", "CancelEdit();", true);

        }

        /// <summary>
        /// Called if the user hits the 'lock' button.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnDeviceLock_Click(object sender, EventArgs e)
        {
            SendLockCommand(true);          
        }

        /// <summary>
        /// Called if the user hits the 'unlock' button.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnDeviceUnlock_Click(object sender, EventArgs e)
        {
            SendLockCommand(false);
        }

        /// <summary>
        /// Used to manually increment the 'counter' part of the device unlocking in an offline scenario.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnDeviceCounterIncrement_Click(object sender, EventArgs e)
        {
            Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(this.LocationId);

            // Get the current configuration in the kiosk.xml
            NEXTEP.Gateway.Common.API.Configuration config = new NEXTEP.Gateway.Common.API.Configuration(ConfigurationFileType.DeviceXml, loc);
            XmlDocument currentConfig = config.Get(); //.SelectNodes("./kiosks/kiosk[@pcid='" + pcid + "']/computer-device/configuration/printers/print-queue");
            XmlAttribute attribute = (XmlAttribute)currentConfig.SelectSingleNode("./kiosks/kiosk[@pcid='" + deviceID + "']/computer-device@unlockcounter");
            string encryptedValue = attribute.Value;
            string decryptedValue = NEXTEP.Common.Cryptography.Security.Decrypt(encryptedValue, NEXTEP.Common.Cryptography.EncryptionType.Enhanced);

            int currentCount;
            int newCount;
            if (!string.IsNullOrEmpty(decryptedValue) && int.TryParse(decryptedValue, out currentCount))
            {
                newCount = currentCount + 1;
                attribute.Value = newCount.ToString();
            } 

            config.Update(currentConfig, "Saving Unlock Code Increment");
        }
        
        private string GetMacAddress(XmlElement element)
        {
            string result = "";
            if (element == null)
            {
                return result;
            }

            XmlElement network = (XmlElement)element.SelectSingleNode("NETWORK");
            if (network != null)
            {
                result = network.GetAttribute("macaddress");
            }

            return result;
        }
        private int GetCounter(XmlElement element)
        {
            const int DEFAULT_VALUE = 100000;
            int counter = DEFAULT_VALUE;

            if (element == null)
            {
                return counter;
            }

            // Get the current configuration in the kiosk.xml
            try
            {
               string encryptedValue = element.GetAttribute("unlockcounter");
                
                if (!int.TryParse(encryptedValue, out counter))
                {
                    string decryptedValue = NEXTEP.Common.Cryptography.Security.Decrypt(encryptedValue, NEXTEP.Common.Cryptography.EncryptionType.Enhanced);
                    int.TryParse(decryptedValue, out counter);
                }
            }
            catch (Exception)
            {
                counter = DEFAULT_VALUE;
            }
            return counter;
        }

        /// <summary>
        /// Helper method. Send the lock command.
        /// </summary>
        /// <param name="deviceLock"></param>
        protected void SendLockCommand(bool deviceLock)
        {
            string message = "<DEVICELOCK locationid=\"" + locationID + "\" lockdevice=\"" + deviceLock + "\" pcid=\"" + deviceID + "\"/>";
            XmlDocument xDoc = new XmlDocument();
            xDoc.LoadXml(message);

            Company comp = Company.GetCompany(base.CompanyId);

            SendCommand(xDoc, comp.CompanyIdentifier, locationID);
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
                label3.Visible = true;
            }
            else
            {
                reasonBox.Visible = false;
                label3.Visible = false;
            }
        }

        protected void restartList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((restartList.SelectedValue == "PrintQueue") && (_hasMultiplePrintQueues))
            {
                lblPrintQueueSelect.Visible = true;
                ddlPrintQueuesSelect.Visible = true;
            }
            if (restartList.SelectedValue != "PrintQueue")
            {
                lblPrintQueueSelect.Visible = false;
                ddlPrintQueuesSelect.Visible = false;
                chkDeletePrintQueues.Visible = false;
            }
        }

		protected void remoteSessionCB_CheckedChanged(object sender, EventArgs e)
		{
			if (remoteSessionCB.Checked)
			{
				licenseKeyReset.Checked = false;
				restartList.ClearSelection();
				ddlPrintQueuesSelect.ClearSelection();
			}
		}

		protected void licenseKeyReset_CheckedChanged(object sender, EventArgs e)
		{
			if (licenseKeyReset.Checked)
			{
				remoteSessionCB.Checked = false;
				restartList.ClearSelection();
				ddlPrintQueuesSelect.ClearSelection();
			}
		}
    }
}