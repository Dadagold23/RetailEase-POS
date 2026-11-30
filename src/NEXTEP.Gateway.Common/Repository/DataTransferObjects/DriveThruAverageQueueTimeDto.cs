using System;

namespace NEXTEP.Gateway.Common.Repository.DataTransferObjects
{
    public class DriveThruAverageQueueTimeDto
    {
        public TimeSpan DriveThruAverageQueueTime { get; set; }
        public int TransactionCount { get; set; }
    }
}
