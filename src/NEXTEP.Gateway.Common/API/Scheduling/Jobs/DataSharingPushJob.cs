using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using NEXTEP.Common.Enumerations;
using NEXTEP.Common.Utilities;
using NEXTEP.Gateway.Common.API.DataSharing;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
    public class DataSharingPushJob : ScheduleJob
    {
        private readonly string DATASHARING_PUSHREQUEST_URL = Properties.Settings.Default.DataSharingPushUrl;

        private DataSharingSettings _dataSharingSettings;
        public XElement CustomXML { get; set; }

        public DataSharingSettings Settings
        {
            get
            {
                if(_dataSharingSettings == null)
                {
                    _dataSharingSettings = new DataSharingSettings(CustomXML);
                }

                return _dataSharingSettings;
            }
        }

        public override ScheduleJobResult Execute(string connectionString, Scheduler scheduler)
        {
            Settings.Init();
            ScheduleJobResult result = new ScheduleJobResult(ScheduleJobId, this.ScheduleJobResultId);
            try
            {
                //Locations.GetLocation(CompanyId, locationId);
                
                JsonSerializerSettings jsonSettings = new JsonSerializerSettings()
                {
                    Formatting = Newtonsoft.Json.Formatting.Indented,
                    ContractResolver = new CamelCasePropertyNamesContractResolver(),
                    NullValueHandling = NullValueHandling.Ignore
                };

                Guid apiKey = Guid.Empty;
                Schedule schedule = Schedule.Get(ScheduleJobId);
                DateTime beginDate = schedule.NextRunDateTime(DateTime.UtcNow);
                Company comp = Company.GetCompany(CompanyId.ToString());
                DataSharingRequest request = DataSharingRequest.GetRequest(comp.CompanyIdentifier, CustomXML, scheduler);
                Settings.Init();
                Settings.Request = request;
                PostData postData = new PostData(CustomXML, comp.CompanyIdentifier);
                postData.StartDate = request.StartDate;
                postData.EndDate = request.EndDate;
                postData.APIKey = request.ApiKey;
                postData.Settings = Settings;
                HttpWebRequest wr = WebRequest.Create(DATASHARING_PUSHREQUEST_URL) as HttpWebRequest;
                string sb = JsonConvert.SerializeObject(postData, jsonSettings);
                wr.Method = "POST";
                wr.ContentType = "application/json; charset=UTF-8";

                byte[] bt = Encoding.UTF8.GetBytes(sb);

                Stream st = wr.GetRequestStream();
                st.Write(bt, 0, bt.Length);
                st.Close();

                Log.Logger.Publish(Log.LogLevel.Debug, $"Sending request with post data {sb} to {wr.RequestUri}.");
                using (HttpWebResponse resp = wr.GetResponse() as HttpWebResponse)
                {
                    if (resp.StatusCode != HttpStatusCode.OK) throw new Exception(String.Format("Server error (HTTP {0}: {1}).", resp.StatusCode, resp.StatusDescription));
                    Stream resultStream = resp.GetResponseStream();
                    StreamReader sr = new StreamReader(resultStream);
                    string resultString = sr.ReadToEnd();
                }

                result.Result = ResultType.Success;

            }
            catch (Exception ex)

            {
                Log.Logger.Publish(ex);
                result.Result = ResultType.Failure;
            }

            return result;
        }
    }
}
