using NEXTEP.Gateway.Synchronization.Enumerations;

namespace NEXTEP.Gateway.Common.API.ThirdPartyMenuSync
{
    public struct MenuSyncRunResult
    {
        public FieldType Type { get; set; }
        public string OriginalValue { get; set; }
        public string NewValue { get; set; }
        public string POSID { get; set; }
    }
}