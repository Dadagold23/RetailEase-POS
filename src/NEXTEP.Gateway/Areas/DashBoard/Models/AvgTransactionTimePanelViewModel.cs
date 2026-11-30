using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class AvgTransactionTimePanelViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public AvgTransactionTimePanelViewModel()
        {
            PanelType = PanelTypes.AverageTransactionTime;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Right;
            Position = 2;
            JsonConfig = "{}";
        }

        [DisplayFormat(DataFormatString = "{0:m\\:ss}")]
        public TimeSpan AverageTime
        {
            get; set;
        }

        public int TransactionCount { get; set; }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}