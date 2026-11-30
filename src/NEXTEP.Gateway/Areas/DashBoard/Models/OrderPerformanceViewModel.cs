using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Web;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class OrderPerformanceViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public OrderPerformanceViewModel()
        {
            PanelType = PanelTypes.OrderPerformancePanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Left;
            Position = 1;
            JsonConfig = "{}";
        }

        public DateTime LastActivityDate { get; set; }

        [DisplayFormat(DataFormatString = "{0}")]
        public int Transactions { get; set; }

        [DisplayFormat(DataFormatString = "{0:m\\:ss}")]
        public TimeSpan AverageTransactionTime { get; set; }

        [DisplayFormat(DataFormatString = "{0:m\\:ss}")]
        public TimeSpan AverageFulfillmentTime { get; set; }

        [DisplayFormat(DataFormatString = "{0:P2}")]
        public decimal OnTimePercentage { get; set; }

        public DateTime LastActivityDate7 { get; set; }

        public int Transactions7 { get; set; }

        [DisplayFormat(DataFormatString = "{0:m\\:ss}")]
        public TimeSpan AverageTransactionTime7 { get; set; }

        [DisplayFormat(DataFormatString = "{0:m\\:ss}")]
        public TimeSpan AverageFulfillmentTime7 { get; set; }

        [DisplayFormat(DataFormatString = "{0:P2}")]
        public decimal OnTimePercentage7 { get; set; }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}