using NEXTEP.Log;

namespace NEXTEP.Gateway.Notification.Business
{
    public class BusinessRules
    {
        public bool Validate(NotificationParameters notificationParameters)
        {
            bool validated = true;
            if (string.IsNullOrEmpty(notificationParameters.ConnectionString))
            {
                validated = false;
                Logger.Publish(LogLevel.Informational, "NotificationHubConnection setting not found.");
            }

            if (string.IsNullOrEmpty(notificationParameters.NotificationHubName))
            {
                validated = false;
                Logger.Publish(LogLevel.Informational, "NotificationHubName setting not found.");
            }

            if (string.IsNullOrEmpty(notificationParameters.MobileAppDeviceInstallationId))
            {
                validated = false;
                Logger.Publish(LogLevel.Informational, "Device installation id not found.");
            }

            if (string.IsNullOrEmpty(notificationParameters.Message))
            {
                validated = false;
                Logger.Publish(LogLevel.Informational, "Message not found.");
            }

            if (string.IsNullOrEmpty(notificationParameters.MobileAppPlatform))
            {
                validated = false;
                Logger.Publish(LogLevel.Informational, "Mobile application platform not found.");
            }

            return validated;
        }
    }
}
