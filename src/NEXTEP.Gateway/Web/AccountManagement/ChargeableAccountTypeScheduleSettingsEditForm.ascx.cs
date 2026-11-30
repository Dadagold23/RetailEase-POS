using System;
using System.Linq;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NEXTEP.Common.Utilities;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.Utilities;
using static NEXTEP.Gateway.Common.Utilities.SFTPUtility;
using NEXTEP.Gateway.Common.API.Scheduling;
using NEXTEP.Gateway.Common.API.Scheduling.Jobs;
using Telerik.Web.UI;
using System.Data;

namespace NEXTEP.Gateway.Web.Account
{
    public partial class ChargeableAccountTypeScheduleSettingsEditForm : NEXTEP.Gateway.WebControls.BaseUserControl
    {

        [Serializable]
        public class ScheduleSettings
        {
            public int? GuestAccountLocalTypeScheduleSettingId;
            public string ScheduleName = string.Empty;
            public int ScheduleType;
            public FileActionType FileActionType;
            public int FTPTypeSelection = -1;
            public string FTPServer = string.Empty;
            public string FTPPort = string.Empty;
            public string FTPFilePath = string.Empty;
            public string FTPUsername = string.Empty;
            public string FTPPassword = string.Empty;
            public string FTPFilenameFormat = string.Empty;
            public int FilenameFormatSelection = -1;
            public int FileRulesId = 0;
            public string FileRulesFormatName = string.Empty;
            public int FileRulesFormatSelection = -1;
            
            public bool ImportEnableEncryption = false;
            public bool ImportArchiveExcluded = false;

            public bool ExportResetInclining = false;
            public bool ExportSummarizeResults = false;

            public bool ExportFrequencyWeekly = false;
            public string ExportFrequencyWeeklyText;
            public DateTime? ExportFrequencyWeeklyDate;
            public bool ExportFrequencyBiWeekly = false;
            public string ExportFrequencyBiWeeklyText;
            public DateTime? ExportFrequencyBiWeeklyDate;
            public bool ExportFrequencyMonthly = false;
            public string ExportFrequencyMonthlyText;
            public DateTime? ExportFrequencyMonthlyDate;

            public bool NotifySupport = false;
            public string ThirdPartySupport = string.Empty;

            public List<string> ErrorText = new List<string>();
        }
        private object _dataItem = null;
        private CustomFileNameTokenizer _fileNameTokenizer;
        private static string _scheduleErrorText = string.Empty;
        private static string _lastVisitedTab = string.Empty;

        // Stores temp/display values attempting to save
        private ScheduleSettings _scheduleSetting;
        private ScheduleSettings ScheduleSetting
        {
            get
            {
                if (_scheduleSetting == null
                    && Session["galtScheduleSettings"] != null)
                {
                    _scheduleSetting = (ScheduleSettings)Session["galtScheduleSettings"];
                }
                return _scheduleSetting;
            }

            set
            {
                Session["galtScheduleSettings"] = value;
            }
        }

        // stores the currently being edited localtypeid to prevent it from being deleted
        protected int ActiveGuestAccountLocalTypeId
        {
            get
            {
                int id = 0;
                if (Session["activeGaltId"] != null)
                {
                    id = int.Parse(Session["activeGaltId"].ToString());
                }

                return id;
            }
            set
            {
                Session["activeGaltId"] = value.ToString();
            }
        }

        // stores the UsageType to ensure only one usage type can be loaded for now, may be removed to support multiple usage types
        protected GuestAccountLocalUsageType ActiveGuestAccountUsageType
        {
            get
            {
                int id = 0;
                if (Session["activeGaltUsageType"] != null)
                {
                    id = int.Parse(Session["activeGaltUsageType"].ToString());
                }

                return (GuestAccountLocalUsageType)id;
            }
            set
            {
                Session["activeGaltUsageType"] = value.ToString();
            }
        }

        // actual settings saved in the SQL database, we don't touch this until saving
        private GuestAccountLocalTypeScheduleSetting CurrentSchedule { get; set; }

        private bool GuestAccountLocalTypeScheduleIsNew
        {
            get
            {
                bool val = false;
                if (Session["galtIsNew"] != null)
                {
                    val = bool.Parse(Session["galtIsNew"].ToString());
                }
                return val;
            }
            set
            {
                Session["galtIsNew"] = value.ToString();
            }
        }

        private int GuestAccountLocalTypeScheduleSettingsId
        {
            get
            {
                int id = 0;
                if (Session["galtScheduleSettingsId"] != null)
                {
                    id = int.Parse(Session["galtScheduleSettingsId"].ToString());
                }

                return id;
            }
            set
            {
                Session["galtScheduleSettingsId"] = value.ToString();
            }
        }

        public object DataItem
        {
            get
            {
                return this._dataItem;
            }
            set
            {
                this._dataItem = value;
            }
        }

        override protected void OnInit(EventArgs e)
        {
            DataBinding += ChargeableAccountTypeScheduleSettingsForm_DataBinding;
            base.OnInit(e);

            if (!string.IsNullOrEmpty(_lastVisitedTab))
            {
                gasTabName.Value = _lastVisitedTab;
            }
            else
            {
                gasTabName.Value = "GuestAccountLocalTypeScheduleSettingsTab";
            }
        }

        private void ChargeableAccountTypeScheduleSettingsForm_DataBinding(object sender, EventArgs e)
        {
            LoadScheduleSetting();
            LoadFileFormatDDL();
            LoadStartTimes();
            LoadLocationsDDL();
            BindControls();
            BuildFileNamePreview();
            LoadReservedWordsDDL();
        }

        private void LoadStartTimes()
        {

            if (txtManualRunStartDate.SelectedDate == null)
            {
                txtManualRunStartDate.SelectedDate = DateTime.Now.Date;
            }
            if (txtManualRunEndDate.SelectedDate == null)
            {
                txtManualRunEndDate.SelectedDate = DateTime.Now.Date;
            }

            DateTime startTime = DateTime.Today;
            DateTime endTime = startTime.AddDays(1);
            DateTime currentTime = startTime;

            ddlScheduleStartTime.Items.Clear();
            ddlManualRunStartTime.Items.Clear();
            ddlManualRunEndTime.Items.Clear();

            while (currentTime <= endTime)
            {
                if (currentTime == endTime)
                {
                    currentTime = currentTime.AddMilliseconds(-1);
                }

                string timeDisplay = currentTime.ToString("h:mm tt");
                string timeValue = currentTime.ToString("HH");

                ddlScheduleStartTime.Items.Add(new ListItem(timeDisplay, timeValue));
                ddlManualRunStartTime.Items.Add(new ListItem(timeDisplay, timeValue));
                ddlManualRunEndTime.Items.Add(new ListItem(timeDisplay, timeValue));

                currentTime = currentTime.AddMinutes(60);
            }
        }

        private void BuildFileNamePreview()
        {
            _fileNameTokenizer = new CustomFileNameTokenizer();
            _fileNameTokenizer.ShortDateDMY = DateTime.Now.ToString("d-M-yy");
            _fileNameTokenizer.ShortDateMDY = DateTime.Now.ToString("M-d-yy");
            _fileNameTokenizer.ShortDateYMD = DateTime.Now.ToString("yy-M-d");
            _fileNameTokenizer.LongDateDMY = DateTime.Now.ToString("dd-MM-yyyy");
            _fileNameTokenizer.LongDateMDY = DateTime.Now.ToString("MM-dd-yyyy");
            _fileNameTokenizer.LongDateYMD = DateTime.Now.ToString("yyyy-MM-dd");
            _fileNameTokenizer.CompanyName = CurrentCompany.Name;

            string extension = ddlFileFormat.SelectedValue;
            lblSampleFilename.Text = _fileNameTokenizer.Format(txtFTPFilenameFormat.Text);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Object existingId = DataBinder.Eval(DataItem, "GuestAccountLocalTypeScheduleSettingId");

            if (existingId != null)
            {
                int existingIdInt;
                int.TryParse(existingId.ToString(), out existingIdInt);
                GuestAccountLocalTypeScheduleSettingsId = existingIdInt;
            }

            CurrentSchedule = GuestAccountLocalTypeScheduleSetting.Get(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeScheduleSettingsId);
            GuestAccountLocalTypeScheduleIsNew = CurrentSchedule.GuestAccountLocalTypeFileRulesId == 0;
            

            if (!string.IsNullOrWhiteSpace(_scheduleErrorText))
            {
                lblFTPValidationError.Text = _scheduleErrorText;
            }

            if (ScheduleSetting != null
                && ScheduleSetting.GuestAccountLocalTypeScheduleSettingId == GuestAccountLocalTypeScheduleSettingsId)
            {
                blScheduleErrors.Items.Clear();
                foreach (string msg in ScheduleSetting.ErrorText)
                {
                    blScheduleErrors.Items.Add(msg);
                }
            }
        }

        // If changed schedules or loading for the first time, load the schedule values in for front end ui to use
        private void LoadScheduleSetting()
        {
            if (ScheduleSetting == null
                || ScheduleSetting.GuestAccountLocalTypeScheduleSettingId != GuestAccountLocalTypeScheduleSettingsId)
            {
                ScheduleSetting = new ScheduleSettings();
                ScheduleSetting.GuestAccountLocalTypeScheduleSettingId = CurrentSchedule.GuestAccountLocalTypeScheduleSettingId;
                ScheduleSetting.ScheduleName = CurrentSchedule.ScheduleName;
                ScheduleSetting.ScheduleType = CurrentSchedule.ScheduleType;
                ScheduleSetting.FileActionType = (FileActionType)Enum.Parse(typeof(FileActionType), ScheduleSetting.ScheduleType.ToString(), true);
                ScheduleSetting.FTPTypeSelection = (int)CurrentSchedule.FtpType;
                if (CurrentSchedule.FTPPath != null)
                {
                    SFTPParts sftpInfo = SFTPUtility.ParseHost(CurrentSchedule.FTPPath, this.CurrentSchedule.FtpType);
                    ScheduleSetting.FTPServer = sftpInfo.Host;
                    ScheduleSetting.FTPPort = sftpInfo.Port.ToString();
                    ScheduleSetting.FTPFilePath = sftpInfo.Path;
                }
                else
                {
                    ScheduleSetting.FTPServer = string.Empty;
                    ScheduleSetting.FTPPort = string.Empty;
                    ScheduleSetting.FTPFilePath = string.Empty;
                }
                ScheduleSetting.FTPUsername = CurrentSchedule.FTPUserName;
                ScheduleSetting.FTPPassword = CurrentSchedule.FTPPassword;
                ScheduleSetting.FTPFilenameFormat = CurrentSchedule.FTPFileNameFormat;
                ScheduleSetting.FileRulesId = CurrentSchedule.GuestAccountLocalTypeFileRulesId;
                ScheduleSetting.FileRulesFormatName = CurrentSchedule.FileRulesFormatName;
                ScheduleSetting.FileRulesFormatSelection = -1;
                ScheduleSetting.ImportEnableEncryption = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.FileEncrypted)?.AttributeBoolean == true;
                ScheduleSetting.ImportArchiveExcluded = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.ArchiveExcluded)?.AttributeBoolean == true;
                ScheduleSetting.ExportResetInclining = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.ResetInclining)?.AttributeBoolean == true;
                ScheduleSetting.ExportSummarizeResults = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.SummarizeResults)?.AttributeBoolean == true;
                ScheduleSetting.NotifySupport = CurrentSchedule.NotifySupport;
                ScheduleSetting.ThirdPartySupport = CurrentSchedule.ThirdPartySupport;
                ScheduleSetting = ScheduleSetting;

                GuestAccountLocalTypeScheduleAttribute csWeekly = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.FrequencyWeekly);
                GuestAccountLocalTypeScheduleAttribute csBiWeekly = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.FrequencyBiWeekly);
                GuestAccountLocalTypeScheduleAttribute csMonthly = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.FrequencyMonthly);

                if (csWeekly != null)
                {
                    ScheduleSetting.ExportFrequencyWeekly = (bool)csWeekly.AttributeBoolean;
                    ScheduleSetting.ExportFrequencyWeeklyText = csWeekly.AttributeString;
                    ScheduleSetting.ExportFrequencyWeeklyDate = csWeekly.AttributeDateTime;
                }
                if (csBiWeekly != null)
                {
                    ScheduleSetting.ExportFrequencyBiWeekly = (bool)csBiWeekly.AttributeBoolean;
                    ScheduleSetting.ExportFrequencyBiWeeklyText = csBiWeekly.AttributeString;
                    ScheduleSetting.ExportFrequencyBiWeeklyDate = csBiWeekly.AttributeDateTime;
                }
                if (csMonthly != null)
                {
                    ScheduleSetting.ExportFrequencyMonthly = (bool)csMonthly.AttributeBoolean;
                    ScheduleSetting.ExportFrequencyMonthlyText = csMonthly.AttributeString;
                    ScheduleSetting.ExportFrequencyMonthlyDate = csMonthly.AttributeDateTime;
                }
            }
        }

        private void BindControls()
        {
            tbThirdPartySupport.Visible = CurrentUser.IsNEXTEPUser;

            //File Action Custom Visiblity
            switch (ScheduleSetting.FileActionType)
            {
                case FileActionType.Import:
                    tbImportFields.Visible = true;
                    tbManualRunImportFields.Visible = true;
                    tbExportFields.Visible = false;
                    tbManualRunExportFields.Visible = false;
                    tbFrequency.Visible = false;
                    tbManualRunFrequency.Visible = false;
                    break;
                case FileActionType.Export:
                    tbImportFields.Visible = false;
                    tbManualRunImportFields.Visible = false;
                    tbExportFields.Visible = true;
                    tbManualRunExportFields.Visible = true;
                    tbFrequency.Visible = true;
                    tbManualRunFrequency.Visible = true;
                    break;
            }


            //Type Specfic Visiblity
            switch (ActiveGuestAccountUsageType)
            {
                case GuestAccountLocalUsageType.IncliningBalance:
                    if(ScheduleSetting.FileActionType == FileActionType.Export) trResetInclining.Visible = true;
                    break;
                case GuestAccountLocalUsageType.DecliningBalance:                     
                    //Place Holder For Future Dev. 
                    break;
            }

            if (CurrentSchedule.GuestAccountLocalTypeScheduleSettingId != null)
            {
                if (ScheduleSetting.ScheduleName != null)
                {
                    txtScheduleName.Text = ScheduleSetting.ScheduleName;
                }

                lblScheduleType.Text = ScheduleSetting.FileActionType.GetDescription();

                if (ScheduleSetting.FileRulesFormatSelection != -1)
                {
                    ddlFileFormat.SelectedIndex = ScheduleSetting.FileRulesFormatSelection;
                    ddlFileFormat.Enabled = GuestAccountLocalTypeScheduleIsNew;
                }
                else if (ScheduleSetting.FileRulesId != 0
                    && ScheduleSetting.FileRulesFormatName != null)
                {
                    string searchvalue = $"{ScheduleSetting.FileRulesId}#{ScheduleSetting.FileRulesFormatName}";
                    if (ddlFileFormat.Items.FindByValue(searchvalue) != null)
                    {
                        ddlFileFormat.SelectedValue = searchvalue;
                        ddlFileFormat.Enabled = GuestAccountLocalTypeScheduleIsNew;
                        ScheduleSetting.FileRulesFormatSelection = ddlFileFormat.SelectedIndex;
                    }
                }

                if (ScheduleSetting.FTPFilenameFormat != null)
                {
                    txtFTPFilenameFormat.Text = ScheduleSetting.FTPFilenameFormat;
                }

                if (ScheduleSetting.FTPUsername != null)
                {
                    textFTPUsername.Text = ScheduleSetting.FTPUsername;
                }

                if (ScheduleSetting.FTPPassword != null)
                {
                    textFTPPassword.Attributes["value"] = ScheduleSetting.FTPPassword;
                }

                if (ScheduleSetting.FTPTypeSelection != -1)
                {
                    ddlFtpType.SelectedIndex = ScheduleSetting.FTPTypeSelection;
                }

                // Take the FTPPAth and parse out the server, port, and path 
                SFTPParts sftpInfo = new SFTPParts();
                if (CurrentSchedule.FTPPath != null)
                {
                    sftpInfo = SFTPUtility.ParseHost(CurrentSchedule.FTPPath, CurrentSchedule.FtpType);

                    txtFTPServer.Text = sftpInfo.Host;
                    txtFTPPort.Text = sftpInfo.Port.ToString();
                    txtFilePath.Text = sftpInfo.Path;
                }
                else if (!string.IsNullOrWhiteSpace(ScheduleSetting.FTPServer))
                {
                    txtFTPServer.Text = ScheduleSetting.FTPServer;

                    if (!string.IsNullOrWhiteSpace(ScheduleSetting.FTPFilePath))
                    {
                        txtFilePath.Text = ScheduleSetting.FTPFilePath;
                    }

                    if (!string.IsNullOrWhiteSpace(ScheduleSetting.FTPPort))
                    {
                        txtFTPPort.Text = ScheduleSetting.FTPPort;
                    }
                }

                if (ScheduleSetting.FilenameFormatSelection != -1)
                {
                    ddlScheduleSettingReservedWords.SelectedIndex = ScheduleSetting.FilenameFormatSelection;
                }

                NotifySupportCheckBox.Checked = ScheduleSetting.NotifySupport;
                ThirdPartySupportInput.Text = ScheduleSetting.ThirdPartySupport;
                

                switch (ActiveGuestAccountUsageType)
                {
                    case GuestAccountLocalUsageType.DecliningBalance:
                        // placeholder
                        break;
                    case GuestAccountLocalUsageType.IncliningBalance:
                        cbxResetInclining.Checked = ScheduleSetting.ExportResetInclining;
                        break;
                }

                switch(ScheduleSetting.FileActionType)
                {
                    case FileActionType.Import:
                        if (ScheduleSetting.ImportEnableEncryption)
                        {
                            cbxEnableEncryptedImport.Checked = ScheduleSetting.ImportEnableEncryption;
                            cbxManualRunEncryptedFile.Checked = ScheduleSetting.ImportEnableEncryption;
                        }
                        if (ScheduleSetting.ImportArchiveExcluded)
                        {
                            cbxArchiveExcluded.Checked = ScheduleSetting.ImportArchiveExcluded;
                            cbxManualRunArchiveExcluded.Checked = ScheduleSetting.ImportArchiveExcluded;
                        }
                        break;
                    case FileActionType.Export:
                        if (ScheduleSetting.ExportSummarizeResults)
                        {
                            cbxExportSummarize.Checked = ScheduleSetting.ExportSummarizeResults;
                            cbxManualRunSummarizeResults.Checked = ScheduleSetting.ExportSummarizeResults;
                        }


                        cbxFrequencyWeekly.Checked = ScheduleSetting.ExportFrequencyWeekly;
                        cbxManualRunWeekly.Checked = ScheduleSetting.ExportFrequencyWeekly;
                        txtFrequencyWeekly.Text = ScheduleSetting.ExportFrequencyWeeklyText;
                        txtManualRunWeekly.Text = ScheduleSetting.ExportFrequencyWeeklyText;
                        if (ScheduleSetting.ExportFrequencyWeeklyDate != null)
                        {
                            dpFrequencyWeekly.SelectedDate = ScheduleSetting.ExportFrequencyWeeklyDate.Value.Date;
                            dpManualRunWeekly.SelectedDate = ScheduleSetting.ExportFrequencyWeeklyDate.Value.Date;
                        }

                        cbxFrequencyBiWeekly.Checked = ScheduleSetting.ExportFrequencyBiWeekly;
                        cbxManualRunBiWeekly.Checked = ScheduleSetting.ExportFrequencyBiWeekly;
                        txtFrequencyBiWeekly.Text = ScheduleSetting.ExportFrequencyBiWeeklyText;
                        txtManualRunBiWeekly.Text = ScheduleSetting.ExportFrequencyBiWeeklyText;
                        if (ScheduleSetting.ExportFrequencyBiWeeklyDate != null)
                        {
                            dpFrequencyBiWeekly.SelectedDate = ScheduleSetting.ExportFrequencyBiWeeklyDate.Value.Date;
                            dpManualRunBiWeekly.SelectedDate = ScheduleSetting.ExportFrequencyBiWeeklyDate.Value.Date;
                        }

                        cbxFrequencyMonthly.Checked = ScheduleSetting.ExportFrequencyMonthly;
                        cbxManualRunMonthly.Checked = ScheduleSetting.ExportFrequencyMonthly;
                        txtFrequencyMonthly.Text = ScheduleSetting.ExportFrequencyMonthlyText;
                        txtManualRunMonthly.Text = ScheduleSetting.ExportFrequencyMonthlyText;
                        if (ScheduleSetting.ExportFrequencyMonthlyDate != null)
                        {
                            dpFrequencyMonthly.SelectedDate = ScheduleSetting.ExportFrequencyMonthlyDate.Value.Date;
                            dpManualRunMonthly.SelectedDate = ScheduleSetting.ExportFrequencyMonthlyDate.Value.Date;
                        }
                        

                        break;
                }

                // if it is new where file format hasn't been set, have the cancel button delete the schedule for UI flow
                if (GuestAccountLocalTypeScheduleIsNew)
                {
                    btnSaveAll.CommandArgument = GuestAccountLocalTypeScheduleSettingsId.ToString();
                    btnCancel.CommandArgument = GuestAccountLocalTypeScheduleSettingsId.ToString();
                    lblScheduleType.Text = ScheduleSetting.FileActionType.GetDescription();
                    tbManualRunExportFields.Visible = false;
                    tbManualRun.Visible = false;
                }
                else
                {
                    txtGuestAccountLocalTypeScheduleSettingId.Value = ScheduleSetting.GuestAccountLocalTypeScheduleSettingId != null ? ScheduleSetting.GuestAccountLocalTypeScheduleSettingId.ToString() : string.Empty;
                    pnlSchedule.Visible = true;

                    pnlGuestAccountLocalTypeLinks.Visible = true;
                    ddlGaltsLinkGalt.FilterBy = (GuestAccountLocalUsageTypeFilters)ActiveGuestAccountUsageType;
                    galtsLinksRadGrid.Rebind();
                    switch (ScheduleSetting.FileActionType)
                    {
                        case FileActionType.Import:
                            txtGuestAccountLocalTypeScheduleSettingType.Value = "Import";
                            break;
                        case FileActionType.Export:
                            txtGuestAccountLocalTypeScheduleSettingType.Value = "Export";
                            pnlGuestAccountLocalTypeRevenueCenters.Visible = true;
                            galtsLocationsRadGrid.Rebind();
                            break;
                    }

                    if (CurrentSchedule.ScheduleJobId.HasValue)
                    {
                        Common.API.Scheduling.Schedule exportSchedule = Common.API.Scheduling.Schedule.Get(CurrentSchedule.ScheduleJobId.Value);
                        ddlScheduleStartTime.SelectedValue = exportSchedule.HourToRun.ToString("00");
                        scheduleSchedulePicker.LoadSchedule(exportSchedule);
                        txtScheduleJobId.Text = CurrentSchedule.ScheduleJobId.ToString();
                        DateTime scheduleStartDate = exportSchedule.PreviousCycleDateTime(DateTime.Now);
                        DateTime endDate = scheduleStartDate;
                        switch (exportSchedule.Frequency)
                        {
                            case FrequencyType.Daily:
                                endDate.AddDays(exportSchedule.SubFrequency);
                                break;
                            case FrequencyType.Weekly:
                                endDate.AddDays(exportSchedule.SubFrequency * 7);
                                break;
                            case FrequencyType.Monthly:
                                endDate.AddMonths(exportSchedule.SubFrequency);
                                break;
                        }

                        txtManualRunStartDate.SelectedDate = scheduleStartDate;
                        txtManualRunEndDate.SelectedDate = endDate;

                        if (CurrentSchedule.IsScheduleEnabled)
                        {
                            cbxScheduleEnabled.Checked = true;
                        }
                        else
                        {
                            cbxScheduleEnabled.Checked = false;
                        }
                    }
                    else
                    {
                        cbxScheduleEnabled.Checked = false;
                    }

                    CurrentSchedule.CompanyCode = CurrentCompany.CompanyIdentifier;
                    if (!string.IsNullOrEmpty(CurrentSchedule.FileRulesFormatName))
                    {
                        btnManualRun.Enabled = true;
                    }
                    else
                    {
                        btnManualRun.Enabled = false;
                    }
                }
            }

            if (CurrentSchedule.ScheduleJobId != null)
            {
                // previously ran jobs
                List<ScheduleJobResult> logList = new List<ScheduleJobResult>();
                // future scheduled jobs
                List<ScheduleJobResult> newList = new List<ScheduleJobResult>();

                switch(ScheduleSetting.FileActionType)
                {
                    case FileActionType.Import:
                        logList = GuestAccountLocalImportExportJob.GetScheduleJobLog(CurrentSchedule.ScheduleJobId, null, null, DateTime.Now);
                        break;
                    case FileActionType.Export:
                        logList = GuestAccountLocalImportExportJob.GetScheduleJobLog(null, CurrentSchedule.ScheduleJobId, null, DateTime.Now);
                        break;
                }

                // if schedulejobid isn't null and the scheduled job is enabled
                if (CurrentSchedule.ScheduleJobId.HasValue && CurrentSchedule.IsScheduleEnabled)
                {
                    Schedule exportSchedule = Schedule.Get(CurrentSchedule.ScheduleJobId.Value);

                    DateTime nextDate = DateTime.Now;
                    DateTime lastRunTime = exportSchedule.PreviousCycleDateTime(DateTime.Now);
                    for (int i = 0; i < 3; i++)
                    {
                        ScheduleJobResult futureLog = new ScheduleJobResult();
                        nextDate = exportSchedule.NextRunDateTime(lastRunTime);
                        lastRunTime = nextDate;
                        futureLog.EndDate = nextDate;
                        futureLog.Result = ResultType.NotRan;
                        switch (ScheduleSetting.FileActionType)
                        {
                            case FileActionType.Import:
                                futureLog.ErrorMessage = "Import";
                                break;
                            case FileActionType.Export:
                                futureLog.ErrorMessage = "Export";
                                break;
                        }
                        if (nextDate > exportSchedule.EndDate)
                        {
                            break;
                        }
                        newList.Add(futureLog);
                    }
                }

                if (logList.Count > 0)
                {
                    // load the schedule log rad grid
                    rgScheduleLog_Old.DataSource = logList;
                    rgScheduleLog_Old.DataBind();
                }
                if(newList.Count > 0)
                {
                    rgScheduleLog_New.DataSource = newList.OrderBy(i => i.EndDate);
                    rgScheduleLog_New.DataBind();
                }
            }
        }

        private void LoadFileFormatDDL()
        {
            ddlFileFormat.Items.Clear();
            ddlFileFormat.Items.Add(new ListItem("", ""));

            foreach (GuestAccountLocalTypeFileRule rule in GuestAccountLocalTypeFileRule.GetRulesByAction(CurrentCompany.CompanyIdentifier, ScheduleSetting.FileActionType))
            {
                foreach (XmlElement format in rule.RulesXml.DocumentElement.ChildNodes)
                {
                    ddlFileFormat.Items.Add(new ListItem(format.GetAttribute("name"), $"{rule.GuestAccountLocalTypeFileRulesId}#{format.GetAttribute("name")}"));
                }
            }
        }

        private void LoadReservedWordsDDL()
        {
            ddlScheduleSettingReservedWords.Items.Clear();
            foreach (KeyValuePair<string, string> kvp in _fileNameTokenizer.ReservedWords)
            {
                ddlScheduleSettingReservedWords.Items.Add(new ListItem(kvp.Key, kvp.Value));
            }
        }

        private void LoadLocationsDDL()
        {
            ddlGaltsLocations.Items.Clear();

            if (CurrentSchedule != null)
            {
                DataTable dt = CurrentSchedule.GetAllowedLocations(CurrentCompany.CompanyIdentifier).Tables[0];
                DataTable usersDt = UserLocations.GetLocationsForCurrentUserAndCompany().Tables[0];

                List<Guid> userLocationIds = usersDt.AsEnumerable().Select(r => r.Field<Guid>("LocationId")).ToList();
                // Only allow locations the user has access to
                foreach (DataRow dr in dt.Rows)
                {
                    if (userLocationIds.Contains(Guid.Parse(dr["LocationId"].ToString())))
                    {
                        ddlGaltsLocations.Items.Add(new ListItem(dr["Name"].ToString(), dr["LocationId"].ToString()));
                    }
                }
            }
        }

        protected void txtFTPFilenameFormat_TextChanged(object sender, EventArgs e)
        {
            BuildFileNamePreview();
        }

        #region Saving Methods

        private bool isSettingsValid(ScheduleSettings setting)
        {
            bool success = true;
            setting.ErrorText.Clear();
            if (string.IsNullOrWhiteSpace(setting.ScheduleName))
            {
                success = false;
                setting.ErrorText.Add("Name is required");
            }
            if (string.IsNullOrWhiteSpace(setting.FTPServer))
            {
                success = false;
                setting.ErrorText.Add("FTP Server is required");
            }
            if (string.IsNullOrWhiteSpace(setting.FTPUsername))
            {
                success = false;
                setting.ErrorText.Add("FTP Username is required");
            }
            if (string.IsNullOrWhiteSpace(setting.FTPPassword))
            {
                success = false;
                setting.ErrorText.Add("FTP Password is required");
            }
            if (string.IsNullOrWhiteSpace(setting.FTPFilenameFormat))
            {
                success = false;
                setting.ErrorText.Add("File Name is required");
            }

            if (setting.FileRulesFormatSelection <= 0)
            {
                success = false;
                setting.ErrorText.Add("File Format is required");
            }
            switch(setting.FileActionType)
            {
                case FileActionType.Import:
                    break;
                case FileActionType.Export:
                    break;
            }
            return success;
        }

        private bool isFTPSettingsValid(GuestAccountLocalTypeScheduleSetting setting)
        {
            bool success = false;
            if (!string.IsNullOrEmpty(setting.FTPPath) && !string.IsNullOrEmpty(setting.FTPUserName) && !string.IsNullOrEmpty(setting.FTPPassword) && !string.IsNullOrEmpty(setting.FTPFileNameFormat))
            {
                //try to reach the FTP location.  Return false if unreachable.
                string response = string.Empty;

                if (setting.FtpType == FTPType.SFTP)
                {
                    success = Common.Utilities.SFTPUtility.ValidateConnection(setting.FTPPath, setting.FTPUserName, setting.FTPPassword, setting.FTPPath);
                }
                else
                {
                    success = Ftp.ValidateConnectionInformation(setting.FTPPath, setting.FTPUserName, setting.FTPPassword, (setting.FtpType == FTPType.FTPS), out response);
                }
                //return true;

                if (!success)
                {
                    if (!string.IsNullOrEmpty(response))
                    {
                        _scheduleErrorText = response;
                    }
                    else
                    {
                        _scheduleErrorText = "Could not validate connection information";
                    }
                }
                else
                {
                    _scheduleErrorText = string.Empty;
                }
            }
            else
            {
                _scheduleErrorText = "Not all required fields have been populated";
            }

            return success;
        }

        public static void ClearTempFields()
        {
            _scheduleErrorText = string.Empty;
        }

        protected void SaveSettings()
        {
            ScheduleSetting.ScheduleName = txtScheduleName.Text;
            ScheduleSetting.FTPTypeSelection = ddlFtpType.SelectedIndex;
            ScheduleSetting.FTPServer = txtFTPServer.Text;
            ScheduleSetting.FTPPort = txtFTPPort.Text;
            ScheduleSetting.FTPFilePath = txtFilePath.Text;
            ScheduleSetting.FTPUsername = textFTPUsername.Text;
            ScheduleSetting.FTPPassword = textFTPPassword.Text;
            ScheduleSetting.FTPFilenameFormat = txtFTPFilenameFormat.Text;
            ScheduleSetting.FilenameFormatSelection = ddlScheduleSettingReservedWords.SelectedIndex;
            ScheduleSetting.FileRulesFormatSelection = ddlFileFormat.SelectedIndex;
            ScheduleSetting.ImportEnableEncryption = cbxEnableEncryptedImport.Checked;
            ScheduleSetting.ImportArchiveExcluded = cbxArchiveExcluded.Checked;
            ScheduleSetting.ExportResetInclining = cbxResetInclining.Checked;
            ScheduleSetting.ExportSummarizeResults = cbxExportSummarize.Checked;
            ScheduleSetting.NotifySupport = NotifySupportCheckBox.Checked;
            ScheduleSetting.ThirdPartySupport = ThirdPartySupportInput.Text;


            if (!isSettingsValid(ScheduleSetting))
            {
                return;
            }
            // Break up the value to get the rule/format combo
            string[] FileFormatValues = ddlFileFormat.SelectedValue.Split(new[] { '#' }, 2);
            bool attributeChanged = false;
            if (!GuestAccountLocalTypeScheduleIsNew)
            {
                switch (ScheduleSetting.FileActionType)
                {
                    case FileActionType.Import:
                        attributeChanged = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.FileEncrypted)?.AttributeBoolean != cbxEnableEncryptedImport.Checked
                            || CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.ArchiveExcluded)?.AttributeBoolean != cbxArchiveExcluded.Checked;
                        break;
                    case FileActionType.Export:
                        GuestAccountLocalTypeScheduleAttribute weeklyCheck = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.FrequencyWeekly);
                        GuestAccountLocalTypeScheduleAttribute biWeeklyCheck = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.FrequencyBiWeekly);
                        GuestAccountLocalTypeScheduleAttribute monthlyCheck = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.FrequencyMonthly);
                        attributeChanged = CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.ResetInclining)?.AttributeBoolean != cbxResetInclining.Checked
                            || CurrentSchedule.GetAttribute(GuestAccountLocalTypeScheduleAttribute.SummarizeResults)?.AttributeBoolean != cbxExportSummarize.Checked
                            || weeklyCheck != null &&
                                (weeklyCheck.AttributeBoolean != cbxFrequencyWeekly.Checked
                                || weeklyCheck.AttributeString != txtFrequencyWeekly.Text
                                || weeklyCheck.AttributeDateTime != dpFrequencyWeekly.SelectedDate)
                            || biWeeklyCheck != null &&
                                (biWeeklyCheck.AttributeBoolean != cbxFrequencyBiWeekly.Checked
                                || biWeeklyCheck.AttributeString != txtFrequencyBiWeekly.Text
                                || biWeeklyCheck.AttributeDateTime != dpFrequencyBiWeekly.SelectedDate)
                            || weeklyCheck != null &&
                                (monthlyCheck.AttributeBoolean != cbxFrequencyMonthly.Checked
                                || monthlyCheck.AttributeString != txtFrequencyMonthly.Text
                                || monthlyCheck.AttributeDateTime != dpFrequencyMonthly.SelectedDate);
                        break;
                }
            }

            // Concatenate the text before saving it into the db
            string ftpInfo = SFTPUtility.ConcatHostPortPath(txtFTPServer.Text, txtFTPPort.Text, txtFilePath.Text);
            if(GuestAccountLocalTypeScheduleIsNew ||
                CurrentSchedule.ScheduleName != txtScheduleName.Text ||
                CurrentSchedule.FTPPath != ftpInfo ||
                CurrentSchedule.FTPUserName != textFTPUsername.Text ||
                CurrentSchedule.FTPPassword != textFTPPassword.Text ||
                CurrentSchedule.FTPFileNameFormat != txtFTPFilenameFormat.Text ||
                CurrentSchedule.FileRulesFormatName != ddlFileFormat.Text ||
                CurrentSchedule.GuestAccountLocalTypeFileRulesId != int.Parse(FileFormatValues[0]) ||
                CurrentSchedule.FileRulesFormatName != FileFormatValues[1] ||
                CurrentSchedule.FtpType != (FTPType)ddlFtpType.SelectedIndex ||
                CurrentSchedule.NotifySupport != NotifySupportCheckBox.Checked ||
                CurrentSchedule.ThirdPartySupport != ThirdPartySupportInput.Text ||
                attributeChanged)
            {
                CurrentSchedule.ScheduleName = txtScheduleName.Text;
                CurrentSchedule.FtpType = (FTPType)ddlFtpType.SelectedIndex;
                CurrentSchedule.FTPPath = ftpInfo;
                CurrentSchedule.FTPUserName = textFTPUsername.Text;
                CurrentSchedule.FTPPassword = textFTPPassword.Text;
                CurrentSchedule.FTPFileNameFormat = txtFTPFilenameFormat.Text;
                CurrentSchedule.FileActionType = (FileActionType)ScheduleSetting.ScheduleType;
                CurrentSchedule.GuestAccountLocalTypeFileRulesId = int.Parse(FileFormatValues[0]);
                CurrentSchedule.FileRulesFormatName = FileFormatValues[1];
                CurrentSchedule.NotifySupport = NotifySupportCheckBox.Checked;
                CurrentSchedule.ThirdPartySupport = ThirdPartySupportInput.Text;

                switch (ScheduleSetting.FileActionType)
                {
                    case FileActionType.Import:
                        CurrentSchedule.SetAttribute(GuestAccountLocalTypeScheduleAttribute.FileEncrypted, ScheduleSetting.ImportEnableEncryption, null, null, "");
                        CurrentSchedule.SetAttribute(GuestAccountLocalTypeScheduleAttribute.ArchiveExcluded, ScheduleSetting.ImportArchiveExcluded, null, null, "");
                        break;
                    case FileActionType.Export:
                        CurrentSchedule.SetAttribute(GuestAccountLocalTypeScheduleAttribute.ResetInclining, ScheduleSetting.ExportResetInclining, null, null, "");
                        CurrentSchedule.SetAttribute(GuestAccountLocalTypeScheduleAttribute.SummarizeResults, ScheduleSetting.ExportSummarizeResults, null, null, "");
                        CurrentSchedule.SetAttribute(GuestAccountLocalTypeScheduleAttribute.FrequencyWeekly, cbxFrequencyWeekly.Checked, dpFrequencyWeekly.SelectedDate, null, txtFrequencyWeekly.Text);
                        CurrentSchedule.SetAttribute(GuestAccountLocalTypeScheduleAttribute.FrequencyBiWeekly, cbxFrequencyBiWeekly.Checked, dpFrequencyBiWeekly.SelectedDate, null, txtFrequencyBiWeekly.Text);
                        CurrentSchedule.SetAttribute(GuestAccountLocalTypeScheduleAttribute.FrequencyMonthly, cbxFrequencyMonthly.Checked, dpFrequencyMonthly.SelectedDate, null, txtFrequencyMonthly.Text);
                        break;
                }

                if (isFTPSettingsValid(CurrentSchedule))
                {
                    CurrentSchedule.Save(CurrentCompany.CompanyIdentifier);
                    ScheduleSetting = null;
                }
            }
        }
        protected void SaveSchedule()
        {
            if (cbxScheduleEnabled.Checked)
            {
                if (!scheduleSchedulePicker.IsValid(false) && cbxScheduleEnabled.Checked)
                {
                    return;
                }

                if (cbxScheduleEnabled.Checked)
                {
                    if (scheduleSchedulePicker.IsValid(false))
                    {
                        Common.API.Scheduling.Schedule automationSchedule = scheduleSchedulePicker.GetSchedule();
                        automationSchedule.HourToRun = int.Parse(ddlScheduleStartTime.SelectedValue);
                        automationSchedule.Name = string.Format("{0} {1}", CurrentLocation.Name, ScheduleSetting.FileActionType.GetDescription());

                        int? scheduleId = CurrentSchedule.SaveSchedule(automationSchedule, CurrentCompany.CompanyIdentifier, true);
                        txtScheduleJobId.Text = scheduleId.HasValue ? scheduleId.ToString() : string.Empty;
                    }
                }
            }

            if (!cbxScheduleEnabled.Checked && !string.IsNullOrEmpty(txtScheduleJobId.Text))
            {
                Common.API.Scheduling.Schedule automationSchedule = scheduleSchedulePicker.GetSchedule();
                CurrentSchedule.SaveSchedule(automationSchedule, CurrentCompany.CompanyIdentifier, cbxScheduleEnabled.Checked);
                txtScheduleJobId.Text = string.Empty;
            }
        }

        protected void btnManualRun_Click(object sender, EventArgs e)
        {
            List<GuestAccountLocalTypeScheduleAttribute> manualRunAttributes = new List<GuestAccountLocalTypeScheduleAttribute>();
            switch ((FileActionType)CurrentSchedule.ScheduleType)
            {
                case FileActionType.Import:
                    // Build list of manual run import override attributes
                    manualRunAttributes.Add(new GuestAccountLocalTypeScheduleAttribute()
                    {
                        AttributeName = GuestAccountLocalTypeScheduleAttribute.ArchiveExcluded,
                        AttributeBoolean = cbxManualRunArchiveExcluded.Checked
                    });

                    GuestAccountLocalTypeScheduleJobResult importResult = CurrentSchedule.ImportFile(Guid.Parse(CurrentCompany.CompanyId), CurrentUser, manualRunAttributes);
                    if (importResult.SuccessCount > 0)
                    {
                        lblManualRunSuccess.Visible = true;
                        lblManualRunSuccess.Text = $"Successfully imported {importResult.SuccessCount} records";
                    }
                    else
                    {
                        lblManualRunSuccess.Visible = false;
                    }

                    foreach (KeyValuePair<int, string> kvp in importResult.ImportErrors)
                    {
                        LogScheduleError(kvp.Value, kvp.Key);
                    }

                    foreach (string error in importResult.NotificationErrors)
                    {
                        base.BasePage.AddNotificationError(error);
                    }
                    break;
                case FileActionType.Export:
                    // Build list of manual run export override attributes
                    manualRunAttributes.Add(new GuestAccountLocalTypeScheduleAttribute()
                    {

                        AttributeName = GuestAccountLocalTypeScheduleAttribute.ResetInclining,
                        AttributeBoolean = cbxManualRunResetInclining.Checked
                    });
                    manualRunAttributes.Add(new GuestAccountLocalTypeScheduleAttribute()
                    { 
                        AttributeName = GuestAccountLocalTypeScheduleAttribute.SummarizeResults,
                        AttributeBoolean = cbxManualRunSummarizeResults.Checked
                    });
                    manualRunAttributes.Add(new GuestAccountLocalTypeScheduleAttribute()
                    { 
                        AttributeName = GuestAccountLocalTypeScheduleAttribute.FrequencyWeekly,
                        AttributeBoolean = cbxManualRunWeekly.Checked,
                        AttributeString = txtManualRunWeekly.Text,
                        AttributeDateTime = dpManualRunWeekly.SelectedDate != null ? dpManualRunWeekly.SelectedDate.Value : (DateTime?)null
                    });
                    manualRunAttributes.Add(new GuestAccountLocalTypeScheduleAttribute()
                    { 
                        AttributeName = GuestAccountLocalTypeScheduleAttribute.FrequencyBiWeekly,
                        AttributeBoolean = cbxManualRunBiWeekly.Checked,
                        AttributeString = txtManualRunBiWeekly.Text,
                        AttributeDateTime = dpManualRunBiWeekly.SelectedDate != null ? dpManualRunBiWeekly.SelectedDate.Value : (DateTime?)null
                    });
                    manualRunAttributes.Add(new GuestAccountLocalTypeScheduleAttribute()
                    { 
                        AttributeName = GuestAccountLocalTypeScheduleAttribute.FrequencyMonthly,
                        AttributeBoolean = cbxManualRunMonthly.Checked,
                        AttributeString = txtManualRunMonthly.Text,
                        AttributeDateTime = dpManualRunMonthly.SelectedDate != null ? dpManualRunMonthly.SelectedDate.Value : (DateTime?)null
                    });

                    DateTime startDate = new DateTime();
                    DateTime endDate = new DateTime();
                    TimeSpan startTime;
                    TimeSpan endTime;

                    //Export start and end date fields are always enabled and defaulted when there is a schedule set up.
                    //Customer can change the date when clicking this button.
                    if (txtManualRunStartDate.SelectedDate.HasValue)
                    {
                        startDate = txtManualRunStartDate.SelectedDate.Value;
                    }

                    if (txtManualRunEndDate.SelectedDate.HasValue)
                    {
                        endDate = txtManualRunEndDate.SelectedDate.Value;
                    }

                    if (!string.IsNullOrWhiteSpace(ddlManualRunStartTime.SelectedValue))
                    {
                        string hoursToAddString = ddlManualRunStartTime.SelectedValue + ":00";
                        startTime = TimeSpan.Parse(hoursToAddString);
                        startDate = startDate.Add(startTime);
                    }

                    if (!string.IsNullOrWhiteSpace(ddlManualRunEndTime.SelectedValue))
                    {
                        string hoursToAddString = ddlManualRunEndTime.SelectedValue + ":00";
                        endTime = TimeSpan.Parse(hoursToAddString);
                        endDate = endDate.Add(endTime);
                    }

                    Logger.Publish(Log.LogLevel.Informational, $"Manually Running Export for job: {txtScheduleJobId.Text}, Start {startDate.ToString()}, End {endDate.ToString()} ");

                    GuestAccountLocalTypeScheduleJobResult exportResult = CurrentSchedule.ExportFile(Guid.Parse(CurrentCompany.CompanyId), startDate, endDate, manualRunAttributes);
                    if (exportResult.SuccessCount > 0 && exportResult.NotificationErrors != null && exportResult.NotificationErrors.Count == 0)
                    {
                        lblManualRunSuccess.Visible = true;
                        lblManualRunSuccess.Text = $"Successfully exported {exportResult.SuccessCount} records";
                    }
                    else
                    {
                        lblManualRunSuccess.Visible = false;
                    }

                    foreach (string error in exportResult.NotificationErrors)
                    {
                        base.BasePage.AddNotificationError(error);
                    }
                    break;
            }
        }

        private void LogScheduleError(Common.Exceptions.BusinessRuleException bex, int line)
        {
            foreach (string error in bex.RuleErrors)
            {
                LogScheduleError(error, line);
            }
        }

        private void LogScheduleError(string errorMsg, int line)
        {
            string msg = string.Format("Skipping import for row {0} - {1}", line, errorMsg);
            blScheduleErrors.Items.Add(msg);
        }

        protected void btnSaveAll_Click(object sender, EventArgs e)
        {

           _lastVisitedTab = gasTabName.Value;

            ClearTempFields();
            SaveSettings();
            
            if (!string.IsNullOrEmpty(txtScheduleJobId.Text) || 
                cbxScheduleEnabled.Checked)
            {
                SaveSchedule();
            }

        }
        #endregion Saving Methods

        #region GuestAccountLocalTypes
        protected void galtsLinksRadGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            DataTable dt = CurrentSchedule.GetLinks(CurrentCompany.CompanyIdentifier).Tables[0];
            galtsLinksRadGrid.DataSource = dt;
        }

        protected void btnAddGaltsLink_Click(object sender, EventArgs e)
        {
            if (ddlGaltsLinkGalt.LocalTypeId != null)
            { 
                int selectedGaltId = (int)ddlGaltsLinkGalt.LocalTypeId;
                if (CurrentSchedule.SaveLink(CurrentCompany.CompanyIdentifier, 0, selectedGaltId, txtGaltsLinkValue.Text))
                {
                    galtsLinksRadGrid.Rebind();
                }
            }
        }

        protected void galtsLinksRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {

            GridDataItem item = e.Item as GridDataItem;
            if (item != null)
            {
                HiddenField galtsTypeId = item["deleteColumn"].FindControl("hdnGaltsTypeId") as HiddenField;

                if (int.Parse(galtsTypeId.Value) == ActiveGuestAccountLocalTypeId)
                {
                    ImageButton lnkDeleteGaltsLink = item["deleteColumn"].FindControl("btnDeleteLink") as ImageButton;
                    lnkDeleteGaltsLink.Visible = false;
                }
            }
        }

        private bool _cancelGaltsLinksEdit = false;
        protected void galtsLinksRadGrid_ItemCommand(object sender, GridCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "Update":
                    GridEditableItem editedItem = e.Item as GridEditableItem;
                    int galtsLinkId = int.Parse((editedItem.FindControl("hdnGaltsLinkId") as HiddenField).Value);
                    int galtsTypeId = int.Parse((editedItem.FindControl("hdnGaltsTypeId") as HiddenField).Value);
                    string galtsLinkValue = (editedItem.FindControl("txtGaltsLinkValue") as TextBox).Text;
                    if (CurrentSchedule.SaveLink(CurrentCompany.CompanyIdentifier, galtsLinkId, galtsTypeId, galtsLinkValue))
                    {
                        _cancelGaltsLinksEdit = true;
                        galtsLinksRadGrid.Rebind();
                    }

                    break;
                case "Cancel":
                    if (e.Item.Edit)
                    {
                        _cancelGaltsLinksEdit = true;
                    }
                    break;
                case "DeleteLocation":
                    RemoveGuestAccountLocalTypeLink(int.Parse(e.CommandArgument.ToString()));
                    break;
                case "Edit":
                    if (e.Item.Edit)
                    {
                        _cancelGaltsLinksEdit = true;
                    }
                    break;
                case "SaveAll":
                    galtsLinksRadGrid.Rebind();
                    break;
                case "SaveLink":
                    galtsLinksRadGrid.Rebind();
                    break;
            }
        }

        protected void galtsLinksRadGrid_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (_cancelGaltsLinksEdit && e.Item != null && e.Item.IsInEditMode)
            {
                e.Item.Edit = false;
            }
        }

        private void RemoveGuestAccountLocalTypeLink(int galtsLinkId)
        {
            if (CurrentSchedule.RemoveLink(CurrentCompany.CompanyIdentifier, galtsLinkId))
            {
                galtsLinksRadGrid.Rebind();
            }
        }
        #endregion GuestAccountLocalTypes

        #region Locations
        protected void galtsLocationsRadGrid_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            DataTable dt = CurrentSchedule.GetLocations(CurrentCompany.CompanyIdentifier).Tables[0];
            DataTable usersDt = UserLocations.GetLocationsForCurrentUserAndCompany().Tables[0];
            List<Guid> userLocationIds = usersDt.AsEnumerable().Select(r => r.Field<Guid>("LocationId")).ToList();

            //Create a new datatable to store the filtered records for which the user has privileges to view/modify
            DataTable userLocationsDt = dt.Clone();
            foreach (DataRow dr in dt.Rows)
            {
                if (userLocationIds.Contains(Guid.Parse(dr["LocationId"].ToString())))
                {
                    userLocationsDt.Rows.Add(dr.ItemArray);
                }
            }

            galtsLocationsRadGrid.DataSource = userLocationsDt;

        }

        protected void btnAddGaltsLocation_Click(object sender, EventArgs e)
        {
            string selectedLocationId = ddlGaltsLocations.SelectedValue;            
            if (CurrentSchedule.AddLocation(CurrentCompany.CompanyIdentifier, Guid.Parse(selectedLocationId), txtGaltsLocationValue.Text))
            {
                galtsLocationsRadGrid.Rebind();
            }
        }

        protected void galtsLocationsRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }

        private bool _cancelEdit = false;
        protected void galtsLocationsRadGrid_ItemCommand(object sender, GridCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "Update":
                    GridEditableItem editedItem = e.Item as GridEditableItem;
                    int guestAccountLocalTypeScheduleLocationId = int.Parse((editedItem.FindControl("hdnGaltsScheduleLocationId") as HiddenField).Value);
                    string locationValue = (editedItem.FindControl("txtGaltsLocationValue") as TextBox).Text;
                    if (CurrentSchedule.UpdateLocation(CurrentCompany.CompanyIdentifier, guestAccountLocalTypeScheduleLocationId, locationValue))
                    {
                        galtsLocationsRadGrid.Rebind();
                    }

                    break;
                case "Cancel":
                    if (e.Item.Edit)
                    {
                        _cancelEdit = true;
                    }
                    break;
                case "DeleteLocation":
                    RemoveLocation(int.Parse(e.CommandArgument.ToString()));
                    break;
                case "Edit":
                    if (e.Item.Edit)
                    {
                        _cancelEdit = true;
                    }
                    break;
                case "SaveAll":
                    galtsLocationsRadGrid.Rebind();
                    break;
                case "SaveSchedule":
                    galtsLocationsRadGrid.Rebind();
                    break;
            }
        }

        protected void galtsLocationsRadGrid_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (_cancelEdit && e.Item != null && e.Item.IsInEditMode)
            {
                e.Item.Edit = false;
            }
        }

        private void RemoveLocation(int guestAccountLocalTypeLocationId)
        {
            if (CurrentSchedule.RemoveLocation(CurrentCompany.CompanyIdentifier, guestAccountLocalTypeLocationId))
            {
                galtsLocationsRadGrid.Rebind();
            }
        }
        #endregion Locations
    }
}