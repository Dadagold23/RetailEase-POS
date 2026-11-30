using System;
using NEXTEP.Log;
using NEXTEP.Gateway.Common.Access;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Common;

namespace NEXTEP.Gateway.Common.Commands
{
    class SendSMS : BaseCommand
    {
        public override void Parse()
        {
            string from = CommandXml.DocumentElement.GetAttribute("from");
            string phonenumber = CommandXml.DocumentElement.GetAttribute("phonenumber");
            string message = CommandXml.DocumentElement.GetAttribute("message");
            string shortenUrlType = CommandXml.DocumentElement.GetAttribute("shortenurltype");
            string data = CommandXml.DocumentElement.GetAttribute("data");
            string context = CommandXml.DocumentElement.GetAttribute("context");

            Log.Logger.Publish(Log.LogLevel.Informational, $"SendSMS location {this.CompanyIdentifier}/{this.LocationIdentifier} to: {phonenumber}, message: {message} ");

            if (shortenUrlType.Length > 0)
            {
                UrlShorten.UrlShortenUsageType shortenUsageType = (UrlShorten.UrlShortenUsageType)Enum.Parse(typeof(UrlShorten.UrlShortenUsageType), shortenUrlType, true);
                switch (shortenUsageType)
                {
                    case UrlShorten.UrlShortenUsageType.Locker:
                        // the message attribute contains the orderid (GUID)
                        OrderManagement orderMgt = new OrderManagement(this.Company.CompanyId, data);
                        //SAVE DATA and CREATE URL
                        message = message + " " + UrlShorten.CreateUrl(UrlShorten.UrlShortenUsageType.Locker, new Guid(this.Location.CompanyId), orderMgt.OrderIntId, null, new Guid(this.Location.LocationId));

                        break;
                    default:
                        NEXTEP.Log.Logger.Publish(LogLevel.Informational, $"SendSMS.Parse - shorten type of {shortenUrlType} is not support");
                        break;
                }

            }

            //do async... don't wait. 
            System.Threading.Tasks.Task task = System.Threading.Tasks.Task.Factory.StartNew(new Action(() =>
            {
                SmsContext contextEnum = Enum.TryParse(context, out contextEnum) ? contextEnum : SmsContext.Unknown;
                try
                {
                    SmsProvider sms = new SmsProvider();
                    sms.SendSMS(phonenumber, message);
                    string connString = Database.GetTransDBConnectionString(this.Company.CompanyId);
                    WriteSmsToDatabase smsWriter = new WriteSmsToDatabase(this.Location.LocationId, contextEnum, "Sent", data, connString);
                    smsWriter.Save();
                }
                catch (Exception ext)
                {
                    NEXTEP.Log.Logger.Publish(ext);
                }
            }));
        }
    }
}
