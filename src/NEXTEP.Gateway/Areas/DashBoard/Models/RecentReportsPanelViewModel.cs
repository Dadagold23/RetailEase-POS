using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class RecentReportsPanelViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel, IDeliPanel
    {
        public RecentReportsPanelViewModel()
        {
            PanelType = PanelTypes.RecentReportsPanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Left;
            Position = 1;
            JsonConfig = "{}";
            RecentReports = new List<string>();
        }

        public List<string> RecentReports { get; set; }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}