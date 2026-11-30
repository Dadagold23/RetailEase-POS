using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public interface IGuestAccountController
    {
        SqlConnection GetDBConnection(string companyCode);

        bool IsLocationValid(string locationId);
        
    }
}
