using System;
using System.Collections.Generic;

using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Xml;

using System.Net;
using System.Linq;
using System.ComponentModel;
using NEXTEP.Common.Enumerations;

using NEXTEP.Log;
using Microsoft.Reporting.WebForms;

namespace NEXTEP.Gateway.Common.API
{
    public class ReportSettings
    {
        public enum ReportRenderFormat
        {
            [Description("PDF")]
            PDF = 0,
            [Description("Excel")]
            Excel = 1,
            [Description("Image")]
            Image = 2,
            [Description("Word")]
            Word = 3,
            [Description("CSV")]
            CSV = 4,
            [Description("Tab Delimited")]
            Tab = 5
        }

        public enum ReportFrequency
        {
            Daily = 0,
            Weekly = 1,
            Monthly = 2
        }

        public enum ReportUnits
        {
            Sales = 0,
            Pounds = 1
        }

        private bool RemoteFileExists(string url)
        {
            try
            {
                //Creating the HttpWebRequest
                HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
                //Setting the Request method HEAD, you can also use GET too.
                request.Method = "HEAD";
                //Getting the Web Response.
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                //Returns TURE if the Status code == 200
                return (response.StatusCode == HttpStatusCode.OK);
            }
            catch
            {
                //Any exception will returns false.
                return false;
            }
        }


        #region Fields

        private string _reportName;
        private string _reportFileName;
        private string _scheduleName;
        private string _startDate;
        private string _endDate;
        private string _startTime;
        private string _endTime;
        private string _selectedCompanyIdentifier;
        private string _location;
        private string _categories;
        private string _locations;
        private string _format;
        private string _units;
        private string _details;
        private string _orderAmount;
        private string _pluStart;
        private string _pluEnd;
        private string _companyIdentifier;
        private string _reportParamLocation;
        private string _reportParamDateRange;
        private string _reportParamDataLabels;
        private API.Reports _report;
        private string _tempFileName;
        private string _exportFolderPath;
        private Guid _itemClassId = Guid.Empty;
        private Guid _inventoryClassId = Guid.Empty;
        private string _userName = null;
        private bool _emailInline = false;
        private bool _allowUnsubcribe = false;
        private bool _forScheduler = false;
        private Guid _employeeId = Guid.Empty;
        private string _dateRange = string.Empty;
        private Guid? _userId;
        private string _pastPeriod = null;
        private string _cmpStartDate;
        private string _cmpEndDate;
        private string _reconcileFromDate;
        private string _reconcileToDate;
        private string _cmpDateRange = string.Empty;
        private string _minuteSelectionValue = "60";
        private string _registerNumber = string.Empty;
        private string _transactionRangeBegin = string.Empty;
        private string _transactionRangeEnd = string.Empty;
        private string _sortByField = string.Empty;
        private bool _forceDateTime = false;
        private string _population = string.Empty;
        private string _origin = string.Empty;
        private List<string> _reportParameterNames;
        #endregion

        #region Constructors

        public ReportSettings(Reports report = null)
        {
            // Set time boundary to defaults.
            _startTime = GetStartTimeDefault();
            _endTime = GetEndTimeDefault();

            _units = ((int)ReportUnits.Sales).ToString();
            _reportParamLocation = string.Empty;
            _reportParamDateRange = string.Empty;
            _tempFileName = string.Empty;
            _exportFolderPath = string.Empty;

            _itemClassId = Guid.Empty;
            _inventoryClassId = Guid.Empty;

            if (report != null)
            {
                Report = report;
            }
        }

        #endregion

        #region Properties

        public int? GuestAccountLocalTypeId { get; set; }
        public string GuestAccountLocalTypeName { get; set; }

        public int? ReasonCodeId { get; set; }

		public List<string> ChargeableAccountTypeIds { get; set; }

        public bool? Details2 { get; set; }
        public bool? Details3 { get; set; }
        public bool? IncludeCancelledOrders { get; set; }

        public string PastPeriod
        {
            get { return _pastPeriod; }
            set { _pastPeriod = value; }
        }


        public Guid? UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }

        public string UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }


        /// <summary>
        /// Gets or sets the report name.
        /// </summary>
        public string ReportName
        {
            get { return _reportName; }
            set { _reportName = value; }
        }
        public string MinuteSelectionValue
        {
            get { return _minuteSelectionValue; }
            set { _minuteSelectionValue = value; }
        }
        public string ReportFileName
        {
            get { return _reportFileName; }
            set { _reportFileName = value; }
        }

        /// <summary>
        /// Gets or sets the schedule name.
        /// </summary>
        public string ScheduleName
        {
            get { return _scheduleName; }
            set { _scheduleName = value; }
        }

        public string DateRange
        {
            get { return _dateRange; }
            set { _dateRange = value; }
        }


        public string CmpDateRange
        {
            get { return _cmpDateRange; }
            set { _cmpDateRange = value; }
        }

        /// <summary>
        /// Gets or sets the start date as {mm/dd/yyyy} formatted string.
        /// </summary>
        public string StartDate
        {
            get { return _startDate; }
            set
            {
                _startDate = value;
                _reportParamDateRange = null;
            }
        }

        /// <summary>
        /// Gets or sets the end date as {mm/dd/yyyy} formatted string.
        /// </summary>
        public string EndDate
        {
            get
            {
                if (_startDate != null && _startDate.Length > 0 && Report.DaysAfterStart != null && Report.DaysAfterStart > 0)
                {
                    DateTime start = DateTime.Parse(_startDate);

                    string timeSetting = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyIdentifier(CompanyIdentifier, "ReportTime");
                    if (timeSetting == "true")
                    {
                        // Because of how scheduled reports determine start/end date, when the global time setting for the company is on AND the report has a DaysAfterStart value, the end date needs to be 1 less
                        DateTime endDate;
                        if (_forScheduler)
                        {
                            endDate = start.AddDays(Report.DaysAfterStart.Value - 1);
                        }
                        else
                        {
                            endDate = start.AddDays(Report.DaysAfterStart.Value - 1);
                        }
                        
                        return endDate.ToString("MM/dd/yyyy");
                    }
                    else
                    {
                        return start.AddDays(Report.DaysAfterStart.Value - 1).ToString("MM/dd/yyyy");
                    }
                }
                return _endDate;
            }
            set
            {
                _endDate = value;
                _reportParamDateRange = null;
            }
        }

        public Uri ReportServer
        {
            get {
                string reportingUri = NEXTEP.Gateway.Common.Properties.Settings.Default.ReportingUri;
                if (string.IsNullOrWhiteSpace(reportingUri))
                {
                    reportingUri = "http://10.0.1.32/ReportServer";
                }
                return new Uri(reportingUri);
            }
        }


        public Tuple<List<ReportParameter>, string, string> GetServerReportParameters(List<string> reportParmNames)
        {
            List<ReportParameter> parameters = new List<ReportParameter>();

            _reportParameterNames = reportParmNames;

            string rawConnectionString = this.GetConnectionString();
            string[] connectionStringPieces = rawConnectionString.Split(';');

            string serverConnection = null;
            string intialCatalog = null;
            string userName = null;
            string passWord = null;
            foreach (string connectionPiece in connectionStringPieces)
            {
                if (connectionPiece.ToLower().Contains("server"))
                {
                    serverConnection = connectionPiece + ";";
                    serverConnection = serverConnection.Substring(serverConnection.LastIndexOf('=') + 1);
                }

                if (connectionPiece.ToLower().Contains("catalog"))
                {
                    intialCatalog = connectionPiece + ";";
                }

                if (connectionPiece.ToLower().Contains("user"))
                {
                    userName = connectionPiece.Split('=').Last();
                }

                if (connectionPiece.ToLower().Contains("password"))
                {
                    passWord = connectionPiece.Split('=').Last();
                }

                if (serverConnection != null && intialCatalog != null && userName != null && passWord != null)
                {
                    break;
                }

            }

            string dbConneciton = "Data Source=" + serverConnection + intialCatalog + "Persist Security Info=False;";

            //Required for all server reports
            ReportParameter serverName = new ReportParameter(GetParameterName("ServerName"), dbConneciton);
            parameters.Add(serverName);

            //Required by all reports
            ReportParameter location = new ReportParameter(GetParameterName("Location"), _reportParamLocation);
            parameters.Add(location);


            if (_reportParamDateRange == null || _reportParamDateRange == string.Empty)
            {
                string timeSetting = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyIdentifier(_companyIdentifier, "ReportTime");
                if (timeSetting == "true" && !string.IsNullOrEmpty(_startTime) && !string.IsNullOrEmpty(_endTime))
                {
                    string startTimeUI = _startTime.Substring(0, 2);
                    int theHour = int.Parse(startTimeUI);
                    if (theHour == 0)
                        startTimeUI = "12:";
                    else if (13 <= theHour && theHour <= 23)
                        startTimeUI = (theHour - 12).ToString() + ":";
                    else
                        startTimeUI += ":";
                    startTimeUI += _startTime.Substring(3, 2);
                    startTimeUI += theHour < 12 ? " AM" : " PM";
                    string endTimeUI = _endTime.Substring(0, 2);
                    theHour = int.Parse(endTimeUI);
                    if (theHour == 0)
                        endTimeUI = "12:";
                    else if (13 <= theHour && theHour <= 23)
                        endTimeUI = (theHour - 12).ToString() + ":";
                    else
                        endTimeUI += ":";
                    endTimeUI += _endTime.Substring(3, 2);
                    endTimeUI += theHour < 12 ? " AM" : " PM";
                    if (!_report.HasSetting(ReportSettingType.BreakDatesIntoTables))
                    {
                        _reportParamDateRange = _startDate + " " + startTimeUI + " - " + EndDate + " " + endTimeUI;
                    }
                    else
                    {
                        _reportParamDateRange = startTimeUI + " - " + endTimeUI;
                    }
                }
                else
                {
                    _reportParamDateRange = _startDate + " - " + EndDate;
                }

                // handle hidden date parms
                // set report parameter date range if parts are hidden
                bool hideFromDate = _report.HasSetting(ReportSettingType.HideFromDate) && int.Parse(_report.Settings[(int)ReportSettingType.HideFromDate]) > 0;
                bool hideToDate = _report.HasSetting(ReportSettingType.HideToDate) && int.Parse(_report.Settings[(int)ReportSettingType.HideToDate]) > 0;
                int dashPosition = _reportParamDateRange.IndexOf("-");
                if (hideFromDate && hideToDate)
                {
                    _reportParamDateRange = "";
                }
                else
                {
                    if (hideFromDate)
                    {
                        _reportParamDateRange = _reportParamDateRange.Substring(dashPosition + 1);
                    }
                    if (hideToDate)
                    {
                        _reportParamDateRange = _reportParamDateRange.Substring(0, dashPosition);
                    }
                }
            }
            if (_report.HasSetting(ReportSettingType.BreakDatesIntoTables))
            {
                string titletoGenerate = _reportParamDateRange + " ";

                DateTime? lastDate = null;
                List<DateTime> consecutiveDates = new List<DateTime>();
                //user has no dates selected, use the start and end dates from settings.
                if (Report.DatesForTable == null || Report.DatesForTable.Count == 0)
                {
                    AdvancedDate adtoAdd = new AdvancedDate
                    {
                        StartDate = Convert.ToDateTime(_startDate + " " + _startTime),
                        EndDate = Convert.ToDateTime(EndDate + " " + _endTime)
                    };
                    Report.DatesForTable.Add(adtoAdd);
                }
                foreach (AdvancedDate datetoadd in Report.DatesForTable)
                {
                    if (lastDate != null)
                    {
                        TimeSpan ts = datetoadd.StartDate - (DateTime)lastDate;
                        if (Math.Abs(ts.TotalDays) > 1)
                        {
                            if (consecutiveDates.Count > 1)
                            {
                                titletoGenerate += $"{consecutiveDates.Min().ToShortDateString()}-{consecutiveDates.Max().ToShortDateString()} ,";
                            }
                            else
                            {
                                titletoGenerate += $"{consecutiveDates.Min().ToShortDateString()} ,";
                            }
                            consecutiveDates = new List<DateTime>();
                        }
                        consecutiveDates.Add(datetoadd.StartDate);
                    }
                    else
                    {
                        consecutiveDates.Add(datetoadd.StartDate);
                    }

                    lastDate = datetoadd.StartDate;
                }
                if (consecutiveDates.Count > 1)
                {
                    titletoGenerate += $"{consecutiveDates.Min().ToShortDateString()}-{consecutiveDates.Max().ToShortDateString()} ,";
                }
                else if (consecutiveDates.Count == 1)
                {
                    titletoGenerate += $"{consecutiveDates.Min().ToShortDateString()} ,";
                }
                else
                {
                    titletoGenerate += $"{StartDate} ,";
                }
                if (titletoGenerate.EndsWith(",")) titletoGenerate = titletoGenerate.Substring(0, titletoGenerate.Length - 1);
                _reportParamDateRange = titletoGenerate;
            }

            ReportParameter dateRange = new ReportParameter(GetParameterName("DateRange"), _reportParamDateRange);
            parameters.Add(dateRange);

            ReportParameter dataLabels = new ReportParameter(GetParameterName("DataLabels"), _reportParamDataLabels ?? string.Empty);
            parameters.Add(dataLabels);

            ReportParameter ReportLogo;
            if (RemoteFileExists(NEXTEP.Gateway.Common.Properties.Settings.Default.ApplicationURL + "App_Themes/" + Company.GetCompanyFromCompanyIdentifier(_companyIdentifier).WebsiteTheme + "/Images/reportlogo.jpg"))
            {
                ReportLogo = new ReportParameter(GetParameterName("ReportLogo"), NEXTEP.Gateway.Common.Properties.Settings.Default.ApplicationURL + "App_Themes/" + Company.GetCompanyFromCompanyIdentifier(_companyIdentifier).WebsiteTheme + "/Images/reportlogo.jpg");
            }
            else
            {
                ReportLogo = new ReportParameter(GetParameterName("ReportLogo"), NEXTEP.Gateway.Common.Properties.Settings.Default.ApplicationURL + "App_Themes/" + "NEXTEP" + "/Images/reportlogo.jpg");
            }
            parameters.Add(ReportLogo);

            //Optional Parameters
            if (_report.HasSetting(ReportSettingType.Units))
            {
                ReportParameter units = new ReportParameter(GetParameterName("Units"), _units); //same units as last time. 0 or 1
                parameters.Add(units);
            }

            if (_report.HasSetting(ReportSettingType.Details2))
            {
                string details2Value = Details2 == null ? "false" : Details2.Value.ToString().ToLower();
                ReportParameter showDetails2 = new ReportParameter(GetParameterName("ShowDetails2"), details2Value); //will be true or false
                parameters.Add(showDetails2);
            }

           


            if (_report.HasSetting(ReportSettingType.Details) && _details != null && _details != string.Empty && _report.HasSetting(ReportSettingType.OrderAmount) && !String.IsNullOrEmpty(_orderAmount))
            {
                ReportParameter amount = new ReportParameter(GetParameterName("Amount"), _orderAmount);
                parameters.Add(amount);
            }

            if (_report.HasSetting(ReportSettingType.ChooseField) && !string.IsNullOrEmpty(ReportParamItem))
            {
                ReportParameter items = new ReportParameter(GetParameterName("Items"), ReportParamItem);
                parameters.Add(items);
            }

            if (int.Parse(_report.SettingValue(ReportSettingType.AccountType, "0")) > 0)
            {
                ReportParameter accountTypeName = new ReportParameter(GetParameterName("AccountTypeName"), (GuestAccountLocalTypeName ?? string.Empty));
                parameters.Add(accountTypeName);
            }

            ReportParameter tempParam;
            if (!Report.HasSetting(ReportSettingType.BreakDatesIntoTables))
            {
                if (Report.HasSetting(ReportSettingType.Date) && _startDate != null && _startDate != string.Empty)
                {
                    tempParam = new ReportParameter(GetParameterName("FromDateTime"), StartDate + " " + StartTime);
                    parameters.Add(tempParam);
                }
                else
                {
                    if (Report.HasSetting(ReportSettingType.Date))
                    {
                        string nullStr = null;
                        tempParam = new ReportParameter(GetParameterName("FromDateTime"), nullStr);
                        parameters.Add(tempParam);
                    }
                }

                if (Report.HasSetting(ReportSettingType.Date) && EndDate != null && EndDate != string.Empty)
                {
                    tempParam = new ReportParameter(GetParameterName("ToDateTime"), EndDate + " " + EndTime);
                    parameters.Add(tempParam);
                }
                else
                {
                    if (Report.HasSetting(ReportSettingType.Date))
                    {
                        string nullStr = null;
                        tempParam = new ReportParameter(GetParameterName("ToDateTime"), nullStr);
                        parameters.Add(tempParam);
                    }
                }
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlTextWriter.Create(sb, settings);
                writer.WriteStartElement("advanceddate");
                foreach (AdvancedDate datetoadd in Report.DatesForTable)
                {
                    writer.WriteStartElement("date");
                    writer.WriteElementString("starttime", datetoadd.StartDate.ToString());
                    writer.WriteElementString("endtime", datetoadd.EndDate.ToString());
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
                writer.Close();

                tempParam = new ReportParameter(GetParameterName("TimeSlotVarChar"), sb.ToString()); //Create and Pass in XML to be interpreted by the stored proc. 
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Location) && _location != null && _location != string.Empty)
            {
                tempParam = new ReportParameter(GetParameterName("LocationNumber"), Location);
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.MinutesSelections) && !string.IsNullOrEmpty(_minuteSelectionValue))
            {
                tempParam = new ReportParameter(GetParameterName("MinutestoBreakon"), _minuteSelectionValue);
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Locations))
            {
                if (_locations != null && _locations != string.Empty)
                {
                    tempParam = new ReportParameter(GetParameterName("Locations"), Locations);
                    parameters.Add(tempParam);
                }
                else if (_userName != null)
                {
                    tempParam = new ReportParameter(GetParameterName("Locations"));
                    //pull the locations based on the users security
                    DataSet ds = UserLocations.GetLocationsForUserAndCompany(UserName, Company.GetCompanyFromCompanyIdentifier(CompanyIdentifier));
                    StringBuilder sb = new StringBuilder();
                    XmlWriterSettings settings = new XmlWriterSettings();
                    settings.OmitXmlDeclaration = true;
                    XmlWriter writer = XmlTextWriter.Create(sb, settings);
                    writer.WriteStartElement("locations");
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        writer.WriteStartElement("location");
                        writer.WriteAttributeString("locationIdentifier", dr["LocationIdentifier"].ToString());
                        writer.WriteAttributeString("locationName", dr["Name"].ToString());
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                    writer.Close();

                    tempParam.Values.Add(sb.ToString());
                    parameters.Add(tempParam);
                }
            }

            if (Report.HasSetting(ReportSettingType.SortBy) && !string.IsNullOrEmpty(SortByField))
            {
                tempParam = new ReportParameter(GetParameterName("SortByField"), SortByField);
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Category))
            {
                if (_categories != null && _categories != string.Empty)
                {
                    tempParam = new ReportParameter(GetParameterName("Categories"), Categories);
                    parameters.Add(tempParam);
                }
                else if (_userName != null)
                {
                    tempParam = new ReportParameter(GetParameterName("Categories"));
                    System.Data.DataTable cDt = ItemClass.GetAllItemClasses(CompanyIdentifier, Location, null, null);
                    StringBuilder sb = new StringBuilder();
                    XmlWriterSettings settings = new XmlWriterSettings();
                    settings.OmitXmlDeclaration = true;
                    XmlWriter writer = XmlTextWriter.Create(sb, settings);
                    writer.WriteStartElement("categories");
                    foreach (DataRow dr in cDt.Rows)
                    {
                        writer.WriteStartElement("category");
                        writer.WriteAttributeString("itemclassid", dr["ItemClassId"].ToString());
                        writer.WriteAttributeString("Name", dr["Name"].ToString());
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                    writer.Close();

                    tempParam.Values.Add(sb.ToString());
                    parameters.Add(tempParam);
                }
            }

            if (Report.HasSetting(ReportSettingType.EmployeeId) && _employeeId != null && _employeeId.ToString() != string.Empty)
            {
                tempParam = new ReportParameter(GetParameterName("EmployeeId"), EmployeeId.ToString());
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Details) && _details != null && _details != string.Empty)
            {
                tempParam = new ReportParameter(GetParameterName("ShowDetails"), Details);
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.IncludeCancelledOrders))
            {
                tempParam = new ReportParameter(GetParameterName("IncludeCancelledOrders"), IncludeCancelledOrders.HasValue ? IncludeCancelledOrders.Value.ToString() : "False");
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.OrderAmount) && _orderAmount != null && _orderAmount != string.Empty)
            {
                tempParam = new ReportParameter(GetParameterName("Amount"), OrderAmount);
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.PLUInfo) && _pluStart != null)
            {
                tempParam = new ReportParameter(GetParameterName("PLUStart"), PLUStart);
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.PLUInfo) && _pluEnd != null)
            {
                tempParam = new ReportParameter(GetParameterName("PLUEnd"), PLUEnd);
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.CompanyIdentifier) && _companyIdentifier != null && _companyIdentifier != string.Empty)
            {
                tempParam = new ReportParameter(GetParameterName("CompanyIdentifier"), CompanyIdentifier);
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.ItemClass))
            {
                tempParam = new ReportParameter(GetParameterName("ItemClassId"));
                if (ItemClassId != Guid.Empty)
                {
                    tempParam.Values.Add(ItemClassId.ToString());
                }
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.InventoryClass))
            {
                tempParam = new ReportParameter(GetParameterName("InventoryClassId"));
                if (InventoryClassId != Guid.Empty)
                {
                    tempParam.Values.Add(InventoryClassId.ToString());
                }
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.PastPeroid) && _cmpStartDate != null && _cmpStartDate != string.Empty)
            {
                tempParam = new ReportParameter(GetParameterName("PastFromDateTime"), CmpStartDate + " " + StartTime);
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.PastPeroid) && CmpEndDate != null && CmpEndDate != string.Empty)
            {
                tempParam = new ReportParameter(GetParameterName("PastToDateTime"), CmpEndDate + " " + EndTime);
                parameters.Add(tempParam);
            }

            if (int.Parse(Report.SettingValue(ReportSettingType.AccountType, "0")) > 0)
            {
                tempParam = new ReportParameter(GetParameterName("GuestAccountLocalTypeId"));
                if (GuestAccountLocalTypeId != null)
                {
                    tempParam.Values.Add(GuestAccountLocalTypeId.ToString());
                }
                else
                {
                    tempParam.Values.Add(null);
                }
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.ReasonCode))
            {
                tempParam = new ReportParameter(GetParameterName("ReasonCodeId"));
                if (ReasonCodeId != null)
                {
                    tempParam.Values.Add(ReasonCodeId.ToString());
                }
                else
                {
                    tempParam.Values.Add(null);
                }
                parameters.Add(tempParam);
            }

            if(Report.HasSetting(ReportSettingType.MultiChargeableAccountTypes))
			{
                tempParam = new ReportParameter(GetParameterName("GuestAccountLocalTypeIds"));
                if(ChargeableAccountTypeIds != null && ChargeableAccountTypeIds.Count > 0)
				{
                    string list = string.Empty;
                    foreach (string id in ChargeableAccountTypeIds)
                    {
                        list += $"{id},";
                    }
                    tempParam.Values.Add(list);
				}
                else
				{
                    tempParam.Values.Add(null);
				}

                parameters.Add(tempParam);
			}

            if (Report.HasSetting(ReportSettingType.UserId))
            {
                tempParam = new ReportParameter(GetParameterName("UserId"));
                if (UserId != null)
                {
                    tempParam.Values.Add(UserId.Value.ToString());

                }
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Population))
            {
                tempParam = new ReportParameter(GetParameterName("Population"));
                if (Population != null)
                {
                    tempParam.Values.Add(Population.ToString());

                }
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Origin))
            {
                tempParam = new ReportParameter(GetParameterName("Origin"));
                if (Origin != null)
                    tempParam.Values.Add(Origin.ToString());
                parameters.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Company))
            {
                tempParam = new ReportParameter(GetParameterName("Company"));
                if (this.SelectedCompanyIdentifier != null)
                {
                    Company company = new Company(this.SelectedCompanyIdentifier, true);
                    tempParam.Values.Add(company.Name);
                }
                parameters.Add(tempParam);
            }


            if (_report.HasSetting(ReportSettingType.Details3))
            {
                string details3Value = Details3 == null ? "false" : Details3.Value.ToString().ToLower();
                ReportParameter showDetails3 = new ReportParameter(GetParameterName("ShowDetails3"), details3Value); //will be true or false
                parameters.Add(showDetails3);
            }

            //Add Any Missing Parameters as Nulls. Should avoid cases where the parameter is nullable but not added. 
            AddNullParameters(parameters);

            RemoveParameters(parameters);

            Tuple<List<ReportParameter>, string, string> returnData = new Tuple<List<ReportParameter>, string, string>(parameters, userName, passWord);

            return returnData;
        }

        public string CmpStartDate
        {
            get { return _cmpStartDate; }
            set
            {
                _cmpStartDate = value;
                _reportParamDateRange = null;
            }
        }

        /// <summary>
        /// Gets or sets the end date as {mm/dd/yyyy} formatted string.
        /// </summary>
        public string CmpEndDate
        {
            get
            {
                if (_cmpStartDate != null && _cmpStartDate.Length > 0 && Report.DaysAfterStart != null && Report.DaysAfterStart > 0)
                {
                    DateTime start = DateTime.Parse(_cmpStartDate);

                    string timeSetting = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyIdentifier(CompanyIdentifier, "ReportTime");
                    if (timeSetting == "true")
                    {
                        return start.AddDays(Report.DaysAfterStart.Value).ToString("MM/dd/yyyy");
                    }
                    else
                    {
                        return start.AddDays(Report.DaysAfterStart.Value - 1).ToString("MM/dd/yyyy");
                    }
                }
                return _cmpEndDate;
            }
            set
            {
                _cmpEndDate = value;
                _reportParamDateRange = null;
            }
        }

		public string ReconcileFromDate
		{
            get
			{
                return _reconcileFromDate;
			}
            set
			{
                _reconcileFromDate = value;
			}
		}
		public string ReconcileToDate 
        { 
            get
			{
                if(_reconcileToDate != null && _reconcileToDate.ToLower() == "today")
				{
                    return DateTime.Now.ToShortDateString();
				}
                return _reconcileToDate;
			}
            set
			{
                _reconcileToDate = value;
			}
        }

		public bool IsServerReport { get; set; }


        /// <summary>
        /// Gets or sets the starting time as {hh:mm:ss} (24 hours) formatted string.
        /// </summary>
        public string StartTime
        {
            get { return _startTime; }
            set
            {
                _startTime = value;
                _reportParamDateRange = null;
            }
        }

        /// <summary>
        /// Gets or sets the ending time as {hh:mm:ss} (24 hours) formatted string.
        /// </summary>
        public string EndTime
        {
            get
            {
                return _endTime;
            }
            set
            {
                _endTime = value;
                _reportParamDateRange = null;
            }
        }

        /// <summary>
        /// Gets or sets the selected company identifier (not the ID!)
        /// </summary>
        public string SelectedCompanyIdentifier
        {
            get { return _selectedCompanyIdentifier; }
            set { _selectedCompanyIdentifier = value; }
        }

        /// <summary>
        /// Gets or sets the location identifier (not the ID!)
        /// </summary>
        public string Location
        {
            get { return _location; }
            set { _location = value; }
        }

        /// <summary>
        /// Gets or sets the Xml formatted string with the locations [locationId, locationName] pairs.
        /// </summary>
        public string Locations
        {
            get { return _locations; }
            set { _locations = value; }
        }

        /// <summary>
        /// Gets or sets the Xml formatted string with the items [itemId, ItemName] pairs.
        /// </summary>
        public string Items { get; set; }

        /// <summary>
        /// Gets or sets the Xml formatted string with the Categories [ItemClassId, CategoryName] pairs.
        /// </summary>
        public string Categories
        {
            get { return _categories; }
            set { _categories = value; }
        }


        /// <summary>
        /// Gets or sets the format of the report for display purpose.
        /// </summary>
        public string Format
        {
            get { return _format; }
            set { _format = value; }
        }

        /// <summary>
        /// Gets or sets whether to use units. Accepted values are "true" or "false".
        /// </summary>
        public string Units
        {
            get { return _units; }
            set { _units = value; }
        }

        /// <summary>
        /// Gets or sets whether to use the details. Accepted values are "true" or "false".
        /// </summary>
        public string Details
        {
            get { return _details; }
            set { _details = value; }
        }

        public string OrderAmount
        {
            get { return _orderAmount; }
            set { _orderAmount = value; }
        }


        /// <summary>
        /// Gets or sets the item number lower bound for searching on Deli items.
        /// </summary>
        public string PLUStart
        {
            get { return _pluStart; }
            set { _pluStart = value; }
        }

        /// <summary>
        /// Gets or sets the item number upper bound for searching on Deli items.
        /// </summary>
        public string PLUEnd
        {
            get { return _pluEnd; }
            set { _pluEnd = value; }
        }

        public string CompanyIdentifier
        {
            get { return _companyIdentifier; }
            set { _companyIdentifier = value; }
        }

        /// <summary>
        ///
        /// </summary>
        public string ReportParamLocation
        {
            get { return _reportParamLocation; }
            set { _reportParamLocation = value; }
        }

        /// <summary>
        /// Gets or sets the list of fields selected to display for the item export report
        /// passed as report parameters
        /// </summary>
        public string ReportParamItem { get; set; }


        /// <summary>
        ///
        /// </summary>
        public string ReportParamDateRange
        {
            get { return _reportParamDateRange; }
        }

        /// <summary>
        ///
        /// </summary>
        public string ReportParamDataLabels
        {
            get { return _reportParamDataLabels; }
            set { _reportParamDataLabels = value; }
        }

        /// <summary>
        /// Gets or sets the Report instance associated with this setting.
        /// </summary>
        public API.Reports Report
        {
            get
            {
                if (_report == null)
                {
                    _report = new Reports(Company.GetCompanyFromCompanyIdentifier(_companyIdentifier).CompanyId, _reportName);
                }
                return _report;
            }
            set { _report = value; }
        }

        /// <summary>
        /// Gets or sets the file name used by exports to store the export file as it is being constructed.
        /// </summary>
        public string TempFileName
        {
            get { return _tempFileName; }
            set { _tempFileName = value; }
        }

        /// <summary>
        /// Gets or sets the folder used to store info that will be retrieved by exports.
        /// </summary>
        public string ExportFolderPath
        {
            get { return _exportFolderPath; }
            set { _exportFolderPath = value; }
        }

        public Guid ItemClassId
        {
            get { return _itemClassId; }
            set { _itemClassId = value; }
        }

        public Guid InventoryClassId
        {
            get { return _inventoryClassId; }
            set { _inventoryClassId = value; }
        }
        public bool EmailInline
        {
            get { return _emailInline; }
            set { _emailInline = value; }
        }

        public bool AllowUnsubscribe
        {
            get { return _allowUnsubcribe; }
            set { _allowUnsubcribe = value; }
        }

        public bool ForScheduler
        {
            get { return _forScheduler; }
            set { _forScheduler = value; }
        }

        public Guid EmployeeId
        {
            get { return _employeeId; }
            set { _employeeId = value; }
        }

        public string RegisterNumber
        {
            get { return _registerNumber; }
            set { _registerNumber = value; }
        }
        public string TransactionRangeBegin
        {
            get { return _transactionRangeBegin; }
            set { _transactionRangeBegin = value; }
        }
        public string TransactionRangeEnd
        {
            get { return _transactionRangeEnd; }
            set { _transactionRangeEnd = value; }
        }

        public string Population
        {
            get { return _population; }
            set { _population = value; }
        }

        public string Origin
        {
            get { return _origin; }
            set { _origin = value; }
        }

        #endregion

        public string GetStartTimeDefault()
        {
            return "00:00:00";
        }

        public string GetEndTimeDefault()
        {
            return "23:59:59.997";//.997 is the max fractional seconds you can have in SQL.
        }

        public string SortByField
        {
            get { return _sortByField; }
            set { _sortByField = value; }
        }
        /// <summary>
        /// A flag, taht if true, forces the report
        /// schedule to use the specified date instead of adjusting it.
        /// </summary>
        public bool ForceDateTime
        {
            get { return _forceDateTime; }
            set { _forceDateTime = value; }
        }

        /// <summary>
        /// Returns the report parameters as they will be shown in the UI forms.
        /// </summary>
        /// <returns></returns>
        public ReportParameter[] GetReportParams()
        {
            ReportParameter[] prm;


            int count = 4;
            if (_report.HasSetting(ReportSettingType.Units))
            {
                count++;
            }
            if (_report.HasSetting(ReportSettingType.Details))
            {
                count++;
            }
            if (_report.HasSetting(ReportSettingType.Details2))
            {
                count++;
            }
            if (_report.HasSetting(ReportSettingType.Details3))
            {
                count++;
            }

            if (_report.HasSetting(ReportSettingType.Details) && _details != null && _details != string.Empty && _report.HasSetting(ReportSettingType.OrderAmount) && !String.IsNullOrEmpty(_orderAmount))
            {
                count++;
            }

            if (_report.HasSetting(ReportSettingType.ChooseField) && !string.IsNullOrEmpty(ReportParamItem))
            {
                count++;
            }

            if (int.Parse(_report.SettingValue(ReportSettingType.AccountType, "0")) > 0)
            {
                count++;
            }

            if (_report.HasSetting(ReportSettingType.IncludeCancelledOrders))
            {
                count++;
            }

            if (_appendReportParams != null)
            {
                count = count + _appendReportParams.Count;
            }

            prm = new ReportParameter[count];

            prm[0] = new ReportParameter("Location", _reportParamLocation);
            if (_reportParamDateRange == null || _reportParamDateRange == string.Empty)
            {
                string timeSetting = NEXTEP.Gateway.Common.API.Modules.GetSettingByCompanyIdentifier(_companyIdentifier, "ReportTime");
                if (timeSetting == "true" && !string.IsNullOrEmpty(_startTime) && !string.IsNullOrEmpty(_endTime))
                {
                    string startTimeUI = _startTime.Substring(0, 2);
                    int theHour = int.Parse(startTimeUI);
                    if (theHour == 0)
                        startTimeUI = "12:";
                    else if (13 <= theHour && theHour <= 23)
                        startTimeUI = (theHour - 12).ToString() + ":";
                    else
                        startTimeUI += ":";
                    startTimeUI += _startTime.Substring(3, 2);
                    startTimeUI += theHour < 12 ? " AM" : " PM";
                    string endTimeUI = _endTime.Substring(0, 2);
                    theHour = int.Parse(endTimeUI);
                    if (theHour == 0)
                        endTimeUI = "12:";
                    else if (13 <= theHour && theHour <= 23)
                        endTimeUI = (theHour - 12).ToString() + ":";
                    else
                        endTimeUI += ":";
                    endTimeUI += _endTime.Substring(3, 2);
                    endTimeUI += theHour < 12 ? " AM" : " PM";
                    if (!_report.HasSetting(ReportSettingType.BreakDatesIntoTables))
                    {
                    _reportParamDateRange = _startDate + " " + startTimeUI + " - " + EndDate + " " + endTimeUI;
                }
                else
                {
                        _reportParamDateRange = startTimeUI + " - " + endTimeUI;
                    }
                }
                else
                {
                    _reportParamDateRange = _startDate + " - " + EndDate;
                }

                // set report parameter date range if parts are hidden
                bool hideFromDate = _report.HasSetting(ReportSettingType.HideFromDate) && int.Parse(_report.Settings[(int)ReportSettingType.HideFromDate]) > 0;
                bool hideToDate = _report.HasSetting(ReportSettingType.HideToDate) && int.Parse(_report.Settings[(int)ReportSettingType.HideToDate]) > 0;
                // handle hidden date parms
                int dashPosition = _reportParamDateRange.IndexOf("-");
                if (hideFromDate && hideToDate)
                {
                    _reportParamDateRange = "";
                }
                else
                {
                    if (hideFromDate)
                    {
                        _reportParamDateRange = _reportParamDateRange.Substring(dashPosition + 1);
                    }
                    if (hideToDate)
                    {
                        _reportParamDateRange = _reportParamDateRange.Substring(0, dashPosition);
                    }
                }

            }
            if (_report.HasSetting(ReportSettingType.BreakDatesIntoTables))
            {
                string titletoGenerate = _reportParamDateRange + " ";

                DateTime? lastDate = null;
                List<DateTime> consecutiveDates = new List<DateTime>();
                //user has no dates selected, use the start and end dates from settings.
                if (Report.DatesForTable == null || Report.DatesForTable.Count == 0)
                {
                    AdvancedDate adtoAdd = new AdvancedDate
                    {
                        StartDate = Convert.ToDateTime(_startDate + " " + _startTime),
                        EndDate = Convert.ToDateTime(EndDate + " " + _endTime)
                    };
                    Report.DatesForTable.Add(adtoAdd);
                }
                foreach (AdvancedDate datetoadd in Report.DatesForTable)
                {
                    if (lastDate != null)
                    {
                        TimeSpan ts = datetoadd.StartDate - (DateTime)lastDate;
                        if (Math.Abs(ts.TotalDays) > 1)
                        {
                            if (consecutiveDates.Count > 1)
                            {
                                titletoGenerate += $"{consecutiveDates.Min().ToShortDateString()}-{consecutiveDates.Max().ToShortDateString()} ,";
                            }
                            else
                            {
                                titletoGenerate += $"{consecutiveDates.Min().ToShortDateString()} ,";
                            }
                            consecutiveDates = new List<DateTime>();
                        }
                        consecutiveDates.Add(datetoadd.StartDate);
            }
                    else
                    {
                        consecutiveDates.Add(datetoadd.StartDate);
            }

                    lastDate = datetoadd.StartDate;
                }
                if (consecutiveDates.Count > 1)
                {
                    titletoGenerate += $"{consecutiveDates.Min().ToShortDateString()}-{consecutiveDates.Max().ToShortDateString()} ,";
                }
                else if (consecutiveDates.Count == 1)
                {
                    titletoGenerate += $"{consecutiveDates.Min().ToShortDateString()} ,";
                }
                else
                {
                    titletoGenerate += $"{StartDate} ,";
                }
                if (titletoGenerate.EndsWith(",")) titletoGenerate = titletoGenerate.Substring(0, titletoGenerate.Length - 1);
                _reportParamDateRange = titletoGenerate;
            }

            prm[1] = new ReportParameter("DateRange", _reportParamDateRange);
            prm[2] = new ReportParameter("DataLabels", _reportParamDataLabels ?? string.Empty);



            if (RemoteFileExists(NEXTEP.Gateway.Common.Properties.Settings.Default.ApplicationURL + "App_Themes/" + Company.GetCompanyFromCompanyIdentifier(_companyIdentifier).WebsiteTheme + "/Images/reportlogo.jpg"))
            {
                prm[3] = new ReportParameter("ReportLogo", NEXTEP.Gateway.Common.Properties.Settings.Default.ApplicationURL + "App_Themes/" + Company.GetCompanyFromCompanyIdentifier(_companyIdentifier).WebsiteTheme + "/Images/reportlogo.jpg");
            }
            else
            {
                prm[3] = new ReportParameter("ReportLogo", NEXTEP.Gateway.Common.Properties.Settings.Default.ApplicationURL + "App_Themes/" + "NEXTEP" + "/Images/reportlogo.jpg");
            }
            count = 3;
            if (_report.HasSetting(ReportSettingType.Units))
            {
                count++;
                prm[count] = new ReportParameter("Units", _units); //same units as last time. 0 or 1
            }
            if (_report.HasSetting(ReportSettingType.Details))
            {
                count++;
                prm[count] = new ReportParameter("ShowDetails", _details); //will be true or false
            }

            if (_report.HasSetting(ReportSettingType.Details) && _details != null && _details != string.Empty && _report.HasSetting(ReportSettingType.OrderAmount) && !String.IsNullOrEmpty(_orderAmount))
            {
                count++;
                prm[count] = new ReportParameter("Amount", _orderAmount);
            }

            if (_report.HasSetting(ReportSettingType.ChooseField) && !string.IsNullOrEmpty(ReportParamItem))
            {
                count++;
                prm[count] = new ReportParameter("Items", ReportParamItem);
            }

            if (int.Parse(_report.SettingValue(ReportSettingType.AccountType, "0")) > 0)
            {
                count++;
                prm[count] = new ReportParameter("AccountTypeName", (GuestAccountLocalTypeName ?? string.Empty));
            }

            if (_report.HasSetting(ReportSettingType.IncludeCancelledOrders))
            {
                count++;
                prm[count] = new ReportParameter("IncludeCancelledOrders", IncludeCancelledOrders.HasValue ? IncludeCancelledOrders.Value.ToString() : null);
            }

            if (_appendReportParams != null)
            {
                foreach (ReportParameter param in _appendReportParams)
                {
                    count++;
                    prm[count] = param;
                }
            }

            return prm;
        }

        public string GetReportFileName()
        {
            string reportName;
            if (String.IsNullOrEmpty(ReportFileName))
            {
                reportName = ReportName.Replace(" ", string.Empty) + "_" + Format + ".rdlc"; // old method based on report display name
            }
            else
            {
                reportName = ReportFileName; // new specifically named file method                                                    
            }

            if (this.IsServerReport)
            {
                int index = reportName.IndexOf(".");
                if (index > 0)
                {
                    reportName = reportName.Substring(0, index);
                }
                reportName = "/" + reportName;
            }

            return reportName;

        }

        public string GetReportXslFileName()
        {
            return
                String.IsNullOrEmpty(ReportFileName) ?
                ReportName.Replace(" ", string.Empty) + ".xslt" :
                ReportFileName;

        }

        /// <summary>
        /// Returns the report parameters as they will be used when running the stored procedures.
        /// </summary>
        /// <returns></returns>
        public string[] GetDBParams()
        {


            string[] prms = new string[15];
            int i = 0;

            if (Report.HasSetting(ReportSettingType.Date) && StartDate != null && StartDate != string.Empty)
            {
                if (StartDate.Length <= 10)
                {
                    prms[i++] = StartDate + " " + StartTime;
                }
                else
                {
                    prms[i++] = StartDate;
                }
            }
            if (Report.HasSetting(ReportSettingType.Date) && EndDate != null && EndDate != string.Empty)
            {
                if (EndDate.Length <= 10)
                {
                    prms[i++] = EndDate + " " + EndTime;
                }
                else
                {
                    prms[i++] = EndDate;
                }
            }
            if (Report.HasSetting(ReportSettingType.Location) && _location != null && _location != string.Empty) prms[i++] = _location;
            if (Report.HasSetting(ReportSettingType.Locations) && _locations != null && _locations != string.Empty) prms[i++] = _locations;
            if (Report.HasSetting(ReportSettingType.Category) && _categories != null && _categories != string.Empty) prms[i++] = _categories;
            if (Report.HasSetting(ReportSettingType.Details) && _details != null && _details != string.Empty) prms[i++] = _details;

            if (Report.HasSetting(ReportSettingType.PLUInfo) && _pluStart != null) prms[i++] = _pluStart;
            if (Report.HasSetting(ReportSettingType.PLUInfo) && _pluEnd != null) prms[i++] = _pluEnd;
            if (Report.HasSetting(ReportSettingType.CompanyIdentifier) && _companyIdentifier != null && _companyIdentifier != string.Empty) prms[i++] = _companyIdentifier;
            if (Report.HasSetting(ReportSettingType.ItemClass) && ItemClassId != Guid.Empty)
            {
                prms[i++] = ItemClassId.ToString();
            }
            if (Report.HasSetting(ReportSettingType.EmployeeId) && (EmployeeId != null))
            {
                prms[i++] = EmployeeId.ToString();
            }
            if (Report.HasSetting(ReportSettingType.InventoryClass) && InventoryClassId != Guid.Empty)
            {
                prms[i++] = InventoryClassId.ToString();
            }



            //  Adds new parameters to the stored procedure

            if (Report.HasSetting(ReportSettingType.OrderAmount) && _orderAmount != null && _orderAmount != string.Empty)
            {
                prms[i++] = _orderAmount;
            }

            if (Report.HasSetting(ReportSettingType.PastPeroid) && _cmpStartDate != null && _cmpStartDate != string.Empty)
            {
                if (CmpStartDate.Length <= 10)
                {
                    prms[i++] = CmpStartDate + " " + StartTime;
                }
                else
                {
                    prms[i++] = CmpStartDate;
                }
            }
            if (Report.HasSetting(ReportSettingType.PastPeroid) && CmpEndDate != null && CmpEndDate != string.Empty)
            {
                if (CmpEndDate.Length <= 10)
                {
                    prms[i++] = CmpEndDate + " " + EndTime;
                }
                else
                {
                    prms[i++] = CmpEndDate;
                }
            }

            if (Report.HasSetting(ReportSettingType.Details2) && Details2 != null) { prms[i++] = Details2.Value.ToString().ToLower(); }
            if (int.Parse(Report.SettingValue(ReportSettingType.AccountType, "0")) > 0 && GuestAccountLocalTypeId != null) { prms[i++] = GuestAccountLocalTypeId.Value.ToString(); }
            
            if (int.Parse(Report.SettingValue(ReportSettingType.ReasonCode, "0")) > 0 && ReasonCodeId != null) { prms[i++] = ReasonCodeId.Value.ToString(); }
            
            if (Report.HasSetting(ReportSettingType.ChooseField) && !string.IsNullOrEmpty(Items)) { prms[i++] = Items; }

            if(Report.HasSetting(ReportSettingType.MultiChargeableAccountTypes))
			{
                if(ChargeableAccountTypeIds != null && ChargeableAccountTypeIds.Count > 0)
				{
                    string list = string.Empty;
                    foreach (string id in ChargeableAccountTypeIds)
                    {
                        list += $"{id},";
                    }
                    prms[i++] = list;
                }
			}

            if (Report.HasSetting(ReportSettingType.SAControls))
            {
                if (!String.IsNullOrEmpty(_registerNumber))
                {
                    prms[i++] = _registerNumber;
                }

                if (!String.IsNullOrEmpty(_transactionRangeBegin) && !String.IsNullOrEmpty(_transactionRangeEnd))
                {
                    prms[i++] = _transactionRangeBegin;
                    prms[i++] = _transactionRangeEnd;
                }
            }

            if (Report.HasSetting(ReportSettingType.UserId))
            {                
                if (UserId != null)
                {
                    prms[i++] = UserId.Value.ToString();
                }                
            }

            if (Report.HasSetting(ReportSettingType.Details3) && Details3 != null)
            {
                prms[i++] = Details3.Value.ToString().ToLower(); 
            }

            return prms;
        }

        public List<SqlParameter> GetDBSQLParams()
        {
            List<SqlParameter> sqlParams = new List<SqlParameter>();
            SqlParameter tempParam;
            if (!Report.HasSetting(ReportSettingType.BreakDatesIntoTables))
            {
                if (Report.HasSetting(ReportSettingType.Date) && _startDate != null && _startDate != string.Empty)
                {
                    tempParam = new SqlParameter("@FromDateTime", SqlDbType.VarChar, 256);
                    tempParam.Value = StartDate + " " + StartTime;
                    sqlParams.Add(tempParam);
                }

                if (Report.HasSetting(ReportSettingType.Date) && EndDate != null && EndDate != string.Empty)
                {
                    tempParam = new SqlParameter("@ToDateTime", SqlDbType.VarChar, 256);
                    tempParam.Value = EndDate + " " + EndTime;
                    sqlParams.Add(tempParam);
                }
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlTextWriter.Create(sb, settings);
                writer.WriteStartElement("advanceddate");
                foreach (AdvancedDate datetoadd in Report.DatesForTable)
                {
                    writer.WriteStartElement("date");
                    writer.WriteElementString("starttime", datetoadd.StartDate.ToString());
                    writer.WriteElementString("endtime", datetoadd.EndDate.ToString());
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
                writer.Close();

                tempParam = new SqlParameter("@TimeSlotVarChar",SqlDbType.VarChar, -1); //Create and Pass in XML to be interpreted by the stored proc. 
                tempParam.Value = sb.ToString();
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Location) && _location != null && _location != string.Empty)
            {
                tempParam = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                tempParam.Value = Location;
                sqlParams.Add(tempParam);
            }
            if (Report.HasSetting(ReportSettingType.MinutesSelections) && !string.IsNullOrEmpty(_minuteSelectionValue))
            {
                tempParam = new SqlParameter("@MinutestoBreakon", SqlDbType.VarChar, 8);
                tempParam.Value = _minuteSelectionValue;
                sqlParams.Add(tempParam);
            }
            if (Report.HasSetting(ReportSettingType.Locations))
            {
                if (_locations != null && _locations != string.Empty)
                {
                    tempParam = new SqlParameter("@Locations", SqlDbType.Xml);
                    tempParam.Value = Locations;
                    sqlParams.Add(tempParam);
                }
                else if (_userName != null)
                {
                    tempParam = new SqlParameter("@Locations", SqlDbType.Xml);
                    //pull the locations based on the users security
                    DataSet ds = UserLocations.GetLocationsForUserAndCompany(UserName, Company.GetCompanyFromCompanyIdentifier(CompanyIdentifier));
                    StringBuilder sb = new StringBuilder();
                    XmlWriterSettings settings = new XmlWriterSettings();
                    settings.OmitXmlDeclaration = true;
                    XmlWriter writer = XmlTextWriter.Create(sb, settings);
                    writer.WriteStartElement("locations");
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        writer.WriteStartElement("location");
                        writer.WriteAttributeString("locationIdentifier", dr["LocationIdentifier"].ToString());
                        writer.WriteAttributeString("locationName", dr["Name"].ToString());
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                    writer.Close();

                    tempParam.Value = sb.ToString();
                    sqlParams.Add(tempParam);
                }
            }


            if (Report.HasSetting(ReportSettingType.SortBy) && !string.IsNullOrEmpty(SortByField))
            {
                tempParam = new SqlParameter("@SortByField", SqlDbType.VarChar, 50);
                tempParam.Value = SortByField;
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Category))
            {
                if (_categories != null && _categories != string.Empty)
                {
                    tempParam = new SqlParameter("@Categories", SqlDbType.Xml);
                    tempParam.Value = Categories;
                    sqlParams.Add(tempParam);
                }
                else if (_userName != null)
                {
                    tempParam = new SqlParameter("@Categories", SqlDbType.Xml);
                    System.Data.DataTable cDt = ItemClass.GetAllItemClasses(CompanyIdentifier, Location, null, null);
                    StringBuilder sb = new StringBuilder();
                    XmlWriterSettings settings = new XmlWriterSettings();
                    settings.OmitXmlDeclaration = true;
                    XmlWriter writer = XmlTextWriter.Create(sb, settings);
                    writer.WriteStartElement("categories");
                    foreach (DataRow dr in cDt.Rows)
                    {
                        writer.WriteStartElement("category");
                        writer.WriteAttributeString("itemclassid", dr["ItemClassId"].ToString());
                        writer.WriteAttributeString("Name", dr["Name"].ToString());
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                    writer.Close();

                    tempParam.Value = sb.ToString();
                    sqlParams.Add(tempParam);
                }
            }

            if (Report.HasSetting(ReportSettingType.EmployeeId) && _employeeId != null && _employeeId.ToString() != string.Empty)
            {
                tempParam = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
                tempParam.Value = EmployeeId;
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Details) && _details != null && _details != string.Empty)
            {
                tempParam = new SqlParameter("@ShowDetails", SqlDbType.Bit);
                tempParam.Value = Details;
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.IncludeCancelledOrders))
            {
                tempParam = new SqlParameter("@IncludeCancelledOrders", SqlDbType.Bit);
                tempParam.Value = (Convert.ToBoolean(IncludeCancelledOrders) == true) ? 1 : 0;
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.OrderAmount) && _orderAmount != null && _orderAmount != string.Empty)
            {
                tempParam = new SqlParameter("@Amount", SqlDbType.Decimal);
                tempParam.Value = Decimal.Parse(OrderAmount);
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.PLUInfo) && _pluStart != null)
            {
                tempParam = new SqlParameter("@PLUStart", SqlDbType.VarChar, 256);
                tempParam.Value = PLUStart;
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.PLUInfo) && _pluEnd != null)
            {
                tempParam = new SqlParameter("@PLUEnd", SqlDbType.VarChar, 256);
                tempParam.Value = PLUEnd;
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Units) && _units != null)
            {
                tempParam = new SqlParameter("@Units", SqlDbType.VarChar, 256);
                tempParam.Value = Units;
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.CompanyIdentifier) && _companyIdentifier != null && _companyIdentifier != string.Empty)
            {
                tempParam = new SqlParameter("@CompanyIdentifier", SqlDbType.VarChar, 3);
                tempParam.Value = CompanyIdentifier;
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.ItemClass))
            {
                tempParam = new SqlParameter("@ItemClassId", SqlDbType.UniqueIdentifier);
                if (ItemClassId != Guid.Empty)
                {
                    tempParam.Value = ItemClassId;
                }
                sqlParams.Add(tempParam);
            }


            if (Report.HasSetting(ReportSettingType.InventoryClass))
            {
                tempParam = new SqlParameter("@InventoryClassId", SqlDbType.UniqueIdentifier);
                if (InventoryClassId != Guid.Empty)
                {
                    tempParam.Value = InventoryClassId;

                }
                sqlParams.Add(tempParam);
            }

            if (_appendParams != null)
            {
                foreach (SqlParameter param in _appendParams)
                {
                    sqlParams.Add(param);
                }

            }


            if (Report.HasSetting(ReportSettingType.PastPeroid) && _cmpStartDate != null && _cmpStartDate != string.Empty)
            {
                tempParam = new SqlParameter("@PastFromDateTime", SqlDbType.VarChar, 256);
                tempParam.Value = CmpStartDate + " " + StartTime;
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.PastPeroid) && CmpEndDate != null && CmpEndDate != string.Empty)
            {
                tempParam = new SqlParameter("@PastToDateTime", SqlDbType.VarChar, 256);
                tempParam.Value = CmpEndDate + " " + EndTime;
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Details2))
            {
                tempParam = new SqlParameter("@ShowDetails2", SqlDbType.Bit);
                tempParam.Value = (Details2 == null) ? false : Details2.Value;
                sqlParams.Add(tempParam);
            }

           

            if (int.Parse(Report.SettingValue(ReportSettingType.AccountType, "0")) > 0)
            {
                tempParam = new SqlParameter("@GuestAccountLocalTypeId", SqlDbType.Int);
                if (GuestAccountLocalTypeId != null)
                {
                    tempParam.Value = GuestAccountLocalTypeId;
                }
                sqlParams.Add(tempParam);
            }

            if (int.Parse(Report.SettingValue(ReportSettingType.ReasonCode, "0")) > 0)
            {
                tempParam = new SqlParameter("@ReasonCodeId", SqlDbType.Int);
                if (ReasonCodeId != null)
                {
                    tempParam.Value = ReasonCodeId;
                }
                sqlParams.Add(tempParam);
            }

            if(Report.HasSetting(ReportSettingType.MultiChargeableAccountTypes))
			{
                tempParam = new SqlParameter("@GuestAccountLocalTypeIds", SqlDbType.VarChar);
                if(ChargeableAccountTypeIds != null && ChargeableAccountTypeIds.Count > 0)
				{
                    string list = string.Empty;
                    foreach(string id in ChargeableAccountTypeIds)
					{
                        list += $"{id},";
					}
                    tempParam.Value = list;
                    sqlParams.Add(tempParam);
				}
			}

            if (Report.HasSetting(ReportSettingType.UserId))
            {
                tempParam = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                if (UserId != null)
                {
                    tempParam.Value = UserId.Value;
                }
                sqlParams.Add(tempParam);
            }

            if (Report.HasSetting(ReportSettingType.Details3))
            {
                tempParam = new SqlParameter("@ShowDetails3", SqlDbType.Bit);
                tempParam.Value = (Details3 == null) ? false : Details3.Value;
                sqlParams.Add(tempParam);
            }

            return sqlParams;
        }

        private List<SqlParameter> _appendParams = null;
        private List<ReportParameter> _appendReportParams = null;

        /// <summary>
        /// allows programatic appending of params that will be passed to the report stored procedure
        /// </summary>
        /// <param name="param"></param>
        public void AppendDBParam(SqlParameter param)
        {
            if (_appendParams == null)
            {
                _appendParams = new List<SqlParameter>(1);
            }

            _appendParams.Add(param);
        }

        public void AppendReportParam(ReportParameter param)
        {
            if (_appendReportParams == null)
            {
                _appendReportParams = new List<ReportParameter>(1);
            }

            _appendReportParams.Add(param);
        }

        public string ToXml()
        {
            StringBuilder sb = new StringBuilder();
            XmlWriter writer = XmlTextWriter.Create(sb);
            writer.WriteStartElement("SETTINGS");
            writer.WriteAttributeString("format", _format);
            writer.WriteAttributeString("units", _units);
            writer.WriteAttributeString("reportname", _reportName);
            writer.WriteAttributeString("reportfilename", _reportFileName);
            writer.WriteAttributeString("emailinline", _emailInline.ToString());
            writer.WriteAttributeString("allowunsubcribe", _allowUnsubcribe.ToString());
            writer.WriteAttributeString("daterange", _dateRange);
            writer.WriteAttributeString("forcedatetime", _forceDateTime.ToString().ToLower());
            writer.WriteAttributeString("isservereport", IsServerReport.ToString());
            writer.WriteAttributeString("population", Population?.ToString());
            writer.WriteAttributeString("origin", Origin?.ToString());

            writer.WriteStartElement("DATAPARAMS");
            writer.WriteAttributeString("location", _location);
            writer.WriteAttributeString("details", _details);
            if (Details2 != null)
            {
                writer.WriteAttributeString("details2", Details2.Value.ToString().ToLower());
            }
            if (Details3 != null)
            {
                writer.WriteAttributeString("details3", Details3.Value.ToString().ToLower());
            }

            if (IncludeCancelledOrders != null)
            {
                writer.WriteAttributeString("includecancelledorders", IncludeCancelledOrders.Value.ToString().ToLower());
            }
            if (Report.HasSetting(ReportSettingType.SortBy) && !string.IsNullOrEmpty(SortByField))
            {
                writer.WriteAttributeString("sortbyfield", SortByField);
            }
            if (GuestAccountLocalTypeId != null)
            {
                writer.WriteAttributeString("guestaccountlocaltypeid", GuestAccountLocalTypeId.Value.ToString());
                if (GuestAccountLocalTypeName != null)
                {
                    writer.WriteAttributeString("guestaccountlocaltypename", GuestAccountLocalTypeName);
                }
            }
            if (ReasonCodeId != null)
            {
                writer.WriteAttributeString("reasoncodeid", ReasonCodeId.Value.ToString());
            }

            if(ChargeableAccountTypeIds != null && ChargeableAccountTypeIds.Count > 0)
			{
                string list = string.Empty;
                foreach(string id in ChargeableAccountTypeIds)
				{
                    list += $"{id},";
				}
                writer.WriteAttributeString("chargeableaccountids", list);
			}

            writer.WriteAttributeString("amount", _orderAmount);
            writer.WriteAttributeString("plustart", _pluStart);
            writer.WriteAttributeString("pluend", _pluEnd);
            writer.WriteAttributeString("companyidentifier", _companyIdentifier);

            writer.WriteAttributeString("startdate", StartDate);
            writer.WriteAttributeString("enddate", EndDate);

            writer.WriteAttributeString("starttime", _startTime);
            writer.WriteAttributeString("endtime", _endTime);
            if (Report.HasSetting(ReportSettingType.ItemClass) && _itemClassId != Guid.Empty)
            {
                writer.WriteAttributeString("itemclassid", _itemClassId.ToString());
            }
            if (Report.HasSetting(ReportSettingType.InventoryClass) && _inventoryClassId != Guid.Empty)
            {
                writer.WriteAttributeString("inventoryclassid", _inventoryClassId.ToString());
            }
            if (Report.HasSetting(ReportSettingType.EmployeeId) && _employeeId != Guid.Empty)
            {
                writer.WriteAttributeString("employeeid", _employeeId.ToString());
            }
            if (Report.HasSetting(ReportSettingType.PastPeroid) && CmpStartDate != null && CmpStartDate != string.Empty)
            {
                writer.WriteAttributeString("cmpstartdate", CmpStartDate);
            }

            if (Report.HasSetting(ReportSettingType.PastPeroid) && CmpEndDate != null && CmpEndDate != string.Empty)
            {
                writer.WriteAttributeString("cmpenddate", CmpEndDate);
            }

            if (Report.HasSetting(ReportSettingType.MinutesSelections))
            {
                writer.WriteAttributeString("minutesselectionvalue", _minuteSelectionValue);
            }



            writer.WriteEndElement();

            if (Report.HasSetting(ReportSettingType.Locations))
            {
                if (_locations != null && _locations.Length > 0)
                {
                    writer.WriteRaw(_locations);
                }
            }


            if (Report.HasSetting(ReportSettingType.Category))
            {
                if (_categories != null && _categories.Length > 0)
                {
                    writer.WriteRaw(_categories);
                }
            }

            if (!string.IsNullOrEmpty(Items))
            {
                writer.WriteRaw(Items);
            }

            writer.WriteStartElement("REPORTPARAMS");
            writer.WriteAttributeString("location", _reportParamLocation);
            writer.WriteAttributeString("selectedcompanyidentifier", this.SelectedCompanyIdentifier);
            writer.WriteAttributeString("datalabels", _reportParamDataLabels);
            writer.WriteEndElement();

            writer.WriteEndElement();

            writer.Close();

            return sb.ToString();
        }


        public void FromXml(string xml, string companyId = null)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xml);

            XmlElement settings = xmlDoc.DocumentElement;

            _format = settings.GetAttribute("format");
            string units = settings.GetAttribute("units");
            if (units.Length > 0)
            {
                _units = units;
            }

            _reportName = settings.GetAttribute("reportname");
            _reportFileName = settings.GetAttribute("reportfilename");

            //some option new attributes used with scheduled reports
            bool.TryParse(settings.GetAttribute("emailinline"), out _emailInline);
            bool.TryParse(settings.GetAttribute("allowunsubcribe"), out _allowUnsubcribe);

            bool isServerReport;
            // We need to handle the fact that old scheduled reports don't include the isServerReport setting
            if (!string.IsNullOrWhiteSpace(settings.GetAttribute("isservereport")))
            {
                bool.TryParse(settings.GetAttribute("isservereport"), out isServerReport);
                IsServerReport = isServerReport;
            }

            // Double Check to see if the report is server report and does not have the server report attribute saved
            if (!IsServerReport)
            {
                try
                {
                    Reports rp = new Reports(companyId, _reportName);
                    if (rp.IsServerReport)
                    {
                        IsServerReport = true;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(LogLevel.Informational, string.Format("ReportSettings - Error determining if the report \"{0}\" is a server report.", _reportName));
                    Logger.Publish(ex);
                }

            }

            _dateRange = settings.GetAttribute("daterange");


            XmlElement locations = (XmlElement)settings.SelectSingleNode("locations");
            if (locations != null)
            {
                _locations = locations.OuterXml;
            }
            else
            {
                _locations = string.Empty;
            }

            XmlElement categories = (XmlElement)settings.SelectSingleNode("categories");
            if (categories != null)
            {
                _categories = categories.OuterXml;
            }
            else
            {
                _categories = string.Empty;
            }

            XmlElement dataParams = (XmlElement)settings.SelectSingleNode("DATAPARAMS");

            _location = dataParams.GetAttribute("location");
            _details = dataParams.GetAttribute("details");

            if (!String.IsNullOrEmpty(dataParams.GetAttribute("details2")))
            {
                Details2 = (dataParams.GetAttribute("details2") == "true");
            }

            if (!String.IsNullOrEmpty(dataParams.GetAttribute("details3")))
            {
                Details3 = (dataParams.GetAttribute("details3") == "true");
            }

            if (!String.IsNullOrEmpty(dataParams.GetAttribute("guestaccountlocaltypeid")))
            {
                int id;
                if (int.TryParse(dataParams.GetAttribute("guestaccountlocaltypeid"), out id))
                {
                    GuestAccountLocalTypeId = id;
                    GuestAccountLocalTypeName = dataParams.GetAttribute("guestaccountlocaltypename");
                }
            }

            if (!String.IsNullOrEmpty(dataParams.GetAttribute("reasoncodeid")))
            {
                int id;
                if (int.TryParse(dataParams.GetAttribute("reasoncodeid"), out id))
                {
                    ReasonCodeId = id;
                }
            }

            if(!string.IsNullOrEmpty(dataParams.GetAttribute("chargeableaccountids")))
			{
                string[] list = dataParams.GetAttribute("chargeableaccountids").Split(',');
                ChargeableAccountTypeIds = new List<string>();
                ChargeableAccountTypeIds = list.ToList();
			}

            if (!String.IsNullOrEmpty(dataParams.GetAttribute("includecancelledorders")))
            {
                IncludeCancelledOrders = (settings.GetAttribute("includecancelledorders").ToLower() == "true");
            }

            if (!String.IsNullOrEmpty(_details))
            {
                _orderAmount = (settings.GetAttribute("amount"));
            }
            if (!String.IsNullOrEmpty(dataParams.GetAttribute("startdate")))
            {
                _startDate = (dataParams.GetAttribute("startdate"));
                _reconcileFromDate = _startDate;
            }
            if (!String.IsNullOrEmpty(dataParams.GetAttribute("enddate")))
            {
                _endDate = (dataParams.GetAttribute("enddate"));
                _reconcileToDate = _endDate;
            }
            if (!String.IsNullOrEmpty(dataParams.GetAttribute("starttime")))
            {
                _startTime = (dataParams.GetAttribute("starttime"));
            }
            if (!String.IsNullOrEmpty(dataParams.GetAttribute("endtime")))
            {
                _endTime = (dataParams.GetAttribute("endtime"));
                if (_endTime == "00:00:00")  // Sometimes users enter both a start and end time of 00:00:00...save them
                {
                    _endTime = GetEndTimeDefault();
                }
            }

            if (!string.IsNullOrEmpty(dataParams.GetAttribute("minutesselectionvalue")))
            {
                _minuteSelectionValue = dataParams.GetAttribute("minutesselectionvalue");
            }

            _pluStart = dataParams.GetAttribute("plustart");
            _pluEnd = dataParams.GetAttribute("pluend");
            _companyIdentifier = dataParams.GetAttribute("companyidentifier");
            if (!String.IsNullOrEmpty(settings.GetAttribute("employeeId")))
            {
                _employeeId = new Guid(settings.GetAttribute("employeeid"));
            }

            if (!String.IsNullOrEmpty(settings.GetAttribute("itemclassid")))
            {
                _itemClassId = new Guid(settings.GetAttribute("itemclassid"));
            }

            if (!String.IsNullOrEmpty(settings.GetAttribute("inventoryclassid")))
            {
                _inventoryClassId = new Guid(settings.GetAttribute("inventoryclassid"));
            }

            if (!String.IsNullOrEmpty(settings.GetAttribute("cmpstartdate")))
            {
                _cmpStartDate = (settings.GetAttribute("cmpstartdate"));
            }
            if (!String.IsNullOrEmpty(settings.GetAttribute("cmpenddate")))
            {
                _cmpEndDate = (settings.GetAttribute("cmpenddate"));
            }
            if (!String.IsNullOrEmpty(settings.GetAttribute("sortbyfield")))
            {
                _sortByField = (settings.GetAttribute("sortbyfield"));
            }
            if (!String.IsNullOrEmpty(settings.GetAttribute("forcedatetime")))
            {
                bool.TryParse(settings.GetAttribute("forcedatetime"), out _forceDateTime);
            }
            if(!String.IsNullOrEmpty(settings.GetAttribute("population")))
            {
                _population = settings.GetAttribute("population");
            }
            if (!string.IsNullOrEmpty(settings.GetAttribute("origin")))
            {
                _origin = settings.GetAttribute("origin");
            }
            
            XmlElement reportParams = (XmlElement)settings.SelectSingleNode("REPORTPARAMS");

            _reportParamLocation = reportParams?.GetAttribute("location");
            this.SelectedCompanyIdentifier = reportParams?.GetAttribute("selectedcompanyidentifier");
            _reportParamDataLabels = reportParams?.GetAttribute("datalabels");

            XmlElement itemsXml = (XmlElement)settings.SelectSingleNode("items");

            if (itemsXml != null)
            {
                Items = itemsXml.OuterXml;
            }
        }


        public string GetFullFilePath()
        {
            return GetReportRootFolder() + GetReportFileName();
        }

        public string GetXslFullFilePath()
        {
            return GetReportRootFolder() + GetReportXslFileName();
        }

        public string GetReportRootFolder()
        {
            Common.API.Modules.DataBaseType databaseType = Common.API.Modules.GetDataBaseTypeByCompanyIdentifier(_companyIdentifier);

            string reportRoot = Properties.Settings.Default.Reporting_ReportRepository;
            if (reportRoot == null || reportRoot.Length == 0)
            {
                reportRoot = Utilities.WebFilePathUtility.AppPath + "\\Web\\Reporting\\Reports";
            }

            string reportSubFolder = String.Empty;

            // Make sure the setting is there.  If it is not then
            // it will fall through and be set to use the
            // food subfolder which has all the old/normal reports.
            switch (databaseType)
            {
                case Common.API.Modules.DataBaseType.Kiosk:
                    // Food reports
                    reportSubFolder = @"\Food\";
                    break;
                case Common.API.Modules.DataBaseType.Deli:
                    // Deli reports
                    reportSubFolder = @"\Deli\";
                    break;
            }
            return (reportRoot + reportSubFolder);
        }

        public ReportClass GetReportClass()
        {
            Type type = Type.GetType(this.Report.DataSource);
            ReportClass rc = (ReportClass)Activator.CreateInstance(type);
            return rc;
        }

        public string GetConnectionString()
        {
            string conString;

            if (Report.IsRunOnTransactionDB)
            {
                conString = GetTransactionDatabaseString();
            }
            else
            {
                conString = NEXTEP.Gateway.Common.Utilities.Database.GetMyNextepConnectionSring();
            }

            return conString;
        }

        /// <summary>
        /// If the report database setting has a value and we are able to open a connection, then return the report database string.
        /// Otherwise, return the transaction database string.
        /// </summary>
        /// <returns>
        /// Return the correct connection string to use for the reports being run on the transaction database.
        /// </returns>
        private string GetTransactionDatabaseString()
        {
            string connectionToUse;
            string transactionDatabase = Common.API.Modules.GetSettingByCompanyIdentifier(Report.HasSetting(ReportSettingType.Company) ? this.SelectedCompanyIdentifier : CompanyIdentifier, "TransactionDatabase");
            string reportDatabase = Common.API.Modules.GetSettingByCompanyIdentifier(Report.HasSetting(ReportSettingType.Company) ? this.SelectedCompanyIdentifier : CompanyIdentifier, "ReportDatabase");

            if (reportDatabase == null || reportDatabase == string.Empty)
            {
                return transactionDatabase;
            }
            else
            {
                connectionToUse = reportDatabase;
                //there was a report setting value. Try to open and see if we can.
                SqlConnection conn = new SqlConnection();

                try
                {
                    conn.ConnectionString = reportDatabase;
                    conn.Open();
                }
                catch (Exception ex)
                {
                    Log.Logger.Publish(ex);
                    connectionToUse = transactionDatabase;
                }
                finally
                {
                    if (conn.State == ConnectionState.Open)
                    {
                        conn.Close();
                    }
                }


                return connectionToUse;
            }
        }

        private string GetParameterName(string defaultName)
        {
            string parameterName = _reportParameterNames.Where(w => w.ToLower() == defaultName.ToLower()).FirstOrDefault();
            if (String.IsNullOrWhiteSpace(parameterName))
            {
                parameterName = defaultName;
            }
            return parameterName;
        }

        private void AddNullParameters(List<ReportParameter> parameters)
        {
            string nullStr = null;
            foreach (string name in _reportParameterNames)
            {
                if(!parameters.Select(s => s.Name.ToLower()).Contains(name.ToLower()))
                {                    
                    ReportParameter tempParam = new ReportParameter(name, nullStr);
                    parameters.Add(tempParam);
                }
            }

            foreach (ReportParameter reportParam in parameters)
            {
                if(reportParam.Values.Count == 0)
                {
                    reportParam.Values.Add(nullStr);
                }
            }
        }

        /// <summary>
        /// Removed Parameters That were added incorrectly. 
        /// </summary>
        /// <param name="parameters"></param>
        private void RemoveParameters(List<ReportParameter> parameters)
        {
            List<ReportParameter> ToRemove = new List<ReportParameter>();

            foreach (ReportParameter reportParam in parameters)
            {
                if (!_reportParameterNames.Contains(reportParam.Name))
                {
                    ToRemove.Add(reportParam);
                }
            }

            if (ToRemove.Count > 0)
            {
                foreach (ReportParameter removeParam in ToRemove)
                {
                    parameters.Remove(removeParam);
                }
            }
            
        }
    }
}
