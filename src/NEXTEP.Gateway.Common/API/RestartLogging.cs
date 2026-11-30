using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API
{
    public class RestartLogging
    {
        public static void LogRestart(Guid locationID, string deviceID, int action, Guid userID, string reason, string otherReason)
        {
            if (reason != null)
            {
                if (otherReason.Length != 0 && reason == "Other" && otherReason != null)
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, "Going to be pushing new reason: " + otherReason);
                    InsertOtherReason(otherReason);
                }
            }

            else
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Device: " + deviceID + " Action: " + action);
            }

            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@locationID", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationID;

                prm[1] = new SqlParameter("@deviceID", SqlDbType.VarChar);
                prm[1].Value = deviceID;

                prm[2] = new SqlParameter("@action", SqlDbType.Int);
                prm[2].Value = action;

                prm[3] = new SqlParameter("@userID", SqlDbType.UniqueIdentifier);
                prm[3].Value = userID;

                prm[4] = new SqlParameter("@reasonText", SqlDbType.VarChar);
                if (reason == null)
                {
                    prm[4].Value = DBNull.Value;
                }
               
                else if (reason == "Other")
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, "Using new reason: " + otherReason);
                    prm[4].Value = otherReason;
                }
                else
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, "Using old reason: " + reason);
                    prm[4].Value = reason;
                }

                prm[5] = new SqlParameter("@timestamp", SqlDbType.DateTime);
                prm[5].Value = DateTime.Now;
                Utilities.SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "RestartLogging_LogRestart", prm);
                Log.Logger.Publish(Log.LogLevel.Informational, "Restart logged");
            }
            finally
            {
                sqlConn.Close();
            }
            
        }

        public static void InsertOtherReason(string reason)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                Log.Logger.Publish(Log.LogLevel.Informational, "Pushing new reason: " + reason);
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@NewReason", SqlDbType.VarChar);
                prm[0].Value = reason;
                Utilities.SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "RestartLogging_AddNewReason", prm);
                Log.Logger.Publish(Log.LogLevel.Informational, "Finished pushing new reason: " + reason);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static List<string> GetReasons()
        {
            List<string> returnList = new List<string>();
            returnList.Add("Select a Reason");
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                DataSet ds = Utilities.SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "RestartLogging_GetAllReasons");
                if (ds.Tables.Count != 0)
                {
                    DataTable dt = ds.Tables[0];
                    foreach (DataRow row in dt.Rows)
                    {
                        returnList.Add(row[0].ToString());
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }
            returnList.Add("Other");
            return returnList;
        }

        public static void LogRestart(Guid location_Id, string device, int restart_action, Guid user_Id)
        {
            LogRestart(location_Id, device, restart_action, user_Id, null, null);
        }
    }
}
