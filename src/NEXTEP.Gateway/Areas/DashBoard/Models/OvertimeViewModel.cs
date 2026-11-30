using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class OvertimeViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public double CurrentOvertimeHours { get; set; }
        public double PreviousOvertimeHours { get; set; }

        public bool IsDailyOvertime { get; set; }
        public bool IsAvailableToSelectedLocation { get; set; }

        public OvertimeViewModel()
        {
            PanelType = PanelTypes.OvertimePanel;
            Name = "OvertimePanel";
            Title = "Overtime";
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
            IsDailyOvertime = false;
            CurrentOvertimeHours = 0.0;
            PreviousOvertimeHours = 0.0;
        }

        public string GetPeriodText()
        {
            string periodText = "yesterday";

            if (!IsDailyOvertime)
            {
                periodText = "last pay period";
            }

            return periodText;
        }
    }
}