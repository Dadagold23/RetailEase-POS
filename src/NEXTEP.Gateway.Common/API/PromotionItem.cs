using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.API
{
    public class PromotionItem
    {
            public string PromotionItemsXml { get; set; }
            public string PromotionName { get; set; }
            public DateTime PromotionFromDate { get; set; }
            public DateTime PromotionToDate { get; set; }
    }
}
