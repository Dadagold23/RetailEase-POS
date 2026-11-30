using System;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalVoucherImportResult
    {
        public GuestAccountLocalVoucherImportResult()
        {
            this.NotificationErrors = new List<string>();
            this.ImportErrors = new Dictionary<int, string>();
        }
        public int SuccessCount { get; set; }
        public List<string> NotificationErrors { get; set; }
        public Dictionary<int, string> ImportErrors { get; set; }
    }
}
