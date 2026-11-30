using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Text;
using NEXTEP.Log;
using System.Web;

namespace NEXTEP.Gateway.Common.API.Scheduling.Schedulers
{
    /// <summary>
    /// responsible for running all ScheduleJob's that are due
    /// </summary>
    public class Scheduler
    {
        public string ConnectionString { get; set; }
        public Guid? CompanyId { get; set; }
        public string CompanyCode { get; set; }
        public JobType JobsType { get; set; }
        public bool IsRunning { get; set; }
        public bool FoundInCache { get; internal set; }

        private List<Jobs.ScheduleJob> _scheduledJobsToRun = new List<Jobs.ScheduleJob>();
        private object _jobLocker = new object();
        private Timer _jobTimer = null;

        public DateTime? LastRunStart { get; set; }
        public DateTime? LastRunEnd { get; set; }
        public int LastRunJobCount { get; set; }
        public int SchedulerId { get; set; }
        public DateTime ExecuteTime { get; set; }

        public Scheduler(System.Data.DataRow dr)
        {
            //from db...
            if (dr!=null&&dr["CompanyId"] != DBNull.Value)
            {
                CompanyId = new Guid(dr["CompanyId"].ToString());

                Company c = Company.GetCompany(CompanyId.ToString());
                CompanyCode = c.CompanyIdentifier;
                ConnectionString = Utilities.Database.GetTransDBConnectionString(c.CompanyId);
            }
            else
            {
                CompanyCode = "mynextep";
                ConnectionString = Utilities.Database.GetMyNextepConnectionSring();
            }
			if (dr != null)
			{
				JobsType = (Scheduling.JobType)Convert.ToInt32(dr["JobType"]);
				if (dr["SchedulerId"] != null)
				{
					SchedulerId = Convert.ToInt32(dr["SchedulerId"]);
				}
			}
            IsRunning = false;
        }

        public void Start()
        {
            IsRunning = true;

            //fire a timer to check each hour for schedules to run. start on the next hour
            DateTime currentDate = DateTime.Now;
            DateTime nextRunHour = currentDate.Date;
            nextRunHour = nextRunHour.AddHours(currentDate.Hour + 1);
            double msTillNextRun = nextRunHour.Subtract(DateTime.Now).TotalMilliseconds + 1000;//always run 1 second into the hour to prevent a timing issue on the hour

            _jobTimer = new Timer(ExecuteJobsTimer, null, (int)msTillNextRun, 1000 * 60 * 60);

            //on start up check for any orphaned scheudles that need to be run again.
        }


        /// <summary>
        /// stops the scheduler from running jobs and shuts it down.
        /// </summary>
        public void Stop()
        {
            IsRunning = false;
            _jobTimer.Change(Timeout.Infinite, Timeout.Infinite);
            _jobTimer.Dispose();
            _jobTimer = null;
        }

        /// <summary>
        /// should not be called unless troubleshooting. forces the scheduler to run outside of the normal timer hours
        /// </summary>
        public void ForceJobsRun(DateTime executeHour, bool orphanedOnly)
        {
            Logger.Publish(LogLevel.Informational, $"Scheduler { CompanyCode } - { JobsType.ToString() } ForceJobsRun has been called.  Running Manually.");
            FindAndExecuteJobs(executeHour, orphanedOnly);
        }

        /// <summary>
        /// called when the timer hits, pull all schedules that need to be run this moment and execute them in order...
        /// we could look into executing in parallel, but a bit worried about performance... we'll see how this goes. 
        /// </summary>
        private void ExecuteJobsTimer(object state)
        {
            //for now schedules can only run at most on the hour. get the schedules that run this hour
            DateTime executeHour = DateTime.Now.Date.AddHours(DateTime.Now.Hour);
            FindAndExecuteJobs(executeHour, false);
        }

        public bool IsShuttingDown()
        {
            return System.Web.Hosting.HostingEnvironment.ShutdownReason != ApplicationShutdownReason.None;
        }

        public void FindAndExecuteJobs(DateTime executeHour, bool orphanedOnly)
        {
            if (!IsRunning || IsShuttingDown())
            {
                Logger.Publish(LogLevel.Informational, $"Scheduler for job{this.JobsType} is not running or is shutting down. Skipping execute jobs");
                return;
            }

            LastRunStart = DateTime.Now;
            try
            {
                List<Jobs.ScheduleJob> jobsToRun = GetJobsThatAreDue(executeHour, orphanedOnly);
                int count = jobsToRun.Count;
                LastRunJobCount = count;
                if (count > 0)
                {
                    Logger.Publish(LogLevel.Informational, $"Scheduler { CompanyCode } - { JobsType.ToString() } has { count.ToString() } jobs to run. Starting Run for hour: { executeHour.ToString("HH") }.");
                    ExecuteJobs(jobsToRun);
                    Logger.Publish(LogLevel.Informational, $"Scheduler { CompanyCode } - { JobsType.ToString() } finished { count.ToString() } jobs for hour: { executeHour.ToString("HH") }.");
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            LastRunEnd = DateTime.Now;
        }

        protected virtual void ExecuteJobs(List<Jobs.ScheduleJob> jobsToRun)
        {
            foreach (Jobs.ScheduleJob job in jobsToRun)
            {
                if (IsRunning)
                {
                    try
                    {
                        Logger.Publish(LogLevel.Informational, $"Scheduler { CompanyCode } - { JobsType.ToString() } starting job { job.ScheduleJobId.ToString() } - { job.JobType.ToString() } using schedule { job.ScheduleId.ToString() }");
                        ScheduleJobResult result = job.Execute(ConnectionString, this);
                        Logger.Publish(LogLevel.Informational, $"Scheduler { CompanyCode } - { JobsType.ToString() } finished job { job.ScheduleJobId.ToString() } - { job.JobType.ToString() } using schedule { job.ScheduleId.ToString() }, result: {result.Result.ToString() }, error: { (result.ErrorMessage ?? "")} ");

                        //save result to DB and email
                        job.SaveResult(result);
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(LogLevel.Informational, $"Scheduler - error executing job { job.ScheduleJobId }. error: { ex.ToString() }");
                    }
                }
                else
                {
                    Logger.Publish(LogLevel.Informational, $"Stop looping through jobs.  Scheduler is not running.");
                    break;
                }
            }
        }

        /// <summary>
        /// returns all jobs that are due now... does SQL figure this out?
        /// </summary>
        private List<Jobs.ScheduleJob> GetJobsThatAreDue(DateTime executeTime, bool orphanedOnly)
        {
            this.ExecuteTime = executeTime;
            IEnumerable<Jobs.ScheduleJob> jobList = null;

            if (orphanedOnly)
            {
                Logger.Publish(LogLevel.Informational, $"Scheduler { CompanyCode } - { JobsType.ToString() } checking for and orphaned scheduled jobs to restart them");
            }
            else
            {
                Logger.Publish(LogLevel.Informational, $"Scheduler { CompanyCode } - { JobsType.ToString() } checking for jobs due on hour { executeTime.ToString("HH") }");
            }
            

            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(ConnectionString))
            {
                Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
                paramList.Add("DateTime", executeTime, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                paramList.Add("JobType", (int)JobsType, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                paramList.Add("OrphanedOnly", orphanedOnly, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
                switch (JobsType)
                {
                    case JobType.myReports:
                        jobList = Utilities.Database.Query<Jobs.ScheduledReportJob>(con, "ScheduleJob_GetDueJobs", paramList);
                        break;
                    case JobType.GuestAccountLocalTypeImportExport:
                        jobList = Utilities.Database.Query<Jobs.GuestAccountLocalImportExportJob>(con, "ScheduleJob_GetDueJobs", paramList);
                        break;
                    case JobType.DailyMaintenance:
                        jobList = Utilities.Database.Query<Jobs.DailyMaintenanceJob>(con, "ScheduleJob_GetDueJobs", paramList);
                        break;
                    case JobType.GuestAccountLocalMaintenance:
                        jobList = Utilities.Database.Query<Jobs.GuestAccountLocalMaintenanceJob>(con, "ScheduleJob_GetDueJobs", paramList);
                        break;
                    case JobType.DataSharingPush:
                        jobList = Utilities.Database.Query<Jobs.DataSharingPushJob>(con, "ScheduleJob_GetDueJobs", paramList);
                        break;
                    case JobType.SoftwareUpdates:
                        jobList = Utilities.Database.Query<Jobs.SoftwareUpdateJob>(con, "ScheduleJob_GetDueJobs", paramList);
                        break;
                    case JobType.MediaPublish:
                        jobList = Utilities.Database.Query<Jobs.MediaPublishJob>(con, "ScheduleJob_GetDueJobs", paramList);
                        break;
                    case JobType.ExpireAccounts:
                        jobList = Utilities.Database.Query<Jobs.ExpireAccountsJob>(con, "ScheduleJob_GetDueJobs", paramList);
                        break;
                    case JobType.GuestAccountLocalTypeSchedule:
                        jobList = Utilities.Database.Query<Jobs.GuestAccountLocalTypeScheduleJob>(con, "ScheduleJob_GetDueJobs", paramList);
                        break;
                    case JobType.AutoRefund:
                        jobList = Utilities.Database.Query<Jobs.AutoRefundJob>(con, "ScheduleJob_GetDueJobs", paramList);
                        break;
                    case JobType.ThirdPartyMenuSync:
                        jobList = Utilities.Database.Query<Jobs.ThirdPartyMenuSyncJob>(con, "ScheduleJob_GetDueJobs", paramList);
                        break;
                    default:
                        Logger.Publish(LogLevel.Informational, "Scheduler doesn't support job type " + JobsType.ToString());
                        jobList = new List<Jobs.ScheduleJob>();
                        break;
                }
            }

            int totalFound = jobList.Count();
            //filter the list to only include jobs that run this hour
            // the sql only does the basic filtering, so this needs to filter out fully
            // always return any jobs that have a pending job result as that means this job met the critera to run but for whatever reason was never attempted
            if (!orphanedOnly)
            {
                jobList = jobList.Where(s => { return s.JobSchedule.RunsThisHour(executeTime); });
            }

            List<Jobs.ScheduleJob> finalList = jobList.ToList<Jobs.ScheduleJob>();

            int newCount = finalList.Count;

            if (orphanedOnly)
            {
                Logger.Publish(LogLevel.Informational, $"Scheduler { CompanyCode } - { JobsType.ToString() } found { totalFound.ToString() } job(s) to filter, { newCount.ToString() } orphaned jobs(s) that met the criteria and will be processed");
            }
            else
            {
                Logger.Publish(LogLevel.Informational, $"Scheduler { CompanyCode } - { JobsType.ToString() } found { totalFound.ToString() } job(s) to filter, { newCount.ToString() } jobs(s) met the criteria for hour { executeTime.ToString("HH") } and will be processed");

                //first add a "notran" result for all the scheduled jobs that will be run
                //then if for whatever reason the scheduler gets interrupted it can rerun them
                foreach (Jobs.ScheduleJob job in finalList)
                {
                    ScheduleJobResult result = new ScheduleJobResult(job.ScheduleJobId, 0);
                    result.Save(false);
                    job.ScheduleJobResultId = result.ScheduleJobResultId;
                }
            }

            return finalList;
        }
		
	}
}