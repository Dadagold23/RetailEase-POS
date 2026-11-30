using System;
using System.IO;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class SmsProvider : ISms
    {
        public enum ProviderType
        {
            OpenMarket = 0,
            Amazon = 1,
            Plivo = 2
        };
        private ProviderType providerType;

        public SmsProvider()
        {
            providerType = SetSmsProvider();
        }

        public ProviderType SetSmsProvider()
        {
            string openMarketSmsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "openMarketsms.txt");
            string amazonSmsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "amazonsms.txt");
            if (File.Exists(openMarketSmsFile))
            {
                return ProviderType.OpenMarket;
            }
            else if (File.Exists(amazonSmsFile))
            {
                return ProviderType.Amazon;
            }
            else
            {
                return ProviderType.Plivo;
            }
        }

        public void SendSMS(string phone, string message)
        {
            switch (providerType)
            {
                case ProviderType.OpenMarket:
                    {
                        OpenMarketSms.SendSms(phone, message);
                        break;
                    }
                case ProviderType.Amazon:
                    {
                        AmazonSms.SendSms(phone, message);
                        break;
                    }
                case ProviderType.Plivo:
                    {
                        PlivoSms.SendSms(phone, message);
                        break;
                    }
            }
        }
    }
}
