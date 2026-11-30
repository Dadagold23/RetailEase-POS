using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Dapper;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalTypeScheduleJobResult
    {
        public int GuestAccountLocalTypeScheduleJobResultId { get; set; }
        public int GuestAccountLocalTypeScheduleSettingId { get; set; }
        public int ActivityType { get; set; }
        public string FileName { get; set; }
        public int FileSize { get; set; }
        public int ScheduleJobResultId { get; set; }

        public int SuccessCount { get; set; }
        public Dictionary<int, string> ImportErrors { get; set; }
        public List<string> NotificationErrors { get; set; }
        public List<int> UpdatedGuestAccountLocalIds { get; set; }
        public List<int> ArchivedGuestAccountLocalIds { get; set; }

        public GuestAccountLocalTypeScheduleJobResult(int guestAccountLocalTypeScheduleJobResultId, int activityType, string fileName, int fileSize)
        {
            this.NotificationErrors = new List<string>();
            this.ImportErrors = new Dictionary<int, string>();
            this.UpdatedGuestAccountLocalIds = new List<int>();
            this.ArchivedGuestAccountLocalIds = new List<int>();

            GuestAccountLocalTypeScheduleJobResultId = guestAccountLocalTypeScheduleJobResultId;
            ActivityType = activityType;
            FileName = fileName;
            FileSize = fileSize;
        }

        public GuestAccountLocalTypeScheduleJobResult(int guestAccountLocalTypeScheduleJobResultId)
        {
            this.NotificationErrors = new List<string>();
            this.ImportErrors = new Dictionary<int, string>();
            this.UpdatedGuestAccountLocalIds = new List<int>();
            this.ArchivedGuestAccountLocalIds = new List<int>();

            GuestAccountLocalTypeScheduleJobResultId = guestAccountLocalTypeScheduleJobResultId;
        }

        public void Save(string companyCode)
        {
            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@GuestAccountLocalTypeScheduleSettingId", GuestAccountLocalTypeScheduleSettingId);
                    parameters.Add("@ActivityType", (int)ActivityType);
                    parameters.Add("@FileName", FileName);
                    parameters.Add("@FileSize", FileSize);
                    parameters.Add("@ScheduleJobResultId", ScheduleJobResultId);

                    myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeScheduleJobResult_Create", parameters, commandType: CommandType.StoredProcedure);

                    foreach (int guestAccountLocalId in UpdatedGuestAccountLocalIds)
                    {
                        GuestAccountLocalActivity.AddActivity(companyCode, guestAccountLocalId, GuestAccountLocalActivityType.AccountImport, null, $"Scheduler Auto-Imported via {FileName}", ActivitySourceType.Import, null, null);
                    }

                    foreach (int guestAccountLocalId in ArchivedGuestAccountLocalIds)
                    {
                        GuestAccountLocalActivity.AddActivity(companyCode, guestAccountLocalId, GuestAccountLocalActivityType.AccountArchived, null, $"Scheduler Auto-Archived via {FileName}", ActivitySourceType.Import, null, null);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }
        }
    }
}
