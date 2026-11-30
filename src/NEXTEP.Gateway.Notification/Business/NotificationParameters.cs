namespace NEXTEP.Gateway.Notification.Business
{
    public struct NotificationParameters
    {
        public string ConnectionString { get; set; }
        public string NotificationHubName { get; set; }
        public string MobileAppDeviceInstallationId { get; set; }
        public string Message { get; set; }
        public string MobileAppPlatform { get; set; }
    }
}
