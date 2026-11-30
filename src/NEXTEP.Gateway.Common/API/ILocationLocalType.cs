using NEXTEP.Gateway.Common.API.GuestAccounts;
using System.Data;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public interface ILocationLocalType
    {
        string LocalTypeId { get; set; }
        string Name { get; set; }
        decimal? UsageAmount { get; set; }
        decimal? DailyUsageAmount { get; set; }
        GuestAccountLocalUsageType UsageType { get; set; }
        void BuildFromDataRow(DataRow dr);
        XmlWriter WriteElement(ref XmlWriter writer);
    }
}
