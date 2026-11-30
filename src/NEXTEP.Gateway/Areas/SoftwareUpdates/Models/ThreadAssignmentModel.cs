using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Models
{
    public class ThreadAssignmentModel : BaseSoftwareUpdatesModel
    {
        public int ThreadId { get; set; }
        public string ThreadName { get; set; }
        public int CustomerCount { get; set; }
        public IEnumerable<CustomerTheme> CustomerThemes { get; set; }
        public IEnumerable<LocationUpdate> LocationUpdates { get; set; }
        public IEnumerable<CustomerSummary> Summary { get; set; }
    }
    
    public class CustomerSummary
    {
        public int CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public int ThreadCount { get; set; }
        public List<Theme> Themes { get; set; }
    }

    public class Theme
    {
        public int CustomerThemeId { get; set; }
        public string Name { get; set; }
        public int ThreadId { get; set; }
    }
}