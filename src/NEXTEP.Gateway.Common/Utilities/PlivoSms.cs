using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class PlivoSms
    { 
        public static void SendSms(string phoneNumber, string message)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(Properties.Settings.Default.SMS_API_Base_URI);
                    byte[] byteArray = Encoding.ASCII.GetBytes(Properties.Settings.Default.SMS_API_Credentials);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    var json = new { src = Properties.Settings.Default.SMS_API_From, ToPhone = '1' + phoneNumber, text = message };
                    HttpResponseMessage response = client.PostAsJsonAsync(Properties.Settings.Default.SMS_API_Request_URI, json).Result;
                    new Sms().LogSms(json.ToString(), response.ToString());
                    if (!response.IsSuccessStatusCode)
                    {
                        Log.Logger.Publish(Log.LogLevel.Informational, $"SMS Message was not sent for SMS# {phoneNumber}.  Service error: {response.StatusCode}");
                    }
                }
            }
            catch(Exception ex)
            {
                new Sms().LogExceptionMessage("PlivoSms.SendSms():", ex);
            }
        }

        public void ReceiveSms()
        {
            throw new NotImplementedException();
        }
    }
}
