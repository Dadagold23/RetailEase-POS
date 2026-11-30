using NEXTEP.Gateway.Stubs;
using NEXTEP.Gateway.Web.SystemManagement;
using System.Collections.Generic;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Tests.Web.SystemManagement
{
    public class CustomerNotificationTests
    {
        // method we're testing will require a JSON formated string

        [Fact(DisplayName = "GtNotificationData(): This is not a notification panel. Returns Empty string.")]
        public void PanelIsNotNotification_ReturnEmptyString()
        {
            CustomerNotificationTestSubclass customerNotification = new CustomerNotificationTestSubclass();
            Equal(string.Empty, customerNotification.GetNotificationData(string.Empty, string.Empty, "NotANotificationPanel", true));
        }

        [Fact(DisplayName = "GetNotificationData(): When we have a notification panel. Return customer notification data")]
        public void WhenWeHaveaNotificationPanel_ReturnCustomerNotificationString()
        {
            CustomerNotificationTestSubclass customer = new CustomerNotificationTestSubclass();

            var result = customer.GetNotificationData(string.Empty, string.Empty, "notifications", true);
            NotEmpty(result);
            Contains("Title\":", result);
            Contains("Startdate\":", result);
            Contains("Text\":", result);
            Contains("NotificationType\":", result);
        }

        [Fact(DisplayName = "GetNotificationJSON(): When we have a notification panel. Return multilple customer notification data")]
        public void WhenWeHaveaNotificationPanel_ReturnMultipleCustomerNotificationString()
        {
            CustomerNotificationTestSubclass customer = new CustomerNotificationTestSubclass();
            var result = customer.GetNotificationData(string.Empty, string.Empty, "notifications", true);
            True(MultipleNotificationElementsContainSameProperties(result));

        }

        private static bool MultipleNotificationElementsContainSameProperties(string result)
        {
            List<string> propertyList = new List<string>() { "Title\":", "Startdate\":", "Text\":", "NotificationType\":" };
            bool allValuesPresentMultipleTimes = false;
            foreach (string propertyName in propertyList)
            {
                allValuesPresentMultipleTimes = DoesPropertyExistsMultipleTimes(result, propertyName);
                if (!allValuesPresentMultipleTimes)
                {
                    break;
                }
            }
            return allValuesPresentMultipleTimes;
        }

        private static bool DoesPropertyExistsMultipleTimes(string result, string propertyName)
        {
            int firstIndexOf = result.IndexOf(propertyName);
            int lastIndexOf = result.LastIndexOf(propertyName);
            return firstIndexOf != lastIndexOf && firstIndexOf != -1;
        }

        private class CustomerNotificationTestSubclass : CustomerNotification
        {
            public CustomerNotificationTestSubclass() { }
            
            public override string GetNotificationData(string customerName, string locationId, string panelName, bool isTest)
            {
                if (panelName == "notifications")
                {
                    return CustomerNotificationStubs.CreateNotificationStubObject();
                }
                return string.Empty;
            }
        }
    }
}
