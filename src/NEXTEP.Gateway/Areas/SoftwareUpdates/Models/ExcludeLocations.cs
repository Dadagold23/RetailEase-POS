using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Models
{
    public class ExcludeLocationsModel
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Reason { get; set; }
        public string[] LocationIds { get; set; }
    }
}