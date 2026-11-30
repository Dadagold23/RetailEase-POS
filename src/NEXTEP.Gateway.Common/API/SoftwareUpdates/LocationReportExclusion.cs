using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class LocationReportExclusion
    {
        public string Company { get; set; }
        public Guid RevenueCenterId { get; set; }
        public string RevenueCenterName { get; set; }
        public string RevenueCenterNumber { get; set; }
        public DateTime ExclusionStartDate { get; set; }
        public DateTime ExclusionEndDate { get; set; }
        public string ExclusionReason { get; set; }
        public string ExcludedBy { get; set; }

        public LocationReportExclusion()
        {

        }

        public LocationReportExclusion(DataRow dr)
        {
            Company = (string)dr["Name"];
            RevenueCenterId = (Guid)dr["LocationId"];
            RevenueCenterName = (string)dr["LocationName"];
            RevenueCenterNumber = (string)dr["LocationIdentifier"];
            ExclusionStartDate = (DateTime)dr["VersionExclusionStartDate"];
            ExclusionEndDate = (DateTime)dr["VersionExclusionEndDate"];
            ExclusionReason = (string)dr["VersionExclusionReason"];
            ExcludedBy = $"{(string)dr["FirstName"]} {(string)dr["LastName"]}";
        }
    }
}
