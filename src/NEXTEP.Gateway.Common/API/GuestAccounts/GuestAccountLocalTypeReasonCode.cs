using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountLocalTypeReasonCode
    {
        public int GuestAccountLocalTypeLocationReasonCodeId { get; set; }
        public int GuestAccountLocalTypeId { get; set; }
        public string Code { get; set; }
        public string Text { get; set; }
        public bool IsArchived { get; set; }
    }
}
