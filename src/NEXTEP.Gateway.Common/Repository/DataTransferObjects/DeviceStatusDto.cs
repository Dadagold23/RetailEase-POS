namespace NEXTEP.Gateway.Common.Repository.DataTransferObjects
{
    public class DeviceStatusDto
    {
        public string Device { get; set; }
        public string StatusType { get; set; }
        public bool State { get; set; }
        public string LoggedForUserId { get; set; }
    }
}