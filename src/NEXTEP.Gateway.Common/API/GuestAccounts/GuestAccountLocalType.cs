using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using System.Xml.Linq;
using System.IO;
using NEXTEP.Import;
using NEXTEP.Gateway.Common.Enumerations;
using System.Configuration;
using NEXTEP.Import.Exceptions;
using System.Linq;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalType : IGuestAccountLocalType
    {
        private static readonly int REASONCODE_CODE_MAXLENGTH = 50;
        private static readonly int REASONCODE_TEXT_MAXLENGTH = 256;
        /// <summary>
        /// defines how the chargeable account is used (including balance, open balance, etc)
        /// </summary>
        public GuestAccountLocalUsageType UsageType { get; set; }

        /// <summary>
        /// the default usage amount that will be set on all chargeable accounts of this type
        /// </summary>
        public decimal? UsageAmount { get; set; }

        /// <summary>
        /// A daily usage amount
        /// </summary>
        public decimal? DailyUsageAmount { get; set; }

        /// <summary>
        /// daily transaction limit
        /// </summary>
        public int? DailyTransactionLimit { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }

        public int LocalTypeId { get; set; }

        public string ImportFormat { get; set; }

        public string ExportFormat { get; set; }

        public int? RewardsProgramId { get; set; }

        public XElement RewardsProgramSettings { get; set; }

        public string CompanyCode { get; private set; }

        public int SignOnBonus { get; set; }

        public bool NoDefaultLimit { get; set; }

        public string AccountPrefix { get; set; }

        public bool IsPrimaryType { get; set; }

        public TimeSpan ActiveFromTime { get; set; }
        public TimeSpan ActiveToTime { get; set; }
        public bool RequireOptIn { get; set; }
		public bool RefundOnClose { get; set; }

        #region ImportProperties
        // Dynamic name used by GuestAccountLocalTypeSchedule import to determine which GuestAccountLocalType to use
        public string DynamicLocalTypeName { get; set; }

        private bool _RewardsProgramChecked = false;
        private Rewards.Programs.BaseRewardsProgram _RewardsProgram;
        public Rewards.Programs.BaseRewardsProgram RewardsProgram
        {
            get
            {
                if (!_RewardsProgramChecked
                    && _RewardsProgram == null)
                {
                    _RewardsProgramChecked = true;
                    _RewardsProgram = GetRewardsProgram();
                }
                return _RewardsProgram;
            }

            set
            {
                _RewardsProgram = value;
            }
        }
        #endregion

        /// <summary>
        /// optional group the type is associated with
        /// all accounts under this type must have account numbers that are unique by Group if the group is set
        /// </summary>
        public int? GuestAccountLocalTypeGroupId { get; set; }

        /// <summary>
        /// if the acount type is tied to a rewards program this will return the program class
        /// </summary>
        /// <returns></returns>
        public Rewards.Programs.BaseRewardsProgram GetRewardsProgram()
        {
            if (RewardsProgramId != null && RewardsProgramSettings != null)
            {
                Rewards.RewardsProgramType programType = (Rewards.RewardsProgramType)RewardsProgramId.Value;
                return Rewards.RewardsProgramManager.GetProgram(programType, RewardsProgramSettings, CompanyCode);
            }
            return null;
        }

        public GuestAccountLocalTypeFileRule GetImportRules(string companyCode)
        {
            return GetRules(LocalTypeId, FileActionType.Import, companyCode);
        }

        public GuestAccountLocalTypeFileRule GetExportRules(string companyCode)
        {
            return GetRules(LocalTypeId, FileActionType.Export, companyCode);
        }

        public GuestAccountLocalTypeFileRule GetRules(int localTypeId, FileActionType fileActionType, string companyCode)
        {
            GuestAccountLocalTypeFileRule result = null;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = localTypeId;
                prm[1] = new SqlParameter("@FileActionType", SqlDbType.Int);
                prm[1].Value = (int)fileActionType;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_GetRules", prm);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    DataRow dr = ds.Tables[0].Rows[0];
                    result = new GuestAccountLocalTypeFileRule();
                    result.Name = dr["Name"].ToString();
                    result.FileActionType = fileActionType;
                    xmlDocument.LoadXml(dr["RulesXml"].ToString());
                    result.RulesXml = xmlDocument;
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static Tuple<TimeSpan, TimeSpan> GetDailyActiveTimes(int localTypeId, string companyCode)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = localTypeId;

                DataSet ds = new DataSet();
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_GetDailyActiveTimes", prm);

                if (ds.Tables[0].Rows.Count == 1)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    TimeSpan fromTime = TimeSpan.Parse(dr["FromTime"].ToString());
                    TimeSpan toTime = TimeSpan.Parse(dr["ToTime"].ToString());
                    Tuple<TimeSpan, TimeSpan> result = Tuple.Create(fromTime, toTime);

                    return result;
                }
            }
            finally
            {
                sqlConn.Close();
            }
            return null;
        }
        public bool TimeIsOutsideActivePeriod(TimeSpan curerntTime)
        {
            if (ActiveFromTime == null || ActiveToTime == null)
            {
                return false;
            }
            else if (curerntTime >= ActiveFromTime && curerntTime <= ActiveToTime)
            {
                return false;
            }
            return true;
        }

        public virtual GuestAccountLocalType CallGetById(string companyCode, int localTypeId)
        {
            return GetById(companyCode, localTypeId);
        }

        public static GuestAccountLocalType GetById(string companyCode, int localTypeId)
        {
            GuestAccountLocalType result = null;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = localTypeId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_Get", prm);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    result = new GuestAccountLocalType();
                    result.Name = dr["Name"].ToString();
                    result.IsActive = Convert.ToBoolean(dr["IsActive"]);
                    result.UsageType = (GuestAccountLocalUsageType)Convert.ToInt32(dr["UsageType"]);
                    if (dr["UsageAmount"] != DBNull.Value)
                    {
                        result.UsageAmount = Convert.ToDecimal(dr["UsageAmount"]);
                    }

                    if (dr["DailyUsageAmount"] != DBNull.Value)
                    {
                        result.DailyUsageAmount = Convert.ToDecimal(dr["DailyUsageAmount"]);
                    }

                    if (dr["DailyTransactionLimit"] != DBNull.Value)
                    {
                        result.DailyTransactionLimit = Convert.ToInt32(dr["DailyTransactionLimit"]);
                    }

                    result.LocalTypeId = localTypeId;

                    if (dr["GuestAccountLocalTypeGroupId"] != DBNull.Value)
                    {
                        result.GuestAccountLocalTypeGroupId = Convert.ToInt32(dr["GuestAccountLocalTypeGroupId"]);
                    }

                    if (dr["ImportFormat"] != DBNull.Value)
                    {
                        result.ImportFormat = dr["ImportFormat"].ToString();
                    }

                    if (dr["ExportFormat"] != DBNull.Value)
                    {
                        result.ExportFormat = dr["ExportFormat"].ToString();
                    }

                    if (dr["RewardsProgramId"] != DBNull.Value)
                    {
                        result.RewardsProgramId = Convert.ToInt32(dr["RewardsProgramId"]);
                    }

                    if (dr["RewardsProgramSettings"] != DBNull.Value)
                    {
                        string programXml = dr["RewardsProgramSettings"].ToString();
                        if (!string.IsNullOrWhiteSpace(programXml))
                        {
                            result.RewardsProgramSettings = XElement.Parse(programXml);
                        }
                    }
                    if (dr["SignOnBonus"] != DBNull.Value)
                    {
                        result.SignOnBonus = Convert.ToInt32(dr["SignOnBonus"]);
                    }
                    if (dr["NoDefaultLimit"] != DBNull.Value)
                    {
                        result.NoDefaultLimit = Convert.ToBoolean(dr["NoDefaultLimit"]);
                    }

                    result.CompanyCode = companyCode;
                    result.AccountPrefix = dr["AccountPrefix"].ToString();
                    result.IsPrimaryType = Convert.ToBoolean(dr["IsPrimaryType"].ToString());

                    if (dr["FromTime"] != DBNull.Value)
                    {
                        result.ActiveFromTime = TimeSpan.Parse(dr["FromTime"].ToString());
                    }
                    else
                    {
                        result.ActiveFromTime = new TimeSpan(0, 0, 0);
                    }

                    if (dr["ToTime"] != DBNull.Value)
                    {
                        result.ActiveToTime = TimeSpan.Parse(dr["ToTime"].ToString());
                    }
                    else
                    {
                        result.ActiveToTime = new TimeSpan(23, 59, 59);
                    }

                    if (dr["RequireOptIn"] != DBNull.Value)
                    {
                        result.RequireOptIn = dr["RequireOptIn"].ToString().ToLower() == "true";
					}

                    if(dr["RefundOnClose"] != DBNull.Value)
					{
                        result.RefundOnClose = dr["RefundOnClose"].ToString().ToLower() == "true";
					}
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        /// <summary>
        /// Charageable Account Search function based on revenue center, account name, payment group, active/inactive
        /// </summary>
        /// <param name="companyCode">The company the account belongs to</param>
        /// <param name="name">The name of the Charageable Account</param>
        /// <param name="isActive"></param>
        /// <param name="user"></param>
        /// <returns>DataSet</returns>
        public static DataSet Search(string companyCode, string name, bool? isActive, Users user)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                //if the user id is passed in, then send to the query a list of locations that this user is authorized to view
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationIds", SqlDbType.Structured);
                if (user != null)
                {
                    Company comp = API.Company.GetCompanyFromCompanyIdentifier(companyCode);
                    UserLocations.LoadSQLLocationsParam(prm[0], user, comp);
                }

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_Search", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }
        /// <summary>
        /// Charageable Account Search function based on revenue center, account name, payment group, active/inactive
        /// </summary>
        /// <param name="companyCode">The company the account belongs to</param>
        /// <param name="name">The name of the Charageable Account</param>
        /// <param name="revCenter">The Revenue Center that the accounts is associated to</param>
        /// <param name="payGroup">The Payment Group that the account is associated to</param>
        /// <param name="isActive"></param>
        /// <param name="user"></param>
        /// <returns>DataSet</returns>
        public static DataSet Search(string companyCode, string name, Guid? locationId, int? usageType, int? guestAccountLocalTypeGroupId, bool? isActive, Users user)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                //if the user id is passed in, then send to the query a list of locations that this user is authorized to view
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@LocationIds", SqlDbType.Structured);
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[2] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[3] = new SqlParameter("@UsageType", SqlDbType.Int);
                prm[4] = new SqlParameter("@GuestAccountLocalTypeGroupId", SqlDbType.Int);
                prm[5] = new SqlParameter("@IsActive", SqlDbType.Bit);

                if (user != null)
                {
                    Company comp = API.Company.GetCompanyFromCompanyIdentifier(companyCode);
                    UserLocations.LoadSQLLocationsParam(prm[0], user, comp);
                }

                prm[1].Value = name;

                if (locationId != null)
                {
                    prm[2].Value = locationId;
                }
                if (usageType != null)
                {
                    prm[3].Value = usageType;
                }
                if (guestAccountLocalTypeGroupId != null)
                {
                    prm[4].Value = guestAccountLocalTypeGroupId;
                }

                prm[5].Value = isActive == null ? (object)DBNull.Value : isActive;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_Search", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static bool Delete(int localTypeId, string companyId)
        {
            bool result = false;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = localTypeId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_Delete", prm);
                result = true;
                GuestAccountLocal.PublishTypeChanges(Company.GetCompany(companyId).CompanyIdentifier, localTypeId);
            }
            catch (SqlException ex)
            {
                result = false;
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static bool Update(GuestAccountLocalType localType, string companyId)
        {
            bool result = false;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[19];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = localType.LocalTypeId;
                prm[1] = new SqlParameter("@IsActive", SqlDbType.Bit);
                prm[1].Value = localType.IsActive;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[2].Value = localType.Name;

                prm[3] = new SqlParameter("@UsageAmount", SqlDbType.Money);
                if (localType.UsageAmount != null)
                {
                    prm[3].Value = localType.UsageAmount.Value;
                }

                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = Users.GetCurrentLoggedInUserId();

                prm[5] = new SqlParameter("@GuestAccountLocalTypeGroupId", SqlDbType.Int);
                if (localType.GuestAccountLocalTypeGroupId != null)
                {
                    prm[5].Value = localType.GuestAccountLocalTypeGroupId;
                }

                prm[6] = new SqlParameter("@DailyUsageAmount", SqlDbType.Money);
                if (localType.DailyUsageAmount != null)
                {
                    prm[6].Value = localType.DailyUsageAmount.Value;
                }

                prm[7] = new SqlParameter("@ImportFormat", SqlDbType.VarChar, 100);
                prm[7].Value = localType.ImportFormat;


                prm[8] = new SqlParameter("@ExportFormat", SqlDbType.VarChar, 100);
                prm[8].Value = localType.ExportFormat;

                prm[9] = new SqlParameter("@RewardsProgramId", SqlDbType.Int);
                if (localType.RewardsProgramId != null)
                {
                    prm[9].Value = localType.RewardsProgramId.Value;
                }
                prm[10] = new SqlParameter("@RewardsProgramSettings", SqlDbType.Xml);
                if (localType.RewardsProgramSettings != null)
                {
                    prm[10].Value = localType.RewardsProgramSettings.ToString();
                }
                prm[11] = new SqlParameter("@SignOnBonus", SqlDbType.Int);
                prm[11].Value = localType.SignOnBonus;

                prm[12] = new SqlParameter("@AccountPrefix", SqlDbType.VarChar, 10);
                prm[12].Value = localType.AccountPrefix;

                prm[13] = new SqlParameter("@NoDefaultLimit", SqlDbType.Bit);
                prm[13].Value = localType.NoDefaultLimit;

                prm[14] = new SqlParameter("@DailyTransactionLimit", SqlDbType.VarChar, 10);
                prm[14].Value = localType.DailyTransactionLimit;

                prm[15] = new SqlParameter("@ActiveFromTime", SqlDbType.Time, 7);
                prm[15].Value = localType.ActiveFromTime;

                prm[16] = new SqlParameter("@ActiveToTime", SqlDbType.Time, 7);
                prm[16].Value = localType.ActiveToTime;

                prm[17] = new SqlParameter("@RequireOptIn", SqlDbType.Bit);
                prm[17].Value = localType.RequireOptIn;

                prm[18] = new SqlParameter("@RefundOnClose", SqlDbType.Bit);
                prm[18].Value = localType.RefundOnClose;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_Update", prm);
                result = true;
                GuestAccountLocal.PublishTypeChanges(Company.GetCompany(companyId).CompanyIdentifier, localType.LocalTypeId);
            }
            catch (SqlException ex)
            {
                result = false;
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }

        public static bool Insert(GuestAccountLocalType localType, string companyId, out int newLocalTypeId)
        {
            bool result = false;
            localType.LocalTypeId = 0;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[14];
                prm[0] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[0].Value = localType.Name;
                prm[1] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[1].Value = Users.GetCurrentLoggedInUserId();

                prm[2] = new SqlParameter("@UsageType", SqlDbType.Int);
                prm[2].Value = localType.UsageType;

                prm[3] = new SqlParameter("@UsageAmount", SqlDbType.Money);
                if (localType.UsageAmount != null)
                {
                    prm[3].Value = localType.UsageAmount.Value;
                }

                prm[4] = new SqlParameter("@GuestAccountLocalTypeGroupId", SqlDbType.Int);
                if (localType.GuestAccountLocalTypeGroupId != null)
                {
                    prm[4].Value = localType.GuestAccountLocalTypeGroupId;
                }

                prm[5] = new SqlParameter("@DailyUsageAmount", SqlDbType.Money);
                if (localType.DailyUsageAmount != null)
                {
                    prm[5].Value = localType.DailyUsageAmount.Value;

                }

                prm[6] = new SqlParameter("@RewardsProgramId", SqlDbType.Int);
                if (localType.RewardsProgramId != null)
                {
                    prm[6].Value = localType.RewardsProgramId.Value;
                }

                prm[7] = new SqlParameter("@RewardsProgramSettings", SqlDbType.Xml);
                if (localType.RewardsProgramSettings != null)
                {
                    prm[7].Value = localType.RewardsProgramSettings.ToString();
                }
                prm[8] = new SqlParameter("@SignOnBonus", SqlDbType.Int);
                prm[8].Value = localType.SignOnBonus;

                prm[9] = new SqlParameter("@AccountPrefix", SqlDbType.VarChar, 10);
                prm[9].Value = localType.AccountPrefix;

                prm[10] = new SqlParameter("@NoDefaultLimit", SqlDbType.Bit);
                prm[10].Value = localType.NoDefaultLimit;

                prm[11] = new SqlParameter("@DailyTransactionLimit", SqlDbType.Int);
                prm[11].Value = localType.DailyTransactionLimit;

                prm[12] = new SqlParameter("@RequireOptIn", SqlDbType.Bit);
                prm[12].Value = localType.RequireOptIn;

                prm[13] = new SqlParameter("@RefundOnClose", SqlDbType.Bit);
                prm[13].Value = localType.RefundOnClose;

                localType.LocalTypeId = Convert.ToInt32(SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_Create", prm));

                result = true;

                GuestAccountLocal.PublishTypeChanges(Company.GetCompany(companyId).CompanyIdentifier, localType.LocalTypeId);
            }
            catch (SqlException ex)
            {
                result = false;
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            newLocalTypeId = localType.LocalTypeId;

            return result;
        }

        public bool RemoveLocation(string companyCode, int guestAccountLocalTypeLocationId, string locationId)
        {
            bool success = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountLocalTypeLocationId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalTypeLocationId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_RemoveLocation", prm);
                success = true;

                //perform publish
                Common.API.GuestAccounts.GuestAccountLocal.PublishAccount(null, locationId, companyCode);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                throw;
            }
            finally
            {
                sqlConn.Close();
            }

            return success;
        }

        public bool AddLocation(string companyCode, Guid locationId)
        {
            bool success = false;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = this.LocalTypeId;
                prm[1] = new SqlParameter("@LocationIdentifier", SqlDbType.UniqueIdentifier);
                prm[1].Value = locationId;
                prm[2] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[2].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_AddLocation", prm);
                success = true;

                //perform publish
                Common.API.GuestAccounts.GuestAccountLocal.PublishAccount(null, locationId.ToString(), companyCode);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                throw;
            }
            finally
            {
                sqlConn.Close();
            }

            return success;
        }

        public DataSet GetSchedules(string companyCode, string searchText = "")
        {
            DataSet ds = new DataSet();
            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                    prm[0].Value = this.LocalTypeId;
                    prm[1] = new SqlParameter("@SearchText", SqlDbType.VarChar);
                    prm[1].Value = searchText;
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_GetSchedules", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                    throw;
                }
                finally
                {
                    sqlConn.Close();
                }
            }

            return ds;
        }

        public DataSet GetLocationsAndAutomationSchedule(string companyCode, string searchText = "")
        {
            DataSet ds = new DataSet();
            using (SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                    prm[0].Value = this.LocalTypeId;
                    prm[1] = new SqlParameter("@SearchText", SqlDbType.VarChar);
                    prm[1].Value = searchText;
                    ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_GetLocationsAndSchedule", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                    throw;
                }
                finally
                {
                    sqlConn.Close();
                }
            }

            return ds;
        }

        private Dictionary<string, string> _locationAndPriceLevels = null;
        public Dictionary<string, string> GetLocationAndPriceLevels(string companyCode)
        {
            if (_locationAndPriceLevels == null)
            {
                DataTable dt = GuestAccountLocalTypeLocationPriceLevel.Search(companyCode, this.LocalTypeId);
                _locationAndPriceLevels = new Dictionary<string, string>(dt.Rows.Count);
                foreach (DataRow dr in dt.Rows)
                {
                    _locationAndPriceLevels.Add(dr["LocationId"].ToString().ToUpper(), dr["PriceLevel"].ToString());
                }
            }
            return _locationAndPriceLevels;
        }

        private Dictionary<string, string> _locationIdAndPriceLevels = null;
        public Dictionary<string, string> GetLocationIdAndPriceLevels(string companyCode)
        {
            if (_locationIdAndPriceLevels == null)
            {
                DataTable dt = GuestAccountLocalTypeLocationPriceLevel.Search(companyCode, this.LocalTypeId);
                _locationIdAndPriceLevels = new Dictionary<string, string>(dt.Rows.Count);
                foreach (DataRow dr in dt.Rows)
                {
                    _locationIdAndPriceLevels.Add(dr["LocationNumber"].ToString().ToUpper(), dr["PriceLevel"].ToString());
                }
            }
            return _locationIdAndPriceLevels;
        }

        public string GetLocationAndDiscount(string companyCode, string locationIdentifier)
        {
            DataTable dt = GuestAccountLocalTypeLocationDiscount.Search(companyCode, this.LocalTypeId, locationIdentifier);
            string discountId = string.Empty;
            if (dt.Rows.Count > 0)
            {
                discountId = dt.Rows[0]["DiscountId"].ToString();
            }
            return discountId;
        }

        public decimal? GetLocationAndIncliningDailyBalanceOverride(string companyCode, string locationIdentifier)
        {
            DataTable dt = GuestAccountLocalTypeLocationIncliningDailyBalanceOverride.Search(companyCode, this.LocalTypeId, locationIdentifier);
            decimal? incDailyBalanceOverride = null;
            if (dt.Rows.Count > 0)
            {
                incDailyBalanceOverride = (decimal?)dt.Rows[0]["IncliningDailyBalanceOverride"];
            }
            return incDailyBalanceOverride;
        }

        /// <summary>
        /// returns a list of all location ids that this GuesteAccountLocalType record is indirectly related to
        /// </summary>
        public static List<string> GetRelatedLocations(string companyCode, int localTypeId)
        {
            List<string> locs = new List<string>();
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = localTypeId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_GetRelatedLocations", prm);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    locs.Add(dr["LocationId"].ToString().ToUpper());
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return locs;
        }
        public static List<string> GetRelatedLocationNumbers(string companyCode, int localTypeId)
        {
            List<string> locs = new List<string>();
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = localTypeId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_GetRelatedLocations", prm);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    locs.Add(dr["LocationNumber"].ToString().ToUpper());
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return locs;
        }

        public static GuestAccountLocalTypeImportResult ProcessImport(string tempFileName, string companyCode, string currentLocationId, bool createLocal, bool loginCreate, SourceFileType sourceFileType, string fieldMappingsFile, List<GuestAccountLocalType> guestAccountLocalTypes, Common.API.Users currentUser = null, char delimiter = ',', bool quotedColumns = false)
        {
            Logger.Publish(Log.LogLevel.Debug, string.Format("Initiated Importing Guest Account File: {0} - {1}", tempFileName, companyCode));
            GuestAccountLocalTypeImportResult result = new GuestAccountLocalTypeImportResult();
            Configuration config = null;
            bool customAuthentication = false; ;
            PasswordStrength customPasswordMinStrength = PasswordStrength.Weak;
            int customPasswordMinLength = 6;
            int customPasswordMaxLength = 32;
            int successCount = 0;

            if (!string.IsNullOrWhiteSpace(currentLocationId))
            {
                config = new Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.SystemXml, Locations.GetLocation(currentLocationId));
            }

            try
            {
                //Get Location Settings - Online Ordering XML
                if (config != null)
                {
                    XmlElement authenticationXml = (XmlElement)config.Get().SelectSingleNode("/SYSTEM/ONLINEORDERING/AUTHENTICATION");
                    if (authenticationXml != null)
                    {
                        bool.TryParse(authenticationXml.GetAttribute("oocustomauthenticationenabled"), out customAuthentication);
                        Enum.TryParse(authenticationXml.GetAttribute("oopasswordstrength"), out customPasswordMinStrength);
                        int.TryParse(authenticationXml.GetAttribute("oopasswordminlength"), out customPasswordMinLength);
                        int.TryParse(authenticationXml.GetAttribute("oopasswordmaxlength"), out customPasswordMaxLength);
                        customPasswordMinStrength = (customPasswordMinStrength <= PasswordStrength.Weak) ? PasswordStrength.Weak : customPasswordMinStrength;
                    }
                }

                //create empty account xml, that way everything is added to it.
                XmlDocument accountsXml = new XmlDocument();
                accountsXml.LoadXml("<GUESTACCOUNTS />");

                ConflictResolution conflictRes = ConflictResolution.AddAndUpdate;
                Importer import = new Importer(ImportType.GuestAccount, sourceFileType, tempFileName, null, fieldMappingsFile, null, delimiter);

                import.QuotedColumns = quotedColumns;

                import.Convert();
                import.Validate();
                import.Merge(conflictRes, accountsXml);

                //get available locations to th user
                //DataSet dsLocations = Common.API.UserLocations.GetLocationsForCurrentUserAndCompany();

                //vars used in the loop below
                bool process;
                int count = 0;
                int skipCount = 0;
                int importErrorCount = 1;
                Common.API.GuestAccounts.GuestAccount guestAccount = null;
                Common.API.GuestAccounts.GuestAccountLocal affectedLocal = null;
                string email;
                string accountNumber;
                // decimal? usageAmount;
                decimal? incliningCredit;
                decimal? resetrewardpointsamount;
                decimal tmpAmount;
                bool guestAccountStatusChanged;

                string accountXmlStatus;
                DataTable importedAccountDataTable = new DataTable();
                importedAccountDataTable.Columns.Add("Email");
                importedAccountDataTable.Columns.Add("AccountNumber");
                importedAccountDataTable.Columns.Add("LocalTypeId");
                importedAccountDataTable.Columns.Add("LocalType");
                foreach (XmlElement accountXml in accountsXml.DocumentElement.ChildNodes)
                {
                    DataRow dr = importedAccountDataTable.Rows.Add();
                    foreach (XmlAttribute attr in accountXml.Attributes)
                    {
                        switch (attr.Name)
                        {
                            case "accountnumber":
                                dr["AccountNumber"] = $"{attr.Value}";
                                break;
                            case "email":
                                dr["Email"] = $"{attr.Value}";
                                break;
                            case "localtype":
                                dr["LocalType"] = $"{attr.Value}";
                                break;
                        }
                    }

                    if (guestAccountLocalTypes != null && guestAccountLocalTypes.Count > 0)
                    {
                        // if only one type passed in just use that
                        if (guestAccountLocalTypes.Count == 1)
                        {
                            if (guestAccountLocalTypes[0]?.LocalTypeId != null)
                            {
                                dr["LocalTypeId"] = guestAccountLocalTypes[0].LocalTypeId;
                                XmlAttribute attr = accountsXml.CreateAttribute("LocalTypeId");
                                attr.Value = dr["LocalTypeId"].ToString();
                                accountXml.Attributes.Append(attr);
                            }
                        }
                        else
                        {
                            dr["LocalTypeId"] = guestAccountLocalTypes.Find(x => x.DynamicLocalTypeName == dr["LocalType"].ToString())?.LocalTypeId;
                            XmlAttribute attr = accountsXml.CreateAttribute("LocalTypeId");
                            attr.Value = dr["LocalTypeId"].ToString();
                            accountXml.Attributes.Append(attr);
                        }
                    }
                }
                importedAccountDataTable.Columns.Remove("LocalType");
                DataSet foundGuests = GuestAccount.GetAccountsForUpdate(importedAccountDataTable, companyCode);

                //preload all the existing guest accounts and store for quick access
                Dictionary<string, GuestAccount> guestsByAccountNumber = new Dictionary<string, GuestAccount>();
                Dictionary<string, GuestAccount> guestsByEmail = new Dictionary<string, GuestAccount>();
                Dictionary<int, GuestAccount> guestsById = new Dictionary<int, GuestAccount>();
                GuestAccount ga;
                foreach (DataRow dr in foundGuests.Tables[0].Rows)
                {
                    ga = new GuestAccount(companyCode);
                    ga.LoadFromDataRow(dr, false);
                  
                    if (!string.IsNullOrWhiteSpace(ga.Email) && !guestsByEmail.ContainsKey(ga.Email.ToLower()))
                    {
                        guestsByEmail.Add(ga.Email.ToLower(), ga);
                    }
                    if (!guestsById.ContainsKey(ga.GuestAccountId))
                    {
                        guestsById.Add(ga.GuestAccountId, ga);
                    }
                }

                int guestAccountId = 0;
                foreach (DataRow dr in foundGuests.Tables[1].Rows)
                {
                    //evey addres...
                    guestAccountId = (int)dr["GuestAccountId"];
                    ga = guestsById[guestAccountId];
                    ga.Addresses.Add(new GuestAccountAddress(dr));
                }

                foreach (DataRow dr in foundGuests.Tables[2].Rows)
                {
                    //evey phone number...
                    guestAccountId = (int)dr["GuestAccountId"];
                    ga = guestsById[guestAccountId];
                    ga.PhoneNumbers.Add(new GuestAccountPhone(dr));
                }

                GuestAccount.LocationIdAndName locationInfo;
                foreach (DataRow dr in foundGuests.Tables[4].Rows)
                {
                    //every location
                    guestAccountId = (int)dr["GuestAccountId"];
                    ga = guestsById[guestAccountId];

                    string locationId = dr["LocationId"].ToString();
                    string locationName = dr["Name"].ToString();
                    if (GuestAccount.GuestAccountController.IsLocationValid(locationId))
                    {
                        ga.LocationIds.Add(locationId.ToUpper());

                        locationInfo = new GuestAccount.LocationIdAndName();
                        locationInfo.LocationId = locationId.ToUpper();
                        locationInfo.LocationName = locationName;
                        ga.LocationIdAndNames.Add(locationInfo);
                    }
                }

                foreach (DataRow dr in foundGuests.Tables[5].Rows)
                {
                    //evey chargeable account...
                    guestAccountId = (int)dr["GuestAccountId"];
                    ga = guestsById[guestAccountId];
                    if (ga.ChargeableLocalAccounts == null)
                    {
                        ga.ChargeableLocalAccounts = new List<GuestAccountLocal>();
                    }
                    ga.ChargeableLocalAccounts.Add(new GuestAccountLocal(dr));


                    // if only one type passed in just use that
                    if (guestAccountLocalTypes.Count == 1)
                    {
                        int targetGuestAccountLocalTypeId = guestAccountLocalTypes[0].LocalTypeId;
                        foreach (GuestAccountLocal gal in ga.ChargeableLocalAccounts)
                        {
                            if (gal.LocalTypeId == targetGuestAccountLocalTypeId
                                && !guestsByAccountNumber.ContainsKey(gal.AccountNumber))
                            {
                                guestsByAccountNumber.Add(gal.AccountNumber, ga);
                            }
                        }
                    }
                    else
                    {
                        // Find the matching account number row to get the local account type id we're matching on
                        // TODO: currently this means we can only support unique AccountNumbers, having duplicates or ones across multiple usage types will cause issues.
                        int targetGuestAccountTypeId = 0;
                        DataRow[] drTargetAccounts = importedAccountDataTable.Select($"AccountNumber = '{dr["AccountNumber"]}'");
                        if (drTargetAccounts.Length > 0)
                        {
                            int.TryParse((drTargetAccounts[0]["LocalTypeId"])?.ToString(), out targetGuestAccountTypeId);
                        }
                        foreach (GuestAccountLocal gal in ga.ChargeableLocalAccounts)
                        {
                            if (gal.LocalTypeId == targetGuestAccountTypeId
                                && !guestsByAccountNumber.ContainsKey(gal.AccountNumber))
                            {
                                guestsByAccountNumber.Add(gal.AccountNumber, ga);
                            }
                        }
                    }
                }

                int total = accountsXml.DocumentElement.ChildNodes.Count;
                List<Tuple<string, int>> totalImports = new List<Tuple<string, int>>();
                string totalImportString = string.Empty;
                if (guestAccountLocalTypes != null && guestAccountLocalTypes.Count > 0)
                {
                    foreach (GuestAccountLocalType type in guestAccountLocalTypes)
                    {
                        if (type?.Name != null)
                        {
                            Tuple<string, int> totalCount = new Tuple<string, int>(type.Name, 0);
                            totalImports.Add(totalCount);
                            totalImportString += $" { totalCount.Item1 }:{ totalCount.Item2 }";
                        }
                    }
                }
                else
                {
                    totalImportString = " No Guest Account Local Type";
                }
                Logger.Publish(Log.LogLevel.Informational, $"Importing guest account data. nodes: {total}, type:{ totalImportString }");
                foreach (XmlElement accountXml in accountsXml.DocumentElement.ChildNodes)
                {
                    count++;
                    if (count % 100 == 0)
                    {
                        // rebuild this string if more than one type
                        if (totalImports.Count > 0)
                        {
                            totalImportString = string.Empty;
                            foreach (Tuple<string, int> totalCount in totalImports)
                            {
                                totalImportString += $" { totalCount.Item1 }:{ totalCount.Item2 } ";
                            }
                        }
                        Logger.Publish(Log.LogLevel.Informational, $"Importing guest account data. type:{ totalImportString }. {count} of {total}. skipped:{skipCount}");
                    }
                    process = true; 
                    guestAccountStatusChanged = false;
                    email = accountXml.GetAttribute("email");
                    accountNumber = accountXml.GetAttribute("accountnumber");
                    accountXmlStatus = accountXml.GetAttribute("status").ToLower();

                    if (accountXmlStatus.ToLower() == "skip")
                    {
                        //skip this row completely when the status is skip
                        process = false;
                        skipCount++;
                        continue;
                    }

                    guestAccount = null;
                    affectedLocal = null;
                    incliningCredit = null;
                    resetrewardpointsamount = null;

                    if (!string.IsNullOrEmpty(email) && guestsByEmail.ContainsKey(email.ToLower()))
                    {
                        guestAccount = guestsByEmail[email.ToLower()];
                    }

                    if (guestAccount == null && !string.IsNullOrEmpty(accountNumber) && guestsByAccountNumber.ContainsKey(accountNumber))
                    {
                        guestAccount = guestsByAccountNumber[accountNumber];
                    }

                    if (guestAccount == null && (accountXmlStatus == "archived" || accountXmlStatus == "2"))
                        continue; //if account doesnt exist and new status is archived go to next record

                    if (guestAccount == null)
                    {
                        //new account to add
                        guestAccount = new GuestAccount(companyCode);
                        guestAccount.Email = accountXml.GetAttribute("email");
                    }


                    #region chargeableaccounts
                    if (createLocal)
                    {
                        int localTypeId;
                        int.TryParse(accountXml.GetAttribute("LocalTypeId"), out localTypeId);
                        GuestAccountLocalType createLocalType = guestAccountLocalTypes.Find(x => x.LocalTypeId == localTypeId);

                        if (createLocalType == null)
                        {
                            if (guestAccountLocalTypes.Count > 0)
                            {
                                result.ImportErrors.Add(importErrorCount, "Unable to verify chargeable account type in order to import chargeable accounts.");
                            }
                            else
                            {
                                result.ImportErrors.Add(importErrorCount, "Account type required in order to import chargeable accounts.");
                            }
                            importErrorCount++;
                            process = false;
                        }
                        else if(string.IsNullOrWhiteSpace(accountNumber))
                        {
                            result.ImportErrors.Add(importErrorCount, "Account number not provided and is required to import chargeable accounts.");
                            importErrorCount++;
                            process = false;
                        }
                        else
                        {
                            //check if the guest already has this account or if it is new
                            if (guestAccount.ChargeableLocalAccounts != null)
                            {
                                foreach (Common.API.GuestAccounts.GuestAccountLocal gaLocal in guestAccount.ChargeableLocalAccounts)
                                {
                                    if (gaLocal.AccountNumber == accountNumber && gaLocal.LocalTypeId == createLocalType.LocalTypeId && (gaLocal.Status == StatusType.Active || gaLocal.Status == StatusType.Locked))
                                    {
                                        //match!
                                        affectedLocal = gaLocal;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                guestAccount.ChargeableLocalAccounts = new List<Common.API.GuestAccounts.GuestAccountLocal>(1);
                                //add Attributes here to newly created LocalAccount
                                //AddAttributes(guestAccount.ChargeableLocalAccounts.First(), accountXml);
                            }

                            bool changed = false;

                            if (affectedLocal == null)
                            {
                                affectedLocal = new Common.API.GuestAccounts.GuestAccountLocal(guestAccount.GuestAccountId);
                                affectedLocal.AccountNumber = accountNumber;
                                affectedLocal.LocalTypeId = createLocalType.LocalTypeId;
                                affectedLocal.TypeUsageAmount = createLocalType.UsageAmount;
                                affectedLocal.UsageType = createLocalType.UsageType;

                                //pull the attribute values out of the xml and add to the collection of GuestAccountLocalAttribute
                                affectedLocal.AddAttributes(accountXml);

                                changed = true;
                            }
                            else
                            {
                                affectedLocal.AddAttributes(accountXml);
                                changed = true;
                            }

                            GuestAccountLocalType affectedType = GetById(companyCode, affectedLocal.LocalTypeId);
                            if (affectedType.IsPrimaryType)
                            {
                                affectedLocal.IsPrimaryAccountType = true;
                            }

                            if (accountXml.Attributes["pin"] != null && accountXml.GetAttribute("pin") != affectedLocal.Pin)
                            {
                                changed = true;
                                affectedLocal.Pin = accountXml.GetAttribute("pin");
                            }

                            DateTime expirationDate;
                            if (accountXml.Attributes["expirationdate"] != null && DateTime.TryParse(accountXml.GetAttribute("expirationdate"), out expirationDate))
                            {
                                if (expirationDate != affectedLocal.ExpirationDate)
                                {
                                    changed = true;
                                    affectedLocal.ExpirationDate = expirationDate;
                                }
                            }

                            if (affectedLocal.UsageType == Common.API.GuestAccounts.GuestAccountLocalUsageType.IncliningBalance)
                            {
                                if (accountXml.Attributes["usageamount"] != null)
                                {

                                    if (decimal.TryParse(accountXml.Attributes["usageamount"].Value, out tmpAmount))
                                    {
                                        affectedLocal.UsageAmount = tmpAmount;
                                    }
                                }


                                //check if the inclining account is having credit applied to it
                                if (affectedLocal.GuestAccountLocalId > 0 && accountXml.Attributes["incliningcredit"] != null)
                                {
                                    if (decimal.TryParse(accountXml.Attributes["incliningcredit"].Value, out tmpAmount))
                                    {
                                        if (currentUser != null)
                                        {
                                            if (currentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountIncliningBalanceCredit) == Common.Enumerations.PermissionRights.Full)
                                            {
                                                //save away the inclining credit! 
                                                incliningCredit = tmpAmount;
                                                Common.API.GuestAccounts.GuestAccountLocalActivity.AddActivity(companyCode,
                                                     affectedLocal.GuestAccountLocalId, Common.API.GuestAccounts.GuestAccountLocalActivityType.IncliningBalance_PartialPayoff,
                                                     incliningCredit, string.Empty, Common.API.GuestAccounts.ActivitySourceType.Import, null, null);
                                            }
                                            else
                                            {
                                                result.NotificationErrors.Add("You do not have permission to credit inclining balance accounts.");
                                            }
                                        }
                                        else
                                        {
                                            incliningCredit = tmpAmount;
                                            Common.API.GuestAccounts.GuestAccountLocalActivity.AddActivity(companyCode,
                                                 affectedLocal.GuestAccountLocalId, Common.API.GuestAccounts.GuestAccountLocalActivityType.IncliningBalance_PartialPayoff,
                                                 incliningCredit, string.Empty, Common.API.GuestAccounts.ActivitySourceType.Import, null, null);
                                        }
                                    }
                                }
                            }
                            else if (affectedLocal.UsageType == Common.API.GuestAccounts.GuestAccountLocalUsageType.DecliningBalance)
                            {
                                if (accountXml.Attributes["usageamount"] != null)
                                {
                                    if (decimal.TryParse(accountXml.Attributes["usageamount"].Value, out tmpAmount))
                                    {
                                        affectedLocal.UsageAmount = tmpAmount;
                                    }
                                }

                                //check if the declining account is being reset
                                if (accountXml.Attributes["decliningreset"] != null)
                                {
                                    if (decimal.TryParse(accountXml.Attributes["decliningreset"].Value, out tmpAmount))
                                    {
                                        if (currentUser != null)
                                        {
                                            if (currentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountDecliningBalanceAdjust) == Common.Enumerations.PermissionRights.Full)
                                            {
                                                //save away the declining reset amount
                                                incliningCredit = tmpAmount;
                                                if (affectedLocal.GuestAccountLocalId > 0)
                                                {
                                                    Common.API.GuestAccounts.GuestAccountLocalActivity.AddActivity(companyCode,
                                                         affectedLocal.GuestAccountLocalId, Common.API.GuestAccounts.GuestAccountLocalActivityType.DecliningBalance_Reset,
                                                         incliningCredit, string.Empty, Common.API.GuestAccounts.ActivitySourceType.Import, null, null);
                                                }
                                                else
                                                {
                                                    affectedLocal.PendingImportActivityQueue.Enqueue(
                                                        new GuestAccountLocalActivity(
                                                            companyCode,
                                                            affectedLocal.GuestAccountLocalId,
                                                            GuestAccountLocalActivityType.DecliningBalance_Reset,
                                                            incliningCredit,
                                                            string.Empty,
                                                            ActivitySourceType.Import,
                                                            null,
                                                            null
                                                            ));
                                                }
                                            }
                                            else
                                            {
                                                result.NotificationErrors.Add("You do not have permission to reset declining balance account amounts.");
                                            }
                                        }
                                        else
                                        {
                                            incliningCredit = tmpAmount;
                                            if (affectedLocal.GuestAccountLocalId > 0)
                                            {
                                                Common.API.GuestAccounts.GuestAccountLocalActivity.AddActivity(companyCode,
                                                     affectedLocal.GuestAccountLocalId, Common.API.GuestAccounts.GuestAccountLocalActivityType.DecliningBalance_Reset,
                                                     incliningCredit, string.Empty, Common.API.GuestAccounts.ActivitySourceType.Import, null, null);
                                            }
                                            else
                                            {
                                                affectedLocal.PendingImportActivityQueue.Enqueue(
                                                    new GuestAccountLocalActivity(
                                                        companyCode,
                                                        affectedLocal.GuestAccountLocalId,
                                                        GuestAccountLocalActivityType.DecliningBalance_Reset,
                                                        incliningCredit,
                                                        string.Empty,
                                                        ActivitySourceType.Import,
                                                        null,
                                                        null
                                                        ));
                                            }
                                        }
                                    }
                                }
                            }

                            // rewards point reset
                            if (!string.IsNullOrWhiteSpace(accountXml.GetAttribute("rewardpointsreset")))
                            {
                                // cannot set reward points to less then 0 or non-decimal so throw an error message
                                if (!decimal.TryParse(accountXml.GetAttribute("rewardpointsreset"), out tmpAmount))
                                {
                                    result.NotificationErrors.Add($"Invalid Reward Points value ({affectedLocal.AccountNumber}).");
                                }
                                else
                                {
                                    // if the amount is negative then throw an error message
                                    if (tmpAmount < 0)
                                    {
                                        result.NotificationErrors.Add($"Cannot reset Reward Points to negative values ({affectedLocal.AccountNumber}).");
                                    }
                                    // if we have a rewards program and the reset amount is >= 0
                                    else if (createLocalType.RewardsProgram != null && tmpAmount >= 0)
                                    {
                                        if (currentUser != null)
                                        {
                                            if (currentUser.GetRights(Common.Enumerations.Permissions.Accounts_ChargeableAccountRewardPointReset) == Common.Enumerations.PermissionRights.Full)
                                            {
                                                resetrewardpointsamount = tmpAmount;
                                                if (affectedLocal.GuestAccountLocalId > 0)
                                                {
                                                    Common.API.GuestAccounts.GuestAccountLocalActivity.AddActivity_RewardPointsReset(companyCode, affectedLocal.GuestAccountLocalId,
                                                        Common.API.GuestAccounts.GuestAccountLocalActivityType.RewardsPointReset, resetrewardpointsamount, "Resetting Reward Points",
                                                        Common.API.GuestAccounts.ActivitySourceType.Import, null, null);
                                                }
                                                else
                                                {
                                                    affectedLocal.PendingImportActivityQueue.Enqueue(
                                                        new GuestAccountLocalActivity(
                                                            companyCode,
                                                            affectedLocal.GuestAccountLocalId,
                                                            GuestAccountLocalActivityType.RewardsPointReset,
                                                            resetrewardpointsamount,
                                                            "Resetting Reward Points",
                                                            ActivitySourceType.Import,
                                                            null,
                                                            null
                                                            ));
                                                }
                                            }
                                            else
                                            {
                                                result.NotificationErrors.Add("You do not have permission to reset reward points.");
                                            }
                                        }
                                    }
                                }
                            }

                            if (accountXml.GetAttribute("status").Length > 0)
                            {
                                int statusInt = 0;
                                Common.API.GuestAccounts.StatusType status = StatusType.Active;
                                bool fail = true;
                                if (int.TryParse(accountXml.GetAttribute("status"), out statusInt))
                                {
                                    if (statusInt >= 0 && statusInt < 2)
                                    {
                                        status = (Common.API.GuestAccounts.StatusType)statusInt;
                                        fail = false;
                                    }
                                }
                                else if (Enum.TryParse<Common.API.GuestAccounts.StatusType>(accountXml.GetAttribute("status"), true, out status))
                                {
                                    fail = false;
                                }

                                if (!fail)
                                {
                                    affectedLocal.Status = status;//•	The status column always updates the GuestAccountLocal table
                                    //•	If the GuestAccount record has a GuestAccountLogin record then NEVER update the GuestAccount’s status  
                                    if (status == StatusType.Active && guestAccount.LoginAccount == null) //•	If status is “Active” set the GuestAccount to active
                                    {
                                        guestAccount.Status = status;
                                        guestAccountStatusChanged = true;
                                    }

                                    if (status == StatusType.Archived && guestAccount.LoginAccount == null)// •	If status is “Archived” and there are no other active GuestAccountLocal records then set the GuestAccount to archived as well
                                    {
                                        bool hasActive = false;

                                        foreach (GuestAccountLocal accountLocal in guestAccount.ChargeableLocalAccounts)
                                        {
                                            if (accountLocal.Status == StatusType.Active)
                                            {
                                                hasActive = true;
                                            }
                                        }

                                        if (!hasActive)
                                        {
                                            guestAccount.Status = status;
                                            guestAccountStatusChanged = true;
                                        }

                                    }

                                }


                                if (fail)
                                {
                                    result.ImportErrors.Add(importErrorCount, string.Format("Status of {0} is not valid. This field was not updated", accountXml.GetAttribute("status")));
                                    importErrorCount++;
                                }
                            }

                            if (accountXml.GetAttribute("status").Length > 0)
                            {
                                int statusInt = 0;
                                Common.API.GuestAccounts.StatusType status = StatusType.Active;
                                bool fail = true;
                                if (int.TryParse(accountXml.GetAttribute("status"), out statusInt))
                                {
                                    if (statusInt >= 0 && statusInt < 2)
                                    {
                                        status = (Common.API.GuestAccounts.StatusType)statusInt;
                                        fail = false;
                                    }
                                }
                                else if (Enum.TryParse<Common.API.GuestAccounts.StatusType>(accountXml.GetAttribute("status"), true, out status))
                                {
                                    fail = false;
                                }

                                if (!fail)
                                {
                                    affectedLocal.Status = status;//•	The status column always updates the GuestAccountLocal table
                                    //•	If the GuestAccount record has a GuestAccountLogin record then NEVER update the GuestAccount’s status  
                                    if (status == StatusType.Active && guestAccount.LoginAccount == null) //•	If status is “Active” set the GuestAccount to active
                                    {
                                        guestAccount.Status = status;
                                        guestAccountStatusChanged = true;
                                    }

                                    if (status == StatusType.Archived && guestAccount.LoginAccount == null)// •	If status is “Archived” and there are no other active GuestAccountLocal records then set the GuestAccount to archived as well
                                    {
                                        bool hasActive = false;

                                        foreach (GuestAccountLocal accountLocal in guestAccount.ChargeableLocalAccounts)
                                        {
                                            if (accountLocal.Status == StatusType.Active)
                                            {
                                                hasActive = true;
                                            }
                                        }

                                        if (!hasActive)
                                        {
                                            guestAccount.Status = status;
                                            guestAccountStatusChanged = true;
                                        }

                                    }

                                }


                                if (fail)
                                {
                                    result.ImportErrors.Add(count, string.Format("Status of {0} is not valid. This field was not updated", accountXml.GetAttribute("status")));
                                }
                            }

                            if (!changed)
                            {
                                affectedLocal = null;
                            }
                        }
                    }
                    #endregion

                    #region Login import
                    if (loginCreate)
                    {
                        bool isNewLogin = false;
                        string userName = accountXml.GetAttribute("username");
                        string tempPassword = accountXml.GetAttribute("password");

                        // set the username, use the email if needed
                        if (string.IsNullOrWhiteSpace(userName))
                        {
                            userName = accountXml.GetAttribute("email");
                        }

                        if (string.IsNullOrWhiteSpace(userName))
                        {
                            //if not creating local accounts then email is required. 
                            if (!createLocal)
                            {
                                result.ImportErrors.Add(importErrorCount, $"User name or email is required to create a new registered guest. {accountXml.GetAttribute("firstname")} {accountXml.GetAttribute("lastname")}");
                                importErrorCount++;
                                process = false;
                            }
                        }
                        else
                        {
                            if (guestAccount.LoginAccount == null)
                            {
                                guestAccount.LoginAccount = new Common.API.GuestAccounts.GuestAccountLogin();
                                isNewLogin = true;
                            }

                            // set the password, create temp Guid if needed
                            if (!string.IsNullOrWhiteSpace(tempPassword))
                            {
                                tempPassword = accountXml.GetAttribute("password");
                            }
                            else
                            {
                                tempPassword = Guid.NewGuid().ToString();
                            }

                            if (isNewLogin)
                            {
                                guestAccount.LoginAccount.UserName = userName;

                                if (customAuthentication)
                                {
                                    PasswordStrength newPasswordStrength = SecurityUtility.CheckPasswordStrength(tempPassword);
                                    if (tempPassword.Length < customPasswordMinLength)
                                    {
                                        result.ImportErrors.Add(importErrorCount, string.Format("\"Password\" for {0} length needs to be greater or equal to '{1}'.",
                                            userName, customPasswordMinLength));
                                        importErrorCount++;
                                        process = false;
                                    }
                                    else if (tempPassword.Length > customPasswordMaxLength)
                                    {
                                        result.ImportErrors.Add(importErrorCount, string.Format("\"Password\" for {0} length needs to be lesser or equal to '{1}'.",
                                            userName, customPasswordMaxLength));
                                        importErrorCount++;
                                        process = false;
                                    }
                                    else if (customPasswordMinStrength > newPasswordStrength)
                                    {
                                        result.ImportErrors.Add(importErrorCount, string.Format("\"Password\" for {0} strength '{1}' needs to be greater or equal to '{2}'.",
                                            userName, newPasswordStrength.ToString(), customPasswordMinStrength.ToString()));
                                        importErrorCount++;
                                        process = false;
                                    }
                                }

                                guestAccount.LoginAccount.Password = NEXTEP.Gateway.Common.API.GuestAccounts.Security.LockPassword(tempPassword, true);
                                guestAccount.LoginAccount.ChangePasswordOnNextLogin = true;
                            }
                        }
                    }
                    #endregion

                    #region Address
                    //update/add an address if one is passed in
                    if (accountXml.Attributes["address1"] != null)
                    {
                        string address1 = accountXml.GetAttribute("address1");

                        Common.API.GuestAccounts.GuestAccountAddress addressToMod = null;

                        if (guestAccount.Addresses.Count > 0)
                        {
                            addressToMod = guestAccount.Addresses[0];
                            foreach (Common.API.GuestAccounts.GuestAccountAddress address in guestAccount.Addresses)
                            {
                                if (address1 == address.Address1)
                                {
                                    addressToMod = address;
                                }
                            }
                        }

                        if (addressToMod == null)
                        {
                            addressToMod = new Common.API.GuestAccounts.GuestAccountAddress();
                            guestAccount.Addresses.Add(addressToMod);
                        }

                        addressToMod.Address1 = address1;
                        if (accountXml.Attributes["address2"] != null)
                        {
                            addressToMod.Address2 = accountXml.GetAttribute("address2");
                        }
                        if (accountXml.Attributes["city"] != null)
                        {
                            addressToMod.City = accountXml.GetAttribute("city");
                        }
                        if (accountXml.Attributes["state"] != null)
                        {
                            addressToMod.State = accountXml.GetAttribute("state");
                        }
                        if (accountXml.Attributes["postalcode"] != null)
                        {
                            addressToMod.PostalCode = accountXml.GetAttribute("postalcode");
                        }
                        guestAccount.ModifyAddress(addressToMod);
                    }
                    #endregion

                    #region Phone
                    if (accountXml.Attributes["phone"] != null)
                    {
                        string phoneNum = accountXml.GetAttribute("phone");
                        if (!string.IsNullOrWhiteSpace(phoneNum))
                        {
                            Common.API.GuestAccounts.GuestAccountPhone phoneToMod = null;

                            if (guestAccount.PhoneNumbers.Count > 0)
                            {
                                phoneToMod = guestAccount.PhoneNumbers[0];
                                foreach (Common.API.GuestAccounts.GuestAccountPhone phone in guestAccount.PhoneNumbers)
                                {
                                    if (phoneNum == phone.PhoneNumber)
                                    {
                                        phoneToMod = phone;
                                    }
                                }
                            }

                            if (phoneToMod == null)
                            {
                                phoneToMod = new Common.API.GuestAccounts.GuestAccountPhone();
                                guestAccount.PhoneNumbers.Add(phoneToMod);
                            }

                            phoneToMod.PhoneNumber = phoneNum;
                            phoneToMod.Type = Common.API.GuestAccounts.PhoneType.Mobile;

                            guestAccount.ModifyPhone(phoneToMod);
                        }
                    }
                    #endregion

                    #region top level GuestAccount fields
                    if (accountXml.Attributes["gender"] != null && accountXml.GetAttribute("gender").Length > 0)
                    {
                        if (accountXml.GetAttribute("gender").ToLower() == "male")
                        {
                            guestAccount.Gender = Common.API.GuestAccounts.GenderType.Male;
                        }
                        else if (accountXml.GetAttribute("gender").ToLower() == "female")
                        {
                            guestAccount.Gender = Common.API.GuestAccounts.GenderType.Female;
                        }
                        else
                        {
                            int genderInt;
                            if (int.TryParse(accountXml.GetAttribute("gender"), out genderInt))
                            {
                                if (genderInt >= 0 && genderInt <= 2)
                                {
                                    guestAccount.Gender = (Common.API.GuestAccounts.GenderType)genderInt;
                                }
                            }
                        }
                    }

                    if (accountXml.Attributes["dateofbirth"] != null)
                    {
                        DateTime birth;
                        if (DateTime.TryParse(accountXml.GetAttribute("dateofbirth"), out birth))
                        {
                            guestAccount.DateOfBirth = birth;
                        }
                        else if (!string.IsNullOrEmpty(accountXml.GetAttribute("dateofbirth")))
                        {
                            result.ImportErrors.Add(importErrorCount, string.Format("Date of birth of : {0} is not valid. This field was not updated", accountXml.GetAttribute("dateofbirth")));
                            importErrorCount++;
                        }
                    }

                    //If “registered guest” is checked: 
                    //•	The status column always updates the status on the GuestAccount table
                    if (loginCreate && !guestAccountStatusChanged)
                    {
                        if (accountXml.GetAttribute("status").Length > 0)
                        {
                            int statusInt = 0;
                            Common.API.GuestAccounts.StatusType status;
                            bool fail = true;
                            if (int.TryParse(accountXml.GetAttribute("status"), out statusInt))
                            {
                                if (statusInt >= 0 && statusInt < 2)
                                {
                                    guestAccount.Status = (Common.API.GuestAccounts.StatusType)statusInt;
                                    fail = false;
                                }
                            }
                            else if (Enum.TryParse<Common.API.GuestAccounts.StatusType>(accountXml.GetAttribute("status"), true, out status))
                            {
                                guestAccount.Status = status;
                                fail = false;
                            }

                            if (fail)
                            {
                                result.ImportErrors.Add(importErrorCount, string.Format("Login Create: Status of {0} is not valid. This field was not updated", accountXml.GetAttribute("status")));
                                importErrorCount++;
                            }
                        }
                    }

                    if (accountXml.Attributes["company"] != null)
                    {
                        guestAccount.Company = accountXml.GetAttribute("company");
                    }

                    if (accountXml.Attributes["companyemployeeid"] != null)
                    {
                        guestAccount.CompanyEmployeeId = accountXml.GetAttribute("companyemployeeid");
                    }

                    if (accountXml.Attributes["firstname"] != null)
                    {
                        //Temp fix for quoted column with Last, First. Remove the quotes.
                        string firstName = accountXml.GetAttribute("firstname");
                        guestAccount.FirstName = firstName.Replace("\"", "");
                    }

                    if (accountXml.Attributes["lastname"] != null)
                    {
                        guestAccount.LastName = accountXml.GetAttribute("lastname");
                    }

                    if (accountXml.Attributes["notes"] != null)
                    {
                        guestAccount.Notes = accountXml.GetAttribute("notes");
                    }

                    if (accountXml.Attributes["email"] != null && !string.IsNullOrWhiteSpace(accountXml.GetAttribute("email")))
                    {
                        guestAccount.Email = accountXml.GetAttribute("email");
                    }
                    #endregion

                    if (process)
                    {
                        try
                        {
                            guestAccount.Source = Common.API.GuestAccounts.SourceType.Mynextep;
                            guestAccount.Save(currentLocationId, false);

                            if (affectedLocal != null)
                            {
                                affectedLocal.GuestAccountId = guestAccount.GuestAccountId;
                                affectedLocal.Save(companyCode);
                                if (affectedLocal.PendingImportActivityQueue.Count > 0)
                                {
                                    affectedLocal.ProcessImportActivityQueue();
                                }
                                result.GuestAccountLocalIDsUpdated.Add(affectedLocal.GuestAccountLocalId);
                            }

                            successCount++;

                            if (!string.IsNullOrWhiteSpace(accountXml.GetAttribute("associatedid")) && !string.IsNullOrWhiteSpace(accountXml.GetAttribute("associatedidtype")))
                            {
                                Common.API.GuestAccounts.GuestAccountAlternateIdentifier.Import(companyCode,
                                                                                                accountXml.GetAttribute("associatedid"),
                                                                                                guestAccount.GuestAccountId,
                                                                                                accountXml.GetAttribute("associatedidtype"));
                            }

                        }
                        catch (Common.Exceptions.BusinessRuleException bex)
                        {
                            foreach (string ruleError in bex.RuleErrors)
                            {
                                result.ImportErrors.Add(importErrorCount, ruleError);
                                importErrorCount++;
                            }
                        }
                        catch (Exception exception)
                        {
                            Common.API.Logger.Publish(exception);
                            result.ImportErrors.Add(importErrorCount, exception.Message);
                            importErrorCount++;
                        }
                    }


                }


                //if importing under a specific type. Publish the updates down to each of those locations. 
                if (guestAccountLocalTypes != null)
                {
                    foreach (GuestAccountLocalType publishType in guestAccountLocalTypes)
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
                Log.Logger.Publish(ex);
                throw; //let error fall through for the UI to manage.
            }
            finally
            {
                //delete temp directory and file 
                try
                {
                    File.Delete(tempFileName);
                }
                catch { }
            }

            result.SuccessCount = successCount;
            return result;
        }

        /// <summary>
        /// main process to import reasonCodes to DB
        /// </summary>
        /// <param name="tempFileName"></param>
        /// <param name="companyCode"></param>
        /// <param name="sourceFileType"></param>
        /// <param name="fieldMappingsFile"></param>
        /// <param name="localTypeId"></param>
        /// <param name="currentUser"></param>
        /// <param name="delimiter"></param>
        /// <param name="quotedColumns"></param>
        /// <returns></returns>
        public static GuestAccountLocalReasonCodeImportResult ProcessReasonCodeImport(string tempFileName, string companyCode, SourceFileType sourceFileType, string fieldMappingsFile, int guestAccountLocalTypeId, Common.API.Users currentUser = null, char delimiter = ',', bool quotedColumns = false)
        {
            Logger.Publish(Log.LogLevel.Debug, string.Format("Initiated Importing Reason Code File: {0} - {1}", tempFileName, companyCode));
            var result = new GuestAccountLocalReasonCodeImportResult();
            int successCount = 0;
            var tableAddedItem = new Dictionary<string, string>();
            var duplicatedCodes = new List<string>();
            try
            {
                //create empty account xml, that way everything is added to it.
                XmlDocument reasonCodesXml = new XmlDocument();
                reasonCodesXml.LoadXml("<REASONCODES />");

                ConflictResolution conflictRes = ConflictResolution.AddOnly;
                Importer import = new Importer(ImportType.ReasonCodes, sourceFileType, tempFileName, null, fieldMappingsFile, null, delimiter);

                import.QuotedColumns = quotedColumns;

                import.Convert();
                import.Validate();
                import.Merge(conflictRes, reasonCodesXml);

                var reasoncodesInfo = XDocument.Load(new StringReader(reasonCodesXml.DocumentElement.OuterXml));

                var reasoncodes = from item in reasoncodesInfo.Descendants("R")
                                  where item.Attribute("code") != null && (string)item.Attribute("code") != "nxt-sample1" //skip Sample row found                             
                                  select new 
                                  {
                                      Code = FormatReasonCode((string)item.Attribute("code"), REASONCODE_CODE_MAXLENGTH),
                                      Text = FormatReasonCode((string)item.Attribute("description"), REASONCODE_TEXT_MAXLENGTH),
                                  };
                //Skip duplicated records from importing batch
                var unduplicatedReasonCodes = from reasoncode in reasoncodes
                        group reasoncode by reasoncode.Code.Trim().ToLower() into g
                        let count = g.Count()
                        orderby count descending
                        select new 
                        { 
                            Code = g.First().Code,
                            Text = g.First().Text,
                        };

                if (unduplicatedReasonCodes.Count() > 0)
                {
                    DataTable importedReasonCodeTable = new DataTable();
                    importedReasonCodeTable.Columns.Add("LocalTypeId");
                    importedReasonCodeTable.Columns.Add("Code");
                    importedReasonCodeTable.Columns.Add("Text");
                    importedReasonCodeTable.Columns.Add("UserId");

                    foreach (var item in unduplicatedReasonCodes)
                    {
                        DataRow dr = importedReasonCodeTable.Rows.Add();
                        dr["Code"] = item.Code.Trim();
                        dr["Text"] = item.Text.Trim();
                        dr["LocalTypeId"] = guestAccountLocalTypeId;
                        dr["UserId"] = currentUser.UserId;
                    }

                    var duplicatedReasonCodes = ImportReasonCodesToDB(importedReasonCodeTable, companyCode, ref successCount);
                    duplicatedCodes = duplicatedReasonCodes;
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                throw; //let error fall through for the UI to manage.
            }
            finally
            {
                //delete temp directory and file 
                try
                {
                    File.Delete(tempFileName);
                }
                catch { }
            }

            result.SuccessCount = successCount;
            result.DuplicatedReasonCodes = duplicatedCodes;

            if (successCount > 0)
            {
                GuestAccountLocal.PublishTypeChanges(companyCode, guestAccountLocalTypeId);
            }
            return result;
        }

        private static string FormatReasonCode(string value, int maxLength)
        {
            var text = value.Trim();
           return text.Length <= maxLength ? text : text.Substring(0, maxLength).Trim();
        }

        /// <summary>
        /// Import reasonCodes to DB, return duplicated codes
        /// </summary>
        /// <param name="importedReasonCodes"></param>
        /// <param name="companyCode"></param>
        /// <param name="successCount"></param>
        /// <returns></returns>
        public static List<string> ImportReasonCodesToDB(DataTable importedReasonCodes, string companyCode, ref int successCount)
        {
            var ds = new DataSet();
            var duplicatedCode = new List<string>();
            using (SqlConnection conn = GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {

                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@ImportReasonCodes", SqlDbType.Structured);

                prm[0].Value = importedReasonCodes;

                ds = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "GuestAccountLocalType_ImportReasonCode", prm);

                Log.Logger.Publish(Log.LogLevel.Informational, $"{companyCode} - Begin querying reasoncode for importing. rows: {importedReasonCodes.Rows.Count}");

                DataTable reasonCodes = ds.Tables[0];
                DataTable importedCountTable = ds.Tables[1];

                var query = from item in reasonCodes.AsEnumerable()
                        select item.Field<string>("Code");
                duplicatedCode = query.ToList();

                var importedCount = (from item in importedCountTable.AsEnumerable()
                                         select (int)item[0]).FirstOrDefault();
                successCount = importedCount;
                Log.Logger.Publish(Log.LogLevel.Informational, $"{companyCode} - Completed querying records for importing. found: {successCount}");
                return duplicatedCode;
    }
        }

        public void AddReasonCode(string companyCode, int guestAccountLocalTypeId, string rcCode, string rcText)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[1] = new SqlParameter("@Code", SqlDbType.VarChar, 50);
                prm[2] = new SqlParameter("@Text", SqlDbType.VarChar, 256);
                prm[3] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);

                prm[0].Value = guestAccountLocalTypeId;
                prm[1].Value = rcCode;
                prm[2].Value = rcText;
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                int ret = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_AddReasonCode", prm);

                GuestAccountLocal.PublishTypeChanges(companyCode, guestAccountLocalTypeId);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public void UpdateReasonCode(string companyCode, GuestAccountLocalTypeReasonCode reasonCode)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@ID", SqlDbType.Int);
                prm[1] = new SqlParameter("@Text", SqlDbType.VarChar, 256);
                prm[2] = new SqlParameter("@IsArchived", SqlDbType.Bit);
                prm[3] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);

                prm[0].Value = reasonCode.GuestAccountLocalTypeLocationReasonCodeId;
                prm[1].Value = reasonCode.Text;
                prm[2].Value = reasonCode.IsArchived;
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                int ret = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_UpdateReasonCode", prm);

                GuestAccountLocal.PublishTypeChanges(companyCode, reasonCode.GuestAccountLocalTypeId);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public bool CheckReasonCodeExisting(string companyCode, int guestAccountLocalTypeId, string reasonCode)
        {
            var result = GetLocalTypeReasonCodes(companyCode, guestAccountLocalTypeId, reasonCode);
            return result.Count > 0;
        }

        public List<GuestAccountLocalTypeReasonCode> GetLocalTypeReasonCodes(string companyCode, int guestAccountLocalTypeId, string reasonCode = null)
        {
            List<GuestAccountLocalTypeReasonCode> list = new List<GuestAccountLocalTypeReasonCode>();

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalTypeId;
                prm[1] = new SqlParameter("@ReasonCode", SqlDbType.VarChar, 50);
                if (reasonCode != null)
                {
                    prm[1].Value = reasonCode;
                }
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_GetReasonCodes", prm);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    GuestAccountLocalTypeReasonCode ReasonCode = new GuestAccountLocalTypeReasonCode();
                    if (!string.IsNullOrWhiteSpace(dr["GuestAccountLocalTypeLocationReasonCodeId"].ToString()))
                    {
                        ReasonCode.GuestAccountLocalTypeLocationReasonCodeId = int.Parse(dr["GuestAccountLocalTypeLocationReasonCodeId"].ToString());
                    }
                    if (!string.IsNullOrWhiteSpace(dr["GuestAccountLocalTypeId"].ToString()))
                    {
                        ReasonCode.GuestAccountLocalTypeId = int.Parse(dr["GuestAccountLocalTypeId"].ToString());
                    }
                    if (!string.IsNullOrWhiteSpace(dr["Text"].ToString()))
                    {
                        ReasonCode.Text = dr["Text"].ToString();
                    }
                    if (!string.IsNullOrWhiteSpace(dr["Code"].ToString()))
                    {
                        ReasonCode.Code = dr["Code"].ToString();
                    }
                    if (!string.IsNullOrWhiteSpace(dr["IsArchived"].ToString()))
                    {
                        ReasonCode.IsArchived = bool.Parse(dr["IsArchived"].ToString());
                    }
                    list.Add(ReasonCode);
                }

            }
            finally
            {
                sqlConn.Close();
            }

            return list;
        }

        public List<GuestAccountLocalTypeReasonCode> SearchLocalTypeReasonCodes(string companyCode, int guestAccountLocalTypeId, string searchString)
        {
            List<GuestAccountLocalTypeReasonCode> list = new List<GuestAccountLocalTypeReasonCode>();

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalTypeId;
                prm[1] = new SqlParameter("@SearchString", SqlDbType.VarChar, 256);
                if (searchString != null && !string.IsNullOrWhiteSpace(searchString.Trim()))
                {
                    prm[1].Value = searchString;
                }
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_SearchReasonCodes", prm);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    GuestAccountLocalTypeReasonCode ReasonCode = new GuestAccountLocalTypeReasonCode();
                    if (!string.IsNullOrWhiteSpace(dr["GuestAccountLocalTypeLocationReasonCodeId"].ToString()))
                    {
                        ReasonCode.GuestAccountLocalTypeLocationReasonCodeId = int.Parse(dr["GuestAccountLocalTypeLocationReasonCodeId"].ToString());
                    }
                    if (!string.IsNullOrWhiteSpace(dr["GuestAccountLocalTypeId"].ToString()))
                    {
                        ReasonCode.GuestAccountLocalTypeId = int.Parse(dr["GuestAccountLocalTypeId"].ToString());
                    }
                    if (!string.IsNullOrWhiteSpace(dr["Text"].ToString()))
                    {
                        ReasonCode.Text = dr["Text"].ToString();
                    }
                    if (!string.IsNullOrWhiteSpace(dr["Code"].ToString()))
                    {
                        ReasonCode.Code = dr["Code"].ToString();
                    }
                    if (!string.IsNullOrWhiteSpace(dr["IsArchived"].ToString()))
                    {
                        ReasonCode.IsArchived = bool.Parse(dr["IsArchived"].ToString());
                    }
                    list.Add(ReasonCode);
                }

            }
            finally
            {
                sqlConn.Close();
            }

            return list;
        }

        public void LinkToAccountType(string companyCode, int primaryTypeId, int secondaryTypeId)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@PrimaryLocalTypeId", SqlDbType.Int);
                prm[1] = new SqlParameter("@SecondaryLocalTypeId", SqlDbType.Int);
                prm[2] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);

                prm[0].Value = primaryTypeId;
                prm[1].Value = secondaryTypeId;
                prm[2].Value = Users.GetCurrentLoggedInUserId();

                int ret = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_LinkToSecondaryType", prm);

                GuestAccountLocal.PublishTypeChanges(companyCode, primaryTypeId);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public void UpdateLinkedSecondaryType(string companyCode, int primaryLocalTypeId, LinkedSecondaryLocalType secondaryLocalType)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@PrimaryLocalTypeId", SqlDbType.Int);
                prm[1] = new SqlParameter("@SecondaryLocalTypeId", SqlDbType.Int);
                prm[2] = new SqlParameter("@IsArchived", SqlDbType.Bit);
                prm[3] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);

                prm[0].Value = primaryLocalTypeId;
                prm[1].Value = secondaryLocalType.LocalTypeId;
                prm[2].Value = secondaryLocalType.IsArchived;
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                int ret = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_UpdateLinkedSecondaryAccountType", prm);

                GuestAccountLocal.PublishTypeChanges(companyCode, primaryLocalTypeId);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public List<LinkedSecondaryLocalType> GetLinkedSecondaryLocalTypes(string companyCode, int primaryLocalTypeId)
        {
            List<LinkedSecondaryLocalType> list = new List<LinkedSecondaryLocalType>();

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@PrimaryLocalTypeId", SqlDbType.Int)
                {
                    Value = primaryLocalTypeId
                };

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_GetLinkedSecondaryAcctTypes", prm);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        LinkedSecondaryLocalType localType = new LinkedSecondaryLocalType
                        {
                            LocalTypeId = Convert.ToInt32(dr["LocalTypeId"].ToString()),
                            Name = dr["Name"].ToString(),
                            IsArchived = Convert.ToBoolean(dr["IsArchived"].ToString())
                        };

                        list.Add(localType);
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return list;
        }

        public static bool IsALinkedSecondaryType(string companyCode, int localtypeid)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocalTypeId", SqlDbType.Int)
                {
                    Value = localtypeid
                };

                return Convert.ToBoolean(SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalType_IsALinkedSecondaryType", prm));
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// using the guestAccountLocalId, this method will look up the program for the local record's account type and return it if it setup
        /// </summary>
        /// <returns></returns>
        public static Rewards.Programs.BaseRewardsProgram GetRewardsProgramForLocalId(string companyCode, int guestAccountLocalId)
        {
            int? rewardsProgramId = null;
            XElement rewardsSettings = null;

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@GuestAccountLocalId", SqlDbType.Int);
                prm[0].Value = guestAccountLocalId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocal_GetRewardsProgram", prm);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    if (dr["RewardsProgramId"] != DBNull.Value
                        && dr["RewardsProgramSettings"] != DBNull.Value)
                    {
                        rewardsProgramId = Convert.ToInt32(dr["RewardsProgramId"]);
                        rewardsSettings = XElement.Parse(dr["RewardsProgramSettings"].ToString());
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }

            if (rewardsProgramId != null && rewardsSettings != null)
            {
                Rewards.RewardsProgramType programType = (Rewards.RewardsProgramType)rewardsProgramId.Value;
                return Rewards.RewardsProgramManager.GetProgram(programType, rewardsSettings, companyCode);
            }

            return null;
        }
    }

    public interface IGuestAccountLocalType
    {
        string GetLocationAndDiscount(string CompanyCode, string locationCode);
    }
}
