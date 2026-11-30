using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    /// <summary>
    /// defines the source that created the Guest Account record.
    /// </summary>
    public enum SourceType
    {
        Conversion = 0, // from data conversion of customer profiles
        OrderIdentifier = 1, //from an order
        Mobile = 2,  //created manually in a NEXTEP Mobile site
        Mynextep = 3, //created manually in mynextep.net
        SignUp = 4//create via a guest sign up
    }
}
