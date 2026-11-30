using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLoginPasswordHistory
    {
        public string Password { get; set; }
        public DateTime Timestamp { get; set; }

        public GuestAccountLoginPasswordHistory(DataRow dr)
        {
            if (dr["Password"] != DBNull.Value)
            {
                Password = dr["Password"].ToString();
            }
            if (dr["Timestamp"] != DBNull.Value)
            {
                Timestamp = Convert.ToDateTime(dr["Timestamp"]);
            }
        }

        public GuestAccountLoginPasswordHistory()
        {

        }
    }
}
