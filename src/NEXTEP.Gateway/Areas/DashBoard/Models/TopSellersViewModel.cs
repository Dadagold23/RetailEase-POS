using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class TopSellersViewModels : BasePanelViewModel, IPanelViewModel, IKioskPanel
    {
        public TopSellersViewModels()
        {
            PanelType = PanelTypes.TopSellersPanel;
            Name = PanelType.ToString();
            Title = GetName(PanelType);
            Column = PanelColumns.Right;
            Position = 1;
            JsonConfig = "{}";
            HasCurrentRows = false;
            SettingsIds = new List<string> { "topsellerssettings" };
        }

        public IEnumerable<string> SettingsIds { get; private set; }
        public IEnumerable<TopSellersViewModel> TopSellers { get; set; }
        public bool HasCurrentRows { get; set; }
        public bool IsAvailableToSelectedLocation { get; set; }
        public override bool HasSettings { get; set; } = true;
    }

    public class TopSellersViewModel
    {
        public string ItemText { get; set; }
        public int ItemQuantity { get; set; }
 
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal ItemRevenue { get; set; }
        public bool IsCurrentDay { get; set; }
    }


}