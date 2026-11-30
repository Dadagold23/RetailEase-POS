namespace NEXTEP.Gateway.Common.Utilities
{
    public interface ISms
    {
        void SendSMS(string number, string message);
        SmsProvider.ProviderType SetSmsProvider();
    }
}