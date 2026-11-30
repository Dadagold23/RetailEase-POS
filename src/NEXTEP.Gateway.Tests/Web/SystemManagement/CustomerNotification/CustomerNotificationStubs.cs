using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Stubs
{
    public class CustomerNotificationStubs
    {
        public string Startdate;
        public string Title;
        public string Text;
        public string NotificationType;
        public string[] Revenuecenters;
        public bool Canclose;
        public bool Broadcast;
        public int index;

        public CustomerNotificationStubs() { }

        public List<CustomerNotificationStubs> CreateTestNotificationData(int listSize)
        {
            List<CustomerNotificationStubs> notificationList = new List<CustomerNotificationStubs>();
            for (int i = 0; i < listSize; i++)
            {
                CustomerNotificationStubs cns = new CustomerNotificationStubs();
                string[] revCen1 = new string[] { "3b21a069-1d50-43dd-9a7d-cf6b686a1e32" };
                string[] revCen2 = new string[] { "a22ecfaf-bef4-4a87-9bab-e1c25df9ae84", "b4dc2853-d928-4218-9669-4ca28e06c272" };
                cns.Startdate = DateTime.Now.AddDays(i).ToString("MM/dd/yyyy h:mm tt");
                cns.Title = $"Test notification Title {i}";
                cns.Text = $"Test notification Message {i}";
                cns.NotificationType = i % 2 == 0 ? "info" : "warn";
                cns.Revenuecenters = i % 2 == 0 ? revCen2 : revCen1;
                cns.Canclose = i % 2 == 0;
                cns.Broadcast = i % 2 != 0;
                cns.index = i;
                notificationList.Add(cns);
            }
            return notificationList;
        }

        public static string CreateNotificationStubObject()
        {
            CustomerNotificationStubs cns = new CustomerNotificationStubs();
            List<CustomerNotificationStubs> cnsList = cns.CreateTestNotificationData(2);
            string returnObject = "[";
            foreach (CustomerNotificationStubs notification in cnsList)
            {
                returnObject += JsonConvert.SerializeObject(notification);
                if (notification != cnsList[cnsList.Count - 1])
                {
                    returnObject += ",";
                }
            }
            return returnObject += "]";
        }
    }
}
