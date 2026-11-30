using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API.ThirdPartyMenuSync
{
    /// <summary>
    /// Represents DB data for third party sync runs
    /// </summary>
    public class ThirdPartyMenuSyncRun
    {
        public int ThirdPartyMenuSyncRunId { get; private set; }

        private string CompanyId { get; set; }

        private readonly string thirdPartyMenuSyncRunIdColumnName = "ThirdPartyMenuSyncRunId";
        private readonly string thirdPartyMenuSyncFieldTypeColumnName = "FieldType";
        private readonly string thirdPartyMenuSyncOriginalValueColumnName = "OriginalValue";
        private readonly string thirdPartyMenuSyncNewValueColumnName = "NewValue";
        private readonly string thirdPartyMenuSyncPOSIDColumnName = "POSID";

        public ThirdPartyMenuSyncRun(string companyId)
        {
            CompanyId = companyId;
        }

        public bool IsRunning(Guid locationId, int? thirdPartyMenuSyncSettingsRunId)
        {
            //the risk of running a sync while another is running is higher than the risk of not running one when it should be run.
            //for this reason, default return value of true in case an unexpected issue occurs while verifying run status.
            bool isRunning = true;

            using (SqlConnection conn = new SqlConnection(Database.GetTransDBConnectionString(CompanyId)))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier)
                    {
                        Value = locationId
                    };
                    prm[1] = new SqlParameter("@ThirdPartyMenuSyncRunId", SqlDbType.Int);
                    if (thirdPartyMenuSyncSettingsRunId.HasValue)
                    {
                        prm[1].Value = thirdPartyMenuSyncSettingsRunId.Value;
                    }
                    isRunning = (bool)SqlHelper.ExecuteScalar(conn, CommandType.StoredProcedure, "ThirdPartyMenuSync_IsRunning", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }
            return isRunning;
        }

        public bool IsRunning(Guid locationId)
        {
            return IsRunning(locationId, null);
        }

        public void SaveResult(int thirdPartyMenuSyncRunId, int result)
        {
            using (SqlConnection conn = new SqlConnection(Database.GetTransDBConnectionString(CompanyId)))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[3];
                    prm[0] = new SqlParameter("@ThirdPartyMenuSyncRunId", SqlDbType.Int)
                    {
                        Value = thirdPartyMenuSyncRunId
                    };
                    prm[1] = new SqlParameter("@CompletionDate", SqlDbType.DateTime)
                    {
                        Value = DateTime.Now
                    };
                    prm[2] = new SqlParameter("@Result", SqlDbType.Int)
                    {
                        Value = result
                    };
                    
                    SqlHelper.ExecuteScalar(conn, CommandType.StoredProcedure, "ThirdPartyMenuSync_SaveResult", prm);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }
        }

        public bool Add(int thirdPartyMenuSyncSettingsId, int source, DateTime insertDate, string userId)
        {
            bool success = false;
            using (SqlConnection conn = new SqlConnection(Database.GetTransDBConnectionString(CompanyId)))
            {
                try
                {
                    SqlParameter[] prm = new SqlParameter[5];
                    prm[0] = new SqlParameter("@ThirdPartyMenuSyncSettingsId", SqlDbType.Int)
                    {
                        Value = thirdPartyMenuSyncSettingsId
                    };
                    prm[1] = new SqlParameter("@Source", SqlDbType.Int)
                    {
                        Value = source
                    };
                    prm[2] = new SqlParameter("@InsertDate", SqlDbType.DateTime)
                    {
                        Value = insertDate
                    };
                    prm[3] = new SqlParameter("@userId", SqlDbType.UniqueIdentifier)
                    {
                        IsNullable = true
                    };
                    if (!string.IsNullOrEmpty(userId))
                    {
                        prm[3].Value = new Guid(userId);
                    }
                    prm[4] = new SqlParameter("@ThirdPartyMenuSyncRunId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };

                    SqlHelper.ExecuteScalar(conn, CommandType.StoredProcedure, "ThirdPartyMenuSync_Add", prm);
                    this.ThirdPartyMenuSyncRunId = (int)prm[4].Value;
                    success = true;

                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }
            return success;
        }

        public DataTable GetHistory(string CompanyId, string LocationId, DateTime startDate, DateTime endDate)
        {
            DataTable historyTable = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(Database.GetTransDBConnectionString(CompanyId)))
                {
                    SqlParameter[] prm = new SqlParameter[4];

                    prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier)
                    {
                        Value = new Guid(CompanyId)
                    };
                    prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier)
                    {
                        Value = new Guid(LocationId)
                    };
                    prm[2] = new SqlParameter("@StartDate", SqlDbType.DateTime)
                    {
                        Value = startDate
                    };
                    prm[3] = new SqlParameter("@EndDate", SqlDbType.DateTime)
                    {
                        Value = endDate
                    };

                    DataSet syncRunSet = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "ThirdPartyMenuSyncRun_GetHistory", prm);

                    if (syncRunSet.Tables.Count > 0)
                    {
                        historyTable = syncRunSet.Tables[0];
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return historyTable;
        }

        public DataTable GetHistoryDetails(int RunId)
        {
            DataTable historyDetailsTable = new DataTable();

            using (SqlConnection conn = new SqlConnection(Database.GetTransDBConnectionString(CompanyId)))
            {
                SqlParameter[] parameters = { new SqlParameter("@RunId", SqlDbType.Int) { Value = RunId } };

                DataSet syncRunSet = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "ThirdPartyMenuSyncRun_GetDetails", parameters);
                
                if (syncRunSet.Tables.Count > 0)
                {
                    historyDetailsTable = syncRunSet.Tables[0];
                }
            }

            return historyDetailsTable;
        }

        public void SaveRunResults(int thirdPartyMenuSyncRunId, List<MenuSyncRunResult> results)
        {
            try
            {
                DataTable dt = CreateRunResultsDataTable();
                foreach (MenuSyncRunResult menuSyncRunResult in results)
                {
                    DataRow dr = dt.NewRow();
                    dr[thirdPartyMenuSyncRunIdColumnName] = thirdPartyMenuSyncRunId;
                    dr[thirdPartyMenuSyncFieldTypeColumnName] = (int)menuSyncRunResult.Type;
                    dr[thirdPartyMenuSyncOriginalValueColumnName] = menuSyncRunResult.OriginalValue;
                    dr[thirdPartyMenuSyncNewValueColumnName] = menuSyncRunResult.NewValue;
                    dr[thirdPartyMenuSyncPOSIDColumnName] = menuSyncRunResult.POSID;
                    dt.Rows.Add(dr);
                }
                using (SqlConnection conn = new SqlConnection(Database.GetTransDBConnectionString(CompanyId)))
                {
                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@Results", SqlDbType.Structured)
                    {
                        Value = dt
                    };
                    
                    SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "ThirdPartyMenuSyncRunResult_Save", prm);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private DataTable CreateRunResultsDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(thirdPartyMenuSyncRunIdColumnName);
            dt.Columns.Add(thirdPartyMenuSyncFieldTypeColumnName);
            dt.Columns.Add(thirdPartyMenuSyncOriginalValueColumnName);
            dt.Columns.Add(thirdPartyMenuSyncNewValueColumnName);
            dt.Columns.Add(thirdPartyMenuSyncPOSIDColumnName);
            return dt;
        }
    }
}
