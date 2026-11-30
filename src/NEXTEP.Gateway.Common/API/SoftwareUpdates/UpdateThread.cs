using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class UpdateThread
    {
        public int ThreadId { get; set; }
        public string Name { get; set; }
        public int ProductId { get; set; }
        public ProductType ProductTypeId { get; set; }
        public string ConfigFilePath { get; set; }
        public string FilePath { get; set; }
        public bool DefaultThread { get; set; }
        public bool PreReleaseThread { get; set; }
        public int CustomerCount { get; set; }
        public int LocationUpdateCount { get; set; }
        public int PreReleaseCount { get; set; }
        public DateTime LatestDeploymentDate { get; set; }
        public string LastChangeUserEmail { get; set; }
    }
}
