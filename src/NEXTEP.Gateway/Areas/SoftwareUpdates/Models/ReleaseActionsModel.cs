using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Models
{
    public class ReleaseActionsModel
    {
        public List<ReleaseAction> Actions { get; set; }
    }
}