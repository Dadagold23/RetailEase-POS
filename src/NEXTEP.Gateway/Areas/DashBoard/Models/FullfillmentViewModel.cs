using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class FullfillmentViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel, IDeliPanel
    {
        public FullfillmentViewModel()
        {
            PanelType = PanelTypes.FullfillmentPanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
        }

        [DisplayFormat(DataFormatString = "{0:m\\:ss}")]
        public TimeSpan AverageFullfillmentTime
        {
            get; set;
        }

        public int TransactionCount { get; set; }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}