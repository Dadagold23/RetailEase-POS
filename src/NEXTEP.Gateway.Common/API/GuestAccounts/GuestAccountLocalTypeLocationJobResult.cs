using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalTypeLocationJobResult
    {
        public int GuestAccountLocalTypeLocationJobResultId { get; set; }
        public int GuestAccountLocalTypeLocationId { get; set; }
        public int ActivityType { get; set; }
        public string FileName { get; set; }
        public int FileSize { get; set; }
        public int ScheduleJobResultId { get; set; }

        public int SuccessCount { get; set; }
        public Dictionary<int, string> ImportErrors { get; set; }
        public List<string> NotificationErrors { get; set; }
        public List<int> UpdatedGuestAccounLocalIds { get; set; }

        public GuestAccountLocalTypeLocationJobResult(int guestAccountLocalTypeLocationId, int activityType, string fileName, int fileSize)
        {
            this.NotificationErrors = new List<string>();
            this.ImportErrors = new Dictionary<int, string>();
            this.UpdatedGuestAccounLocalIds = new List<int>();

            GuestAccountLocalTypeLocationId = guestAccountLocalTypeLocationId;
            ActivityType = activityType;
            FileName = fileName;
            FileSize = fileSize;
        }

        public GuestAccountLocalTypeLocationJobResult(int guestAccountLocalTypeLocationId)
        {
            this.NotificationErrors = new List<string>();
            this.ImportErrors = new Dictionary<int, string>();
            this.UpdatedGuestAccounLocalIds = new List<int>();

            GuestAccountLocalTypeLocationId = guestAccountLocalTypeLocationId;
        }

        public void Save(string companyCode)
        {
            using (IDbConnection myTransactionDB = Database.GetTransDBSqlConnectionByIdentifier(companyCode))
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();

                    parameters.Add("@GuestAccountLocalTypeLocationId", GuestAccountLocalTypeLocationId);
                    parameters.Add("@ActivityType", (int)ActivityType);
                    parameters.Add("@FileName", FileName);
                    parameters.Add("@FileSize", FileSize);
                    parameters.Add("@ScheduleJobResultId", ScheduleJobResultId);

                    myTransactionDB.ExecuteScalar<bool>("GuestAccountLocalTypeLocationJobResult_Create", parameters, commandType: CommandType.StoredProcedure);

                    foreach (int guestAccountLocalId in UpdatedGuestAccounLocalIds)
                    {
                        GuestAccountLocalActivity.AddActivity(companyCode, guestAccountLocalId, GuestAccountLocalActivityType.AccountImport, null, null, ActivitySourceType.Import, null, null);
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
