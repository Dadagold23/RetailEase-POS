using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Collections.Generic;
using System.Linq;

namespace NEXTEP.Gateway.Common.API
{
	public class DatabaseMaintenance
	{
        #region Static methods
        public static List<LocationDBMaintenanceInfo> GetAllLocationsMaintenanceInfo()
        {
            using (SqlConnection connection = Common.Utilities.Database.GetMyNextepSqlConnection())
            {
                using (SqlCommand command = new SqlCommand("DBMaintenance_GetMaintenanceLocations"))
                {
                    List<LocationDBMaintenanceInfo> listLocationMaintenanceInfo = new List<LocationDBMaintenanceInfo>();
                    DataTable dtAllMaintenanceLocations = SqlHelper.ExecuteDataTable(connection, command);

                    foreach (DataRow row in dtAllMaintenanceLocations.Rows)
                    {
                        Locations maintenanceLocation = new Common.API.Locations(row["LocationId"].ToString());
                        listLocationMaintenanceInfo.Add(new LocationDBMaintenanceInfo(maintenanceLocation));
                    }
                    return listLocationMaintenanceInfo;
                }
            }
        }

        public static Dictionary<string, int> GetCustomRetentionPeriods()
        {
            using (SqlConnection connection = Common.Utilities.Database.GetMyNextepSqlConnection())
            {
                using (SqlCommand command = new SqlCommand("DBMaintenance_GetCustomRetentionPeriods"))
                {
                    Dictionary<string, int> dctCustomRetentionPeriods = new Dictionary<string, int>();
                    DataTable dtCustomRetentionPeriods = SqlHelper.ExecuteDataTable(connection, command);
                    foreach (DataRow row in dtCustomRetentionPeriods.Rows)
                    {
                        if (!dctCustomRetentionPeriods.ContainsKey(row["LocationId"].ToString()))
                        {
                            dctCustomRetentionPeriods.Add(row["LocationId"].ToString(), int.Parse(row["value"].ToString()));
                        }
                    }
                    return dctCustomRetentionPeriods;
                }
            }
        }

        public static DataTable GetDatabaseMaintenanceExecutionPlan()
		{
			using(SqlConnection connection = Common.Utilities.Database.GetMyNextepSqlConnection())
			{
				using(SqlCommand command = new SqlCommand("DBMaintenance_GetExecutionPlan"))
				{
					command.CommandType = CommandType.StoredProcedure;
					return SqlHelper.ExecuteDataTable(connection, command);
				}
			}
		}
        public static int ExecutePlanSP(LocationDBMaintenanceInfo locationDBMaintenanceInfo, string spName, DateTime dtCutoffDate, string userId, bool TransDB)
        {
            SqlConnection connection = null;
            if (TransDB)
            {
                connection = Common.Utilities.Database.GetTransDBSqlConnection(locationDBMaintenanceInfo.CompanyId);
                //connection = new SqlConnection("Data Source=NXTPROD-DEV01;Initial Catalog=zedndvorders_dev;Integrated Security=SSPI");
            }
            else
            {
                connection = Common.Utilities.Database.GetMyNextepSqlConnection();
            }
               
            using (connection)
            { 
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1] = new SqlParameter("@CutoffDate", SqlDbType.DateTime);
                prm[2] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[3] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[4] = new SqlParameter("@DBName", SqlDbType.NVarChar,50);

                prm[0].Value = new Guid(locationDBMaintenanceInfo.LocationId);
                prm[1].Value = dtCutoffDate;
                prm[2].Value = new Guid(userId);
                prm[3].Value = new Guid(locationDBMaintenanceInfo.CompanyId);
                prm[4].Value = locationDBMaintenanceInfo.DBCatalog;

                int retval = SqlHelper.ExecuteNonQuery(connection, CommandType.StoredProcedure, spName, prm);

                return retval;
            }
        }

        public static DataTable GetSQLBatch()
        {
            using (SqlConnection connection = Common.Utilities.Database.GetMyNextepSqlConnection())
            {
                DataSet dsResults = SqlHelper.ExecuteDataset(connection, CommandType.StoredProcedure, "DBMaintenance_GetSQLBatch", null);
                return dsResults.Tables[0];
            }
        }

        public static DateTime NearestQuarterEnd(DateTime date)
        {
            IEnumerable<DateTime> candidates = QuartersInYear(date.Year).Union(QuartersInYear(date.Year - 1));
            return candidates.Where(d => d < date.Date).OrderBy(d => d).Last();
        }

        static IEnumerable<DateTime> QuartersInYear(int year)
        {
            return new List<DateTime>() {
                new DateTime(year, 3, 31),
                new DateTime(year, 6, 30),
                new DateTime(year, 9, 30),
                new DateTime(year, 12, 31),
            };
        }
        #endregion
    }
}
