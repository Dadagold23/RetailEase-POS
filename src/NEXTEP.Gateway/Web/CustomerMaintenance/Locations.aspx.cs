using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;
using NEXTEP.Gateway.Common.Licensing.SoftwareLicensing;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Telerik.Web.UI;

namespace NEXTEP.Gateway.Web.CustomerMaintenance
{
    public enum StartTime : int
    {
        TimeOfOrder = 0,
        TimeOfFulfillment = 1,
        TimeOfDay = 2
    }

    public class TimeData
    {
        public string shownTime { get; set; }
        public string valueTime { get; set; }
    }


    public partial class Locations : BaseCompanyMaintPage
    {
        
        protected string LocationMasterName = "";   // For binding to LabelLocationMasterCurrent
        
        public string SelectedLocationId
        {
            get
            {
                if (ViewState["locationId"] != null && ViewState["locationId"].ToString().Length > 0)
                {
                    return ViewState["locationId"].ToString();
                }
                return null;
            }
            set
            {
                ViewState["locationId"] = value;
            }
        }

        public bool FutureArchiveEmailOverride
        {
            get
            {
                return bool.Parse(Modules.GetSettingByCompanyId(SelectedCompanyId.ToString(), "FutureArchiveEmailOverride", "false"));
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            dsThemes.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            LocationsDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            StateProvinceDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            CountryDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            LocationGroupsDataSource.ConnectionString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            
            lblError.Text = string.Empty;

            if (!Page.IsPostBack)
            {
                BindLocations();
                HandlePanel(pnlList);
                //dgLocations.Sort("Name", SortDirection.Ascending);
                txtLocGuestInformation.Attributes.Add("maxlength", "200");
                ddlLocSupport.SelectedIndex = 0;
            }

            // Link the Key Press and Key up events to the java script
            txtLocPhoneAreaCode.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocPhoneAreaCode.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

            txtLocPhonePrefix.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocPhonePrefix.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

            txtLocPhoneNumber.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocPhoneNumber.Attributes.Add("onKeyUp", "return autoTab(this, 4, event)");

            txtLocFaxAreaCode.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocFaxAreaCode.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

            txtLocFaxPrefix.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocFaxPrefix.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

            txtLocFaxNumber.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocFaxNumber.Attributes.Add("onKeyUp", "return autoTab(this, 4, event)");

            txtLocFax2AreaCode.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocFax2AreaCode.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

            txtLocFax2Prefix.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocFax2Prefix.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

            txtLocFax2Number.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocFax2Number.Attributes.Add("onKeyUp", "return autoTab(this, 4, event)");

            txtLocationSMSAreaCode.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocationSMSAreaCode.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

            txtLocationSMSPrefix.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocationSMSPrefix.Attributes.Add("onKeyUp", "return autoTab(this, 3, event)");

            txtLocationSMSNumber.Attributes.Add("onKeyPress", "NumericOnly()");
            txtLocationSMSNumber.Attributes.Add("onKeyUp", "return autoTab(this, 4, event)");
        }

        protected override void OnPreRender(EventArgs e)
        {
            try
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "MapKey", "var _mapKey = '" + NEXTEP.Gateway.Properties.Settings.Default.Maps_API_Key + "';", true);

                base.OnPreRender(e);

                if (pnlEdit.Visible)
                {
                    HandleSupportView();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

        }

        #region locationgrid

        private void BindLocations()
        {
            LocationsDataSource.FilterExpression = GetSearchFilter();
            LocationsDataSource.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                BindLocations();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnAddLocation_Click(object sender, EventArgs e)
        {
            try
            {
                SelectedLocationId = null;

                LoadForm();
                HandlePanel(pnlEdit);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnLocationCancel_Click(object sender, EventArgs e)
        {
            HandlePanel(pnlList);
        }

        protected void dgLocations_RowCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case "Sort":
                    case "Page":
                        BindLocations();
                        break;
                    case "EditLocation":
                        this.SelectedLocationId = e.CommandArgument.ToString();
                        LoadForm();
                        HandlePanel(pnlEdit);
                        HandleTab(tabLocation);
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void LocationsDataSource_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {
            LocationsDataSource.FilterExpression = GetSearchFilter();
        }

        /// <summary>
        /// This will convert the string phone number into a numeric value
        /// and format it correctly (###) ###-#####
        /// </summary>
        /// <param name="sender">The grid object</param>
        /// <param name="e">The event arguments</param>
        protected void OnRowDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridDataItem)
                {
                    GridDataItem dataItem = (GridDataItem)e.Item;
                    Int64 iParsedValue = 0;
                    if (Int64.TryParse(dataItem["PHONE"].Text.ToString(), out iParsedValue))
                    {
                        dataItem["PHONE"].Text = String.Format(System.Globalization.CultureInfo.CurrentCulture,
                               "{0:(###) ###-####}", new object[] { iParsedValue });
                    }

                    
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
        #endregion

        #region locationform

        protected void LoadForm()
        {
            HandleTab(tabLocation);

            txtAttributeNAme.Text = string.Empty;
            txtAttributeValue.Text = string.Empty;

            Common.API.TimeZone.BindDropDown(ddlTimeZone);

            if (SelectedLocationId == null)
            {
                btnLocationEventAlerts.Visible = false;
                btnAttributes.Visible = false;
                btnUsers.Visible = false;
                btnLocationMaster.Visible = false;
                btnUpdates.Visible = false;
                LabelThemeChanged.Visible = false;

                lblTitle.Text = "Add New Revenue Center";
                txtLocName.Text = String.Empty;
                txtLocIdentifier.Text = String.Empty;
                txtLocAddressLine1.Text = String.Empty;
                txtLocAddressLine2.Text = String.Empty;
                txtLocCity.Text = String.Empty;
                txtLocPostalCode.Text = String.Empty;
                txtLocPhoneAreaCode.Text = String.Empty;
                txtLocPhonePrefix.Text = String.Empty;
                txtLocPhoneNumber.Text = String.Empty;
                txtLocFaxAreaCode.Text = String.Empty;
                txtLocFaxPrefix.Text = String.Empty;
                txtLocFaxNumber.Text = String.Empty;
                txtLocFax2AreaCode.Text = String.Empty;
                txtLocFax2Prefix.Text = String.Empty;
                txtLocFax2Number.Text = String.Empty;
                ddlSupportState.SelectedIndex = 0;
                ddlLocTheme.SelectedIndex = -1;
                btnOrderDelivery.Visible = false;
                chkEnableOrderDelivery.Checked = true;
                txtLocGuestInformation.Text = String.Empty;
                txtLocDescription.Text = String.Empty;
                txtLocDirections.Text = String.Empty;
                txtLocEmail.Text = String.Empty;
                productThemeLabel.Text = String.Empty;
                chkLocFranchise.Checked = false;

                // Select default Country
                ddlLocCountry.SelectedValue = "US";
                ddlLocCountry.DataBind();
                
                ddlLocStateProvince.DataBind();

                // Insert the default item in State/Province
                ddlLocStateProvince.Items.Insert(0, new ListItem("Select a State or Province", "Select a State or Province"));
                ddlLocStateProvince.SelectedIndex = 0;

                txtSupportNotes.Text = string.Empty;
                txtQuickBooksId.Text = string.Empty;

                chkPreviewMode.Checked = false;

                ddlSoftwareLicense.SelectedIndex = 0;
                txtGracePeriod.Value = 14;
                chxFutureArchive.Checked = false;

                ddlLocSupport.SelectedIndex = 1;

                StatementsOfWork = Common.API.Locations.GetNewSOWTable();
                StatementsOfWork.Columns.Add("Total", typeof(decimal));

            }
            else
            {
                btnAttributes.Visible = true;
                btnLocationEventAlerts.Visible = true;
                btnUsers.Visible = true;
                btnLocationMaster.Visible = true;
                btnUpdates.Visible = true;
                LabelThemeChanged.Visible = true;  // this just makes it possible for the "theme changed" warning to show, the actual display is done via divLabelThemeChanged in javascript ThemeChanged
                BindEvents();
                BindAttributes();

                Common.API.Locations location = new Common.API.Locations(SelectedLocationId.ToString());
                lblTitle.Text = "Edit " + location.Name;
                txtLocName.Text = location.Name;
                txtLocIdentifier.Text = location.LocationIdentifier;

                ddlLocCountry.SelectedValue = location.Country;
                ddlLocCountry.DataBind();

                ddlLocStateProvince.DataBind();

                ddlLocSupport.SelectedIndex = (int)location.SupportLevel;

                ddlLocTheme.DataBind();

                ddlLocTheme.Items.Insert(0, " ");

                ListItem theme = ddlLocTheme.Items.FindByValue(location.ThemeId);
                if (theme != null)
                {
                    ddlLocTheme.SelectedValue = theme.Value;
                }
                else
                {
                    ddlLocTheme.SelectedIndex = 0;
                }
                txtLocAddressLine1.Text = location.AddressLine1;
                txtLocAddressLine2.Text = location.AddressLine2;
                txtLocCity.Text = location.City;

                ListItem stateProvince = ddlLocStateProvince.Items.FindByValue(location.State);
                if (stateProvince != null)
                    ddlLocStateProvince.SelectedValue = stateProvince.Value;
                txtLocPostalCode.Text = location.PostalCode;                

                // Parse out the phone number parts if there is enough data
                if (location.Phone.Length >= 3)
                {
                    txtLocPhoneAreaCode.Text = location.Phone.Substring(0, 3);
                }
                else
                {
                    txtLocPhoneAreaCode.Text = string.Empty;
                }

                if (location.Phone.Length >= 6)
                {
                    txtLocPhonePrefix.Text = location.Phone.Substring(3, 3);
                }
                else
                {
                    txtLocPhonePrefix.Text = string.Empty;
                }

                if (location.Phone.Length >= 10)
                {
                    txtLocPhoneNumber.Text = location.Phone.Substring(6);
                }
                else
                {
                    txtLocPhoneNumber.Text = string.Empty;
                }

                // Parse out the Fax number parts if there is enough data
                if (location.Fax.Length >= 3)
                {
                    txtLocFaxAreaCode.Text = location.Fax.Substring(0, 3);
                }
                else
                {
                    txtLocFaxAreaCode.Text = string.Empty;
                }

                if (location.Fax.Length >= 6)
                {
                    txtLocFaxPrefix.Text = location.Fax.Substring(3, 3);
                }
                else
                {
                    txtLocFaxPrefix.Text = string.Empty;
                }

                if (location.Fax.Length >= 10)
                {
                    txtLocFaxNumber.Text = location.Fax.Substring(6);
                }
                else
                {
                    txtLocFaxNumber.Text = string.Empty;
                }

                // Parse out the Fax number parts if there is enough data
                if (location.Fax2.Length >= 3)
                {
                    txtLocFax2AreaCode.Text = location.Fax2.Substring(0, 3);
                }
                else
                {
                    txtLocFax2AreaCode.Text = string.Empty;
                }

                if (location.Fax2.Length >= 6)
                {
                    txtLocFax2Prefix.Text = location.Fax2.Substring(3, 3);
                }
                else
                {
                    txtLocFax2Prefix.Text = string.Empty;
                }

                if (location.Fax2.Length >= 10)
                {
                    txtLocFax2Number.Text = location.Fax2.Substring(6);
                }
                else
                {
                    txtLocFax2Number.Text = string.Empty;
                }

                txtLocGuestInformation.Text = location.GuestInformation;

                ddlSoftwareLicense.SelectedValue = location.SoftwareLicense.ToString();
                txtGracePeriod.Value = (double)location.GracePeriod;
                chxFutureArchive.Checked = location.IsFutureArchiveDisabled;

                Common.API.TimeZone.BindDropDown(ddlTimeZone);
                ddlTimeZone.SelectedValue = location.TimeZoneId.ToString();

                ddlSupportState.SelectedValue = (location.SupportState.ToString());

                // order delivery
                btnOrderDelivery.Visible = false;
                Common.API.Company company = new Company(location.CompanyId); //don't pull from cache here

                if (company == null)
                {
                    ViewState["apptype"] = (int)ApplicationType.Kiosk;
                }
                else if (location.ThemeId != string.Empty)
                {
                    Common.API.Themes locationTheme = new Themes(location.ThemeId);
                    PopulateOrderDelivery(location.DeliveryTasks);
                    btnOrderDelivery.Visible = true;

                    string productThemeName = locationTheme.ProductThemeName;
                    if (!string.IsNullOrEmpty(productThemeName))
                    {
                        productThemeLabel.Text = productThemeName;
                    }
                    else
                    {
                        productThemeLabel.Text = "";
                    }
                }

                Common.API.MapPoint mp = location.GeoLocation;
                if (mp != null)
                {
                    txtLocLat.Text = mp.Lat.ToString("0.######");
                    txtLocLon.Text = mp.Lon.ToString("0.######");
                }
                else
                {
                    txtLocLat.Text = string.Empty;
                    txtLocLon.Text = string.Empty;
                }

                chkEnableOrderDelivery.Checked = location.IsOrderDeliveryEnabled;
                chkEnableOrderDelivery.ToolTip = "Uncheck to disable online ordering for this revenue center";

                txtLocDescription.Text = location.Description;
                txtLocDirections.Text = location.Directions;
                txtLocEmail.Text = location.Email;
                chkLocFranchise.Checked = location.IsFranchise;

                txtSupportNotes.Text = location.Notes;
                txtQuickBooksId.Text = location.QuickBooksId;

                chkPreviewMode.Checked = location.IsPreview;
                StatementsOfWork = location.StatementsOfWork;
                StatementsOfWork.Columns.Add("Total", typeof(decimal));
                foreach (DataRow dr in StatementsOfWork.Rows)
                {
                    Common.API.LocationStatementOfWork sow = new Common.API.LocationStatementOfWork(dr);
                    dr["Total"] = sow.Total;
                }

                chkExcludeFromReport.Checked = false;
                rdpExclusionStartDate.Clear();
                rdpExclusionEndDate.Clear();
                txtReason.Text = string.Empty;

                // init view state for the Updates tab
                ViewState["initalExclusionEnabled"] = false;
                ViewState["initalExclusionStartDate"] = DateTime.MinValue;
                ViewState["initalExclusionEndDate"] = DateTime.MaxValue;
                ViewState["initalExclusionReason"] = string.Empty;

                if (location.VersionExclusionStartDate != DateTime.MinValue)
                {
                    chkExcludeFromReport.Checked = true;
                    rdpExclusionStartDate.SelectedDate = location.VersionExclusionStartDate;
                    rdpExclusionEndDate.SelectedDate = location.VersionExclusionEndDate;
                    txtReason.Text = location.VersionExclusionReason;

                    ViewState["initalExclusionEnabled"] = true;
                    ViewState["initalExclusionStartDate"] = rdpExclusionStartDate.SelectedDate;
                    ViewState["initalExclusionEndDate"] = rdpExclusionStartDate.SelectedDate;
                    ViewState["initalExclusionReason"] = txtReason.Text;
                }

                location.Dispose();
            }
            ddlLocTheme.Attributes.Add("previous", ddlLocTheme.SelectedValue);

            grdSOW.DataSource = StatementsOfWork;
            grdSOW.DataBind();

            //load custom support hours
            LoadCustomSupportHours();
            if (ddlLocSupport.SelectedValue.ToLower() == "custom")
            {
                tdCSH.Visible = true;
            }

            //check if read only
            if (CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_LocationServiceAgreement) != Common.Enumerations.PermissionRights.Full)
            {
                ddlLocSupport.Enabled = false;
                ddlSoftwareLicense.Enabled = false;
                //ddlSupportState.Enabled = false;
                txtGracePeriod.Enabled = false;
                txtSupportNotes.Enabled = false;
                txtQuickBooksId.Enabled = false;
            }
        }

        protected bool SaveLocation(bool navigateAway)
        {

            //save
            Common.API.Locations location = new Common.API.Locations();
            if (SelectedLocationId != null)
            {
                location = new Common.API.Locations(SelectedLocationId.ToString());
            }
            location.CompanyId = base.SelectedCompanyId.ToString();
            location.LocationMasterId = ddlLocationMaster.SelectedValue;
            location.Name = txtLocName.Text;
            location.LocationIdentifier = txtLocIdentifier.Text;

            // if the theme has changed, load and update system.xml in ConfigurationXml
            if (location.ThemeId != ddlLocTheme.SelectedValue)
            {
                // load the system.xml
                Common.API.Configuration configAPI = new Common.API.Configuration(ConfigurationFileType.SystemXml, location);

                if (configAPI != null)
                {
                    XmlDocument locationSystemXml = configAPI.Get();

                    // update the applicationid attribute with teh new theme
                    XmlAttribute applicationId = (XmlAttribute)locationSystemXml.SelectSingleNode("//SYSTEM/@applicationid");
                    if (applicationId != null)
                    {
                        applicationId.Value = ddlLocTheme.SelectedItem.Text; // Set to new value.
                    }

                    // update ConfigurationXml and notify the user to publish
                    configAPI.Update(locationSystemXml, "Saving ApplicationId in System Settings");
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "SaveLocation - Theme Changed to: " + ddlLocTheme.SelectedItem.Text + ". Saving ApplicationId in System Settings");

                    base.AddNotificationMsg("myNEXTEP Theme Notification", "The Revenue Center's theme has been changed in myNEXTEP. In order for the change to take affect on premise, System Management needs to be published and a manual install of the theme is required via the installer.");
                }
                else
                {
                    Logger.Publish(NEXTEP.Log.LogLevel.Informational, "SaveLocation - The System Xml could not be retrieved. The theme was not changed.");
                    base.AddNotificationMsg("myNEXTEP Theme Notification", "The System Xml could not be retrieved. The theme was not changed.");
                }
            }
            location.ThemeId = ddlLocTheme.SelectedValue;

            location.AddressLine1 = txtLocAddressLine1.Text;
            location.AddressLine2 = txtLocAddressLine2.Text;
            location.City = txtLocCity.Text;
            location.State = ddlLocStateProvince.SelectedValue;
            location.Country = ddlLocCountry.SelectedValue;
            location.PostalCode = txtLocPostalCode.Text;
            location.Phone = txtLocPhoneAreaCode.Text + txtLocPhonePrefix.Text + txtLocPhoneNumber.Text;
            location.Fax = txtLocFaxAreaCode.Text + txtLocFaxPrefix.Text + txtLocFaxNumber.Text;
            location.Fax2 = txtLocFax2AreaCode.Text + txtLocFax2Prefix.Text + txtLocFax2Number.Text;
            location.TimeZoneId = Convert.ToInt32(ddlTimeZone.SelectedValue);
            location.IsOrderDeliveryEnabled = chkEnableOrderDelivery.Checked;

            location.Description = txtLocDescription.Text;
            location.Directions = txtLocDirections.Text;
            location.Email = txtLocEmail.Text;
            location.IsFranchise = chkLocFranchise.Checked;
            location.IsPreview = chkPreviewMode.Checked;
            location.GuestInformation = txtLocGuestInformation.Text;
            
            //all service agreeement stuff is secured off
            if (CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_LocationServiceAgreement) == Common.Enumerations.PermissionRights.Full)
            {
                location.Notes = txtSupportNotes.Text;
                location.SoftwareLicense = (NEXTEP.Common.Enumerations.SoftwareLicenseType)Enum.Parse(typeof(NEXTEP.Common.Enumerations.SoftwareLicenseType), ddlSoftwareLicense.SelectedValue, true);
                location.SupportLevel = (SupportLevelEnum)Enum.Parse(typeof(SupportLevelEnum), ddlLocSupport.SelectedValue, true);
                location.GracePeriod = (int)(txtGracePeriod.Value ?? 0);
                location.IsFutureArchiveDisabled = chxFutureArchive.Checked;
                location.QuickBooksId = txtQuickBooksId.Text;
            }
            location.SupportState = (Common.API.SupportStateType)Enum.Parse(typeof(Common.API.SupportStateType), ddlSupportState.SelectedValue, true);


            // Save - Update custom support hours
            if (ddlLocSupport.SelectedValue.ToLower() == "custom")
            {
                Common.API.Locations.AddCustomSupportHoursForLocation(location.LocationId, ddlSunStartTime.SelectedValue, ddlSunEndTime.SelectedValue, ddlMonStartTime.SelectedValue
                    , ddlMonEndTime.SelectedValue, ddlTuesStartTime.SelectedValue, ddlTuesEndTime.SelectedValue, ddlWedStartTime.SelectedValue, ddlWedEndTime.SelectedValue
                    , ddlThurStartTime.SelectedValue, ddlThurEndTime.SelectedValue, ddlFriStartTime.SelectedValue, ddlFriEndTime.SelectedValue, ddlSatStartTime.SelectedValue
                    , ddlSatEndTime.SelectedValue);
            }

            //set new SOWs
            DataTable sows = this.StatementsOfWork.Copy();
            sows.Columns.Remove("Total");//dont' send total column for save

            location.StatementsOfWork = sows;

            bool saved = false;

            // Check to see if they selected a valid state
            if (ddlLocStateProvince.SelectedValue == "Select a State or Province")
            {
                lblError.Text = "You must select a state.";
                ddlLocStateProvince.Focus();
            }
            else
            {
                if (SelectedLocationId == null)
                {
                    switch (location.Create())
                    {
                        case 0:
                            lblError.Text = String.Empty;

                            SelectedLocationId = location.LocationId;
                            if (navigateAway)
                            {
                                BindLocations();
                                HandlePanel(pnlList);
                            }
                            saved = true;

                            UpdateSupportHold(location);

                            break;
                        case 1:
                            lblError.Text = "Revenue Center record could not be saved.";
                            break;
                    }
                }
                else
                {
                    location.LocationId = SelectedLocationId.ToString();

                    //only set lat/lon on update
                    double lat = double.MinValue;
                    double lon = double.MinValue;

                    double.TryParse(txtLocLat.Text, out lat);
                    double.TryParse(txtLocLon.Text, out lon);

                    if (lat != double.MinValue && lon != double.MinValue)
                    {
                        location.GeoLocation = new MapPoint(lat, lon);
                    }
                    else
                    {
                        location.GeoLocation = null;
                    }

                    switch (location.Update())
                    {
                        case 0:
                            if (btnOrderDelivery.Visible)
                            {
                                location.SaveDeliveryTasks(BuildDeliveryTasks(Common.API.Locations.ScrubPhoneNumber(location.Fax), Common.API.Locations.ScrubPhoneNumber(location.Fax2)));

                                //clear the cache'd locations version of delivery tasks in case they changed.
                                Common.API.Locations.GetLocation(location.LocationId).DeliveryTasks = null;
                            }
                            UpdateSupportHold(location);

                            // if the version exclusion data has changed update the DB
                            if (chkExcludeFromReport.Checked &&
                                ((rdpExclusionStartDate.SelectedDate != (DateTime) ViewState["initalExclusionStartDate"]) ||
                                (rdpExclusionEndDate.SelectedDate != (DateTime) ViewState["initalExclusionEndDate"]) ||
                                (txtReason.Text != (string) ViewState["initalExclusionReason"])))
                            {
                                location.UpdateVersionExclusionDates(location.LocationId, rdpExclusionStartDate.SelectedDate, rdpExclusionEndDate.SelectedDate, txtReason.Text);
                            }
                            else if(!chkExcludeFromReport.Checked &&
                                    (bool) ViewState["initalExclusionEnabled"])
                            {
                                location.UpdateVersionExclusionDates(location.LocationId, null, null, string.Empty);
                            }

                            lblError.Text = String.Empty;
                            if (navigateAway)
                            {
                                BindLocations();
                                HandlePanel(pnlList);
                            }
                            saved = true;
                            break;
                        case 1:
                            lblError.Text = "Revenue Center record could not be saved.";
                            break;
                    }
                }
            }

            //always update the app type when a location is saved. this keeps it in sync with licensing...
            if (saved && ViewState["apptype"] != null)
            {
                Common.API.Themes.UpdateCompanyThemeSetting(location.CompanyId, location.Theme.ThemeName, Themes.CompanyThemeSettings.ApplicationType, ViewState["apptype"].ToString());
            }

            if (saved)
            {
                btnAttributes.Visible = true;
                btnLocationEventAlerts.Visible = false;

                //async update of the dashboard
                System.Threading.ThreadPool.QueueUserWorkItem(UpdateLocationData, location.LocationId);
            }

            location.Dispose();


            return saved;
        }

        private void UpdateLocationData(object state)
        {
            string locationId = state.ToString();
            NEXTEP.Gateway.Common.API.Universe.UniverseData.UpdateLocationData(locationId, false, false);
        }

        protected void btnLocationSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsValid)
                {

                    if (grdSOW.EditItems.Count > 0)
                    {
                        AddNotificationError("Finish saving statements of work before saving the Revenue Center");
                        return;
                    }

                    SaveLocation(true);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        #endregion


        #region support

        #endregion


        #region groups

        protected void chkSelected_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (IsReadOnly) return;

                CheckBox chkSelected = (CheckBox)sender;

                if (SelectedLocationId == null)
                {
                    //save 
                    Common.API.Locations location = new Common.API.Locations();
                    location.CompanyId = SelectedCompanyId.ToString();
                    location.Name = txtLocName.Text;
                    location.LocationIdentifier = txtLocIdentifier.Text;
                    location.ThemeId = ddlLocTheme.SelectedValue;
                    location.AddressLine1 = txtLocAddressLine1.Text;
                    location.AddressLine2 = txtLocAddressLine2.Text;
                    location.City = txtLocCity.Text;
                    location.State = ddlLocStateProvince.SelectedValue;
                    location.Country = ddlLocCountry.SelectedValue;
                    location.PostalCode = txtLocPostalCode.Text;
                    location.Phone = txtLocPhoneAreaCode.Text + txtLocPhonePrefix.Text + txtLocPhoneNumber.Text;
                    location.Fax = txtLocFaxAreaCode.Text + txtLocFaxPrefix.Text + txtLocFaxNumber.Text;
                    location.Fax2 = txtLocFax2AreaCode.Text + txtLocFax2Prefix.Text + txtLocFax2Number.Text;
                    location.TimeZoneId = Convert.ToInt32(ddlTimeZone.SelectedValue);
                    location.SupportState = (Common.API.SupportStateType)Enum.Parse(typeof(Common.API.SupportStateType), ddlSupportState.SelectedValue, true);

                    location.Description = txtLocDescription.Text;
                    location.Directions = txtLocDirections.Text;
                    location.Email = txtLocEmail.Text;
                    location.IsFranchise = chkLocFranchise.Checked;
                    location.Notes = txtSupportNotes.Text;
                    location.QuickBooksId = txtQuickBooksId.Text;

                    location.IsPreview = chkPreviewMode.Checked;
                    location.GuestInformation = txtLocGuestInformation.Text;
                    location.Create();
                    location.Dispose();

                    location = NEXTEP.Gateway.Common.API.Locations.GetLocation(base.SelectedCompanyId.ToString(), txtLocIdentifier.Text);

                    SelectedLocationId = location.LocationId;

                    location.Dispose();
                }

                if (chkSelected.Checked == true)
                {
                    AddLocationLocationGroup(chkSelected.Attributes["LocationGroupId"]);
                }
                else
                {
                    DeleteLocationLocationGroup(chkSelected.Attributes["LocationGroupId"]);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnAddGroup_Click(object sender, EventArgs e)
        {
            if (IsReadOnly) return;

            string companyId = Session["CustomerMaintenance_CompanyId"].ToString();
            string name = NewGroupName.Text;
            string description = NewGroupDescription.Text;

            if (string.IsNullOrWhiteSpace(name)) return;

            bool changed = Common.API.Locations.AddNewLocationGroup(new Guid(companyId), name, description);

            NewGroupName.Text = string.Empty;
            NewGroupDescription.Text = string.Empty;

            if (changed)
            {
                LocationGroupsDataSource.DataBind();
                dgLocationGroups2.DataBind();
            }
        }

        private void AddLocationLocationGroup(string LocationGroupId)
        {
            if (IsReadOnly) return;

            string locationId = SelectedLocationId.ToString();
            Common.API.Locations.AddLocationToLocationGroup(new Guid(locationId), new Guid(LocationGroupId));
        }

        private void DeleteLocationLocationGroup(string LocationGroupId)
        {
            if (IsReadOnly) return;

            string locationId = SelectedLocationId.ToString();
            Common.API.Locations.RemoveLocationFromLocationGroup(new Guid(locationId), new Guid(LocationGroupId));
        }

        protected void lnkDelete_Command(object sender, CommandEventArgs e)
        {
            if (IsReadOnly) return;

            Common.API.Locations.DeleteLocationGroup(new Guid(e.CommandArgument.ToString()));
        }

        protected void dgLocationGroups2_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
                {
                    string locationId = SelectedLocationId.ToString();

                    GridDataItem gdi = (GridDataItem)e.Item;
                    Guid locationgroupid = (Guid)gdi.GetDataKeyValue("LocationGroupId");
                    DataRowView drv = (DataRowView)gdi.DataItem;
                    string groupName = (string)drv.Row["LocationGroupName"];

                    CheckBox cb = (CheckBox)gdi.Cells[1].FindControl("chkSelected");
                    if (cb != null)
                    {
                        cb.Attributes["LocationGroupId"] = locationgroupid.ToString();
                        cb.Checked = Common.API.Locations.IsLocationInLocationGroup(locationgroupid, new Guid(locationId));
                        cb.Enabled = !IsReadOnly;
                    }

                    WebControls.PreviewLocationGroupLocationsPopUp plglpu = (WebControls.PreviewLocationGroupLocationsPopUp)gdi.FindControl("PreviewLocationGroupLocationsPopUp1");

                    if (plglpu != null)
                    {
                        plglpu.LocationGroupId = locationgroupid.ToString();
                        plglpu.LocationGroupName = groupName;
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void dgLocationGroups2_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (IsReadOnly) return;

            if (e.CommandName == "EditLocationGroup")
            {
                GridDataItem item = e.Item as GridDataItem;



                NewGroupName.Text = item["LocationGroupName"].Text;

                if (item["LocationGroupDescription"].Text == "&nbsp;")
                {
                    NewGroupDescription.Text = string.Empty;
                }
                else
                {
                    NewGroupDescription.Text = item["LocationGroupDescription"].Text;
                }

                btnUpdateGroup.CommandArgument = e.CommandArgument.ToString();
                btnCancelGroupEdit.Visible = true;
                btnUpdateGroup.Visible = true;
                btnAddGroup.Visible = false;
            }
        }

        protected void btnGroup_Command(object sender, CommandEventArgs e)
        {
            if (IsReadOnly) return;

            if (e.CommandName == "Update")
            {
                string name = NewGroupName.Text;
                string description = NewGroupDescription.Text;
                string groupid = e.CommandArgument.ToString();
                string companyId = Session["CustomerMaintenance_CompanyId"].ToString();

                Common.API.Locations.UpdateLocationGroup(new Guid(groupid), new Guid(companyId), name, description);

                LocationGroupsDataSource.DataBind();
                dgLocationGroups2.DataBind();
            }

            NewGroupName.Text = string.Empty;
            NewGroupDescription.Text = string.Empty;
            btnUpdateGroup.CommandArgument = string.Empty;

            btnUpdateGroup.Visible = false;
            btnCancelGroupEdit.Visible = false;
            btnAddGroup.Visible = true;

        }

        #endregion


        #region Events

        private void BindEvents()
        {
            if (SelectedLocationId != null && SelectedLocationId.ToString().Length > 0)
            {
                Guid locationid = new Guid(SelectedLocationId.ToString());
                DataSet ds = Common.API.Locations.GetAllLocationEvents(locationid);
                dgEvents2.DataSource = ds;
                dgEvents2.DataBind();
            }
        }

        protected void chkLocationEventsOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveLocationEventAlerts())
                {
                    HandleTab(tabLocationEventAlerts);
                    tdLocationSaveCancelButtons.Visible = false;
                    BindEvents();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void chkLocationEventCancel_Click(object sender, EventArgs e)
        {
            HandleTab(tabLocationEventAlerts);
            BindEvents();
            tdLocationSaveCancelButtons.Visible = false;
        }

        protected void btnSetupEvent_Click(object sender, EventArgs e)
        {
            try
            {
                //if not checked then don't show... button should be disabled anyways
                CheckBox checkbox = (CheckBox)((Button)sender).Parent.FindControl("chkEnabled");

                if (checkbox.Checked)
                {
                    Guid eventId = new Guid(((Button)sender).CommandArgument);
                    HandleTab(tabLocationEventAlertsEdit);
                    LoadEventAlerts(eventId, ((Button)sender).CommandName);
                    tdLocationSaveCancelButtons.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void chkEventEnabled_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

                CheckBox chk = (CheckBox)sender;

                Guid locationId = new Guid(SelectedLocationId.ToString());
                Button button = (Button)((CheckBox)sender).Parent.FindControl("btnSetup");
                Guid eventId = new Guid(button.CommandArgument);

                if (chk.Checked)
                {
                    //going from unchecked to checked... load up the alerts and display them
                    HandleTab(tabLocationEventAlertsEdit);
                    LoadEventAlerts(eventId, button.CommandName);
                    tdLocationSaveCancelButtons.Visible = false;
                }
                else
                {
                    try
                    {
                        //going from checked to unchecked, disable the alerts if they are setup.
                        Common.API.LocationEventAlertLevel.DisableLocationEventAlertLevels(locationId, eventId);
                    }
                    catch (Exception ex)
                    {
                        Common.API.Logger.Publish(ex);
                        chk.Checked = true;
                    }
                }

                button.Enabled = false;

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void dgEvents2_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.AlternatingItem || e.Item.ItemType == GridItemType.Item)
            {
                DataRowView drv = e.Item.DataItem as DataRowView;

                CheckBox chk = (CheckBox)e.Item.FindControl("chkEnabled");
                Button but = (Button)e.Item.FindControl("btnSetup");

                int count = Convert.ToInt32(drv["count"]);

                chk.Checked = (count > 0);
                but.Enabled = (count > 0);
                chk.Enabled = !IsReadOnly;
            }
        }

        #endregion


        #region EventAlerts

        private bool SaveLocationEventAlerts()
        {

            if (IsReadOnly) return true;

            //first remove all the existing alert levels...
            Guid locationId = new Guid(SelectedLocationId.ToString());
            Guid eventId = new Guid(ViewState["eventId"].ToString());
            Common.API.LocationEventAlertLevel.DeleteLevels(locationId, eventId);

            //now add them all back
            for (int i = 0; i < dgEventAlertLevels2.Items.Count; i++)
            {
                DataRow dr = LocationEventAlertLevelTable.Rows[i];
                GridDataItem gvr = dgEventAlertLevels2.Items[i];

                CheckBox cb = (CheckBox)gvr.FindControl("chkEnabled");
                DropDownList ddlUser = (DropDownList)gvr.FindControl("ddlUser");
                DropDownList ddlTime = (DropDownList)gvr.FindControl("ddlTime");
                DropDownList ddlDelivery = (DropDownList)gvr.FindControl("ddlDelivery");

                Common.API.LocationEventAlertLevel leal = new LocationEventAlertLevel();
                leal.IsEnabled = cb.Checked;
                leal.IsNextep = Convert.ToBoolean(dr["IsNextep"]);
                leal.Level = (i + 1);
                leal.LocationId = locationId;
                leal.EventId = eventId;
                leal.Minutes = int.Parse(ddlTime.SelectedValue);

                if (leal.IsNextep)
                {
                    leal.DeliveryType = LocationEventAlertLevel.AlertDeliveryType.Email;
                }
                else
                {
                    leal.UserId = new Guid(ddlUser.SelectedValue);
                    leal.DeliveryType = (LocationEventAlertLevel.AlertDeliveryType)Enum.Parse(typeof(LocationEventAlertLevel.AlertDeliveryType), ddlDelivery.SelectedValue);
                }

                leal.Save();
            }

            return true;
        }

        private void DeleteLocationEventAlert(string locationEventAlertLevelId)
        {
            //remove it from the list and delete on OK.
            DataTable dt = LocationEventAlertLevelTable;

            if (dt != null)
            {
                DataRow[] rows = dt.Select("LocationEventAlertLevelId = '" + locationEventAlertLevelId + "'");
                dt.Rows.Remove(rows[0]);
            }

            //rebind now that the row is deleted.
            dgEventAlertLevels2.DataSource = LocationEventAlertLevelTable;
            dgEventAlertLevels2.DataBind();

        }

        protected void btnAddAlertLevel_Click(object sender, EventArgs e)
        {
            //add a row to the grid.
            try
            {
                //first save off all the values in case there were changes before this post back...
                for (int i = 0; i < dgEventAlertLevels2.Items.Count; i++)
                {
                    DataRow dr = LocationEventAlertLevelTable.Rows[i];
                    GridDataItem gvr = dgEventAlertLevels2.Items[i];

                    if (!Convert.ToBoolean(dr["IsNextep"]))
                    {
                        DropDownList ddlUser = (DropDownList)gvr.FindControl("ddlUser");
                        DropDownList ddlDelivery = (DropDownList)gvr.FindControl("ddlDelivery");

                        dr["UserId"] = new Guid(ddlUser.SelectedValue);
                        dr["Type"] = int.Parse(ddlDelivery.SelectedValue);
                    }

                    CheckBox cb = (CheckBox)gvr.FindControl("chkEnabled");
                    DropDownList ddlTime = (DropDownList)gvr.FindControl("ddlTime");
                    dr["Minutes"] = int.Parse(ddlTime.SelectedValue);
                    dr["IsEnabled"] = cb.Checked;
                }


                //add new empty row
                AddEmptyLocationEventAlertLevelRow(false, LocationEventAlertLevelTable.Rows.Count);

                //move nextep row to the bottom.
                DataTable dt = LocationEventAlertLevelTable;
                DataRow[] rows = dt.Select("IsNextep = 1");
                rows[0]["Level"] = LocationEventAlertLevelTable.Rows.Count;

                //rebind now that the row is deleted.
                dgEventAlertLevels2.DataSource = LocationEventAlertLevelTable;
                dgEventAlertLevels2.DataBind();
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void AddEmptyLocationEventAlertLevelRow(bool isNextep, int level)
        {
            DataTable dt = LocationEventAlertLevelTable;
            DataRow dr = dt.NewRow();

            //new one. default to Email and 5 minutes (0 for level 1), and IsEnabled = true

            int minutes = 5;
            if (level == 1)
            {
                minutes = 0;
            }

            Object[] items = { new Guid(), level, new Guid(), 0, minutes, new Guid(SelectedLocationId.ToString()), new Guid(ViewState["eventId"].ToString()), 1, isNextep };

            dr.ItemArray = items;

            LocationEventAlertLevelTable.Rows.InsertAt(dr, level - 1);
        }

        private void LoadEventAlerts(Guid eventId, string eventName)
        {
            lblTitle.Text = string.Format(lblTitle.Text, eventName);

            //load the grid with event alert levels
            Guid locationId = new Guid(SelectedLocationId.ToString());
            ViewState["eventId"] = eventId;
            DataSet ds = Common.API.LocationEventAlertLevel.GetAllLocationEventAlertLevels(locationId, eventId);
            LocationEventAlertLevelTable = ds.Tables[0];

            if (LocationEventAlertLevelTable.Rows.Count == 0)
            {
                //no rows, prepopulate with two (NEXTEP is always on the bottom.
                AddEmptyLocationEventAlertLevelRow(false, 1);
                AddEmptyLocationEventAlertLevelRow(true, 2);
            }

            dgEventAlertLevels2.DataSource = LocationEventAlertLevelTable;
            dgEventAlertLevels2.DataBind();
        }

        private void SetAlertLevelControlValues(Common.API.LocationEventAlertLevel alertLevel, DropDownList ddlDeliver, DropDownList ddlUser, DropDownList ddlMinutes)
        {
            ListItem li = null;

            if (ddlDeliver != null)
            {
                li = ddlDeliver.Items.FindByValue(alertLevel.DeliveryType.ToString());
                if (li != null)
                {
                    ddlDeliver.SelectedIndex = ddlDeliver.Items.IndexOf(li);
                }
            }

            if (ddlUser != null)
            {
                li = ddlUser.Items.FindByValue(alertLevel.UserId.ToString());
                if (li != null)
                {
                    ddlUser.SelectedIndex = ddlUser.Items.IndexOf(li);
                }
            }

            li = ddlMinutes.Items.FindByValue(alertLevel.Minutes.ToString());
            if (li != null)
            {
                ddlMinutes.SelectedIndex = ddlMinutes.Items.IndexOf(li);
            }
        }

        private void LoadUsers(DropDownList ddlUser)
        {
            DataSet ds = Common.API.Locations.GetAllUsers(new Guid(SelectedLocationId.ToString()));

            ddlUser.DataSource = ds;
            ddlUser.DataValueField = "UserId";
            ddlUser.DataTextField = "UserName";
            ddlUser.DataBind();
        }

        private void LoadTime(DropDownList ddlTime, bool showImmediate)
        {
            ddlTime.Items.Clear();
            for (int i = 0; i <= 120; i += 5)
            {
                if (i == 0 && showImmediate)
                {
                    ddlTime.Items.Add(new ListItem("Immediate", i.ToString()));
                }
                else if (i > 0)
                {
                    ddlTime.Items.Add(i.ToString());
                }
            }
        }

        private DataTable LocationEventAlertLevelTable
        {
            get
            {
                return (DataTable)ViewState["LocationEventAlertLevelTable"];
            }
            set
            {
                ViewState["LocationEventAlertLevelTable"] = value;
            }
        }

        protected void dgEventAlertLevels2_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case "Delete":
                        DeleteLocationEventAlert(e.CommandArgument.ToString());
                        break;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void dgEventAlertLevels2_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item.ItemType == GridItemType.AlternatingItem || e.Item.ItemType == GridItemType.Item)
                {
                    DataRowView drv = e.Item.DataItem as DataRowView;

                    CheckBox cb = (CheckBox)e.Item.FindControl("chkEnabled");

                    if (cb != null)
                    {
                        cb.Attributes["ID"] = Convert.ToString(drv["LocationEventAlertLevelId"]);
                        cb.Checked = Convert.ToBoolean(drv["IsEnabled"]);
                    }

                    DropDownList ddlUser = (DropDownList)e.Item.FindControl("ddlUser");
                    DropDownList ddlTime = (DropDownList)e.Item.FindControl("ddlTime");
                    DropDownList ddlDelivery = (DropDownList)e.Item.FindControl("ddlDelivery");
                    Label lblNextep = (Label)e.Item.FindControl("lblNextep");
                    ImageButton lnkDelete = (ImageButton)e.Item.FindControl("lnkDelete");

                    bool isNextep = Convert.ToBoolean(drv["IsNextep"]);

                    lblNextep.Visible = isNextep;

                    ddlUser.Visible = !isNextep;
                    lnkDelete.Visible = !isNextep && !IsReadOnly;
                    ddlDelivery.Visible = !isNextep;

                    LoadTime(ddlTime, (e.Item.ItemIndex == 0));

                    ListItem li = ddlTime.Items.FindByValue(drv["Minutes"].ToString());
                    if (li != null)
                    {
                        ddlTime.SelectedValue = li.Value;
                    }

                    if (!isNextep)
                    {
                        LoadUsers(ddlUser);

                        li = ddlUser.Items.FindByValue(drv["UserId"].ToString());
                        if (li != null)
                        {
                            ddlUser.SelectedValue = li.Value;
                        }

                        li = ddlDelivery.Items.FindByValue(drv["Type"].ToString());
                        if (li != null)
                        {
                            ddlDelivery.SelectedValue = li.Value;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string x = ex.Message;
                Common.API.Logger.Publish(ex);
            }

        }

        #endregion


        #region MigrateEventUsers

        protected void MigrateUsersBtn_Click(object sender, EventArgs e)
        {
            if (SelectedLocationId != null && SelectedLocationId.ToString().Length > 0)
            {
                Guid locationid = new Guid(SelectedLocationId.ToString());
                HandleTab(tabMigrateUsers);

                ddlMigrateFromUser.DataSource = LocationEventAlertLevel.GetUsersAssignedToLocationEventAlertsForLocation(locationid);
                ddlMigrateFromUser.DataTextField = "UserName";
                ddlMigrateFromUser.DataValueField = "UserId";
                ddlMigrateFromUser.DataBind();

                ddlMigrateToUser.DataSource = Common.API.Locations.GetAllUsers(locationid);
                ddlMigrateToUser.DataTextField = "UserName";
                ddlMigrateToUser.DataValueField = "UserId";
                ddlMigrateToUser.DataBind();

                btnLocationSave.Visible = false;
                btnLocationCancel.Visible = false;
            }
        }

        protected void SaveMigrationBtn_Click(object sender, EventArgs e)
        {
            if (SelectedLocationId != null && SelectedLocationId.ToString().Length > 0)
            {
                try
                {
                    Guid locationid = new Guid(SelectedLocationId.ToString());
                    LocationEventAlertLevel.MigrateNotificationUser(locationid, new Guid(ddlMigrateFromUser.SelectedValue), new Guid(ddlMigrateToUser.SelectedValue));

                    HandleTab(tabLocationEventAlerts);
                    tdLocationSaveCancelButtons.Visible = false;
                    BindEvents();
                }
                catch (Exception ex)
                {
                    HandleException(ex);
                }
            }
        }

        protected void CancelMigrationBtn_Click(object sender, EventArgs e)
        {
            HandleTab(tabLocationEventAlerts);
            tdLocationSaveCancelButtons.Visible = false;
            BindEvents();
        }

        #endregion

        #region attributes

        protected void dgAttributes2_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "DeleteAttribute")
            {
                string name = e.CommandArgument.ToString().ToLower();

                if (SelectedLocationId == null)
                {
                    return;
                }

                NEXTEP.Gateway.Common.API.Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(SelectedLocationId.ToString());
                loc.DeleteAttribute(name);
                BindAttributes();
            }
        }

        private void BindAttributes()
        {
            if (SelectedLocationId != null)
            {
                NEXTEP.Gateway.Common.API.Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(SelectedLocationId.ToString());
                DataSet ds = loc.GetAllAttributes();
                dgAttributes2.DataSource = ds;
                dgAttributes2.DataBind();
            }
        }

        protected void btnAddAttribute_Click(object sender, EventArgs e)
        {
            if (SelectedLocationId == null)
            {
                return;
            }

            string name = txtAttributeNAme.Text;
            string value = txtAttributeValue.Text;

            // Make sure an item was selected from the dropdown list
            if (name != string.Empty && value != string.Empty)
            {
                NEXTEP.Gateway.Common.API.Locations loc = NEXTEP.Gateway.Common.API.Locations.GetLocation(SelectedLocationId.ToString());
                loc.CreateAttribute(name, value);
            }
            else
            {
                lblError.Text = "Name and Value are required.";
            }

            txtAttributeValue.Text = string.Empty;
            txtAttributeNAme.Text = string.Empty;

            //refresh the grid.
            BindAttributes();
        }

        #endregion


        #region users

        protected void grdUsers_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                if (btnUsers.Visible && SelectedLocationId != null)
                {
                    Common.API.Locations location = Common.API.Locations.GetLocation(SelectedLocationId.ToString());
                    grdUsers.DataSource = NEXTEP.Gateway.Common.API.Users.GetAllUsers(new Guid(location.CompanyId), new Guid(location.LocationId));
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void grdUsers_OnItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridDataItem)
                {
                    GridDataItem dataItem = e.Item as GridDataItem;
                    if (dataItem["InLocationGroup"].Text == "True")
                    {
                        ImageButton removeFromlocationGroup = (ImageButton)dataItem.FindControl("btnRemoveFromLocation");
                        removeFromlocationGroup.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void grdUsers_DetailTableDataBind(object source, Telerik.Web.UI.GridDetailTableDataBindEventArgs e)
        {
            try
            {
                GridDataItem dataItem = (GridDataItem)e.DetailTableView.ParentItem;
                e.DetailTableView.DataSource = NEXTEP.Gateway.Common.API.UserLocations.GetLocationGroupsByUser((Guid)dataItem.GetDataKeyValue("UserId"));
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void RemoveFromLocation(object sender, EventArgs e)
        {
            try
            {
                if (SelectedLocationId != null)
                {
                    //Need to get the user id from the grid data item. Pass it to the users api.
                    ImageButton button = sender as ImageButton;
                    NEXTEP.Gateway.Common.API.Users.RemoveUserFromLocation(new Guid(button.CommandArgument), new Guid(SelectedLocationId.ToString()));
                    grdUsers.Rebind();
                    //If they removed users, they will not be listed in the other grid.
                    //grdUsersNotInLocation.Rebind();

                    DataSet dsGroups = NEXTEP.Gateway.Common.API.UserLocations.GetLocationGroupsByUser(new Guid(button.CommandArgument));
                    if (dsGroups.Tables.Count > 0 && dsGroups.Tables[0].Rows.Count > 0)
                    {
                        base.AddNotificationMsg("Unable to fully remove user from Revenue Center", "The user is tied to this Revenue Center through one or more Revenue Center groups. To remove the user from this Revenue Center, update the user record to not use any Revenue Center groups that contain this Revenue Center.");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnPopupOK_Click(object sender, EventArgs e)
        {
            //2012-04-05 JMM - for now, disabling this feature until approvals are worked out more
            /*
            if (grdUsersNotInLocation.SelectedItems.Count > 0)
            {
                Common.API.Locations location = Common.API.Locations.GetLocation(ViewState["locationId"].ToString());
                foreach (GridDataItem item in grdUsersNotInLocation.SelectedItems)
                {
              //      Common.API.UserLocations.ToggleUserLocation(item.GetDataKeyValue("UserName").ToString(), location.Name, location.CompanyId);
                }
                //if they added users, they will now be listed in the parent grid.
                grdUsersNotInLocation.Rebind();
                grdUsers.Rebind();
            }
             */
        }

        protected void grdUsersNotInLocation_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                if (SelectedLocationId != null)
                {
                    Common.API.Locations location = Common.API.Locations.GetLocation(SelectedLocationId.ToString());
                    grdUsersNotInLocation.DataSource = NEXTEP.Gateway.Common.API.Users.GetAllUsersNotInLocation(new Guid(location.CompanyId), new Guid(location.LocationId));
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        #endregion


        #region PanelTabsHandles

        protected void HandlePanel(Panel showPanel)
        {
            pnlEdit.Visible = false;
            pnlList.Visible = false;
            showPanel.Visible = true;
        }

        protected void btnOrderDelivery_Click(object sender, EventArgs e)
        {
            HandleTab(tabOrderDelivery);
        }

        protected void btnLocation_Click(object sender, EventArgs e)
        {
            HandleTab(tabLocation);
        }

        protected void btnAttributes_Click(object sender, EventArgs e)
        {
            HandleTab(tabAttributes);
            tdLocationSaveCancelButtons.Visible = false;
        }

        protected void HandleTab(Panel showTab)
        {
            lblError.Text = string.Empty;
            string titleText;
            if (showTab.ClientID == tabOrderDelivery.ClientID)
            {
                titleText = "Order Delivery";
            }
            else if (showTab.ClientID == tabLocationEventAlertsEdit.ClientID)
            {
                titleText = "Alert Levels for {0}";
            }
            else
            {
                titleText = "Revenue Center";
            }


            string locationName = "";

            if (SelectedLocationId == null)
            {
                locationName = "Add New Revenue Center";
            }
            else
            {
                Common.API.Locations loc = Common.API.Locations.GetLocation(SelectedLocationId.ToString());
                locationName = string.Format("Edit {0}", loc.Name);
            }

            lblTitle.Text = string.Format("{0} - {1}", locationName, titleText);

            tabLocation.Visible = false;
            tabOrderDelivery.Visible = false;
            tabLocationGroups.Visible = false;
            tabLocationEventAlerts.Visible = false;
            tabLocationEventAlertsEdit.Visible = false;
            tabAttributes.Visible = false;
            tabUsers.Visible = false;
            tabSupport.Visible = false;
            tabMigrateUsers.Visible = false;
            tabLocationMaster.Visible = false;
            tabUpdates.Visible = false;
            tabSales.Visible = false;

            tdLocationSaveCancelButtons.Visible = true;

            showTab.Visible = true;
        }

        protected void btnUsers_Click(object sender, EventArgs e)
        {
            HandleTab(tabUsers);
            grdUsers.Rebind();
            tdLocationSaveCancelButtons.Visible = false;
        }
        protected void btnUpdates_Click(object sender, EventArgs e)
        {
            HandleTab(tabUpdates);            
            SetExclusionControls();

            // get the software version information
            Common.API.Locations location = new Common.API.Locations(SelectedLocationId.ToString());
            SoftwareUpdateManagement sum = new SoftwareUpdateManagement();
            LocationReleaseInfo info = sum.GetLocationReleaseInfo(location.CompanyIdentifier, location.LocationIdentifier, location.Theme.ThemeName);

            lblCurrentVersionValue.Text = "Not available";
            lblNextDeploymentValue.Text = "Not scheduled";
            if (info.CurrentProductName.Length > 0)
            {
                lblCurrentVersionValue.Text = $"{info.CurrentProductName} - {info.CurrentVersion}";
            }

            if (info.NextProductName.Length > 0)
            {
                lblNextDeploymentValue.Text = $"{info.NextProductName} - {info.NextVersion} on {info.NextDeploymentDate.ToLongDateString()}";
            }

            lblLocationUpdateExists.Visible = info.LocationUpdateExists;
        }

        protected void btnLocationMaster_Click(object sender, EventArgs e)
        {
            tdLocationSaveCancelButtons.Visible = false;
            HandleTab(tabLocationMaster);

            // Load LocationMaster dropdown - this is only for changing it, but also gets used to retrieve the Name of the current one
            ddlLocationMaster.DataSource = GetLocationMasters();
            ddlLocationMaster.DataTextField = "LocationMasterName";
            ddlLocationMaster.DataValueField = "LocationMasterId";
            ddlLocationMaster.DataBind();

            Common.API.Locations loc = new Common.API.Locations(SelectedLocationId.ToString());
            ddlLocationMaster.SelectedValue = loc.LocationMasterId;  // this accessor gets LocationMasterId from transaction db

            // See if the Location has any LocationMaster-related activity yet - Menu Items with an item class or any location inventory classes
            int itemClassCount = 1;
            int inventoryClassCount = 1;
            DataTable dt = LocationLocationMasterActivity(loc.LocationId);
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    //int itemClassCount = (int)dt.Rows[0]["MenuItemClassCount"];    // non-typed access
                    itemClassCount = dt.Rows[0].Field<int>("MenuItemClassCount");
                    inventoryClassCount = dt.Rows[0].Field<int>("InventoryClassCount");
                }
            }

            if (itemClassCount == 0 && inventoryClassCount == 0)
            {
                LabelLocationMasterNew.Visible = true;
                ddlLocationMaster.Visible = true;
                rgLocationMasterLocationListNew.Visible = true;
            }
            else
            {   // Show a message about why Location Master can't be changed
                LabelNoChange.Text = "* &nbsp;This Revenue Center has "
                    + (itemClassCount > 0 ? itemClassCount.ToString() + " Menu Items with a Category" : "")
                    + (itemClassCount > 0 && inventoryClassCount > 0 ? " and " : "")
                    + (inventoryClassCount > 0 ? inventoryClassCount.ToString() + " Inventory Classes defined" : "")
                    + ", so Revenue Center Master can't be changed&nbsp; *";
                LabelNoChange.Visible = true;
            }

            // Load Locations list below dropdown to change Location Master
            rgLocationMasterLocationListNew.DataSource = GetLocationMasterLocations(ddlLocationMaster.SelectedValue);
            rgLocationMasterLocationListNew.DataBind();

            // Save current Location Master & load Locations list below it
            if (ddlLocationMaster.SelectedItem == null)
            {
                LocationMasterName = "No Revenue Center Master is set.";
            }
            else
            {
                LocationMasterName = ddlLocationMaster.SelectedItem.Text;
            }
            rgLocationMasterLocationList.DataSource = GetLocationMasterLocations(loc.LocationMasterId);
            rgLocationMasterLocationList.DataBind();

            Page.DataBind();  // populate text for LabelLocationMasterCurrent
        }

        protected void btnSupport_Click(object sender, EventArgs e)
        {
            try
            {
                HandleTab(tabSupport);
                tdLocationSaveCancelButtons.Visible = true;

                if (base.SelectedCompany.SupportState != SupportStateType.Active)
                {
                    base.AddNotificationError(Resources.NotificationMessages.Location_CompanyNotSupported);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnLocationGroups_Click(object sender, EventArgs e)
        {
            HandleTab(tabLocationGroups);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            HandlePanel(pnlList);
        }

        #endregion


        #region theRest?
        // sequences correspond directly to a specific task
        // 0 - Email customer
        // 1 - Email every order
        // 2 - Start time
        // 3 - Method 1
        // 4 - Method 2
        // 5 - Delivery Failure
        private void PopulateOrderDelivery(DataTable deliveryTasks)
        {
            // Start Time
            PopulateStartTime(deliveryTasks);
            PopulateMethod1(deliveryTasks);
            PopulateMethod2(deliveryTasks);
            PopulateEveryEmail(deliveryTasks);
            PopulateDeliveryFailure(deliveryTasks);
        }

        private void PopulateStartTime(DataTable deliveryTasks)
        {

            ddTimeOfDay.Visible = false;
            txtPrepTime.Visible = false;
            lblPrepTime.Visible = false;
            rngPrepTime.Enabled = false;
            rfvPrepTime.Enabled = false;

            DataRowView startTimeTask = GetTask(deliveryTasks, 2);
            if (startTimeTask != null)
            {
                StartTime startTime = StartTime.TimeOfOrder;

                if ((int)startTimeTask["TimeOffset"] >= 10000)
                {
                    startTime = StartTime.TimeOfDay;
                    int timeOffset = (int)startTimeTask["TimeOffset"];

                    ddTimeOfDay.Visible = true;
                    FillTimeOfDay(ddTimeOfDay, timeOffset - 10000);
                }
                else if ((int)startTimeTask["TimeOffset"] != -1)
                {
                    startTime = StartTime.TimeOfFulfillment;
                    txtPrepTime.Visible = true;
                    txtPrepTime.Text = ((int)startTimeTask["TimeOffset"]).ToString();
                    lblPrepTime.Visible = true;
                    rngPrepTime.Enabled = true;
                    rfvPrepTime.Enabled = true;
                }

                ddStartTime.SelectedItem.Selected = false;
                ListItem startTimeItem = ddStartTime.Items.FindByValue(((int)startTime).ToString());
                startTimeItem.Selected = true;
            }
            else
            {
                ddStartTime.SelectedItem.Selected = false;
                ddStartTime.Items[0].Selected = true;
            }
        }

        private void PopulateMethod1(DataTable deliveryTask)
        {
            DataRowView method1Task = GetTask(deliveryTask, 3);
            if (method1Task != null)
            {
                DeliveryMethod method = (DeliveryMethod)method1Task["Method"];
                int timeOffset = (int)method1Task["TimeOffset"];
                if (method == DeliveryMethod.DirectFax)
                {
                    // get the offset from the next task
                    DataRowView nextTask = GetTask(deliveryTask, 4);
                    timeOffset = (int)nextTask["TimeOffset"];
                }

                ddMethod1.SelectedItem.Selected = false;
                // find the item to select
                ListItem item = ddMethod1.Items.FindByValue(((int)method).ToString());
                item.Selected = true;

                FillTimeoutDropDown(ddMethod1Timeout, method);
                ListItem timeout = ddMethod1Timeout.Items.FindByValue(timeOffset.ToString());
                timeout.Selected = true;
            }
            else
            {
                ddMethod1.SelectedItem.Selected = false;
                ddMethod1.Items[0].Selected = true;
                FillTimeoutDropDown(ddMethod1Timeout, (DeliveryMethod)int.Parse(ddMethod1.SelectedValue));
            }
        }

        private void PopulateMethod2(DataTable deliveryTask)
        {
            rfvSMSNumber.Enabled = false;

            DataRowView method2Task = GetTask(deliveryTask, 4);
            if (method2Task != null)
            {
                DeliveryMethod method = (DeliveryMethod)method2Task["Method"];

                if (method == DeliveryMethod.SMS)
                {
                    lblSMSNumber.Visible = true;

                    txtLocationSMSAreaCode.Visible = true;
                    txtLocationSMSPrefix.Visible = true;
                    txtLocationSMSNumber.Visible = true;

                    string smsNumber;

                    smsNumber = (string)method2Task["Recipient"];

                    // Parse out the Fax number parts if there is enough data
                    if (smsNumber.Length >= 3)
                    {
                        txtLocationSMSAreaCode.Text = smsNumber.Substring(0, 3);
                    }
                    else
                    {
                        txtLocationSMSAreaCode.Text = string.Empty;
                    }

                    if (smsNumber.Length >= 6)
                    {
                        txtLocationSMSPrefix.Text = smsNumber.Substring(3, 3);
                    }
                    else
                    {
                        txtLocationSMSPrefix.Text = string.Empty;
                    }

                    if (smsNumber.Length >= 10)
                    {
                        txtLocationSMSNumber.Text = smsNumber.Substring(6);
                    }
                    else
                    {
                        txtLocationSMSNumber.Text = string.Empty;
                    }


                    rfvSMSNumber.Enabled = true;
                }

                txtLocationSMSAreaCode.Focus();

                // set method
                ddMethod2.SelectedItem.Selected = false;
                ListItem item = ddMethod2.Items.FindByValue(((int)method).ToString());
                item.Selected = true;

                // set method timeout
                FillTimeoutDropDown(ddMethod2Timeout, method);
                // get the offset from the next task
                DataRowView nextTask = GetTask(deliveryTask, 5);
                int timeOffset = (int)nextTask["TimeOffset"];
                ListItem timeout = ddMethod2Timeout.Items.FindByValue(timeOffset.ToString());
                timeout.Selected = true;
            }
            else
            {
                ddMethod2.SelectedItem.Selected = false;
                ddMethod2.Items[0].Selected = true;
                FillTimeoutDropDown(ddMethod2Timeout, (DeliveryMethod)int.Parse(ddMethod2.SelectedValue));
                lblSMSNumber.Visible = false;

                txtLocationSMSAreaCode.Visible = false;
                txtLocationSMSPrefix.Visible = false;
                txtLocationSMSNumber.Visible = false;

                txtLocationSMSAreaCode.Text = string.Empty;
                txtLocationSMSPrefix.Text = string.Empty;
                txtLocationSMSNumber.Text = string.Empty;
            }
        }

        private void PopulateEveryEmail(DataTable deliveryTask)
        {
            DataRowView everyEmailTask = GetTask(deliveryTask, 1);
            if (everyEmailTask != null)
            {
                DeliveryMethod method = (DeliveryMethod)everyEmailTask["Method"];
                chkEveryOrder.Checked = (method == DeliveryMethod.Email);
                txtEveryOrder.Text = (method == DeliveryMethod.Email) ? (string)everyEmailTask["Recipient"] : "";
                rfvEveryOrder.Enabled = (method == DeliveryMethod.SMS);
            }
            else
            {
                chkEveryOrder.Checked = false;
                txtEveryOrder.Text = "";
                rfvEveryOrder.Enabled = false;
            }
        }

        private void PopulateDeliveryFailure(DataTable deliveryTask)
        {
            DataRowView failureTask = GetTask(deliveryTask, 5);
            if (failureTask != null)
            {
                DeliveryMethod method = (DeliveryMethod)failureTask["Method"];
                chkFailure.Checked = (method == DeliveryMethod.DeliveryFailure);
                txtFailureEmail.Text = (method == DeliveryMethod.DeliveryFailure) ? (string)failureTask["Recipient"] : ConfigurationManager.AppSettings["nextepAlertEmail"];
            }
            else
            {
                chkFailure.Checked = true;
                txtFailureEmail.Text = ConfigurationManager.AppSettings["nextepAlertEmail"];
            }
        }

        private DataRowView GetTask(DataTable deliveryTask, int seqeunce)
        {
            DataView dv = deliveryTask.DefaultView;
            dv.RowFilter = string.Format("Sequence = {0}", seqeunce);
            return (dv.Count == 1) ? dv[0] : null;
        }

        private void UpdateSupportHold(Common.API.Locations location)
        {
            location.SendSaveLocationCommand(location.CompanyIdentifier);
        }

        private DataTable BuildDeliveryTasks(string fax1, string fax2)
        {
            // build and populate a DataTable to hold the delivery tasks
            DataTable tasks = new DataTable("Tasks");
            tasks.Columns.Add(new DataColumn("Method", typeof(int)));
            tasks.Columns.Add(new DataColumn("TimeOffset", typeof(int)));
            tasks.Columns.Add(new DataColumn("Recipient", typeof(string)));
            tasks.Columns.Add(new DataColumn("Sequence", typeof(int)));

            // emailing customer is a required tasks that the user cannot disable
            DataRow emailCustomer = tasks.NewRow();
            emailCustomer["Method"] = (int)DeliveryMethod.Email;
            emailCustomer["TimeOffset"] = -1;
            emailCustomer["Recipient"] = "CUSTOMER";
            emailCustomer["Sequence"] = 0;
            tasks.Rows.Add(emailCustomer);

            // email every order
            DataRow emailStore = tasks.NewRow();
            emailStore["Method"] = (chkEveryOrder.Checked) ? (int)DeliveryMethod.Email : (int)DeliveryMethod.NotSet;
            emailStore["TimeOffset"] = -1;
            emailStore["Recipient"] = txtEveryOrder.Text;
            emailStore["Sequence"] = 1;
            tasks.Rows.Add(emailStore);

            // start time
            DataRow startTimeTask = tasks.NewRow();
            StartTime startTime = (StartTime)int.Parse(ddStartTime.SelectedValue);
            int offset = -1;
            if (startTime == StartTime.TimeOfFulfillment)
            {
                offset = int.Parse(txtPrepTime.Text);
            }
            else if (startTime == StartTime.TimeOfDay)
            {
                // add 10000 to the time of day; midnight is 10000
                offset = int.Parse(ddTimeOfDay.SelectedValue) + 10000;
            }

            startTimeTask["Method"] = (int)DeliveryMethod.StartTime;
            startTimeTask["TimeOffset"] = offset;
            startTimeTask["Recipient"] = "";
            startTimeTask["Sequence"] = 2;
            tasks.Rows.Add(startTimeTask);

            // method 1
            DataRow method1Task = tasks.NewRow();
            DeliveryMethod method1 = (DeliveryMethod)int.Parse(ddMethod1.SelectedValue);
            int method1Offset = int.Parse(ddMethod1Timeout.SelectedValue);
            method1Task["Method"] = (int)method1;
            method1Task["TimeOffset"] = (method1 == DeliveryMethod.DirectFax) ? 0 : method1Offset;
            method1Task["Recipient"] = (method1 == DeliveryMethod.DirectFax) ? PrependCountryCode(fax1) : "";
            method1Task["Sequence"] = 3;
            tasks.Rows.Add(method1Task);

            // method 2
            DataRow method2Task = tasks.NewRow();
            DeliveryMethod method2 = (DeliveryMethod)int.Parse(ddMethod2.SelectedValue);
            int method2Offset = int.Parse(ddMethod2Timeout.SelectedValue);
            string receipient = "";
            if (method2 == DeliveryMethod.DirectFax)
            {
                receipient = (method1 == DeliveryMethod.DirectFax) ? PrependCountryCode(fax2) : PrependCountryCode(fax1);
            }
            else // method - SMS
            {
                receipient = Common.API.Locations.ScrubPhoneNumber(txtLocationSMSAreaCode.Text + txtLocationSMSPrefix.Text + txtLocationSMSNumber.Text);
            }
            method2Task["Method"] = (int)method2;
            method2Task["TimeOffset"] = (method1 == DeliveryMethod.DirectFax) ? method1Offset : 0;
            method2Task["Recipient"] = receipient;
            method2Task["Sequence"] = 4;
            tasks.Rows.Add(method2Task);

            // delivery failure
            DataRow failureTask = tasks.NewRow();
            failureTask["Method"] = (chkFailure.Checked) ? (int)DeliveryMethod.DeliveryFailure : (int)DeliveryMethod.NotSet;
            failureTask["TimeOffset"] = method2Offset;
            failureTask["Recipient"] = (txtFailureEmail.Text.Length > 0) ? txtFailureEmail.Text : ConfigurationManager.AppSettings["nextepAlertEmail"];
            failureTask["Sequence"] = 5;
            tasks.Rows.Add(failureTask);

            return tasks;


        }

        private string PrependCountryCode(string number)
        {
            if (!number.StartsWith("1"))
            {
                number = string.Format("1{0}", number);
            }
            return number;
        }

        private string GetSearchFilter()
        {

            string searchFilter = txtSearch.Text.Replace("'", "''");
            string filterString = "(Name Like '%" + searchFilter + "%' OR LocationIdentifier Like '%" + searchFilter + "%')";
            switch (ddlSearchFilter.SelectedIndex)
            {
                case 0:
                    filterString = filterString + " AND IsApproved = 1";
                    break;
                case 1:
                    filterString = filterString + " AND IsApproved = 1 AND IsServiceHold = 1";
                    break;
                case 2:
                    filterString = filterString + " AND IsApproved = 1 AND IsSupportHold = 1";
                    break;
                case 3:
                    filterString = filterString + " AND IsApproved = 1 AND IsFutureArchive = 1";
                    break;
                case 4:
                    filterString = filterString + " AND IsApproved = 0";
                    break;
            }

            return filterString;
        }

        protected void ddStartTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddStartTime = (DropDownList)sender;
            ListItem selected = ddStartTime.SelectedItem;
            StartTime startTime = (StartTime)int.Parse(selected.Value);

            txtPrepTime.Visible = false;
            ddTimeOfDay.Visible = false;
            lblPrepTime.Visible = false;
            rngPrepTime.Enabled = false;
            rfvPrepTime.Enabled = false;
            switch (startTime)
            {
                case StartTime.TimeOfFulfillment:
                    {
                        txtPrepTime.Visible = true;
                        lblPrepTime.Visible = true;
                        rngPrepTime.Enabled = true;
                        rfvPrepTime.Enabled = true;
                        break;
                    }
                case StartTime.TimeOfDay:
                    {
                        ddTimeOfDay.Visible = true;
                        FillTimeOfDay(ddTimeOfDay, 800);
                        break;
                    }
            }
        }

        private void FillTimeOfDay(DropDownList ddTimeOfDay, int selectedTime)
        {
            DateTime tod = new DateTime(0);

            ddTimeOfDay.Items.Clear();
            for (int i = 0; i < 48; i++)
            {
                ListItem timeItem = new ListItem(tod.ToShortTimeString(), tod.ToString("HHmm"));
                timeItem.Selected = (tod.ToString("HHmm") == (selectedTime.ToString("000#")));
                ddTimeOfDay.Items.Add(timeItem);
                tod = tod.AddMinutes(30);
            }
        }

        protected void ddMethod1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillTimeoutDropDown(ddMethod1Timeout, (DeliveryMethod)int.Parse(ddMethod1.SelectedValue));
        }

        protected void ddMethod2_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillTimeoutDropDown(ddMethod2Timeout, (DeliveryMethod)int.Parse(ddMethod2.SelectedValue));

            bool enableSMS = (((DeliveryMethod)int.Parse(ddMethod2.SelectedValue)) == DeliveryMethod.SMS);
            lblSMSNumber.Visible = enableSMS;
            txtLocationSMSAreaCode.Visible = enableSMS;
            txtLocationSMSPrefix.Visible = enableSMS;
            txtLocationSMSNumber.Visible = enableSMS;
            rfvSMSNumber.Enabled = enableSMS;
        }

        private void FillTimeoutDropDown(DropDownList timeout, DeliveryMethod method)
        {
            int start = 5;
            int stop = 30;

            if (method == DeliveryMethod.DirectFax)
            {
                start = 10;
            }
            else if (method == DeliveryMethod.SMS)
            {
                start = 0;
                stop = 0;
            }

            timeout.Items.Clear();
            for (int i = start; i <= stop; i++)
            {
                timeout.Items.Add(i.ToString());
            }
        }

        protected void chkEveryOrder_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkEveryOrder = (CheckBox)sender;
            if (chkEveryOrder.Checked)
            {
                rfvEveryOrder.Enabled = true;
            }
            else
            {
                rfvEveryOrder.Enabled = false;
            }
        }


        private void HandleSupportView()
        {
            Common.API.SupportStateType state = (Common.API.SupportStateType)Enum.Parse(typeof(Common.API.SupportStateType), ddlSupportState.SelectedValue, true);
            NEXTEP.Common.Enumerations.SoftwareLicenseType lic = (NEXTEP.Common.Enumerations.SoftwareLicenseType)Enum.Parse(typeof(NEXTEP.Common.Enumerations.SoftwareLicenseType), ddlSoftwareLicense.SelectedValue, true);

            divActive.Style[HtmlTextWriterStyle.Display] = "none";
            divSubSupportHold.Style[HtmlTextWriterStyle.Display] = "none";
            divSubArchive.Style[HtmlTextWriterStyle.Display] = "none";
            divPurSupportHold.Style[HtmlTextWriterStyle.Display] = "none";
            divPurArchive.Style[HtmlTextWriterStyle.Display] = "none";

            if (state == SupportStateType.Active)
            {
                divActive.Style[HtmlTextWriterStyle.Display] = "inline";
            }
            else if (state == SupportStateType.ServiceHold)
            {
                divServiceHold.Style[HtmlTextWriterStyle.Display] = "inline";
            }
            else if (state == SupportStateType.SupportHold)
            {
                if (lic == NEXTEP.Common.Enumerations.SoftwareLicenseType.Subscription)
                {
                    divSubSupportHold.Style[HtmlTextWriterStyle.Display] = "inline";
                }
                else
                {
                    divPurSupportHold.Style[HtmlTextWriterStyle.Display] = "inline";
                }
            }
            else if (state == SupportStateType.FutureArchive)
            {
                divFutureArchive.Style[HtmlTextWriterStyle.Display] = "inline";
            }
            else
            {
                if (lic == NEXTEP.Common.Enumerations.SoftwareLicenseType.Subscription)
                {
                    divSubArchive.Style[HtmlTextWriterStyle.Display] = "inline";
                }
                else
                {
                    divPurArchive.Style[HtmlTextWriterStyle.Display] = "inline";
                }
            }

            if (lic == NEXTEP.Common.Enumerations.SoftwareLicenseType.Subscription)
            {
                grdSOW.Columns[6].Display = true;
            }
            else
            {
                grdSOW.Columns[6].Display = false;
            }
        }

        protected void btnLocationEventAlerts_Click(object sender, EventArgs e)
        {
            HandleTab(tabLocationEventAlerts);
            tdLocationSaveCancelButtons.Visible = false;
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            btnAddAlertLevel.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
            btnAddLocation.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
            btnLocationSave.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
            chkLocationEventsOK.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
            btnAddGroup.Enabled = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);

            btnSales.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_LocationSales) != NEXTEP.Gateway.Common.Enumerations.PermissionRights.None);
            grdSOW.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_LocationServiceAgreement) != NEXTEP.Gateway.Common.Enumerations.PermissionRights.None);
        }

        protected DataTable StatementsOfWork
        {
            get
            {
                return (DataTable)ViewState["sows"];
            }
            set
            {
                ViewState["sows"] = value;
            }
        }

        protected void grdSOW_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {

                if (grdSOW.EditItems.Count > 0 && e.CommandName == "InitInsert")
                {
                    e.Canceled = true;
                }
                else if (e.CommandName == "RemovePayment")
                {
                    StatementsOfWork.Rows[e.Item.ItemIndex].BeginEdit();
                    StatementsOfWork.Rows[e.Item.ItemIndex]["PaidDate"] = DBNull.Value;
                    StatementsOfWork.Rows[e.Item.ItemIndex].EndEdit();
                    grdSOW.Rebind();
                    UpdateDiryBit();
                }
                else if (e.CommandName == "AddPayment")
                {
                    StatementsOfWork.Rows[e.Item.ItemIndex].BeginEdit();
                    StatementsOfWork.Rows[e.Item.ItemIndex]["PaidDate"] = DateTime.Now;
                    StatementsOfWork.Rows[e.Item.ItemIndex].EndEdit();
                    grdSOW.Rebind();
                    UpdateDiryBit();
                }
                else if (e.CommandName == "RenewSOW")
                {
                    // collect the existing SOW information to use when creating a new copied SOW 
                    DateTime? nextDeliveryDate = null;
                    DateTime? nextSoftwareExpirationDate = null;
                    DateTime? nextHardwareExpirationDate = null;
                    int softwareSubscriptionTerm = 0;
                    int hardwareMaintenanceTerm = 0;
                    string nextHardwareMaintenanceFee = null;

                    softwareSubscriptionTerm = Convert.ToInt16(StatementsOfWork.Rows[e.Item.ItemIndex]["SoftwareSubscriptionTerm"]);
                    hardwareMaintenanceTerm = Convert.ToInt16(StatementsOfWork.Rows[e.Item.ItemIndex]["HardwareMaintenanceTerm"]);

                    // if the dates are not null in the original SOW
                    if (StatementsOfWork.Rows[e.Item.ItemIndex]["DeliveryDate"] != DBNull.Value && StatementsOfWork.Rows[e.Item.ItemIndex]["SoftwareExpirationDate"] != DBNull.Value)
                    {
                        // if the dates in the SOW being renewed are from prior years
                        if (Convert.ToDateTime(StatementsOfWork.Rows[e.Item.ItemIndex]["DeliveryDate"]).Year < DateTime.Now.Year)
                        {
                            // collect the original dates
                            DateTime currDeliveryDate = Convert.ToDateTime(StatementsOfWork.Rows[e.Item.ItemIndex]["DeliveryDate"]);
                            DateTime currSoftwareExpirationDate = Convert.ToDateTime(StatementsOfWork.Rows[e.Item.ItemIndex]["SoftwareExpirationDate"]);

                            // update the year in the dates to the current year. the software expiration date will be increased by the term
                            nextDeliveryDate = new DateTime((int)DateTime.Now.Year, currDeliveryDate.Month, currDeliveryDate.Day);
                            nextSoftwareExpirationDate = new DateTime((int)DateTime.Now.Year, currSoftwareExpirationDate.Month, currSoftwareExpirationDate.Day).AddMonths(softwareSubscriptionTerm);
                        }
                        else
                        {
                            nextDeliveryDate = Convert.ToDateTime(StatementsOfWork.Rows[e.Item.ItemIndex]["DeliveryDate"]).AddMonths(softwareSubscriptionTerm);
                            nextSoftwareExpirationDate = Convert.ToDateTime(StatementsOfWork.Rows[e.Item.ItemIndex]["SoftwareExpirationDate"]).AddMonths(softwareSubscriptionTerm);
                        }
                    }

                    // if the hardware subscription exists and has expired or expires in less than a year from the current date
                    if (StatementsOfWork.Rows[e.Item.ItemIndex]["HardwareExpirationDate"] != DBNull.Value
                        && Convert.ToDateTime(StatementsOfWork.Rows[e.Item.ItemIndex]["HardwareExpirationDate"].ToString()).Date < DateTime.Now.AddYears(1).Date)
                    {
                        DateTime currHardwareExpirationDate = Convert.ToDateTime(StatementsOfWork.Rows[e.Item.ItemIndex]["HardwareExpirationDate"]);
                        // if the expiration date is greater than a year expired
                        if (Convert.ToDateTime(StatementsOfWork.Rows[e.Item.ItemIndex]["HardwareExpirationDate"]).Year < DateTime.Now.AddYears(-1).Year)
                        {
                            // reset to last year, then add the term
                            nextHardwareExpirationDate = new DateTime((int)DateTime.Now.Year, currHardwareExpirationDate.Month, 
                                currHardwareExpirationDate.Day).AddYears(-1).AddMonths(hardwareMaintenanceTerm);
                        }
                        else
                        {
                            // increment by term
                            nextHardwareExpirationDate = Convert.ToDateTime(StatementsOfWork.Rows[e.Item.ItemIndex]["HardwareExpirationDate"]).AddMonths(hardwareMaintenanceTerm);
                        }
                        nextHardwareMaintenanceFee = StatementsOfWork.Rows[e.Item.ItemIndex]["HardwareMaintenanceFee"].ToString();
                    }

                    // create the new SOW without setting the PaidDate. This will be handled manually.
                    StatementsOfWork.Rows.Add(StatementsOfWork.Rows[e.Item.ItemIndex]["StatementOfWork"],
                        nextDeliveryDate,
                        nextSoftwareExpirationDate,
                        nextHardwareExpirationDate,
                        StatementsOfWork.Rows[e.Item.ItemIndex]["MynextepFee"],
                        StatementsOfWork.Rows[e.Item.ItemIndex]["SoftwareSubscriptionFee"],
                        StatementsOfWork.Rows[e.Item.ItemIndex]["OnlineOrderingFee"],
                        StatementsOfWork.Rows[e.Item.ItemIndex]["SoftwareMaintenanceFee"],
                        nextHardwareMaintenanceFee,
                        StatementsOfWork.Rows[e.Item.ItemIndex]["MynextepTerm"],
                        StatementsOfWork.Rows[e.Item.ItemIndex]["SoftwareSubscriptionTerm"],
                        StatementsOfWork.Rows[e.Item.ItemIndex]["OnlineOrderingTerm"],
                        StatementsOfWork.Rows[e.Item.ItemIndex]["SoftwareMaintenanceTerm"],
                        StatementsOfWork.Rows[e.Item.ItemIndex]["HardwareMaintenanceTerm"],
                        StatementsOfWork.Rows[e.Item.ItemIndex]["Notes"],
                        StatementsOfWork.Rows[e.Item.ItemIndex]["IsSoftwareExempt"],
                        DBNull.Value,
                        StatementsOfWork.Rows[e.Item.ItemIndex]["Total"]);

                    grdSOW.Rebind();
                    UpdateDiryBit();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

        }

        protected void grdSOW_CancelCommand(object sender, GridCommandEventArgs e)
        {

        }

        protected void grdSOW_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                int row = e.Item.ItemIndex;

                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                LocationStatementOfWork userControl = (LocationStatementOfWork)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                string error = userControl.GetValidationError();
                if (error.Length > 0)
                {
                    base.AddNotificationError(error);
                    e.Canceled = true;
                    return;
                }

                Common.API.LocationStatementOfWork sow = userControl.GetSOW();
                if (sow == null)
                {
                    e.Canceled = true;
                    return;
                }

                StatementsOfWork.Rows[row].BeginEdit();
                StatementsOfWork.Rows[row]["StatementOfWork"] = sow.StatementOfWork;

                if (sow.DeliveryDate == null)
                {
                    StatementsOfWork.Rows[row]["DeliveryDate"] = DBNull.Value;
                }
                else
                {
                    StatementsOfWork.Rows[row]["DeliveryDate"] = sow.DeliveryDate;
                }


                if (sow.SoftwareExpirationDate == null)
                {
                    StatementsOfWork.Rows[row]["SoftwareExpirationDate"] = DBNull.Value;
                }
                else
                {
                    StatementsOfWork.Rows[row]["SoftwareExpirationDate"] = sow.SoftwareExpirationDate;
                }


                if (sow.HardwareExpirationDate == null)
                {
                    StatementsOfWork.Rows[row]["HardwareExpirationDate"] = DBNull.Value;
                }
                else
                {
                    StatementsOfWork.Rows[row]["HardwareExpirationDate"] = sow.HardwareExpirationDate;
                }

                if (sow.MynextepFee == null)
                {
                    StatementsOfWork.Rows[row]["MynextepFee"] = DBNull.Value; ;
                }
                else
                {
                    StatementsOfWork.Rows[row]["MynextepFee"] = sow.MynextepFee;
                }

                if (sow.SoftwareSubscriptionFee == null)
                {
                    StatementsOfWork.Rows[row]["SoftwareSubscriptionFee"] = DBNull.Value; ;
                }
                else
                {
                    StatementsOfWork.Rows[row]["SoftwareSubscriptionFee"] = sow.SoftwareSubscriptionFee;
                }

                if (sow.OnlineOrderingFee == null)
                {
                    StatementsOfWork.Rows[row]["OnlineOrderingFee"] = DBNull.Value; ;
                }
                else
                {
                    StatementsOfWork.Rows[row]["OnlineOrderingFee"] = sow.OnlineOrderingFee;
                }

                if (sow.SoftwareMaintenanceFee == null)
                {
                    StatementsOfWork.Rows[row]["SoftwareMaintenanceFee"] = DBNull.Value; ;
                }
                else
                {
                    StatementsOfWork.Rows[row]["SoftwareMaintenanceFee"] = sow.SoftwareMaintenanceFee;
                }

                if (sow.HardwareMaintenanceFee == null)
                {
                    StatementsOfWork.Rows[row]["HardwareMaintenanceFee"] = DBNull.Value; ;
                }
                else
                {
                    StatementsOfWork.Rows[row]["HardwareMaintenanceFee"] = sow.HardwareMaintenanceFee;
                }


                StatementsOfWork.Rows[row]["MynextepTerm"] = sow.MynextepTerm;
                StatementsOfWork.Rows[row]["SoftwareSubscriptionTerm"] = sow.SoftwareSubscriptionTerm;
                StatementsOfWork.Rows[row]["OnlineOrderingTerm"] = sow.OnlineOrderingTerm;
                StatementsOfWork.Rows[row]["SoftwareMaintenanceTerm"] = sow.SoftwareMaintenanceTerm;
                StatementsOfWork.Rows[row]["HardwareMaintenanceTerm"] = sow.HardwareMaintenanceTerm;

                StatementsOfWork.Rows[row]["Notes"] = sow.Notes;
                StatementsOfWork.Rows[row]["IsSoftwareExempt"] = sow.IsSoftwareExempt;


                StatementsOfWork.Rows[row]["Total"] = sow.Total;

                StatementsOfWork.Rows[row].EndEdit();

                UpdateDiryBit();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void grdSOW_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                LocationStatementOfWork userControl = (LocationStatementOfWork)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                string error = userControl.GetValidationError();
                if (error.Length > 0)
                {
                    base.AddNotificationError(error);
                    e.Canceled = true;
                    return;
                }

                Common.API.LocationStatementOfWork sow = userControl.GetSOW();
                if (sow == null)
                {
                    e.Canceled = true;
                    return;
                }

                StatementsOfWork.Rows.Add(sow.StatementOfWork, sow.DeliveryDate, sow.SoftwareExpirationDate,
                                            sow.HardwareExpirationDate, sow.MynextepFee,
                                            sow.SoftwareSubscriptionFee, sow.OnlineOrderingFee,
                                            sow.SoftwareMaintenanceFee, sow.HardwareMaintenanceFee,
                                            sow.MynextepTerm, sow.SoftwareSubscriptionTerm, sow.OnlineOrderingTerm
                                            , sow.SoftwareMaintenanceTerm, sow.HardwareMaintenanceTerm, sow.Notes, sow.IsSoftwareExempt, sow.PaidDate,
                                            sow.Total);

                UpdateDiryBit();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }


        protected void grdSOW_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                int row = e.Item.ItemIndex;
                if (StatementsOfWork.Rows.Count > row)
                {
                    StatementsOfWork.Rows.RemoveAt(row);
                }

                UpdateDiryBit();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void grdSOW_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                grdSOW.DataSource = StatementsOfWork;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

        }

        protected void grdSOW_ItemCreated(object sender, GridItemEventArgs e)
        {

        }

        protected void grdSOW_ItemDeleted(object sender, GridDeletedEventArgs e)
        {

        }

        protected void swDate_DataBinding(object sender, EventArgs e)
        {

        }

        private void UpdateDiryBit()
        {
            AddNotificationMsg(Resources.NotificationMessages.Location_SOW_PendingChanges_Header, Resources.NotificationMessages.Location_SOW_PendingChanges);
            btnLocationCancel.OnClientClick = "return confirm('" + Resources.NotificationMessages.Location_SOW_ConfirmLeave + "');";
        }

        public bool IsSubscription
        {
            get
            {
                try
                {

                    NEXTEP.Common.Enumerations.SoftwareLicenseType lic = (NEXTEP.Common.Enumerations.SoftwareLicenseType)Enum.Parse(typeof(NEXTEP.Common.Enumerations.SoftwareLicenseType), ddlSoftwareLicense.SelectedValue, true);
                    return (lic == SoftwareLicenseType.Subscription);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                    return true;
                }
            }
        }

        protected void grdSOW_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item.ItemType == GridItemType.Item ||
                    e.Item.ItemType == GridItemType.AlternatingItem)
                {
                    LinkButton lb = (LinkButton)e.Item.FindControl("lnkRenewSOW");

                    DataRow dr = StatementsOfWork.Rows[e.Item.DataSetIndex];
                    DateTime deliveryDate = DateTime.MinValue;
                    DateTime softwareDate = DateTime.MinValue;
                    DateTime hardwareDate = DateTime.MinValue;
                    DateTime paidDate = DateTime.MinValue;

                    if (dr["DeliveryDate"] != DBNull.Value && dr["DeliveryDate"] != null)
                    {
                        deliveryDate = DateTime.Parse(dr["DeliveryDate"].ToString());
                    }

                    if (dr["SoftwareExpirationDate"] != DBNull.Value && dr["SoftwareExpirationDate"] != null)
                    {
                        softwareDate = DateTime.Parse(dr["SoftwareExpirationDate"].ToString());
                    }

                    if (dr["HardwareExpirationDate"] != DBNull.Value && dr["HardwareExpirationDate"] != null)
                    {
                        hardwareDate = DateTime.Parse(dr["HardwareExpirationDate"].ToString());
                    }

                    if (dr["PaidDate"] != DBNull.Value && dr["PaidDate"] != null)
                    {
                        paidDate = DateTime.Parse(dr["PaidDate"].ToString());
                    }

                    // hide the link if the SOW is expired or not being delivered(Effective) at a later date
                    if (softwareDate < DateTime.Now && hardwareDate < DateTime.Now && paidDate > DateTime.MinValue)
                    {
                        e.Item.BackColor = System.Drawing.Color.FromArgb(170, 170, 170);
                        lb.Visible = false;
                    }
                    else if (deliveryDate > DateTime.Now)
                    {
                        lb.Visible = false;
                    }
                }
                else if (e.Item.ItemType == GridItemType.Footer)
                {
                    GridFooterItem footerItem = (GridFooterItem)e.Item;

                    decimal ooFee = 0;
                    decimal mynextepFee = 0;
                    decimal hardwareFee = 0;
                    decimal softwareSubFee = 0;
                    decimal softwareMaintFee = 0;
                    decimal total = 0m;

                    foreach (DataRow dr in StatementsOfWork.Rows)
                    {
                        Common.API.LocationStatementOfWork lsow = new Common.API.LocationStatementOfWork(dr);

                        DateTime softwareDate = DateTime.MinValue;
                        DateTime hardwareDate = DateTime.MinValue;
                        DateTime paidDate = DateTime.MinValue;

                        if (lsow.SoftwareExpirationDate != null)
                        {
                            softwareDate = lsow.SoftwareExpirationDate.Value;
                        }

                        if (lsow.HardwareExpirationDate != null)
                        {
                            hardwareDate = lsow.HardwareExpirationDate.Value;
                        }

                        if (lsow.PaidDate != null)
                        {
                            paidDate = lsow.PaidDate.Value;
                        }

                        if (softwareDate < DateTime.Now && hardwareDate < DateTime.Now && paidDate > DateTime.MinValue)
                        {
                            continue; //skip
                        }

                        if (lsow.OnlineOrderingFee != null) ooFee += lsow.OnlineOrderingFee.Value;
                        if (lsow.MynextepFee != null) mynextepFee += lsow.MynextepFee.Value;
                        if (lsow.HardwareMaintenanceFee != null) hardwareFee += lsow.HardwareMaintenanceFee.Value;
                        if (lsow.SoftwareSubscriptionFee != null) softwareSubFee += lsow.SoftwareSubscriptionFee.Value;
                        if (lsow.SoftwareMaintenanceFee != null) softwareMaintFee += lsow.SoftwareMaintenanceFee.Value;

                        total += lsow.Total;
                    }

                    footerItem["Total"].Text = "$" + total.ToString("#,##0");
                    footerItem["OnlineOrderingFee"].Text = "$" + ooFee.ToString("#,##0");
                    footerItem["MynextepFee"].Text = "$" + mynextepFee.ToString("#,##0");
                    footerItem["HardwareMaintenanceFee"].Text = "$" + hardwareFee.ToString("#,##0");
                    footerItem["SoftwareSubscriptionFee"].Text = "$" + softwareSubFee.ToString("#,##0");
                    footerItem["SoftwareMaintenanceFee"].Text = "$" + softwareMaintFee.ToString("#,##0");
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        #endregion

        protected void ddlLocationMaster_SelectedIndexChanged(object sender, EventArgs e)
        {
            rgLocationMasterLocationListNew.DataSource = GetLocationMasterLocations(ddlLocationMaster.SelectedValue);
            rgLocationMasterLocationListNew.DataBind();
        }

        // Returns a one-row result set with a count of MenuItemClassCount and InventoryClassCount for the Location
        private DataTable LocationLocationMasterActivity(string locationId)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnection(SelectedCompany.CompanyId);
            DataSet ds = null;
            DataTable dt = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Location_LocationMasterActivity", prm);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return dt;
        }

        // Used to populate the Location Master dropdown
        private DataSet GetLocationMasters()
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnection(SelectedCompany.CompanyId);
            DataSet ds = null;
            try
            {
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMaster_Get");
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return ds;
        }

        // Used to populate the Location list for the currently selected LocationMaster
        private DataSet GetLocationMasterLocations(string locationMasterId)
        {
            SqlConnection sqlConn = NEXTEP.Gateway.Common.Utilities.Database.GetTransDBSqlConnection(SelectedCompany.CompanyId);

            DataSet ds = null;
            if (sqlConn != null)
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@LocationMasterId", SqlDbType.UniqueIdentifier);
                    if (String.IsNullOrEmpty(locationMasterId))
                    {
                        prm[0].Value = DBNull.Value;
                    }
                    else
                    {
                        prm[0].Value = new Guid(locationMasterId);
                    }

                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationMaster_GetAllLocations", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    sqlConn.Close();
                }
            }

            return ds;
        }

        #region Location SALES table logic

        protected void grdSales_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                if (btnSales.Visible && SelectedLocationId != null)
                {
                    grdSales.DataSource = Common.API.Location.LocationProject.GetProjects(SelectedLocationId.ToString());
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void grdSales_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                LocationProjectEdit userControl = null;
                if (e.Item is GridDataItem)
                {
                    userControl = (LocationProjectEdit)((GridDataItem)e.Item).EditFormItem.FindControl(GridEditFormItem.EditFormUserControlID);
                }
                else
                {
                    userControl = (LocationProjectEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);
                }

                if (userControl.LocationProjectId != null)
                {
                    Common.API.Location.LocationProject.Delete(userControl.LocationProjectId.Value);
                }

                grdSales.Rebind();
                e.Item.Edit = false;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void grdSales_InsertCommand(object sender, GridCommandEventArgs e)
        {
            SaveProject(e);
        }

        protected void grdSales_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            SaveProject(e);
        }

        private void SaveProject(GridCommandEventArgs e)
        {
            try
            {
                if (this.IsReadOnly)
                {
                    e.Canceled = true;
                    return;
                }
                GridEditableItem editedItem = e.Item as GridEditableItem;
                LocationProjectEdit userControl = (LocationProjectEdit)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

                string error = userControl.GetValidationError();
                if (error.Length > 0)
                {
                    base.AddNotificationError(error);
                    e.Canceled = true;
                    return;
                }

                userControl.Save(SelectedLocationId);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void grdSales_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (grdSales.EditItems.Count > 0 && e.CommandName == "InitInsert")
                {
                    e.Canceled = true;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void btnSales_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_LocationSales) == Common.Enumerations.PermissionRights.None)
                {
                    //sanity
                    btnSales.Visible = false;
                    tabSales.Visible = false;
                }
                else
                {
                    bool saved = true;
                    if (SelectedLocationId == null)
                    {
                        saved = SaveLocation(false);
                    }


                    if (saved)
                    {
                        grdSales.Rebind(); //always bind on show.
                        HandleTab(tabSales);
                        tdLocationSaveCancelButtons.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        #endregion

        private List<TimeData> GetTimeList()
        {
            List<TimeData> timeDataList = new List<TimeData>();

            int hh = 12;
            int mm = 0;
            string halfOfTheDay = " AM";
            const string separator = ":";
            for (int th = 0; th < 24; th++)
            {
                string shownHour = hh.ToString();
                string valueHour = th.ToString();
                if (shownHour.Length == 1) shownHour = " " + shownHour;
                if (valueHour.Length == 1) valueHour = "0" + valueHour;
                for (int u = 0; u < 4; u++)
                {
                    string shownMins = u == 0 ? "0" + mm.ToString() : mm.ToString();
                    string shownTime = shownHour + separator + shownMins + halfOfTheDay;
                    string valueTime = valueHour + separator + shownMins + separator + "00";
                    TimeData timeData = new TimeData();
                    timeData.shownTime = shownTime;
                    timeData.valueTime = valueTime;
                    timeDataList.Add(timeData);
                    mm += 15;
                }
                if (th == 11) halfOfTheDay = " PM";
                hh = hh == 12 ? 1 : ++hh;
                mm = 0;
            }
            return timeDataList;
        }

        private void LoadTimeControls(DropDownList ddlStartTime, DropDownList ddlEndTime, List<TimeData> timeDataList)
        {
            ddlStartTime.DataSource = timeDataList;
            ddlStartTime.DataTextField = "shownTime";
            ddlStartTime.DataValueField = "valueTime";
            ddlStartTime.DataBind();

            ddlEndTime.DataSource = timeDataList;
            ddlEndTime.DataTextField = "shownTime";
            ddlEndTime.DataValueField = "valueTime";
            ddlEndTime.DataBind();

            ddlStartTime.Items.Insert(0, "");
            ddlEndTime.Items.Insert(0, "");

            ddlStartTime.Items.Add(new ListItem("11:59 PM", "23:59:00"));
            ddlEndTime.Items.Add(new ListItem("11:59 PM", "23:59:00"));
        }

        private void LoadCustomSupportHours()
        {
            try
            {
                List<TimeData> timeDataList = GetTimeList();

                LoadTimeControls(ddlMonStartTime, ddlMonEndTime, timeDataList);
                LoadTimeControls(ddlTuesStartTime, ddlTuesEndTime, timeDataList);
                LoadTimeControls(ddlWedStartTime, ddlWedEndTime, timeDataList);
                LoadTimeControls(ddlThurStartTime, ddlThurEndTime, timeDataList);
                LoadTimeControls(ddlFriStartTime, ddlFriEndTime, timeDataList);
                LoadTimeControls(ddlSatStartTime, ddlSatEndTime, timeDataList);
                LoadTimeControls(ddlSunStartTime, ddlSunEndTime, timeDataList);

                if (Common.API.Locations.HasCustomSupportHours(SelectedLocationId))
                {
                    DataSet ds = Common.API.Locations.GetLocationCustomSupportHours(SelectedLocationId);
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ddlMonStartTime.SelectedValue = dr["MondayStart"].ToString();
                            ddlMonEndTime.SelectedValue = dr["MondayEnd"].ToString();
                            ddlTuesStartTime.SelectedValue = dr["TuesdayStart"].ToString();
                            ddlTuesEndTime.SelectedValue = dr["TuesdayEnd"].ToString();
                            ddlWedStartTime.SelectedValue = dr["WednesdayStart"].ToString();
                            ddlWedEndTime.SelectedValue = dr["WednesdayEnd"].ToString();
                            ddlThurStartTime.SelectedValue = dr["ThursdayStart"].ToString();
                            ddlThurEndTime.SelectedValue = dr["ThursdayEnd"].ToString();
                            ddlFriStartTime.SelectedValue = dr["FridayStart"].ToString();
                            ddlFriEndTime.SelectedValue = dr["FridayEnd"].ToString();
                            ddlSatStartTime.SelectedValue = dr["SaturdayStart"].ToString();
                            ddlSatEndTime.SelectedValue = dr["SaturdayEnd"].ToString();
                            ddlSunStartTime.SelectedValue = dr["SundayStart"].ToString();
                            ddlSunEndTime.SelectedValue = dr["SundayEnd"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void lbDelete_Click(object sender, EventArgs e)
        {
            try
            {
                //delete custom support hours
                if (Common.API.Locations.HasCustomSupportHours(SelectedLocationId))
                {
                    Common.API.Locations.DeleteLocationCustomSupportHours(SelectedLocationId);
                    LoadCustomSupportHours();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void chkExcludeFromReport_Changed(object sender, EventArgs e)
        {
            SetExclusionControls();
        }

        protected void SetExclusionControls()
        {
            rdpExclusionStartDate.Enabled = false;
            rdpExclusionEndDate.Enabled = false;
            txtReason.Enabled = false;
            rfvExclusionReason.Enabled = false;
            rfvExclustionStartDate.Enabled = false;
            rfvExclustionEndDate.Enabled = false;

            if (chkExcludeFromReport.Checked)
            {
                rdpExclusionStartDate.Enabled = true;
                rdpExclusionEndDate.Enabled = true;
                txtReason.Enabled = true;
                rfvExclusionReason.Enabled = true;
                rfvExclustionStartDate.Enabled = true;
                rfvExclustionEndDate.Enabled = true;
            }
        }

        protected void ddlLocTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selectedVal = ddlLocTheme.SelectedValue;
                Themes themes = new Themes(selectedVal);
                string productName = themes.ProductThemeName;
                productThemeLabel.Text = productName;
            }
            catch (Exception ex)
            {
                base.HandleError(ex);
            }
        }
    }
}
