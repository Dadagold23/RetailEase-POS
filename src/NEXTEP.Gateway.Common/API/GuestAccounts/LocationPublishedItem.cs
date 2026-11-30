using System.Collections.Generic;
using System.Data;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class LocationPublishedItem
    {
        public int LocationMenuId { get; set; }
        public string POSId { get; set; }
        public List<string> DayParts { get; set; }

        public List<string> Devices { get; set; }

        public LocationPublishedItem() { }

        public LocationPublishedItem(int locationMenuId, string posId, List<string> dayParts)
        {
            LocationMenuId = locationMenuId;
            POSId = posId;
            DayParts = dayParts;
        }
    }
}