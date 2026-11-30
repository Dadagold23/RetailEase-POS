using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Web;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class LaborPercentageViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public LaborPercentageViewModel()
        {
            PanelType = PanelTypes.LaborPercentagePanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
            LaborPercentage = 0;
            LaborCost = 0;
            TotalSales = 0;
        }

        public double? LaborPercentage { get; set; }
        public string LaborPercentageString
        {
            get
            {
                if (this.LaborPercentage == null)
                {
                    string dash = "\u2014";
                    return string.Format("{0}.{0}{0}%", dash);
                }
                else
                {
                    return ((double)this.LaborPercentage).ToString("p");
                }
            }
        }

        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal LaborCost { get; set; }
        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal TotalSales { get; set; }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}