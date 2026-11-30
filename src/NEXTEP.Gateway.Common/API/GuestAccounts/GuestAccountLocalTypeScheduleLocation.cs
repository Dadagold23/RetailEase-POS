using System;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    // References for GuestAccountLocalTypeScheduleSetting to specifically reference certain Revenue Centers
    public class GuestAccountLocalTypeScheduleLocation
    {
        public int GuestAccountLocalTypeScheduleLocationId { get; set; }
        public int GuestAccountLocalTypeScheduleSettingId { get; set; }
        public Guid LocationId { get; set; }
        public string LocationName { get; set; }
        public string ConversionValue { get; set; }
    }
}
