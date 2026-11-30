using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using NEXTEP.Common.Cryptography;
using static NEXTEP.Gateway.Common.API.Modules;
using System.Collections.Generic;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API
{
	public class Reports
	{
		public enum ReportFormats
		{
			Text = 1,
			Graph = 2,
			TextAndGraph = 3,
			/// <summary>
			/// Export reports do not run in the report viewer but instead create a file that is sent back to the client for downloading
			/// </summary>
			Export = 4,
			TransformHtml = 5,
			TransformWPF = 6,
			GenerateZip = 7
		}

		public enum ScheduledReportDeliveryMethod
		{
			None = -1,
			Email = 0,
			Ftp = 1,
			Sftp = 2
		}

		#region vars

		private string _ReportId;
		private string _Name;
		private string _ReportFileName;
		private bool _isMobileAccessible;
		private string _category;
		private string _dataSource;

		private string _dataSetName;
		private string _storedProcedure;
		private ReportFormats _formats;
		private bool _isRunOnTransactionDB;
		private int? _daysAfterStart = null;
		private string _descr = "";
		private string _exportFileName = null;
		private NEXTEP.Common.Enumerations.ReportType? _localReportId = null;

        #endregion

        #region Properties

        public string ReportId
		{
			get { return _ReportId; }
			set { _ReportId = value; }
		}

		public string Name
		{
			get { return _Name; }
			set { _Name = value; }
		}

		public string ReportFileName
		{
			get { return _ReportFileName; }
			set { _ReportFileName = value; }
		}

		public bool IsMobileAccessible
		{
			get { return _isMobileAccessible; }
		}

		public string Category
		{
			get { return _category; }
		}

        public bool IsServerReport { get; set; }

		public string ReportDescription
		{
			get { return _descr; }
			set { _descr = value; }
		}

		/// <summary>
		/// The type name used for reflection if the report uses a report class.
		/// </summary>
		public string DataSource
		{
			get { return _dataSource; }
		}

		public string DataSetName
		{
			get { return _dataSetName; }
		}

		public string StoredProcedure
		{
			get { return _storedProcedure; }
		}

		public int? DaysAfterStart
		{
			get { return _daysAfterStart; }
		}

		public ReportFormats Formats
		{
			get { return _formats; }
			set { _formats = value; }
		}

        public List<AdvancedDate> DatesForTable = new List<AdvancedDate>();

        /// <summary>
        /// Gets whether the query is run against the customer transaction db.
        /// </summary>
        public bool IsRunOnTransactionDB
		{
			get { return _isRunOnTransactionDB; }
		}

		/// <summary>
		/// only used by export reports. the name of the file that is sent to the client
		/// </summary>
		public string ExportFileName
		{
			get { return _exportFileName; }
			set { _exportFileName = value; }
		}


		public NEXTEP.Common.Enumerations.ReportType? LocalReportId
		{
			get
			{
				return _localReportId;
			}
		}

        public Dictionary<int, string> Settings { get; set; }
        #endregion

        public Reports()
		{
		}

		public Reports(DataRow dr)
		{
			PopupateFromRow(dr);
		}

		public Reports(string companyId, string reportName)
		{
			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
			DataSet ds;

			try
			{
				Modules.DataBaseType dbType = Modules.GetDataBaseType(companyId);

				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@DatabaseType", SqlDbType.Int) {Value = (int)dbType};
				prm[1] = new SqlParameter("@ReportName", SqlDbType.VarChar, 128) {Value = reportName};

				ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reports_GetReportByName", prm);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];

                    PopupateFromRow(dr);
                }
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public Reports(string companyId, NEXTEP.Common.Enumerations.ReportType reportType)
		{
			SqlConnection sqlConn = Database.GetMyNextepSqlConnection();

			try
			{
				Modules.DataBaseType dbType = Modules.GetDataBaseType(companyId);

				SqlParameter[] prm = new SqlParameter[2];
				prm[0] = new SqlParameter("@DatabaseType", SqlDbType.Int) {Value = (int)dbType};
				prm[1] = new SqlParameter("@LocalReportId", SqlDbType.Int) {Value = reportType};

				var ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reports_GetReportByLocalId", prm);
				DataRow dr = ds.Tables[0].Rows[0];

				PopupateFromRow(dr);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		private void PopupateFromRow(DataRow dr)
		{
			this._ReportId = dr["ReportId"].ToString();
			this._Name = dr["Name"].ToString();
			this._ReportFileName = dr["ReportFileName"].ToString();
			this._category = dr["Category"].ToString();
            this._descr = dr["ReportDescription"].ToString();
            this._isMobileAccessible = Convert.ToBoolean(dr["IsMobileAccessible"]);
            this._isRunOnTransactionDB = Convert.ToBoolean(dr["IsRunOnTransactionDB"]);
            this.IsServerReport = Convert.ToBoolean(dr["IsServerReport"]);

            if (dr["ExportFileName"] != DBNull.Value)
            {
                _exportFileName = dr["ExportFileName"].ToString();
            }

            if (dr["DataSource"] != DBNull.Value)
            {
                _dataSource = dr["DataSource"].ToString();
            }

            if (dr["StoredProcedure"] != DBNull.Value)
            {
                _storedProcedure = dr["StoredProcedure"].ToString();
            }

            if (dr["DataSetName"] != DBNull.Value)
            {
                _dataSetName = dr["DataSetName"].ToString();
            }

            if (dr["LocalReportId"] != DBNull.Value)
            {
                _localReportId = (NEXTEP.Common.Enumerations.ReportType)Convert.ToInt32(dr["LocalReportId"]);
            }

            if (dr["Formats"] == DBNull.Value)
            {
                this.Formats = ReportFormats.Text;
            }
            else
            {
                this.Formats = (ReportFormats)Convert.ToInt32(dr["Formats"]);
            }
              
            //Pull Settings From Report Tables         
            this.Settings = ReportSettings(this._ReportId);

            if(this.HasSetting(ReportSettingType.Date) && this.SettingValue(ReportSettingType.Date) != null)
            {
                _daysAfterStart = int.Parse(this.SettingValue(ReportSettingType.Date));
            }
        }

        private Dictionary<int, string> ReportSettings(string reportId)
        {
            SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
            Dictionary<int, string> settings = new Dictionary<int, string>();
            try
            {
                Guid reportIdGuid = Guid.Parse(reportId);

                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@ReportId", SqlDbType.UniqueIdentifier) { Value = reportIdGuid };

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reports_GetReportSettings", prm);
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    int settingId = (int)row["SettingId"];
                    string settingData = null;
                    if(row["SettingData"] != DBNull.Value)
                    {
                        settingData = row["SettingData"]?.ToString();
                    }
                        

                    settings.Add(settingId, settingData);
                }                
            }
            finally
            {
                sqlConn.Close();
            }

            return settings;
        }
        /// <summary>
        /// Checks to see if the report setting exists 
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        public bool HasSetting(ReportSettingType setting)
        {
            if (this.Settings != null && this.Settings.ContainsKey((int)setting))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Finds Setting value by report setting type enumeration. It will return null if the value is null or will return the default passed in text if its is default.
        /// </summary>
        /// <param name="setting"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public string SettingValue(ReportSettingType setting, string defaultValue = null)
        {
            string settingValue = defaultValue;

            if(this.Settings != null && this.Settings.ContainsKey((int)setting) && !string.IsNullOrEmpty(this.Settings[(int)setting]))
            {
                settingValue = this.Settings[(int)setting];
            }

            return settingValue;
        }

        #region Static Methods

        public static DataTable GetReportUsage(Guid companyId, string username, DateTime? startDate, DateTime? endDate)
		{
			using(SqlConnection connection = new SqlConnection(Database.GetMyNextepConnectionSring()))
			{
				using(SqlCommand command = new SqlCommand("Reporting_GetUsage"))
				{
					command.CommandType = CommandType.StoredProcedure;

					command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier) { Value = companyId });

					if(!string.IsNullOrEmpty(username))
					{
						command.Parameters.Add(new SqlParameter("@Username", SqlDbType.VarChar, 256) { Value = username });
					}

					if(startDate != null)
					{
						command.Parameters.Add(new SqlParameter("@StartDate", SqlDbType.DateTime) { Value = startDate });
					}

					if(endDate != null)
					{
						command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime) { Value = endDate });
					}

					return SqlHelper.ExecuteDataTable(connection, command);
				}
			}
		}

        public static DataTable GetRecentReports(string companyId, string userId)
        {
            using (SqlConnection connection = new SqlConnection(Database.GetMyNextepConnectionSring()))
            {
                using (SqlCommand command = new SqlCommand("Reporting_RecentReports"))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    int databaseType = (int)Modules.GetDataBaseType(companyId);

                    command.Parameters.Add(new SqlParameter("@DatabaseType", SqlDbType.SmallInt) { Value = databaseType });

                    command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier) { Value = new Guid(companyId) });

                    command.Parameters.Add(new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = new Guid(userId) });

                    return SqlHelper.ExecuteDataTable(connection, command);
                }
            }
        }

        public static DataTable GetReportUsageDetails(Guid reportId, Guid companyId, string username, DateTime? startDate, DateTime? endDate)
		{
			using(SqlConnection connection = new SqlConnection(Database.GetMyNextepConnectionSring()))
			{
				using(SqlCommand command = new SqlCommand("Reporting_GetUsageDetails"))
				{
					command.CommandType = CommandType.StoredProcedure;

					command.Parameters.Add(new SqlParameter("@ReportId", SqlDbType.UniqueIdentifier) { Value = reportId });

					command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier) { Value = companyId });

					if(!string.IsNullOrEmpty(username))
					{
						command.Parameters.Add(new SqlParameter("@Username", SqlDbType.VarChar, 256) { Value = username });
					}

					if(startDate != null)
					{
						command.Parameters.Add(new SqlParameter("@StartDate", SqlDbType.DateTime) { Value = startDate });
					}

					if(endDate != null)
					{
						command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime) { Value = endDate });
					}

					return SqlHelper.ExecuteDataTable(connection, command);
				}
			}
		}

		public static DataTable GetAllScheduledReportsUsers(Guid companyId)
		{
			using(SqlConnection connection = new SqlConnection(Database.GetMyNextepConnectionSring()))
			{
				using(SqlCommand command = new SqlCommand("Reports_GetAllScheduledReportsUsers"))
				{
					command.CommandType = CommandType.StoredProcedure;

					command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier) { Value = companyId });

					return SqlHelper.ExecuteDataTable(connection, command);
				}
			}
		}

		public static DataTable GetAllScheduledReportsEmails(Guid companyId)
		{
			using(SqlConnection connection = new SqlConnection(Database.GetMyNextepConnectionSring()))
			{
				using(SqlCommand command = new SqlCommand("Reports_GetAllScheduledReportsEmails"))
				{
					command.CommandType = CommandType.StoredProcedure;

					command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier) { Value = companyId });

					return SqlHelper.ExecuteDataTable(connection, command);
				}
			}
		}

		public static DataSet GetScheduledReports(Guid userId, string reportName, Guid companyId, string scheduledName)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

			try
			{
				SqlParameter[] prm = new SqlParameter[4];
				prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
				prm[1] = new SqlParameter("@ReportName", SqlDbType.VarChar, 128);
				prm[2] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[3] = new SqlParameter("@Name", SqlDbType.VarChar, 256);
				if (userId != Guid.Empty)
				{
					prm[0].Value = userId;
				}
				if (reportName != null && reportName != string.Empty)
				{
					prm[1].Value = reportName;
				}
				if (companyId != Guid.Empty)
				{
					prm[2].Value = companyId;
				}
				if (scheduledName != null && scheduledName != string.Empty)
				{
					prm[3].Value = scheduledName;
				}

				return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reports_GetScheduledReports", prm);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static DataSet GetScheduledReports(Guid userId, string reportName, Guid companyId)
		{
			return GetScheduledReports(userId, reportName, companyId, null);
		}

		public static DataSet GetScheduledReports()
		{
			return GetScheduledReports(Guid.Empty, string.Empty, Guid.Empty);
		}

		public static DataTable GetScheduledReportsByCompany(Guid companyId)
		{
			return GetScheduledReportsByCompany(companyId, string.Empty, string.Empty, string.Empty, null, null, string.Empty);
		}

		public static DataTable GetScheduledReportsByCompany(Guid companyId, string username, string scheduleName, string reportName, int? frequency, int? format, string recipients)
		{
			using(SqlConnection connection = new SqlConnection(Database.GetMyNextepConnectionSring()))
			{
				using(SqlCommand command = new SqlCommand("Reports_GetAllScheduledReportsByCompany"))
				{
					command.CommandType = CommandType.StoredProcedure;

					command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier) { Value = companyId });

					if(!string.IsNullOrEmpty(scheduleName))
					{
						command.Parameters.Add(new SqlParameter("@ScheduleName", SqlDbType.VarChar, 256) { Value = scheduleName });
					}

					if(!string.IsNullOrEmpty(reportName))
					{
						command.Parameters.Add(new SqlParameter("@ReportName", SqlDbType.VarChar, 128) { Value = reportName });
					}

					if(!string.IsNullOrEmpty(username))
					{
						command.Parameters.Add(new SqlParameter("@Username", SqlDbType.NVarChar, 256) { Value = username });
					}

					if(frequency != null)
					{
						command.Parameters.Add(new SqlParameter("@Frequency", SqlDbType.Int) { Value = frequency });
					}

					if(format != null)
					{
						command.Parameters.Add(new SqlParameter("@Format", SqlDbType.Int) { Value = format });
					}

					if(!string.IsNullOrEmpty(recipients))
					{
						command.Parameters.Add(new SqlParameter("@Emails", SqlDbType.NVarChar, 1024) { Value = recipients });
					}

					return SqlHelper.ExecuteDataTable(connection, command);
				}
			}
		}

		public static DataTable GetScheduledReportRecipients(Guid companyId, Guid userId, string scheduleName, string reportName)
		{
			using(SqlConnection connection = new SqlConnection(Database.GetMyNextepConnectionSring()))
			{
				using(SqlCommand command = new SqlCommand("Reports_GetScheduledReportRecipients"))
				{
					command.CommandType = CommandType.StoredProcedure;

					command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier) { Value = companyId });

					command.Parameters.Add(new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId });

					command.Parameters.Add(new SqlParameter("@ScheduleName", SqlDbType.VarChar, 256) { Value = scheduleName });

					command.Parameters.Add(new SqlParameter("@ReportName", SqlDbType.VarChar, 128) { Value = reportName });

					return SqlHelper.ExecuteDataTable(connection, command);
				}
			}
		}

		public static void AddScheduledReport(Guid userId, string name, string reportName, Guid companyId, Scheduling.Schedule schedule, string emails, int format, string settings)
		{
			AddScheduledReport(userId, name, reportName, companyId, schedule, ScheduledReportDeliveryMethod.Email, emails, string.Empty, string.Empty, string.Empty, false, format, settings);
		}

		public static void AddScheduledReport(Guid userId, string name, string reportName, Guid companyId, Scheduling.Schedule schedule, ScheduledReportDeliveryMethod deliveryMethod, string emails, string ftpAddress, string ftpUsername, string ftpPassword, bool isSecureFtp, int format, string settings)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

			try
			{
				SqlParameter[] prm = new SqlParameter[21];
				prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) {Value = userId};
				prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 256) {Value = name};
				prm[2] = new SqlParameter("@ReportName", SqlDbType.VarChar, 128) {Value = reportName};
				prm[3] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier) {Value = companyId};

                //schedule
                prm[4] = new SqlParameter("@Frequency", SqlDbType.Int) {Value = (int)schedule.Frequency};
                prm[5] = new SqlParameter("@DeliveryMethod", SqlDbType.Int) {Value = deliveryMethod};
				prm[6] = new SqlParameter("@Emails", SqlDbType.VarChar, 1024) {Value = string.IsNullOrEmpty(emails) ? DBNull.Value : (object)emails};
				prm[7] = new SqlParameter("@FtpAddress", SqlDbType.VarChar, 1024) {Value = string.IsNullOrEmpty(ftpAddress) ? DBNull.Value : (object)ftpAddress};
				prm[8] = new SqlParameter("@FtpUsername", SqlDbType.VarChar, 256) {Value = string.IsNullOrEmpty(ftpUsername) ? DBNull.Value : (object)ftpUsername};
				prm[9] = new SqlParameter("@FtpPassword", SqlDbType.VarChar, 256) {Value = string.IsNullOrEmpty(ftpPassword) ? DBNull.Value : (object)Security.Encrypt(ftpPassword, EncryptionType.Enhanced)};
				prm[10] = new SqlParameter("@IsSecureFtp", SqlDbType.Bit) {Value = isSecureFtp ? 1 : 0};
				prm[11] = new SqlParameter("@Format", SqlDbType.Int) {Value = format};
				prm[12] = new SqlParameter("@Settings", SqlDbType.Xml) {Value = settings};

                prm[13] = new SqlParameter("@SubFrequency", SqlDbType.Int) { Value = schedule.SubFrequency };
                prm[14] = new SqlParameter("@StartDate", SqlDbType.DateTime) { Value = schedule.StartDate };
                prm[15] = new SqlParameter("@HourToRun", SqlDbType.Int) { Value = schedule.HourToRun };
                prm[16] = new SqlParameter("@DayOfMonth", SqlDbType.Int) { Value = schedule.DayOfMonth };
                prm[17] = new SqlParameter("@FrequencyWeekDay", SqlDbType.Int) { Value = schedule.FrequencyWeekDay };
                prm[18] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                if (schedule.EndDate != null)
                {
                    prm[18].Value = schedule.EndDate.Value;
                }
                prm[19] = new SqlParameter("@TimeZoneId", SqlDbType.Int) { Value = schedule.TimeZoneId };
                prm[20] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier) { Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId() };

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Reports_AddScheduledReport", prm);
			}
			finally
			{
				sqlConn.Close();

				sqlConn.Dispose();
			}
		}

		public static void UpdateScheduledReport(Guid userId, string name, string reportName, Guid companyId, Scheduling.Schedule schedule, ScheduledReportDeliveryMethod deliveryMethod, string emails, string ftpAddress, string ftpUsername, string ftpPassword, bool isSecureFtp, int format, string settings, string newName)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

			try
			{
				SqlParameter[] prm = new SqlParameter[22];
				prm[0] = new SqlParameter("@Name", SqlDbType.VarChar, 256) {Value = name};
				prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) {Value = userId};
				prm[2] = new SqlParameter("@NewName", SqlDbType.VarChar, 256) {Value = newName};
				prm[3] = new SqlParameter("@ReportName", SqlDbType.VarChar, 128) {Value = reportName};
				prm[4] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier) {Value = companyId};
                //schedule
                prm[5] = new SqlParameter("@Frequency", SqlDbType.Int) { Value = (int)schedule.Frequency };

                prm[6] = new SqlParameter("@DeliveryMethod", SqlDbType.Int) {Value = deliveryMethod};
				prm[7] = new SqlParameter("@Emails", SqlDbType.VarChar, 1024) { Value = string.IsNullOrEmpty(emails) ? DBNull.Value : (object)emails };
				prm[8] = new SqlParameter("@FtpAddress", SqlDbType.VarChar, 1024) { Value = string.IsNullOrEmpty(ftpAddress) ? DBNull.Value : (object)ftpAddress };
				prm[9] = new SqlParameter("@FtpUsername", SqlDbType.VarChar, 256) { Value = string.IsNullOrEmpty(ftpUsername) ? DBNull.Value : (object)ftpUsername };
				prm[10] = new SqlParameter("@FtpPassword", SqlDbType.VarChar, 256) { Value = string.IsNullOrEmpty(ftpPassword) ? DBNull.Value : (object)Security.Encrypt(ftpPassword, EncryptionType.Enhanced) };
				prm[11] = new SqlParameter("@IsSecureFtp", SqlDbType.Bit) {Value = isSecureFtp ? 1 : 0};
				prm[12] = new SqlParameter("@Format", SqlDbType.Int) {Value = format};
				prm[13] = new SqlParameter("@Settings", SqlDbType.Xml) {Value = settings};

                prm[14] = new SqlParameter("@SubFrequency", SqlDbType.Int) { Value = schedule.SubFrequency };
                prm[15] = new SqlParameter("@StartDate", SqlDbType.DateTime) { Value = schedule.StartDate };
                prm[16] = new SqlParameter("@HourToRun", SqlDbType.Int) { Value = schedule.HourToRun };
                prm[17] = new SqlParameter("@DayOfMonth", SqlDbType.Int) { Value = schedule.DayOfMonth };
                prm[18] = new SqlParameter("@FrequencyWeekDay", SqlDbType.Int) { Value = schedule.FrequencyWeekDay };
                prm[19] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                if (schedule.EndDate != null)
                {
                    prm[19].Value = schedule.EndDate.Value;
                }
                prm[20] = new SqlParameter("@TimeZoneId", SqlDbType.Int) { Value = schedule.TimeZoneId };
                prm[21] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier) { Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId() };

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Reporting_UpdateReportSchedule", prm);
			}
			finally
			{
				sqlConn.Close();

				sqlConn.Dispose();
			}
		}

		public static void DeleteScheduledReport(Guid userId, string name, string reportName, Guid companyId)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

			try
			{
				SqlParameter[] prm = new SqlParameter[4];
				prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
				prm[0].Value = userId;
				prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 256);
				prm[1].Value = name;
				prm[2] = new SqlParameter("@ReportName", SqlDbType.VarChar, 128);
				prm[2].Value = reportName;
				prm[3] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[3].Value = companyId;

				SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Reports_DeleteScheduledReport", prm);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static void DeleteAllScheduledReportsByUser(Guid userId)
		{
			using(SqlConnection connection = new SqlConnection(Database.GetMyNextepConnectionSring()))
			{
				using(SqlCommand command = new SqlCommand("Reports_DeleteAllScheduledReportsByUser", connection))
				{
					command.CommandType = CommandType.StoredProcedure;

					command.Parameters.Add(new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId });

					SqlHelper.ExecuteNonQuery(connection, command);
				}
			}
		}

		public static void RemoveScheduledReportRecipientByEmail(Guid companyId, Guid userId, string scheduleName, string reportName, string email)
		{
			using(SqlConnection connection = new SqlConnection(Database.GetMyNextepConnectionSring()))
			{
				using(SqlCommand command = new SqlCommand("Reports_RemoveScheduledReportRecipientByEmail", connection))
				{
					command.CommandType = CommandType.StoredProcedure;

					command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier) { Value = companyId });

					command.Parameters.Add(new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId });

					command.Parameters.Add(new SqlParameter("@ScheduleName", SqlDbType.VarChar, 256) { Value = scheduleName });

					command.Parameters.Add(new SqlParameter("@ReportName", SqlDbType.VarChar, 128) { Value = reportName });

					command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 1024) { Value = email });

					SqlHelper.ExecuteNonQuery(connection, command);
				}
		}
		}

		public static void RemoveAllScheduledReportsRecipientsByEmail(Guid companyId, string email)
		{
			using(SqlConnection connection = new SqlConnection(Database.GetMyNextepConnectionSring()))
			{
				using(SqlCommand command = new SqlCommand("Reports_RemoveAllScheduledReportsRecipientsByEmail", connection))
				{
					command.CommandType = CommandType.StoredProcedure;

					command.Parameters.Add(new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier) { Value = companyId });

					command.Parameters.Add(new SqlParameter("@Email", SqlDbType.VarChar, 1024) { Value = email });

					SqlHelper.ExecuteNonQuery(connection, command);
				}
			}
		}

		public static DataSet GetReportsByCompany(string companyId, Guid securityProfileId)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

			try
			{
				Modules.DataBaseType databaseType = Modules.GetDataBaseType(companyId);

				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@DatabaseType", SqlDbType.Int);
				prm[0].Value = (int)databaseType;
				prm[1] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[1].Value = new Guid(companyId);
				prm[2] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
				prm[2].Value = securityProfileId;

				return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reports_GetReportsForCompany", prm);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static DataSet GetReportsPageForCompany(string companyId, Guid securityProfileId, Guid UserId)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

			try
			{
				Modules.DataBaseType databaseType = Modules.GetDataBaseType(companyId);

				SqlParameter[] prm = new SqlParameter[4];
				prm[0] = new SqlParameter("@DatabaseType", SqlDbType.Int);
				prm[0].Value = (int)databaseType;
				prm[1] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[1].Value = new Guid(companyId);
				prm[2] = new SqlParameter("@SecurityProfileId", SqlDbType.UniqueIdentifier);
				prm[2].Value = securityProfileId;
				prm[3] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
				prm[3].Value = UserId;

				return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reports_GetReportsPageForCompany", prm);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static DataSet GetReportsCategories(string companyId)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());

			try
			{
				Modules.DataBaseType databaseType = Modules.GetDataBaseType(companyId);

				SqlParameter[] prm = new SqlParameter[1];
				prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
				prm[0].Value = new Guid(companyId);

				return SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Reports_GetCategoriesForCompany", prm);
			}
			finally
			{
				sqlConn.Close();
			}
		}

		public static ReportSettings GetLastRunSettings(string companyId, string userId, string reportName, string currentLocationNumber)
		{
			SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
			try
			{
                Company comp = Company.GetCompany(companyId);
				Modules.DataBaseType databaseType = Modules.GetDataBaseType(companyId);

				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@reportName", SqlDbType.VarChar);
				prm[0].Value = reportName;
				prm[1] = new SqlParameter("@DatabaseType", SqlDbType.Int);
				prm[1].Value = databaseType;
				prm[2] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
				prm[2].Value = new Guid(userId);

				string reportsettingsxml = (string)SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Reports_getReportSettingsForLastRun", prm);

				if (reportsettingsxml != null)
				{
					ReportSettings settings = new ReportSettings();
					settings.FromXml(reportsettingsxml);

					XmlDocument settingsdoc = new XmlDocument();
					settingsdoc.LoadXml(reportsettingsxml);

					XmlElement dataparams = (XmlElement)settingsdoc.SelectSingleNode("/SETTINGS/DATAPARAMS");
					if (dataparams != null)
					{
						settings.StartDate = dataparams.GetAttribute("startdate");
						settings.EndDate = dataparams.GetAttribute("enddate");
						settings.StartTime = dataparams.GetAttribute("starttime");
						settings.EndTime = dataparams.GetAttribute("endtime");
						if(!string.IsNullOrEmpty(dataparams.GetAttribute("itemclassid"))){
							settings.ItemClassId =  new Guid(dataparams.GetAttribute("itemclassid"));
						}

						if (!string.IsNullOrEmpty(dataparams.GetAttribute("inventoryclassid")) && string.IsNullOrWhiteSpace(dataparams.GetAttribute("itemclassid")))
						{
							settings.InventoryClassId = new Guid(dataparams.GetAttribute("inventoryclassid"));
						}
					}

					XmlElement items = (XmlElement)settingsdoc.SelectSingleNode("/SETTINGS/items");
					if (items != null)
					{
						settings.Items = items.OuterXml;
					}


                    if (!string.IsNullOrEmpty(settings.CompanyIdentifier) &&
                        settings.CompanyIdentifier != comp.CompanyIdentifier)
                    {
                        settings.CompanyIdentifier = comp.CompanyIdentifier;
                        if (!string.IsNullOrEmpty(settings.Location))
                        {
                            settings.Location = currentLocationNumber;
                        }
                    }
					return settings;
				}
				else
				{
					return null;
				}


			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return null;
			}
			finally
			{
				sqlConn.Close();
			}
		}
        
        #endregion
    }
}
