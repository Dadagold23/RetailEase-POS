using System.Web.Services;
using System.ComponentModel;
using System.IO;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.WebServices
{
    [WebService(Namespace = "http://reporting.nextepsystems.com/WebServices/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class LocationMessages : System.Web.Services.WebService
    {

        [WebMethod]
        public void SendSMS(string phoneNumber, string message, string from)
        {
            PublicWSLogger.LogWebService(string.Empty, from, "LocationMessages", "SendSMS", true);

            //Use SMS Provider Service if enableSMS.txt file exists
            if (File.Exists(string.Format("{0}\\enableSMS.txt", Common.Utilities.WebFilePathUtility.AppPath)))
            {
                SmsProvider sms = new SmsProvider();
                sms.SendSMS(phoneNumber, message);
            }
            else
            {
                Sms sms = new Sms();
                sms.SendSmsAsEmail(from, phoneNumber, message);
            }
        }


        [WebMethod]
        public void SendEmail(string toAddress, string fromAddress, string subject, string body)
        {
            PublicWSLogger.LogWebService(string.Empty, fromAddress, "LocationMessages", "SendEmail", false);
        }
    }
}
