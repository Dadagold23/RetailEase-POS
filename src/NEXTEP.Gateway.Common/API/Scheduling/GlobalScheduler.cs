using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Web.Caching;
using System.Data;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;

namespace NEXTEP.Gateway.Common.API.Scheduling
{
    /// <summary>
    /// looks across all dbs that needs schedulers started
    /// </summary>
    public class GlobalScheduler
    {
        private static Dictionary<int, Scheduler> _schedulers;
        private static object _cacheLock = new object();
        private const string SCHEDULER_SQL = @"
SELECT Scheduler.SchedulerId, Scheduler.JobType, Scheduler.CompanyId
FROM dbo.Scheduler 
";
        /// <summary>
        /// returns all of the active schedulers
        /// </summary>
        /// <returns></returns>
        public static Dictionary<int, Scheduler> GetSchedulers()
        {
            return _schedulers;
        }

        public static void ResetAllSchedulers()
        {
            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "GlobalScheduler.ResetAllSchedulers() called.");

            lock (_cacheLock)
            {
                //pull available schedulers
                LoadSchedulersCache();

                // now that the cache has been loaded/reloaded, fire off the schedulers off async! 
                // only start a scheduler if it isn't already running
                System.Threading.Tasks.Parallel.ForEach(_schedulers.Values.Where(s => { return !s.IsRunning && s.FoundInCache; }), (scheduler) =>
                {
                    try
                    {
                        if (!scheduler.IsRunning)
                        {
                            Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"GlobalScheduler.ResetAllSchedulers() - starting scheduler { scheduler.JobsType.ToString()} for company {scheduler.CompanyCode}");
                            scheduler.Start();
                            Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"GlobalScheduler.ResetAllSchedulers() - scheduler { scheduler.JobsType.ToString()} for company {scheduler.CompanyCode} has started");
                            scheduler.FindAndExecuteJobs(DateTime.Now, true);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                    }
                });
            }

            Logger.Publish(NEXTEP.Log.LogLevel.Informational, "GlobalScheduler.StartAllSchedulers() - all schedulers running.");

        }

        /// <summary>
        /// reloads the scheduler cache... returns true if the schedulers actually changed
        /// </summary>
        /// <returns></returns>
        private static void LoadSchedulersCache()
        {
            //pull all unique schedulers from mynextep
            try
            {
                Logger.Publish(NEXTEP.Log.LogLevel.Informational, "GlobalScheduler.LoadSchedulersCache() - loading up all schedulers into the cache");

                using (SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection())
                {
                    using (SqlCommand sqlCom = new SqlCommand(SCHEDULER_SQL, sqlConn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(sqlCom);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (_schedulers != null)
                        {
                            foreach (Scheduler s in _schedulers.Values)
                            {
                                s.FoundInCache = false;
                            }
                        }
                        else
                        {
                            _schedulers = new Dictionary<int, Scheduler>();
                        }

                        Scheduler scheduler;
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            //by design, this can return more than one row so only keep unique ones
                            JobType jobType = (JobType)Convert.ToInt32(dr["JobType"]);
                            scheduler = SchedulerFactory.CreateScheduler(jobType, dr);
                            if (!_schedulers.ContainsKey(scheduler.SchedulerId))
                            {
                                Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"GlobalScheduler.LoadSchedulersCache() - adding scheduler: {scheduler.CompanyCode} - {scheduler.JobsType.ToString()}");

                                //new one found! Add it
                                _schedulers.Add(scheduler.SchedulerId, scheduler);
                                scheduler.FoundInCache = true;
                            }
                            else
                            {
                                // existing scheduler still active.... mark it in case the logic should ever be to shut down schedulers
                                _schedulers[scheduler.SchedulerId].FoundInCache = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        
        public static void StopAllSchedulers()
        {
            try
            {
                lock (_cacheLock)
                {
                    if (_schedulers != null)
                    {
                        Logger.Publish(NEXTEP.Log.LogLevel.Informational, "GlobalScheduler.SchedulersRemoved() - stopping all schedulers");

                        //tell the schedules to stop... wait until they are all stopped
                        //this is to allow any currently running schedule to finish before stopping them all
                        System.Threading.Tasks.Parallel.ForEach(_schedulers.Values, (scheduler) =>
                        {
                            Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"GlobalScheduler.SchedulersRemoved() - stopping scheduler: {scheduler.JobsType.ToString()} for company: {scheduler.CompanyCode}");
                            scheduler.Stop();
                            Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"GlobalScheduler.SchedulersRemoved() - scheduler: {scheduler.JobsType.ToString()} for company: {scheduler.CompanyCode} stopped");
                        });

                        _schedulers.Clear();
                        _schedulers = null;
                        Logger.Publish(NEXTEP.Log.LogLevel.Informational, "GlobalScheduler.SchedulersRemoved() - all schedulers have been stopped");
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }


        public static void AddCustomerScheduler(string companyId, JobType jobType)
        {
            using (SqlConnection con = Utilities.Database.GetMyNextepSqlConnection())
            {
                Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
                paramList.Add("JobType", (int)jobType, DbType.Int32, ParameterDirection.Input);
                Utilities.Database.Execute(con, "Scheduler_Add", paramList);
            }
        }
    }
}
