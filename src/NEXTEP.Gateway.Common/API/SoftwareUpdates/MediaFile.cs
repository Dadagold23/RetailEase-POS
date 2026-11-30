using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.SoftwareUpdates
{
    public class MediaFile
    {
        public AppService[] AppService { get; set; }
        public string[] CustomerIds { get; set; }
        public string Contents { get; set; }
        public DateTime? DeploymentDate { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public bool IsMobile { get; set; }
        public bool IsDelete { get; set; }
        public string SourceFilePath { get; set; }
        public string Theme { get; set; }
        public string LastChangeUserEmail { get; set; }
        public DateTime LastChangeDate { get; set; }

        public MediaFile()
        {
            LastChangeDate = DateTime.Now;
        }
    }

    public class AppService
    {
        public string Name { get; set; }
        public string[] VDir { get; set; }
    }
}
