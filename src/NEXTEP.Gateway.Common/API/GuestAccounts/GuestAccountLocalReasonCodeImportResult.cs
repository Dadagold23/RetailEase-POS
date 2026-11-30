using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
   public class GuestAccountLocalReasonCodeImportResult
    {
        public GuestAccountLocalReasonCodeImportResult()
        {
            this.ImportErrors = new Dictionary<int, string>();
            this.DuplicatedReasonCodes = new List<string>();

        }
        public int SuccessCount { get; set; }
        public Dictionary<int, string> ImportErrors { get; set; }
        public List<string> DuplicatedReasonCodes { get; set; }
    }
}
