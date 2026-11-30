using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
    class GuestAccountLocalMaintenanceJob : ScheduleJob
    {
        public override ScheduleJobResult Execute(string connectionString, Scheduler scheduler)
        {
            ScheduleJobResult result = new ScheduleJobResult(ScheduleJobId, this.ScheduleJobResultId);
            Dictionary<string, Company> companies = Company.GetAllCompaniesAsObjects();
            ParallelOptions pOptions = new ParallelOptions() { MaxDegreeOfParallelism = 3 };
            Parallel.ForEach(companies.Values.Where(u => Modules.GetDataBaseTypeByCompanyIdentifier(u.CompanyIdentifier) != Modules.DataBaseType.Deli), pOptions, 
                company => 
            {
                try
                {
                    DateTime unlockTime = DateTime.Now.AddHours(this.JobSchedule.SubFrequency * -1.0);
                    int affected = Common.API.GuestAccounts.GuestAccountLocal.UnLockAllAccounts(company.CompanyIdentifier, unlockTime);
                    if (affected > 0)
                    {
                        Log.Logger.Publish(Log.LogLevel.Informational, $"Unlocking any locked accounts for Customer {company.CompanyIdentifier}. Finished, {affected} account(s) unlocked.");
                    }
                }
                catch (Exception ex)
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"Exception Unlocking locked accounts for Customer {company.CompanyIdentifier}");
                    Logger.Publish(ex);
                }
            });

            return result;
        }
    }
}
