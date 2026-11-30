using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Configuration;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public abstract class BasePanelViewModel
    {
        private Guid _panelId;

        public Guid PanelId {
            get {
                // Lazy load a Guid for the panel if one hasn't been set
                if (_panelId == Guid.Empty)
                {
                    _panelId = Guid.NewGuid(); // "The returned Guid is guaranteed to not equal Guid.Empty."
                }
                return _panelId;
            }
            set
            {
                _panelId = value;
            }
        }

        public string PanelDomId
        {
            get
            {
                return "id-" + PanelId;
            }
        }

        public string MyNextepVersion
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("mynextepVersion").ToString();
            }
        }

        public string MyNextepVersionNoDots
        {
            get
            {
                return MyNextepVersion.Replace(".", "");
            }
        }
        public string LocationId { get; set; }
        public string LocationIdentifier { get; set; }
        public string LocationName { get; set; } // friendly name

        public string Name { get; set; }
        public string Title { get; set; }

        public string TitleWithLocation {
            get
            {
                string result = Title;
                if (!String.IsNullOrEmpty(LocationName))
                {
                    result += " - " + LocationName;
                }
                return result;
            }
        }

        public Enums.PanelColumns Column { get; set; }

        public Enums.PanelTypes PanelType { get; set; }
        public int Position { get; set; }

        public string JsonConfig { get; set; }

        public static string GetName(PanelTypes type)
        {
            string result = String.Empty;
            switch (type)
            {
                case PanelTypes.ControlPanel:
                    result = "Control Panel";
                    break;
                case PanelTypes.DeliOnTimePanel:
                    result = "On Time Percentage";
                    break;
                case PanelTypes.DriveThruAverageQueueTimePanel:
                    result = "Drive thru Average Queue Time";
                    break;
                case PanelTypes.FullfillmentPanel:
                    result = "Average Fulfillment Time";
                    break;
                case PanelTypes.LaborPercentagePanel:
                    result = "Labor Percentage";
                    break;
                case PanelTypes.PerformancePanelDeli:
                    result = "Performance Panel for Deli";
                    break;
                case PanelTypes.PerformancePanelKiosk:
                    result = "Performance Metrics";
                    break;
                case PanelTypes.TotalSalesPanel:
                    result = "Total Sales";
                    break;
                case PanelTypes.TransactionCountPanel:
                    result = "Order Count";
                    break;
                case PanelTypes.UpsellPanel:
                    result = "Upsell Performance";
                    break;
                case PanelTypes.AverageTransactionTime:
                    result = "Average Order Time";
                    break;
                case PanelTypes.RecentReportsPanel:
                    result = "Recent Reports";
                    break;
                case PanelTypes.LossPreventionPanel:
                    result = "Loss Prevention";
                    break;
                case PanelTypes.LogbookPanel:
                    result = "POS Logbook Entries";
                    break;
                case PanelTypes.OrderPerformancePanel:
                    result = "Order Performance";
                    break;
                case PanelTypes.OvertimePanel:
                    result = "Overtime";
                    break;
                case PanelTypes.TopSellersPanel:
                    result = "Top Sellers";
                    break;
                case PanelTypes.SalesByHourPanel:
                    result = "Sales by Hour";
                    break;
                case PanelTypes.SalesByHoursOfOperation:
                    result = "Sales by Hours of Operation";
                    break;
                case PanelTypes.TotalSalesByStationPanel:
                    result = "Total Sales By Station";
                    break;
            }
            return result;
        }
        public virtual bool HasSettings { get; set; } = false;

    }
}