using Microsoft.Azure.NotificationHubs;
using NEXTEP.Log;
using System;
using System.Configuration;

namespace NEXTEP.Gateway.Notification.Business
{
    public class NotificationHub
    {
        public void SendPushNotification(PushNotificationParameters pushNotificationParameters)
        {
            try
            {
                if (!string.IsNullOrEmpty(pushNotificationParameters.AppName))
                {
                    string connectionString = ConfigurationManager.AppSettings[pushNotificationParameters.AppName + "HubNotificationConnection"];
                    string notificationHubName = ConfigurationManager.AppSettings[pushNotificationParameters.AppName + "HubNotificationName"];
                    string mobileAppPlatformAndroid = "android";
                    string mobileAppPlatformiOS = "ios";

                    BusinessRules businessRules = new BusinessRules();
                    NotificationParameters notificationParameters = new NotificationParameters
                    {
                        ConnectionString = connectionString,
                        MobileAppDeviceInstallationId = pushNotificationParameters.MobileAppDeviceInstallationId,
                        Message = pushNotificationParameters.Message,
                        NotificationHubName = notificationHubName,
                        MobileAppPlatform = pushNotificationParameters.MobileAppPlatform
                    };

                    if (businessRules.Validate(notificationParameters))
                    {
                        NotificationHubClient notificationHubClient = NotificationHubClient.CreateClientFromConnectionString(connectionString, notificationHubName);

                        Payload payload = new Payload();
                        string payloadContents = payload.Build(pushNotificationParameters);

                        //We will log every push notification attempt.
                        Logger.Publish(LogLevel.Informational, 
                            $"Sending push notification. Payload: {payloadContents} " +
                            $"MobileAppDeviceInstallationId: {pushNotificationParameters.MobileAppDeviceInstallationId} " +
                            $"NotificationHubName: {notificationHubName} " +
                            $"NotificationHubConnection: {connectionString}");

                        if (pushNotificationParameters.MobileAppPlatform == mobileAppPlatformAndroid)
                        {
                            FcmNotification fcmNotification = new FcmNotification(payloadContents);
                            var result = notificationHubClient.SendDirectNotificationAsync(fcmNotification, pushNotificationParameters.MobileAppDeviceInstallationId);
                            result.Wait();
                            
                        }
                        else if (pushNotificationParameters.MobileAppPlatform == mobileAppPlatformiOS)
                        {
                            AppleNotification appleNotification = new AppleNotification(payloadContents);
                            var result = notificationHubClient.SendDirectNotificationAsync(appleNotification, pushNotificationParameters.MobileAppDeviceInstallationId);
                            result.Wait();
                        }
                        else
                        {
                            Logger.Publish(LogLevel.Informational, $"Unexpected application platform {pushNotificationParameters.MobileAppPlatform}. Notification not sent.");
                        }
                    }
                }
                else
                {
                    Logger.Publish(LogLevel.Informational, "AppName not defined on payload. Push notification unable to be sent.");
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
    }
}
