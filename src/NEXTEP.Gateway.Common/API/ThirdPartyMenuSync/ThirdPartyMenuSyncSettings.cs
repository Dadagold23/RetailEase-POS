using NEXTEP.Gateway.Common.API.Scheduling;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.ThirdPartyMenuSync
{
    /// <summary>
    /// Represents DB data for third party settings
    /// </summary>
    public class ThirdPartyMenuSyncSettings
    {
        public int? ThirdPartyMenuSyncSettingsId { get; set; }
        public bool EnableItemIntegration { get; set; }
        public bool EnableMenuIntegration { get; set; }
        public bool AllowNewItemsInMyNextep { get; set; }
        public bool AutoPublish { get; set; }
        public bool SyncPrices { get; set; }
        public bool SyncItemOnOff { get; set; }
        public bool SyncText { get; set; }
        public bool SyncNutrition { get; set; }
        public bool EnableSchedule { get; set; }
        public int ScheduleJobId { get; set; }
        public bool SyncIsEnabled { get; set; }
        public bool SyncImage { get; set; }
        public SynchronizationType SyncType { get; set; }
        public string MenuTemplate { get; set; }
        public string MenuCategoryTemplate { get; set; }
        public string MenuItemGroupTemplate { get; set; }
        public string ItemOptionsTemplate { get; set; }
        public string VariationsTemplate { get; set; }
        public string ManyModifierQuantityTemplate { get; set; }
        public string ManyModifierTemplate { get; set; }
        public bool? ShowPriceFlag { get; set; }


        public ThirdPartyMenuSyncSettings()
        {

        }

        public ThirdPartyMenuSyncSettings(string companyId, string locationId)
        {
            SqlConnection sqlConn = Database.GetConnectionForMyMenus(companyId);
            SetSyncEnabledFlag(locationId);
            try
            {
                // retrieve settings values from DB
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(companyId);

                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(locationId);

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "ThirdPartyMenuSync_GetSettings", prm);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    // set properties
                    DataRow dr = ds.Tables[0].Rows[0];

                    if (dr["ThirdPartyMenuSyncSettingsId"] != DBNull.Value)
                    {
                        ThirdPartyMenuSyncSettingsId = Convert.ToInt32(dr["ThirdPartyMenuSyncSettingsId"]);
                    }
                    if (dr["EnableItemIntegration"] != DBNull.Value)
                    {
                        EnableItemIntegration = Convert.ToBoolean(dr["EnableItemIntegration"]);
                    }
                    if (dr["EnableMenuIntegration"] != DBNull.Value)
                    {
                        EnableMenuIntegration = Convert.ToBoolean(dr["EnableMenuIntegration"]);
                    }
                    if (dr["SynchronizationType"] != DBNull.Value)
                    {
                        SyncType = (SynchronizationType)Convert.ToInt32(dr["SynchronizationType"]);
                    }
                    if (dr["AllowNewItemsInMyNextep"] != DBNull.Value)
                    {
                        AllowNewItemsInMyNextep = Convert.ToBoolean(dr["AllowNewItemsInMyNextep"]);
                    }
                    if (dr["AutoPublish"] != DBNull.Value)
                    {
                        AutoPublish = Convert.ToBoolean(dr["AutoPublish"]);
                    }
                    if (dr["SyncPrices"] != DBNull.Value)
                    {
                        SyncPrices = Convert.ToBoolean(dr["SyncPrices"]);
                    }
                    if (dr["SyncItemOnOff"] != DBNull.Value)
                    {
                        SyncItemOnOff = Convert.ToBoolean(dr["SyncItemOnOff"]);
                    }
                    if (dr["SyncText"] != DBNull.Value)
                    {
                        SyncText = Convert.ToBoolean(dr["SyncText"]);
                    }
                    if (dr["SyncNutrition"] != DBNull.Value)
                    {
                        SyncNutrition = Convert.ToBoolean(dr["SyncNutrition"]);
                    }
                    if (dr["EnableSchedule"] != DBNull.Value)
                    {
                        EnableSchedule = Convert.ToBoolean(dr["EnableSchedule"]);
                    }
                    if (dr["SyncImage"] != DBNull.Value)
                    {
                        SyncImage = Convert.ToBoolean(dr["SyncImage"]);
                    }
                    if(dr["MenuTemplate"] != DBNull.Value)
                    {
                        MenuTemplate = dr["MenuTemplate"].ToString();
                    }
                    if (dr["MenuCategoryTemplate"] != DBNull.Value)
                    {
                        MenuCategoryTemplate = dr["MenuCategoryTemplate"].ToString();
                    }
                    if (dr["MenuItemGroupTemplate"] != DBNull.Value)
                    {
                        MenuItemGroupTemplate = dr["MenuItemGroupTemplate"].ToString();
                    }
                    if (dr["ItemOptionsTemplate"] != DBNull.Value)
                    {
                        ItemOptionsTemplate = dr["ItemOptionsTemplate"].ToString();
                    }
                    if (dr["VariationsTemplate"] != DBNull.Value)
                    {
                        VariationsTemplate = dr["VariationsTemplate"].ToString();
                    }
                    if (dr["ManyModifierTemplate"] != DBNull.Value)
                    {
                        ManyModifierTemplate = dr["ManyModifierTemplate"].ToString();
                    }
                    if (dr["ManyModifierQuantityTemplate"] != DBNull.Value)
                    {
                        ManyModifierQuantityTemplate = dr["ManyModifierQuantityTemplate"].ToString();
                    }

                    if (dr["ShowPriceFlag"] != DBNull.Value)
                    {
                        ShowPriceFlag = Convert.ToBoolean(dr["ShowPriceFlag"]);
                    }

                    // retrieve scheduleJobId
                    int scheduleJobId = -1;

                    if (dr["ScheduleJobId"] != DBNull.Value)
                    {
                        scheduleJobId = Convert.ToInt32(dr["ScheduleJobId"]);
                    }

                    if (scheduleJobId >= 0)
                    {
                        ScheduleJobId = scheduleJobId;
                    }
                    else if (scheduleJobId == -1)
                    {
                        // no schedule case
                        ScheduleJobId = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "ThirdPartyMenuSyncSettings error:");
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public bool Save(string companyId, string locationId)
        {
            bool success = false;

            using (SqlConnection sqlConn = Database.GetConnectionForMyMenus(companyId))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[23];

                    prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                    prm[0].Value = new Guid(locationId);

                    prm[1] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                    prm[1].Value = new Guid(companyId);

                    prm[2] = new SqlParameter("@SynchronizationType", SqlDbType.Int);
                    prm[2].Value = (int)SyncType;

                    prm[3] = new SqlParameter("@EnableItemIntegration", SqlDbType.Bit);
                    prm[3].Value = EnableItemIntegration;

                    prm[4] = new SqlParameter("@AllowNewItemsInMyNextep", SqlDbType.Bit);
                    prm[4].Value = AllowNewItemsInMyNextep;

                    prm[5] = new SqlParameter("@AutoPublish", SqlDbType.Bit);
                    prm[5].Value = AutoPublish;

                    prm[6] = new SqlParameter("@SyncPrices", SqlDbType.Bit);
                    prm[6].Value = SyncPrices;

                    prm[7] = new SqlParameter("@SyncItemOnOff", SqlDbType.Bit);
                    prm[7].Value = SyncItemOnOff;

                    prm[8] = new SqlParameter("@SyncText", SqlDbType.Bit);
                    prm[8].Value = SyncText;

                    prm[9] = new SqlParameter("@SyncNutrition", SqlDbType.Bit);
                    prm[9].Value = SyncNutrition;

                    prm[10] = new SqlParameter("@SyncImage", SqlDbType.Bit);
                    prm[10].Value = SyncImage;

                    prm[11] = new SqlParameter("@EnableSchedule", SqlDbType.Bit);
                    prm[11].Value = EnableSchedule;

                    prm[12] = new SqlParameter("@ScheduleJobId", SqlDbType.Int);
                    prm[12].Value = ScheduleJobId;

                    prm[13] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                    prm[13].Value = Users.GetCurrentLoggedInUserId();

                    prm[14] = new SqlParameter("@EnableMenuIntegration", SqlDbType.Bit);
                    prm[14].Value = EnableMenuIntegration;

                    prm[15] = new SqlParameter("@MenuTemplate", SqlDbType.NVarChar);
                    prm[15].Value = MenuTemplate;

                    prm[16] = new SqlParameter("@MenuCategoryTemplate", SqlDbType.NVarChar);
                    prm[16].Value = MenuCategoryTemplate;

                    prm[17] = new SqlParameter("@MenuItemGroupTemplate", SqlDbType.NVarChar);
                    prm[17].Value = MenuItemGroupTemplate;

                    prm[18] = new SqlParameter("@ItemOptionsTemplate", SqlDbType.NVarChar);
                    prm[18].Value = ItemOptionsTemplate;

                    prm[19] = new SqlParameter("@VariationsTemplate", SqlDbType.NVarChar);
                    prm[19].Value = VariationsTemplate;

                    prm[20] = new SqlParameter("@ManyModifierQuantityTemplate", SqlDbType.VarChar);
                    prm[20].Value = ManyModifierQuantityTemplate;

                    prm[21] = new SqlParameter("@ManyModifierTemplate", SqlDbType.VarChar);
                    prm[21].Value = ManyModifierTemplate;

                    prm[22] = new SqlParameter("@ShowPriceFlag", SqlDbType.Bit);
                    prm[22].Value = ShowPriceFlag;


                    int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "ThirdPartyMenuSync_AddSettings", prm);
                    Log.Logger.Publish(Log.LogLevel.Informational, $"sproc ThirdPartyMenuSync_AddSettings execution returned {result}");

                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }

            return success;
        }

        public int SaveSchedule(string companyId, Schedule syncSchedule)
        {
            int returnedScheduleJobId = -1;
            
            using (SqlConnection myNextepDB = Database.GetMyNextepSqlConnection())
            {

                Users currUser = Users.GetCurrentLoggedInUser();

                SqlParameter[] prm = new SqlParameter[17];

                prm[0] = new SqlParameter("@Name", SqlDbType.VarChar);
                prm[0].Value = "Third Party Menu Sync Schedule";

                prm[1] = new SqlParameter("@Frequency", SqlDbType.Int);
                prm[1].Value = syncSchedule.Frequency;

                prm[2] = new SqlParameter("@SubFrequency", SqlDbType.Int);
                prm[2].Value = syncSchedule.SubFrequency;

                prm[3] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[3].Value = syncSchedule.StartDate;

                prm[4] = new SqlParameter("@HourToRun", SqlDbType.Int);
                prm[4].Value = syncSchedule.HourToRun;

                prm[5] = new SqlParameter("@DayOfMonth", SqlDbType.Int);
                prm[5].Value = syncSchedule.DayOfMonth;

                prm[6] = new SqlParameter("@FrequencyWeekDay", SqlDbType.Int);
                prm[6].Value = (int)syncSchedule.FrequencyWeekDay;

                prm[7] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[7].Value = syncSchedule.EndDate;

                prm[8] = new SqlParameter("@TimeZoneId", SqlDbType.Int);
                prm[8].Value = syncSchedule.TimeZoneId;

                prm[9] = new SqlParameter("@JobType", SqlDbType.Int);
                prm[9].Value = (int)JobType.ThirdPartyMenuSync;

                prm[10] = new SqlParameter("@IsEnabled", SqlDbType.Bit);
                prm[10].Value = true;

                prm[11] = new SqlParameter("@NotificationEmail", SqlDbType.VarChar);
                prm[11].Value = currUser.LoweredUserName;

                prm[12] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[12].Value = Users.GetCurrentLoggedInUserId();

                prm[13] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[13].Value = new Guid(companyId);

                SqlParameter outputParam = new SqlParameter("@ScheduleJobId", SqlDbType.Int);
                outputParam.Direction = ParameterDirection.Output;

                prm[14] = outputParam;

                prm[15] = new SqlParameter("@ReferenceId", SqlDbType.Int);
                prm[15].Value = null;

                prm[16] = new SqlParameter("@CustomXml", SqlDbType.Xml);
                prm[16].Value = null;

                int result = SqlHelper.ExecuteNonQuery(myNextepDB, CommandType.StoredProcedure, "Schedule_Create", prm);

                if (prm[14].Value != null)
                {
                    // return new schedule id 
                    returnedScheduleJobId = (int)prm[14].Value;
                }
            }

            return returnedScheduleJobId;
        }

        public int UpdateSchedule(int scheduleJobId, Schedule syncSchedule)
        {
            using (SqlConnection myNextepDB = Database.GetMyNextepSqlConnection())
            {
                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@ScheduleJobId", SqlDbType.Int);
                prm[0].Value = scheduleJobId;

                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar);
                prm[1].Value = "Third Party Menu Sync Schedule";

                prm[2] = new SqlParameter("@Frequency", SqlDbType.Int);
                prm[2].Value = syncSchedule.Frequency;

                prm[3] = new SqlParameter("@SubFrequency", SqlDbType.Int);
                prm[3].Value = syncSchedule.SubFrequency;

                prm[4] = new SqlParameter("@StartDate", SqlDbType.DateTime);
                prm[4].Value = syncSchedule.StartDate;

                prm[5] = new SqlParameter("@HourToRun", SqlDbType.Int);
                prm[5].Value = syncSchedule.HourToRun;

                prm[6] = new SqlParameter("@DayOfMonth", SqlDbType.Int);
                prm[6].Value = syncSchedule.DayOfMonth;

                prm[7] = new SqlParameter("@FrequencyWeekDay", SqlDbType.Int);
                prm[7].Value = (int)syncSchedule.FrequencyWeekDay;

                prm[8] = new SqlParameter("@EndDate", SqlDbType.DateTime);
                prm[8].Value = syncSchedule.EndDate;

                prm[9] = new SqlParameter("@TimeZoneId", SqlDbType.Int);
                prm[9].Value = syncSchedule.TimeZoneId;

                prm[10] = new SqlParameter("@IsScheduleEnabled", SqlDbType.Bit);
                prm[10].Value = this.EnableSchedule;

                SqlHelper.ExecuteNonQuery(myNextepDB, CommandType.StoredProcedure, "Schedule_Update", prm);               
            }

            return scheduleJobId;
        }

        public static string GetThirdPartyIntegrationName(SynchronizationType syncType)
        {
            string thirdPartySyncName;

            switch (syncType)
            {
                case SynchronizationType.NextepTestSync:
                    thirdPartySyncName = "Nextep Test Sync";
                    break;
                case SynchronizationType.NextepSync:
                    thirdPartySyncName = "Nextep Sync";
                    break;
                case SynchronizationType.XenialXmeSync:
                    thirdPartySyncName = "Xenial XME";
                    break;
                case SynchronizationType.XenialXmeFullMenuSync:
                    thirdPartySyncName = "Xenial XME Full Menu";
                    break;
                case SynchronizationType.SdxRetailCommerceSync:
                    thirdPartySyncName = "SDX Retail Commerce";
                    break;
                case SynchronizationType.SubwayFreshApiSync:
                    thirdPartySyncName = "Subway Fresh API";
                    break;
                case SynchronizationType.FlatFileSync:
                    thirdPartySyncName = "Flat File Sync";
                    break;
                case SynchronizationType.Cafe360Sync:
                    thirdPartySyncName = "Compass Cafe 360";
                    break;
                case SynchronizationType.VendsysSync:
                    thirdPartySyncName = "Vendsys";
                    break;
                default:
                    thirdPartySyncName = "";
                    break;
            }

            return thirdPartySyncName;
        }

        private void SetSyncEnabledFlag(string locationId)
        {
            try
            {
                XmlDocument systemDoc = new XmlDocument();
                string systemDocString = MenuManagement.GetSystemXml(locationId);
                systemDoc.LoadXml(systemDocString);

                string thirdPartySyncType = systemDoc.DocumentElement.GetAttribute("thirdpartysynctype");
                int thirdPartySyncValue = -1;

                if (int.TryParse(thirdPartySyncType, out thirdPartySyncValue) && thirdPartySyncValue >= 0)
                {
                    SyncIsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        public static void ThirdPartyMenuSync_UpdateReferenceId(int scheduleJobId, int? thirdPartyMenuSyncSettingsId)
        {           
            using (SqlConnection myNextepDB = Database.GetMyNextepSqlConnection())
            {
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@ScheduleJobId", SqlDbType.Int);
                prm[0].Value = scheduleJobId;

                prm[1] = new SqlParameter("@ThirdPartyMenuSyncSettingsId", SqlDbType.Int);
                prm[1].Value = thirdPartyMenuSyncSettingsId;

                SqlHelper.ExecuteNonQuery(myNextepDB, CommandType.StoredProcedure, "ThirdPartyMenuSync_UpdateReferenceId", prm);
            }           
        }

        public static string ThirdPartyMenuSync_GetLocation(string companyId, int thirdPartyMenuSyncSettingsId)
        {
            using (SqlConnection sqlConn = Database.GetConnectionForMyMenus(companyId))
            {
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@thirdPartyMenuSyncSettingsId", SqlDbType.Int);
                prm[0].Value = thirdPartyMenuSyncSettingsId;

                SqlParameter outputParam = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                outputParam.Direction = ParameterDirection.Output;

                prm[1] = outputParam;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "ThirdPartyMenuSync_GetLocation", prm);

                return prm[1].Value.ToString();
            }
        }

        public static string GetThirdPartyMenuSyncApiUri()
        {
            return Properties.Settings.Default.ThirdPartyMenuSyncApiUri;            
        }
    }
}