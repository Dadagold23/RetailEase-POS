using Amazon.SimpleNotificationService.Model;
using NEXTEP.Common;
using NEXTEP.Common.Enumerations;
using System;
using System.IO;
using System.Runtime.Serialization;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class AmazonSms
    {
        public static void SendSms(string phoneNumber, string textMessage)
        {
            string smsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "amazonsms.txt");
            if (File.Exists(smsFile))
            {
                try
                {
                    using (Amazon.SimpleNotificationService.AmazonSimpleNotificationServiceClient client = new Amazon.SimpleNotificationService.AmazonSimpleNotificationServiceClient())
                    {
                        PublishRequest req = new PublishRequest();
                        if (!phoneNumber.StartsWith("+") || phoneNumber.Length < 11) //add country code if one is not present
                        {
                            phoneNumber = "+1" + phoneNumber;
                        }
                        req.PhoneNumber = phoneNumber;
                        req.Message = textMessage;
                        PublishResponse resp = client.Publish(req);
                        new Sms().LogSms($"{phoneNumber} - {textMessage}", $"{resp.HttpStatusCode.ToString()} / {resp.MessageId}");
                    }
                }
                catch(Exception ex)
                {
                    new Sms().LogExceptionMessage("AmazonSms.SendSms():", ex);
                }
            }
            else
            {
                new Sms().LogSmsFileNotFound(smsFile);
            }
        }

        public void ReceiveSms()
        {
            throw new AmazonSmsException();
        }
    }

    public class AmazonSmsException : Exception
    {
        public AmazonSmsException()
        {
        }

        public AmazonSmsException(string message) : base(message)
        {
        }
    }
}
