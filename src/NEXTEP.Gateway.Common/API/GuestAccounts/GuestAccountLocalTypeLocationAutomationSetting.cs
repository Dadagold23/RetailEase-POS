using System;
using System.Collections.Generic;

using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.Hosting;
using System.Xml;
using Dapper;
using NEXTEP.Common.Extensions;
using NEXTEP.Common.Utilities;
using NEXTEP.Gateway.Common.API.Scheduling;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Import;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalTypeLocationAutomationSetting
    {
        private CustomFileNameTokenizer _fileNameTokenizer;
        public int? GuestAccountLocalTypeAutomationSettingsId { get; set; }
        public int? GuestAccountLocalTypeLocationId { get; set; }
        public FileActionType? FileActionType { get; set; }
        public Guid? LocationId { get; set; }
        public Guid? CompanyId { get; set; }
        public string CompanyCode { get; set; }
        public string FTPPath { get; set; }
        public string FTPUserName { get; set; }
        public string FTPPassword { get; set; }
        public string FileNameFormat { get; set; }
        public DateTime? InsertDate { get; set; }
        public string FileFormat { get; set; }
        public FTPType FtpType { get; set; }
        public int? ScheduleJobId { get; set; }
        public bool IsScheduleEnabled { get; set; }
        public Schedule Schedule { get; set; }
        public bool ResetInclining { get; set; }
        public bool EnableEncryptedImport { get; set; }
        
        public XmlDocument Rules { get; set; }
        public XmlElement EffectiveRules
        {
            get
            {
                if (Rules != null)
                {
                    if (!string.IsNullOrEmpty(FileFormat))
                    {
                        XmlElement ruleFormat = Rules.SelectSingleNode($"./RULES/FORMAT[@name='{FileFormat}']") as XmlElement;
                        if(ruleFormat == null)
                        {
                            if (GuestAccountLocalType != null)
                            {
                                if (FileActionType == GuestAccounts.FileActionType.Import)
                                    return Rules.SelectSingleNode($"./RULES/FORMAT[@name='{GuestAccountLocalType.ImportFormat}']") as XmlElement;

                                if (FileActionType == GuestAccounts.FileActionType.Export)
                                    return Rules.SelectSingleNode($"./RULES/FORMAT[@name='{GuestAccountLocalType.ExportFormat}']") as XmlElement;
                            }
                        }

                        return ruleFormat;
                    }
                    else if (GuestAccountLocalType != null)
                    {
                        if (FileActionType == GuestAccounts.FileActionType.Import)
                            return Rules.SelectSingleNode($"./RULES/FORMAT[@name='{GuestAccountLocalType.ImportFormat}']") as XmlElement;

                        if (FileActionType == GuestAccounts.FileActionType.Export)
                            return Rules.SelectSingleNode($"./RULES/FORMAT[@name='{GuestAccountLocalType.ExportFormat}']") as XmlElement;
                    }
                }

                return null;
            }
        }
        private GuestAccountLocalType _guestAccountLocalType;
        public GuestAccountLocalType GuestAccountLocalType
        {
            get
            {
                if (_guestAccountLocalType == null)
                {
                    _guestAccountLocalType = GuestAccountLocalType.GetById(CompanyCode, GuestAccountLocalTypeLocation.Get(GuestAccountLocalTypeLocationId.Value, CompanyCode).LocalTypeId);
                }

                return _guestAccountLocalType;
            }

            set
            {
                _guestAccountLocalType = value;
            }
        }

        internal static IEnumerable<GuestAccountLocalTypeLocationAutomationSetting> GetByScheduleJobId(int scheduleJobId, string companyCode)
        {
            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@ScheduleJobId", scheduleJobId);

                IEnumerable<GuestAccountLocalTypeLocationAutomationSetting> scheduledJobs = myTransactionDB.Query<GuestAccountLocalTypeLocationAutomationSetting>("GuestAccountLocalTypeAutomationSettings_ByScheduleJobId", parameters, commandType: CommandType.StoredProcedure);
                foreach(GuestAccountLocalTypeLocationAutomationSetting setting in scheduledJobs)
                {
                    if (setting.ScheduleJobId.HasValue)
                    {
                        setting.Schedule = Schedule.Get(setting.ScheduleJobId.Value);
                    }
                }

                return scheduledJobs;
            }
        }

        public GuestAccountLocalTypeLocationAutomationSetting(int? guestAccountLocalTypeAutomationSettingsId, string scheduleJobId = "", string companyCode = "")
        {
            GuestAccountLocalTypeAutomationSettingsId = guestAccountLocalTypeAutomationSettingsId;
            ScheduleJobId = string.IsNullOrEmpty(scheduleJobId) ? null : (int?)Convert.ToInt32(scheduleJobId) ;
            CompanyCode = companyCode;
        }

        private Guid? GetLocationId(int? guestAccountLocalTypeAutomationSettingsId, string companyCode)
        {
            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@GuestAccountLocalTypeAutomationSettingsId", GuestAccountLocalTypeAutomationSettingsId);
                    parameters.Add("@LocationId", dbType: DbType.Guid, direction: ParameterDirection.Output);

                    myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeAutomationSetting_GetLocationId", parameters, commandType: CommandType.StoredProcedure);

                    if (parameters.Get<Guid?>("@LocationId").HasValue)
                    {
                        return parameters.Get<Guid?>("@LocationId");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return null;
        }

        public GuestAccountLocalTypeLocationAutomationSetting(
            int? guestAccountLocalTypeAutomationSettingsId, 
            int guestAccountLocalTypeLocationId, 
            FileActionType automationType, 
            string ftpPath, 
            string ftpUserName, 
            string ftpPassword, 
            string fileNameFormat, 
            string fileFormat, 
            int ftpType,
            bool enableEncryption,
            bool isScheduleEnabled, 
            string companyCode, 
            string rulesXml, 
            bool resetInclining)
        {
            GuestAccountLocalTypeAutomationSettingsId = guestAccountLocalTypeAutomationSettingsId;
            GuestAccountLocalTypeLocationId = guestAccountLocalTypeLocationId;
            FileActionType = automationType;
            FTPPath = ftpPath;
            FTPUserName = ftpUserName;
            FTPPassword = ftpPassword;
            FileNameFormat = fileNameFormat;
            FileFormat = fileFormat;
            FtpType = (FTPType)ftpType;
            CompanyCode = companyCode;
            IsScheduleEnabled = isScheduleEnabled;
            ResetInclining = resetInclining;
            EnableEncryptedImport = enableEncryption;
        }

        /// <summary>
        /// Initialization method used by Dapper.  
        /// This constructor must match the stored procs result for: 
        /// GuestAccountLocalTypeAutomationSettings_ByScheduleJobId 
        /// </summary>
        /// <param name="guestAccountLocalTypeAutomationSettingsId"></param>
        /// <param name="guestAccountLocalTypeLocationId"></param>
        /// <param name="automationType"></param>
        /// <param name="ftpPath"></param>
        /// <param name="ftpUsername"></param>
        /// <param name="ftpPassword"></param>
        /// <param name="filenameFormat"></param>
        /// <param name="insertdate"></param>
        /// <param name="scheduleJobId"></param>
        /// <param name="fileFormat"></param>
        /// <param name="useSSL"></param>
        /// <param name="isScheduleEnabled"></param>
        /// <param name="rulesXml"></param>
        /// <param name="resetInclining"></param>
        /// <param name="EnableEncryptedImport"></param>
        public GuestAccountLocalTypeLocationAutomationSetting(
            int guestAccountLocalTypeAutomationSettingsId,
            int guestAccountLocalTypeLocationId,
            int automationType,
            string ftpPath,
            string ftpUsername,
            string ftpPassword,
            string filenameFormat,
            DateTime insertdate,
            int scheduleJobId,
            string fileFormat,
            int ftpType,
            bool isScheduleEnabled,
            string rulesXml,
            bool resetInclining,
            bool enableEncryptedImport)
        {
            GuestAccountLocalTypeAutomationSettingsId = guestAccountLocalTypeAutomationSettingsId;
            GuestAccountLocalTypeLocationId = guestAccountLocalTypeLocationId;
            FileActionType = (FileActionType?)automationType;
            FTPPath = ftpPath;
            FTPUserName = ftpUsername;
            FTPPassword = ftpPassword;
            FileNameFormat = filenameFormat;
            InsertDate = insertdate;
            ScheduleJobId = scheduleJobId;
            FileFormat = fileFormat;
            FtpType = (FTPType)ftpType;
            IsScheduleEnabled = isScheduleEnabled;
            ResetInclining = resetInclining;
            XmlDocument rulesDoc = new XmlDocument();
            rulesDoc.LoadXml(rulesXml);
            Rules = rulesDoc;
            EnableEncryptedImport = enableEncryptedImport;
        }

        public bool Save(string companyCode)
        {
            bool success = false;

            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@GuestAccountLocalTypeAutomationSettingsId", GuestAccountLocalTypeAutomationSettingsId);
                    parameters.Add("@GuestAccountLocalTypeLocationId", GuestAccountLocalTypeLocationId);
                    parameters.Add("@AutomationType", (int)FileActionType);
                    parameters.Add("@FtpPath", FTPPath);
                    parameters.Add("@FtpUserName", FTPUserName);
                    parameters.Add("@FtpPassword", FTPPassword);
                    parameters.Add("@FtpFileNameFormat", FileNameFormat);
                    parameters.Add("@FileFormat", FileFormat);
                    parameters.Add("@FtpType", (int)this.FtpType);
                    parameters.Add("@LastChangedUserId", NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId().ToString());
                    parameters.Add("@IsScheduleEnabled", IsScheduleEnabled);
                    parameters.Add("@ResetInclining", ResetInclining);
                    parameters.Add("@EnableencryptedImport", EnableEncryptedImport);                    

                    myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeLocalAutomationSetting_Create", parameters, commandType: CommandType.StoredProcedure);

                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return success;
        }

        public int? SaveSchedule(Schedule schedule, string companyCode, bool enableSchedule)
        {
            if (ScheduleJobId.HasValue)
            {
                //edit Schedule record -- Schedule_Update
                using (IDbConnection myNextepDB = Database.GetMyNextepSqlConnection())
                {
                    try
                    {
                        DynamicParameters parameters = new DynamicParameters();

                        parameters.Add("@ScheduleJobId", ScheduleJobId);
                        parameters.Add("@Name", schedule.Name);
                        parameters.Add("@Frequency", schedule.Frequency);
                        parameters.Add("@SubFrequency", schedule.SubFrequency);
                        parameters.Add("@StartDate", schedule.StartDate);
                        parameters.Add("@HourToRun", schedule.HourToRun);
                        parameters.Add("@DayOfMonth", schedule.DayOfMonth);
                        parameters.Add("@FrequencyWeekDay", schedule.FrequencyWeekDay);
                        parameters.Add("@EndDate", schedule.EndDate);
                        parameters.Add("@TimeZoneId", schedule.TimeZoneId);
                        parameters.Add("@IsScheduleEnabled", enableSchedule);

                        myNextepDB.ExecuteScalar<bool>("Schedule_Update", parameters, commandType: CommandType.StoredProcedure);
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                }

                using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
                {
                    try
                    {
                        DynamicParameters parameters = new DynamicParameters();

                        parameters.Add("@GuestAccountLocalTypeAutomationSettingsId", GuestAccountLocalTypeAutomationSettingsId);
                        parameters.Add("@ScheduleJobId", ScheduleJobId);
                        parameters.Add("@IsScheduleEnabled", enableSchedule);

                        myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeLocationSettings_UpdateSchedule", parameters, commandType: CommandType.StoredProcedure);
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                }
            }
            else
            {
                //create schedule record and obtain Identity -- Schedule_Create
                using (IDbConnection myNextepDB = Database.GetMyNextepSqlConnection())
                {
                    try
                    {
                        DynamicParameters parameters = new DynamicParameters();

                        parameters.Add("@Name", schedule.Name);
                        parameters.Add("@Frequency", (int)schedule.Frequency);
                        parameters.Add("@SubFrequency", schedule.SubFrequency);
                        parameters.Add("@StartDate", schedule.StartDate);
                        parameters.Add("@HourToRun", schedule.HourToRun);
                        parameters.Add("@DayOfMonth", schedule.DayOfMonth);
                        parameters.Add("@FrequencyWeekDay", schedule.FrequencyWeekDay);
                        parameters.Add("@EndDate", schedule.EndDate);
                        parameters.Add("@TimeZoneId", schedule.TimeZoneId);
                        parameters.Add("@JobType", (int)JobType.GuestAccountLocalTypeImportExport);
                        parameters.Add("@IsEnabled", enableSchedule);
                        parameters.Add("@NotificationEmail", null);
                        parameters.Add("@LastChangedUserId", API.Users.GetCurrentLoggedInUserId());
                        parameters.Add("@CompanyId", API.Company.GetCompanyFromCompanyIdentifier(companyCode).CompanyId);
                        parameters.Add("@ScheduleJobId", direction: ParameterDirection.Output, dbType: DbType.Int32);

                        myNextepDB.ExecuteScalar<bool>("Schedule_Create", parameters, commandType: CommandType.StoredProcedure);

                        if (parameters.Get<int?>("@ScheduleJobId").HasValue)
                        {
                            ScheduleJobId = parameters.Get<int?>("@ScheduleJobId");
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                }

                if (ScheduleJobId.HasValue)
                {
                    //Update record with newly obtained Identity -- GuestAccountLocalTypeLocationSettings_UpdateSchedule
                    using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
                    {
                        try
                        {
                            DynamicParameters parameters = new DynamicParameters();

                            parameters.Add("@GuestAccountLocalTypeAutomationSettingsId", GuestAccountLocalTypeAutomationSettingsId);
                            parameters.Add("@ScheduleJobId", ScheduleJobId);
                            parameters.Add("@IsScheduleEnabled", enableSchedule);

                            myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeLocationSettings_UpdateSchedule", parameters, commandType: CommandType.StoredProcedure);
                        }
                        catch (Exception ex)
                        {
                            Logger.Publish(ex);
                        }
                    }
                }
            }

            return ScheduleJobId;
        }

        public void RemoveSchedule(string companyCode)
        {
            if (GuestAccountLocalTypeAutomationSettingsId.HasValue && ScheduleJobId.HasValue)
            {
                int guestAccountsScheduledWithThisScheduleId = 0;

                if (guestAccountsScheduledWithThisScheduleId == 1)
                {
                    //delete the schedule
                    using (IDbConnection myNextepDB = Database.GetMyNextepSqlConnection())
                    {
                        try
                        {
                            DynamicParameters parameters = new DynamicParameters();

                            parameters.Add("@ScheduleJobId", ScheduleJobId);

                            myNextepDB.ExecuteScalar<bool>("Schedule_Delete", parameters, commandType: CommandType.StoredProcedure);
                        }
                        catch (Exception ex)
                        {
                            Logger.Publish(ex);
                        }
                    }
                }

                //this sets the record to null to disassociate the schedule from this setting.
                using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
                {
                    try
                    {
                        DynamicParameters parameters = new DynamicParameters();

                        parameters.Add("@GuestAccountLocalTypeAutomationSettingsId", GuestAccountLocalTypeAutomationSettingsId);
                        parameters.Add("@ScheduleJobId", null);

                        myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeLocationSettings_UpdateSchedule", parameters, commandType: CommandType.StoredProcedure);
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                }
            }
        }

        #region Import/Export Methods

        public GuestAccountLocalTypeLocationJobResult ExportFile(Guid companyId, DateTime? startDate, DateTime? endDate, bool? resetInclining)
        {
            GuestAccountLocalTypeLocationJobResult result = new GuestAccountLocalTypeLocationJobResult(GuestAccountLocalTypeLocationId.Value);
            result.ActivityType = (int)FileActionType;
            CompanyId = companyId;
            CompanyCode = Company.GetCompany(CompanyId.ToString()).CompanyIdentifier;
            LocationId = GetLocationId(GuestAccountLocalTypeAutomationSettingsId, CompanyCode);

            InitializeTokenizer(companyId);
            if (EffectiveRules != null)
            {
                Logger.Publish(Log.LogLevel.Debug, "Effective XML Rules Found for Export");
                if (!startDate.HasValue)
                {
                    if (Schedule != null)
                    {
                        Logger.Publish(Log.LogLevel.Debug, "Schedule exists.  Locating the previous cycle start time");
                        // Pass in DateTime Now to determine what is past and what is future.
                        startDate = Schedule.PreviousCycleDateTime(DateTime.Now);
                    }
                    else
                    {
                        //startDate = System.DateTime.MinValue;
                        Logger.Publish(Log.LogLevel.Debug, "Previous Start Time does not exist. Set start time to 1/1/1900");
                        startDate = new DateTime(1900, 1, 1);
                    }
                }

                if (!endDate.HasValue)
                {
                    endDate = DateTime.Now;
                }

                Logger.Publish(Log.LogLevel.Debug, $"Obtaining Query Results from Transaction DB between dates {startDate.Value.ToString()} and {endDate.Value.ToString()}");
                DataTable exportData = GetExportData(CompanyCode, startDate.Value, endDate.Value);
                if (exportData != null)
                {
                    result.SuccessCount = exportData.Rows.Count;
                    byte[] fileToExport;
                    switch (EffectiveRules.GetAttribute("type"))
                    {
                        case "delimited":
                            string delimiter = EffectiveRules.GetAttribute("delimiter");
                            if (delimiter.Length > 1)
                            {
                                if (delimiter.Substring(0, 2) == "//")
                                {
                                    delimiter = delimiter.Substring(1);
                                }
                            }

                            fileToExport = exportData.DataTableToDelimitedFile(delimiter, EffectiveRules, true, false);
                            break;
                        case "fixed":
                            fileToExport = exportData.DataTableToFixedWidth(EffectiveRules, false);
                            break;
                        default:
                            fileToExport = new byte[0];
                            break;
                    }

                    string response = string.Empty;

                    string fileName = string.Format("{0}{1}", _fileNameTokenizer.Format(FileNameFormat), GetFileExtension(EffectiveRules));
                    result.FileName = fileName;
                    result.FileSize = fileToExport.Length;
                    Logger.Publish(Log.LogLevel.Debug, "Attempting to open memory stream");

                    using (MemoryStream ms = new MemoryStream(fileToExport))
                    {
                        Logger.Publish(Log.LogLevel.Debug, "Attempting to transfer file to FTP Site");
                        if (FtpType == FTPType.SFTP)
                        {
                            SFTPUtility.UploadFile(FTPPath, FTPUserName, FTPPassword, ms, fileName);
                        }
                        else
                        {
                            bool isSecure = (this.FtpType == FTPType.FTPS);
                            bool stripPort = FTPPath.Contains(":990") && isSecure;
                            Ftp.UploadFile(FTPPath, FTPUserName, FTPPassword,isSecure , ms, string.Empty, fileName, out response, stripPort);
                        }
                        Logger.Publish(Log.LogLevel.Debug, string.Format("File Successfully transferred to FTP Site at {0}", DateTime.Now.ToString()));
                    }

                    if(resetInclining != null)
                    {
                        ResetInclining = (bool)resetInclining;
                    }

                    if (ResetInclining)
                    {
                        Logger.Publish(Log.LogLevel.Debug, string.Format("Attempting to Reset Inclining Balances", DateTime.Now.ToString()));
                        ResetIncliningBalance(Company.GetCompany(CompanyId.ToString()).CompanyIdentifier);
                        Logger.Publish(Log.LogLevel.Debug, string.Format("Inclining Balances Successfully reset at {0}", DateTime.Now.ToString()));
                    }
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Debug, "No Data found for export");
                    result.NotificationErrors.Add("No Data Available");
                }
            }
            else
            {
                result.NotificationErrors.Add("Custom Format not selected.");
            }

            //GuestAccountLocalTypeScheduleSetting.NotifySupportOnFailedImportExport(companyId.ToString(), result.NotificationErrors);

            return result;
        }

        private void ResetIncliningBalance(string companyCode)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = null;
                prm[1] = new SqlParameter("@GuestAccountLocalTypeId", SqlDbType.Int);
                prm[1].Value = GuestAccountLocalType.LocalTypeId;
                prm[2] = new SqlParameter("@Notes", SqlDbType.VarChar, 512);
                prm[2].Value = "Automated Inclining Reset";


                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_ResetIncliningBalance", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public DataTable GetExportData(string companyCode, DateTime startDate, DateTime endDate)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            XmlElement filterNode = (XmlElement)Rules?.SelectSingleNode($"./RULES");
            XmlElement formatXml = EffectiveRules;

            string filter = filterNode.GetAttribute("filter");

            //filter can be overridden by the format
            if (formatXml != null && formatXml.GetAttribute("filter").Length > 0)
            {
                filter = formatXml.GetAttribute("filter");
            }
            string and = string.Empty;
            if (!string.IsNullOrWhiteSpace(filter) && filter.Length > 3)
            {
                and = filter.Substring(0, 3);
            }
            if (!String.IsNullOrWhiteSpace(filter) && and.ToLower() != "and")
            {
                filter = "AND " + filter;
            }
            try
            {
                SqlParameter[] prm = new SqlParameter[8];
                prm[0] = new SqlParameter("@GuestAccountLocalTypeLocationId", SqlDbType.Int);
                prm[0].Value = GuestAccountLocalTypeLocationId;
                prm[1] = new SqlParameter("@StartDateTime", SqlDbType.DateTime);
                prm[1].Value = startDate;
                prm[2] = new SqlParameter("@EndDateTime", SqlDbType.DateTime);
                prm[2].Value = endDate;
                prm[3] = new SqlParameter("@Filter", SqlDbType.VarChar);
                prm[3].Value = filter;
                prm[4] = new SqlParameter("@IsSummary", SqlDbType.Bit);
                prm[4].Value = false;
                prm[5] = new SqlParameter("@IncludeAllAccounts", SqlDbType.Bit);
                prm[5].Value = false;
                prm[6] = new SqlParameter("@ActivityTypes", SqlDbType.VarChar, 1000);
                prm[6].Value = "";
                prm[7] = new SqlParameter("@LocationInclusion", SqlDbType.Bit);
                prm[7].Value = true;

                
                if (EffectiveRules != null)
                {
                    prm[4].Value = (formatXml.GetAttribute("issummary").ToLower() == "true");
                    prm[5].Value = (formatXml.GetAttribute("includeallaccounts").ToLower() == "true");
                    prm[6].Value = formatXml.GetAttribute("activitytypes");
                    prm[7].Value = (formatXml.GetAttribute("locationinclusion").ToLower() == "true");
                }

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeLocation_ExportTransactions", prm);
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
            if (ds.Tables.Count > 0)
            {
                return ds.Tables[0];
            }
            else
            {
                return null;
            }
        }

        private byte[] GetImportFile(Guid companyId)
        {
            InitializeTokenizer(companyId);
            string fileExtension = EnableEncryptedImport ? ".pgp" : GetFileExtension(EffectiveRules);
            string fileName = string.Format("{0}{1}", _fileNameTokenizer.Format(FileNameFormat), fileExtension);
            if (FtpType == FTPType.SFTP)
            {
                return SFTPUtility.DownloadFile(FTPPath, FTPUserName, FTPPassword, fileName);
            }
            else
            {
                return Ftp.DownloadFTPFile(FTPPath, fileName, FTPUserName, FTPPassword, (FtpType == FTPType.FTPS));
            }
        }

        private string GetFileExtension(XmlElement fileRules)
        {
            string extension = fileRules.GetAttribute("fileextension");
            if (string.IsNullOrEmpty(extension)) { extension = ".txt"; }
            return extension;
        }

        public GuestAccountLocalTypeLocationJobResult ImportFile(Guid companyId, API.Users currentUser)
        {
            GuestAccountLocalTypeLocationJobResult result = new GuestAccountLocalTypeLocationJobResult(GuestAccountLocalTypeLocationId.Value);
            //get file from ftp server which is configured
            CompanyId = companyId;
            InitializeTokenizer(companyId);
            string fileExtension = EnableEncryptedImport ? ".pgp" : EffectiveRules.GetAttribute("fileextension");
            bool quotedColumns = EffectiveRules?.GetAttribute("allowquotedcolumns")?.ToLower() == "true";
            CompanyCode = Company.GetCompany(CompanyId.ToString()).CompanyIdentifier;
            string fileName = string.Format("{0}{1}", _fileNameTokenizer.Format(FileNameFormat), fileExtension);
            Logger.Publish(Log.LogLevel.Informational, string.Format("Attempting to locate ImportFile: {0}", fileName));
            result.FileName = fileName;
            byte[] fileToImport = GetImportFile(CompanyId.Value);

            if (EnableEncryptedImport)
            {
                string encFilePath = Path.Combine($@"E:\Encryption", $"{_fileNameTokenizer.Format(FileNameFormat)}{fileExtension}");
                string decFilePath = Path.Combine($@"E:\Encryption", $"{_fileNameTokenizer.Format(FileNameFormat)}{EffectiveRules.GetAttribute("fileextension")}");
                char[] passPhrase = "5bf8e1bf6cb33ed8".ToCharArray();
                File.WriteAllBytes(encFilePath, fileToImport);
                PGP pgp = new PGP();
                pgp.DecryptFile(encFilePath, @"E:\Encryption\NextepPrivateKey.asc", passPhrase, decFilePath);
                fileToImport = File.ReadAllBytes(decFilePath);

                if (File.Exists(encFilePath))
                {
                    File.Delete(encFilePath);
                }
                if (File.Exists(decFilePath))
                {
                    File.Delete(decFilePath);
                }
            }

            if (fileToImport != null)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Successfully located and parsed file: {0}", fileName));
                byte[] csvFileToImport = new byte[0];
                XmlDocument rules = new XmlDocument();
                string fileFormat = GetFileFormat(CompanyCode);
                bool containsHeader = false;
                string delimiter = ",";
                char delimiterToPass = ',';
                SourceFileType sourceFileType = SourceFileType.CSV;

                //Change filetype to tab delimited instead of CSV

                switch (EffectiveRules.GetAttribute("type"))
                {
                    case "delimited":
                        delimiter = string.IsNullOrEmpty(EffectiveRules.GetAttribute("altdelimiter")) ? EffectiveRules.GetAttribute("delimiter") : EffectiveRules.GetAttribute("altdelimiter");

                        containsHeader = Convert.ToBoolean(EffectiveRules.GetAttribute("containsheader"));
                        try
                        {
                            DataTable importDt = fileToImport.DelimitedFileToDataTable(EffectiveRules, containsHeader, true);

                            //alter FORMAT xml to force the header and skip totals, this is needed for the standard import to work
                            XmlDocument newFormatDoc = new XmlDocument();
                            newFormatDoc.LoadXml(EffectiveRules.OuterXml);
                            newFormatDoc.DocumentElement.SetAttribute("includetotals", "false");
                            newFormatDoc.DocumentElement.SetAttribute("containsheader", "true");

                            csvFileToImport = importDt.DataTableToDelimitedFile(delimiter, newFormatDoc.DocumentElement, true, true);
                        }
                        catch (Exception ex)
                        {
                            Logger.Publish(ex);
                            result.NotificationErrors.Add("Error in parsing file based on rules provided");
                        }

                        break;
                    case "fixed":
                        containsHeader = Convert.ToBoolean(EffectiveRules.GetAttribute("containsheader"));
                        try
                        {
                            csvFileToImport = fileToImport.FixedWidthToDataTable(EffectiveRules, true).DataTableToDelimitedFile(",", null, true, false);
                        }
                        catch (Exception ex)
                        {
                            Logger.Publish(ex);
                            result.NotificationErrors.Add("Error in parsing file based on rules provided");
                        }

                        break;
                }



                //save file to temp directory, and pass filename to GuestAccountImport.ProcessImport(tempFileName) method
                //string fileFormat = GetFileFormat(Company.GetCompany(CompanyId.ToString()).CompanyIdentifier);
                if (csvFileToImport.Length > 0)
                {
                    result.FileSize = fileToImport.Length;
                    result.ActivityType = (int)FileActionType;

                    NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, "importing guest accounts from file: " + fileName);

                    string tempFileName = Common.Utilities.WebFilePathUtility.GetTempFileName(Guid.NewGuid().ToString(), fileName, false); //would usually use SessionID instead of GUID.  However, Session cannot be gauranteed because this method can be invoked by a non web-request
                    File.WriteAllBytes(tempFileName, csvFileToImport);
                    NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, $"Import file created - {csvFileToImport.Length} bytes");
                    NEXTEP.Gateway.Common.API.Logger.Publish(
                        Log.LogLevel.Informational, 
                        $"ProcessImport parameters - tempFileName:{tempFileName}, companyCode:{CompanyCode}, currentLocationId:{GetLocationId(GuestAccountLocalTypeAutomationSettingsId, CompanyCode).Value.ToString()}, createLocal:{true.ToString()}, createLogin:{true.ToString()}, sourceFileType:{SourceFileType.CSV.ToString()}, guestAccountLocalType:{GuestAccountLocalType.LocalTypeId}");

                    bool? hasUsernameField = EffectiveRules?.SelectSingleNode("./FIELD[@destination='username']") != null;
                    bool? hasPasswordField = EffectiveRules?.SelectSingleNode("./FIELD[@destination='password']") != null;

                    switch (delimiter)
                    {
                        case ",":
                            sourceFileType = SourceFileType.CSV;
                            break;
                        case "\t":
                            sourceFileType = SourceFileType.Tab;
                            break;
                        case "|":
                            sourceFileType = SourceFileType.Delimited;
                            delimiterToPass = delimiter[0];
                            break;
                        default:
                            sourceFileType = SourceFileType.Delimited;
                            delimiterToPass = delimiter[0];
                            break;
                    }

                    bool createLogin = hasUsernameField.HasValue && hasUsernameField.Value && hasPasswordField.HasValue && hasPasswordField.Value;//requires username & password fields to be able to process a login account.

                    //Optional rule that can be added to create logins. It does require at least and email.
                    if (!createLogin)
                    {
                        createLogin = EffectiveRules?.GetAttribute("createlogin")?.ToLower() == "true";
                    }
                    
                    string path = Path.Combine(HostingEnvironment.MapPath("~"), "guestaccount-fields.xml");
                    GuestAccountLocalTypeImportResult import = GuestAccountLocalType.ProcessImport(
                        tempFileName,
                        CompanyCode,
                        GetLocationId(GuestAccountLocalTypeAutomationSettingsId, CompanyCode).Value.ToString(),
                        true,
                        createLogin,
                        sourceFileType,
                        path,
                        new List<GuestAccountLocalType>() { GuestAccountLocalType },
                        currentUser,
                        delimiterToPass,
                        quotedColumns);

                    result.UpdatedGuestAccounLocalIds.AddRange(import.GuestAccountLocalIDsUpdated);
                    result.SuccessCount = result.UpdatedGuestAccounLocalIds.Count;
                }
            }
            else
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Unable to locate file for manual guest account import: {0}", fileName));
                result.NotificationErrors.Add($"File '{result.FileName}' unable to be found");
            }

            return result;
        }

        private byte[] GetVoucherImportFile(string fileName)
        {
            if (FtpType == FTPType.SFTP)
            {
                return SFTPUtility.DownloadFile(FTPPath, FTPUserName, FTPPassword, fileName);
            }
            else
            {
                return Ftp.DownloadFTPFile(FTPPath, fileName, FTPUserName, FTPPassword, (FtpType == FTPType.FTPS));
            }
        }

        public GuestAccountLocalTypeLocationJobResult VoucherImportFile(Guid companyId, API.Users currentUser)
        {
            GuestAccountLocalTypeLocationJobResult result = new GuestAccountLocalTypeLocationJobResult(GuestAccountLocalTypeLocationId.Value);
            //get file from ftp server which is configured
            CompanyId = companyId;
            InitializeTokenizer(companyId);
            CompanyCode = Company.GetCompany(CompanyId.ToString()).CompanyIdentifier;
            string fileName = string.Format("{0}.{1}", _fileNameTokenizer.Format(FileNameFormat), FileFormat);
            Logger.Publish(Log.LogLevel.Informational, string.Format("Attempting to locate VouherImportFile: {0}", fileName));
            result.FileName = fileName;
            byte[] fileToImport = GetVoucherImportFile(fileName);

            if (fileToImport != null && fileToImport.Length > 0)
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Successfully located and parsed file: {0}", fileName));
                string delimiter = FileFormat == "csv" ? "," : "\t";
                SourceFileType sourceFileType = FileFormat == "csv" ? SourceFileType.CSV : SourceFileType.Tab;

                result.FileSize = fileToImport.Length;
                result.ActivityType = (int)FileActionType;

                NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, "importing guest accounts from file: " + fileName);

                string tempFileName = Common.Utilities.WebFilePathUtility.GetTempFileName(Guid.NewGuid().ToString(), fileName, false); //would usually use SessionID instead of GUID.  However, Session cannot be gauranteed because this method can be invoked by a non web-request
                File.WriteAllBytes(tempFileName, fileToImport);
                NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, $"Import file created - {fileToImport.Length} bytes");
                NEXTEP.Gateway.Common.API.Logger.Publish(
                    Log.LogLevel.Informational,
                    $"ProcessImport parameters - tempFileName:{tempFileName}, companyCode:{CompanyCode}, currentLocationId:{GetLocationId(GuestAccountLocalTypeAutomationSettingsId, CompanyCode).Value.ToString()}, createLocal:{true.ToString()}, createLogin:{true.ToString()}, sourceFileType:{SourceFileType.CSV.ToString()}, guestAccountLocalType:{GuestAccountLocalType.LocalTypeId}");

                string path = Path.Combine(HostingEnvironment.MapPath("~"), "voucher-fields.xml");

                GuestAccountLocalVoucherImportResult import = GuestAccountLocalVoucher.ProcessImport(
                    tempFileName, 
                    CompanyCode, 
                    GetLocationId(GuestAccountLocalTypeAutomationSettingsId, CompanyCode).Value.ToString(), 
                    GuestAccountLocalType.LocalTypeId, 
                    sourceFileType, 
                    path,
                    GuestAccountLocalType, 
                    currentUser, 
                    delimiter[0], 
                    true, 
                    false
                );

                result.SuccessCount = import.SuccessCount;
            }
            else
            {
                Logger.Publish(Log.LogLevel.Informational, string.Format("Unable to locate file for manual voucher import: {0}", fileName));
                result.NotificationErrors.Add($"File '{result.FileName}' unable to be found");
            }

            return result;
        }
        #endregion Import/Export Methods

        #region Automation Helper Methods
        internal string GetCompanyName(Guid companyId)
        {
            Guid locationId = GetLocationId(GuestAccountLocalTypeAutomationSettingsId, Company.GetCompany(companyId.ToString()).CompanyIdentifier).Value;
            Locations location = Locations.GetLocation(locationId.ToString());
            return location.Company.Name;
        }

        internal string GetLocationName(Guid companyId)
        {
            Guid locationId = GetLocationId(GuestAccountLocalTypeAutomationSettingsId, Company.GetCompany(companyId.ToString()).CompanyIdentifier).Value;
            Locations location = Locations.GetLocation(locationId.ToString());
            return location.Name;
        }

        private string GetFileFormat(string companyCode)
        {
            string format = string.Empty;
            if (FileFormat != null)
            {
                return FileFormat;
            }
            else
            {
                int localTypeId = GuestAccountLocalTypeLocation.Get(GuestAccountLocalTypeLocationId.Value, companyCode).LocalTypeId;
                switch (FileActionType)
                {
                    case GuestAccounts.FileActionType.Import:
                        format = GuestAccountLocalType.GetById(companyCode, localTypeId).ImportFormat;
                        break;
                    case GuestAccounts.FileActionType.Export:
                        format = GuestAccountLocalType.GetById(companyCode, localTypeId).ExportFormat;
                        break;
                }
            }

            return format;
        }

        private void InitializeTokenizer(Guid companyId)
        {
            _fileNameTokenizer = new CustomFileNameTokenizer();
            _fileNameTokenizer.ShortDateDMY = DateTime.Now.ToString("d-M-yy");
            _fileNameTokenizer.ShortDateMDY = DateTime.Now.ToString("M-d-yy");
            _fileNameTokenizer.ShortDateYMD = DateTime.Now.ToString("yy-M-d");
            _fileNameTokenizer.LongDateDMY = DateTime.Now.ToString("dd-MM-yyyy");
            _fileNameTokenizer.LongDateMDY = DateTime.Now.ToString("MM-dd-yyyy");
            _fileNameTokenizer.LongDateYMD = DateTime.Now.ToString("yyyy-MM-dd");
            _fileNameTokenizer.LocationName = GetLocationName(companyId);
            _fileNameTokenizer.CompanyName = GetCompanyName(companyId);
        }


        public string GetImportExportFormatOverride(string companyCode, int guestAccountLocalTypeLocationId, FileActionType fileActionType)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            string format = null;
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@GuestAccountLocalTypeLocationId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalTypeLocationId;
                prm[1] = new SqlParameter("@AutomationType", SqlDbType.Int);
                prm[1].Value = (int)fileActionType;

                object ret = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeAutomationSetting_GetExportImportFormat", prm);

                if(ret != System.DBNull.Value)
                {
                    format = (string)ret;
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

            return format;
        }
        #endregion Automation Helper Methods
    }
}
