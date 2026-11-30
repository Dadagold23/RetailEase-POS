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

namespace NEXTEP.Gateway.Web.Account
{
    public partial class ChargeableAccountTypeLocationSettingsEditForm : NEXTEP.Gateway.WebControls.BaseUserControl
    {
        private object _dataItem = null;
        private CustomFileNameTokenizer _fileNameTokenizer;
        private static string _importErrorText = string.Empty;
        private static string _exportErrorText = string.Empty;
        private static string _voucherImportErrorText = string.Empty;
        private static string _lastVisitedTab = string.Empty;
        private static int _tempImportFtpTypeSelection = -1;
        private static string _tempImportFtpServer = string.Empty;
        private static string _tempImportFtpPort = string.Empty;
        private static string _tempImportFtpFilePath = string.Empty;
        private static string _tempImportFtpUsername = string.Empty;
        private static string _tempImportFtpPassword = string.Empty;
        private static string _tempImportFilenameFormat = string.Empty;
        private static int _tempImportFilenameFormatSelection = -1;
        private static int _tempImportFileFormatOverrideSelection = -1;
        private static bool _tempImportEnableEncryption = false;
        private static int _tempExportFtpTypeSelection = -1;
        private static string _tempExportFtpServer = string.Empty;
        private static string _tempExportFtpPort = string.Empty;
        private static string _tempExportFtpFilePath = string.Empty;
        private static string _tempExportFtpUsername = string.Empty;
        private static string _tempExportFtpPassword = string.Empty;
        private static string _tempExportFilenameFormat = string.Empty;
        private static int _tempExportFilenameFormatSelection = -1;
        private static int _tempExportFileFormatOverrideSelection = -1;
        private static bool _tempExportResetIncliningBalance = false;
        private static int _tempVoucherImportFtpTypeSelection = -1;
        private static string _tempVoucherImportFtpServer = string.Empty;
        private static string _tempVoucherImportFtpPort = string.Empty;
        private static string _tempVoucherImportFtpFilePath = string.Empty;
        private static string _tempVoucherImportFtpUsername = string.Empty;
        private static string _tempVoucherImportFtpPassword = string.Empty;
        private static string _tempVoucherImportFilenameFormat = string.Empty;
        private static string _tempVoucherImportFileType = string.Empty;
        private static int _tempVoucherImportFilenameFormatSelection = -1;
        private GuestAccountLocalTypeLocationAutomationSetting _importAutomationSetting;

        private GuestAccountLocalTypeLocationAutomationSetting ImportAutomationSetting
        {
            get
            {
                if (_importAutomationSetting == null)
                {
                    _importAutomationSetting = new GuestAccountLocalTypeLocation(GuestAccountLocalTypeLocationId).ImportSetting(CurrentCompany.CompanyIdentifier);
                    if (_importAutomationSetting == null) { _importAutomationSetting = new GuestAccountLocalTypeLocationAutomationSetting(null); }
                    return _importAutomationSetting;
                }
                else
                {
                    return _importAutomationSetting;
                }
            }

            set
            {
                _importAutomationSetting = value;
            }
        }

        private GuestAccountLocalTypeLocationAutomationSetting _exportAutomationSetting;
        private GuestAccountLocalTypeLocationAutomationSetting ExportAutomationSetting
        {
            get
            {
                if (_exportAutomationSetting == null)
                {
                    _exportAutomationSetting = new GuestAccountLocalTypeLocation(GuestAccountLocalTypeLocationId).ExportSetting(CurrentCompany.CompanyIdentifier);
                    if (_exportAutomationSetting == null) { _exportAutomationSetting = new GuestAccountLocalTypeLocationAutomationSetting(null); }
                    return _exportAutomationSetting;
                }
                else
                {
                    return _exportAutomationSetting;
                }
            }

            set
            {
                _exportAutomationSetting = value;
            }
        }

        private GuestAccountLocalTypeLocationAutomationSetting _voucherImportAutomationSetting;
        private GuestAccountLocalTypeLocationAutomationSetting VoucherImportAutomationSetting
        {
            get
            {
                if (_voucherImportAutomationSetting == null)
                {
                    _voucherImportAutomationSetting = new GuestAccountLocalTypeLocation(GuestAccountLocalTypeLocationId).VoucherImportSetting(CurrentCompany.CompanyIdentifier);
                    if (_voucherImportAutomationSetting == null) { _voucherImportAutomationSetting = new GuestAccountLocalTypeLocationAutomationSetting(null); }
                    return _voucherImportAutomationSetting;
                }
                else
                {
                    return _voucherImportAutomationSetting;
                }
            }

            set
            {
                _voucherImportAutomationSetting = value;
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

        private GuestAccountLocalTypeLocation GuestAccountLocalTypeLocation { get; set; }

        private int GuestAccountLocalTypeLocationId
        {
            get
            {
                int id = 0;
                if (ViewState["GuestAccountLocalTypeLocationId"] != null)
                {
                    id = int.Parse(ViewState["GuestAccountLocalTypeLocationId"].ToString());
                }

                return id;
            }
            set
            {
                ViewState["GuestAccountLocalTypeLocationId"] = value.ToString();
            }
        }

        override protected void OnInit(EventArgs e)
        {
            DataBinding += ChargeableAccountTypeLocationAutomationSettingsForm_DataBinding;
            base.OnInit(e);

            if (!string.IsNullOrEmpty(_lastVisitedTab))
            {
                gatlTabName.Value = _lastVisitedTab;
            }
            else
            {
                gatlTabName.Value = "PriceLevelTab";
            }
        }

        private void ChargeableAccountTypeLocationAutomationSettingsForm_DataBinding(object sender, EventArgs e)
        {
            LoadImportFileTypeDDL();
            LoadExportFileTypeDDL();
            LoadStartTimes();
            BindControls();
            BuildFileNamePreview();
            LoadReservedWordsDDL();
            LoadPriceLevels();
            LoadDiscounts();
        }

        private void LoadStartTimes()
        {

            if (txtExportStartDate.SelectedDate == null)
            {
                txtExportStartDate.SelectedDate = DateTime.Now.Date;
            }
            if (txtExportEndDate.SelectedDate == null)
            {
                txtExportEndDate.SelectedDate = DateTime.Now.Date;
            }

            DateTime startTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            DateTime endTime = new DateTime(DateTime.Now.AddDays(1).Year, DateTime.Now.AddDays(1).Month, DateTime.Now.AddDays(1).Day, 0, 0, 0);
            DateTime currentTime = new DateTime();

            currentTime = startTime;
            ddlImportStartTime.Items.Clear();
            ddlExportStartTime.Items.Clear();
            ddlVoucherImportStartTime.Items.Clear();
            ddlExportRunNowStartTime.Items.Clear();
            ddlExportRunNowEndTime.Items.Clear();

            while (currentTime <= endTime)
            {
                if (currentTime == endTime)
                {
                    currentTime = currentTime.AddMilliseconds(-1);
                }

                string timeDisplay = currentTime.ToString("h:mm tt");
                string timeValue = currentTime.ToString("HH");
                
                ddlImportStartTime.Items.Add(new ListItem(timeDisplay, timeValue));
                ddlExportStartTime.Items.Add(new ListItem(timeDisplay, timeValue));
                ddlVoucherImportStartTime.Items.Add(new ListItem(timeDisplay, timeValue));
                ddlExportRunNowStartTime.Items.Add(new ListItem(timeDisplay, timeValue));
                ddlExportRunNowEndTime.Items.Add(new ListItem(timeDisplay, timeValue));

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
            _fileNameTokenizer.LocationName = Locations.GetLocation(GuestAccountLocalTypeLocation.LocationId.ToString()).Name;
            //_fileNameTokenizer.LocationName = CurrentLocation.Name;
            _fileNameTokenizer.CompanyName = Company.GetCompany(Locations.GetLocation(GuestAccountLocalTypeLocation.LocationId.ToString()).CompanyId).Name;//CurrentCompany.Name;

            string extension = ddlImportOverrideFileType.SelectedValue;
            lblImportSampleFilename.Text = _fileNameTokenizer.Format(txtImportFilenameFormat.Text);
            lblExportSampleFilename.Text = _fileNameTokenizer.Format(txtExportFilenameFormat.Text);
            lblVoucherImportSampleFilename.Text = _fileNameTokenizer.Format(txtVoucherImportFilenameFormat.Text);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            object guestAccountLocalTypeLocationId = DataBinder.Eval(DataItem, "GuestAccountLocalTypeLocationId");

            if (guestAccountLocalTypeLocationId != null)
            {
                GuestAccountLocalTypeLocationId = (int)guestAccountLocalTypeLocationId;
            }

            GuestAccountLocalTypeLocation = GuestAccountLocalTypeLocation.Get(GuestAccountLocalTypeLocationId, CurrentCompany.CompanyIdentifier);
            

            if(!string.IsNullOrWhiteSpace(_importErrorText))
            {
                lblFTPImportValidationError.Text = _importErrorText;
            }

            if(!string.IsNullOrWhiteSpace(_exportErrorText))
            {
                lblFTPExportValidationError.Text = _exportErrorText;
            }
            
            if(!string.IsNullOrWhiteSpace(_voucherImportErrorText))
            {
                lblFTPVoucherImportValidationError.Text = _voucherImportErrorText;
            }
        }

        private void BindControls()
        {
            GuestAccountLocalType localType = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeLocation.LocalTypeId);
            if (localType.UsageType == GuestAccountLocalUsageType.IncliningBalance)
            {
                DailyLimitTabLink.Visible = true;
                pnlResetInclining.Visible = true;
            }
            else
            {
                DailyLimitTabLink.Visible = false;
                pnlResetInclining.Visible = false;
            }

            if (localType.UsageType == GuestAccountLocalUsageType.Voucher)
            {
                pnlVoucherImportSchedule.Visible = true;
                VoucherImportTabLink.Visible = true;
            }
            else
            {
                pnlVoucherImportSchedule.Visible = false;
                VoucherImportTabLink.Visible = false;
            }

            if (ImportAutomationSetting.GuestAccountLocalTypeAutomationSettingsId != null)
            {
                if (ImportAutomationSetting.FileFormat != null)
                {
                    if (ddlImportOverrideFileType.Items.FindByValue(ImportAutomationSetting.FileFormat) != null)
                    {
                        ddlImportOverrideFileType.SelectedValue = ImportAutomationSetting.FileFormat;
                    }
                    else if (_tempImportFileFormatOverrideSelection != -1)
                    {
                        ddlImportOverrideFileType.SelectedIndex = _tempImportFileFormatOverrideSelection;
                    }
                }
                else if (_tempImportFileFormatOverrideSelection != -1)
                {
                    ddlImportOverrideFileType.SelectedIndex = _tempImportFileFormatOverrideSelection;
                }

                if (ImportAutomationSetting.FileNameFormat != null)
                {
                    txtImportFilenameFormat.Text = ImportAutomationSetting.FileNameFormat;
                }
                else if (!string.IsNullOrWhiteSpace(_tempImportFilenameFormat))
                {
                    txtImportFilenameFormat.Text = _tempImportFilenameFormat;
                }

                if (ImportAutomationSetting.FTPUserName != null)
                {
                    textImportFTPUsername.Text = ImportAutomationSetting.FTPUserName;
                }
                else if (!string.IsNullOrWhiteSpace(_tempImportFtpUsername))
                {
                    textImportFTPUsername.Text = _tempImportFtpUsername;
                }

                if (ImportAutomationSetting.FTPPassword != null)
                {
                    textImportFTPPassword.Attributes["value"] = ImportAutomationSetting.FTPPassword;
                }
                else if (!string.IsNullOrWhiteSpace(_tempImportFtpPassword))
                {
                    textImportFTPPassword.Attributes["value"] = _tempImportFtpPassword;
                }

                int ftpTypeSelection = (int)ImportAutomationSetting.FtpType;

                if (ftpTypeSelection != 0)
                {
                    ddlImportFtpType.SelectedIndex = ftpTypeSelection;
                }
                else if (_tempImportFtpTypeSelection != -1)
                {
                    ddlImportFtpType.SelectedIndex = _tempImportFtpTypeSelection;
                }

                if (_tempImportFilenameFormatSelection != -1)
                {
                    ddlImportReservedWords.SelectedIndex = _tempImportFilenameFormatSelection;
                }

                if (ImportAutomationSetting.EnableEncryptedImport)
                {
                    chkBoxEnableEncryptedImport.Checked = ImportAutomationSetting.EnableEncryptedImport;
                }
                else if (_tempImportEnableEncryption)
                {
                    chkBoxEnableEncryptedImport.Checked = _tempImportEnableEncryption;
                }

                txtGuestAccountLocalTypeImportSettingsId.Value = ImportAutomationSetting.GuestAccountLocalTypeAutomationSettingsId != null ? ImportAutomationSetting.GuestAccountLocalTypeAutomationSettingsId.ToString() : string.Empty;
                pnlImportSchedule.Visible = true;
                
                
                //Hide encryption settings if not mynextep user
                EnableEncryptedImportRow.Visible = CurrentUser.IsNEXTEPUser;
                

                // Take the FTPPAth and parse out the server, port, and path 
                SFTPParts sftpInfo = new SFTPParts();
                if (ImportAutomationSetting.FTPPath != null)
                {
                    sftpInfo = SFTPUtility.ParseHost(ImportAutomationSetting.FTPPath, ImportAutomationSetting.FtpType);

                    txtImportFTPServer.Text = sftpInfo.Host;
                    txtImportFTPPort.Text = sftpInfo.Port.ToString();
                    txtImportFilePath.Text = sftpInfo.Path;
                }
                else if (!string.IsNullOrWhiteSpace(_tempImportFtpServer))
                {
                    txtImportFTPServer.Text = _tempImportFtpServer;

                    if (!string.IsNullOrWhiteSpace(_tempImportFtpFilePath))
                    {
                        txtImportFilePath.Text = _tempImportFtpFilePath;
                    }
                    if (!string.IsNullOrWhiteSpace(_tempImportFtpPort))
                    {
                        txtImportFTPPort.Text = _tempImportFtpPort;
                    }
                }


                if (ImportAutomationSetting.ScheduleJobId.HasValue)
                {
                    Common.API.Scheduling.Schedule importSchedule = Common.API.Scheduling.Schedule.Get(ImportAutomationSetting.ScheduleJobId.Value);
                    ddlImportStartTime.SelectedValue = importSchedule.HourToRun.ToString("00");
                    importSchedulePicker.LoadSchedule(importSchedule);
                    txtImportScheduleJobId.Text = ImportAutomationSetting.ScheduleJobId.ToString();

                    if (ImportAutomationSetting.IsScheduleEnabled)
                    {
                        cbxImport.Checked = true;
                    }
                    else
                    {
                        cbxImport.Checked = false;
                    }

                }
                else
                {
                    cbxImport.Checked = false;
                }

                if (ImportAutomationSetting.GuestAccountLocalTypeLocationId != null)
                {
                    ImportAutomationSetting.CompanyCode = CurrentCompany.CompanyIdentifier;
                    if (!string.IsNullOrEmpty(ImportAutomationSetting.FileFormat) || !string.IsNullOrEmpty(ImportAutomationSetting.GuestAccountLocalType.ImportFormat))
                    {
                        btnRunImportNow.Enabled = true;
                    }
                    else
                    {
                        btnRunImportNow.Enabled = false;
                    }
                }
                else
                {
                    btnRunImportNow.Enabled = false;
                }
            }
            else
            {
                ImportAutomationSetting = new GuestAccountLocalTypeLocationAutomationSetting(null);
                pnlImportSchedule.Visible = false;
                btnRunImportNow.Enabled = false;
            }

            if (ExportAutomationSetting.GuestAccountLocalTypeAutomationSettingsId != null)
            {
                if (ExportAutomationSetting.FileFormat != null)
                {
                    if (ddlExportOverrideFileType.Items.FindByValue(ExportAutomationSetting.FileFormat) != null)
                    {
                        ddlExportOverrideFileType.SelectedValue = ExportAutomationSetting.FileFormat;
                    }
                    else if (_tempExportFileFormatOverrideSelection != -1)
                    {
                        ddlExportOverrideFileType.SelectedIndex = _tempExportFileFormatOverrideSelection;
                    }
                }
                else if (_tempExportFileFormatOverrideSelection != -1)
                {
                    ddlExportOverrideFileType.SelectedIndex = _tempExportFileFormatOverrideSelection;
                }

                if (ExportAutomationSetting.FileNameFormat != null)
                {
                    txtExportFilenameFormat.Text = ExportAutomationSetting.FileNameFormat;
                }
                else if (!string.IsNullOrWhiteSpace(_tempExportFilenameFormat))
                {
                    txtExportFilenameFormat.Text = _tempExportFilenameFormat;
                }

                if (ExportAutomationSetting.FTPUserName != null)
                {
                    textExportFTPUsername.Text = ExportAutomationSetting.FTPUserName;
                }
                else if (!string.IsNullOrWhiteSpace(_tempExportFtpUsername))
                {
                    textExportFTPUsername.Text = _tempExportFtpUsername;
                }

                if (ExportAutomationSetting.FTPPassword != null)
                {
                    textExportFTPPassword.Attributes["value"] = ExportAutomationSetting.FTPPassword;
                }
                else if (!string.IsNullOrWhiteSpace(_tempExportFtpPassword))
                {
                    textExportFTPPassword.Attributes["value"] = _tempExportFtpPassword;
                }

                int exportFtpTypeSelection = (int) ExportAutomationSetting.FtpType;

                if (exportFtpTypeSelection != 0)
                {
                    ddlExportFtpType.SelectedIndex = exportFtpTypeSelection;
                }
                else if (_tempExportFtpTypeSelection != -1)
                {
                    ddlExportFtpType.SelectedIndex = _tempExportFtpTypeSelection;
                }

                if (_tempExportFilenameFormatSelection != -1)
                {
                    ddlExportReservedWords.SelectedIndex = _tempExportFilenameFormatSelection;
                }

                if (ExportAutomationSetting.ResetInclining)
                {
                    cbxResetInclining.Checked = ExportAutomationSetting.ResetInclining;
                }
                else if (_tempExportResetIncliningBalance)
                {
                    cbxResetInclining.Checked = _tempExportResetIncliningBalance;
                }


                txtGuestAccountLocalTypeExportSettingsId.Value = ExportAutomationSetting.GuestAccountLocalTypeAutomationSettingsId != null ? ExportAutomationSetting.GuestAccountLocalTypeAutomationSettingsId.ToString() : string.Empty;
                pnlExportSchedule.Visible = true;
                
                
                // Take the FTPPAth and parse out the server, port, and path 
                SFTPParts sftpInfo = new SFTPParts();
                if (ExportAutomationSetting.FTPPath != null)
                {
                    sftpInfo = SFTPUtility.ParseHost(ExportAutomationSetting.FTPPath, ExportAutomationSetting.FtpType);

                    txtExportFTPServer.Text = sftpInfo.Host;
                    txtExportFTPPort.Text = sftpInfo.Port.ToString();
                    txtExportFilePath.Text = sftpInfo.Path;
                }
                else if (!string.IsNullOrWhiteSpace(_tempExportFtpServer))
                {
                    txtExportFTPServer.Text = _tempExportFtpServer;

                    if (!string.IsNullOrWhiteSpace(_tempExportFtpFilePath))
                    {
                        txtExportFilePath.Text = _tempExportFtpFilePath;
                    }

                    if (!string.IsNullOrWhiteSpace(_tempExportFtpPort))
                    {
                        txtExportFTPPort.Text = _tempExportFtpPort;
                    }
                }

                if (ExportAutomationSetting.ScheduleJobId.HasValue)
                {
                    Common.API.Scheduling.Schedule exportSchedule = Common.API.Scheduling.Schedule.Get(ExportAutomationSetting.ScheduleJobId.Value);
                    ddlExportStartTime.SelectedValue = exportSchedule.HourToRun.ToString("00");
                    exportSchedulePicker.LoadSchedule(exportSchedule);
                    txtExportScheduleJobId.Text = ExportAutomationSetting.ScheduleJobId.ToString();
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

                    txtExportStartDate.SelectedDate = scheduleStartDate;
                    txtExportEndDate.SelectedDate = endDate;

                    if (ExportAutomationSetting.IsScheduleEnabled)
                    {
                        cbxExport.Checked = true;
                    }
                    else
                    {
                        cbxExport.Checked = false;
                    }
                }
                else
                {
                    cbxExport.Checked = false;
                    lblExportDateTitle.Visible = true;
                }

                if (ExportAutomationSetting.GuestAccountLocalTypeLocationId != null)
                {
                    ExportAutomationSetting.CompanyCode = CurrentCompany.CompanyIdentifier;
                    if (!string.IsNullOrEmpty(ExportAutomationSetting.FileFormat) || !string.IsNullOrEmpty(ExportAutomationSetting.GuestAccountLocalType.ExportFormat))
                    {
                        btnRunExportNow.Enabled = true;
                    }
                    else
                    {
                        btnRunExportNow.Enabled = false;
                    }
                }
                else
                {
                    btnRunExportNow.Enabled = false;
                }
            }
            else
            {
                ExportAutomationSetting = new GuestAccountLocalTypeLocationAutomationSetting(null);
                pnlExportSchedule.Visible = false;
                btnRunExportNow.Enabled = false;
            }

            if (VoucherImportAutomationSetting.GuestAccountLocalTypeAutomationSettingsId != null)
            {
                if (!string.IsNullOrWhiteSpace(VoucherImportAutomationSetting.FileFormat))
                {
                    ddlVoucherImportFileType.SelectedValue = VoucherImportAutomationSetting.FileFormat;
                }
                else if (!string.IsNullOrWhiteSpace(_tempVoucherImportFileType))
                {
                    ddlVoucherImportFileType.SelectedValue = _tempVoucherImportFileType;
                }
                if (VoucherImportAutomationSetting.FileNameFormat != null)
                {
                    txtVoucherImportFilenameFormat.Text = VoucherImportAutomationSetting.FileNameFormat;
                }
                else if (!string.IsNullOrWhiteSpace(_tempVoucherImportFilenameFormat))
                {
                    txtVoucherImportFilenameFormat.Text = _tempVoucherImportFilenameFormat;
                }

                if (VoucherImportAutomationSetting.FTPUserName != null)
                {
                    textVoucherImportFTPUsername.Text = VoucherImportAutomationSetting.FTPUserName;
                }
                else if (!string.IsNullOrWhiteSpace(_tempVoucherImportFtpUsername))
                {
                    textVoucherImportFTPUsername.Text = _tempVoucherImportFtpUsername;
                }

                if (VoucherImportAutomationSetting.FTPPassword != null)
                {
                    textVoucherImportFTPPassword.Attributes["value"] = VoucherImportAutomationSetting.FTPPassword;
                }
                else if (!string.IsNullOrWhiteSpace(_tempVoucherImportFtpPassword))
                {
                    textVoucherImportFTPPassword.Attributes["value"] = _tempVoucherImportFtpPassword;
                }

                int ftpTypeSelection = (int)VoucherImportAutomationSetting.FtpType;

                if (ftpTypeSelection != 0)
                {
                    ddlVoucherImportFtpType.SelectedIndex = ftpTypeSelection;
                }
                else if (_tempVoucherImportFtpTypeSelection != -1)
                {
                    ddlVoucherImportFtpType.SelectedIndex = _tempVoucherImportFtpTypeSelection;
                }

                if (_tempVoucherImportFilenameFormatSelection != -1)
                {
                    ddlVoucherImportReservedWords.SelectedIndex = _tempVoucherImportFilenameFormatSelection;
                }

                txtGuestAccountLocalTypeVoucherImportSettingsId.Value = VoucherImportAutomationSetting.GuestAccountLocalTypeAutomationSettingsId != null ? VoucherImportAutomationSetting.GuestAccountLocalTypeAutomationSettingsId.ToString() : string.Empty;
                pnlVoucherImportSchedule.Visible = true;

                // Take the FTPPAth and parse out the server, port, and path 
                SFTPParts sftpInfo = new SFTPParts();
                if (VoucherImportAutomationSetting.FTPPath != null)
                {
                    sftpInfo = SFTPUtility.ParseHost(VoucherImportAutomationSetting.FTPPath, VoucherImportAutomationSetting.FtpType);

                    txtVoucherImportFTPServer.Text = sftpInfo.Host;
                    txtVoucherImportFTPPort.Text = sftpInfo.Port.ToString();
                    txtVoucherImportFilePath.Text = sftpInfo.Path;
                }
                else if (!string.IsNullOrWhiteSpace(_tempVoucherImportFtpServer))
                {
                    txtVoucherImportFTPServer.Text = _tempVoucherImportFtpServer;

                    if (!string.IsNullOrWhiteSpace(_tempVoucherImportFtpFilePath))
                    {
                        txtVoucherImportFilePath.Text = _tempVoucherImportFtpFilePath;
                    }
                    if (!string.IsNullOrWhiteSpace(_tempVoucherImportFtpPort))
                    {
                        txtVoucherImportFTPPort.Text = _tempVoucherImportFtpPort;
                    }
                }

                if (VoucherImportAutomationSetting.ScheduleJobId.HasValue)
                {
                    Common.API.Scheduling.Schedule voucherImportSchedule = Common.API.Scheduling.Schedule.Get(VoucherImportAutomationSetting.ScheduleJobId.Value);
                    ddlVoucherImportStartTime.SelectedValue = voucherImportSchedule.HourToRun.ToString("00");
                    voucherImportSchedulePicker.LoadSchedule(voucherImportSchedule);
                    txtVoucherImportScheduleJobId.Text = VoucherImportAutomationSetting.ScheduleJobId.ToString();

                    if (VoucherImportAutomationSetting.IsScheduleEnabled)
                    {
                        cbxVoucherImport.Checked = true;
                    }
                    else
                    {
                        cbxVoucherImport.Checked = false;
                    }
                }
                else
                {
                    cbxVoucherImport.Checked = false;
                }

                if (VoucherImportAutomationSetting.GuestAccountLocalTypeLocationId != null)
                {
                    VoucherImportAutomationSetting.CompanyCode = CurrentCompany.CompanyIdentifier;
                    if (!string.IsNullOrEmpty(VoucherImportAutomationSetting.FileFormat) || !string.IsNullOrEmpty(VoucherImportAutomationSetting.GuestAccountLocalType.ImportFormat))
                    {
                        btnRunVoucherImportNow.Enabled = true;
                    }
                    else
                    {
                        btnRunVoucherImportNow.Enabled = false;
                    }
                }
                else
                {
                    btnRunVoucherImportNow.Enabled = false;
                }
            }
            else
            {
                VoucherImportAutomationSetting = new GuestAccountLocalTypeLocationAutomationSetting(null);
                pnlVoucherImportSchedule.Visible = false;
                btnRunVoucherImportNow.Enabled = false;
            }

            if (!string.IsNullOrEmpty(GuestAccountLocalTypeLocation.PriceLevel))
            {
                ddlPriceLevelNames.SelectedValue = GuestAccountLocalTypeLocation.PriceLevel;
            }
            else
            {
                ddlPriceLevelNames.SelectedValue = "";
            }

            if (GuestAccountLocalTypeLocation.DiscountId != Guid.Empty)
            {
                ddlDiscounts.SelectedValue = GuestAccountLocalTypeLocation.DiscountId.ToString();
                divDiscounts.Visible = true;
            }
            else
            {
                ddlDiscounts.SelectedValue = "";
                divDiscounts.Visible = false; //per joe m, deprecating discount selection here and using auto discounts as defined in payment profile / sys management
            }

            if (GuestAccountLocalTypeLocation.IncliningDailyBalanceOverride.HasValue)
            {
                txtIncDailyBalanceOverride.Value = (double)GuestAccountLocalTypeLocation.IncliningDailyBalanceOverride.Value;
            }
            else
            {
                txtIncDailyBalanceOverride.Value = 0;
            }

            if (ImportAutomationSetting.ScheduleJobId != null || ExportAutomationSetting.ScheduleJobId != null || VoucherImportAutomationSetting.ScheduleJobId != null)
            {
                // previously ran jobs
                List<ScheduleJobResult> logList = GuestAccountLocalImportExportJob.GetScheduleJobLog(ImportAutomationSetting.ScheduleJobId, ExportAutomationSetting.ScheduleJobId, VoucherImportAutomationSetting.ScheduleJobId, DateTime.Now);
                // future scheduled jobs
                List<ScheduleJobResult> newList = new List<ScheduleJobResult>();

                // if schedulejobid isn't null and the scheduled job is enabled
                if (ImportAutomationSetting.ScheduleJobId.HasValue && ImportAutomationSetting.IsScheduleEnabled)
                {
                    Schedule importSchedule = Schedule.Get(ImportAutomationSetting.ScheduleJobId.Value);

                    DateTime nextDate = DateTime.Now;
                    DateTime lastRunTime = importSchedule.PreviousCycleDateTime(DateTime.Now);
                    for (int i = 0; i < 3; i++)
                    {
                        ScheduleJobResult futureLog = new ScheduleJobResult();
                        nextDate = importSchedule.NextRunDateTime(lastRunTime);
                        lastRunTime = nextDate;
                        futureLog.EndDate = nextDate;
                        futureLog.Result = ResultType.NotRan;
                        futureLog.ErrorMessage = "Import";
                        if(nextDate > importSchedule.EndDate)
                        {
                            break;
                        }
                        newList.Add(futureLog);
                    }
                }
                if (ExportAutomationSetting.ScheduleJobId.HasValue && ExportAutomationSetting.IsScheduleEnabled)
                {
                    Schedule exportSchedule = Schedule.Get(ExportAutomationSetting.ScheduleJobId.Value);

                    DateTime nextDate = DateTime.Now;
                    DateTime lastRunTime = exportSchedule.PreviousCycleDateTime(DateTime.Now);
                    for (int i = 0; i < 3; i++)
                    {
                        ScheduleJobResult futureLog = new ScheduleJobResult();
                        nextDate = exportSchedule.NextRunDateTime(lastRunTime);
                        lastRunTime = nextDate;
                        futureLog.EndDate = nextDate;
                        futureLog.Result = ResultType.NotRan;
                        futureLog.ErrorMessage = "Export";
                        if (nextDate > exportSchedule.EndDate)
                        {
                            break;
                        }
                        newList.Add(futureLog);
                    }
                }
                if (VoucherImportAutomationSetting.ScheduleJobId.HasValue && VoucherImportAutomationSetting.IsScheduleEnabled)
                {
                    Schedule voucherImportSchedule = Schedule.Get(VoucherImportAutomationSetting.ScheduleJobId.Value);

                    DateTime nextDate = DateTime.Now;
                    DateTime lastRunTime = voucherImportSchedule.PreviousCycleDateTime(DateTime.Now);
                    for (int i = 0; i < 3; i++)
                    {
                        ScheduleJobResult futureLog = new ScheduleJobResult();
                        nextDate = voucherImportSchedule.NextRunDateTime(lastRunTime);
                        lastRunTime = nextDate;
                        futureLog.EndDate = nextDate;
                        futureLog.Result = ResultType.NotRan;
                        futureLog.ErrorMessage = "Voucher Import";
                        if (nextDate > voucherImportSchedule.EndDate)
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

        private void LoadImportFileTypeDDL()
        {
            ddlImportOverrideFileType.Items.Clear();
            ddlImportOverrideFileType.Items.Add(new ListItem("", ""));
            GuestAccountLocalTypeFileRule rules = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeLocation.LocalTypeId).GetImportRules(CurrentCompany.CompanyIdentifier);
            if (rules != null)
            {
                foreach (XmlElement format in rules.RulesXml.DocumentElement.ChildNodes)
                {
                    ddlImportOverrideFileType.Items.Add(new ListItem(format.GetAttribute("name"), format.GetAttribute("name")));
                }
            }
        }

        private void LoadExportFileTypeDDL()
        {
            ddlExportOverrideFileType.Items.Clear();
            ddlExportOverrideFileType.Items.Add(new ListItem("", ""));
            GuestAccountLocalTypeFileRule rules = GuestAccountLocalType.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeLocation.LocalTypeId).GetExportRules(CurrentCompany.CompanyIdentifier);
            if (rules != null)
            {
                foreach (XmlElement format in rules.RulesXml.DocumentElement.ChildNodes)
                {
                    ddlExportOverrideFileType.Items.Add(new ListItem(format.GetAttribute("name"), format.GetAttribute("name")));
                }
            }
        }

        private void LoadReservedWordsDDL()
        {
            ddlImportReservedWords.Items.Clear();
            ddlExportReservedWords.Items.Clear();
            ddlVoucherImportReservedWords.Items.Clear();
            foreach (KeyValuePair<string, string> kvp in _fileNameTokenizer.ReservedWords)
            {
                ddlImportReservedWords.Items.Add(new ListItem(kvp.Key, kvp.Value));
                ddlExportReservedWords.Items.Add(new ListItem(kvp.Key, kvp.Value));
                ddlVoucherImportReservedWords.Items.Add(new ListItem(kvp.Key, kvp.Value));
            }
        }

        private void LoadPriceLevels()
        {
            ddlPriceLevelNames.Items.Clear();
            ddlPriceLevelNames.Items.Add(new ListItem(string.Empty, string.Empty));
            List<string> priceLevels = GuestAccount.GetLocationPriceLevels(CurrentCompany.CompanyIdentifier, GuestAccountLocalTypeLocation.Get(GuestAccountLocalTypeLocationId, CurrentCompany.CompanyIdentifier).LocationId.ToString(), false);
            foreach (string item in priceLevels)
            {
                ddlPriceLevelNames.Items.Add(new ListItem(item));
            }
        }

        private void LoadDiscounts()
        {
            ddlDiscounts.Items.Clear();
            ddlDiscounts.Items.Add(new ListItem(string.Empty, string.Empty));
            List<KeyValuePair<string, string>> discounts = GuestAccount.GetLocationDiscounts(GuestAccountLocalTypeLocation.Get(GuestAccountLocalTypeLocationId, CurrentCompany.CompanyIdentifier).LocationId.ToString(), false);
            foreach (KeyValuePair<string, string> discountInfo in discounts)
            {
                ddlDiscounts.Items.Add(new ListItem(discountInfo.Value, discountInfo.Key));
            }
        }

        protected void txtImportFilenameFormat_TextChanged(object sender, EventArgs e)
        {
            BuildFileNamePreview();
        }

        protected void txtExportFilenameFormat_TextChanged(object sender, EventArgs e)
        {
            BuildFileNamePreview();
        }

        protected void txtVoucherImportFilenameFormat_TextChanged(object sender, EventArgs e)
        {
            BuildFileNamePreview();
        }

        private bool isSettingsValid(GuestAccountLocalTypeLocationAutomationSetting setting, FileActionType action)
        {
            bool success = false;
            if(!string.IsNullOrEmpty(setting.FTPPath) && !string.IsNullOrEmpty(setting.FTPUserName) && !string.IsNullOrEmpty(setting.FTPPassword) && !string.IsNullOrEmpty(setting.FileNameFormat))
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
                    if (action == FileActionType.Import)
                    {
                        if (!string.IsNullOrEmpty(response))
                        {
                            _importErrorText = response;
                        }
                        else
                        {
                            _importErrorText = "Could not validate connection information";
                        }
                    }

                    if (action == FileActionType.Export)
                    {
                        if (!string.IsNullOrEmpty(response))
                        {
                            _exportErrorText = response;
                        }
                        else
                        {
                            _exportErrorText = "Could not validate connection information";
                        }
                    }

                    if (action == FileActionType.VoucherImport)
                    {
                        if (!string.IsNullOrEmpty(response))
                        {
                            _voucherImportErrorText = response;
                        }
                        else
                        {
                            _voucherImportErrorText = "Could not validate connection information";
                        }
                    }
                }
                else
                {
                    if (action == FileActionType.Import)
                    {
                        _importErrorText = string.Empty;
                    }
                    if (action == FileActionType.Export)
                    {
                        _exportErrorText = string.Empty;
                    }
                    if (action == FileActionType.VoucherImport)
                    {
                        _voucherImportErrorText = string.Empty;
                    }
                }
            }
            else
            {
                if (action == FileActionType.Import)
                {
                    _importErrorText = "Not all required fields have been populated";
                }
                if (action == FileActionType.Export)
                {
                    _exportErrorText = "Not all required fields have been populated";
                }
                if (action == FileActionType.VoucherImport)
                {
                    _voucherImportErrorText = "Not all required fields have been populated";
                }
            }

            return success;
        }

        protected void SavePriceLevel()
        {
            if (GuestAccountLocalTypeLocation.PriceLevel != ddlPriceLevelNames.SelectedValue)
            {
                string selectedPriceLevel = ddlPriceLevelNames.SelectedValue;
                GuestAccountLocalTypeLocation.PriceLevel = selectedPriceLevel;
                bool pricingSuccess = GuestAccountLocalTypeLocation.AddPriceLevel(selectedPriceLevel, GuestAccountLocalTypeLocationId, CurrentCompany.CompanyIdentifier);
            }
        }

        protected void SaveDiscount()
        {
            if (ddlDiscounts.SelectedValue == string.Empty)
            {
                bool discountSuccess = GuestAccountLocalTypeLocation.RemoveDiscount(GuestAccountLocalTypeLocationId, CurrentCompany.CompanyIdentifier);
            }
            else {
                if (GuestAccountLocalTypeLocation.DiscountId.ToString() != ddlDiscounts.SelectedValue)
                {
                    string selectedDiscountId = ddlDiscounts.SelectedValue;
                    GuestAccountLocalTypeLocation.DiscountId = new Guid(selectedDiscountId);
                    bool discountSuccess = GuestAccountLocalTypeLocation.AddDiscount(new Guid(selectedDiscountId), GuestAccountLocalTypeLocationId, CurrentCompany.CompanyIdentifier);
                }
            }
        }

        protected void SaveIncliningDailyBalanceOverride()
        {
            if(DailyLimitTabLink.Visible)
            {
                decimal? incliningDailyBalanceOverride = (decimal?)txtIncDailyBalanceOverride.Value;
                if (incliningDailyBalanceOverride == 0)
                {
                    incliningDailyBalanceOverride = null;
                }
                GuestAccountLocalTypeLocation.AddIncliningDailyBalanceOverride(incliningDailyBalanceOverride, GuestAccountLocalTypeLocationId, CurrentCompany.CompanyIdentifier);
            }
        }

        public static void ClearTempImportFields()
        {
            _importErrorText = string.Empty;
            _tempImportFtpTypeSelection = -1;
            _tempImportFtpServer = string.Empty;
            _tempImportFtpPort = string.Empty;
            _tempImportFtpFilePath = string.Empty;
            _tempImportFtpUsername = string.Empty;
            _tempImportFtpPassword = string.Empty;
            _tempImportFilenameFormat = string.Empty;
            _tempImportFilenameFormatSelection = -1;
            _tempImportFileFormatOverrideSelection = -1;
            _tempImportEnableEncryption = false;
        }

        public static void ClearTempExportFields()
        {
            _exportErrorText = string.Empty;
            _tempExportFtpTypeSelection = -1;
            _tempExportFtpServer = string.Empty;
            _tempExportFtpPort = string.Empty;
            _tempExportFtpFilePath = string.Empty;
            _tempExportFtpUsername = string.Empty;
            _tempExportFtpPassword = string.Empty;
            _tempExportFilenameFormat = string.Empty;
            _tempExportFilenameFormatSelection = -1;
            _tempExportFileFormatOverrideSelection = -1;
            _tempExportResetIncliningBalance = false;
        }

        public static void ClearTempVoucherImportFields()
        {
            _voucherImportErrorText = string.Empty;
            _tempVoucherImportFtpTypeSelection = -1;
            _tempVoucherImportFtpServer = string.Empty;
            _tempVoucherImportFtpPort = string.Empty;
            _tempVoucherImportFtpFilePath = string.Empty;
            _tempVoucherImportFtpUsername = string.Empty;
            _tempVoucherImportFtpPassword = string.Empty;
            _tempVoucherImportFilenameFormat = string.Empty;
            _tempVoucherImportFileType = string.Empty;
            _tempVoucherImportFilenameFormatSelection = -1;
        }

        protected void SaveImport()
        {
            _tempImportFtpTypeSelection = ddlImportFtpType.SelectedIndex;
            _tempImportFtpServer = txtImportFTPServer.Text;
            _tempImportFtpFilePath = txtImportFilePath.Text;
            _tempImportFtpPort = txtImportFTPPort.Text;
            _tempImportFtpUsername = textImportFTPUsername.Text;
            _tempImportFtpPassword = textImportFTPPassword.Text;
            _tempImportFilenameFormat = txtImportFilenameFormat.Text;
            _tempImportFilenameFormatSelection = ddlImportReservedWords.SelectedIndex;
            _tempImportFileFormatOverrideSelection = ddlImportOverrideFileType.SelectedIndex;
            _tempImportEnableEncryption = chkBoxEnableEncryptedImport.Checked;

            // Concatenate the text before saving it into the db
            string ftpInfo = SFTPUtility.ConcatHostPortPath(txtImportFTPServer.Text, txtImportFTPPort.Text, txtImportFilePath.Text);
            if (ImportAutomationSetting.FTPPath != ftpInfo ||
                ImportAutomationSetting.FTPUserName != textImportFTPUsername.Text ||
                ImportAutomationSetting.FTPPassword != textImportFTPPassword.Text ||
                ImportAutomationSetting.FileNameFormat != txtImportFilenameFormat.Text ||
                ImportAutomationSetting.FileFormat != ddlImportOverrideFileType.SelectedValue ||
                ImportAutomationSetting.EnableEncryptedImport != chkBoxEnableEncryptedImport.Checked)
            {
                ImportAutomationSetting.GuestAccountLocalTypeLocationId = GuestAccountLocalTypeLocationId;
                ImportAutomationSetting.FileActionType = FileActionType.Import;
                ImportAutomationSetting.FTPPath = ftpInfo;
                ImportAutomationSetting.FTPUserName = textImportFTPUsername.Text;
                ImportAutomationSetting.FTPPassword = textImportFTPPassword.Text;
                ImportAutomationSetting.FileNameFormat = txtImportFilenameFormat.Text;
                ImportAutomationSetting.EnableEncryptedImport = chkBoxEnableEncryptedImport.Checked;

                if (ddlImportOverrideFileType.SelectedValue == string.Empty)
                {
                    ImportAutomationSetting.FileFormat = null;
                }
                else
                {
                    ImportAutomationSetting.FileFormat = ddlImportOverrideFileType.SelectedValue;
                }

                ImportAutomationSetting.FtpType = (FTPType)ddlImportFtpType.SelectedIndex;

                if (isSettingsValid(ImportAutomationSetting, FileActionType.Import))
                {
                    ImportAutomationSetting.Save(CurrentCompany.CompanyIdentifier);
                }
            }
        }

        protected void SaveExport()
        {
            _tempExportFtpTypeSelection = ddlExportFtpType.SelectedIndex;
            _tempExportFtpServer = txtExportFTPServer.Text;
            _tempExportFtpPort = txtExportFTPPort.Text;
            _tempExportFtpFilePath = txtExportFilePath.Text;
            _tempExportFtpUsername = textExportFTPUsername.Text;
            _tempExportFtpPassword = textExportFTPPassword.Text;
            _tempExportFilenameFormat = txtExportFilenameFormat.Text;
            _tempExportFilenameFormatSelection = ddlExportReservedWords.SelectedIndex;
            _tempExportFileFormatOverrideSelection = ddlExportOverrideFileType.SelectedIndex;
            _tempExportResetIncliningBalance = cbxResetInclining.Checked;

            // Concatenate the text before saving it into the db
            string ftpInfo = SFTPUtility.ConcatHostPortPath(txtExportFTPServer.Text, txtExportFTPPort.Text, txtExportFilePath.Text);

            if (ExportAutomationSetting.FTPPath != ftpInfo ||
                ExportAutomationSetting.FTPUserName != textExportFTPUsername.Text ||
                ExportAutomationSetting.FTPPassword != textExportFTPPassword.Text ||
                ExportAutomationSetting.FileNameFormat != txtExportFilenameFormat.Text ||
                ExportAutomationSetting.FileFormat != ddlExportOverrideFileType.SelectedValue ||
                ExportAutomationSetting.ResetInclining != cbxResetInclining.Checked ||
                ExportAutomationSetting.FtpType != (FTPType)ddlExportFtpType.SelectedIndex)
            {
                ExportAutomationSetting.GuestAccountLocalTypeLocationId = GuestAccountLocalTypeLocationId;
                ExportAutomationSetting.FileActionType = FileActionType.Export;
                ExportAutomationSetting.FTPPath = ftpInfo;
                ExportAutomationSetting.FTPUserName = textExportFTPUsername.Text;
                ExportAutomationSetting.FTPPassword = textExportFTPPassword.Text;
                ExportAutomationSetting.FileNameFormat = txtExportFilenameFormat.Text;
                ExportAutomationSetting.ResetInclining = cbxResetInclining.Checked;
                if (ddlExportOverrideFileType.SelectedValue == string.Empty)
                {
                    ExportAutomationSetting.FileFormat = null;
                }
                else
                {
                    ExportAutomationSetting.FileFormat = ddlExportOverrideFileType.SelectedValue;
                }

                ExportAutomationSetting.FtpType = (FTPType)ddlExportFtpType.SelectedIndex;

                if (isSettingsValid(ExportAutomationSetting, FileActionType.Export))
                {
                    ExportAutomationSetting.Save(CurrentCompany.CompanyIdentifier);
                }
            }
        }

        protected void SaveVoucherImport()
        {
            _tempVoucherImportFtpTypeSelection = ddlVoucherImportFtpType.SelectedIndex;
            _tempVoucherImportFtpServer = txtVoucherImportFTPServer.Text;
            _tempVoucherImportFtpFilePath = txtVoucherImportFilePath.Text;
            _tempVoucherImportFtpPort = txtVoucherImportFTPPort.Text;
            _tempVoucherImportFtpUsername = textVoucherImportFTPUsername.Text;
            _tempVoucherImportFtpPassword = textVoucherImportFTPPassword.Text;
            _tempVoucherImportFilenameFormat = txtVoucherImportFilenameFormat.Text;
            _tempVoucherImportFileType = ddlVoucherImportFileType.SelectedValue;
            _tempVoucherImportFilenameFormatSelection = ddlVoucherImportReservedWords.SelectedIndex;

            // Concatenate the text before saving it into the db
            string ftpInfo = SFTPUtility.ConcatHostPortPath(txtVoucherImportFTPServer.Text, txtVoucherImportFTPPort.Text, txtVoucherImportFilePath.Text);
            if (VoucherImportAutomationSetting.FTPPath != ftpInfo ||
                VoucherImportAutomationSetting.FTPUserName != textVoucherImportFTPUsername.Text ||
                VoucherImportAutomationSetting.FTPPassword != textVoucherImportFTPPassword.Text ||
                VoucherImportAutomationSetting.FileNameFormat != txtVoucherImportFilenameFormat.Text ||
                VoucherImportAutomationSetting.FileFormat != ddlVoucherImportFileType.SelectedValue)
            {
                VoucherImportAutomationSetting.GuestAccountLocalTypeLocationId = GuestAccountLocalTypeLocationId;
                VoucherImportAutomationSetting.FileActionType = FileActionType.VoucherImport;
                VoucherImportAutomationSetting.FTPPath = ftpInfo;
                VoucherImportAutomationSetting.FTPUserName = textVoucherImportFTPUsername.Text;
                VoucherImportAutomationSetting.FTPPassword = textVoucherImportFTPPassword.Text;
                VoucherImportAutomationSetting.FileNameFormat = txtVoucherImportFilenameFormat.Text;
                VoucherImportAutomationSetting.FileFormat = ddlVoucherImportFileType.SelectedValue;

                VoucherImportAutomationSetting.FtpType = (FTPType)ddlVoucherImportFtpType.SelectedIndex;

                if (isSettingsValid(VoucherImportAutomationSetting, FileActionType.VoucherImport))
                {
                    VoucherImportAutomationSetting.Save(CurrentCompany.CompanyIdentifier);
                }
            }
        }

        protected void SaveSchedule()
        {
            if (cbxImport.Checked || cbxExport.Checked || cbxVoucherImport.Checked)
            {
                if ((!importSchedulePicker.IsValid(false) && cbxImport.Checked) && (!exportSchedulePicker.IsValid(false) && cbxExport.Checked) && (!voucherImportSchedulePicker.IsValid(false) && cbxVoucherImport.Checked))
                {
                    return;
                }

                if (cbxImport.Checked)
                {
                    if (importSchedulePicker.IsValid(false))
                    {
                        Common.API.Scheduling.Schedule importSchedule = importSchedulePicker.GetSchedule();
                        importSchedule.HourToRun = int.Parse(ddlImportStartTime.SelectedValue);
                        importSchedule.Name = string.Format("{0} Import", CurrentLocation.Name);

                        int? scheduleId = ImportAutomationSetting.SaveSchedule(importSchedule, CurrentCompany.CompanyIdentifier, true);
                        txtImportScheduleJobId.Text = scheduleId.HasValue ? scheduleId.ToString() : string.Empty;
                    }
                }

                if (cbxExport.Checked)
                {
                    if (exportSchedulePicker.IsValid(false))
                    {
                        Common.API.Scheduling.Schedule exportSchedule = exportSchedulePicker.GetSchedule();
                        exportSchedule.HourToRun = int.Parse(ddlExportStartTime.SelectedValue);
                        exportSchedule.Name = string.Format("{0} Export", CurrentLocation.Name);

                        int? scheduleId = ExportAutomationSetting.SaveSchedule(exportSchedule, CurrentCompany.CompanyIdentifier, true);
                        txtExportScheduleJobId.Text = scheduleId.HasValue ? scheduleId.ToString() : string.Empty;
                    }
                }

                if (cbxVoucherImport.Checked)
                {
                    if (voucherImportSchedulePicker.IsValid(false))
                    {
                        Common.API.Scheduling.Schedule voucherImportSchedule = voucherImportSchedulePicker.GetSchedule();
                        voucherImportSchedule.HourToRun = int.Parse(ddlVoucherImportStartTime.SelectedValue);
                        voucherImportSchedule.Name = string.Format("{0} Voucher Import", CurrentLocation.Name);

                        int? scheduleId = VoucherImportAutomationSetting.SaveSchedule(voucherImportSchedule, CurrentCompany.CompanyIdentifier, true);
                        txtVoucherImportScheduleJobId.Text = scheduleId.HasValue ? scheduleId.ToString() : string.Empty;
                    }
                }
            }

            if (!cbxImport.Checked && !string.IsNullOrEmpty(txtImportScheduleJobId.Text))
            {
                Common.API.Scheduling.Schedule importSchedule = importSchedulePicker.GetSchedule();
                ImportAutomationSetting.SaveSchedule(importSchedule, CurrentCompany.CompanyIdentifier, cbxImport.Checked);
                txtImportScheduleJobId.Text = string.Empty;
            }

            if (!cbxExport.Checked && !string.IsNullOrEmpty(txtExportScheduleJobId.Text))
            {
                Common.API.Scheduling.Schedule exportSchedule = exportSchedulePicker.GetSchedule();
                ExportAutomationSetting.SaveSchedule(exportSchedule, CurrentCompany.CompanyIdentifier, cbxExport.Checked);
                txtExportScheduleJobId.Text = string.Empty;
            }

            if (!cbxVoucherImport.Checked && !string.IsNullOrEmpty(txtVoucherImportScheduleJobId.Text))
            {
                Common.API.Scheduling.Schedule voucherImportSchedule = voucherImportSchedulePicker.GetSchedule();
                VoucherImportAutomationSetting.SaveSchedule(voucherImportSchedule, CurrentCompany.CompanyIdentifier, cbxVoucherImport.Checked);
                txtVoucherImportScheduleJobId.Text = string.Empty;
            }
        }

        protected void btnRunImportNow_Click(object sender, EventArgs e)
        {
            GuestAccountLocalTypeLocationJobResult importResult = ImportAutomationSetting.ImportFile(Guid.Parse(CurrentCompany.CompanyId), CurrentUser);
            if(importResult.SuccessCount > 0)
            {
                lblImportSuccess.Visible = true;
                lblImportSuccess.Text = $"Successfully imported {importResult.SuccessCount} records";
            }
            else
            {
                lblImportSuccess.Visible = false;
            }

            foreach (KeyValuePair<int, string> kvp in importResult.ImportErrors)
            {
                LogImportError(kvp.Value, kvp.Key);
            }

            foreach (string error in importResult.NotificationErrors)
            {
                base.BasePage.AddNotificationError(error);
            }
        }

        protected void btnRunExportNow_Click(object sender, EventArgs e)
        {
            DateTime startDate = new DateTime();
            DateTime endDate = new DateTime();
            TimeSpan startTime;
            TimeSpan endTime;

            //Export start and end date fields are always enabled and defaulted when there is a schedule set up.
            //Customer can change the date when clicking this button.
            if (txtExportStartDate.SelectedDate.HasValue)
            {
                startDate = txtExportStartDate.SelectedDate.Value;
            }

            if (txtExportEndDate.SelectedDate.HasValue)
            {
                endDate = txtExportEndDate.SelectedDate.Value;
            }

            if (!string.IsNullOrWhiteSpace(ddlExportRunNowStartTime.SelectedValue))
            {
                string hoursToAddString = ddlExportRunNowStartTime.SelectedValue + ":00";
                startTime = TimeSpan.Parse(hoursToAddString);
                startDate = startDate.Add(startTime);
            }

            if (!string.IsNullOrWhiteSpace(ddlExportRunNowEndTime.SelectedValue))
            {
                string hoursToAddString = ddlExportRunNowEndTime.SelectedValue + ":00";
                endTime = TimeSpan.Parse(hoursToAddString);
                endDate = endDate.Add(endTime);
            }
 
            Logger.Publish(Log.LogLevel.Informational, $"Manually Running Export for job: {txtExportScheduleJobId.Text}, Start {startDate.ToString()}, End {endDate.ToString()} ");

            GuestAccountLocalTypeLocationJobResult exportResult = ExportAutomationSetting.ExportFile(Guid.Parse(CurrentCompany.CompanyId), startDate, endDate, cbxResetInclining.Checked);
            if (exportResult.SuccessCount > 0 && exportResult.NotificationErrors != null && exportResult.NotificationErrors.Count == 0)
            {
                lblExportSuccess.Visible = true;
                lblExportSuccess.Text = $"Successfully exported {exportResult.SuccessCount} records";
            }
            else
            {
                lblExportSuccess.Visible = false;
            }

            foreach (string error in exportResult.NotificationErrors)
            {
                base.BasePage.AddNotificationError(error);
            }
        }

        protected void btnRunVoucherImportNow_Click(object sender, EventArgs e)
        {
            GuestAccountLocalTypeLocationJobResult voucherImportResult = VoucherImportAutomationSetting.VoucherImportFile(Guid.Parse(CurrentCompany.CompanyId), CurrentUser);
            if (voucherImportResult.SuccessCount > 0)
            {
                lblVoucherImportSuccess.Visible = true;
                lblVoucherImportSuccess.Text = $"Successfully imported {voucherImportResult.SuccessCount} vouchers";
            }
            else
            {
                lblVoucherImportSuccess.Visible = false;
            }

            foreach (KeyValuePair<int, string> kvp in voucherImportResult.ImportErrors)
            {
                LogVoucherImportError(kvp.Value, kvp.Key);
            }

            foreach (string error in voucherImportResult.NotificationErrors)
            {
                base.BasePage.AddNotificationError(error);
            }
        }

        private void LogImportError(Common.Exceptions.BusinessRuleException bex, int line)
        {
            foreach (string error in bex.RuleErrors)
            {
                LogImportError(error, line);
            }
        }

        private void LogImportError(string errorMsg, int line)
        {
            string msg = string.Format("Skipping import for row {0} - {1}", line, errorMsg);
            blImportErrors.Items.Add(msg);
        }

        private void LogVoucherImportError(string errorMsg, int line)
        {
            string msg = string.Format("Skipping voucher import for row {0} - {1}", line, errorMsg);
            blVoucherImportErrors.Items.Add(msg);
        }

        protected void btnSaveAll_Click(object sender, EventArgs e)
        {

           _lastVisitedTab = gatlTabName.Value;

            SaveDiscount();
            SavePriceLevel();
            SaveIncliningDailyBalanceOverride();

            if (_lastVisitedTab.Equals("ImportTab"))
            {
                ClearTempExportFields();
                ClearTempVoucherImportFields();
                SaveImport();
            }
            else if (_lastVisitedTab.Equals("ExportTab"))
            {
                ClearTempImportFields();
                ClearTempVoucherImportFields();
                SaveExport();
            }
            else if (_lastVisitedTab.Equals("VoucherImportTab"))
            {
                ClearTempImportFields();
                ClearTempExportFields();
                SaveVoucherImport();
            }
            
            if (!string.IsNullOrEmpty(txtImportScheduleJobId.Text) || !string.IsNullOrEmpty(txtExportScheduleJobId.Text) || !string.IsNullOrEmpty(txtVoucherImportScheduleJobId.Text) || 
                cbxExport.Checked || cbxImport.Checked || cbxVoucherImport.Checked)
            {
                SaveSchedule();
            }

        }
    }
}