using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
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
    public class GuestAccountLocalTypeScheduleSetting
    {
        private CustomFileNameTokenizer _fileNameTokenizer;
        public int? GuestAccountLocalTypeScheduleSettingId { get; set; }
        public string ScheduleName { get; set; }
        public int ScheduleType { get; set; }
        public GuestAccountLocalUsageType GuestAccountLocalTypeUsageType { get; set; }
        public int GuestAccountLocalTypeFileRulesId { get; set; }
        public string FileRulesFormatName { get; set; }
        public FileActionType FileActionType { get; set; }
        public Guid? CompanyId { get; set; }
        public string CompanyCode { get; set; }
        public string FTPPath { get; set; }
        public string FTPUserName { get; set; }
        public string FTPPassword { get; set; }
        public string FTPFileNameFormat { get; set; }
        public FTPType FtpType { get; set; }
        public DateTime? InsertDate { get; set; }
        public int? ScheduleJobId { get; set; }
        public bool IsScheduleEnabled { get; set; }
        public Schedule Schedule { get; set; }
        public bool NotifySupport { get; set; }
        public string ThirdPartySupport { get; set; }
        private IEnumerable<GuestAccountLocalTypeScheduleAttribute> _attributes { get; set; }
        public IEnumerable<GuestAccountLocalTypeScheduleAttribute> Attributes
        {
            get
            {
                if (_attributes == null
                    && CompanyCode != null)
                {
                    _attributes = GetAttributes(CompanyCode);
                }

                if (_attributes != null)
                {
                    return _attributes;
                }

                return Enumerable.Empty<GuestAccountLocalTypeScheduleAttribute>();
            }
        }

        public GuestAccountLocalTypeScheduleAttribute GetAttribute(string attributeName, IEnumerable<GuestAccountLocalTypeScheduleAttribute> overrideAttributes = null)
        {
            GuestAccountLocalTypeScheduleAttribute returnAttribute = null;
            if (overrideAttributes != null)
            {
                returnAttribute = overrideAttributes.FirstOrDefault(x => x.AttributeName == attributeName);
            }
            if (returnAttribute == null)
            {
                returnAttribute = Attributes.FirstOrDefault(x => x.AttributeName == attributeName);
            }
            return returnAttribute;
        }

        public List<GuestAccountLocalType> _linkedGuestAccountLocalTypes { get; set; }
        public List<GuestAccountLocalType> LinkedGuestAccountLocalTypes
        {
            get
            {
                if (_linkedGuestAccountLocalTypes == null
                    && GuestAccountLocalTypeScheduleSettingId != 0)
                {
                    _linkedGuestAccountLocalTypes = GetLinkedGuestAccountTypes(CompanyCode);
                }

                if (_linkedGuestAccountLocalTypes != null)
                {
                    return _linkedGuestAccountLocalTypes;
                }

                return new List<GuestAccountLocalType>();
            }
        }
        public List<GuestAccountLocalTypeScheduleLocation> GuestAccountLocalTypeScheduleLocations { get; set; }

        public XmlDocument Rules { get; set; }
        public XmlElement EffectiveRules
        {
            get
            {
                if (Rules == null
                    && GuestAccountLocalTypeFileRulesId != 0)
                {
                    Rules = GuestAccountLocalTypeFileRule.GetRulesById(CompanyCode, GuestAccountLocalTypeFileRulesId).RulesXml;
                }

                if (Rules != null)
                {
                    if (!string.IsNullOrEmpty(FileRulesFormatName))
                    {
                        XmlElement ruleFormat = Rules.SelectSingleNode($"./RULES/FORMAT[@name='{FileRulesFormatName}']") as XmlElement;
                        if (ruleFormat != null)
                        {
                            return ruleFormat;
                        }
                    }
                }

                return null;
            }
        }

        internal static IEnumerable<GuestAccountLocalTypeScheduleSetting> GetByScheduleJobId(int scheduleJobId, string companyCode)
        {
            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@ScheduleJobId", scheduleJobId);

                IEnumerable<GuestAccountLocalTypeScheduleSetting> scheduledJobs = myTransactionDB.Query<GuestAccountLocalTypeScheduleSetting>("GuestAccountLocalTypeScheduleSetting_GetByScheduleJobId", parameters, commandType: CommandType.StoredProcedure);
                foreach (GuestAccountLocalTypeScheduleSetting setting in scheduledJobs)
                {
                    if (setting.ScheduleJobId.HasValue)
                    {
                        setting.Schedule = Schedule.Get(setting.ScheduleJobId.Value);
                    }
                }

                return scheduledJobs;
            }
        }

        public GuestAccountLocalTypeScheduleSetting(int? guestAccountLocalTypeScheduleSettingId, string scheduleJobId = "", string companyCode = "")
        {
            GuestAccountLocalTypeScheduleSettingId = guestAccountLocalTypeScheduleSettingId;
            ScheduleJobId = string.IsNullOrEmpty(scheduleJobId) ? null : (int?)Convert.ToInt32(scheduleJobId);
            CompanyCode = companyCode;
        }

        public GuestAccountLocalTypeScheduleSetting()
        {

        }

        /// <summary>
        /// Initialization method used by Dapper.  
        /// This constructor must match the stored procs result for: 
        /// GuestAccountLocalTypeScheduleSetting_GetByScheduleJobId 
        /// </summary>
        public GuestAccountLocalTypeScheduleSetting(
            int guestAccountLocalTypeScheduleSettingId,
            string scheduleName,
            int scheduleType,
            int guestAccountLocalUsageType,
            int guestAccountLocalTypeFileRulesId,
            string fileRulesFormatName,
            string ftpPath,
            string ftpUsername,
            string ftpPassword,
            string filenameFormat,
            DateTime insertdate,
            int scheduleJobId,
            int ftpType,
            bool isScheduleEnabled,
            string rulesXml,
            bool notifySupport,
            string thirdPartySupport)
        {
            GuestAccountLocalTypeScheduleSettingId = guestAccountLocalTypeScheduleSettingId;
            ScheduleName = scheduleName;
            ScheduleType = scheduleType;
            GuestAccountLocalTypeUsageType = (GuestAccountLocalUsageType)guestAccountLocalUsageType;
            FileActionType = (FileActionType)scheduleType;
            GuestAccountLocalTypeFileRulesId = guestAccountLocalTypeFileRulesId;
            FileRulesFormatName = fileRulesFormatName;
            FTPPath = ftpPath;
            FTPUserName = ftpUsername;
            FTPPassword = ftpPassword;
            FTPFileNameFormat = filenameFormat;
            InsertDate = insertdate;
            ScheduleJobId = scheduleJobId;
            FtpType = (FTPType)ftpType;
            IsScheduleEnabled = isScheduleEnabled;
            XmlDocument rulesDoc = new XmlDocument();
            rulesDoc.LoadXml(rulesXml);
            Rules = rulesDoc;
            NotifySupport = notifySupport;
            ThirdPartySupport = thirdPartySupport;
        }

        public static GuestAccountLocalTypeScheduleSetting Get(string companyCode, int guestAccountLocalTypeScheduleSettingId)
        {
            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@GuestAccountLocalTypeScheduleSettingId", guestAccountLocalTypeScheduleSettingId);

                GuestAccountLocalTypeScheduleSetting result = myTransactionDB.QueryFirstOrDefault<GuestAccountLocalTypeScheduleSetting>("GuestAccountLocalTypeScheduleSetting_Get", parameters, commandType: CommandType.StoredProcedure);
                result.CompanyCode = companyCode;
                return result;
            }
        }

        public static GuestAccountLocalTypeScheduleSetting GetByLocationGuid(Guid companyGuid)
        {
            Company company = Company.GetCompany(companyGuid.ToString());
            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(company.CompanyIdentifier))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@LocationGuid", companyGuid);
                return myTransactionDB.QueryFirstOrDefault<GuestAccountLocalTypeScheduleSetting>("GuestAccountLocalTypeScheduleSetting_GetByLocationGuid", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public bool Save(string companyCode)
        {
            bool success = false;

            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                    parameters.Add("@ScheduleName", ScheduleName);
                    parameters.Add("@ScheduleType", ScheduleType);
                    parameters.Add("@GuestAccountLocalTypeFileRulesId", GuestAccountLocalTypeFileRulesId);
                    parameters.Add("@FileRulesFormatName", FileRulesFormatName);
                    parameters.Add("@FileActionType", FileActionType);
                    parameters.Add("@FtpPath", FTPPath);
                    parameters.Add("@FtpUserName", FTPUserName);
                    parameters.Add("@FtpPassword", FTPPassword);
                    parameters.Add("@FtpFileNameFormat", FTPFileNameFormat);
                    parameters.Add("@FtpType", FtpType);
                    parameters.Add("@LastChangedUserId", Users.GetCurrentLoggedInUserId());
                    parameters.Add("@IsScheduleEnabled", IsScheduleEnabled);
                    parameters.Add("@NotifySupport", NotifySupport);
                    parameters.Add("@ThirdPartySupport", ThirdPartySupport);
                    parameters.Add("@Attributes", GuestAccountLocalTypeScheduleAttribute.ConvertStructuredTable(Attributes).AsTableValuedParameter("dbo.GuestAccountLocalTypeScheduleAttributeType"));

                    myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeScheduleSetting_Create", parameters, commandType: CommandType.StoredProcedure);

                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return success;
        }

        public static bool Delete(string companyCode, int guestAccountLocalTypeScheduleSettingId)
        {
            bool success = false;

            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@GuestAccountLocalTypeScheduleSettingId", guestAccountLocalTypeScheduleSettingId);

                    myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeScheduleSetting_Delete", parameters, commandType: CommandType.StoredProcedure);

                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return success;
        }

        #region Schedule Methods

        public virtual int? SaveSchedule(Schedule schedule, string companyCode, bool enableSchedule)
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

                        parameters.Add("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                        parameters.Add("@ScheduleJobId", ScheduleJobId);
                        parameters.Add("@IsScheduleEnabled", enableSchedule);

                        myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeScheduleSettings_UpdateSchedule", parameters, commandType: CommandType.StoredProcedure);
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
                        parameters.Add("@JobType", (int)JobType.GuestAccountLocalTypeSchedule);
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
                    using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
                    {
                        try
                        {
                            DynamicParameters parameters = new DynamicParameters();

                            parameters.Add("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                            parameters.Add("@ScheduleJobId", ScheduleJobId);
                            parameters.Add("@IsScheduleEnabled", enableSchedule);

                            myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeScheduleSettings_UpdateSchedule", parameters, commandType: CommandType.StoredProcedure);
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
            if (GuestAccountLocalTypeScheduleSettingId.HasValue && ScheduleJobId.HasValue)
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

                        parameters.Add("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                        parameters.Add("@ScheduleJobId", null);

                        myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeScheduleSettings_UpdateSchedule", parameters, commandType: CommandType.StoredProcedure);
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                }
            }
        }

        #endregion Schedule Methods

        #region Guest Account Local Type Attribute Methods
        public IEnumerable<GuestAccountLocalTypeScheduleAttribute> GetAttributes(string companyCode)
        {
            IEnumerable<GuestAccountLocalTypeScheduleAttribute> attributes = null;
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                    attributes = conn.Query<GuestAccountLocalTypeScheduleAttribute>("GuestAccountLocalTypeScheduleSetting_GetAttributes", parameters, commandType: CommandType.StoredProcedure);

                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }

            return attributes;
        }

        public void SetAttribute(
            string attributeName,
            bool? attributeBoolean,
            DateTime? attributeDate,
            int? attributeInt,
            string attributeString)
        {
            GuestAccountLocalTypeScheduleAttribute attribute = GetAttribute(attributeName);
            if (attribute == null)
            {
                attribute = new GuestAccountLocalTypeScheduleAttribute()
                {
                    AttributeName = attributeName,
                    GuestAccountLocalTypeScheduleSettingId = (int)GuestAccountLocalTypeScheduleSettingId
                };
                _attributes = Attributes.Concat(new[] { attribute });
            }
            attribute.SetValues(
                attributeBoolean,
                attributeDate,
                attributeInt,
                attributeString);
        }
        #endregion Guest Account Local Type Link Methods

        #region Guest Account Local Type Link Methods

        public static DataSet GetLinks(string companyCode, int guestAccountLocalTypeScheduleSettingId)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeSchedule_GetLinks", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeScheduleSettingId", guestAccountLocalTypeScheduleSettingId);
                    da.Fill(ds);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }

            return ds;
        }

        public DataSet GetLinks(string companyCode)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeScheduleSetting_GetLinks", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                    da.Fill(ds);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }

            return ds;
        }

        public List<GuestAccountLocalType> GetLinkedGuestAccountTypes(string companyCode)
        {
            List<GuestAccountLocalType> guestAccountTypes = new List<GuestAccountLocalType>();
            DataSet ds = new DataSet();
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                    guestAccountTypes = (List<GuestAccountLocalType>)(conn.Query<GuestAccountLocalType>("GuestAccountLocalTypeScheduleSetting_GetLinkedGuestAccountLocalTypes", parameters, commandType: CommandType.StoredProcedure));

                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }

            return guestAccountTypes;
        }

        public bool RemoveLink(string companyCode, int guestAccountLocalTypeScheduleLinkId)
        {
            bool success = false;
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeScheduleLink_Delete", conn))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeScheduleLinkId", guestAccountLocalTypeScheduleLinkId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }
            return success;
        }

        // Create a link to a ScheduleSetting, creates a blank ScheduleSetting if needed
        public static bool CreateLink(string companyCode, int localTypeId, int fileActionType, string computedValue)
        {
            bool success = false;
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeScheduleSettingLink_Create", conn))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeId", localTypeId);
                    cmd.Parameters.AddWithValue("@FileActionType", fileActionType);
                    cmd.Parameters.AddWithValue("@ComputedValue", computedValue);
                    cmd.Parameters.AddWithValue("@LastChangedUserId", Users.GetCurrentLoggedInUserId());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }
            return success;
        }

        public bool SaveLink(string companyCode, int guestAccountLocalTypeScheduleLinkId, int guestAccountLocalTypeId, string computedValue)
        {
            bool success = false;
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeScheduleLink_Create", conn))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeScheduleLinkId",
                        guestAccountLocalTypeScheduleLinkId != 0 ?
                        (object)guestAccountLocalTypeScheduleLinkId :
                        DBNull.Value);
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeId", guestAccountLocalTypeId);
                    cmd.Parameters.AddWithValue("@ComputedValue", computedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }
            return success;
        }
        #endregion Guest Account Local Type Link Methods

        #region Location/Revenue Center Methods

        public DataSet GetAllowedLocations(string companyCode)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeScheduleSetting_GetAllowedLocations", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                    da.Fill(ds);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }

            return ds;
        }

        public static DataSet GetLocations(string companyCode, int guestAccountLocalTypeScheduleSettingId)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeSchedule_GetLocations", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeScheduleSettingId", guestAccountLocalTypeScheduleSettingId);
                    da.Fill(ds);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }

            return ds;
        }

        public DataSet GetLocations(string companyCode)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeScheduleSetting_GetLocations", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                    da.Fill(ds);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }

            return ds;
        }

        public bool RemoveLocation(string companyCode, int guestAccountLocalTypeScheduleLocationId)
        {
            bool success = false;
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeScheduleLocation_Delete", conn))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeScheduleLocationId", guestAccountLocalTypeScheduleLocationId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }
            return success;
        }

        public bool AddLocation(string companyCode, Guid locationId, string computedValue)
        {
            bool success = false;
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeScheduleLocation_Create", conn))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                    cmd.Parameters.AddWithValue("@LocationId", locationId);
                    cmd.Parameters.AddWithValue("@ComputedValue", computedValue);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }
            return success;
        }

        public bool UpdateLocation(string companyCode, int guestAccountLocalTypeScheduleLocationId, string computedValue)
        {
            bool success = false;
            using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeScheduleLocation_Update", conn))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GuestAccountLocalTypeScheduleLocationId", guestAccountLocalTypeScheduleLocationId);
                    cmd.Parameters.AddWithValue("@ComputedValue", computedValue);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                finally
                {
                    conn.Close();
                }
            }
            return success;
        }

        #endregion Location/Revenue Center Methods

        #region Import/Export Methods

        public GuestAccountLocalTypeScheduleJobResult ExportFile(Guid companyId, DateTime? startDate, DateTime? endDate, IEnumerable<GuestAccountLocalTypeScheduleAttribute> manualRunAttributes = null)
        {
            GuestAccountLocalTypeScheduleJobResult result = new GuestAccountLocalTypeScheduleJobResult(GuestAccountLocalTypeScheduleSettingId.Value);
            result.ActivityType = (int)FileActionType;
            CompanyId = companyId;
            CompanyCode = Company.GetCompany(CompanyId.ToString()).CompanyIdentifier;

            InitializeTokenizer(companyId);
            if (EffectiveRules != null)
            {
                Logger.Publish(Log.LogLevel.Debug, "Effective XML Rules Found for Export");
                if (!startDate.HasValue)
                {
                    if (Schedule != null)
                    {
                        Logger.Publish(Log.LogLevel.Informational, GuestAccountLocalTypeScheduleSettingId.Value.ToString() + ": Schedule exists.  Locating the previous cycle start time");
                        // Pass in DateTime Now to determine what is past and what is future.
                        startDate = Schedule.PreviousCycleDateTime(DateTime.Now);
                    }
                    else
                    {
                        //startDate = System.DateTime.MinValue;
                        Logger.Publish(Log.LogLevel.Informational, GuestAccountLocalTypeScheduleSettingId.Value.ToString() + ": Previous Start Time does not exist. Set start time to 1/1/1900");
                        startDate = new DateTime(1900, 1, 1);
                    }
                }

                if (!endDate.HasValue)
                {
                    endDate = DateTime.Now;
                }

                DataTable exportData = GetExportData(CompanyCode, startDate.Value, endDate.Value, manualRunAttributes);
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

                    string fileName = string.Format("{0}{1}", _fileNameTokenizer.Format(FTPFileNameFormat), GetFileExtension(EffectiveRules));
                    result.FileName = fileName;
                    result.FileSize = fileToExport.Length;
                    Logger.Publish(Log.LogLevel.Informational, GuestAccountLocalTypeScheduleSettingId.Value.ToString() + ":Attempting to open memory stream for file: " + fileName);

                    using (MemoryStream ms = new MemoryStream(fileToExport))
                    {
                        Logger.Publish(Log.LogLevel.Informational, GuestAccountLocalTypeScheduleSettingId.Value.ToString() + ":Attempting to transfer file to FTP Site: " + FTPPath + ", file: " + fileName);
                        if (FtpType == FTPType.SFTP)
                        {
                            SFTPUtility.UploadFile(FTPPath, FTPUserName, FTPPassword, ms, fileName);
                        }
                        else
                        {
                            bool isSecure = (this.FtpType == FTPType.FTPS);
                            bool stripPort = FTPPath.Contains(":990") && isSecure;
                            Ftp.UploadFile(FTPPath, FTPUserName, FTPPassword, isSecure, ms, string.Empty, fileName, out response, stripPort);
                        }
                        Logger.Publish(Log.LogLevel.Informational, GuestAccountLocalTypeScheduleSettingId.Value.ToString() + ": File Successfully transferred to FTP Site");
                    }

                    // try to grab the value from override, otherwise use the one saved                    
                    GuestAccountLocalTypeScheduleAttribute ResetInclining = GetAttribute(GuestAccountLocalTypeScheduleAttribute.ResetInclining, manualRunAttributes);
                    if (ResetInclining != null
                        && ResetInclining.AttributeBoolean == true)
                    {
                        Logger.Publish(Log.LogLevel.Informational, GuestAccountLocalTypeScheduleSettingId.Value.ToString() + ": Attempting to Reset Inclining Balances");
                        ResetIncliningBalance(Company.GetCompany(CompanyId.ToString()).CompanyIdentifier);
                    }
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, GuestAccountLocalTypeScheduleSettingId.Value.ToString() + ": No Data found for export");
                    result.NotificationErrors.Add("No Data Available");
                }
            }
            else
            {
                result.NotificationErrors.Add("Custom Format not selected.");
            }

            NotifySupportOnFailedImportExport(CompanyId.ToString(), result.NotificationErrors, GuestAccountLocalTypeScheduleSettingId.Value);

            return result;
        }

        protected void ResetIncliningBalance(string companyCode)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = null;
                prm[1] = new SqlParameter("@GuestAccountLocalTypeId", SqlDbType.Int);
                prm[2] = new SqlParameter("@Notes", SqlDbType.VarChar, 512);
                prm[2].Value = "Automated Inclining Reset";

                foreach (GuestAccountLocalType guestAccountLocalType in LinkedGuestAccountLocalTypes)
                {
                    if (guestAccountLocalType.UsageType == GuestAccountLocalUsageType.IncliningBalance)
                    {
                        prm[1].Value = guestAccountLocalType.LocalTypeId;
                        SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_ResetIncliningBalance", prm);
                        Logger.Publish(Log.LogLevel.Informational , string.Format("Inclining Balances Successfully reset at {0}", DateTime.Now.ToString()));
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public DataTable GetExportData(string companyCode, DateTime startDate, DateTime endDate, IEnumerable<GuestAccountLocalTypeScheduleAttribute> manualRunAttributes = null)
        {
            DataTable dt = new DataTable();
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
                using (SqlConnection conn = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
                using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeSchedule_ExportTransactions", conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    cmd.CommandTimeout = 1200;
                    DataTable manualRunAttributesTable = null;
                    if (manualRunAttributes != null
                        && manualRunAttributes.Count() > 0)
                    {
                        manualRunAttributesTable = GuestAccountLocalTypeScheduleAttribute.ConvertStructuredTable(manualRunAttributes);
                    }

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(new[] {
                        new SqlParameter("@GuestAccountLocalTypeScheduleSettingId", SqlDbType.Int)
                            { Value = GuestAccountLocalTypeScheduleSettingId },
                        new SqlParameter("@StartDateTime", SqlDbType.DateTime)
                            { Value = startDate },
                        new SqlParameter("@EndDateTime", SqlDbType.DateTime)
                            {Value = endDate },
                        new SqlParameter("@Filter", SqlDbType.VarChar)
                            { Value = filter },
                        new SqlParameter("@IncludeAllAccounts", SqlDbType.Bit)
                            { Value = false },
                        new SqlParameter("@ActivityTypes", SqlDbType.VarChar, 1000)
                            { Value = "" },
                        new SqlParameter("@OverrideAttributes", SqlDbType.Structured)
                            { Value = manualRunAttributesTable }
                    });

                    if (EffectiveRules != null)
                    {
                        cmd.Parameters["@IncludeAllAccounts"].Value = (formatXml.GetAttribute("includeallaccounts").ToLower() == "true");
                        cmd.Parameters["@ActivityTypes"].Value = formatXml.GetAttribute("activitytypes");
                    }

                    int nanAttributes = (manualRunAttributesTable != null) ? manualRunAttributesTable.Rows.Count : 0;
                    Logger.Publish(Log.LogLevel.Informational, $"{GuestAccountLocalTypeScheduleSettingId}: Pulling Export Data. Dates:" +
                                        $"{startDate.ToString()} and {endDate.ToString()}. Filter: {filter}, IncludeAllAccounts: { cmd.Parameters["@IncludeAllAccounts"].Value}, Activity: {cmd.Parameters["@ActivityTypes"].Value}. manual attributes: {nanAttributes}");

                    da.Fill(dt);
                    Logger.Publish(Log.LogLevel.Informational, $"{GuestAccountLocalTypeScheduleSettingId}: data returned {dt.Rows.Count} rows");

                    // if frequency values exist and weren't overwritten, update them to their new values
                    if (Attributes.Any(x => x.AttributeName.StartsWith(GuestAccountLocalTypeScheduleAttribute.FrequencyStartsWith))
                        && manualRunAttributes == null)
                    {
                        DateTime dateTime = DateTime.Now;

                        GuestAccountLocalTypeScheduleAttribute weeklyAttribute = Attributes.FirstOrDefault(x => x.AttributeName == GuestAccountLocalTypeScheduleAttribute.FrequencyWeekly);
                        if (weeklyAttribute != null
                            && weeklyAttribute.AttributeBoolean == true
                            && weeklyAttribute.AttributeDateTime < dateTime)
                        {
                            weeklyAttribute.AttributeDateTime = ((DateTime)weeklyAttribute.AttributeDateTime).AddDays(7);
                            weeklyAttribute.Save(CompanyCode);
                        }

                        GuestAccountLocalTypeScheduleAttribute biweeklyAttribute = Attributes.FirstOrDefault(x => x.AttributeName == GuestAccountLocalTypeScheduleAttribute.FrequencyBiWeekly);
                        if (biweeklyAttribute != null
                            && biweeklyAttribute.AttributeBoolean == true
                            && biweeklyAttribute.AttributeDateTime < dateTime)
                        {
                            biweeklyAttribute.AttributeDateTime = ((DateTime)biweeklyAttribute.AttributeDateTime).AddDays(14);
                            biweeklyAttribute.Save(CompanyCode);
                        }

                        GuestAccountLocalTypeScheduleAttribute monthlyAttribute = Attributes.FirstOrDefault(x => x.AttributeName == GuestAccountLocalTypeScheduleAttribute.FrequencyMonthly);
                        if (monthlyAttribute != null
                            && monthlyAttribute.AttributeBoolean == true
                            && monthlyAttribute.AttributeDateTime < dateTime)
                        {
                            monthlyAttribute.AttributeDateTime = ((DateTime)monthlyAttribute.AttributeDateTime).AddMonths(1);
                            monthlyAttribute.Save(CompanyCode);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return (dt.Rows.Count > 0) ? dt : null;
        }

        protected byte[] GetImportFile(Guid companyId)
        {
            InitializeTokenizer(companyId);
            string fileExtension = GetAttribute(GuestAccountLocalTypeScheduleAttribute.FileEncrypted)?.AttributeBoolean == true ? ".pgp" : GetFileExtension(EffectiveRules);
            string fileName = string.Format("{0}{1}", _fileNameTokenizer.Format(FTPFileNameFormat), fileExtension);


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

        public GuestAccountLocalTypeScheduleJobResult ImportFile(Guid companyId, API.Users currentUser, IEnumerable<GuestAccountLocalTypeScheduleAttribute> overrideAttributes = null)
        {
            GuestAccountLocalTypeScheduleJobResult result = new GuestAccountLocalTypeScheduleJobResult(GuestAccountLocalTypeScheduleSettingId.Value);
            string fileName = string.Empty;
            try
            {
                
                //get file from ftp server which is configured
                CompanyId = companyId;
                InitializeTokenizer(companyId);
                CompanyCode = Company.GetCompany(CompanyId.ToString()).CompanyIdentifier;
                bool fileEncrypted = GetAttribute(GuestAccountLocalTypeScheduleAttribute.FileEncrypted, overrideAttributes)?.AttributeBoolean == true;

                string fileExtension = fileEncrypted ? ".pgp" : EffectiveRules.GetAttribute("fileextension");
                bool quotedColumns = EffectiveRules?.GetAttribute("allowquotedcolumns")?.ToLower() == "true";
                fileName = string.Format("{0}{1}", _fileNameTokenizer.Format(FTPFileNameFormat), fileExtension);
                Logger.Publish(Log.LogLevel.Informational, $"{CompanyCode} - Attempting to locate ImportFile: { fileName}, ecrypted: {fileEncrypted}");
                result.FileName = fileName;
                byte[] fileToImport = GetImportFile(CompanyId.Value);

                if (fileEncrypted)
                {
                    Logger.Publish(Log.LogLevel.Informational, $"{CompanyCode} - decrypting file ImportFile: { fileName}");

                    string encFilePath = Path.Combine($@"{Properties.Settings.Default.EncryptionPath}", $"{_fileNameTokenizer.Format(FTPFileNameFormat)}{fileExtension}");
                    string decFilePath = Path.Combine($@"{Properties.Settings.Default.EncryptionPath}", $"{_fileNameTokenizer.Format(FTPFileNameFormat)}{EffectiveRules.GetAttribute("fileextension")}");
                    char[] passPhrase = "5bf8e1bf6cb33ed8".ToCharArray();
                    File.WriteAllBytes(encFilePath, fileToImport);
                    PGP pgp = new PGP();
                    pgp.DecryptFile(encFilePath, $"{Properties.Settings.Default.EncryptionPath}\\NextepPrivateKey.asc", passPhrase, decFilePath);
                    fileToImport = File.ReadAllBytes(decFilePath);
                    Logger.Publish(Log.LogLevel.Informational, $"{CompanyCode} - decrypting complete for ImportFile: { fileName}");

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
                    Logger.Publish(Log.LogLevel.Informational, string.Format("Successfully located and parsed file: {0}, {1}", fileName, CompanyCode));
                    byte[] csvFileToImport = new byte[0];
                    XmlDocument rules = new XmlDocument();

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
                    if (csvFileToImport.Length > 0)
                    {
                        result.FileSize = fileToImport.Length;
                        result.ActivityType = (int)FileActionType;

                        NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, $"{CompanyCode} - importing guest accounts from file: " + fileName);

                        string guestAccountLocalTypeIds = string.Empty;
                        foreach (GuestAccountLocalType guestAccountLocalType in LinkedGuestAccountLocalTypes)
                        {
                            guestAccountLocalTypeIds += $" {guestAccountLocalType.LocalTypeId},";
                        }

                        string tempFileName = WebFilePathUtility.GetTempFileName(Guid.NewGuid().ToString(), fileName, false); //would usually use SessionID instead of GUID.  However, Session cannot be gauranteed because this method can be invoked by a non web-request
                        File.WriteAllBytes(tempFileName, csvFileToImport);
                        Logger.Publish(Log.LogLevel.Informational, $"ProcessImport -import file created - {csvFileToImport.Length} bytes");
                        Logger.Publish(
                            Log.LogLevel.Informational,
                            $"ProcessImport parameters - tempFileName:{tempFileName}, companyCode:{CompanyCode}, createLocal:{true.ToString()}, createLogin:{true.ToString()}, sourceFileType:{SourceFileType.CSV.ToString()}, guestAccountLocalType:{guestAccountLocalTypeIds}");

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
                            null,
                            true,
                            createLogin,
                            sourceFileType,
                            path,
                            LinkedGuestAccountLocalTypes,
                            currentUser,
                            delimiterToPass,
                            quotedColumns);

                        result.UpdatedGuestAccountLocalIds.AddRange(import.GuestAccountLocalIDsUpdated);

                        Logger.Publish(Log.LogLevel.Informational, $"ProcessImport -{fileName} import completed. accounts imported: {result.UpdatedGuestAccountLocalIds.Count}");

                        // If configured to archive excluded, run it if it did NOT fail
                        // doing conversion of ScheduleType due to FileActionType being 0 for somereason here
                        if (import.GuestAccountLocalIDsUpdated.Count > 0
                            && (FileActionType)ScheduleType == FileActionType.Import
                            && GetAttribute(GuestAccountLocalTypeScheduleAttribute.ArchiveExcluded, overrideAttributes)?.AttributeBoolean == true
                            )
                        {
                            if (import.ImportErrors.Count == 0)
                            {
                                Logger.Publish(Log.LogLevel.Informational, $"ProcessImport -{fileName} start processing auto archive. accounts imported: {result.UpdatedGuestAccountLocalIds.Count}");
                                result.ArchivedGuestAccountLocalIds.AddRange(ArchiveExcludedGuestAccountLocals(CompanyCode, result.UpdatedGuestAccountLocalIds));
                            }
                            else
                            {
                                Logger.Publish(Log.LogLevel.Informational, $"ProcessImport -{fileName} skipping auto archive due to {import.ImportErrors.Count}' import errors");
                                result.NotificationErrors.Add($"Skipping auto archive to do {import.ImportErrors.Count} import errors");
                            }
                        }
                        result.SuccessCount = result.UpdatedGuestAccountLocalIds.Count;
                    }
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, string.Format("Unable to locate file for manual guest account import: {0}", fileName));
                    result.NotificationErrors.Add($"File '{result.FileName}' unable to be found");
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                if (ex?.Message?.ToString() == "No such file"
                    || ex?.Message?.ToString() == "file does not exist")
                {
                    result.NotificationErrors.Add($"File \"{ fileName }\" not found.");
                }
                else
                {
                    result.NotificationErrors.Add("Error Processing File.");
                }

            }

            GuestAccountLocalTypeScheduleSetting.NotifySupportOnFailedImportExport(CompanyId.ToString(), result?.NotificationErrors, GuestAccountLocalTypeScheduleSettingId.Value);

            return result;
        }

        public List<int> ArchiveExcludedGuestAccountLocals(string companyCode, List<int> includedGuestAccountIds)
        {
            int countAccountsArchived = 0;
            List<int> includedGuestAccountTypeIds = new List<int>();
            List<int> archivedGuestAccountIds = new List<int>();
            DataTable dtLocalTypeIds = Database.GetGenericTypeTable();
            DataTable dtGuestAccountLocalIds = Database.GetGenericTypeTable();

            foreach (GuestAccountLocalType guestAccountLocalType in LinkedGuestAccountLocalTypes)
            {
                DataRow dr = dtLocalTypeIds.NewRow();
                includedGuestAccountTypeIds.Add(guestAccountLocalType.LocalTypeId);
                dr["ID"] = guestAccountLocalType.LocalTypeId;
                dtLocalTypeIds.Rows.InsertAt(dr, 0);
            }

            if (includedGuestAccountIds.Count > 0)
            {
                foreach (int guestAccountLocalId in includedGuestAccountIds)
                {
                    DataRow dr = dtGuestAccountLocalIds.NewRow();
                    dr["ID"] = guestAccountLocalId;
                    dtGuestAccountLocalIds.Rows.InsertAt(dr, 0);
                }
            }


            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                try
                {
                    DataSet dsGuestAccounts = new DataSet();
                    using (SqlCommand cmd = new SqlCommand("GuestAccountLocalTypeSchedule_GetExcludedAccountsForArchive", sqlConn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        try
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add(new SqlParameter("@GuestAccountLocalTypeIds", SqlDbType.Structured)
                                { Value = dtLocalTypeIds });
                            cmd.Parameters.Add(new SqlParameter("@GuestAccountLocalIds", SqlDbType.Structured)
                                { Value = dtGuestAccountLocalIds });
                            da.Fill(dsGuestAccounts);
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

                    if (dsGuestAccounts.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in dsGuestAccounts.Tables[0].Rows)
                        {
                            GuestAccountLocal gal = new GuestAccountLocal(dr);
                            archivedGuestAccountIds.Add(gal.GuestAccountLocalId);
                            gal.Status = StatusType.Archived;
                            gal.Save(companyCode, "This account was archived automatically.");
                            countAccountsArchived++;
                        }

                        //if importing under a specific type. Publish the updates down to each of those locations. 
                        foreach (GuestAccountLocalType publishType in LinkedGuestAccountLocalTypes)
                        {
                            List<string> locations = GuestAccountLocalType.GetRelatedLocations(companyCode, publishType.LocalTypeId);
                            foreach (string location in locations)
                            {
                                GuestAccountLocal.PublishAccount(null, location, companyCode);
                            }

                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }

                Logger.Publish(Log.LogLevel.Informational, "Finished checking for accounts to expire for company " + companyCode + ". Published " + countAccountsArchived.ToString() + " accounts.");
            }


            return archivedGuestAccountIds;
        }
        #endregion Import/Export Methods

        #region Automation Helper Methods
        internal string GetCompanyName(Guid companyId)
        {
            return Company.GetCompany(companyId.ToString()).Name;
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
            _fileNameTokenizer.CompanyName = GetCompanyName(companyId);
        }
        #endregion Automation Helper Methods

        public static void NotifySupportOnFailedImportExport(string companyId, List<string> notificationErrors, int guestAccountLocalTypeScheduleSettingId)
        {
            try { 
                if (!string.IsNullOrEmpty(companyId))
                {
                    Company company;
                    if (companyId.Length == 3) // This is to handle if either of these are companyidentifier(NDV) vs companyId(GUID)
                    {
                        company = API.Company.GetCompanyFromCompanyIdentifier(companyId);
                    }
                    else
                    {
                        company = Company.GetCompany(companyId);
                    }

                    GuestAccountLocalTypeScheduleSetting settings = GuestAccountLocalTypeScheduleSetting.Get(company.CompanyIdentifier, guestAccountLocalTypeScheduleSettingId);

                    if (settings != null && settings.NotifySupport && notificationErrors?.Count > 0)
                    {

                        string subject = $"Export Failed for {company?.CompanyIdentifier}";
                        string body = $"An export has failed for company: {company?.CompanyIdentifier}. Please investigate. this may need to be run again. Date: {DateTime.Now}. Possible reasons for failure are: ";
                        string nextepSupportEmail = string.IsNullOrEmpty(ConfigurationManager.AppSettings["nextepSupportEmail"]?.ToString()) ? "nextepsupport@globalpay.com" : ConfigurationManager.AppSettings["nextepSupportEmail"].ToString();
                        notificationErrors?.ForEach(error =>
                        {
                            {
                                body += error;
                                body += System.Environment.NewLine;
                            }
                        });
                        string ccAddress = !string.IsNullOrEmpty(settings.ThirdPartySupport) ? settings.ThirdPartySupport : null;
                        Utilities.Email.SendEmail(Utilities.Email.DefaultFromEmail, nextepSupportEmail, subject, body, ccAddress);
                    }
                }
            } 
            catch(Exception ex)
            {
                Log.Logger.Publish(ex);
            }
        }
    }
}
