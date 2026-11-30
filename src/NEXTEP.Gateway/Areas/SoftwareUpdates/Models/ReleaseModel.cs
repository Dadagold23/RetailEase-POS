using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Models
{
    public class ReleaseModel : BaseSoftwareUpdatesModel
    {
        public Release Release { get; set; }        
        public List<UpdateThread> AvailableThreads { get; set; }    

        public bool CanCancel()
        {
            return ((Release.Status != ReleaseStatus.Complete) && 
                    (Release.Status != ReleaseStatus.Canceled));
        }

        public bool CanPause()
        {
            return (Release.Status == ReleaseStatus.Deploying);
        }
    }
}