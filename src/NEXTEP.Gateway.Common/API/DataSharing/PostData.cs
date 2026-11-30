using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;

namespace NEXTEP.Gateway.Common.API.DataSharing
{
    [Serializable]
    public class PostData
    {
        public string _companyIdentifier;

        public bool ValidJson;
        public DateTime StartDate;
        public DateTime EndDate;
        public Guid APIKey;
        public DataSharingSettings Settings;

        public PostData() { }

        public PostData(XElement customXML, string companyIdentifier)
        {
            this.Settings = new DataSharingSettings(customXML);
            this.APIKey = this.Settings.PollingApiKey;
            this.StartDate = DateTime.Now;
            this.EndDate = this.StartDate.AddDays(1);
        }

        public PostData(JObject passedJson, string companyIdentifier)
        {
            APIKey = Guid.Empty;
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
                            APIKey = new Guid(passedJson.GetValue("apiKey").ToString());
                        }
                        else
                        {
                            APIKey = new Guid(passedJson.GetValue("APIKey").ToString());
                        }
                    }
                    if(passedJson["Settings"] != null)
                    {
                        JObject settings = (JObject)passedJson["Settings"];
                        Settings = new DataSharingSettings()
                        {
                            PublishingUrl = settings.GetValue("PublishingUrl").ToString(),
                            PublishingUsername = settings.GetValue("PublishingUsername").ToString(),
                            PublishingPassword = settings.GetValue("PublishingPassword").ToString(),
                            PublishingUseSecureFTP = bool.Parse(settings.GetValue("PublishingUseSecureFTP").ToString()),
                            PublishingDirectory = settings.GetValue("PublishingDirectory").ToString(),
                            PublishingFilename = settings.GetValue("PublishingFilename").ToString()
                        };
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

        public bool DatesAreValid()
        {
            bool datesAreValid = ((StartDate != null && StartDate != DateTime.MinValue) && (EndDate != null && EndDate != DateTime.MaxValue));
            TimeSpan requestedRange = (EndDate - StartDate);
            if (requestedRange.TotalHours > 24) //Don't allow more than 1 day worth of data
            {
                datesAreValid = false;
            }
            return datesAreValid;
        }
    }
}
