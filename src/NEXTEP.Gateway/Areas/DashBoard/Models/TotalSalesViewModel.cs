using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class TotalSalesViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public TotalSalesViewModel()
        {
            PanelType = PanelTypes.TotalSalesPanel;
            Name = "TotalSalesPanel";
            Title = "Total Sales";
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
            TotalSales = 0;
            TransactionCount = 0;
        }

        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal TotalSales { get; set; }

        public int TransactionCount { get; set; }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}