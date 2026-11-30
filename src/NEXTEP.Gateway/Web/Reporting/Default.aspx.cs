using Microsoft.Reporting.WebForms;
using NEXTEP.Common;
using NEXTEP.Common.Cryptography;
using NEXTEP.Common.Enumerations;
using NEXTEP.Common.Extensions;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web.UI;
using System.Text;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using Telerik.Web.UI;
using Telerik.Web.UI.Calendar.Collections;
using NEXTEP.Gateway.Common.API.GuestAccounts;

namespace NEXTEP.Gateway.Web.Reporting
{
    public partial class Default : BasePage
    {
        public override bool AllowCompanyChange
        {
            get
            {
                return true;
            }
        }

        public override bool AllowLocationChange
        {
            get
            {
                return false; //doesn't make sense to change locations on this page
            }
        }

        public override bool ShowLocationChange
        {
            get
            {
                return false;
            }
        }

        public override void CompanyChanged()
        {            
            Session["ReportSettings"] = null;
            Session["reportName"] = null;
            _handlePanels = true;
            _bindMenus = true;
            BindEmployees();
            _runReports = false;
            Response.Redirect("~/Web/Reporting/Default.aspx");
        }

        private bool _handlePanels = false;
        private bool _bindMenus = false;
        private bool _runReports = true;

        protected void Page_Load(object sender, EventArgs e)
        {
            _runReports = true;
            schedulePicker.DefaultHourToRun = NEXTEP.Gateway.Common.API.Scheduling.Schedulers.ReportsScheduler.HourToRun();

            if (!Page.IsPostBack)
            {
                Session["validateName"] = true;
                lblAvailableLocations.Text = "Available " + RevenueCenterLabeltextPlural;
                lblSelectedLocations.Text = "Selected " + RevenueCenterLabeltextPlural;
                lblLocation.Text = RevenueCenterLabeltext + ":";

                // Load data. If user is a super admin, then load companies.

                Common.API.Users.SetLastModule(User.Identity.Name, "Reporting");
                _bindMenus = true;
                _handlePanels = true;
                //Changes the culture of RadCalendar to follow ISO standrad for dateTime
                System.Globalization.CultureInfo sd = new System.Globalization.CultureInfo(txtStartDate.Calendar.CultureInfo.ToString());
                sd.DateTimeFormat.CalendarWeekRule = System.Globalization.CalendarWeekRule.FirstFourDayWeek;
                txtStartDate.Calendar.CultureInfo = sd;

                System.Globalization.CultureInfo ed = new System.Globalization.CultureInfo(txtEndDate.Calendar.CultureInfo.ToString());
                ed.DateTimeFormat.CalendarWeekRule = System.Globalization.CalendarWeekRule.FirstFourDayWeek;
                txtEndDate.Calendar.CultureInfo = ed;
                //chkDetails.Checked = false;

                SetScheduleOrEmailReportExportFileTypeSecurity();
                try
                {
                    reportFinder.Items.Clear();                    
                    _dsReports = Common.API.Reports.GetReportsPageForCompany(base.CompanyId, base.CurrentUser.SecurityProfileId.Value, new Guid(CurrentUser.UserId));
                    List<string> ReportNames = new List<string>();
                    foreach (DataRow datatoAdd in _dsReports.Tables[0].Rows)
                    {
                        if (datatoAdd["pid"] != null && datatoAdd["pid"].ToString().Length > 0)
                        {
                            if (!ReportNames.Contains(datatoAdd["revname"].ToString()))
                            {
                                ReportNames.Add(datatoAdd["revname"].ToString());
                            }
                        }
                    }
                    reportFinder.DataSource = ReportNames;
                    reportFinder.DataBind();
                    reportFinder.SortItems();
                    reportFinder.ClearSelection();
                    reportFinder.Text = "Quick Search";

                }
                catch(Exception ex)
                {
                    Logger.Publish(Log.LogLevel.Informational, "myReports - Error building report data source.");
                }
            }
        }

        DataSet _dsReports;
        private void BindReportMenu()
        {
            _dsReports = Common.API.Reports.GetReportsPageForCompany(base.CompanyId, base.CurrentUser.SecurityProfileId.Value, new Guid(CurrentUser.UserId));
            pbar.DataSource = _dsReports.Tables[0];
            pbar.DataFieldID = "id";
            pbar.DataFieldParentID = "pid";
            pbar.DataTextField = "revname";
            pbar.DataValueField = "name";
            pbar.DataNavigateUrlField = "descr";

            pbar.DataBind();

            bool mgmtRights = (CurrentUser.GetRights(Permissions.CustomerMaintenance_LocationServiceAgreement) != PermissionRights.None);

            foreach (RadPanelItem x in pbar.GetAllItems())
            {
                if (x.Value == "NEXTEP Management Reports" && !mgmtRights)
                {
                    x.Visible = false;//hide mgmt reports if user doesn't have rights to view them.
                }
            }

            string reportname = null;
            if (Session["reportName"] != null)
            {
                reportname = Session["reportName"].ToString();

                foreach (RadPanelItem x in pbar.GetAllItems())
                {
                    if (x.Value == reportname)
                    {
                        x.ExpandParentItems();
                        x.Selected = true;
                        break;
                    }

                    _handlePanels = true;
                }
            }
            else
            {
                if (pbar.Items.Count > 0)
                {
                    pbar.Items[0].Expanded = true;
                    if (pbar.Items[0].Items.Count > 0)
                    {
                        pbar.Items[0].Items[0].Selected = true;
                        reportname = pbar.Items[0].Items[0].Value;
                        Session["reportName"] = reportname;
                    }
                }
            }

            if (pbar.Items[0].Text == "Recent" && pbar.Items[0].Expanded)
            {
                ReportSettings settings = Common.API.Reports.GetLastRunSettings(CurrentCompany.CompanyId, CurrentUser.UserId, reportname, CurrentLocation.LocationIdentifier);
                if (settings != null)
                {
                    Session["ReportSettings"] = settings;
                    SetCurrentLocation(settings.Location);
                    if (settings.Report.HasSetting(ReportSettingType.Location) && settings.Report.HasSetting(ReportSettingType.Origin))
                    {
                        BindDeviceDictToDropDown();
                    }
                }
            }
        }

        protected void SetCurrentLocation(string locationIdentifier)
        {
            if (!string.IsNullOrEmpty(locationIdentifier))
            {
                Locations loc = Locations.GetLocation(CurrentCompany.CompanyId, locationIdentifier);
                if (loc != null && !string.IsNullOrWhiteSpace(loc.LocationId))
                {
                    Session["LocationId"] = loc.LocationId;
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, "myReports - Location is null!");
                }
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.Reporting_Access; }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            // Not implemented
        }

        protected void ddlFromReconcileDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindReconcileDates(Convert.ToDateTime(ddlFromReconcileDate.SelectedValue));
            CurrentSettings.ReconcileFromDate = ddlFromReconcileDate.SelectedValue;
        }

        protected void ddlToReconcileDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentSettings.ReconcileToDate = ddlToReconcileDate.SelectedValue;
        }

        protected void pbar_ItemClick(object sender, RadPanelBarEventArgs e)
        {
            Session["validateName"] = true;
            if (e.Item.Level == 1)
            {
                Session["reportName"] = e.Item.Value;

                if (((RadPanelItem)e.Item.Parent).Text == "Recent")
                {
                    ReportSettings settings = Common.API.Reports.GetLastRunSettings(CurrentCompany.CompanyId, CurrentUser.UserId, e.Item.Value, CurrentLocation.LocationIdentifier);
                    if (settings != null)
                    {
                        Session["ReportSettings"] = settings;
                        SetCurrentLocation(settings.Location);
                    }
                }
                else
                {
                    ReportSettings currentSettings = (ReportSettings)Session["ReportSettings"];
                    currentSettings.StartTime = currentSettings.GetStartTimeDefault();
                    currentSettings.EndTime = currentSettings.GetEndTimeDefault();
                    Session["ReportSettings"] = currentSettings;
                }
                ShowScheduled(false);
            }
            else
            {
                if (e.Item.Items.Count > 0)
                {
                    e.Item.Items[0].Selected = true;
                    Session["reportName"] = e.Item.Items[0].Value;
                    if (e.Item.Text == "Recent")
                    {
                        ReportSettings settings = Common.API.Reports.GetLastRunSettings(CurrentCompany.CompanyId, CurrentUser.UserId, e.Item.Items[0].Value, CurrentLocation.LocationIdentifier);
                        if (settings != null)
                        {
                            Session["ReportSettings"] = settings;
                            SetCurrentLocation(settings.Location);
                        }
                    }
                }
            }

            _handlePanels = true;
        }

        protected void Page_LoadComplete(object sender, EventArgs e)
        {

            if (Session["CurrentReportCompany"] != null)
            {
                if (Session["CurrentReportCompany"].ToString() != CurrentCompany.CompanyId)
                {
                    Session["CurrentReportCompany"] = CurrentCompany.CompanyId;
                    Session["ReportSettings"] = null;
                    Session["reportName"] = null;
                    _bindMenus = true;
                    _handlePanels = true;
                }
                else if (!IsPostBack)
                {
                    _bindMenus = true;
                    _handlePanels = true;
                }
            }
            else
            {
                Session["CurrentReportCompany"] = CurrentCompany.CompanyId;
                _bindMenus = true;
                _handlePanels = true;
            }

            if (_bindMenus)
            {
                BindReportMenu();
            }



        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (_handlePanels)
            {
                HandlePanels();
            }

            ClientScript.RegisterStartupScript(this.GetType(), "startup",
                @"<script language='javascript'>DisableDataLabels(); $('#" + pbar.ClientID + " .rpSelected').focus();</script>");
            ClientScript.RegisterClientScriptBlock(this.GetType(), "DisableDataLabels",
                @"<script language='javascript'>
					function DisableDataLabels()
					{
						var ddl = document.getElementById('ctl00_cph_LoginView_ddlFormats');
						var chk = document.getElementById('ctl00_cph_LoginView_chkDataLabels');
						if (chk != null)
						{
							if (ddl.value == 'Graph')
								{ chk.disabled = false; }
							else
								{ chk.disabled = true; }
						}
					}
				  </script>");


        }

        private void HandlePanels()
        {
            if (Session["reportName"] != null)
            {
                tbScheduled.Visible = false;
                tbSchedulingEmailAndFtp.Visible = false;
                trScheduleName.Visible = false;
                trScheduleFequency.Visible = false;
                trFileType.Visible = false;
                trEmails.Visible = false;
                trRunReportButtonRow.Visible = true;
                noReportPnl.Visible = false;

                txtEmails.Text = base.CurrentUser.UserName;

                // Set title.
                lblReportParameters.Text = Session["reportName"].ToString();
                lblScheduledTitle.Text = Session["reportName"].ToString() + " - Scheduled";

                // Hide or show report menu if transaction database is available.
                pnlReportParameters.Visible = true;
                pnlError.Visible = false;

                // Bind report menu.
                bool parametersHandled = HandleParameters();
                if (!parametersHandled)
                    lblError.Text = Errors.GetErrorCodeText(Server.MapPath("~/Errors.xml"), "102");

                // Hide or show report menu if transaction database is available.
                pnlReportParameters.Visible = parametersHandled;
                pnlError.Visible = !parametersHandled;

                BindScheduledReports();

            }
            else
            {
                pnlReportParameters.Visible = false;
                noReportPnl.Visible = true;
            }
        }

        private void BindScheduledReports()
        {
            DataSet ds = Common.API.Reports.GetScheduledReports(new Guid(UserId), Session["reportName"].ToString(), new Guid(CompanyId));

            dgScheduled.DataSource = ds;
            dgScheduled.DataBind();

            if (dgScheduled.Rows.Count <= 0)
            {
                pnlTabs.Visible = false;
            }
            else
            {
                pnlTabs.Visible = true;
            }
        }

        private void FillDateDefaults()
        {
            //Set default start date for comparison
            if (rowCmpStartDate.Visible)
            {
                // Set text.

                if (txtCmpStartDate.SelectedDate == null && CurrentSettings.CmpStartDate == null)
                {
                    txtCmpStartDate.SelectedDate = DateTime.Now;
                }
                else
                {
                    DateTime tempstart;
                    if (DateTime.TryParse(CurrentSettings.CmpStartDate, out tempstart))
                    {
                        txtCmpStartDate.SelectedDate = tempstart;
                    }
                    else
                    {
                        txtCmpStartDate.SelectedDate = DateTime.Now;
                    }
                }
            }



            // Set default end date for comparison
            if (rowCmpEndDate.Visible)
            {

                ddlCmpDateRanges.SelectedIndex = 0;
                if (txtCmpEndDate.SelectedDate == null && CurrentSettings.CmpEndDate == null)
                {
                    txtCmpEndDate.SelectedDate = DateTime.Now;
                }
                else
                {
                    DateTime tempend;
                    if (DateTime.TryParse(CurrentSettings.CmpEndDate, out tempend))
                    {
                        txtCmpEndDate.SelectedDate = tempend;
                    }
                    else
                    {
                        txtCmpEndDate.SelectedDate = DateTime.Now;
                    }
                }

            }
            // Set default start date.


            if (rowStartDate.Visible)
            {
                // Set text.

                if (txtStartDate.SelectedDate == null && CurrentSettings.StartDate == null)
                    txtStartDate.SelectedDate = DateTime.Now;
                else
                {
                    DateTime tempstart;
                    if (DateTime.TryParse(CurrentSettings.StartDate, out tempstart))
                    {
                        txtStartDate.SelectedDate = tempstart;
                    }
                    else
                    {
                        txtStartDate.SelectedDate = DateTime.Now;
                    }
                }
            }

            if (rowStartMonth.Visible)
            {
                if (rmypStartMonth.SelectedDate == null && CurrentSettings.StartDate == null)
                    rmypStartMonth.SelectedDate = DateTime.Now;
                else
                {
                    DateTime tempstart;
                    if (DateTime.TryParse(CurrentSettings.StartDate, out tempstart))
                    {
                        rmypStartMonth.SelectedDate = tempstart;
                    }
                    else
                    {
                        rmypStartMonth.SelectedDate = DateTime.Now;
                    }
                }
            }

            // Set default end date.
            if (rowEndDate.Visible)
            {
                if (txtEndDate.SelectedDate == null && CurrentSettings.EndDate == null)
                    txtEndDate.SelectedDate = DateTime.Now;
                else
                {
                    DateTime tempend;
                    if (DateTime.TryParse(CurrentSettings.EndDate, out tempend))
                    {
                        txtEndDate.SelectedDate = tempend;
                    }
                    else
                    {
                        txtEndDate.SelectedDate = DateTime.Now;
                    }
                }
            }

            if (rowEndMonth.Visible)
            {
                if (rmypEndMonth.SelectedDate == null && CurrentSettings.StartDate == null)
                    rmypEndMonth.SelectedDate = DateTime.Now;
                else
                {
                    DateTime tempstart;
                    if (DateTime.TryParse(CurrentSettings.StartDate, out tempstart))
                    {
                        rmypEndMonth.SelectedDate = tempstart;
                    }
                    else
                    {
                        rmypEndMonth.SelectedDate = DateTime.Now;
                    }
                }
            }
        }

        public List<int> LocalTypesIds { get; set; }

        private bool HandleParameters()
        {
            try
            {
               Common.API.Reports reportData = new NEXTEP.Gateway.Common.API.Reports(base.CompanyId, Session["reportName"].ToString());

                schedulePicker.AllowHoursEdit = reportData.HasSetting(ReportSettingType.ScheduleHours);

                CurrentSettings.Report = reportData;
                CurrentSettings.ReportName = reportData.Name;
                CurrentSettings.ReportFileName = reportData.ReportFileName;
                CurrentSettings.IsServerReport = reportData.IsServerReport;
                caladvancedDates.SelectedDates.Clear();
                caladvancedDates.FocusedDate = DateTime.Now;
                reportDescription.Text = reportData.ReportDescription;
                if (reportData.HasSetting(ReportSettingType.BreakDatesIntoTables))
                {
                    caladvancedDates.FocusedDate = DateTime.Now.AddMonths(-3);                    
                    advancedDateSelector.Visible = true;
                    if (reportData.HasSetting(ReportSettingType.TimeParameter))
                    {
                        rowEndTime.Visible = true;
                        rowStartTime.Visible = true;
                    }
                }
                else
                {
                    advancedDateSelector.Visible = false;
                    DateLooseSelection.Visible = false;
                    chkadvancedDates.Checked = false; 
                }

                if (reportData.HasSetting(ReportSettingType.Month) && !reportData.HasSetting(ReportSettingType.BreakDatesIntoTables))
                {
                    rowStartMonth.Visible = true;
                    rowEndMonth.Visible = true;

                    rowStartDate.Visible = false;
                    rowEndDate.Visible = false;

                    rowEndTime.Visible = false;
                    rowStartTime.Visible = false;
                }
                else
                {
                    rowStartMonth.Visible = false;
                    rowEndMonth.Visible = false;

                    // hide entry of from/to date if parameter is set to hidden
                    bool hideFromDate = reportData.HasSetting(ReportSettingType.HideFromDate) && int.Parse(reportData.Settings[(int)ReportSettingType.HideFromDate]) > 0;
                    bool hideToDate = reportData.HasSetting(ReportSettingType.HideToDate) && int.Parse(reportData.Settings[(int)ReportSettingType.HideToDate]) > 0;

                    rowStartDate.Visible = (reportData.HasSetting(ReportSettingType.Date) && !(chkadvancedDates.Checked || hideFromDate));

                    //if auto setting the end date, hide the end date cotrols.
                    if (reportData.SettingValue(ReportSettingType.Date) != null && !(int.Parse(reportData.Settings[(int)ReportSettingType.Date]) > 0 || hideToDate)) 
                    {
                        rowEndDate.Visible = false;
                    }
                    else
                    {
                        rowEndDate.Visible = (reportData.HasSetting(ReportSettingType.Date) && !chkadvancedDates.Checked);
                    }
                    if (reportData.HasSetting(ReportSettingType.OptionalDate))
                    {
                        rowStartDate.Visible = false;
                        rowEndDate.Visible = false;
                    }
                    ViewState["startvisible"] = rowStartDate.Visible;
                    ViewState["endvisible"] = rowEndDate.Visible;


                    string timeSetting = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyId(base.CompanyId, "ReportTime");
                    
                    if (((reportData.HasSetting(ReportSettingType.Date) && timeSetting == "true") || reportData.HasSetting(ReportSettingType.TimeParameter) || (reportData.HasSetting(ReportSettingType.BreakDatesIntoTables) && reportData.HasSetting(ReportSettingType.TimeParameter))) && !chkadvancedDates.Checked)
                    {
                        rowStartTime.Visible = !hideFromDate; 
                        rowEndTime.Visible = !hideToDate;
                    }
                    else
                    {
                        rowStartTime.Visible = false;
                        rowEndTime.Visible = false;
                    }


                    ddlStartTime.Items.Clear();
                    ddlEndTime.Items.Clear();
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
                            ddlStartTime.Items.Add(new ListItem(shownTime, valueTime));
                            ddlEndTime.Items.Add(new ListItem(shownTime, valueTime));
                            mm += 15;
                        }
                        if (th == 11) halfOfTheDay = " PM";
                        hh = hh == 12 ? 1 : ++hh;
                        mm = 0;
                    }
                    hh--;
                    ddlStartTime.Items.Add(new ListItem(hh.ToString() + separator + CurrentSettings.GetEndTimeDefault().Substring(3, 2) + halfOfTheDay, CurrentSettings.GetEndTimeDefault()));
                    ddlEndTime.Items.Add(new ListItem(hh.ToString() + separator + CurrentSettings.GetEndTimeDefault().Substring(3, 2) + halfOfTheDay, CurrentSettings.GetEndTimeDefault()));

                    //ddlEndTime.Items.Add(CurrentSettings.GetEndTimeDefault());

                    try
                    {
                        ddlStartTime.SelectedValue = timeSetting == "true" ? CurrentSettings.StartTime : CurrentSettings.GetStartTimeDefault();
                    }
                    catch (Exception)
                    {
                        ddlStartTime.SelectedIndex = 0;
                    }

                    try
                    {
                        ddlEndTime.SelectedValue = timeSetting == "true" ? CurrentSettings.EndTime : CurrentSettings.GetEndTimeDefault();
                    }
                    catch (Exception)
                    {
                        ddlEndTime.SelectedIndex = ddlEndTime.Items.Count - 1;
                    }

                }
                rowEmployee.Visible = reportData.HasSetting(ReportSettingType.EmployeeId);
                rowCompany.Visible = reportData.HasSetting(ReportSettingType.Company);
                rowLocation.Visible = reportData.HasSetting(ReportSettingType.Location);
                rowLocations.Visible = reportData.HasSetting(ReportSettingType.Locations);
                rowMultiChargeableAccountTypes.Visible = reportData.HasSetting(ReportSettingType.MultiChargeableAccountTypes);
                rowCategories.Visible = reportData.HasSetting(ReportSettingType.Category);
                rowSortBy.Visible = reportData.HasSetting(ReportSettingType.SortBy);
                rowFormat.Visible = true;
                rowDetails.Visible = reportData.HasSetting(ReportSettingType.Details);
                rowDetails2.Visible = reportData.HasSetting(ReportSettingType.Details2);
                rowDetails3.Visible = reportData.HasSetting(ReportSettingType.Details3);
                rowPopulation.Visible = reportData.HasSetting(ReportSettingType.Population);
                rowOrigin.Visible = reportData.HasSetting(ReportSettingType.Origin);

                rowIncludeCancelledOrders.Visible = reportData.HasSetting(ReportSettingType.IncludeCancelledOrders);

                itemFields.Visible = reportData.HasSetting(ReportSettingType.ChooseField);
                lblDetails.Text = reportData.SettingValue(ReportSettingType.Details, "Details");
                
                if (!string.IsNullOrWhiteSpace(reportData.SettingValue(ReportSettingType.Details2,"Details")))
                {
                    lblDetails2.Text = reportData.SettingValue(ReportSettingType.Details2, "Details");
                }

                if (!string.IsNullOrWhiteSpace(reportData.SettingValue(ReportSettingType.Details3, "Details")))
                {
                    lblDetails3.Text = reportData.SettingValue(ReportSettingType.Details3, "Details");
                }

                if (reportData.ReportFileName != null && reportData.ReportFileName.Contains("ExternalTenderAccountOrders"))
                {
                    rowDetails2.Visible = (CurrentUser.GetRights(Permissions.Accounts_ChargeableAccountIncliningBalanceCredit) == PermissionRights.Full);
                }

                if (!rowDetails2.Visible)
                {
                    chkDetails2.Checked = false;
                }

                if (!rowDetails3.Visible)
                {
                    chkDetails3.Checked = false;
                }

                rowAccountType.Visible = int.Parse(reportData.SettingValue(ReportSettingType.AccountType, "0")) > 0;
                atpSearch.FilterBy = null;
                if (int.Parse(reportData.SettingValue(ReportSettingType.AccountType, "0")) == 3)
                {
                    atpSearch.FilterBy = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalUsageTypeFilters.DecliningBalance;
                }
                if (int.Parse(reportData.SettingValue(ReportSettingType.AccountType, "0")) == 4)
                {
                    atpSearch.FilterBy = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalUsageTypeFilters.Voucher;
                }
                if (int.Parse(reportData.SettingValue(ReportSettingType.AccountType, "0")) == 5)
                {
                    atpSearch.FilterBy = NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalUsageTypeFilters.OpenAndInclining;
                }

                if (reportData.HasSetting(ReportSettingType.ReasonCode))
                {
                    rowReasonCode.Visible = true;
                    BindReasonCodes();
                }
                else
                {
                    rowReasonCode.Visible = false;
                }

                rowDataLabels.Visible = reportData.HasSetting(ReportSettingType.DataLabels);
                rowItemClass.Visible = reportData.HasSetting(ReportSettingType.ItemClass);
                icpItemClass.ReadOnly = true;

                rowInventoryClass.Visible = reportData.HasSetting(ReportSettingType.InventoryClass);

                if (reportData.HasSetting(ReportSettingType.Units) && Modules.GetDataBaseType(base.CompanyId) == Modules.DataBaseType.Deli)
                {
                    rowUnits.Visible = true;
                }
                else
                {
                    rowUnits.Visible = false;
                }

                try
                {
                    rowPLUStart.Visible = reportData.HasSetting(ReportSettingType.PLUInfo);
                    rowPLUEnd.Visible = reportData.HasSetting(ReportSettingType.PLUInfo);
                }
                catch
                {
                    rowPLUStart.Visible = false;
                    rowPLUEnd.Visible = false;
                }

                FillDateDefaults();

                if (rowPLUStart.Visible == true)
                {
                    if (CurrentSettings.PLUStart != null)
                    {
                        txtStartPLU.Text = CurrentSettings.PLUStart;
                    }
                }

                if (rowPLUEnd.Visible == true)
                {
                    if (CurrentSettings.PLUEnd != null)
                    {
                        txtEndPLU.Text = CurrentSettings.PLUEnd;
                    }
                }

                if (rowSortBy.Visible == true)
                {
                    //ddlSortBy.Items.Clear();
                    List<string> sortByFields = reportData.SettingValue(ReportSettingType.SortBy, "Sort").Split(',').ToList();

                    if (ddlSortBy.Items.Count < 1)
                    {
                        foreach (string sortBy in sortByFields)
                        {
                            ddlSortBy.Items.Add(sortBy);
                        }
                    }

                    if (Session["SortByField"] != null) ddlSortBy.SelectedValue = Session["SortByField"].ToString();
                }                

                // Bind company.
                if (rowCompany.Visible)
                {
                    DataSet ds = Company.GetAllCompanies();

                    ddlCompany.Items.Clear();
                    ddlCompany.DataSource = ds.Tables[0];
                    ddlCompany.DataValueField = "CompanyIdentifier";
                    ddlCompany.DataTextField = "Name";
                    ddlCompany.DataBind();
                    ds.Dispose();
                    if (ddlCompany.Items.Count <= 1)
                    {
                        ddlCompany.Enabled = false;
                    }

                    if (ddlCompany.Items.Count > 0)
                    {
                        ddlCompany.SelectedIndex = 0;
                    }
                }

                // Bind location.
                if (rowLocation.Visible)
                {     
                    DataSet ds = UserLocations.GetLocationsForCurrentUserAndCompany();

                    ddlLocation.Items.Clear();
                    ddlLocation.DataSource = ds.Tables[0];
                    ddlLocation.DataValueField = "LocationIdentifier";
                    ddlLocation.DataTextField = "Name";
                    ddlLocation.DataBind();
                    ds.Dispose();
                    if (ddlLocation.Items.Count <= 1)
                    {
                        ddlLocation.Enabled = false;
                    }
                    bool locationSet = false;

                    // Find location and select it, if possible.
                    if (Session["LocationId"] != null)
                    {
                        if (Session["LocationId"].ToString().Length <= 0)
                        {
                            if (ddlLocation.Items.Count <= 1)
                            {
                                ddlLocation.Enabled = false;
                            }

                            if (ddlLocation.Items.Count > 0)
                            {
                                ddlLocation.Items[0].Selected = true;
                            }

                        }
                        else
                        {
                            Locations loc = Locations.GetLocation(Session["LocationId"].ToString());

                            ListItem item = ddlLocation.Items.FindByValue(loc.LocationIdentifier);
                            if (item != null)
                            {
                                ddlLocation.SelectedValue = item.Value;
                                 Session["selectedValue"]= item.Text;
                                locationSet = true;
                            }
                        }
                    }

                    //force select the first location...
                    if (!locationSet)
                    {
                        if (ddlLocation.Items.Count > 0)
                        {
                            ddlLocation.SelectedIndex = 0;
                            base.LocationId = Locations.GetLocation(base.CompanyId, ddlLocation.SelectedValue).LocationId;
                        }
                    }
                }
                

                // Bind location list.
                if (rowLocations.Visible)
                {
                    DataSet ds = UserLocations.GetLocationsForCurrentUserAndCompany();

                    lbAvailableLocations.Items.Clear();
                    lbAvailableLocations.DataSource = ds.Tables[0];
                    lbAvailableLocations.DataValueField = "LocationIdentifier";
                    lbAvailableLocations.DataTextField = "Name";
                    lbAvailableLocations.DataBind();
                    ds.Dispose();

                    lbSelectedLocations.Items.Clear();

                    if (!string.IsNullOrEmpty(CurrentSettings.Locations))
                    {
                        SelectLocationsFromXml(lbAvailableLocations);
                    }
                }

                if(rowMultiChargeableAccountTypes.Visible)
				{
                    LocalTypesIds = new List<int>();
                    listAvailableAccounts.Items.Clear();
                    listSelectedAccounts.Items.Clear();                    

                    DataSet ds = GuestAccountLocalType.Search(CurrentCompany.CompanyIdentifier, null, null, Users.GetCurrentLoggedInUser());
                    if (ds.Tables[0].Rows.Count > 0)
					{
                        foreach (DataRow row in ds.Tables[0].Rows)
						{
                            if (LocalTypesIds != null && !LocalTypesIds.Contains(Convert.ToInt32(row["LocalTypeId"])))
                            {
                                listAvailableAccounts.Items.Add(new ListItem($"{row["Name"]}", row["LocalTypeId"].ToString()));

                                LocalTypesIds.Add(Convert.ToInt32(row["LocalTypeId"]));
                            }
						}
					}
                }

                if (itemFields.Visible)
                {
                    //todo: these options would be better placed in a settings file.
                    lbAvailableItemFields.Items.Clear();
                    lbAvailableItemFields.Items.Add(new ListItem("Button Text", "Button Text"));
                    lbAvailableItemFields.Items.Add(new ListItem("POS Text", "POS Text"));
                    lbAvailableItemFields.Items.Add(new ListItem("Menu Board Text", "Menu Board Text"));
                    lbAvailableItemFields.Items.Add(new ListItem("Receipt Text", "Receipt Text"));
                    lbAvailableItemFields.Items.Add(new ListItem("Kitchen Text", "Kitchen Text"));
                    lbAvailableItemFields.Items.Add(new ListItem("Description", "Description"));
                    lbAvailableItemFields.Items.Add(new ListItem("Menu Board Description", "Menu Board Description"));
                    lbAvailableItemFields.Items.Add(new ListItem("Category", "Category"));
                    lbAvailableItemFields.Items.Add(new ListItem("SubCategory", "SubCategory"));
                    lbAvailableItemFields.Items.Add(new ListItem("Price", "Price"));
                    lbAvailableItemFields.Items.Add(new ListItem("Enabled", "Enabled"));
                    lbAvailableItemFields.Items.Add(new ListItem("Image", "Image"));
                    lbAvailableItemFields.Items.Add(new ListItem("Item or Mod", "Item or Mod"));
                    lbAvailableItemFields.Items.Add(new ListItem("Upsell", "Upsell"));
                    lbAvailableItemFields.Items.Add(new ListItem("Alcohol", "Alcohol"));
                    lbAvailableItemFields.Items.Add(new ListItem("Daypart", "Daypart"));
                    lbAvailableItemFields.Items.Add(new ListItem("Build Group", "Build Group"));
                    lbAvailableItemFields.Items.Add(new ListItem("Menu Board Image", "Menu Board Image"));
                    lbAvailableItemFields.Items.Add(new ListItem("IsLookupOnly", "IsLookupOnly"));
                    lbAvailableItemFields.Items.Add(new ListItem("Attributes", "Attributes"));
                    lbAvailableItemFields.Items.Add(new ListItem("Recipes", "Recipes"));
                    lbAvailableItemFields.Items.Add(new ListItem("Suggested Modifiers", "Suggested Modifiers"));
                    lbSelectedItemFields.Items.Clear();


                    if (!string.IsNullOrEmpty(CurrentSettings.Items))
                    {
                        SelectItemsFromXml(lbAvailableItemFields);
                    }
                }

                if (rowCategories.Visible)
                {
                    System.Data.DataTable cDt = ItemClass.GetAllItemsOffered(base.CompanyId, base.CurrentLocation.LocationIdentifier);
                    lbAvailableCategories.Items.Clear();
                    lbAvailableCategories.DataSource = cDt;
                    lbAvailableCategories.DataValueField = "ItemClassId";
                    lbAvailableCategories.DataTextField = "Name";
                    lbAvailableCategories.DataBind();
                    cDt.Dispose();

                    lbSelectedCategories.Items.Clear();

                    if (!string.IsNullOrEmpty(CurrentSettings.Locations))
                    {
                        SelectCategoriesFromXml(lbAvailableCategories);
                    }
                }

                if (reportData.HasSetting(ReportSettingType.EmployeeId))
                {
                    BindEmployees();
                    if (CurrentSettings.EmployeeId != Guid.Empty)
                    {
                        ddlEmployee.SelectedValue = CurrentSettings.EmployeeId.ToString();
                    }
                }

                if (reportData.HasSetting(ReportSettingType.ItemClass))
                {
                    icpItemClass.ItemClassId = CurrentSettings.ItemClassId;
                    ddlLocation.AutoPostBack = true;
                    icpItemClass.Visible = true;
                }
                else
                {
                    icpItemClass.Visible = false;
                }

                if (reportData.HasSetting(ReportSettingType.InventoryClass))
                {
                    icpInv.InventoryClassId = CurrentSettings.InventoryClassId;
                    ddlLocation.AutoPostBack = true;
                    icpInv.Visible = true;
                }
                else
                {
                    icpInv.Visible = false;
                }


                ddlFormats.Visible = true;
                lblFormats.Visible = true;
                rowMinuteSelection.Visible = false;

                ddlFormats.Items.Clear();
                if (reportData.HasSetting(ReportSettingType.MinutesSelections))
                {
                    rowMinuteSelection.Visible = true;
                }
                if (reportData.HasSetting(ReportSettingType.OptionalDate))
                {
                    rowUseOptionalDateLabels.Visible = true;
                }
                else
                {
                    rowUseOptionalDateLabels.Visible = false;
                }
                // Shows daterange for comparison
                if (reportData.HasSetting(ReportSettingType.PastPeroid))
                {
                    rowCompare.Visible = true;
                    rowCmpStartDate.Visible = true;
                    rowCmpEndDate.Visible = true;

                }
                else
                {
                    rowCompare.Visible = false;
                    rowCmpStartDate.Visible = false;
                    rowCmpEndDate.Visible = false;
                }
                if (reportData.HasSetting(ReportSettingType.OptionalDate))
                {
                    if (rowUseOptionalDateLabels.Visible == true && chkUseOptionalDate.Checked)
                    {
                        rowCompare.Visible = true;
                        rowCmpStartDate.Visible = true;
                        rowCmpEndDate.Visible = true;
                    }
                    else
                    {
                        rowCompare.Visible = false;
                        rowCmpStartDate.Visible = false;
                        rowCmpEndDate.Visible = false;
                    }
                }

                switch (reportData.Formats)
                {
                    case (NEXTEP.Gateway.Common.API.Reports.ReportFormats.TextAndGraph):
                        {
                            ddlFormats.Items.Add("Text");
                            ddlFormats.Items.Add("Graph");
                            break;
                        }
                    case (NEXTEP.Gateway.Common.API.Reports.ReportFormats.Text):
                        {
                            ddlFormats.Items.Add("Text");
                            ddlFormats.Visible = false;
                            lblFormats.Visible = false;
                            break;
                        }
                    case (NEXTEP.Gateway.Common.API.Reports.ReportFormats.Graph):
                        {
                            ddlFormats.Items.Add("Graph");
                            ddlFormats.Visible = false;
                            lblFormats.Visible = false;
                            break;
                        }
                    default:
                        {
                            ddlFormats.Visible = false;
                            lblFormats.Visible = false;
                            break;
                        }
                }

                if (ddlFormats.Visible && reportData.Formats != Common.API.Reports.ReportFormats.TextAndGraph)
                {
                    ddlFormats.Enabled = false;
                }

                if (CurrentSettings.Format != null)
                {
                    ListItem item = ddlFormats.Items.FindByValue(CurrentSettings.Format);
                    if (item != null)
                        ddlFormats.SelectedValue = item.Value;
                }

                if (CurrentSettings.Units != null)
                {
                    ListItem item = ddlUnits.Items.FindByValue(CurrentSettings.Units);
                    if (item != null)
                        ddlUnits.SelectedValue = item.Value;
                }

                if (CurrentSettings.MinuteSelectionValue != null)
                {
                    ListItem item = ddlMinutestoShow.Items.FindByValue(CurrentSettings.MinuteSelectionValue);
                    if (item != null)
                        ddlMinutestoShow.SelectedValue = item.Value;
                }

                if (reportData.HasSetting(ReportSettingType.Details) && reportData.HasSetting(ReportSettingType.OrderAmount))
                {
                    chkDetails.Checked = false;
                    rowOrderAmount.Visible = false;
                }

                if (rowDetails.Visible && !reportData.HasSetting(ReportSettingType.OrderAmount) && !string.IsNullOrEmpty(CurrentSettings.Details))
                {
                    chkDetails.Checked = Convert.ToBoolean(CurrentSettings.Details);
                }

                if (rowDetails2.Visible && CurrentSettings.Details2 != null)
                {
                    chkDetails2.Checked = CurrentSettings.Details2.Value;
                }

                if (rowDetails3.Visible && CurrentSettings.Details3 != null)
                {
                    chkDetails3.Checked = CurrentSettings.Details3.Value;
                }

                if (rowDetails2.Visible)
                {
                    if (CurrentSettings.GuestAccountLocalTypeId != null)
                    {
                        atpSearch.LocalTypeId = CurrentSettings.GuestAccountLocalTypeId.Value;
                    }

                    if (int.Parse(reportData.SettingValue(ReportSettingType.AccountType, "0")) > 0)
                    {
                        SetDetails2BasedOnAccountTypeSearch();
                    }
                }

                if (CurrentSettings.GuestAccountLocalTypeId != null)
                {
                    atpSearch.LocalTypeId = CurrentSettings.GuestAccountLocalTypeId.Value;
                    if (CurrentSettings.ReasonCodeId != null)
                    {
                        BindReasonCodes();
                        ddlReasonCode.SelectedValue = CurrentSettings.ReasonCodeId.ToString();
                    }
                }

                if (rowDataLabels.Visible)
                {
                    if (!string.IsNullOrEmpty(CurrentSettings.ReportParamDataLabels))
                        chkDataLabels.Checked = Convert.ToBoolean(CurrentSettings.ReportParamDataLabels);
                }

                if (reportData.HasSetting(ReportSettingType.DateDefaults))
                {
                    rowDateDefaults.Visible = true;
                    ddlDateRanges.SelectedIndex = 0;
                }
                else
                {
                    rowDateDefaults.Visible = false;
                }

                if (reportData.HasSetting(ReportSettingType.ReconileDateRange))
                {
                    divFromReconcileDate.Visible = true;
                    divToReconcileDate.Visible = true;
                    lblReconcileDates.Visible = true;

                    rowStartDate.Visible = false;
                    rowEndDate.Visible = false;
                    rowStartTime.Visible = false;
                    rowEndTime.Visible = false;
                    rowDateDefaults.Visible = false;

                    if (!string.IsNullOrWhiteSpace(ddlLocation.SelectedValue))
                    {
                        BindReconcileDates(null);

                        if(ddlFromReconcileDate.Items.FindByText(CurrentSettings.StartDate) != null)
						{
                            ddlFromReconcileDate.ClearSelection();
                            ddlFromReconcileDate.SelectedValue = CurrentSettings.StartDate;
                            BindReconcileDates(Convert.ToDateTime(ddlFromReconcileDate.SelectedValue));
                        }

                        CurrentSettings.ReconcileFromDate = ddlFromReconcileDate.SelectedValue;
                        CurrentSettings.ReconcileToDate = ddlToReconcileDate.SelectedValue;
                    }
                }
                else
                {
                    divFromReconcileDate.Visible = false;
                    divToReconcileDate.Visible = false;
                    lblReconcileDates.Visible = false;
                }

                if (rowDateDefaults.Visible)
                {
                    foreach (ListItem x in ddlDateRanges.Items)
                    {
                        if (x.Value == CurrentSettings.DateRange)
                        {
                            ddlDateRanges.SelectedIndex = ddlDateRanges.Items.IndexOf(x);
                            SetDateRanges();
                        }
                    }
                }


                if (rowCompare.Visible)
                {
                    foreach (ListItem x in ddlCmpDateRanges.Items)
                    {
                        if (x.Value == CurrentSettings.CmpDateRange)
                        {
                            ddlCmpDateRanges.SelectedIndex = ddlCmpDateRanges.Items.IndexOf(x);
                            SetCmpDateRanges();
                        }
                    }
                }

                if (reportData.HasSetting(ReportSettingType.SAControls))
                {
                    rowRegisterNumber.Visible = true;
                    rowTransactionRange.Visible = true;
                }
                else
                {
                    rowRegisterNumber.Visible = false;
                    rowTransactionRange.Visible = false;
                }

                if (reportData.HasSetting(ReportSettingType.Location) && reportData.HasSetting(ReportSettingType.Origin))
                {
                   BindDeviceDictToDropDown();
                }

                return true;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                AddNotificationError(ex.Message);
                return false;
            }
        }
                     
        protected void BindEmployees()
        {
            try
            {
                if (rowEmployee.Visible)
                {
                    if (Modules.GetDataBaseType(CurrentCompany.CompanyId) == Modules.DataBaseType.Kiosk)
                    {
                        ((Parameter)EmployeeDataSource.SelectParameters["locationIdentifier"]).DefaultValue = ddlLocation.SelectedValue;
                        ((Parameter)EmployeeDataSource.SelectParameters["includeInactive"]).DefaultValue = "true";
                        ((Parameter)EmployeeDataSource.SelectParameters["searchString"]).DefaultValue = null;
                        EmployeeDataSource.DataBind();
                        ddlEmployee.Items.Clear();
                        ddlEmployee.DataSourceID = "EmployeeDataSource";
                        ddlEmployee.DataTextField = "EmployeeName";
                        ddlEmployee.DataValueField = "EmployeeId";
                        ddlEmployee.DataBind();
                        if (!(ddlEmployee.Items.Count > 0))
                        {
                            rowEmployee.Visible = false;
                        }
                        else if (CurrentSettings.Report.HasSetting(ReportSettingType.EmployeeId))
                        {
                            ddlEmployee.Items.Insert(0, new ListItem("All", "All"));
                            rowEmployee.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        protected void BindReasonCodes()
        {
            if (!rowReasonCode.Visible)
                return;

            if (CurrentSettings.GuestAccountLocalTypeId != null)
            {
                Common.API.GuestAccounts.GuestAccountLocalType type = new Common.API.GuestAccounts.GuestAccountLocalType();
                List<Common.API.GuestAccounts.GuestAccountLocalTypeReasonCode> reasonCodes = new List<Common.API.GuestAccounts.GuestAccountLocalTypeReasonCode>
                {
                    new Common.API.GuestAccounts.GuestAccountLocalTypeReasonCode() { Code = "" }
                };
                reasonCodes.AddRange(type.GetLocalTypeReasonCodes(CurrentCompany.CompanyIdentifier, CurrentSettings.GuestAccountLocalTypeId.Value));
                ddlReasonCode.DataSource = reasonCodes;
                ddlReasonCode.DataBind();
            }
            else
            {
                ddlReasonCode.Items.Clear();
                ddlReasonCode.DataSource = new List<Common.API.GuestAccounts.GuestAccountLocalTypeReasonCode>()
                {
                    new Common.API.GuestAccounts.GuestAccountLocalTypeReasonCode() { Code = "" }
                };
                ddlReasonCode.DataBind();
            }
        }

        protected void BindReconcileDates(DateTime? fromDate)
		{
            if (!ddlFromReconcileDate.Visible)
            {
                return;
            }

            string locationNumber = ddlLocation.SelectedValue;

            if (!string.IsNullOrEmpty(locationNumber))
            {
                if (fromDate == null)
                {
                    Locations loc = Locations.GetLocation(CurrentCompany.CompanyId, locationNumber);
                    List<string> reconcileDates = new List<string>();

                    reconcileDates.AddRange(loc.GetReconcileDates(null) ?? new List<string>());
                    ddlFromReconcileDate.DataSource = reconcileDates;
                    ddlFromReconcileDate.DataBind();
                }
                else
				{
                    Locations loc = Locations.GetLocation(CurrentCompany.CompanyId, locationNumber);
                    List<string> reconcileDates = new List<string>()
                    {
                        "Today"
                    };

                    reconcileDates.AddRange(loc.GetReconcileDates(fromDate) ?? new List<string>());
                    ddlToReconcileDate.DataSource = reconcileDates;
                    ddlToReconcileDate.DataBind();
                }
            }
        }

        private void SelectLocationsFromXml(ListBox lstLocations)
        {
            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(CurrentSettings.Locations);
            XmlElement oElement = oDoc.DocumentElement;
            XmlNodeList oNodeList = oElement.SelectNodes("//location");

            foreach (XmlNode oNode in oNodeList)
            {
                XmlAttribute oAttribute = oNode.Attributes["locationIdentifier"];

                for (int i = lstLocations.Items.Count - 1; i >= 0; i--)
                {
                    ListItem Item = lstLocations.Items[i];

                    if (oAttribute.Value == Item.Value)
                    {
                        lbSelectedLocations.Items.Add(Item);
                        lstLocations.Items.Remove(Item);
                    }
                }
            }
        }

        private void SelectItemsFromXml(ListBox lstItems)
        {
            XmlDocument oDoc = new XmlDocument();
            oDoc.LoadXml(CurrentSettings.Items);
            XmlElement oElement = oDoc.DocumentElement;
            XmlNodeList oNodeList = oElement.SelectNodes("//item");

            foreach (XmlNode oNode in oNodeList)
            {
                XmlAttribute oAttribute = oNode.Attributes["itemIdentifier"];

                for (int i = lstItems.Items.Count - 1; i >= 0; i--)
                {
                    ListItem Item = lstItems.Items[i];

                    if (oAttribute.Value == Item.Value)
                    {
                        lbSelectedItemFields.Items.Add(Item);
                        lstItems.Items.Remove(Item);
                    }
                }
            }
        }

        protected void btnRunReport_Click(object sender, EventArgs e)
        {
            if (CurrentCompany.CompanyIdentifier != CurrentSettings?.CompanyIdentifier || !_runReports)
            {
                return;//bail cause the report run was trigged by the company changing
            }

            //if date is over a year return. 
            if (CurrentSettings.Report.HasSetting(ReportSettingType.Date) && CurrentSettings.Report.SettingValue(ReportSettingType.Date, null) == null)
            {
                bool dateError = false;
                double dateCount = 0;      
                if (!chkadvancedDates.Checked) // just dates
                {
                    TimeSpan? timeSpan = null;

                    if (!chkUseOptionalDate.Visible && txtStartDate?.SelectedDate != null && txtEndDate?.SelectedDate != null)
                    {
                        timeSpan = (txtStartDate?.SelectedDate - txtEndDate?.SelectedDate);
                    }

                    if (chkUseOptionalDate.Visible && chkUseOptionalDate.Checked)
                    {
                        timeSpan = (txtCmpStartDate?.SelectedDate - txtCmpEndDate?.SelectedDate);
                    }
     

                    if (timeSpan != null)
                    {
                        double totalDays = timeSpan.Value.TotalDays;

                        if (totalDays < 0)
                        {
                            totalDays = totalDays * -1;
                        }

                        if (totalDays > 365)
                        {
                            dateError = true;
                            dateCount = totalDays;
                        }
                    }

                    bool timeSpanError = false;

                    if (timeSpan == null && !chkUseOptionalDate.Visible)
                    {
                        timeSpanError = true;
                    } 
                    
                    if (timeSpan == null && chkUseOptionalDate.Visible && chkUseOptionalDate.Checked)
                    {
                        timeSpanError = true;
                    }

                    if(timeSpanError)
                    {
                        AddNotificationError("Please enter a valid date.");
                        return;
                    }
                }
                else
                {
                    DateTimeCollection advanceCal = caladvancedDates.SelectedDates;

                    if(advanceCal.Count > 365)
                    {
                        dateError = true;
                        dateCount = (double)advanceCal.Count;
                    }

                }

                if (dateError)
                {
                    AddNotificationError($"Range count {dateCount.ToString()} days.  Please pick a range of 365 days or less.");
                    return;
                }

            }

            //limit number of locations
            if (CurrentSettings.Report.HasSetting(ReportSettingType.Locations))
            {
                int count = lbSelectedLocations.Items.Count;
                if(count > 35)
                {
                    AddNotificationError($"{count} Selected. Please reduce number of selected locations to 35 or under.");
                    return;
                }
            }

            //skip required check for account type based on report
            //TODO Make this a setting. This is a quick fix for a bug.
            bool checkAccount = true; 
            if(CurrentSettings.Report.ReportId?.ToUpper() == "791D9D8C-6170-430E-873F-F36466A2745D" 
                || CurrentSettings.Report.ReportId?.ToUpper() == "9B655B08-ACD7-4041-939E-13C3202D1A67"
                || CurrentSettings.Report.ReportId?.ToUpper() == "73D066CC-5AD5-442D-B1DD-645AA75EB4A8")
            {
                checkAccount = false;
            }

            //TODO: this is insanely gross. Joe is putting a feature in. don't do this again.
            if ((CurrentSettings.Report.ReportId?.ToUpper() == "33DA5506-8FEB-4CD8-83CC-E8C08E98FFE8"
                || CurrentSettings.Report.ReportId?.ToUpper() == "15CB81EC-CB00-41F7-9A40-30F14E68C38C")
                && atpSearch.LocalTypeId == null)
            {
                AddNotificationError("Please select a Chargeable Account Type.");
                return;
            }

            // if the chargeable account type is required, and nothing is selected
            if ((int.Parse(CurrentSettings.Report.SettingValue(ReportSettingType.AccountType, "0")) == 2 ||
                int.Parse(CurrentSettings.Report.SettingValue(ReportSettingType.AccountType, "0")) == 3 ||
                int.Parse(CurrentSettings.Report.SettingValue(ReportSettingType.AccountType, "0")) == 4) && atpSearch.LocalTypeId == null && checkAccount)
            {
                AddNotificationError("Please select a Chargeable Account Type.");
                return;
            }          
            //if device drop down is visible require a selection
            else if(CurrentSettings.Report.HasSetting(ReportSettingType.Origin) && string.IsNullOrEmpty(DeviceDropDown.SelectedValue))
            {
                AddNotificationError("Please select a Device for this report.");
                return;
            }
            else
            {
                if (Page.IsValid)
                {

                    FillSettings();
                    //reporting services report, show the viewer
                    Response.Redirect("~/Web/Reporting/ViewReport.aspx");
                }
            }
        }

        private ReportSettings CurrentSettings
        {
            get
            {
                ReportSettings settings = (ReportSettings)Session["ReportSettings"];
                if (settings == null)
                {
                    settings = new ReportSettings();
                    settings.CompanyIdentifier = CurrentCompany.CompanyIdentifier;
                    Session["ReportSettings"] = settings;
                }
                return settings;
            }
        }

        private string CreateLocationsXML(ListBox lstLocations)
        {
            StringWriter stringWriter = new StringWriter();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlWriter.Create(stringWriter, settings);
            writer.WriteStartElement("locations");
            if (lstLocations.Items.Count > 0)
            {
                foreach (ListItem location in lstLocations.Items)
                {
                    writer.WriteStartElement("location");
                    writer.WriteAttributeString("locationIdentifier", location.Value);
                    writer.WriteAttributeString("locationName", location.Text);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.Flush();
            writer.Close();
            stringWriter.Flush();
            return stringWriter.ToString();
        }

        private string CreateItemsXML(ListBox lstItems)
        {
            StringWriter stringWriter = new StringWriter();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlWriter.Create(stringWriter, settings);
            writer.WriteStartElement("items");
            if (lstItems.Items.Count > 0)
            {
                foreach (ListItem item in lstItems.Items)
                {
                    writer.WriteStartElement("item");
                    writer.WriteAttributeString("itemIdentifier", item.Value);
                    writer.WriteAttributeString("itemName", item.Text);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.Flush();
            writer.Close();
            stringWriter.Flush();
            return stringWriter.ToString();
        }

        private string CreateLocationsList(ListBox lstLocations)
        {
            string locationList = String.Empty;
            int count = 0;
            foreach (ListItem location in lstLocations.Items)
            {
                locationList += location.Text + ", ";
                count++;
            }
            if (count > 0)
            {
                return locationList.Substring(0, locationList.Length - 2);
            }
            else
            {
                return String.Empty;
            }
        }

        private string CreateItemsList(ListBox lstItems)
        {
            string itemList = String.Empty;
            int count = 0;
            foreach (ListItem item in lstItems.Items)
            {
                itemList += $"|{item.Text}|";
                count++;
            }
            if (count > 0)
            {
                return itemList;
            }

            return string.Empty;
        }
        
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/Reporting/Default.aspx");
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableLocations.Items[i];

                lbSelectedLocations.Items.Insert(0, Item);
                lbAvailableLocations.Items.Remove(Item);
            }

            SortListBoxes(lbSelectedLocations);
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableLocations.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedLocations.Items.Insert(0, Item);
                    lbAvailableLocations.Items.Remove(Item);
                }
            }

            SortListBoxes(lbSelectedLocations);
        }

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedLocations.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedLocations.Items.Remove(Item);
                    lbAvailableLocations.Items.Insert(0, Item);
                }
            }

            SortListBoxes(lbAvailableLocations);
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedLocations.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedLocations.Items[i];

                lbSelectedLocations.Items.Remove(Item);
                lbAvailableLocations.Items.Insert(0, Item);
            }

            SortListBoxes(lbAvailableLocations);
        }

        private void SortListBoxes(ListBox lb)
        {
            int maxFileCount = 0;
            SortedList sl = new SortedList();

            StringBuilder sb = new StringBuilder();
            foreach (ListItem Item in lb.Items)
            {
                sl.Add(Item.Text + "-" + Item.Value, Item);
                if (maxFileCount < 5)
                {
                    sb.Append(Item.Text);
                    maxFileCount++;
                }
            }
            
            Session["selectedValue"] = sb.ToString();
            lb.Items.Clear();

            for (int i = 0; i <= sl.Count - 1; i++)
            {
                lb.Items.Add((ListItem)sl.GetByIndex(i));
            }
        }
        
        private void FillSettings()
        {
            string timeSetting = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyId(base.CompanyId, "ReportTime");
            Common.API.ReportSettings settings = CurrentSettings;


            if (rowStartMonth.Visible)
            {
                settings.StartDate = new DateTime(rmypStartMonth.SelectedDate.Value.Year, rmypStartMonth.SelectedDate.Value.Month, 1).ToShortDateString();

                settings.EndDate = new DateTime(rmypEndMonth.SelectedDate.Value.Year, rmypEndMonth.SelectedDate.Value.Month, DateTime.DaysInMonth(rmypEndMonth.SelectedDate.Value.Year, rmypEndMonth.SelectedDate.Value.Month)).ToShortDateString();
            }
            else
            {
                // Get parameters from form.
                if (rowOrderAmount.Visible)
                {
                    settings.OrderAmount = txtOrderAmount.Text;
                }

                if (rowStartDate.Visible)
                {
                    settings.StartDate = txtStartDate.SelectedDate.Value.ToShortDateString();
                }

                if (rowEndDate.Visible)
                {
                    settings.EndDate = txtEndDate.SelectedDate.Value.ToShortDateString();
                }

                if (ddlStartTime.Visible)
                {
                    settings.StartTime = ddlStartTime.SelectedValue;
                }

                if (ddlEndTime.Visible)
                {
                    settings.StartTime = ddlStartTime.SelectedValue;
                    settings.EndTime = ddlEndTime.SelectedValue;
                }

                if ((timeSetting == "true" && ddlStartTime.Visible) && !rowEndDate.Visible && !rowEndTime.Visible)
                {
                    settings.EndTime = "23:59:59.997";
                    DateTime temp = DateTime.Now;
                    if (!DateTime.TryParse(settings.StartDate, out temp))
                    {
                        temp = DateTime.Now;
                    }
                    DateTime temp2 = temp.AddDays(0);
                    settings.EndDate = temp2.ToShortDateString();
                }

                if(!rowStartDate.Visible)
                {
                    settings.StartDate = null;
                }

                if(!rowEndDate.Visible)
                {
                    settings.EndDate = null;
                }

                if (!txtStartDate.Visible)
                {
                    settings.StartDate = null;
                    if (!tbSchedulingEmailAndFtp.Visible)
                    {
                        settings.StartTime = null;
                    }
                }
                if (!txtEndDate.Visible)
                {
                    settings.EndDate = null;
                    if (!tbSchedulingEmailAndFtp.Visible)
                    {
                        settings.EndTime = null;
                    }
                }
            }

            if (rowPLUStart.Visible && rowPLUEnd.Visible)
            {
                if (txtStartPLU.Text.Length > 0)
                {
                    settings.PLUStart = txtStartPLU.Text;
                }
                else
                {
                    settings.PLUStart = " ";
                }

                if (txtEndPLU.Text.Length > 0)
                {
                    settings.PLUEnd = txtEndPLU.Text;
                }
                else
                {
                    settings.PLUEnd = " ";
                }
            }

            if (rowSortBy.Visible)
            {
                settings.SortByField = ddlSortBy.SelectedItem.Text;
            }

            if (rowCompany.Visible)
            {
                settings.SelectedCompanyIdentifier = ddlCompany.SelectedValue;
            }

            if (rowLocation.Visible)
            {
                Locations loc = Locations.GetLocation(base.CurrentCompany.CompanyId, ddlLocation.SelectedValue);

                if (!string.IsNullOrEmpty(loc.LocationId))
                {
                    Session["LocationId"] = loc.LocationId;
                    CurrentUser.SetLastLocationId(loc.LocationId);
                }

                settings.Location = ddlLocation.SelectedValue;
                settings.ReportParamLocation = ddlLocation.SelectedItem.Text;
            }

            if(rowMultiChargeableAccountTypes.Visible)
			{
                settings.ChargeableAccountTypeIds = new List<string>();
                foreach(ListItem item in listSelectedAccounts.Items)
				{
                    settings.ChargeableAccountTypeIds.Add(item.Value);
				}
            }

            if (rowLocations.Visible)
            {
                settings.Locations = CreateLocationsXML(lbSelectedLocations);
                settings.ReportParamLocation = CreateLocationsList(lbSelectedLocations);
            }

            if (itemFields.Visible)
            {
                settings.Items = CreateItemsXML(lbSelectedItemFields);
                settings.ReportParamItem = CreateItemsList(lbSelectedItemFields);
            }

            if (rowCategories.Visible)
            {
                settings.Categories = CreateCategoriesXML(lbSelectedCategories);
            }

            settings.Format = ddlFormats.Text;
            settings.Units = ddlUnits.SelectedValue;

            if (rowDetails.Visible)
            {
                settings.Details = chkDetails.Checked.ToString();
                rowOrderAmount.Visible = true;
            }
            else
            {
                rowOrderAmount.Visible = false;
            }

            if (rowIncludeCancelledOrders.Visible)
            {
                settings.IncludeCancelledOrders = chkIncludeCancelledOrders.Checked;
            }

            if (rowDataLabels.Visible)
            {
                settings.ReportParamDataLabels = chkDataLabels.Checked.ToString().ToLower();
            }

            settings.ItemClassId = icpItemClass.ItemClassId;

            if (icpInv.InventoryClassId != null)
            {
                settings.InventoryClassId = icpInv.InventoryClassId.Value;
            }
            else
            {
                settings.InventoryClassId = Guid.Empty;
            }

            settings.CompanyIdentifier = base.CurrentCompany.CompanyIdentifier;

            if (Session["reportName"] != null)
            {
                settings.ReportName = Session["reportName"].ToString();
            }
            else
            {
                if (pbar.SelectedItem != null && !string.IsNullOrEmpty(pbar.SelectedItem.Value))
                {
                    settings.ReportName = pbar.SelectedItem.Value;
                }
            }

            settings.DateRange = ddlDateRanges.SelectedValue;

            System.Guid employeeId;
            if (System.Guid.TryParse(ddlEmployee.SelectedValue, out employeeId))
            {
                settings.EmployeeId = employeeId;
            }
            else
            {
                settings.EmployeeId = System.Guid.Empty;  // Used for "All" employees (or could be no employee, depending on the report)
            }

            // Here parameter will go for dates
            if (rowCompare.Visible)
            {
                if (rowCmpStartDate.Visible)
                {
                    settings.CmpStartDate = txtCmpStartDate.SelectedDate.Value.ToShortDateString();
                }

                if (rowCmpEndDate.Visible)
                {
                    settings.CmpEndDate = txtCmpEndDate.SelectedDate.Value.ToShortDateString();
                }
                if (rowUseOptionalDateLabels.Visible == true && chkUseOptionalDate.Checked)
                {
                    settings.StartDate = txtCmpStartDate.SelectedDate.Value.ToShortDateString();
                    settings.EndDate = txtCmpEndDate.SelectedDate.Value.ToShortDateString();
                }

            }
            if (rowUseOptionalDateLabels.Visible == true)
            {
                if (!chkUseOptionalDate.Checked)
                {
                    settings.StartDate = null;
                    settings.EndDate = null;
                }
            }
            if (rowDetails2.Visible)
            {
                settings.Details2 = chkDetails2.Checked;
            }
            else
            {
                settings.Details2 = null;
            }

            if (rowDetails3.Visible)
            {
                settings.Details3 = chkDetails3.Checked;
            }
            else
            {
                settings.Details3 = null;
            }

            if (rowAccountType.Visible)
            {
                settings.GuestAccountLocalTypeId = atpSearch.LocalTypeId;
                Common.API.GuestAccounts.GuestAccountLocalType localType = atpSearch.GetAccountType();
                if (localType != null)
                {
                    settings.GuestAccountLocalTypeName = localType.Name;
                }
                else
                {
                    settings.GuestAccountLocalTypeName = "";
                }
            }
            else
            {
                settings.GuestAccountLocalTypeId = null;
            }

            if (rowReasonCode.Visible)
            {
                int id;
                if (int.TryParse(ddlReasonCode.SelectedValue, out id))
                {
                    if (id == 0)
                    {
                        settings.ReasonCodeId = null;
                    }
                    else
                    {
                        settings.ReasonCodeId = id;
                    }
                }
                else
                {
                    settings.ReasonCodeId = null;
                }
            }

            if (chkadvancedDates.Visible)
            {
                if (settings.Report.DatesForTable != null)
                {
                    settings.Report.DatesForTable.Clear();
                }
                        
                bool useTime = false;
                if (rowStartTime.Visible) useTime = true;
                if (!chkadvancedDates.Checked)
                {
                    caladvancedDates.FocusedDate = DateTime.Parse(settings.StartDate);
                    caladvancedDates.SelectedDates.SelectRange(DateTime.Parse(settings.StartDate), DateTime.Parse(settings.EndDate));
                }
                foreach (RadDate selDate in caladvancedDates.SelectedDates)
                {
                    if (useTime)
                    {
                        DateTime startTime = DateTime.Parse(settings.StartTime);
                        DateTime endTime = DateTime.Parse(settings.EndTime);
                        AdvancedDate adtoAdd = new AdvancedDate
                        {
                            StartDate = new DateTime(selDate.Date.Year, selDate.Date.Month, selDate.Date.Day, startTime.Hour, startTime.Minute, startTime.Second),
                            EndDate = new DateTime(selDate.Date.Year, selDate.Date.Month, selDate.Date.Day, endTime.Hour, endTime.Minute, endTime.Second)
                        };
                        settings.Report.DatesForTable.Add(adtoAdd);
                    }
                    else
                    {
                        AdvancedDate adtoAdd = new AdvancedDate
                        {
                            StartDate = new DateTime(selDate.Date.Year, selDate.Date.Month, selDate.Date.Day, 00, 00, 00),
                            EndDate = new DateTime(selDate.Date.Year, selDate.Date.Month, selDate.Date.Day, 23, 59, 59)
                        };
                        settings.Report.DatesForTable.Add(adtoAdd);
                    }

                }
                //user has no dates selected, lets give them this weeks data...
                if (settings.Report.DatesForTable == null || settings.Report.DatesForTable.Count == 0)
                {
                    AdvancedDate adtoAdd = new AdvancedDate
                    {
                        StartDate = DateTime.Now,
                        EndDate = DateTime.Now.AddDays(-7)
                    };
                    settings.Report.DatesForTable.Add(adtoAdd);
                }
                settings.StartDate = settings.Report.DatesForTable.Min(x=>x.StartDate).ToShortDateString();
                settings.EndDate = settings.Report.DatesForTable.Max(x => x.EndDate).ToShortDateString();
            }
            if (rowRegisterNumber.Visible && rowTransactionRange.Visible)
            {
                if (txtRegisterNumber.Text.Length > 0)
                {
                    string regNumber = "000" + txtRegisterNumber.Text;
                    settings.RegisterNumber = regNumber.Substring(regNumber.Length - 3);
                }
                else
                {
                    settings.RegisterNumber = string.Empty;
                }

                settings.TransactionRangeBegin = txtTransactionBegin.Text;
                settings.TransactionRangeEnd = txtTransactionEnd.Text;
            }
            else
            {
                settings.RegisterNumber = null;
                settings.TransactionRangeBegin = null;
                settings.TransactionRangeEnd = null;
            }

            if(rowPopulation.Visible)
            {
                settings.Population = txtPopulation.Text;
            }
            else
            {
                settings.Population = null;
            }

            if (rowOrigin.Visible)
                settings.Origin = DeviceDropDown.SelectedItem.Value;
            else
                settings.Origin = null;

            

            //Zed sanity check. Clear time values from settings if UI time selectors are not visible
            //Was having ranges from 10:30 am to 23:59:59 pm instead of all day and Employee Schedule report would show 
            //blank when there was data present
            if (!rowStartTime.Visible) 
            {
                settings.StartTime = "00:00:00";
                settings.EndTime = "23:59:59.997";
            }
            settings.UserId = new Guid(CurrentUser.UserId);

            if (ddlFromReconcileDate.Visible)
            {
                if (CurrentSettings.ReconcileFromDate != null)
                {
                    settings.StartDate = CurrentSettings.ReconcileFromDate;
                }
            }
            if (ddlToReconcileDate.Visible)
            {
                if (CurrentSettings.ReconcileToDate != null)
                {
                    settings.EndDate = CurrentSettings.ReconcileToDate;
                }
            }
        }

        private void SetScheduleOrEmailReportExportFileTypeSecurity()
        {
            if (CurrentUser.GetRights(Permissions.Reporting_ExportPdf) == PermissionRights.None)
            {
                rblFileTypes.Items.Remove(rblFileTypes?.Items.Cast<ListItem>().First(item => ReportSettings.ReportRenderFormat.PDF == (ReportSettings.ReportRenderFormat)Convert.ToInt32(item.Value)));
            }

                if (CurrentUser.GetRights(Permissions.Reporting_ExportExcel) != PermissionRights.None)
                {
                    rblFileTypes.SelectedValue = rblFileTypes?.Items.Cast<ListItem>().First(item => ReportSettings.ReportRenderFormat.Excel == (ReportSettings.ReportRenderFormat)Convert.ToInt32(item.Value)).Value;
                }

            if (CurrentUser.GetRights(Permissions.Reporting_ExportExcel) == PermissionRights.None)
            {
                rblFileTypes.Items.Remove(rblFileTypes?.Items.Cast<ListItem>().First(item => ReportSettings.ReportRenderFormat.Excel == (ReportSettings.ReportRenderFormat)Convert.ToInt32(item.Value)));
            }

                if (CurrentUser.GetRights(Permissions.Reporting_ExportPdf) == PermissionRights.None && CurrentUser.GetRights(Permissions.Reporting_ExportWord) != PermissionRights.None)
                {
                    rblFileTypes.SelectedValue = rblFileTypes?.Items.Cast<ListItem>().First(item => ReportSettings.ReportRenderFormat.Word == (ReportSettings.ReportRenderFormat)Convert.ToInt32(item.Value)).Value;
                }


            rblFileTypes.Items.Remove(rblFileTypes?.Items.Cast<ListItem>().First(item => ReportSettings.ReportRenderFormat.Word == (ReportSettings.ReportRenderFormat)Convert.ToInt32(item.Value)));
            


            if (rblFileTypes.Items.Count == 0)
            {
                btnShowSchedule.Visible = false;
                btnShowEmail.Visible = false;
            }
            else if(rblFileTypes.SelectedItem == null)
            {
                rblFileTypes.SelectedIndex = 0;
            }
        }

        protected void btnScheduleReport_Click(object sender, EventArgs e)
        {
            lblUniqueError.Visible = false;
            // Make sure page is valid first.
            if (!Page.IsValid)
                return;

            bool nameIsUnique = true;
            bool _validateName = (bool)Session["validateName"];
            if (_validateName)
            {
                DataSet ds = Common.API.Reports.GetScheduledReports(new Guid(base.CurrentUser.UserId), Session["reportName"].ToString(), new Guid(base.CompanyId), null);
                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    foreach (DataRow row in dt.Rows)
                    {
                        string name = row["name"].ToString();
                        if (name == txtName.Text)
                        {
                            nameIsUnique = false;
                            break;
                        }
                    }
                }
            }            

            if (!nameIsUnique)
            {
                lblUniqueError.Visible = true;
                return;
            }

            Session["validateName"] = true;

            if (!schedulePicker.IsValid(true))
            {
                return;
            }

            // Save away the settings to the db...
            try
            {
                Common.API.Reports.ScheduledReportDeliveryMethod deliveryMethod = (Gateway.Common.API.Reports.ScheduledReportDeliveryMethod)Convert.ToInt32(ddlDeliveryMethod.SelectedValue);

                string ftpAddress = tbFtpAddress.Text.Trim();
                string ftpUsername = tbFtpUsername.Text.Trim();
                string ftpPassword = tbFtpPassword.Text.Trim();

                bool isFtpSecure = cbIsSecureFtp.Checked;

                string responseMessage = string.Empty;

                if (deliveryMethod == Common.API.Reports.ScheduledReportDeliveryMethod.Ftp )
                {
                    bool isValid = false;
                    isValid = NEXTEP.Common.Utilities.Ftp.ValidateConnectionInformation(ftpAddress, ftpUsername, ftpPassword, isFtpSecure, out responseMessage);

                    if (!isValid)
                    {
                        lblError.Text = string.Format("The FTP information entered is not valid: {0}", responseMessage);
                        lblError.Visible = true;
                        pnlError.Visible = true;
                        return;
                    }
                }

                if (deliveryMethod == Common.API.Reports.ScheduledReportDeliveryMethod.Sftp)
                {
                     ftpAddress = tbSftpAddress.Text.Trim();
                     ftpUsername = tbSftpUsername.Text.Trim();
                     ftpPassword = tbSftpPassword.Text.Trim();

                    bool isValid = false;
                    isValid = SFTPUtility.ValidateConnection(ftpAddress, ftpUsername, ftpPassword, null);

                    if (!isValid)
                    {
                        lblError.Text = string.Format("The SFTP information entered is not valid: {0}", responseMessage);
                        lblError.Visible = true;
                        pnlError.Visible = true;
                        return;
                    }
                }

                FillSettings();
                string emails = txtEmails.Text.Replace("\n", "").Replace("\r", "");
                Common.API.Scheduling.Schedule schedule = schedulePicker.GetSchedule();
                if (ViewState["schedulename"] != null)
                {
                    Common.API.Reports.UpdateScheduledReport(new Guid(base.UserId), ViewState["schedulename"].ToString(),
                        CurrentSettings.ReportName, new Guid(base.CompanyId),
                        schedule, deliveryMethod, emails,
                        ftpAddress, ftpUsername, ftpPassword, isFtpSecure, Convert.ToInt32(rblFileTypes.SelectedValue), CurrentSettings.ToXml(), txtName.Text);
                }
                else
                {
                    Common.API.Reports.AddScheduledReport(new Guid(base.UserId), txtName.Text,
                        CurrentSettings.ReportName, new Guid(base.CompanyId),
                        schedule, deliveryMethod, emails,
                        ftpAddress, ftpUsername, ftpPassword, isFtpSecure, Convert.ToInt32(rblFileTypes.SelectedValue), CurrentSettings.ToXml());
                }

                BindScheduledReports();
                CancelScheduleOrEmail();
                ShowScheduled(true);
                txtName.Text = String.Empty;

                ViewState["schedulename"] = null;

                ShowScheduled(true);
            }
            catch (System.Data.SqlClient.SqlException)
            {
                //name was probably already in use.
                string oldName = txtName.Text;
                txtName.Text = String.Empty;
                validname.Validate();
                txtName.Text = oldName;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void btnShowSchedule_Click(object sender, EventArgs e)
        {
            ShowScheduleControls(null);
        }

        protected void btnEmailReport_Click(object sender, EventArgs e)
        {
            try
            {
                FillSettings(); //Populate report settings
                string reportOnDemandEmailSubject = string.Format("mynextep Reports On-Demand: {0}", CurrentSettings.ReportName);
                ReportSettings.ReportRenderFormat fileFormat = (ReportSettings.ReportRenderFormat)Convert.ToInt32(rblFileTypes.SelectedValue);
                string reportOnDemandEmailBody = EmailTemplateManager.GetTemplate(EmailTemplate.ReportOnDemand)
                                                .Replace("#REPORTNAME", CurrentSettings.ReportName)
                                                .Replace("#FILETYPE", fileFormat.ToString())
                                                .Replace("#SENDERNAME", base.UserFullName);

                string fileExtension = ".pdf";
                switch (fileFormat)
                {
                    case ReportSettings.ReportRenderFormat.Excel:
                        fileExtension = ".xls";
                        break;
                    case ReportSettings.ReportRenderFormat.Word:
                        fileExtension = ".doc";
                        break;
                    case ReportSettings.ReportRenderFormat.Tab:
                        fileExtension = ".txt";
                        break;
                    case ReportSettings.ReportRenderFormat.CSV:
                        fileExtension = ".txt";
                        break;
                }

                //Render the report in memory and save as an attachment                
                byte[] reportBytes;

                if ((fileFormat == ReportSettings.ReportRenderFormat.CSV) ||
                    (fileFormat == ReportSettings.ReportRenderFormat.Tab))
                {
                    string tempFilePath = Common.Process.TempFileCleanUp.GetProcess().CreateTempFileForSession(Session.SessionID, "export.tmp");
                    string exportPath = Server.MapPath("~/Web/Reporting/Reports/Export");
                    NEXTEP.Gateway.Common.API.ReportClasses.Export.ExportResults exportResults = ReportUtility.ProcessExport(CurrentSettings, tempFilePath, exportPath);

                    reportBytes = File.ReadAllBytes(tempFilePath);
                }
                else
                {
                    if (CurrentSettings.IsServerReport)
                    {
                        ServerReport serverReport = new ServerReport();
                        reportBytes = ReportUtility.ProcessAndRenderReport(serverReport, CurrentSettings, fileFormat);
                    }
                    else
                    {
                        LocalReport localReport = new LocalReport { ReportPath = CurrentSettings.GetFullFilePath() };
                        reportBytes = ReportUtility.ProcessAndRenderReport(localReport, CurrentSettings, fileFormat);
                    }
                }

                MemoryStream stream = new MemoryStream(reportBytes);
                stream.Seek(0, SeekOrigin.Begin);
                Attachment reportAttachment = new Attachment(stream, string.Format("{0}{1}", CurrentSettings.ReportName, fileExtension));
                List<Attachment> reportAttachments = new List<Attachment> { reportAttachment };

                //Email the report and display success message
                Email.SendEmail(Email.DefaultFromEmail, txtEmails.Text, reportOnDemandEmailSubject, reportOnDemandEmailBody, reportAttachments.Count, reportAttachments);
                Session["EmailReportSuccessMessage"] = string.Format("{0} was executed and emailed as a {1} attachment to:", CurrentSettings.ReportName, fileFormat);
                Session["EmailReportEmails"] = txtEmails.Text;
                Response.Redirect("EmailReportSuccess.aspx", true);
            }
            catch (Exception ex)
            {
                base.HandleException(ex);
            }
        }

        private void FilterFileTypes()
        {
            bool selected = false;
            foreach (ListItem item in rblFileTypes.Items)
            {
                if (CurrentSettings.Report.Formats == Common.API.Reports.ReportFormats.Export)
                {
                    if (item.Value == ((int)ReportSettings.ReportRenderFormat.Tab).ToString())
                    {
                        item.Enabled = true;
                        item.Selected = true;
                    }
                    else
                    {
                        item.Enabled = false;
                        item.Selected = false;
                    }
                }
                else
                {
                    if (item.Value == ((int)ReportSettings.ReportRenderFormat.Tab).ToString())
                    {
                        item.Enabled = false;
                        item.Selected = false;
                    }
                    else
                    {
                        item.Enabled = true;
                        if (!selected)
                        {
                            item.Selected = true;
                            selected = true;
                        }
                    }
                }
            }
        }

        protected void btnShowEmail_Click(object sender, EventArgs e)
        {
            FilterFileTypes();

            tbSchedulingEmailAndFtp.Visible = true;
            trScheduleName.Visible = false;
            trScheduleFequency.Visible = false;
            trFileType.Visible = true;
            trEmails.Visible = true;
            trDeliveryMethod.Visible = false;
            trFtp.Visible = false;
            trSftp.Visible = false;
            btnScheduleReport.Visible = false;
            btnEmailReport.Visible = true;
            trRunReportButtonRow.Visible = false;
            HandleParameters(); //Get the settings for the currently selected report
            lblReportParameters.Text = string.Format("Email Report - {0}", Session["reportName"]);
        }

        protected void btnCancelSchedule_Click(object sender, EventArgs e)
        {
            CancelScheduleOrEmail();
        }

        protected void ddlDeliveryMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList control = (DropDownList)sender;
            if (control.SelectedValue == "0")
            {
                trEmails.Visible = true;
                reqEmails.Enabled = true;

                trFtp.Visible = false;
                tbFtpAddress.Text = string.Empty;
                reqFtpAddress.Enabled = false;
                tbFtpUsername.Text = string.Empty;
                reqFtpUsername.Enabled = false;
                tbFtpPassword.Text = string.Empty;
                reqFtpPassword.Enabled = false;
                cbIsSecureFtp.Checked = false;

                trSftp.Visible = false;
                tbSftpAddress.Text = string.Empty;
                reqSftpAddress.Enabled = false;
                tbSftpUsername.Text = string.Empty;
                reqSftpUsername.Enabled = false;
                tbSftpPassword.Text = string.Empty;
                reqSftpPassword.Enabled = false;
            }
            else if (control.SelectedValue == "1")
            {
                trFtp.Visible = true;
                reqFtpAddress.Enabled = true;
                reqFtpUsername.Enabled = true;
                reqFtpPassword.Enabled = true;

                trSftp.Visible = false;
                tbSftpAddress.Text = string.Empty;
                reqSftpAddress.Enabled = false;
                tbSftpUsername.Text = string.Empty;
                reqSftpUsername.Enabled = false;
                tbSftpPassword.Text = string.Empty;
                reqSftpPassword.Enabled = false;

                trEmails.Visible = false;
                txtEmails.Text = CurrentUser.UserName;
                reqEmails.Enabled = false;
            }
            else if (control.SelectedValue == "2")
            {
                trSftp.Visible = true;
                reqSftpAddress.Enabled = true;
                reqSftpUsername.Enabled = true;
                reqSftpPassword.Enabled = true;

                trFtp.Visible = false;
                tbFtpAddress.Text = string.Empty;
                reqFtpAddress.Enabled = false;
                tbFtpUsername.Text = string.Empty;
                reqFtpUsername.Enabled = false;
                tbFtpPassword.Text = string.Empty;
                reqFtpPassword.Enabled = false;

                trEmails.Visible = false;
                txtEmails.Text = CurrentUser.UserName;
                reqEmails.Enabled = false;
            }
        }

        private void ShowScheduleControls(string name)
        {
            try
            {
                FilterFileTypes();
                schedulePicker.Reset();
                lblUniqueError.Visible = false;
                tbSchedulingEmailAndFtp.Visible = true;
                trScheduleName.Visible = true;
                trScheduleFequency.Visible = true;
                trFileType.Visible = true;
                trEmails.Visible = true;
                btnScheduleReport.Visible = true;
                btnEmailReport.Visible = false;
                trRunReportButtonRow.Visible = false;
                trDeliveryMethod.Visible = true;
                trFtp.Visible = false;
                trSftp.Visible = false;
                txtName.Focus();

                ViewState["schedulename"] = name;
                if (string.IsNullOrWhiteSpace(name))
                {
                    txtName.Text = string.Empty;

                    lblReportParameters.Text = "Create Schedule - " + Session["reportName"];
                }
                else
                {
                    lblReportParameters.Text = string.Format("Update Schedule - {0} ({1})", name, Session["reportName"]);
                    //populate values..
                    DataSet ds = Common.API.Reports.GetScheduledReports(new Guid(base.CurrentUser.UserId), Session["reportName"].ToString(), new Guid(base.CompanyId), name);
                    DataRow dr = ds.Tables[0].Rows[0];
                    ReportSettings settings = new ReportSettings();
                    settings.FromXml(Convert.ToString(dr["Settings"]));
                    Session["ReportSettings"] = settings;
                    HandleParameters(); //load the settings...
                    if (rowLocation.Visible)
                    {
                        try
                        {
                            ddlLocation.SelectedValue = settings.Location;
                        }
                        catch { }
                    }


                    Common.API.Scheduling.Schedule schedule = new Common.API.Scheduling.Schedule(dr);
                    schedulePicker.LoadSchedule(schedule);

                    txtEmails.Text = dr["Emails"].ToString();
                    txtName.Text = name;

                    int i = Convert.ToInt32(dr["Format"]);

                    if (-1 < i)
                    {
                        rblFileTypes.SelectedValue = i.ToString();
                    }

                    if (dr["DeliveryMethod"] != DBNull.Value && Convert.ToInt32(dr["DeliveryMethod"]) == 1)
                    {
                        ddlDeliveryMethod.SelectedValue = "1";
                        tbFtpAddress.Text = dr["FtpAddress"].ToString();
                        tbFtpUsername.Text = dr["FtpUsername"].ToString();
                        tbFtpPassword.Text = NEXTEP.Common.Cryptography.Security.Decrypt(dr["FtpPassword"].ToString(), EncryptionType.Enhanced);
                        cbIsSecureFtp.Checked = Convert.ToBoolean(dr["IsSecureFtp"]);
                        trEmails.Visible = false;
                        reqEmails.Enabled = false;
                        trSftp.Visible = false;
                        trFtp.Visible = true;
                        reqFtpAddress.Enabled = true;
                        reqFtpUsername.Enabled = true;
                        reqFtpPassword.Enabled = true;
                    }

                    if (dr["DeliveryMethod"] != DBNull.Value && Convert.ToInt32(dr["DeliveryMethod"]) == 2)
                    {
                        ddlDeliveryMethod.SelectedValue = "2";
                        tbSftpAddress.Text = dr["FtpAddress"].ToString();
                        tbSftpUsername.Text = dr["FtpUsername"].ToString();
                        tbSftpPassword.Text = NEXTEP.Common.Cryptography.Security.Decrypt(dr["FtpPassword"].ToString(), EncryptionType.Enhanced);
                        trEmails.Visible = false;
                        reqEmails.Enabled = false;
                        trFtp.Visible = false;
                        trSftp.Visible = true;
                        reqSftpAddress.Enabled = true;
                        reqSftpUsername.Enabled = true;
                        reqSftpPassword.Enabled = true;
                    }
                }

                rowDateDefaults.Visible = false;
                rowStartDate.Visible = false;
                rowEndDate.Visible = false;
                advancedDateSelector.Visible = false;
                ///SetFrequencyText();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                CancelScheduleOrEmail();
                ShowScheduled(false);
            }
        }

        private void CancelScheduleOrEmail()
        {
            Session["validateName"] = true;
            ViewState["schedulename"] = null;
            tbSchedulingEmailAndFtp.Visible = false;
            trRunReportButtonRow.Visible = true;
            pnlError.Visible = false;
            lblError.Text = "An error occurred";
            lblReportParameters.Text = Session["reportName"].ToString();

            if (bool.Parse(ViewState["startvisible"].ToString()))
            {
                rowStartDate.Visible = true;
            }
            if (bool.Parse(ViewState["endvisible"].ToString()))
            {
                rowEndDate.Visible = true;
            }

            ddlDeliveryMethod.SelectedIndex = 0;
            tbFtpAddress.Text = string.Empty;
            tbFtpUsername.Text = string.Empty;
            tbFtpPassword.Text = string.Empty;
            tbSftpAddress.Text = string.Empty;
            tbSftpUsername.Text = string.Empty;
            tbSftpPassword.Text = string.Empty;
            cbIsSecureFtp.Checked = false;
            //ddlSchedule.SelectedIndex = 0;
            rblFileTypes.SelectedIndex = 0;
            txtEmails.Text = base.CurrentUser.UserName;
            HandleParameters();
        }

        protected void btnParameters_Click(object sender, EventArgs e)
        {
            trRunReportButtonRow.Visible = true;
            ShowScheduled(false);
        }

        protected void btnScheduled_Click(object sender, EventArgs e)
        {
            ShowScheduled(true);
        }

        private void ShowScheduled(bool showScheduled)
        {
            if (showScheduled)
            {
                tbParams.Visible = false;
                tbScheduled.Visible = true;
                tbSchedulingEmailAndFtp.Visible = false;
                txtName.Text = string.Empty;
            }
            else
            {
                tbParams.Visible = true;
                tbScheduled.Visible = false;
                tbSchedulingEmailAndFtp.Visible = false;
            }
        }

        protected void dgScheduled_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                DeleteSchedule(e.CommandArgument.ToString());
            }
            else if (e.CommandName == "EditReport")
            {
                //pull the schedule up and set the values.
                Session["validateName"] = false;
                ShowScheduled(false);
                ShowScheduleControls(e.CommandArgument.ToString());
            }
        }

        private void DeleteSchedule(string name)
        {
            try
            {
                ViewState["schedulename"] = null;
                Common.API.Reports.DeleteScheduledReport(new Guid(base.UserId), name, Session["reportName"].ToString(), new Guid(base.CompanyId));
                BindScheduledReports();
                ShowScheduled((dgScheduled.Rows.Count > 0));
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        protected void cvdEndTime_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (rowStartDate.Visible && rowEndDate.Visible && txtStartDate.SelectedDate == txtEndDate.SelectedDate)
            {
                // Within the same day, make sure end time is later than start time.
                string startValueTime = ddlStartTime.SelectedValue;
                string endValueTime = ddlEndTime.SelectedValue;
                int startNumberTime = int.Parse(startValueTime.Substring(0, 2)) * 3600 + int.Parse(startValueTime.Substring(3, 2)) * 60 + int.Parse(startValueTime.Substring(6, 2));
                int endNumberTime = int.Parse(endValueTime.Substring(0, 2)) * 3600 + int.Parse(endValueTime.Substring(3, 2)) * 60 + int.Parse(endValueTime.Substring(6, 2));
                args.IsValid = endNumberTime > startNumberTime;
            }
            else
                args.IsValid = true;
        }

        protected void dgScheduled_RowDelete(object sender, EventArgs e)
        {

        }

        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                base.LocationId = Locations.GetLocation(base.CompanyId, ddlLocation.SelectedValue).LocationId;
                Session["selectedValue"] = ddlLocation.SelectedItem;
                icpItemClass.IsLoaded = false;
                icpItemClass.ItemClassId = Guid.Empty;
                icpInv.InventoryClassId = null;

                if (rowCategories.Visible)
                {
                    System.Data.DataTable cDt = ItemClass.GetAllItemsOffered(base.CompanyId, base.CurrentLocation.LocationIdentifier);
                    lbAvailableCategories.Items.Clear();
                    lbAvailableCategories.DataSource = cDt;
                    lbAvailableCategories.DataValueField = "ItemClassId";
                    lbAvailableCategories.DataTextField = "Name";
                    lbAvailableCategories.DataBind();
                    cDt.Dispose();
                    lbSelectedCategories.Items.Clear();

                    if (!string.IsNullOrEmpty(CurrentSettings.Locations))
                    {
                        SelectCategoriesFromXml(lbAvailableCategories);
                    }
                }

                 //Bind device dictionary to device ddl if device ddl is visible
                 Common.API.Reports reportData = new NEXTEP.Gateway.Common.API.Reports(base.CompanyId, Session["reportName"].ToString());
                if (reportData.HasSetting(ReportSettingType.Location) && reportData.HasSetting(ReportSettingType.Origin))
                {
                    BindDeviceDictToDropDown();
                }

                if(reportData.HasSetting(ReportSettingType.ReconileDateRange))
				{
                    BindReconcileDates(null);
				}

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            BindEmployees();
      
        }

        protected void BindDeviceDictToDropDown()
        {
            try
            {
                Dictionary<string, string> deviceDict = new Dictionary<string, string>();
                Common.API.Locations loc = Common.API.Locations.GetLocation(Session["LocationId"].ToString());
                Common.API.Configuration config = new Common.API.Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, CurrentLocation);
                XDocument tmProfile = config.GetXDocument();
                List<XElement> deviceList = new List<XElement>();
                if (tmProfile.Root != null && tmProfile.Root.Elements("FILE").Where(s => s.GetAttribute("name") == "kiosk.xml").FirstOrDefault().Element("kiosks").Elements("kiosk").Where(n => n.GetAttribute("pctype") == "Kiosk") != null)
                {
                    deviceList = tmProfile.Root.Elements("FILE").Where(s => s.GetAttribute("name") == "kiosk.xml").FirstOrDefault().Element("kiosks").Elements("kiosk").Where(n => (n.GetAttribute("pctype").ToLower() == "kiosk" || n.GetAttribute("pctype").ToLower() == "eos") || n.GetAttribute("pctype").ToLower() == "local" || n.GetAttribute("pctype").ToLower() == "pos").ToList();
                }
                foreach (XElement device in deviceList)
                {
                    // prevent duplicate keys 
                    if (!deviceDict.Keys.Contains(device.GetAttribute("pcid")))
                        deviceDict.Add(device.Attribute("pcid").Value, $"{device.Attribute("pcid").Value}--{device.Attribute("pctype").Value}");
                }
                
                deviceDict.Add("Web", "Web--Mobile");

                DeviceDropDown.Items.Clear();
                DeviceDropDown.DataSource = deviceDict;
                DeviceDropDown.DataValueField = "Key";
                DeviceDropDown.DataTextField = "Value";
                DeviceDropDown.DataBind();
                DeviceDropDown.Items.Insert(0, new ListItem("-Select-", ""));
                DeviceDropDown.SelectedValue = "";
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            
        }

        protected void ddlDateRanges_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentSettings.DateRange = ddlDateRanges.SelectedValue;
            SetDateRanges();
        }
        private void SetDateRanges()
        {
            DateTime now = DateTime.Now.Date;

            switch (ddlDateRanges.SelectedValue)
            {
                case "-1":
                    break;
                case "0": //today
                    txtStartDate.SelectedDate = now;
                    txtEndDate.SelectedDate = now;
                    break;
                case "1":
                    txtStartDate.SelectedDate = now.AddDays(-1);
                    txtEndDate.SelectedDate = now.AddDays(-1);
                    break;
                case "2"://this week
                case "3": //last week
                    int dif = (int)now.DayOfWeek;//get dif of day since monday this week. (assuming weeks are mon-sun)
                    if (dif == 0)
                    {
                        dif = 6;
                    }
                    else
                    {
                        dif--;
                    }
                    now = now.AddDays(dif * -1);//get to this monday
                    if (ddlDateRanges.SelectedValue == "3")
                    {
                        now = now.AddDays(-7);//go to the prior monday
                    }
                    txtStartDate.SelectedDate = now;
                    txtEndDate.SelectedDate = now.AddDays(6);
                    break;
                case "4": //this month
                    DateTime firstDayOfMonth = now.AddDays((double)(-1.0 * now.Day) + 1.0);
                    txtStartDate.SelectedDate = firstDayOfMonth;
                    txtEndDate.SelectedDate = firstDayOfMonth.AddMonths(1).AddDays(-1);
                    break;
                case "5": //last month
                    double days = (double)(-1.0 * now.Day) + 1.0;
                    DateTime firstDayOfLastMonth = now.AddDays(days).AddMonths(-1);
                    txtStartDate.SelectedDate = firstDayOfLastMonth;
                    txtEndDate.SelectedDate = firstDayOfLastMonth.AddMonths(1).AddDays(-1);
                    break;
                case "6": //this quarter
                case "7"://last quarter
                         //quarters start on months 1,4,7,and 10
                    int monthDif = ((now.Month - 1) % 3);
                    now = now.AddMonths(monthDif * -1);

                    if (ddlDateRanges.SelectedValue == "7")
                    {
                        now = now.AddMonths(-3);
                    }

                    DateTime firstDayOfQuarter = now.AddDays((double)(-1.0 * now.Day) + 1.0);
                    txtStartDate.SelectedDate = firstDayOfQuarter;
                    txtEndDate.SelectedDate = firstDayOfQuarter.AddMonths(3).AddDays(-1);

                    break;
            }


                if (DateLooseSelection.Visible)
                {

                    caladvancedDates.FocusedDate = DateTime.Parse("01/01/2002");//just an older date to force cal to shift...
                    //TimeSpan totalDaysVisible = caladvancedDates.CalendarView.ViewEndDate.Date - caladvancedDates.CalendarView.ViewStartDate.Date;
                    //TimeSpan totalSpanofDays = txtEndDate.SelectedDate.Value - txtEndDate.SelectedDate.Value;
                    //TimeSpan test11 = caladvancedDates.CalendarView.ViewStartDate.Date - txtStartDate.SelectedDate.Value;
                    //double daysdiff = (totalSpanofDays.TotalDays - totalDaysVisible.TotalDays);
                    //DateTime datetouse = txtStartDate.SelectedDate.Value;
                    //if (test11.TotalDays < 0)
                    //{
                    //    datetouse = txtStartDate.SelectedDate.Value.AddDays(test11.TotalDays).AddDays(totalSpanofDays.TotalDays *-1);
                    //}
                    caladvancedDates.FocusedDate = txtStartDate.SelectedDate.Value;
                    caladvancedDates.SelectedDates.SelectRange(txtStartDate.SelectedDate.Value, txtEndDate.SelectedDate.Value);


                }

        }

        private void SetCmpDateRanges()
        {
            DateTime now = DateTime.Now.Date;

            switch (ddlCmpDateRanges.SelectedValue)
            {
                case "-1":
                    break;
                case "0": //today
                    txtCmpStartDate.SelectedDate = now;
                    txtCmpEndDate.SelectedDate = now;
                    break;
                case "1":
                    txtCmpStartDate.SelectedDate = now.AddDays(-1);
                    txtCmpEndDate.SelectedDate = now.AddDays(-1);
                    break;
                case "2"://this week
                case "3": //last week
                    int dif = (int)now.DayOfWeek;//get dif of day since monday this week. (assuming weeks are mon-sun)
                    if (dif == 0)
                    {
                        dif = 6;
                    }
                    else
                    {
                        dif--;
                    }
                    now = now.AddDays(dif * -1);//get to this monday
                    if (ddlCmpDateRanges.SelectedValue == "3")
                    {
                        now = now.AddDays(-7);//go to the prior monday
                    }
                    txtCmpStartDate.SelectedDate = now;
                    txtCmpEndDate.SelectedDate = now.AddDays(6);
                    break;
                case "4": //this month
                    DateTime firstDayOfMonth = now.AddDays((double)(-1.0 * now.Day) + 1.0);
                    txtCmpStartDate.SelectedDate = firstDayOfMonth;
                    txtCmpEndDate.SelectedDate = firstDayOfMonth.AddMonths(1).AddDays(-1);
                    break;
                case "5": //last month
                    double days = (double)(-1.0 * now.Day) + 1.0;
                    DateTime firstDayOfLastMonth = now.AddDays(days).AddMonths(-1);
                    txtCmpStartDate.SelectedDate = firstDayOfLastMonth;
                    txtCmpEndDate.SelectedDate = firstDayOfLastMonth.AddMonths(1).AddDays(-1);
                    break;
                case "6": //this quarter
                case "7"://last quarter
                         //quarters start on months 1,4,7,and 10
                    int monthDif = ((now.Month - 1) % 3);
                    now = now.AddMonths(monthDif * -1);

                    if (ddlCmpDateRanges.SelectedValue == "7")
                    {
                        now = now.AddMonths(-3);
                    }

                    DateTime firstDayOfQuarter = now.AddDays((double)(-1.0 * now.Day) + 1.0);
                    txtCmpStartDate.SelectedDate = firstDayOfQuarter;
                    txtCmpEndDate.SelectedDate = firstDayOfQuarter.AddMonths(3).AddDays(-1);
                    break;
            }

            CurrentSettings.CmpStartDate = txtCmpStartDate.SelectedDate.Value.ToShortDateString();
            CurrentSettings.CmpEndDate = txtCmpEndDate.SelectedDate.Value.ToShortDateString();
        }

        protected void pbar_ItemDataBound(object sender, RadPanelBarEventArgs e)
        {
            if (e.Item.Level == 1)
            {
                e.Item.ToolTip = e.Item.NavigateUrl;
            }
            e.Item.NavigateUrl = null;
        }

        protected void ddlCmpDateRanges_SelectedIndexChanged(object sender, EventArgs e)
        {

            CurrentSettings.CmpDateRange = ddlCmpDateRanges.SelectedValue;
            SetCmpDateRanges();
        }


        private string CreateCategoriesXML(ListBox lstCategory)
        {
            StringWriter stringWriter = new StringWriter();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlWriter.Create(stringWriter, settings);
            writer.WriteStartElement("categories");
            if (lstCategory.Items.Count > 0)
            {
                foreach (ListItem category in lstCategory.Items)
                {
                    writer.WriteStartElement("category");
                    writer.WriteAttributeString("itemclassid", category.Value);
                    writer.WriteAttributeString("Name", category.Text);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.Flush();
            writer.Close();
            stringWriter.Flush();
            return stringWriter.ToString();
        }

        private void SelectCategoriesFromXml(ListBox lstCategory)
        {
            if (!string.IsNullOrEmpty(CurrentSettings.Categories))
            {
                XmlDocument oDoc = new XmlDocument();
                oDoc.LoadXml(CurrentSettings.Categories);
                XmlElement oElement = oDoc.DocumentElement;
                XmlNodeList oNodeList = oElement.SelectNodes("//category");

                foreach (XmlNode oNode in oNodeList)
                {
                    XmlAttribute oAttribute = oNode.Attributes["itemclassid"];

                    for (int i = lstCategory.Items.Count - 1; i >= 0; i--)
                    {
                        ListItem Item = lstCategory.Items[i];

                        if (oAttribute.Value == Item.Value)
                        {
                            lbSelectedLocations.Items.Add(Item);
                            lstCategory.Items.Remove(Item);
                        }
                    }
                }
            }
        }


        protected void btnAddAllC_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableCategories.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableCategories.Items[i];

                lbSelectedCategories.Items.Insert(0, Item);
                lbAvailableCategories.Items.Remove(Item);
            }

            SortListBoxes(lbSelectedCategories);
        }


        protected void btnAddC_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableCategories.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableCategories.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedCategories.Items.Insert(0, Item);
                    lbAvailableCategories.Items.Remove(Item);
                }
            }

            SortListBoxes(lbSelectedCategories);
        }


        protected void btnRemoveAllC_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedCategories.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedCategories.Items[i];

                lbSelectedCategories.Items.Remove(Item);
                lbAvailableCategories.Items.Insert(0, Item);
            }

            SortListBoxes(lbAvailableCategories);
        }

        protected void btnRemoveC_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedCategories.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedCategories.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedCategories.Items.Remove(Item);
                    lbAvailableCategories.Items.Insert(0, Item);
                }
            }

            SortListBoxes(lbAvailableCategories);
        }

        protected void chkDetails_CheckedChanged(object sender, EventArgs e)
        {
            Common.API.Reports reportData = new NEXTEP.Gateway.Common.API.Reports(base.CompanyId, Session["reportName"].ToString());

            if (!chkDetails.Checked)
            {
                rowOrderAmount.Visible = false;
            }
            else if (!chkDetails.Checked && !reportData.HasSetting(ReportSettingType.OrderAmount))
            {
                rowOrderAmount.Visible = false;
            }

            else if (chkDetails.Checked && reportData.HasSetting(ReportSettingType.OrderAmount))
            {
                rowOrderAmount.Visible = true;
            }

        }

        protected void atpSearch_OnSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            SetDetails2BasedOnAccountTypeSearch();
            CurrentSettings.GuestAccountLocalTypeId = atpSearch.LocalTypeId;
            BindReasonCodes();
        }

        private void SetDetails2BasedOnAccountTypeSearch()
        {
            Common.API.Reports reportData = new NEXTEP.Gateway.Common.API.Reports(base.CompanyId, Session["reportName"].ToString());

            if (reportData.HasSetting(ReportSettingType.Details2))
            {
                //if account type is used then details 2 is only visible when account type is selected and is a usage account
                rowDetails2.Visible = false;

                if (atpSearch.LocalTypeId != null)
                {
                    Common.API.GuestAccounts.GuestAccountLocalType localType = atpSearch.GetAccountType();
                    if (localType != null && localType.UsageType == Common.API.GuestAccounts.GuestAccountLocalUsageType.IncliningBalance)
                    {
                        if (reportData.ReportFileName.Contains("ExternalTenderAccountOrders"))
                        {
                            rowDetails2.Visible = (CurrentUser.GetRights(Permissions.Accounts_ChargeableAccountIncliningBalanceCredit) == PermissionRights.Full);
                        }
                        else
                        {
                            rowDetails2.Visible = true;
                        }
                    }
                }

                // if the chargeable account type is required and a selection has been made, set the ShowLoading function
                if (atpSearch.LocalTypeId != null && int.Parse(CurrentSettings.Report.SettingValue(ReportSettingType.AccountType, "0")) == 2)
                {
                    btnRunReport.OnClientClick = "ShowLoading('Loading...');";
                }
                else
                {   // the required field is not valid and the report will not run, do not initiate the ShowLoading function
                    btnRunReport.OnClientClick = null;
                }

                // show the details2 checkbox for this report when selected // This is to override the logic above when it can be shown regardless of details 2
                if (reportData.Name.Contains("Chargeable Account List") 
                    || reportData.Name.Contains("Declining Balance Ending Balance Detail Report")
                    || reportData.Name.Contains("Chargeable Account Activity"))
                {
                    rowDetails2.Visible = true;
                }
                
                if (reportData.Name.Contains("Reward Balance List"))
                {
                    rowDetails2.Visible = true;
                }
            }
        }

        protected void ddlMinutestoShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentSettings.MinuteSelectionValue = ddlMinutestoShow.SelectedValue.ToString();
        }

        protected void chkUseOptionalDate_CheckedChanged(object sender, EventArgs e)
        {
            if (rowUseOptionalDateLabels.Visible == true && chkUseOptionalDate.Checked)
            {
                rowCompare.Visible = true;
                rowCmpStartDate.Visible = true;
                rowCmpEndDate.Visible = true;
            }
            else
            {
                rowCompare.Visible = false;
                rowCmpStartDate.Visible = false;
                rowCmpEndDate.Visible = false;
            }
            FillDateDefaults();
        }

        protected void btnAddAllItemFields_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableItemFields.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableItemFields.Items[i];

                lbSelectedItemFields.Items.Insert(0, Item);
                lbAvailableItemFields.Items.Remove(Item);
            }

            SortListBoxes(lbSelectedItemFields);
        }

        protected void btnAddItemFields_Click(object sender, EventArgs e)
        {
            for (int i = lbAvailableItemFields.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbAvailableItemFields.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedItemFields.Items.Insert(0, Item);
                    lbAvailableItemFields.Items.Remove(Item);
                }
            }

            SortListBoxes(lbSelectedItemFields);

        }

        protected void btnRemoveItemFields_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedItemFields.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedItemFields.Items[i];

                if (Item.Selected == true)
                {
                    lbSelectedItemFields.Items.Remove(Item);
                    lbAvailableItemFields.Items.Insert(0, Item);
                }
            }

            SortListBoxes(lbAvailableItemFields);
        }

        protected void btnRemoveAllItemFields_Click(object sender, EventArgs e)
        {
            for (int i = lbSelectedItemFields.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = lbSelectedItemFields.Items[i];

                lbSelectedItemFields.Items.Remove(Item);
                lbAvailableItemFields.Items.Insert(0, Item);
            }

            SortListBoxes(lbAvailableItemFields);
        }

        protected void ddlSortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["SortByField"] = ddlSortBy.SelectedValue;
        }

        protected void btnclearLoose_Click(object sender, EventArgs e)
        {
            ddlDateRanges.SelectedIndex = 0;
            caladvancedDates.SelectedDates.Clear();
            caladvancedDates.FocusedDate = DateTime.Now;
        }

        protected void chkadvancedDates_CheckedChanged(object sender, EventArgs e)
        {
            DateLooseSelection.Visible = chkadvancedDates.Checked;
            HandleParameters();
            FillSettings();
        }

        protected void cvPopulation_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if(rowPopulation.Visible && args.Value.Length > 0)
            {
                int population = 0;
                if(int.TryParse(args.Value, out population))
                {
                    args.IsValid = population > 0;
                }
                else
                {
                    args.IsValid = false;
                }
            }
            else
            {
                args.IsValid = false;
            }
        }

        protected void btnAddAllGALType_Click(object sender, EventArgs e)
		{
            for (int i = listAvailableAccounts.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = listAvailableAccounts.Items[i];

                listSelectedAccounts.Items.Insert(0, Item);
                listAvailableAccounts.Items.Remove(Item);
            }

            SortListBoxes(listSelectedAccounts);

        }
        protected void btnAddGALType_Click(object sender, EventArgs e)
		{
            for (int i = listAvailableAccounts.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = listAvailableAccounts.Items[i];

                if (Item.Selected == true)
                {
                    listSelectedAccounts.Items.Insert(0, Item);
                    listAvailableAccounts.Items.Remove(Item);
                }
            }

            SortListBoxes(listSelectedAccounts);
        }
        protected void btnRemoveGALType_Click(object sender, EventArgs e)
		{
            for (int i = listSelectedAccounts.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = listSelectedAccounts.Items[i];

                if (Item.Selected == true)
                {
                    listSelectedAccounts.Items.Remove(Item);
                    listAvailableAccounts.Items.Insert(0, Item);
                }
            }

            SortListBoxes(listAvailableAccounts);
        }
        protected void btnRemoveAllGALType_Click(object sender, EventArgs e)
		{
            for (int i = listSelectedAccounts.Items.Count - 1; i >= 0; i--)
            {
                ListItem Item = listSelectedAccounts.Items[i];

                listSelectedAccounts.Items.Remove(Item);
                listAvailableAccounts.Items.Insert(0, Item);
            }

            SortListBoxes(listAvailableAccounts);
        }
    }
}



