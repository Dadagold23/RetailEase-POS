using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class SalesByHourViewModels : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public SalesByHourViewModels()
        {
            PanelType = PanelTypes.SalesByHourPanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
            SettingsIds = new List<string> { "salesbyhoursettings" };
        }

        public IEnumerable<string> SettingsIds { get; private set; }
        public IEnumerable<SalesByHourViewModel> SalesByHour { get; set; }
        public bool IsAvailableToSelectedLocation { get; set; }
        public override bool HasSettings { get; set; } = true;
    }

    public class SalesByHourViewModel
    {
        [DisplayFormat(DataFormatString = "{0}:00 - {0}:59")]
        public string OrdersHour { get; set; }
        [DisplayFormat(DataFormatString = "{0:C}", NullDisplayText = "--")]
        public decimal? OrdersTotalToday { get; set; }
        [DisplayFormat(DataFormatString = "{0:C}", NullDisplayText = "--")]
        public decimal? OrdersTotalLastWeek { get; set; }
    }


}