using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;

namespace NEXTEP.Gateway.Common.API
{
    public class UserPageActivityUsers
    {
        public Guid UserId { get; set; }
        public string Company { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
    }
}
