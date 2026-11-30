using System;
using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System.ComponentModel.DataAnnotations;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class UpsellPanelViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel, IDeliPanel
    {
        public UpsellPanelViewModel()
        {
            PanelType = PanelTypes.UpsellPanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
        }

        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal Upsell
        {
            get; set;
        }

        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal Total
        {
            get; set;
        }

        public decimal UpsellPercent
        {
            get
            {
                decimal result = 0.0m;
                if (Total > 0)
                {
                    result = Upsell / Total;
                }
                return result;
            }

        }

        public decimal UpsellMax
        {
            get
            {
                return 0.20m; // 20%, hard coded for now
            }
        }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}