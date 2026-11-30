using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Log;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
    public class SoftwareUpdateJob : ScheduleJob
    {
        public override ScheduleJobResult Execute(string connectionString, Scheduler scheduler)
        {
            ScheduleJobResult result = new ScheduleJobResult(ScheduleJobId, this.ScheduleJobResultId);
            try
            {
                // call the software updates api to deploy the release; reference id is the release thread id to deploy
                new SoftwareUpdateManagement().DeployRelease(this.ReferenceId);

                result.Result = ResultType.Success;
                result.ErrorMessage = "Success";
            }
            catch(Exception ex)
            {
                Logger.Publish(ex);
                result.Result = ResultType.Failure;
                result.ErrorMessage = ex.Message;
            }            
            return result;
        }        
    }
}
