using System;
using System.Data;
using System.Data.SqlClient;
using System.Xml;
using Dapper;
using NEXTEP.Gateway.Common.Utilities;
using static NEXTEP.Gateway.Common.API.GuestAccounts.GuestAccountLocalTypeLocationAutomationSetting;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalTypeLocation
    {
        public int GuestAccountLocalTypeLocationId { get; set; }
        public int LocalTypeId { get; set; }
        public Guid LocationId { get; set; }
        public DateTime InsertDate { get; set; }
        public Guid LastChangedUserId { get; set; }
        public DateTime LastChangedDate { get; set; }
        public decimal? IncliningDailyBalanceOverride { get; set; }
        public string PriceLevel { get; set; }
        public Guid DiscountId { get; set; }

        public GuestAccountLocalTypeLocation(int guestAccountLocalTypeLocationid)
        {
            GuestAccountLocalTypeLocationId = guestAccountLocalTypeLocationid;
        }

        public GuestAccountLocalTypeLocation()
        {

        }

        public static GuestAccountLocalTypeLocation GetByLocationAndType(int guestAccountLocalTypeId, Guid locationId, string companyCode)
        {
            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@LocationId", locationId);
                parameters.Add("@GuestAccountLocalTypeId", guestAccountLocalTypeId);

                GuestAccountLocalTypeLocation guestAccountLocalTypeLocation = myTransactionDB.QueryFirstOrDefault<GuestAccountLocalTypeLocation>("GuestAccountLocalTypeLocation_GetByLocationAndType", parameters, commandType: CommandType.StoredProcedure);
                return guestAccountLocalTypeLocation;
            }
        }

        public static GuestAccountLocalTypeLocation Get(int guestaccountLocalTypeLocationId, string companyCode)
        {
            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@GuestAccountLocalTypeLocationId", guestaccountLocalTypeLocationId);

                GuestAccountLocalTypeLocation guestAccountLocalTypeLocation = myTransactionDB.QueryFirstOrDefault<GuestAccountLocalTypeLocation>("GuestAccountLocalTypeLocation_Get", parameters, commandType: CommandType.StoredProcedure);
                return guestAccountLocalTypeLocation;
            }
        }

        public GuestAccountLocalTypeLocationAutomationSetting ImportSetting(string companyCode)
        {
            return GetImportExportSetting(companyCode, FileActionType.Import);
        }
        public GuestAccountLocalTypeLocationAutomationSetting ExportSetting(string companyCode)
        {
            return GetImportExportSetting(companyCode, FileActionType.Export);
        }

        public GuestAccountLocalTypeLocationAutomationSetting VoucherImportSetting(string companyCode)
        {
            return GetImportExportSetting(companyCode, FileActionType.VoucherImport);
        }

        private GuestAccountLocalTypeLocationAutomationSetting GetImportExportSetting(string companyCode, FileActionType actionType)
        {
            GuestAccountLocalTypeLocationAutomationSetting result = null;
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@GuestAccountLocalTypeLocationId", SqlDbType.Int);
                prm[0].Value = GuestAccountLocalTypeLocationId;
                prm[1] = new SqlParameter("@AutomationType", SqlDbType.Int);
                prm[1].Value = actionType;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeLocation_GetImportExportSetting", prm);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    XmlDocument rulesXml = new XmlDocument();
                    DataRow dr = ds.Tables[0].Rows[0];
                    bool enableEncryptedImport = bool.TryParse(dr["EnableEncryptedImport"].ToString(), out enableEncryptedImport) ? enableEncryptedImport : false;

                    result = new GuestAccountLocalTypeLocationAutomationSetting(null, string.Empty, companyCode);
                    result.GuestAccountLocalTypeLocationId = Convert.ToInt32(dr["GuestAccountLocalTypeLocationId"]);
                    result.FileActionType = (FileActionType)Convert.ToInt32(dr["AutomationType"]);
                    result.FileFormat = dr["FileFormat"].ToString();
                    result.FileNameFormat = dr["FileNameFormat"].ToString();
                    result.FTPPassword = dr["FTPPassword"].ToString();
                    result.FTPPath = dr["FTPPath"].ToString();
                    result.FTPUserName = dr["FTPUserName"].ToString();
                    result.EnableEncryptedImport = enableEncryptedImport;
                    result.ScheduleJobId = dr["ScheduleJobId"] == DBNull.Value ? null : (int?)Convert.ToInt32(dr["ScheduleJobId"]);
                    result.IsScheduleEnabled = Convert.ToBoolean(dr["IsScheduleEnabled"]);
                
                    result.FtpType = (FTPType)Convert.ToInt32(dr["FtpType"]);
                    if (actionType != FileActionType.VoucherImport)
                    {
                        rulesXml.LoadXml(dr["Rules"].ToString());
                        result.ResetInclining = Convert.ToBoolean(dr["ResetInclining"]);
                        result.Rules = rulesXml;
                    }
                    result.GuestAccountLocalTypeAutomationSettingsId = int.Parse(dr["GuestAccountLocalTypeAutomationSettingsId"].ToString());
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

            return result;
        }


        public XmlDocument RulesByLocalTypeId(string companyCode, int localTypeId, FileActionType fileActionType)
        {
            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);
            XmlDocument rulesXml = new XmlDocument();
            try
            {
                
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@GuestAccountLocalTypeId", SqlDbType.Int);
                prm[0].Value = localTypeId;
                prm[1] = new SqlParameter("@AutomationType", SqlDbType.Int);
                prm[1].Value = (int)fileActionType;

                string rulesXmlString= (string)SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GuestAccountLocalTypeLocation_GetExportImportRules", prm);
                if(!String.IsNullOrWhiteSpace(rulesXmlString))
                {
                    rulesXml.LoadXml(rulesXmlString);
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return rulesXml;
        }

        public bool AddIncliningDailyBalanceOverride(decimal? incliningDailyBalanceOverride, int guestAccountLocalTypeLocationId, string companyCode)
        {
            bool success = false;

            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@GuestAccountLocalTypeLocationId", guestAccountLocalTypeLocationId);
                parameters.Add("@IncliningDailyBalanceOverride", incliningDailyBalanceOverride, DbType.Currency);

                myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeLocation_AddIncliningDailyBalanceOverride", parameters, commandType: CommandType.StoredProcedure);

                success = true;
            }

            return success;
        }

        public bool AddPriceLevel(string selectedPriceLevel, int guestAccountLocalTypeLocationId, string companyCode)
        {
            bool success = false;

            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@GuestAccountLocalTypeLocationId", guestAccountLocalTypeLocationId);
                parameters.Add("@PriceLevel", selectedPriceLevel);

                myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeLocation_AddPriceLevel", parameters, commandType: CommandType.StoredProcedure);

                success = true;
            }

            return success;
        }

        public bool AddDiscount(Guid selectedDiscount, int guestAccountLocalTypeLocationId, string companyCode)
        {
            bool success = false;

            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@GuestAccountLocalTypeLocationId", guestAccountLocalTypeLocationId);
                parameters.Add("@DiscountId", selectedDiscount);

                myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeLocation_AddDiscount", parameters, commandType: CommandType.StoredProcedure);

                success = true;
            }

            return success;
        }
        public bool RemoveDiscount(int guestAccountLocalTypeLocationId, string companyCode)
        {
            bool success = false;

            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@GuestAccountLocalTypeLocationId", guestAccountLocalTypeLocationId);

                myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeLocation_RemoveDiscount", parameters, commandType: CommandType.StoredProcedure);

                success = true;
            }

            return success;
        }
    }
}
