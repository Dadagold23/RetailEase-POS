using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System.ComponentModel;
using System;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class TransactionCountPanelViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel, IDeliPanel
    {
        public TransactionCountPanelViewModel()
        {
            PanelType = PanelTypes.TransactionCountPanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Left;
            Position = 1;
            JsonConfig = "{}";
        }

        [DisplayName("TRANSACTION COUNT")]
        public int TransactionCount
        {
            get; set;
        }

        public int TransactionCountLastWeek { get; set; }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}