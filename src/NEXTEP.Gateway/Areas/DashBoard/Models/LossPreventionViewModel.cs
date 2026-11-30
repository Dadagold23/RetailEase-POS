using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Web;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class LossPreventionViewModel : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public LossPreventionViewModel()
        {
            PanelType = PanelTypes.LossPreventionPanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
            TotalSales = 0;
            DrawerShortAmount = 0;
            DrawerShortPercent = 0;
            CancelledOrdersAmount = 0;
            CancelledOrdersPercent = 0;
            VoidedOrdersAmount = 0;
            VoidedOrdersPercent = 0;
            DiscountedOrdersAmount = 0;
            DiscountedOrdersPercent = 0;
            AbandonedOrderAmount = 0;
            AbandonedOrderPercent = 0;
            NoSaleCount = 0;
        }


        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal TotalSales { get; set; }


        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal DrawerShortAmount { get; set; }


        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal CancelledOrdersAmount { get; set; }


        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal VoidedOrdersAmount { get; set; }


        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal DiscountedOrdersAmount { get; set; }


        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal AbandonedOrderAmount { get; set; }


        [DisplayFormat(DataFormatString = "{0:P2}")]
        public decimal DrawerShortPercent { get; set; }


        [DisplayFormat(DataFormatString = "{0:P2}")]
        public decimal CancelledOrdersPercent { get; set; }


        [DisplayFormat(DataFormatString = "{0:P2}")]
        public decimal VoidedOrdersPercent { get; set; }


        [DisplayFormat(DataFormatString = "{0:P2}")]
        public decimal DiscountedOrdersPercent { get; set; }


        [DisplayFormat(DataFormatString = "{0:P2}")]
        public decimal AbandonedOrderPercent { get; set; }

        [DisplayFormat(DataFormatString = "{0}")]
        public int NoSaleCount { get; set; }

        public bool IsAvailableToSelectedLocation { get; set; }
    }
}