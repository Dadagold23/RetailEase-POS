using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
    public class ScheduledReportJob : ScheduleJob
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string ReportName{ get; set; }
        public string Emails { get; set; }
        public ReportSettings.ReportRenderFormat Format { get; set; }
        public string Settings { get; set; }
        //public Guid CompanyId { get; set; }
        public Reports.ScheduledReportDeliveryMethod DeliveryMethod { get; set; }
        public string FtpAddress { get; set; }
        public string FtpUserName { get; set; }
        public string FtpPassword { get; set; }
        public Boolean IsSecureFtp { get; set; }
        

        public override ScheduleJobResult Execute(string connectionString, Scheduler scheduler)
        {
            //this method will not run as the reportsscheduler.cs skips this call.
            return null;
        }
    }
}
