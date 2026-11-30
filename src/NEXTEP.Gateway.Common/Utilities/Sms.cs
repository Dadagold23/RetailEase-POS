using NEXTEP.Log;
using System;
using System.IO;
using System.Xml;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class Sms
    {
        private object _logLock = new object();
        public int _smsCount = 0;

        private void CountSMS()
        {
            _smsCount++;
            API.Logger.Publish(Log.LogLevel.Informational, "SMS Count is " + _smsCount);
        }

        public void SendSmsAsEmail(string fromAddress, string phoneNumber, string message)
        {
            CountSMS();
            Logger.Publish(LogLevel.Informational, "MyNextep Sending Sms Start:");
            if (phoneNumber.Contains("@"))
            {
                Email.SendEmail(fromAddress, phoneNumber, string.Empty, message);
            }
            else
            {
                XmlDocument carriersXml = new XmlDocument();
                string carriersXmlString = Utilities.WebFilePathUtility.GetFileContents(string.Empty, "Carriers.xml");
                if (carriersXmlString == null || carriersXmlString.Length == 0)
                {
                    carriersXmlString = Utilities.WebFilePathUtility.GetFileContents("WebServices", "Carriers.xml");
                }
                carriersXml.LoadXml(carriersXmlString);
                XmlNodeList carriersList = carriersXml.DocumentElement.SelectNodes("./carrier");

                for (int i = 0; i < carriersList.Count; i++)
                {
                    XmlElement carrierXml = (XmlElement)carriersList[i];
                    Email.SendEmail(fromAddress, phoneNumber + "@" + carrierXml.GetAttribute("domain"), string.Empty, message);
                }
            }
        }       

        public void LogSms(string request, string response)
        {
            try
            {
                //single file logging....
                lock (_logLock)
                {
                    string logName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log");
                    logName = Path.Combine(logName, $"smslogs {DateTime.Now.ToString("yyyy-MM-dd")}.log");
                    string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    using (StreamWriter writer = new StreamWriter(logName, true))
                    {
                        writer.WriteLine(date + "\tRequest: " + request);
                        writer.WriteLine(date + "\tResponse: " + response);
                    }
                }
            }
            catch(Exception ex)
            {
                LogExceptionMessage("LogSms():", ex);
            }
        }

        public void LogExceptionMessage(string failingMethod, Exception ex)
        {
            Logger.Publish(LogLevel.Informational, $"{failingMethod} failed.");
            Logger.Publish(LogLevel.Informational, ex.Message);
            Logger.Publish(LogLevel.Informational, ex.StackTrace);
        }

        public void LogSmsFileNotFound(string smsFile)
        {
            Logger.Publish(LogLevel.Informational, $"Sms file: {smsFile} not found. Terminating send sms function.");
        }
    }
}
