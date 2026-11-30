using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class ProcessMergedFile : BaseCommand
    {
        public override void Parse()
        {
            NEXTEP.Gateway.Common.API.Player player = new NEXTEP.Gateway.Common.API.Player();

            player.ProcessMergedPlayerFile(CompanyIdentifier, CommandXml);

            //Guid orderId = new Guid(CommandXml.DocumentElement.GetAttribute("orderid"));
            //DateTime dateTime = DateTime.Parse(CommandXml.DocumentElement.GetAttribute("datetime"));
            //int status = int.Parse(CommandXml.DocumentElement.GetAttribute("status"));
            //DateTime estimatedTime = DateTime.Parse(CommandXml.DocumentElement.GetAttribute("estimatedtime"));
            //bool disabledItemFlag = bool.Parse(CommandXml.DocumentElement.GetAttribute("disableditemflag"));
            //string claimedByPCID = CommandXml.DocumentElement.GetAttribute("claimedbypcid");

            //NEXTEP.Gateway.Common.API.OrderManagement.UpdateOrderStatus(CompanyIdentifier, orderId, dateTime, status, estimatedTime, disabledItemFlag, claimedByPCID);
        }
    }
}
