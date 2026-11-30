using NEXTEP.Gateway.Notification.Business;
using Xunit;

namespace NEXTEP.Gateway.Notification.Tests
{
    
    public class PayloadTests
    {
        [Fact]
        public void Build_AndroidPayload_ReturnsExpectedValue()
        {
            Payload payload = new Payload();
            PushNotificationParameters pushNotificationParameters = GetStandardPushNotificationParameters();
            pushNotificationParameters.MobileAppPlatform = "android";
            
            string payloadResult = payload.Build(pushNotificationParameters);

            string expectedResult = "{ \"notification\": { \"title\" : \"Notification\", \"body\" : \"notification text\"}, \"data\": { \"location\" : \"NLARIS01\", \"orderid\" : \"12345\", \"orderintid\" : \"34567\", \"orderorigin\" : \"0\", \"formattedordernumber\" : \"34\" } }";
            Assert.True(payloadResult == expectedResult);
        }

        [Fact]
        public void Build_iOSPayload_ReturnsExpectedValue()
        {
            Payload payload = new Payload();
            PushNotificationParameters pushNotificationParameters = GetStandardPushNotificationParameters();
            pushNotificationParameters.MobileAppPlatform = "ios";
            string payloadResult = payload.Build(pushNotificationParameters);

            string expectedResult = "{ \"aps\" : {\"alert\" : \"notification text\"}, \"data\": { \"location\" : \"NLARIS01\", \"orderid\" : \"12345\", \"orderintid\" : \"34567\", \"orderorigin\" : \"0\", \"formattedordernumber\" : \"34\" } }";
            Assert.True(payloadResult == expectedResult);
        }

        private PushNotificationParameters GetStandardPushNotificationParameters()
        {
            PushNotificationParameters pushNotificationParameters = new PushNotificationParameters();
            pushNotificationParameters.Message = "notification text";
            pushNotificationParameters.LocationId = "NLARIS01";
            pushNotificationParameters.OrderId = "12345";
            pushNotificationParameters.OrderIntId = "34567";
            pushNotificationParameters.Origin = "0";
            pushNotificationParameters.FormattedOrderNumber = "34";

            return pushNotificationParameters;
        }
    }
}
