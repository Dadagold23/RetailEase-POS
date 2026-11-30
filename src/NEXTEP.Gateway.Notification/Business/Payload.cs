using NEXTEP.Gateway.Notification.Models;

namespace NEXTEP.Gateway.Notification.Business
{
    public class Payload
    {
        public string Build(PushNotificationParameters pushNotificationParameters)
        {
            string template;
            template = pushNotificationParameters.MobileAppPlatform == "android" ? PushTemplates.Generic.Android : PushTemplates.Generic.iOS;

            return template
                .Replace("$(notificationMessage)", pushNotificationParameters.Message)
                .Replace("$(location)", pushNotificationParameters.LocationId)
                .Replace("$(origin)", pushNotificationParameters.Origin)
                .Replace("$(orderid)", pushNotificationParameters.OrderId)
                .Replace("$(orderintid)", pushNotificationParameters.OrderIntId)
                .Replace("$(formattedordernumber)", pushNotificationParameters.FormattedOrderNumber);
        }
    }
}