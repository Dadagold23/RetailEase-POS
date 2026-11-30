using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class TotalSalesByStationViewModels : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public TotalSalesByStationViewModels()
        {
            PanelType = PanelTypes.TotalSalesByStationPanel;
            Name = "TotalSalesByStationPanel";
            Title = "Total Sales By Station";
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
        }

        public IEnumerable<TotalSalesByStationViewModel> TotalSalesByStation { get; set; }
        public bool IsAvailableToSelectedLocation { get; set; }
    }

    public class TotalSalesByStationViewModel
    {
        public string StationId { get; set; }
        [DisplayFormat(DataFormatString = "{0:C2}", NullDisplayText = "--")]
        public decimal? TotalSales { get; set; }
        [DisplayFormat(DataFormatString = "{0:N0}", NullDisplayText = "--")]
        public int? TotalTransactions { get; set; }
    }
}