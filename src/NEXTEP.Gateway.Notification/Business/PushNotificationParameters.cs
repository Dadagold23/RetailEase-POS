namespace NEXTEP.Gateway.Notification.Business
{
    public struct PushNotificationParameters
    {
        public string MobileAppDeviceInstallationId { get; set; }
        public string Message { get; set; }
        public string MobileAppPlatform { get; set; }
        public string AppName { get; set; }
        public string OrderId { get; set; }
        public string OrderIntId { get; set; }
        public string Origin { get; set; }
        public string LocationId { get; set; }
        public string FormattedOrderNumber { get; set; }
    }
}
