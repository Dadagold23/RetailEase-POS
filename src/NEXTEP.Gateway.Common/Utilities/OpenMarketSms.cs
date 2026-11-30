using System;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class OpenMarketSms
    {
        //private static string phoneNumber;
        //private static string message;
        private static int _openMarketAddressIndex = 0;
        private static string[] _openMarketNums = Properties.Settings.Default.OpenMarket_API_SendNums.Split(',');
        private static DateTime[] _openMarketLastSent = null;

        private static XmlTextWriter GenerateOpenMarketMessage(StringBuilder _request, int useThisTimeAround, string phoneNumber, string message)
        {
            XmlTextWriter writer = new XmlTextWriter(new StringWriter(_request));
            // Create mobileTerminate (main) element and add two attributes
            writer.WriteStartElement("mobileTerminate");
            writer.WriteAttributeString("promotional", "false");
            // Create options element and four attributes
            writer.WriteStartElement("options");
            writer.WriteAttributeString("note1", "");             // Can set this to anything - shows up in OM control panel
            writer.WriteAttributeString("note2", "");             // Can set this to anything - shows up in OM control panel
            writer.WriteAttributeString("programId", "639837");         // Can set this to anything - shows up in OM control panel
            writer.WriteAttributeString("flash", "false");
            writer.WriteEndElement();                                           // Close options element
            if (!phoneNumber.StartsWith("1") || phoneNumber.Length < 10)
            {
                phoneNumber = $"1{phoneNumber}";
            }
            // Create destination element and add two attributes 
            writer.WriteStartElement("destination");
            writer.WriteAttributeString("address", phoneNumber);
            writer.WriteAttributeString("operator", "");                        // Can set this to anything - shows up in OM control panel
            writer.WriteEndElement();                                           // Close destination element
            // Create source element and add one attribute (ton attribute was removed per OpenMarket's recommendation)
            writer.WriteStartElement("source");
            writer.WriteAttributeString("address", _openMarketNums[useThisTimeAround]);              // Rotate through all available long codes
            writer.WriteEndElement();                                           // Close source element
            // Create message element and add three attributes
            writer.WriteStartElement("message");
            writer.WriteAttributeString("type", "text");
            writer.WriteAttributeString("mlc", "segment");
            writer.WriteAttributeString("validityPeriod", "259200");
            // Create content element within message element and add the message value
            writer.WriteStartElement("content");
            writer.WriteValue(message);
            writer.WriteEndElement();                                           // Close the content element
            writer.WriteEndElement();                                           // Close the message element
            writer.WriteEndElement();                                           // Close the mobileTerminate (main) element
            return writer;
        }

        public static void SendSms(string phoneNumber, string message)
        {
            SetOpenMarketLastSent();

            string smsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "openMarketsms.txt");
            if (File.Exists(smsFile))
            {
                int useThisTimeAround = _openMarketAddressIndex;
                // Increment or reset the OpenMarket address counter immediately to create a round robin SMS source!
                if (_openMarketAddressIndex > (Properties.Settings.Default.OpenMarket_API_SendNums.Split(',').Length - 2))
                {
                    _openMarketAddressIndex = 0;
                }
                else
                {
                    _openMarketAddressIndex++;
                }

                try
                {
                    // Build the OGM
                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(Properties.Settings.Default.OpenMarket_API_URL);
                    StringBuilder _request;
                    XmlTextWriter writer;
                    _request = new StringBuilder();
                    writer = GenerateOpenMarketMessage(_request, useThisTimeAround, phoneNumber, message);
                    //Check the last sent a message was sent to the current address - if too soon, then delay.
                    TimeSpan ts = DateTime.Now.Subtract(_openMarketLastSent[useThisTimeAround]);
                    while (ts.TotalMilliseconds < 1000)
                    {
                        System.Threading.Thread.Sleep(100);
                        ts = DateTime.Now.Subtract(_openMarketLastSent[useThisTimeAround]);
                    }

                    // Now send the request and wait for the response
                    byte[] credentialBuffer = new UTF8Encoding().GetBytes(Properties.Settings.Default.OpenMarket_API_Acct + ":" + Properties.Settings.Default.OpenMarket_API_PW);
                    req.Headers["Authorization"] = "Basic " + Convert.ToBase64String(credentialBuffer);
                    req.ContentType = "application/xml; encoding='utf-8'";

                    byte[] bytes;
                    bytes = System.Text.Encoding.ASCII.GetBytes(_request.ToString());
                    req.ContentLength = bytes.Length;
                    req.Method = "POST";
                    Stream requestStream = req.GetRequestStream();
                    requestStream.Write(bytes, 0, bytes.Length);
                    requestStream.Close();
                    // Fetch the response and log it
                    HttpWebResponse response;
                    response = (HttpWebResponse)req.GetResponse();
                    // Set the _openMarketLastSent value to right now...
                    _openMarketLastSent[useThisTimeAround] = DateTime.Now;
                    new Sms().LogSms(_request.ToString(), response.StatusDescription + ":" + response.Headers);
                }
                catch (Exception ex)
                {
                    new Sms().LogExceptionMessage("OpenMarketSms.SendSms():", ex);
                }
            }
            else
            {
                new Sms().LogSmsFileNotFound(smsFile);
            }
        }

        private static void SetOpenMarketLastSent()
        {
            _openMarketLastSent = new DateTime[_openMarketNums.Length];
            for (int ctr = 0; ctr < _openMarketLastSent.Length; ctr++)
            {
                _openMarketLastSent[ctr] = DateTime.MinValue;
            }
        }

        public void ReceiveSms()
        {
            throw new OpenMarketException();
        }

    }

    public class OpenMarketException : Exception { }
}
