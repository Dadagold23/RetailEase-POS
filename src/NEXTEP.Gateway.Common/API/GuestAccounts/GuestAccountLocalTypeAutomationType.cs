using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public enum FileActionType
    {
        [Description("Import")]
        Import = 1,

        [Description("Export")]
        Export = 2,

        [Description("Import & Export")]
        ImportAndExport = 3,

        [Description("Voucher Import")]
        VoucherImport = 4,
    }
}
