using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class SalesByHoursOfOperationViewModels : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public SalesByHoursOfOperationViewModels()
        {
            PanelType = PanelTypes.SalesByHoursOfOperation;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
           // SettingsIds = new List<string> { "salesbyhoursettings" };
        }
        public IEnumerable<SalesByHoursOfOperationViewModel> SalesByHoursOfOperation { get; set; }
        public IEnumerable<string> SettingsIds { get; private set; }
        public bool IsAvailableToSelectedLocation { get; set; }
    }

    public class SalesByHoursOfOperationViewModel
    {
        public string OrderHour { get; set; }
        [DisplayFormat(DataFormatString = "{0:C}", NullDisplayText = "--")]
        public decimal? Sales { get; set; }
        [DisplayFormat(DataFormatString = "{0:N}", NullDisplayText = "--")]
        public decimal? NumberOfSales { get; set; }
    }
}