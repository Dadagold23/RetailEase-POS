using NEXTEP.Gateway.Notification.Business;
using Xunit;

namespace NEXTEP.Gateway.Notification.Tests
{
    
    public class BusinessRuleTests
    {
        [Fact]
        public void Validate_EmptyConnectionString_ReturnsFalse()
        {
            BusinessRules businessRules = new BusinessRules();
            NotificationParameters notificationParameters = GetStandardNotificationParameters();
            notificationParameters.ConnectionString = string.Empty;

            bool validated = businessRules.Validate(notificationParameters);
            Assert.False(validated);
        }

        [Fact]
        public void Validate_EmptyNotificationHubName_ReturnsFalse()
        {
            BusinessRules businessRules = new BusinessRules();
            NotificationParameters notificationParameters = GetStandardNotificationParameters();
            notificationParameters.NotificationHubName = string.Empty;

            bool validated = businessRules.Validate(notificationParameters);
            Assert.False(validated);
        }

        [Fact]
        public void Validate_EmptyMobileAppDeviceInstallationId_ReturnsFalse()
        {
            BusinessRules businessRules = new BusinessRules();
            NotificationParameters notificationParameters = GetStandardNotificationParameters();
            notificationParameters.MobileAppDeviceInstallationId = string.Empty;

            bool validated = businessRules.Validate(notificationParameters);
            Assert.False(validated);
        }

        [Fact]
        public void Validate_NullMobileAppDeviceInstallationId_ReturnsFalse()
        {
            BusinessRules businessRules = new BusinessRules();
            NotificationParameters notificationParameters = GetStandardNotificationParameters();
            notificationParameters.MobileAppDeviceInstallationId = null;

            bool validated = businessRules.Validate(notificationParameters);
            Assert.False(validated);
        }

        [Fact]
        public void Validate_EmptyMobileAppPlatform_ReturnsFalse()
        {
            BusinessRules businessRules = new BusinessRules();
            NotificationParameters notificationParameters = GetStandardNotificationParameters();
            notificationParameters.MobileAppPlatform = string.Empty;

            bool validated = businessRules.Validate(notificationParameters);
            Assert.False(validated);
        }

        [Fact]
        public void Validate_NullMobileAppPlatform_ReturnsFalse()
        {
            BusinessRules businessRules = new BusinessRules();
            NotificationParameters notificationParameters = GetStandardNotificationParameters();
            notificationParameters.MobileAppPlatform = null;

            bool validated = businessRules.Validate(notificationParameters);
            Assert.False(validated);
        }

        [Fact]
        public void Validate_EmptyMessage_ReturnsFalse()
        {
            BusinessRules businessRules = new BusinessRules();
            NotificationParameters notificationParameters = GetStandardNotificationParameters();
            notificationParameters.Message = string.Empty;

            bool validated = businessRules.Validate(notificationParameters);
            Assert.False(validated);
        }

        [Fact]
        public void Validate_NullMessage_ReturnsFalse()
        {
            BusinessRules businessRules = new BusinessRules();
            NotificationParameters notificationParameters = GetStandardNotificationParameters();
            notificationParameters.Message = null;

            bool validated = businessRules.Validate(notificationParameters);
            Assert.False(validated);
        }

        [Fact]
        public void Validate_NullNotificationHubName_ReturnsFalse()
        {
            BusinessRules businessRules = new BusinessRules();
            NotificationParameters notificationParameters = GetStandardNotificationParameters();
            notificationParameters.NotificationHubName = null;

            bool validated = businessRules.Validate(notificationParameters);
            Assert.False(validated);
        }

        [Fact]
        public void Validate_NullConnectionString_ReturnsFalse()
        {
            BusinessRules businessRules = new BusinessRules();
            NotificationParameters notificationParameters = GetStandardNotificationParameters();
            notificationParameters.ConnectionString = null;

            bool validated = businessRules.Validate(notificationParameters);
            Assert.False(validated);
        }

        [Fact]
        public void Validate_PopulatedValues_ReturnsTrue()
        {
            BusinessRules businessRules = new BusinessRules();
            NotificationParameters notificationParameters = GetStandardNotificationParameters();
            
            bool validated = businessRules.Validate(notificationParameters);
            Assert.True(validated);
        }

        private NotificationParameters GetStandardNotificationParameters()
        {
            return new NotificationParameters
            {
                ConnectionString = "connection string value",
                Message = "message",
                MobileAppDeviceInstallationId = "12345",
                MobileAppPlatform = "android",
                NotificationHubName = "nextep hub name"
            };
        }
    }
}
