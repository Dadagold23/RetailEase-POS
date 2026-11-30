using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Models
{
    public class DeploymentModel : BaseSoftwareUpdatesModel
    {
        public int ProductId { get; set; }
        public List<ReleaseOverview> Releases { get; set; }
        public PermissionRights AccessRights { get; set; }
        public PermissionRights ManagementRights { get; set; }
        public DateTime NextWednesday { get; set; }
    }
}