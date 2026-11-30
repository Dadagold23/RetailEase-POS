namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    // References for GuestAccountLocalTypeScheduleSetting to specifically reference multiple GuestAccountLocalTypes
    public class GuestAccountLocalTypeScheduleLink
    {
        public int GuestAccountLocalTypeScheduleLinkId { get; set; }
        public int GuestAccountLocalTypeScheduleSettingId { get; set; }
        public int GuestAccountLocalTypeId { get; set; }
        public string LocalTypeName { get; set; }
        public string ConversionValue { get; set; }
    }
}
