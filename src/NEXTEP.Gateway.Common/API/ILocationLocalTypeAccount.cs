using NEXTEP.Gateway.Common.API.GuestAccounts;
using System.Data;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public interface ILocationLocalTypeAccount
    {
        int GuestAccountLocalId { get; set; }
        int GuestAccountId { get; set; }
        string AccountNumber { get; set; }
        decimal Balance { get; set; }
        decimal? PointsBalance { get; set; }
        decimal GaLimit { get; set; }
        StatusType Status { get; set; }
        string LocalTypeId { get; set; }
        string Name { get; set; }
        GuestAccountLocalUsageType UsageType { get; set; }
        decimal Limit { get; set; }
        decimal DailyUsageAmount { get; set; }
        void BuildFromDataRow(DataRow dr);
        XmlWriter WriteElement(ref XmlWriter writer);
        string FormatPointsBalance(decimal? pointsBalance);
    }
}
