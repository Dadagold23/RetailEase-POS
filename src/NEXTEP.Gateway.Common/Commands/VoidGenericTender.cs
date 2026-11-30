using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class VoidGenericTender : BaseCommand
    {
        public override void Parse()
        {
            try
            {
                //voids a generic tedner by clearing the lock on the GuestAccountLocal record
                string guestAccountLocalId = CommandXml.DocumentElement.GetAttribute("guestaccountlocalid");

                if (guestAccountLocalId.Length > 0)
                {
                    Log.Logger.Publish(Log.LogLevel.Informational, $"VoidGenericTeder called for guestaccountlocalid: {guestAccountLocalId}");
                    Common.API.GuestAccounts.GuestAccountLocal.UnLockAccount(CompanyIdentifier, int.Parse(guestAccountLocalId));
                }
            }
            catch (Exception ex)
            {
                NEXTEP.Log.Logger.Publish(ex);
            }
        }
    }
}
