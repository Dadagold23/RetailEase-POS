using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public enum StatusType
    {
        Active = 0,
        Locked = 1,
        Archived = 2,
        PendingActivation = 3, //used by rewards accounts created but not yet activated.
        Deactivated = 4,
        PendingAccountActivation = 5
    }
}
