using NEXTEP.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.Commands
{
    class WebHookTokenCreate : BaseCommand
    {
        public override void Parse()
        {
            Logger.Publish(LogLevel.Informational, $"WebHookTokenCreate: Parsing");

            string tokenStr = CommandXml.DocumentElement.GetAttribute("token");            
            string companyId = CommandXml.DocumentElement.GetAttribute("companyid");
            string locationId = CommandXml.DocumentElement.GetAttribute("locationid");
            string pcId = CommandXml.DocumentElement.GetAttribute("pcid");
            string custom = CommandXml.DocumentElement.GetAttribute("custom");
            string minutesStr = CommandXml.DocumentElement.GetAttribute("minutesuntilexpires");            
            int? minutesUntilExpires = null;
            int tmp = 0;
            if (!string.IsNullOrEmpty(minutesStr))
            {
                int.TryParse(minutesStr, out tmp);
                if (tmp > 0)
                {
                    minutesUntilExpires = tmp;
                }
            }

            API.WebHookToken.TokenCreate(new Guid(tokenStr), companyId, locationId, pcId, custom, minutesUntilExpires);

        }
    }
}
