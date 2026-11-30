using System;
using System.Collections.Generic;
using System.Data;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
    public class GuestAccountLocalImportExportJob : ScheduleJob
    {
        private IEnumerable<GuestAccountLocalTypeLocationAutomationSetting> _automationSettings;
        public IEnumerable<GuestAccountLocalTypeLocationAutomationSetting> AutomationSettings
        {
            get
            {
                if (_automationSettings == null)
                {
                    _automationSettings = GuestAccountLocalTypeLocationAutomationSetting.GetByScheduleJobId(base.ScheduleJobId, Company.GetCompany(CompanyId.ToString()).CompanyIdentifier);
                }
                if(_automationSettings == null) { _automationSettings = new List<GuestAccountLocalTypeLocationAutomationSetting>(); }

                return _automationSettings;
            }

            set
            {
                _automationSettings = value;
            }
        }
        private List<GuestAccountLocalTypeLocationJobResult> _automationResults;
        public List<GuestAccountLocalTypeLocationJobResult> AutomationResults
        {
            get
            {
                if (_automationResults == null)
                {
                    _automationResults = new List<GuestAccountLocalTypeLocationJobResult>();
                }

                return _automationResults;
            }

            set
            {
                _automationResults = value;
            }
        }

        private bool Process()
        {
            bool success = true;

            try
            {
                foreach (GuestAccounts.GuestAccountLocalTypeLocationAutomationSetting setting in AutomationSettings)
                {
                    setting.CompanyId = CompanyId;
                    switch (setting.FileActionType)
                    {
                        case FileActionType.Import:
                            AutomationResults.Add(setting.ImportFile(CompanyId, null));
                            break;
                        case FileActionType.Export:
                            DateTime? startDate = setting.Schedule.PreviousCycleDateTime(Scheduler.ExecuteTime.Date.AddHours(this.HourToRun));
                            DateTime? endDate = setting.Schedule.NextRunDateTime(startDate.Value);
                            AutomationResults.Add(setting.ExportFile(CompanyId, startDate, endDate, null));
                            break;
                        case FileActionType.VoucherImport:
                            AutomationResults.Add(setting.VoucherImportFile(CompanyId, null));
                            break;
                    }
                }

                success = true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                success = false;
            }

            return success;
        }

        private void WriteJobResults(int scheduleJobResultId)
        {
            foreach (GuestAccountLocalTypeLocationJobResult result in AutomationResults)
            {
                result.ScheduleJobResultId = scheduleJobResultId;
                result.Save(Company.GetCompany(CompanyId.ToString()).CompanyIdentifier);
            }
        }

        public override ScheduleJobResult Execute(string connectionString, Scheduler scheduler)
        {
            this.Scheduler = scheduler;
            ScheduleJobResult result = new ScheduleJobResult(ScheduleJobId, this.ScheduleJobResultId);
            if (Process())
            {
                result.Result = ResultType.Success;
            }
            else
            {
                result.Result = ResultType.Failure;
            }

            result.Save(false);

            //now use the result.ScheduleJobResultId property to create the appropriate records for the ImportExport Job
            WriteJobResults(result.ScheduleJobResultId);
            
            return result;
        }

        // Get Last 5 and next 3
        public static List<ScheduleJobResult> GetScheduleJobLog(int? importScheduleJobId, int? exportScheduleJobId, int? voucherImportScheduleJobId, DateTime runDate)
        {
            SqlConnection sqlConn = new SqlConnection(Utilities.Database.GetMyNextepConnectionSring());
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@ImportScheduleJobId", SqlDbType.Int);
                prm[1] = new SqlParameter("@ExportScheduleJobId", SqlDbType.Int);
                prm[2] = new SqlParameter("@RunDate", SqlDbType.DateTime);
                prm[3] = new SqlParameter("@VoucherImportScheduleJobId", SqlDbType.Int);

                if (importScheduleJobId != null)
                {
                    prm[0].Value = importScheduleJobId;
                }
                if (exportScheduleJobId != null)
                {
                    prm[1].Value = exportScheduleJobId;
                }

                prm[2].Value = runDate;

                if (voucherImportScheduleJobId != null)
                {
                    prm[3].Value = voucherImportScheduleJobId;
                }

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "ScheduleJob_GetLog", prm);

                List<ScheduleJobResult> resultList = new List<ScheduleJobResult>();
                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        ScheduleJobResult result = new ScheduleJobResult();
                        if (dr["RunDate"] != DBNull.Value)
                        {
                            result.EndDate = Convert.ToDateTime(dr["RunDate"]);
                        }
                        if (dr["ResultType"] != DBNull.Value)
                        {
                            result.Result = (ResultType)dr["ResultType"];
                        }
                        if (dr["JobInfo"] != DBNull.Value)
                        {
                            result.ErrorMessage = Convert.ToString(dr["JobInfo"]);
                        }
                        resultList.Add(result);
                    }
                }

                return resultList;
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
