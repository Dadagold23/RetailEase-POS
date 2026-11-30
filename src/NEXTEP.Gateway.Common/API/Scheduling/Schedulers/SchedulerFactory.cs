using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;


namespace NEXTEP.Gateway.Common.API.Scheduling.Schedulers
{
    public class SchedulerFactory
    {
        public static Scheduler CreateScheduler(JobType jobType, DataRow dr)
        {
            Scheduler scheduler = null;

            switch (jobType)
            {
                case JobType.myReports:
                    scheduler = new ReportsScheduler(dr);
                    break;
                default:
                    scheduler = new Scheduler(dr);
                    break;
            }

            return scheduler;
        }
    }
}
