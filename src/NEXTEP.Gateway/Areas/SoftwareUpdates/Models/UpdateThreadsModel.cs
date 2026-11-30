using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Models
{
    public class UpdateThreadsModel : BaseSoftwareUpdatesModel
    {
        public int ProductId { get; set; }
        public ProductType ProductType { get; set; }
        public List<UpdateThread> UpdateThreads { get; set; }
        public string[] ConfigPaths { get; set; }
    }
}