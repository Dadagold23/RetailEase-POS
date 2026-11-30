using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NEXTEP.Gateway.Common.API.Scheduling.Schedulers;


namespace NEXTEP.Gateway.Common.API.DataSharing
{
    public class DataSharingRequest
    {
        [JsonIgnore]
        public bool ValidJson = false;
        public DateTime StartDate;
        public DateTime EndDate;
        private string _companyIdentifier = string.Empty;

        public Guid ApiKey { get; set; }
        public DataSharingRequest() { }
        public DataSharingRequest(JObject passedJson, string companyIdentifier)
        {
            ApiKey = Guid.Empty;
            if (passedJson != null)
            {
                try
                {
                    if (passedJson.GetValue("startDate") != null || passedJson.GetValue("StartDate") != null)
                    {
                        if (passedJson.GetValue("startDate") != null)
                        {
                            StartDate = DateTime.Parse(passedJson.GetValue("startDate").ToString());
                        }
                        else
                        {
                            StartDate = DateTime.Parse(passedJson.GetValue("StartDate").ToString());
                        }
                    }

                    if (passedJson.GetValue("endDate") != null || passedJson.GetValue("EndDate") != null)
                    {
                        if (passedJson.GetValue("endDate") != null)
                        {
                            EndDate = DateTime.Parse(passedJson.GetValue("endDate").ToString());
                        }
                        else
                        {
                            EndDate = DateTime.Parse(passedJson.GetValue("EndDate").ToString());
                        }
                    }
                    if (passedJson.GetValue("apiKey") != null || passedJson.GetValue("APIKey") != null)
                    {
                        if (passedJson.GetValue("apiKey") != null)
                        {
                            ApiKey = new Guid(passedJson.GetValue("apiKey").ToString());
                        }
                        else
                        {
                            ApiKey = new Guid(passedJson.GetValue("APIKey").ToString());
                        }
                    }
                    _companyIdentifier = companyIdentifier;
                    ValidJson = true;
                }
                catch (Exception ex)
                {
                    ValidJson = false;
                    Log.Logger.Publish(Log.LogLevel.Debug, string.Format("Passed Json: {0}", passedJson.ToString()));
                    Log.Logger.Publish(ex);
                }
            }
            else
            {
                Log.Logger.Publish(Log.LogLevel.Debug, "Passed Json Is NULL");
            }
        }

        internal static DataSharingRequest GetRequest(string companyIdentifier, XElement customXML, Scheduler scheduler)
        {
            DataSharingRequest request = new DataSharingRequest()
            {
                ApiKey = Guid.ParseExact(customXML.Element("POLL").Attribute("apikey").Value.ToLower(), "N"),
                StartDate = scheduler.ExecuteTime.AddDays(-1),
                EndDate = scheduler.ExecuteTime
            };

            return request;
        }
    }
}
