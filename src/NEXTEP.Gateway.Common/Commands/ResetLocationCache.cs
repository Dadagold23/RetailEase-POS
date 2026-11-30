using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class ResetLocationCache : BaseCommand
    {
        public override void Parse()
        {
            Log.Logger.Publish(Log.LogLevel.Informational, "Refreshing the location cache");
            API.Locations.ClearCache(null, false);

            if (CommandXml.DocumentElement.GetAttribute("refreshcompany") == "true")
            {
                API.Company.ClearCache(false);
            }
        }
    }
}
