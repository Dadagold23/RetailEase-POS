using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Repository.DataTransferObjects
{
    public class SettingsDto
    {
        public Guid UserId { get; set; }
        public Guid PanelId { get; set; }
        public int PanelType { get; set; }
        public string SettingName { get; set; }
        public string SettingValue { get; set; }
    }

    public class ModifiedSettingsDto
    {
        public string LogbookMessagesToDisplay { get; set; }
        public string TopSellersRowsToDisplay { get; set; }
        public string SalesByHourRowsToDisplay { get; set; }
    }

}
