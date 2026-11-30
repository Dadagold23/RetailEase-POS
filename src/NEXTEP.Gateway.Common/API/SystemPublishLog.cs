using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class SystemPublishLog
    {
        public enum PublishFlagReasons
        {
            WebServiceReturn,
            Manual
        }

        public SystemPublishLog()
        {
            IsPublishComplete = true;
        }

        public Guid LocationId { get; set; }
        public Guid PublishId { get; set; }
        public bool RestartTm { get; set; }
        public bool IsPublishComplete { get; set; }
        public DateTime? SchedulePublishDate { get; set; }
        public string PublishNotes { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedUser { get; set; }
        public DateTime? LastChangedDate { get; set; }
        public string LastChangedUser { get; set; }

        public static void SaveSystemManagementPublishLog(string companyId, Guid locationId, Guid publishId,
            bool restartTm, DateTime? schedulePublishDate, string publishNotes, string currentUser)
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;
                prm[1] = new SqlParameter("@PublishId", SqlDbType.UniqueIdentifier);
                prm[1].Value = publishId;
                prm[2] = new SqlParameter("@RestartTm", SqlDbType.Bit);
                prm[2].Value = restartTm;
                prm[3] = new SqlParameter("@SchedulePublishDate", SqlDbType.DateTime);
                prm[3].Value = schedulePublishDate;
                prm[4] = new SqlParameter("@PublishNotes", SqlDbType.VarChar);
                prm[4].Value = publishNotes;
                prm[5] = new SqlParameter("@CreatedUser", SqlDbType.VarChar);
                prm[5].Value = currentUser;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "SystemManagementPublishLog_Save", prm);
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

        public static void UpdateSystemManagementPublishCompleteStatus(string companyId, Guid locationId,  string locationName, bool isPublishComplete, PublishFlagReasons setReason, string publishedId = null, bool isScheduled = false)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;
                prm[1] = new SqlParameter("@IsPublishComplete", SqlDbType.Bit);
                prm[1].Value = isPublishComplete;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "SystemManagementPublishLog_UpdateCompleteStatus", prm);

                Common.API.Audit audit;
                //add audit record if this is an override
                switch (setReason)
                {
                    case PublishFlagReasons.Manual:
                        //audit a manual override of the flag...
                        Users user = (Users)System.Web.HttpContext.Current.Session["User"];
                        audit = new Audit(companyId, Audit.AuditAction.Informational,
                                                    "ConfigurationXml",
                                                    locationId,
                                                    user.UserName + " overrode the publish lock for location: " + locationName);
                        audit.Save();
                        break;
                    case PublishFlagReasons.WebServiceReturn:
                        //audit a systemManagement publish complete
                        if (isPublishComplete && !string.IsNullOrEmpty(publishedId) && isScheduled)
                        {
                           var auditInfo =  Audit.GetAllHeaderAndDetailRecordForScheduledPublishInfo(companyId, "ConfigurationXml", locationId, new Guid(publishedId));
                            if (auditInfo.Count > 0)
                            {
                                audit = new Audit(companyId, Audit.AuditAction.Informational,
                                   "ConfigurationXml",
                                   locationId,
                                   "System Management Publish: " + auditInfo["AuditNotes"]);
                                audit.Save(auditInfo["UserId"]);
                            }
                        }
                        break;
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
        }

        public static SystemPublishLog GetSystemManagementPublishLogByLocationId(string companyId, Guid locationId)
        {
            var result = new SystemPublishLog();
            var sqlConn = Database.GetTransDBSqlConnection(companyId);
            try
            {
                var prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "SystemManagementPublishLog_GetByLocationId", prm);

                if (ds.Tables.Count > 0)
                {
                    var dt = ds.Tables[0];
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        var dr = dt.Rows[0];
                        result = GetSystemPublishLogFromDataRow(dr);
                    }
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

        private static SystemPublishLog GetSystemPublishLogFromDataRow(DataRow dr)
        {
            return new SystemPublishLog
            {
                PublishId = (Guid)dr["PublishId"],
                LocationId = (Guid)dr["LocationId"],
                RestartTm = (bool)dr["RestartTm"],
                IsPublishComplete = (bool)dr["IsPublishComplete"],
                SchedulePublishDate = dr["SchedulePublishDate"]?.ToString() != ""
                    ? (DateTime?)dr["SchedulePublishDate"]
                    : null,
                PublishNotes = (string)dr["PublishNotes"],
                CreatedDate = (DateTime)dr["CreatedDate"],
                CreatedUser = dr["CreatedUser"]?.ToString(),
                LastChangedDate = dr["LastChangedDate"]?.ToString() != ""
                    ? (DateTime?)dr["LastChangedDate"]
                    : null,
                LastChangedUser = dr["LastChangedUser"]?.ToString(),
            };
        }
    }
}
