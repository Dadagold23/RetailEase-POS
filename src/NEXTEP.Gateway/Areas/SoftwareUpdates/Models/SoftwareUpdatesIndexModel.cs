using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Models
{
    public class SoftwareUpdatesIndexModel
    {
        public List<Product> Products { get; set; }
        public PermissionRights AccessRights { get; set; }
        public PermissionRights ManagementRights { get; set; }
    }
}