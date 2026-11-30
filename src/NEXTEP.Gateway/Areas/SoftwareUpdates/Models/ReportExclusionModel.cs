using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Models
{
    public class ReportExclusionModel
    {
        public List<CustomerModel> Customers { get; set; }
        public List<LocationReportExclusion> Exclusions { get; set; }
    }

    public class CustomerModel
    {
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
    }
}