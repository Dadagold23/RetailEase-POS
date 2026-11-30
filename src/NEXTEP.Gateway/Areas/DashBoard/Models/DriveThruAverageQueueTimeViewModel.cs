using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using NEXTEP.Gateway.Areas.DashBoard.Enums;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class DriveThruAverageQueueTimeViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public DriveThruAverageQueueTimeViewModel()
        {
            PanelType = PanelTypes.DriveThruAverageQueueTimePanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
        }

        [DisplayFormat(DataFormatString = "{0:m\\:ss}")]
        public TimeSpan DriveThruAverageQueueTime { get; set; }

        public int TransactionCount { get; set; }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}