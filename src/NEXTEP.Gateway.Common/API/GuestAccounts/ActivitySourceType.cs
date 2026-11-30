using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public enum ActivitySourceType
    {
        UserInterface = 0, 
        Import = 1,
        LocationOrder = 2, //used when an GuestAccountLocalActivity is from an order
        Portal = 3, //used when activity comes from the NEXTEP Mobile site
        APICall = 4
    }
}
