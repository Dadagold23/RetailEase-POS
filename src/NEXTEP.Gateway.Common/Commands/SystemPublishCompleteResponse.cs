using System;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;
using System.Threading;
using System.Text;
using System.Net;
using System.IO;
using static NEXTEP.Gateway.Common.API.SystemPublishLog;

namespace NEXTEP.Gateway.Common.Commands
{
    public class SystemPublishCompleteResponse : BaseCommand
    {
        public override void Parse()
        {
            try
            {
                string publishId = CommandXml.DocumentElement.GetAttribute("publishid");
                string isScheduled = CommandXml.DocumentElement.GetAttribute("isscheduled");
                string scheduledUser = CommandXml.DocumentElement.GetAttribute("username");
                string myNextepUrl = NEXTEP.Gateway.Common.Properties.Settings.Default.ApplicationURL;
                if (!myNextepUrl.EndsWith("/"))
                {
                    myNextepUrl = $"{myNextepUrl}/";
                }
                string actionUrl = $"{myNextepUrl}web/MenuManagement/menumanagement.asmx?op=NofifySystemPublishComplete";

                Logger.Publish(Log.LogLevel.Informational,
                    string.Format("SystemPublishCompleteResponse received for company: {0}, location: {1}, publishId: {2}, isScheduled: {3}, scheduledUser: {4}, actionUrl: {5}",
                    CompanyIdentifier, LocationIdentifier, publishId, isScheduled, scheduledUser, actionUrl));

                int fileType = PublishItemTracking.CONFIGURATION_FILE_TYPE_ENUMERATION_TO_PUBLISH_ITEM_TYPE_ENUMERATION_CONVERSION_RATIO_NUMBER;
                PublishItemType pit = (PublishItemType)Enum.Parse(typeof(PublishItemType), fileType.ToString());
                PublishItemTracking.TrackPublishItemChange(Location.LocationId, PublishItemCategory.CongifurationData, pit, false);

                // Need to do the following things after publishing completely from the TM
                if (isScheduled.ToLower() == "true"
                    && !string.IsNullOrWhiteSpace(scheduledUser)
                    && !string.IsNullOrWhiteSpace(actionUrl))
                {
                    NofifyMyNextepSystemPublishComplete(Company.CompanyId, Location.LocationId, scheduledUser, actionUrl);
                }
                SystemPublishLog.UpdateSystemManagementPublishCompleteStatus(Company.CompanyId, new Guid(Location.LocationId), Location.LocationIdentifier, true, PublishFlagReasons.WebServiceReturn, publishId, bool.Parse(isScheduled));
                ThreadPool.QueueUserWorkItem(UpdateLocationData, Location.LocationId);
                API.Configuration.CleanOldConfiguraitonBackups(Company.CompanyId);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void UpdateLocationData(object state)
        {
            string locationId = (string)state;
            // Didn't really want to put this in the UI, but it's the spot in the logic it needs to happen....update the Universal Dashboard data after publish
            API.Universe.UniverseData.UpdateLocationData(locationId, true, true);
        }

        public void NofifyMyNextepSystemPublishComplete(string companyId, string locationId, string scheduledUser, string url)
        {
            StringBuilder soap = new StringBuilder();
            soap.Append("<?xml version=\"1.0\" encoding=\"utf-8\" ?>");
            soap.Append("<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">");
            soap.Append("<soap:Body>");
            soap.Append("<NofifySystemPublishComplete xmlns=\"http://www.nextepsystems.com/\">");
            soap.Append($"<companyId>{companyId}</companyId>");
            soap.Append($"<locationId>{locationId}</locationId>");
            soap.Append($"<scheduledUser>{scheduledUser}</scheduledUser>");
            soap.Append("</NofifySystemPublishComplete>");
            soap.Append("</soap:Body>");
            soap.Append("</soap:Envelope>");

            try
            {
                Uri uri = new Uri(url);
                WebRequest webRequest = WebRequest.Create(uri);
                webRequest.ContentType = "text/xml;charset=utf-8";
                webRequest.Method = "POST";
                using (Stream requestStream = webRequest.GetRequestStream())
                {
                    byte[] paraBytes = Encoding.UTF8.GetBytes(soap.ToString());
                    requestStream.Write(paraBytes, 0, paraBytes.Length);
                }

                HttpStatusCode respStatusCode = HttpStatusCode.OK;
                using (HttpWebResponse response = webRequest.GetResponse() as HttpWebResponse)
                {
                    respStatusCode = response.StatusCode;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, $"NofifyMyNextepSystemPublishComplete method error: {ex}");
            }
        }
    }
}

