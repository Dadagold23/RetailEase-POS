using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
    public abstract class ScheduleJob
    {
        public Scheduler Scheduler { get; set; }
        public Schedule JobSchedule { get; set; }
        public int ScheduleJobId { get; set; }
        public int ScheduleId { get; set; }
        public JobType JobType { get; set; }
        public bool IsEnabled { get; set; }
        public string NotificationEmail { get; set; }
        public int? ScheduleJobResultId { get; set; }
        public Guid CompanyId { get; set; }
        public int ReferenceId { get; set; }
        //all the pass thru params from the schedule
        public FrequencyType Frequency
        {
            get { return JobSchedule.Frequency; }
            set { JobSchedule.Frequency = value; }
        }

        public int SubFrequency
        {
            get { return JobSchedule.SubFrequency; }
            set { JobSchedule.SubFrequency = value; }
        }

        public DateTime StartDate
        {
            get { return JobSchedule.StartDate; }
            set { JobSchedule.StartDate = value; }
        }

        public DateTime? EndDate
        {
            get { return JobSchedule.EndDate; }
            set { JobSchedule.EndDate = value; }
        }

        public int DayOfMonth
        {
            get { return JobSchedule.DayOfMonth; }
            set { JobSchedule.DayOfMonth = value; }
        }

        public FrequencyDayType FrequencyWeekDay
        {
            get { return JobSchedule.FrequencyWeekDay; }
            set { JobSchedule.FrequencyWeekDay = value; }
        }

        public int HourToRun
        {
            get { return JobSchedule.HourToRun; }
            set { JobSchedule.HourToRun = value; }
        }

        public int TimeZoneId
        {
            get { return JobSchedule.TimeZoneId; }
            set { JobSchedule.TimeZoneId = value; }
        }

        public ScheduleJob()
        {
            JobSchedule = new Schedule();
        }

        /// <summary>
        /// execute the job
        /// </summary>
        public abstract ScheduleJobResult Execute(string connectionString, Scheduler scheduler);


        public virtual void SaveResult(ScheduleJobResult result)
        {
            //commit to the db...
            result.Save(true);
        }

    }
}
