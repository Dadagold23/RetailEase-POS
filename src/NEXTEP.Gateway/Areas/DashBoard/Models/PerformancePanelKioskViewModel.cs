using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;



namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class PerformancePanelKioskViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        [DisplayName("Last Activity Date")]
        public DateTime Lastactivitydate { get; set; }

        public bool ShowDeviceTemps
        {
            get
            {
                bool result = false;
                if (DeviceTemperatures != null && DeviceTemperatures.Count() > 0)
                {
                    result = true;
                }
                return result;
            }
        }

        [DisplayName("TOTAL SALES")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal DailyVolume
        {
            get; set;
        }

        [DisplayName("UPSELL")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal Upsell
        {
            get; set;
        }

        [DisplayName("ORDERS")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public int Transactions
        {
            get; set;
        }

        [DisplayName("AVG. ORDER SIZE")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal AverageTransactionSize
        {
            get; set;
        }

        [DisplayName("AVG. ORDER TIME")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public int AverageTransactionTime
        {
            get; set;
        }


        public List<Common.API.Dash.DeviceTemperature> DeviceTemperatures
        {
            get; set;
        }

        public PerformancePanelKioskViewModel()
        {
            PanelType = PanelTypes.PerformancePanelKiosk;
            Name = "DefaultPerformance";
            Title = "Performance Metrics";
            Column = PanelColumns.Right;
            Position = 0;
            JsonConfig = "{}";
        }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}