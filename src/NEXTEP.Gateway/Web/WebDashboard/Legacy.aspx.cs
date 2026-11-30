using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Profile;
using System.Web.Management;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Microsoft.Reporting.WebForms;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Licensing.SoftwareLicensing;
using NEXTEP.Common.Enumerations;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using System.Drawing;
using NEXTEP.Gateway.WebServices;
using System.Data.Sql;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Linq;
using NEXTEP.Gateway.Common.OnlineOrderingManagement;

namespace NEXTEP.Gateway.Web.WebDashboard
{
    public partial class Default : BasePage
    {
        private Common.API.Dashboard _dashboardData;
        private DataRow[] _deviceTemps;
        private double _lowTemp = 0;
        private double _highTemp = 0;
        private Boolean _temperatureRangeValid = false;

        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    lblLocationSelector.Text = RevenueCenterLabeltext + " Group";

                    bool userInCusMaint = CurrentUser.HasCustomerMaintenanceAccess();
                    if (Page.Request.QueryString["comp"] != null && userInCusMaint)
                    {
                        Common.API.Company comp = Common.API.Company.GetCompanyFromCompanyIdentifier(Page.Request.QueryString["comp"]);
                        if (comp != null)
                        {
                            base.CompanyId = comp.CompanyId;
                        }

                        if (Page.Request.QueryString["loc"] != null)
                        {
                            Common.API.Locations loc = Common.API.Locations.GetLocation(comp.CompanyId, Page.Request.QueryString["loc"]);
                            if (loc != null)
                            {
                                base.LocationId = loc.LocationId;
                            }
                        }
                    }

                    Common.API.Users.SetLastModule(User.Identity.Name, "Dashboard");

                    BindLocationGroups();
                    HandlePanels();
                }

                BindAutoRefresh();

                this.Title = "Dashboard";

                if (IsPostBack)
                {
                    if (Page.Request.Form["__EVENTTARGET"] == null || Page.Request.Form["__EVENTTARGET"].IndexOf("menu") < 0)
                    {


                        //don't waste time binding if this is the refresh
                        if (dgDevices.Rows.Count == 0)
                        {
                            if (!PopulateDashboard())
                            {
                                _priorId = null;
                            }
                        }
                    }
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }


        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            PopulateToggleImage();
            PopulateToggleImageOnRows();

            EnableDisableAllButton();
        }



        public override void CompanyChanged()
        {
            BindLocationGroups();
            PopulateToggleImage();
        }

        public override void LocationChanged()
        {
            HandlePanels();
            PopulateToggleImage();
        }


        private void BindLocationGroups()
        {
            try
            {
                ddlLocationGroups.Items.Clear();
                ddlLocationGroups.Items.Add(new ListItem("Selected " + RevenueCenterLabeltext, string.Empty));
                ddlLocationGroups.AppendDataBoundItems = true;
                ddlLocationGroups.DataValueField = "LocationGroupId";
                ddlLocationGroups.DataTextField = "LocationGroupName";
                ddlLocationGroups.DataSource = UserLocations.GetGroupsForUserAndCompany(CurrentUser, CurrentCompany);
                ddlLocationGroups.DataBind();
                ddlLocationGroups.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private string GetSelectedLocationId()
        {
            if (ddlLocationGroups.SelectedIndex > 0)
            {
                return ddlLocationGroups.SelectedValue;
            }
            else
            {
                return LocationId;
            }
        }

        private void BindAutoRefresh()
        {

            try
            {
                if (Session["autoRefresh"] == null)
                {
                    Session["autoRefresh"] = "On";
                    tmrAutoRefresh.Enabled = true;
                    ddlAutoRefresh.Text = "On";
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void HandlePanels()
        {
            try
            {
                //check for transaction database.
                bool dashboardPopulated = PopulateDashboard();

                //hide or show report menu if transaction database is available.
                if (pnlReport != null)
                {
                    pnlReport.Visible = dashboardPopulated;
                }

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                pnlReport.Visible = false;
            }
        }

        private string _priorId = null;
        private bool PopulateDashboard()
        {
            Modules.DataBaseType dbType = Modules.GetDataBaseType(base.CompanyId);
            if (_priorId == null || _priorId != GetSelectedLocationId())
            {
                if (IsLocation() == true)
                {
                    _dashboardData = new Common.API.Dashboard(GetSelectedLocationId());
                }
                else
                {
                    _dashboardData = new Common.API.Dashboard(base.CompanyId, GetSelectedLocationId());
                }
            }
            else
            {
                return true;
            }

            _priorId = GetSelectedLocationId();

            try
            {
                if (!_dashboardData.DataExists)
                {
                    return false;
                }

                try
                {
                    dgDevices.DataSource = _dashboardData.DeviceStatus;
                    dgDevices.DataMember = "Table";
                    dgDevices.DataBind();
                    PopulateToggleImageOnRows();
                    //group by location





                    if (CurrentUser.Company.CompanyIdentifier != "NEX")
                    {
                        dgDevices.Columns[3].Visible = false;
                    }

                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }

                DataRow dr = null;
                if (_dashboardData.PerformanceMetrics != null && _dashboardData.PerformanceMetrics.Rows.Count > 0)
                {
                    _dashboardData.PerformanceMetrics.AcceptChanges();
                    dr = _dashboardData.PerformanceMetrics.Rows[0];
                }

                switch (dbType)
                {
                    case Modules.DataBaseType.Deli:
                        lblCaption1.Text = "Counter Orders";
                        lblCaption1.Visible = true;

                        lblCaption2.Text = "Kiosk Orders";
                        lblCaption2.Visible = true;

                        lblCaption3.Text = "Online Orders";
                        lblCaption3.Visible = true;

                        lblCaption4.Text = "Total Orders";
                        lblCaption4.Visible = true;

                        lblCaption5.Text = "";
                        lblCaption5.Visible = true;

                        lblCaption6.Text = "Kiosk / Online Sales";
                        lblCaption6.Visible = true;

                        lblCaption7.Text = "Upsell Performance";
                        lblCaption7.Visible = true;

                        lblCaption8.Text = "On-time Percentage";
                        lblCaption8.Visible = true;

                        lblValue1.Text = (dr == null) ? "0" : dr["counterorders"].ToString();
                        lblCaption1.Visible = (lblValue1.Text.Length > 0) ? true : false;
                        lblValue1.Visible = (lblValue1.Text.Length > 0) ? true : false;

                        if (lblValue1.Text == "0")
                        {
                            lblCaption1.Visible = false;
                            lblValue1.Visible = false;
                        }


                        lblValue2.Text = (dr == null) ? "0" : dr["kioskorders"].ToString();
                        lblCaption2.Visible = (lblValue1.Text.Length > 0) ? true : false;
                        lblValue2.Visible = (lblValue2.Text.Length > 0) ? true : false;

                        if (lblValue2.Text == "0")
                        {
                            lblCaption2.Visible = false;
                            lblValue2.Visible = false;
                        }

                        lblValue3.Text = (dr == null) ? "0" : dr["onlineorders"].ToString();
                        lblCaption3.Visible = (lblValue1.Text.Length > 0) ? true : false;
                        lblValue3.Visible = (lblValue3.Text.Length > 0) ? true : false;

                        if (lblValue3.Text == "0")
                        {
                            lblCaption3.Visible = false;
                            lblValue3.Visible = false;
                        }

                        lblValue4.Text = (dr == null) ? "0" : dr["transactions"].ToString();
                        lblValue4.Visible = true;

                        lblValue5.Text = " ";
                        lblValue5.Visible = true;

                        lblValue6.Text = (dr == null) ? "$0.00" : Common.Utilities.StringUtility.FormatMoney(dr["dailyvolume"].ToString());
                        lblValue6.Visible = true;

                        lblValue7.Text = Common.Utilities.StringUtility.FormatMoney(_dashboardData.UpsellAmount.ToString());
                        lblValue7.Visible = true;

                        lblValue8.Text = (dr == null) ? "0%" : dr["ontimepercentage"].ToString() + "%";
                        lblValue8.Visible = true;

                        try
                        {
                            int onTimePercentage = 0;
                            if (dr != null)
                            {
                                onTimePercentage = Convert.ToInt32(dr["ontimepercentage"]);
                            }

                            if (onTimePercentage > 100)
                            {
                                imgSystemLoad.ImageUrl = "~/Web/WebDashboard/Images/OnTimePercentage/101.jpg";
                                lblSystemLoadTitle.Text = "ON TIME PERCENTAGE: 100%";
                            }
                            else
                            {
                                imgSystemLoad.ImageUrl = "~/Web/WebDashboard/Images/OnTimePercentage/" + (onTimePercentage + 1).ToString() + ".jpg";
                                lblSystemLoadTitle.Text = "ON TIME PERCENTAGE: " + (onTimePercentage).ToString() + "%";
                            }
                        }
                        catch
                        {
                            imgSystemLoad.ImageUrl = "~/Web/WebDashboard/Images/OnTimePercentage/1.jpg";
                            lblSystemLoadTitle.Text = "ON TIME PERCENTAGE: 0%";
                        }
                        break;
                    case Modules.DataBaseType.Kiosk:
                        DataTable deviceList = _dashboardData.DeviceStatus;

                        lblCaption1.Text = "DAILY VOLUME";
                        lblCaption1.Visible = true;

                        lblCaption2.Text = "UPSELL";
                        lblCaption2.Visible = true;

                        lblCaption3.Text = "TRANSACTIONS";
                        lblCaption3.Visible = true;

                        lblCaption4.Text = "AVG. TRANSACTION SIZE";
                        lblCaption4.Visible = true;

                        lblValue1.Text = (dr == null) ? "$0.00" : Common.Utilities.StringUtility.FormatMoney(dr["dailyvolume"].ToString());
                        lblValue1.Visible = true;

                        lblValue2.Text = Common.Utilities.StringUtility.FormatMoney(_dashboardData.UpsellAmount.ToString());
                        lblValue2.Visible = true;

                        lblValue3.Text = (dr == null) ? "$0.00" : dr["transactions"].ToString();
                        lblValue3.Visible = true;

                        lblValue4.Text = (dr == null) ? "$0.00" : Common.Utilities.StringUtility.FormatMoney(dr["averagechecksize"].ToString());
                        lblValue4.Visible = true;

                        if (_dashboardData.AreAllLocationsOO)
                        {
                            lblCaption5.Text = "";
                            lblCaption5.Visible = false;

                            lblValue5.Text = "";
                            lblValue5.Visible = false;
                        }
                        else
                        {
                            lblCaption5.Text = "AVG. TRANSACTION TIME";
                            lblCaption5.Visible = true;

                            lblValue5.Text = (dr == null) ? "0" : dr["averagetransactiontime"].ToString() + " SEC";
                            lblValue5.Visible = true;
                        }

                        // See if there are any device temperatures to report - up to 3 will be supported. MWP 1/15/15
                        // First see if one location or a group or All Locations is chosen - doesn't make sense to show device temps in this case. 1/27/15 
                        bool showDeviceTemps = IsLocation();
                        if (showDeviceTemps)
                        {
                            _deviceTemps = _dashboardData.DeviceStatus.Select("temperature > ''", "device ASC");
                            if (_deviceTemps.Length == 0)
                            {
                                showDeviceTemps = false;
                            }
                        }
                        if (showDeviceTemps)
                        {
                            // Get low & high temperature range settings from location's system XML
                            Common.API.Configuration configAPI = new Common.API.Configuration(ConfigurationFileType.SystemXml, CurrentLocation);
                            XmlDocument locationSystemXml = configAPI.Get();
                            if (locationSystemXml != null)
                            {
                                XmlElement temperatureXml = (XmlElement)locationSystemXml.SelectSingleNode("//TEMPERATUREMONITOR");
                                if (temperatureXml != null)
                                {
                                    if (Double.TryParse(temperatureXml.GetAttribute("low"), out _lowTemp) && Double.TryParse(temperatureXml.GetAttribute("high"), out _highTemp))
                                    {
                                        _temperatureRangeValid = true;
                                    }
                                }
                            }

                            // Temperature for device 1
                            PopulateDeviceTemperature(0, lblCaption6, lblValue6, MetricCell12);

                            // Temperature for device 2 if present
                            if (_deviceTemps.Length > 1)
                            {
                                PopulateDeviceTemperature(1, lblCaption7, lblValue7, TableCell4);

                                // Temperature for device 3 if present
                                if (_deviceTemps.Length > 2)
                                {
                                    PopulateDeviceTemperature(2, lblCaption8, lblValue8, TableCell6);
                                }
                                else
                                {  // there are exactly 2 device temps to display
                                    lblCaption8.Visible = false;
                                    lblValue8.Visible = false;
                                    lblCaption8.BackColor = Color.Empty;
                                    lblValue8.BackColor = Color.Empty;
                                }
                            }
                            else
                            {  // Only 1 device temp to display
                                lblCaption7.Visible = false;
                                lblValue7.Visible = false;
                                lblCaption8.Visible = false;
                                lblValue8.Visible = false;
                                lblCaption7.BackColor = Color.Empty;
                                lblValue7.BackColor = Color.Empty;
                                lblCaption8.BackColor = Color.Empty;
                                lblValue8.BackColor = Color.Empty;
                            }
                        }
                        else  // no device temperatures to display, or multiple locations chosen
                        {
                            lblCaption6.Visible = false;
                            lblValue6.Visible = false;
                            lblCaption7.Visible = false;
                            lblValue7.Visible = false;
                            lblCaption8.Visible = false;
                            lblValue8.Visible = false;
                            lblCaption6.BackColor = Color.Empty;
                            lblValue6.BackColor = Color.Empty;
                            lblCaption7.BackColor = Color.Empty;
                            lblValue7.BackColor = Color.Empty;
                            lblCaption8.BackColor = Color.Empty;
                            lblValue8.BackColor = Color.Empty;
                        }

                        try
                        {
                            decimal systemLoad = 0.0m;
                            if (_dashboardData.SystemLoad != null && _dashboardData.SystemLoad.Rows.Count > 0)
                            {
                                systemLoad = Convert.ToDecimal(_dashboardData.SystemLoad.Rows[0][0]);
                            }

                            if (systemLoad > 100)
                            {
                                imgSystemLoad.ImageUrl = "~/Web/WebDashboard/Images/SystemLoad/101.jpg";
                                lblSystemLoadTitle.Text = "SYSTEM LOAD 100%";
                            }
                            else
                            {
                                imgSystemLoad.ImageUrl = "~/Web/WebDashboard/Images/SystemLoad/" + Convert.ToInt32(systemLoad + 1).ToString() + ".jpg";
                                lblSystemLoadTitle.Text = "SYSTEM LOAD " + Convert.ToInt32(systemLoad).ToString() + "%";
                            }
                        }
                        catch
                        {
                            imgSystemLoad.ImageUrl = "~/Web/WebDashboard/Images/SystemLoad/1.jpg";
                            lblSystemLoadTitle.Text = "SYSTEM LOAD 0%";
                        }
                        break;
                    case Modules.DataBaseType.Hotel:
                        lblCaption1.Text = "CHECK INS";
                        lblCaption1.Visible = true;

                        lblCaption2.Text = "CHECK OUTS";
                        lblCaption2.Visible = true;

                        lblCaption3.Text = "CHECK IN FAILURES";
                        lblCaption3.Visible = true;

                        lblCaption4.Text = "CHECK OUT FAILURES";
                        lblCaption4.Visible = true;

                        lblCaption5.Text = "";
                        lblCaption5.Visible = false;

                        lblCaption6.Text = "";
                        lblCaption6.Visible = false;

                        lblCaption7.Text = "";
                        lblCaption7.Visible = false;

                        lblCaption8.Text = "";
                        lblCaption8.Visible = false;


                        lblValue1.Text = (dr == null) ? "0" : dr["checkincount"].ToString();
                        lblValue1.Visible = true;

                        lblValue2.Text = (dr == null) ? "0" : dr["checkoutcount"].ToString();
                        lblValue2.Visible = true;

                        lblValue3.Text = (dr == null) ? "0" : dr["checkinerrorcount"].ToString();
                        lblValue3.Visible = true;

                        lblValue4.Text = (dr == null) ? "0" : dr["checkouterrorcount"].ToString();
                        lblValue4.Visible = true;

                        lblValue5.Text = "";
                        lblValue5.Visible = false;

                        lblValue6.Text = "";
                        lblValue6.Visible = false;

                        lblCaption7.Text = "";
                        lblCaption7.Visible = false;

                        lblValue7.Text = "";
                        lblValue7.Visible = false;

                        lblCaption8.Text = "";
                        lblCaption8.Visible = false;

                        lblValue8.Text = "";
                        lblValue8.Visible = false;

                        break;
                }




                if (dbType == Modules.DataBaseType.Kiosk || dbType == Modules.DataBaseType.Deli)
                {
                    try
                    {
                        decimal upsellPerformance = _dashboardData.UpsellPerformance;

                        if (upsellPerformance > 30)
                        {
                            imgUpsellPerformance.ImageUrl = "~/Web/WebDashboard/Images/UpsellPerformance/31.jpg";
                            lblUpsellPerformanceTitle.Text = "UPSELL PERFORMANCE " + Convert.ToInt32(upsellPerformance).ToString() + "%";
                        }
                        else
                        {
                            imgUpsellPerformance.ImageUrl = "~/Web/WebDashboard/Images/UpsellPerformance/" + Convert.ToInt32(upsellPerformance + 1).ToString() + ".jpg";
                            lblUpsellPerformanceTitle.Text = "UPSELL PERFORMANCE " + Convert.ToInt32(upsellPerformance).ToString() + "%";
                        }
                    }
                    catch
                    {
                        imgUpsellPerformance.ImageUrl = "~/Web/WebDashboard/Images/UpsellPerformance/1.jpg";
                        lblUpsellPerformanceTitle.Text = "UPSELL PERFORMANCE 0%";
                    }
                }


                if (_dashboardData.LastActivityDate != null && _dashboardData.LastActivityDate.Rows.Count > 0)
                {
                    DateTime activityDate;
                    if (DateTime.TryParse(_dashboardData.LastActivityDate.Rows[0][0].ToString(), out activityDate))
                    {
                        lblLastActivityDate.Text = "Last Activity Date: " + activityDate.ToLongDateString() + " " + activityDate.ToShortTimeString();
                    }
                    else
                    {
                        lblLastActivityDate.Text = "No Activity";
                    }
                }
                else
                {
                    lblLastActivityDate.Text = "No Activity";
                }

                if (dbType == Modules.DataBaseType.Kiosk && HasAlcohol() == true)
                {
                    lnkAlcoholFlag.Attributes["enabled"] = GetAlcoholFlag().ToString();
                    trAlcolhol.Visible = true;
                    lnkAlcoholFlag.Visible = true;
                    lblAlcoholFlag.Visible = true;
                    lnkAlcoholFlag.Enabled = (!IsReadOnly);
                }
                else
                {
                    lnkAlcoholFlag.Attributes["enabled"] = "false";
                    trAlcolhol.Visible = false;
                    lnkAlcoholFlag.Visible = false;
                    lblAlcoholFlag.Visible = false;
                }


                if (dbType == Modules.DataBaseType.Kiosk)
                {
                    SetAlcoholFlag();
                }

                SetLocationStatus();

                return _dashboardData.DataExists;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return false;
            }

        }

        // Show one device's temperature status using the passed in display objects. MWP 2015-01-19
        protected void PopulateDeviceTemperature(byte deviceIndex, Label captionLabel, Label valueLabel, TableCell valueCell)
        {
            captionLabel.Text = "TEMPERATURE: " + _deviceTemps[deviceIndex]["device"].ToString();
            captionLabel.ToolTip = "Temperature reading " + _deviceTemps[deviceIndex]["temperaturetime"].ToString();
            captionLabel.Visible = true;

            string deviceTemp = _deviceTemps[deviceIndex]["temperature"].ToString();
            valueLabel.Text = deviceTemp + (char)176; // degrees symbol
            valueLabel.ToolTip = captionLabel.ToolTip;
            valueLabel.Visible = true;
            valueLabel.Width = System.Web.UI.WebControls.Unit.Empty;  // keeps the whole table cell from being affected by background color change
            valueLabel.Style.Add("padding", "0 5px");

            // If temperature is out of the configured range, set the display colors accordingly - if the range values aren't valid, just set colors as default
            if (_temperatureRangeValid)
            {
                valueLabel.ForeColor = Color.White;
                double deviceTempDouble = 0;

                if (Double.TryParse(deviceTemp, out deviceTempDouble))
                {
                    if (deviceTempDouble < _lowTemp)
                    {
                        valueLabel.BackColor = Color.Blue;
                    }
                    else if (deviceTempDouble > _highTemp)
                    {
                        valueLabel.BackColor = Color.Red;
                    }
                    else
                    {
                        valueLabel.BackColor = Color.DarkGreen;
                    }
                }
            }
            else
            {
                valueLabel.BackColor = Color.Empty;
            }
        }

        protected void ddlLocationGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                HandlePanels();
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

        }

        protected void ddlAutoFresh_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                Session["autoRefresh"] = ddlAutoRefresh.SelectedValue;

                HandlePanels();

                if (tmrAutoRefresh != null)
                {
                    if (ddlAutoRefresh.SelectedValue == "On")
                    {
                        tmrAutoRefresh.Enabled = true;
                    }
                    else
                    {
                        tmrAutoRefresh.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            HandlePanels();
        }

        protected void tmrAutoRefresh_Tick(object sender, EventArgs e)
        {
            try
            {
                PopulateDashboard();
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Dashboard_Access; }

        }

        private Boolean IsLocation()
        {
            //is a location if the first options is selected
            return (ddlLocationGroups.SelectedIndex == 0);
        }

        private Boolean GetAlcoholFlag()
        {
            XmlDocument xDoc = new XmlDocument();
            XmlDocument xDocMenus = new XmlDocument();
            XmlDocument xDocEOSMenus = new XmlDocument();

            if (IsLocation() == true)
            {
                // Need to add code to make it work with both menuboards and menus
                string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, GetSelectedLocationId());
                return Common.API.MenuManagement.GetAlcoholFlag(CurrentCompany, new Guid(GetSelectedLocationId()), locationMenuId);
            }
            else
            {
                Boolean alcoholFlag = false;

                foreach (GridViewRow oRow in dgDevices.Rows)
                {
                    if (oRow.RowType == DataControlRowType.DataRow)
                    {
                        string statusType = dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString().ToLower();
                        //return true if any location has alcohol
                        if (statusType == "location")
                        {
                            string locationId = dgDevices.DataKeys[oRow.RowIndex].Values[3].ToString();
                            string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, locationId);
                            alcoholFlag = Common.API.MenuManagement.GetAlcoholFlag(CurrentCompany, new Guid(locationId), locationMenuId);
                            if (alcoholFlag)
                            {
                                return alcoholFlag;
                            }
                        }
                    }
                }

                return alcoholFlag;
            }

        }

        private void ChangeAlcoholFlag()
        {
            if (IsReadOnly) return;

            if (lnkAlcoholFlag.Attributes["enabled"].ToLower() == "true")
            {
                lnkAlcoholFlag.Attributes["enabled"] = "false";
            }
            else
            {
                lnkAlcoholFlag.Attributes["enabled"] = "true";
            }

            XmlDocument xDoc = new XmlDocument();

            if (IsLocation() == true)
            {
                Locations oLocation = new Locations(GetSelectedLocationId());
                Company oCompany = new Company(oLocation.CompanyId);

                xDoc.LoadXml("<REQUESTALCOHOLCHANGE locationid='" + oLocation.LocationIdentifier + "' status='" + lnkAlcoholFlag.Attributes["enabled"].ToLower() + "' />");
                SendCommand(xDoc, oCompany.CompanyIdentifier, oLocation.LocationIdentifier);
                string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, oLocation.LocationId);
                Common.API.MenuManagement.SetAlcoholFlag(CurrentCompany, new Guid(oLocation.LocationId), (lnkAlcoholFlag.Attributes["enabled"].ToLower() == "true"), locationMenuId);
            }
            else
            {

                foreach (GridViewRow oRow in dgDevices.Rows)
                {
                    if (oRow.RowType == DataControlRowType.DataRow)
                    {
                        string locationId = dgDevices.DataKeys[oRow.RowIndex].Values[3].ToString();
                        string statusType = dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString().ToLower();

                        if (statusType == "location")
                        {
                            Locations oLocation = new Locations(locationId);
                            Company oCompany = new Company(oLocation.CompanyId);

                            xDoc.LoadXml("<REQUESTALCOHOLCHANGE locationid='" + oLocation.LocationIdentifier + "' status='" + lnkAlcoholFlag.Attributes["enabled"].ToLower() + "' />");

                            SendCommand(xDoc, oCompany.CompanyIdentifier, oLocation.LocationIdentifier);
                            string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, oLocation.LocationId);
                            Common.API.MenuManagement.SetAlcoholFlag(CurrentCompany, new Guid(oLocation.LocationId), (lnkAlcoholFlag.Attributes["enabled"].ToLower() == "true"), locationMenuId);
                        }
                    }
                }
            }

            SetAlcoholFlag();

        }

        private void SetAlcoholFlag()
        {
            if (lnkAlcoholFlag.Attributes["enabled"].ToLower() == "true")
            {
                lnkAlcoholFlag.ImageUrl = "~/Images/enable.png";
            }
            else
            {
                lnkAlcoholFlag.ImageUrl = "~/Images/Disable.png";
            }
        }

        private Boolean HasAlcohol()
        {
            bool hasAlcohol = false;
            try
            {

                string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, base.CurrentLocation.LocationId);
                if (IsLocation() == true)
                {
                    return OrderProcess.OrderProcess.DoesAlcoholExist(CurrentCompany, GetSelectedLocationId(), locationMenuId);
                }
                else
                {
                    //difficult to calculate accurately, but it's roughly 6 times faster with Parallel
                    System.Threading.Tasks.Parallel.ForEach(dgDevices.Rows.Cast<GridViewRow>(), (oRow, loopstate) =>
                                                 {

                                                     if (oRow.RowType == DataControlRowType.DataRow)
                                                     {
                                                         string locationId = dgDevices.DataKeys[oRow.RowIndex].Values[3].ToString();
                                                         string statusType = dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString().ToLower();

                                                         if (statusType == "location")
                                                         {
                                                             try
                                                             {
                                                                 if (OrderProcess.OrderProcess.DoesAlcoholExist(CurrentCompany, locationId, locationMenuId))
                                                                 {
                                                                     hasAlcohol = true;
                                                                     loopstate.Break();
                                                                 }
                                                             }
                                                             catch (Exception ex)
                                                             {
                                                                 Logger.Publish(NEXTEP.Log.LogLevel.Debug, "LocationID: " + locationId);
                                                                 Logger.Publish(ex);
                                                             }
                                                         }

                                                     }
                                                 });

                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }


            //if alcohol was found true would have been returned. return false.
            return hasAlcohol;
        }




        protected void lnkAlcoholFlag_Click(object sender, ImageClickEventArgs e)
        {
            ChangeAlcoholFlag();
        }

        protected void lnkEnableDisableAll_Click(object sender, ImageClickEventArgs e)
        {
            if (IsReadOnly) return;

            if (lnkEnableDisableAll.Attributes["enabled"].ToLower() == "true")
            {
                lnkEnableDisableAll.Attributes["enabled"] = "false";
            }
            else
            {
                lnkEnableDisableAll.Attributes["enabled"] = "true";
            }

            //foreach (GridViewRow oRow in dgDevices.Rows)


            System.Threading.Tasks.Parallel.ForEach(dgDevices.Rows.Cast<GridViewRow>(), (oRow, loopstate) =>
                                                    {

                                                        if (oRow.RowType == DataControlRowType.DataRow)
                                                        {

                                                            Locations location = Locations.GetLocation(dgDevices.DataKeys[oRow.RowIndex].Values[3].ToString());
                                                            Company company = location.Company;

                                                            string statusType = dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString().ToLower();
                                                            string device = dgDevices.DataKeys[oRow.RowIndex].Values[0].ToString();

                                                            if (statusType == "onlineordering")
                                                            {
                                                                location.IsOrderDeliveryEnabled = (lnkEnableDisableAll.Attributes["enabled"].ToLower() == "true");
                                                                if (lnkEnableDisableAll.Attributes["enabled"].ToLower() == "true")
                                                                {
                                                                    //simply update the location record

                                                                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Online)), new Guid(UserId));
                                                                }
                                                                else
                                                                {

                                                                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Offline)), new Guid(UserId));
                                                                }
                                                                location.Update();
                                                            }
                                                            else if (statusType == "mobileapp")
                                                            {
                                                                /*
                                                                if (Modules.GetDataBaseType(location.CompanyId) != Modules.DataBaseType.Deli)
                                                                {
                                                                    string serviceUrl = Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

                                                                    Management mgt = new Management();
                                                                    mgt.Url = serviceUrl;
                                                                    mgt.UpdateMobileLocation(location.CompanyIdentifier, location.LocationIdentifier, (lnkEnableDisableAll.Attributes["enabled"].ToLower() == "true"), true);
                                                                }
                                                                */
                                                            }
                                                            else if ((statusType == "kiosk") || (statusType == "menuboard") || (statusType == "ddmd") || (statusType == "status") || (statusType == "ods") || (statusType == "oms") || (statusType == "eos") || (statusType == "hos") || (statusType == "etd"))
                                                            {
                                                                string message = string.Empty;

                                                                if (lnkEnableDisableAll.Attributes["enabled"].ToLower() == "true")
                                                                {
                                                                    RequestStatusChange(location.LocationIdentifier, device, dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString(), true);
                                                                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Online)), new Guid(UserId));
                                                                }
                                                                else
                                                                {
                                                                    RequestStatusChange(location.LocationIdentifier, device, dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString(), false);
                                                                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Offline)), new Guid(UserId));
                                                                }
                                                            }

                                                            else if (statusType == "location")
                                                            {
                                                                if (lnkEnableDisableAll.Attributes["enabled"].ToLower() == "true")
                                                                {
                                                                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Online)), new Guid(UserId));

                                                                }
                                                                else
                                                                {
                                                                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Offline)), new Guid(UserId));

                                                                }

                                                            }
                                                            oRow.Attributes["enabled"] = lnkEnableDisableAll.Attributes["enabled"];
                                                            location = null;
                                                            company = null;
                                                        }
                                                    });

            PopulateDashboard();

            SetLocationStatus();

        }

        private void RequestStatusChange(string locationIdentifier, string device, string statusType, bool online)
        {
            XmlDocument xDoc = new XmlDocument();
            string message = "<REQUESTSTATUSCHANGE reqpcid='" + device + "' pcid='" + device + "' pcstatus='" + (online ? "Idle" : "Offline") + "' />";
            xDoc.LoadXml(message);
            SendCommand(xDoc, base.CurrentCompany.CompanyIdentifier, locationIdentifier);
            Dashboard.UpdateLocationStatusXML(base.CurrentCompany.CompanyIdentifier, locationIdentifier, device, statusType, (online ? "Idle" : "Offline"));
        }

        private void EnableDisableAllButton()
        {
            if (AllDevicesInState("false") == true)
            {
                lnkEnableDisableAll.Attributes["enabled"] = "false";
                lnkEnableDisableAll.ImageUrl = "~/Images/Disable.png";
            }
            else
            {
                lnkEnableDisableAll.Attributes["enabled"] = "true";
                lnkEnableDisableAll.ImageUrl = "~/Images/enable.png";
            }
        }

        private Boolean AllDevicesInState(string state)
        {
            Boolean allInState = true;

            System.Threading.Tasks.Parallel.ForEach(dgDevices.Rows.Cast<GridViewRow>(), (oRow, loopstate) =>
                                                      {
                                                          if ((oRow.RowType == DataControlRowType.DataRow) && (oRow.Visible == true))
                                                          {
                                                              if (oRow.Attributes["enabled"].ToLower() != state.ToLower())
                                                              {
                                                                  string statusType = dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString().ToLower();

                                                                  if ((statusType == "onlineordering") || (statusType == "kiosk") || (statusType == "location") || (statusType == "menuboard") || (statusType == "ddmd") || (statusType == "status") || (statusType == "ods") || (statusType == "oms") || (statusType == "eos") || (statusType == "hos") || (statusType == "etd"))
                                                                  {

                                                                      allInState = false;
                                                                      loopstate.Break();
                                                                  }
                                                              }
                                                          }
                                                      });

            return allInState;

        }


        private bool isSiteReachable(string url)
        {
            try
            {
                System.Net.HttpWebRequest request = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);
                request.AllowAutoRedirect = false;
                request.Method = "HEAD";
                System.Net.WebResponse response = null;
                try
                {
                    response = request.GetResponse();
                    return true;
                    // do something with response.Headers to find out information about the request
                }
                catch (System.Net.WebException)
                {
                    //set flag if there was a timeout or some other issues
                }
            }
            catch
            {

            }
            return false;
        }
        private void PopulateToggleImageOnRows()
        {

            // Create a list of locations and devices that need special attention.
            Guid companyId = new Guid(CurrentCompany.CompanyId);
            List<string> specialAttention = LocationDevice.SpecialAttention(companyId);

            System.Threading.Tasks.Parallel.ForEach(dgDevices.Rows.Cast<GridViewRow>(), (row, loopstate) =>
                                                                 {
                                                                     row.Attributes["specialAttentionLocation"] = "false";
                                                                     row.Attributes["specialAttentionDevice"] = "false";

                                                                     if (row.RowType == DataControlRowType.DataRow)
                                                                     {
                                                                         row.Height = 16;
                                                                         row.Width = 100;

                                                                         Label deviceNameLabel = (Label)row.FindControl("lblDeviceName");
                                                                         deviceNameLabel.Text = dgDevices.DataKeys[row.RowIndex].Values[0].ToString();

                                                                         string statusType = dgDevices.DataKeys[row.RowIndex].Values[2].ToString().ToLower();
                                                                         string deviceName = deviceNameLabel.Text.ToLower();
                                                                         string deviceStatus = dgDevices.DataKeys[row.RowIndex].Values[1].ToString().ToLower();
                                                                         string locationId = dgDevices.DataKeys[row.RowIndex].Values[3].ToString();
                                                                         string preferredStatus = string.Empty;
                                                                         // If preferred status is there then use that to set the status
                                                                         // otherwise use the status
                                                                         if (dgDevices.DataKeys[row.RowIndex].Values.Count >= 4)
                                                                         {
                                                                             preferredStatus = dgDevices.DataKeys[row.RowIndex].Values[4].ToString().ToLower();
                                                                         }

                                                                         ImageButton lb = (ImageButton)row.FindControl("lnkEnable");
                                                                         ImageButton rb = (ImageButton)row.FindControl("lnkRestart");
                                                                         ImageButton dd = (ImageButton)row.FindControl("lnkDeviceDialogue");
                                                                         ImageButton ld = (ImageButton)row.FindControl("lnkLocationDialogue");
                                                                        
                                                                         if (Dashboard.IsDeviceEnablable(statusType) && !IsReadOnly)
                                                                         {
                                                                             lb.Enabled = true;
                                                                             rb.Enabled = true;
                                                                             dd.Enabled = true;
                                                                            
                                                                             Locations loc = Locations.GetLocation(locationId);
                                                                             if (CurrentUser.IsNEXTEPUser)
                                                                             {
                                                                                 dd.OnClientClick = "ShowLocationDeviceDialogue(this, event, '" + loc.LocationIdentifier + "','" + deviceName + "','" + statusType + "'); return false;";
                                                                                 ld.OnClientClick = "ShowLocationDialogue(this, event, '" + loc.LocationIdentifier + "'); return false;";
                                                                             }
                                                                             else
                                                                             {
                                                                                 dd.Visible = false;
                                                                                 ld.Visible = false;
                                                                             }

                                                                             if (statusType == "onlineordering")
                                                                                 {
                                                                                     ld.Visible = false;
                                                                                     rb.Visible = false;
                                                                                     dd.Visible = false;
                                                                                     string urltoshow = Common.API.Themes.GetCompanyThemeSetting(this.CompanyId, this.CurrentLocation.Theme.ThemeName, Themes.CompanyThemeSettings.OnlineOrderingUrl);
                                                                                     if (!string.IsNullOrWhiteSpace(urltoshow) && urltoshow != "none")
                                                                                     {
                                                                                         //fix to over-ride the default behavior of bringing up the "notes" window


                                                                                         urltoshow += $"?storeid={this.CurrentLocation.LocationIdentifier}";
                                                                                         urltoshow = urltoshow.ToLower();
                                                                                         using (Label lblDeviceName = (Label)row.FindControl("lblDeviceName"))
                                                                                         {
                                                                                             lblDeviceName.Attributes.Add("target", "_blank");
                                                                                             lblDeviceName.Attributes.Add("onclick", $"window.open('{urltoshow}');");
                                                                                         }
                                                                                         using (Label lblStatus = (Label)row.FindControl("lblStatus"))
                                                                                         {
                                                                                             lblStatus.Attributes.Add("target", "_blank");
                                                                                             lblStatus.Attributes.Add("onclick", $"window.open('{urltoshow}');");
                                                                                         }
                                                                                         using (ImageButton lnkDeviceDialogue = (ImageButton)row.FindControl("lnkDeviceDialogue"))
                                                                                         {
                                                                                             lnkDeviceDialogue.OnClientClick = $"window.open('{urltoshow}')";
                                                                                             lnkDeviceDialogue.Attributes.Add("target", "_blank");
                                                                                         }
                                                                                     }
                                                                                 }

                                                                            



                                                                             if (statusType == "printer")
                                                                             {
                                                                                 rb.Visible = true;
                                                                                 rb.OnClientClick = "ShowPrintQueueResetPrompt('" + loc.LocationIdentifier + "','" + deviceName + "','" + statusType + "'); return false;";
                                                                             }
                                                                             else if (statusType == "location")
                                                                             {
                                                                                 rb.Visible = true;
                                                                                 rb.OnClientClick = "ShowForceSoftwareUpdatePrompt('" + loc.LocationIdentifier + "','" + statusType + "'); return false;";
                                                                             }
                                                                             else if (statusType == "__server")
                                                                             {
                                                                                 bool isActive = (dgDevices.DataKeys[row.RowIndex].Values[5].ToString().ToLower() == "true");
                                                                                 bool isPrimary = (dgDevices.DataKeys[row.RowIndex].Values[6].ToString().ToLower() == "true");
                                                                                 bool showButton = false;

                                                                                 // the active button is only displayed then the TM is not active and is available
                                                                                 // availability is determined by the status and isPimary
                                                                                 if (!isActive)
                                                                                 {
                                                                                     if ((isPrimary && (deviceStatus == "yellow")) ||
                                                                                         (!isPrimary && (deviceStatus == "green")) ||
                                                                                         (isPrimary && !isActive && (deviceStatus == "notenabled")) ||
                                                                                         (deviceStatus == "red"))
                                                                                     {
                                                                                         showButton = true;
                                                                                     }
                                                                                 }

                                                                                 if (showButton)
                                                                                 {
                                                                                     rb.Visible = true;
                                                                                     rb.OnClientClick = "ShowActivateTMPrompt('" + loc.LocationIdentifier + "','" + deviceName + "','" + statusType + "','" + deviceStatus + "'); return false;";
                                                                                 }

                                                                                 // append is primary and is active to the device status for the TM which is used to set the correct color and status text
                                                                                 deviceStatus = string.Format("{0}-{1}-{2}", deviceStatus, (isPrimary ? "ptm" : "stm"), (isActive ? "active" : "inactive"));

                                                                                 deviceNameLabel.Text = string.Format("{0} ({1})", deviceNameLabel.Text, (isPrimary ? "Primary TM" : "Secondary TM"));
                                                                             }
                                                                             else
                                                                             {
                                                                                 rb.OnClientClick = "ShowRestartPrompt(this, event, '" + loc.LocationIdentifier + "','" + deviceName + "','" + statusType + "'); return false;";
                                                                             }
                                                                         }
                                                                         else
                                                                         {
                                                                             lb.Enabled = false;
                                                                             rb.Enabled = false;
                                                                             rb.Visible = false;
                                                                             lb.ImageUrl = "~/images/unavailable-dashboard.png";
                                                                         }


                                                                         if (statusType == "location")
                                                                         {
                                                                             row.Cells[2].CssClass = "controlPanel_locationGroup";
                                                                         }
                                                                         else
                                                                         {
                                                                             row.Cells[1].CssClass = "controlPanel_location1";
                                                                             row.Cells[2].CssClass = "controlPanel_location2";
                                                                         }

                                                                         Label status = (Label)row.FindControl("lblStatus");
                                                                         ImageButton ib = (ImageButton)row.FindControl("lnkEnable");

                                                                         ib.CommandArgument = row.RowIndex.ToString();

                                                                         if (status != null)
                                                                         {
                                                                             status.Text = string.Empty;
                                                                         }

                                                                         if (statusType == "location")
                                                                         {
                                                                             if (row.Attributes["enabled"] == null)
                                                                             {
                                                                                 row.Attributes["enabled"] = "true";
                                                                             }
                                                                             //location rows are special
                                                                             Locations loc = Locations.GetLocation(locationId);
                                                                             if (loc != null)
                                                                             {
                                                                                 if (loc.City != null && loc.City.Length > 0)
                                                                                 {
                                                                                     status.Text = loc.Name + " (" + loc.City + ", " + loc.State + ")";
                                                                                 }
                                                                                 else
                                                                                 {
                                                                                     status.Text = loc.Name + " (" + loc.State + ")";
                                                                                 }
                                                                             }
                                                                             else
                                                                             {
                                                                                 status.Text = deviceName.ToUpper();
                                                                             }
                                                                             SetRowImage(row, "black");
                                                                             row.Cells[1].Visible = false;
                                                                             row.Cells[2].ColumnSpan = 2;
                                                                             row.Visible = true;

                                                                             // Let NEXTEP users know if this location needs special attention.
                                                                             if (CurrentUser.IsNEXTEPUser)
                                                                             {
                                                                                 if (specialAttention.Contains(loc.LocationIdentifier))
                                                                                 {
                                                                                     row.Attributes["specialAttentionLocation"] = "true";
                                                                                 }
                                                                             }
                                                                         }
                                                                         else
                                                                         {
                                                                             // Let NEXTEP users know if this device needs special attention.
                                                                             if (CurrentUser.IsNEXTEPUser)
                                                                             {
                                                                                 // Check if this row needs special attention.
                                                                                 Locations loc = Locations.GetLocation(locationId);
                                                                                 string locationIdentifier = loc.LocationIdentifier;
                                                                                 if (specialAttention.Contains(locationIdentifier + "." + deviceName.ToUpper()))
                                                                                 {
                                                                                     row.Attributes["specialAttentionDevice"] = "true";
                                                                                 }
                                                                             }

                                                                             //for all device rows get the status text from the dashboard
                                                                             Dashboard.DeviceStatusDisplay statusDisplay = _dashboardData.GetDeviceStatus(locationId, deviceName, statusType, deviceStatus, preferredStatus, "", "", "", "");

                                                                             if (row.Attributes["enabled"] == null)
                                                                             {
                                                                                 if (statusDisplay.IsEnabled)
                                                                                 {
                                                                                     row.Attributes["enabled"] = "true";
                                                                                 }
                                                                                 else
                                                                                 {
                                                                                     row.Attributes["enabled"] = "false";
                                                                                 }
                                                                             }
                                                                             if (statusType == "onlineordering")
                                                                             {
                                                                                 status.ToolTip = "";
                                                                                 DateTime activityDate;
                                                                                 if (DateTime.TryParse(_dashboardData.LastActivityDate.Rows[0][0].ToString(), out activityDate))
                                                                                 {
                                                                                     TimeSpan ts = DateTime.Now - activityDate;
                                                                                     if (ts.TotalMinutes > 30)
                                                                                     {
                                                                                         statusDisplay.StatusColor = "gray";
                                                                                         statusDisplay.StatusText = "Unknown";
                                                                                     }
                                                                                 }
                                                                                 else
                                                                                 {
                                                                                     statusDisplay.StatusColor = "gray";
                                                                                     statusDisplay.StatusText = "Unknown";
                                                                                 }

                                                                                 if (row.Attributes["enabled"].ToLower() == "true")
                                                                                 {
                                                                                     
                                                                                         string urltoshow = Common.API.Themes.GetCompanyThemeSetting(this.CompanyId, this.CurrentLocation.Theme.ThemeName, Themes.CompanyThemeSettings.OnlineOrderingUrl);
                                                                                         if (!string.IsNullOrEmpty(urltoshow) && urltoshow.ToLower() != "none")
                                                                                         {
                                                                                             urltoshow = urltoshow.ToLower();
                                                                                             if (isSiteReachable(urltoshow))
                                                                                             {
                                                                                                 statusDisplay.StatusColor = "green";
                                                                                                 urltoshow += $"?storeid={this.CurrentLocation.LocationIdentifier}";
                                                                                                 status.ToolTip = urltoshow;
                                                                                                 statusDisplay.StatusText = "Online";
                                                                                             }
                                                                                             else
                                                                                             {
                                                                                                 statusDisplay.StatusColor = "red";
                                                                                                 statusDisplay.StatusText = "Unreachable";
                                                                                             }
                                                                                         }
                                                                                         else
                                                                                         {
                                                                                             //statusDisplay.StatusColor = "gray";
                                                                                             statusDisplay.StatusText = "Unknown";
                                                                                         }
                                                                                     

                                                                                 }
                                                                                 else
                                                                                 {
                                                                                     statusDisplay.StatusText = "Unknown";
                                                                                 }
                                                                             }
                                                                             if (statusDisplay.StatusText == null || statusDisplay.StatusText.Length == 0)
                                                                             {
                                                                                 Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Unknown status " + statusType + " - " + deviceStatus);
                                                                                 status.Text = deviceStatus;
                                                                                 SetRowImage(row, "red");
                                                                             }
                                                                             else
                                                                             {
                                                                                 status.Text = statusDisplay.StatusText;
                                                                                 SetRowImage(row, statusDisplay.StatusColor);
                                                                             }

                                                                             //don't show child rows (will be printers, etc)
                                                                             if (statusDisplay.IsChild)
                                                                             {
                                                                                 row.Visible = false;
                                                                             }
                                                                             else
                                                                             {
                                                                                 row.Visible = true;
                                                                             }
                                                                         }
                                                                     }
                                                                 });
        }
        


        private void EnableDisableDevice(string rowIndex)
        {
            if (IsReadOnly) return;

            int index = 0;
            int.TryParse(rowIndex, out index);

            GridViewRow selectedRow = dgDevices.Rows[index];

            string statusType = dgDevices.DataKeys[selectedRow.RowIndex].Values[2].ToString().ToLower();
            string device = dgDevices.DataKeys[selectedRow.RowIndex].Values[0].ToString();
            string locationID = dgDevices.DataKeys[selectedRow.RowIndex].Values[3].ToString();

            Company comp = Company.GetCompany(base.CompanyId);
            Locations loc = Locations.GetLocation(locationID);

            if (statusType == "onlineordering")
            {
                //simply update the location record
                if (selectedRow.Attributes["enabled"].ToLower() == "true")
                {
                    selectedRow.Attributes["enabled"] = "false";
                    loc.IsOrderDeliveryEnabled = false;
                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Offline)), new Guid(UserId));
                }
                else
                {
                    selectedRow.Attributes["enabled"] = "true";
                    loc.IsOrderDeliveryEnabled = true;
                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Online)), new Guid(UserId));
                }
                loc.Update();

            }
            else if (statusType == "mobileapp")
            {
                /*
                if (Modules.GetDataBaseType(loc.CompanyId) != Modules.DataBaseType.Deli)
                {
                    string serviceUrl = Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

                    Management mgt = new Management();
                    mgt.Url = serviceUrl;
                    if (selectedRow.Attributes["enabled"].ToLower() == "true")
                    {
                        selectedRow.Attributes["enabled"] = "false";
                        mgt.UpdateMobileLocation(loc.CompanyIdentifier, loc.LocationIdentifier, false, true);
                    }
                    else
                    {
                        selectedRow.Attributes["enabled"] = "true";
                        mgt.UpdateMobileLocation(loc.CompanyIdentifier, loc.LocationIdentifier, true, true);
                    }
                }
                */
            }
            else if ((statusType == "kiosk") || (statusType == "menuboard") || (statusType == "ddmd") || (statusType == "status") || (statusType == "ods") || (statusType == "oms") || (statusType == "eos") || (statusType == "hos") || (statusType == "etd") || (statusType == "retherm"))
            {
                if (selectedRow.Attributes["enabled"].ToLower() == "true")
                {
                    selectedRow.Attributes["enabled"] = "false";
                    RequestStatusChange(loc.LocationIdentifier, dgDevices.DataKeys[selectedRow.RowIndex].Values[0].ToString(), dgDevices.DataKeys[selectedRow.RowIndex].Values[2].ToString(), false);
                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Offline)), new Guid(UserId));
                }
                else
                {
                    selectedRow.Attributes["enabled"] = "true";
                    RequestStatusChange(loc.LocationIdentifier, dgDevices.DataKeys[selectedRow.RowIndex].Values[0].ToString(), dgDevices.DataKeys[selectedRow.RowIndex].Values[2].ToString(), true);
                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Online)), new Guid(UserId));
                }
            }
            else if (statusType == "location")
            {
                if (selectedRow.Attributes["enabled"].ToLower() == "true")
                {
                    selectedRow.Attributes["enabled"] = "false";
                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Offline)), new Guid(UserId));
                }
                else
                {
                    selectedRow.Attributes["enabled"] = "true";
                    RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Online)), new Guid(UserId));

                }

                string selectedLocationId = dgDevices.DataKeys[int.Parse(rowIndex)].Values[3].ToString();

                foreach (GridViewRow oRow in dgDevices.Rows)
                {
                    if (oRow.RowType == DataControlRowType.DataRow)
                    {
                        string rowType = dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString().ToLower();
                        string rowLocationId = dgDevices.DataKeys[oRow.RowIndex].Values[3].ToString();

                        //only take actoin on rows that matches the selected location row
                        if (selectedLocationId != rowLocationId)
                        {
                            continue;
                        }

                        statusType = dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString().ToLower();
                        device = dgDevices.DataKeys[oRow.RowIndex].Values[0].ToString();

                        if (statusType == "onlineordering")
                        {
                            //simply update the location record
                            if (selectedRow.Attributes["enabled"].ToLower() == "true")
                            {
                                loc.IsOrderDeliveryEnabled = true;
                                RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Online)), new Guid(UserId));

                            }
                            else
                            {
                                loc.IsOrderDeliveryEnabled = false;
                                RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Offline)), new Guid(UserId));

                            }
                            oRow.Attributes["enabled"] = selectedRow.Attributes["enabled"].ToString();
                            loc.Update();

                        }
                        else if (statusType == "mobileapp")
                        {
                            if (Modules.GetDataBaseType(loc.CompanyId) != Modules.DataBaseType.Deli)
                            {
                                string serviceUrl = Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;
                                /*
                                Management mgt = new Management();
                                mgt.Url = serviceUrl;
                                if (selectedRow.Attributes["enabled"].ToLower() == "true")
                                {
                                    mgt.UpdateMobileLocation(loc.CompanyIdentifier, loc.LocationIdentifier, true, true);
                                }
                                else
                                {
                                    mgt.UpdateMobileLocation(loc.CompanyIdentifier, loc.LocationIdentifier, false, true);
                                }
                                oRow.Attributes["enabled"] = selectedRow.Attributes["enabled"].ToString();
                                */
                            }
                        }
                        else if (((statusType == "kiosk") || (statusType == "menuboard") || (statusType == "ddmd") || (statusType == "status") || (statusType == "ods") || (statusType == "oms") || (statusType == "eos") || (statusType == "hos") || (statusType == "etd") || (statusType == "retherm")) && (rowLocationId == locationID))
                        {
                            if (selectedRow.Attributes["enabled"].ToLower() == "false")
                            {
                                RequestStatusChange(loc.LocationIdentifier, dgDevices.DataKeys[oRow.RowIndex].Values[0].ToString(), dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString(), false);
                                RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Offline)), new Guid(UserId));
                            }
                            else
                            {
                                RequestStatusChange(loc.LocationIdentifier, dgDevices.DataKeys[oRow.RowIndex].Values[0].ToString(), dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString(), true);
                                RestartLogging.LogRestart(new Guid(CurrentLocation.LocationId), device, (int)((RestartActions.Online)), new Guid(UserId));
                            }

                            oRow.Attributes["enabled"] = selectedRow.Attributes["enabled"].ToString();
                        }
                    }
                }
            }
        }

        private void PopulateToggleImage()
        {
            System.Threading.Tasks.Parallel.ForEach(dgDevices.Rows.Cast<GridViewRow>(), (oRow, loopstate) =>
                                                      {
                                                          if (oRow.RowType == DataControlRowType.DataRow)
                                                          {
                                                              //set enabled button
                                                              ImageButton oImageButton = (ImageButton)oRow.Cells[0].FindControl("lnkEnable");
                                                              ImageButton oImageButtonRestart = (ImageButton)oRow.Cells[0].FindControl("lnkRestart");

                                                              if (oRow.Attributes["enabled"] != null && oRow.Attributes["enabled"].ToLower() == "true")
                                                              {
                                                                  oImageButton.ImageUrl = "~/Images/enable.png";
                                                              }
                                                              else
                                                              {
                                                                  oImageButton.ImageUrl = "~/Images/Disable.png";
                                                              }

                                                              string statusType = dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString().ToLower();

                                                              if (!((statusType == "onlineordering") || (statusType == "kiosk") || (statusType == "location") || (statusType == "menuboard") || (statusType == "ddmd") || (statusType == "status") || (statusType == "ods") || (statusType == "oms") || (statusType == "eos") || (statusType == "hos") || (statusType == "etd") || (statusType == "retherm")))
                                                              {
                                                                  oImageButton.Enabled = false;
                                                                  oImageButton.ImageUrl = "~/Images/unavailable-dashboard.png";
                                                              }


                                                              if (!((statusType == "kiosk") || (statusType == "menuboard") || (statusType == "ddmd") || (statusType == "status") || (statusType == "ods") || (statusType == "oms") || (statusType == "eos") || (statusType == "etd") || (statusType == "retherm")))
                                                              {
                                                                  oImageButtonRestart.Enabled = false;
                                                                  oImageButtonRestart.Visible = false;
                                                              }

                                                          }
                                                      });
        }



        private void SendCommand(XmlDocument xDoc, string companyId, string locationId)
        {
            NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(companyId, locationId, xDoc.DocumentElement);
        }

        protected void dgDevices_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "Enable":
                    EnableDisableDevice(e.CommandArgument.ToString());
                    break;
            }

            PopulateDashboard();

            SetLocationStatus();
        }

        private void SetRowImage(GridViewRow row, string color)
        {
            Label lblStatus = (Label)row.FindControl("lblStatus");

            switch (color.ToLower())
            {
                case "green":
                    lblStatus.CssClass = "controlPanel_status controlPanel_status_green";
                    break;
                case "yellow":
                    lblStatus.CssClass = "controlPanel_status controlPanel_status_yellow";
                    break;
                case "red":
                    lblStatus.CssClass = "controlPanel_status controlPanel_status_red";
                    break;
                case "orange":
                    lblStatus.CssClass = "controlPanel_status controlPanel_status_orange";
                    break;
                case "blue":
                    lblStatus.CssClass = "controlPanel_status controlPanel_status_blue";
                    break;
                case "gray":
                    lblStatus.CssClass = "controlPanel_status controlPanel_status_gray";
                    break;
                case "black":
                    lblStatus.CssClass = "controlPanel_status controlPanel_status_black";
                    break;
            }
        }

        private bool AllRevenueCentersOn(string locationID)
        {
            Boolean AllOn = true;
            System.Threading.Tasks.Parallel.ForEach(dgDevices.Rows.Cast<GridViewRow>(), (oRow, loopstate) =>
            {

                if (oRow.RowType == DataControlRowType.DataRow)
                {
                    string rowLocationId = dgDevices.DataKeys[oRow.RowIndex].Values[3].ToString();
                    string statusType = dgDevices.DataKeys[oRow.RowIndex].Values[2].ToString().ToLower();

                    if (((statusType == "onlineordering") || (statusType == "kiosk") || (statusType == "menuboard") || (statusType == "ddmd") || (statusType == "status") || (statusType == "ods") || (statusType == "oms") || (statusType == "eos") || (statusType == "hos") || (statusType == "etd") || (statusType == "retherm")) && (rowLocationId == locationID))
                    {
                        if (oRow.Attributes["enabled"] == null || oRow.Attributes["enabled"].ToLower() == "false")
                        {
                            AllOn = false;
                            loopstate.Break();
                        }
                    }
                }
            });
            return AllOn;
        }
        private void SetLocationStatus()
        {

            string locationID = string.Empty;
            System.Threading.Tasks.Parallel.ForEach(dgDevices.Rows.Cast<GridViewRow>(), (locationRow, loopstate) =>
            {
                if (locationRow.RowType == DataControlRowType.DataRow)
                {
                    locationID = dgDevices.DataKeys[locationRow.RowIndex].Values[3].ToString();
                }

                if (dgDevices.DataKeys[locationRow.RowIndex].Values[2].ToString().ToLower() == "location")
                {
                    bool AllOn = AllRevenueCentersOn(locationID);

                    ImageButton oImageButton = (ImageButton)locationRow.Cells[0].FindControl("lnkEnable");

                    if (AllOn == true)
                    {
                        locationRow.Attributes["enabled"] = "true";
                        oImageButton.ImageUrl = "~/Images/enable.png";
                    }
                    else
                    {
                        locationRow.Attributes["enabled"] = "false";
                        oImageButton.ImageUrl = "~/Images/Disable.png";

                    }

                }
            });
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            trMaster.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
            lnkEnableDisableAll.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);

            if (CurrentUser.IsNEXTEPUser)
            {
                getLogsLink.Visible = true;
            }
            else
            {
                getLogsLink.Visible = false;
            }

        }
    }
}

