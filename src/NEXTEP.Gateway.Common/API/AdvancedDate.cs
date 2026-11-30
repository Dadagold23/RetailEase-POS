using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using NEXTEP.Common.Cryptography;
using static NEXTEP.Gateway.Common.API.Modules;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API
{
    public class AdvancedDate
    {
        public DateTime StartDate = DateTime.Now;
        public DateTime EndDate = DateTime.Now;
    }
}
