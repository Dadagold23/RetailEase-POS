using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using System;
using System.Text;
using System.Net.Http;
using System.Web.Script.Serialization;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
    class ThirdPartyMenuSyncJob : ScheduleJob
    {
        public override ScheduleJobResult Execute(string connectionString, Scheduler scheduler)
        {
            ScheduleJobResult result = new ScheduleJobResult(ScheduleJobId, ScheduleJobResultId);

            try
            {
                string location = ThirdPartyMenuSyncSettings.ThirdPartyMenuSync_GetLocation(CompanyId.ToString(), this.ReferenceId);
                if (string.IsNullOrEmpty(location))
                {
                    result.ErrorMessage = "Location is missing";
                    result.Result = ResultType.NotRan;
                    return result;
                }

                SynchronizationInput syncInput = new SynchronizationInput();
                syncInput.CompanyId = CompanyId.ToString();
                syncInput.LocationId = location;
                syncInput.UserId = string.Empty;
                syncInput.Source = Convert.ToString((int)SynchronizationSource.RunFromScheduler);

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(syncInput);

                string uri = ThirdPartyMenuSyncSettings.GetThirdPartyMenuSyncApiUri();
                HttpClient client = new HttpClient();
                HttpContent httpContent = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage resp = client.PostAsync(uri, httpContent).Result;
                if (resp != null && resp.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    result.Result = ResultType.Success;
                    return result;
                }
            }
            catch(Exception ex)
            {
                result.ErrorMessage = ex.Message;
                Logger.Publish(ex);
            }

            result.Result = ResultType.Failure;
            return result;
        }
    }
}
