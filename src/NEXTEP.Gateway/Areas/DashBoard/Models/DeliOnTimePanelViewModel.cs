using System;
using NEXTEP.Gateway.Areas.DashBoard.Enums;


namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class DeliOnTimePanelViewModel : BasePanelViewModel, IPanelViewModel, IDeliPanel
    {
        public DeliOnTimePanelViewModel()
        {
            PanelType = PanelTypes.DeliOnTimePanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Left;
            Position = 1;
            JsonConfig = "{}";
        }

        public decimal OnTimePercent
        {
            get; set;
        }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}