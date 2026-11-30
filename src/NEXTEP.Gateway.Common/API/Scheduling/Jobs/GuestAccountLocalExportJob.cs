using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.Scheduling.Jobs
{
    public class GuestAccountLocalExportJob : ScheduleJob
    {
        public override ScheduleJobResult Execute(string connectionString)
        {
            //TODO: flesh this out for imports/export
            return null; 
        }
    }
}
