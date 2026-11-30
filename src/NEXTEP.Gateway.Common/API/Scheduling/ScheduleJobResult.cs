using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.Scheduling
{
    public class ScheduleJobResult
    {
        public int ScheduleJobResultId { get; set; }
        public int ScheduleJobId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ResultType Result { get; set; }
        public string  ErrorMessage { get; set; }

        public ScheduleJobResult(int scheduledJobId, int? scheduleJobResultId)
        {
            StartDate = DateTime.Now;
            EndDate = DateTime.MinValue;
            Result = ResultType.NotRan;
            ScheduleJobId = scheduledJobId;
            if (scheduleJobResultId != null)
            {
                ScheduleJobResultId = scheduleJobResultId.Value;
            }
        }

        public ScheduleJobResult()
        {

        }

        public void Save(bool sendEmailOnFailure)
        {
            try
            {
                if (EndDate == DateTime.MinValue)
                {
                    EndDate = DateTime.Now;
                }

                if (ScheduleJobResultId > 0 && Result == ResultType.NotRan)
                {
                    //assuming success
                    Result = ResultType.Success;
                }

                Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
                paramList.Add("ScheduleJobId", ScheduleJobId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                paramList.Add("StartDate", StartDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                paramList.Add("EndDate", EndDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                paramList.Add("Result", (int)Result, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                paramList.Add("ErrorMessage", ErrorMessage, System.Data.DbType.AnsiString, System.Data.ParameterDirection.Input, 1024);

                if (ScheduleJobResultId <= 0)
                {
                    paramList.Add("ScheduleJobResultId", ScheduleJobResultId, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
                    Utilities.Database.ExecuteMynextep("ScheduleJobResult_Add", paramList);
                    ScheduleJobResultId = paramList.Get<Int32>("ScheduleJobResultId");
                }
                else
                {
                    paramList.Add("ScheduleJobResultId", ScheduleJobResultId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                    Utilities.Database.ExecuteMynextep("ScheduleJobResult_Update", paramList);
                }

                if (sendEmailOnFailure)
                {
                    //TODO: need to figure out what the email would be for the different job types and where that text comes from
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

    }
}
