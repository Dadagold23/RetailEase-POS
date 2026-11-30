using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    class MynextepGuestAccountController : IGuestAccountController
    {
        public SqlConnection GetDBConnection(string companyCode)
        {
            return Utilities.Database.GetTransDBSqlConnectionByIdentifier(companyCode);
        }
        

        public bool IsLocationValid(string locationId)
        { 
            return (Locations.GetLocation(locationId) != null);
        }
    }
}
