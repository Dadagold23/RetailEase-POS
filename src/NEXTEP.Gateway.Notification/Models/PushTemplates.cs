
namespace NEXTEP.Gateway.Notification.Models
{
    public class PushTemplates
    {
        public class Generic
        {
            public const string Android = "{ \"notification\": { \"title\" : \"Notification\", \"body\" : \"$(notificationMessage)\"}, \"data\": { \"location\" : \"$(location)\", \"orderid\" : \"$(orderid)\", \"orderintid\" : \"$(orderintid)\", \"orderorigin\" : \"$(origin)\", \"formattedordernumber\" : \"$(formattedordernumber)\" } }";
            public const string iOS = "{ \"aps\" : {\"alert\" : \"$(notificationMessage)\"}, \"data\": { \"location\" : \"$(location)\", \"orderid\" : \"$(orderid)\", \"orderintid\" : \"$(orderintid)\", \"orderorigin\" : \"$(origin)\", \"formattedordernumber\" : \"$(formattedordernumber)\" } }";
        }
    }
}
