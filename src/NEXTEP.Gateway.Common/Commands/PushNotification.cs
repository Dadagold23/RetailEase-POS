using NEXTEP.Gateway.Notification.Business;
using System;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.Commands
{
    public class PushNotification: BaseCommand
    {
        public override void Parse()
        {
            Task task = Task.Factory.StartNew(new Action(() =>
            {
                try
                {
                    NotificationHub hub = new NotificationHub();

                    PushNotificationParameters pushNotificationParameters = new PushNotificationParameters
                    {
                        AppName = CommandXml.DocumentElement.GetAttribute("mobileappname"),
                        MobileAppDeviceInstallationId = CommandXml.DocumentElement.GetAttribute("mobileappdeviceinstallationid"),
                        Message = CommandXml.DocumentElement.GetAttribute("pushnotificationmessage"),
                        MobileAppPlatform = CommandXml.DocumentElement.GetAttribute("mobileappplatform"),
                        LocationId = CommandXml.DocumentElement.GetAttribute("locationid"),
                        OrderId = CommandXml.DocumentElement.GetAttribute("orderid"),
                        OrderIntId = CommandXml.DocumentElement.GetAttribute("orderintid"),
                        Origin = CommandXml.DocumentElement.GetAttribute("origin"),
                        FormattedOrderNumber = CommandXml.DocumentElement.GetAttribute("formattedordernumber")
                    };

                    hub.SendPushNotification(pushNotificationParameters);
                }
                catch (Exception ex)
                {
                    Log.Logger.Publish(ex);
                }
            }));
        }
    }

}
