using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalTypeImportResult
    {
        public GuestAccountLocalTypeImportResult()
        {
            this.NotificationErrors = new List<string>();
            this.ImportErrors = new Dictionary<int, string>();
            this.GuestAccountLocalIDsUpdated = new List<int>();
        }
        public int SuccessCount { get; set; }
        public List<string> NotificationErrors { get; set; }
        public Dictionary<int,string> ImportErrors { get; set; }
        public List<int> GuestAccountLocalIDsUpdated { get; set; }
    }
}
