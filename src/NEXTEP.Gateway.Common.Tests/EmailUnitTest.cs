using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Configuration;
using NEXTEP.Gateway.Common.Tests;
using System.Collections.Specialized;
using System.Collections.Generic;
using System.Linq;

namespace NEXTEP.Gateway.Common.Tests
{
    [TestClass]
    public class EmailUnitTest
    {
        /// <summary>
        /// Test settings
        /// Add keyvalue pairs string string to mock up app.config or web.config settings
        /// </summary>
        public List<KeyValuePair<string, string>> settings = new List<KeyValuePair<string, string>>() {
            new KeyValuePair<string, string>("validEmail", "snewell@sicom.com"),
            new KeyValuePair<string, string>("invalidEmail", "abc.com")
        };

        [TestMethod]
        public void ValidEmailAddress_Test()
        {
            TestConfiguration tc = new TestConfiguration(settings);
            Assert.IsTrue(IsValidEmail(tc.GetMockedSetting("validEmail")));
        }

        [TestMethod]
        public void InvalidEmailTest()
        {
            TestConfiguration tc = new TestConfiguration(settings);
            Assert.IsFalse(IsValidEmail(tc.GetMockedSetting("invalidEmail")));
        }

        [TestMethod]
        public void AlertEmail_Test()
        {
            TestConfiguration tc = new TestConfiguration(settings);

            FakeSmtpClient fclient = new FakeSmtpClient();

            Assert.IsTrue(IsValidEmail(tc.GetMockedSetting("validEmail")));
            Assert.IsFalse(IsValidEmail(tc.GetMockedSetting("invalidEmail")));
            if(IsValidEmail(tc.GetMockedSetting("validEmail")))
            {
                Assert.IsFalse(fclient.MailSent);
                fclient.Send(GenerateTestEmail(tc.GetMockedSetting("validEmail")));
            }
            
        }

        //testing setup
        //mock config settings
        public interface IConfigurationManager
        {
            string GetMockedSetting(string key);
        }
        public class TestConfiguration : IConfigurationManager
        {
            private List<KeyValuePair<string, string>> mockedSettings;
            public TestConfiguration(List<KeyValuePair<string, string>> settingsList)
            {
                this.mockedSettings = settingsList;
            }

            public string GetMockedSetting(string key)
            {
                return mockedSettings.FirstOrDefault(ms => ms.Key == key).Value;
            }
        }

        //fake smtp setup
        public interface ISmtpClient
        {
            void Send(MailMessage message);
        }

        public class FakeSmtpClient : ISmtpClient
        {
            public bool MailSent { get; set; }
            public FakeSmtpClient()
            {
                MailSent = false;
            }
            public void Send(MailMessage message)
            {
                MailSent = true;
            }
        }

        //helper methods
        public bool IsValidEmail(string address)
        {
            return Regex.IsMatch(address, @"^([0-9a-zA-Z]([-\.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9})$");
        }

        public MailMessage GenerateTestEmail(string address)
        {
            MailMessage mess = new MailMessage("testuser@sicom.com", address);
            mess.IsBodyHtml = false;
            mess.Subject = "Test Alert Email";
            mess.Body = $"This is a test email from nextep system alerts.";
            return mess;
        }
    }   
}
