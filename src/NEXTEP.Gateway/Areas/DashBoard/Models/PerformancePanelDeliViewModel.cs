using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class PerformancePanelDeliViewModel : BasePanelViewModel, IPanelViewModel, IDeliPanel
    {
        [DisplayName("Last Activity Date")]
        public DateTime Lastactivitydate { get; set; }

        public Decimal DailyVolume { get; set; }


        [DisplayName("Counter Orders")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public int CounterOrders { get; set; }

        [DisplayName("Kiosk Orders")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public int KioskOrders { get; set; }

        [DisplayName("Online Orders")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public int OnlineOrders { get; set; }

        [DisplayName("Total Orders")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public int Transactions { get; set; }

        [DisplayName("Kiosk / Online Sales")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal KioskOnlineSales { get; set; }

        [DisplayName("Upsell Performance")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal Upsell { get; set; }

        [DisplayName("Order Count")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public int TransactionCount { get; set; }

        [DisplayName("On-Time Percentage")]
        [DisplayFormat(DataFormatString = "{0:P0}")]
        public decimal OnTimePercentage { get; set; }

        public PerformancePanelDeliViewModel()
        {
            PanelType = PanelTypes.PerformancePanelDeli;
            Name = "DeliDefaultPerformance";
            Title = "Deli Performance";
            Column = PanelColumns.Right;
            Position = 0;
            JsonConfig = "{}";
        }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}