using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using NEXTEP.Gateway.Areas.DashBoard.Dashboard.Service;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;
using Newtonsoft.Json.Linq;
using WebGrease.Css.Extensions;
using NEXTEP.Gateway.Areas.DashBoard.Enums;
using System;
using System.Configuration;

namespace NEXTEP.Gateway.Areas.DashBoard.Models
{
    public class DashboardViewModel
    {
        private readonly string _companyId;
        private readonly Locations _locations;
        private readonly IDashboardService _dashboardService;
        private readonly string _applicationType;
        private readonly bool _isNEXTEPUser;
        private IList<IPanelViewModel> _panels;
        private IEnumerable<PanelTypes> _supportedPanels;
        private IEnumerable<PanelTypes> _newPanels;
        private readonly string _locationJson; // A list of all the locations for the settings dropdown
        private PanelProductType _productsToShow;
        public IEnumerable<IPanelViewModel> Panels { get; set; }
        public IEnumerable<PanelTypes> SupportedPanelTypes { get; set; }
        public IEnumerable<PanelTypes> NewPanelTypes { get; set; }
        /// <summary>
        /// The JSON to populate the dropdown list of locations.
        /// </summary>
        public string LocationDropdownJson {
            get
            {
                return _locationJson;
            }
        }

        public string MyNextepVersion
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("mynextepVersion").ToString();
            }
        }

        public PanelProductType PanelTypesToShow()
        {
            Modules.DataBaseType dbType = Modules.GetDataBaseType(_companyId);
            switch (dbType)
            {
                case Modules.DataBaseType.Deli:
                    return PanelProductType.Deli;
                case Modules.DataBaseType.Kiosk:
                    return PanelProductType.Kiosk;
                default:
                    return PanelProductType.Kiosk;
            }
        }

        public string MyNextepVersionNoDots
        {
            get
            {
                return MyNextepVersion.Replace(".", "");
            }
        }

        public CustomSettingsViewModels CustomSettingsViewModels{ get; set; }

        /// <summary>
        /// The user friendly name of a panel.
        /// </summary>
        /// <param name="panelType"></param>
        /// <returns></returns>
        public string GetPanelName(PanelTypes panelType)
        {
            return BasePanelViewModel.GetName(panelType);
        }

        /// <summary>
        /// Only show the get logs button to NEXTEP users.
        /// </summary>
        /// <returns></returns>
        public bool ShowGetLogs()
        {
            return _isNEXTEPUser;
        }

        public DashboardViewModel()
        {

        }

        public bool RefreshEnabled { get; set; }

        public DashboardViewModel(string companyId, Locations locations, string applicationType, IDashboardService dashboardService, string userId, bool isNEXTEPUser, string defaultJson, string locationJson)
        {
            _applicationType = applicationType;
            _companyId = companyId;
            _productsToShow = PanelTypesToShow();
            _locations = locations;
            _dashboardService = dashboardService;
            _isNEXTEPUser = isNEXTEPUser;
            Panels = AddDashBoards(userId, defaultJson);
            SetPanelAvailability();
            RefreshEnabled = GetRefreshState(userId, defaultJson);
            SupportedPanelTypes = GetSupportedPanelTypes();
            NewPanelTypes = GetNewPanelTypes();
            //UpdatePositions(userId);
            _locationJson = locationJson;
        }

        private void SetPanelAvailability()
        {

            Panels.ForEach(panel =>
            {
                if (_productsToShow == PanelProductType.Kiosk && panel is IKioskPanel)
                {
                    panel.IsAvailableToSelectedLocation = true;
                }
                else if (_productsToShow == PanelProductType.Deli && panel is IDeliPanel)
                {
                    panel.IsAvailableToSelectedLocation = true;
                }
                else
                {
                    panel.IsAvailableToSelectedLocation = false;
                }
            });
        }

        private bool GetRefreshState(string userId, string defaultJson)
        {
            string json = _dashboardService.GetDashboardSettings(_companyId, userId, defaultJson);
            JObject jObject = JObject.Parse(json);
            try
            {
                string refreshState = jObject["refresh"].ToString();// put this in a try/catch as the refresh is a new feature, and dashboard profiles saved before will not have refresh property.
                bool result = false;
                bool.TryParse(refreshState, out result);
                return result;
            }
            catch
            {
                return false;
            }
        }

        private IEnumerable<PanelTypes> GetSupportedPanelTypes()
        {
            WebDashboardDto webDashboardDto = _dashboardService.GetPerformancePanel(_companyId, _locations, _applicationType);

            bool hasOMS = webDashboardDto.DevicesStatus.ToList().Any(x => x.StatusType.Trim().ToUpper() == "OMS");
            bool hasDriveThru = HasDriveThru(_locations.LocationId, _companyId);
            Modules.DataBaseType dbType = Modules.GetDataBaseType(_companyId);

            _supportedPanels = _dashboardService.GetSupportedPanels(dbType, hasDriveThru, hasOMS);

            return _supportedPanels;
        }

        private IEnumerable<PanelTypes> GetNewPanelTypes()
        {
            Modules.DataBaseType dbType = Modules.GetDataBaseType(_companyId);
            WebDashboardDto webDashboardDto = _dashboardService.GetPerformancePanel(_companyId, _locations, _applicationType);

            bool hasOMS = webDashboardDto.DevicesStatus.ToList().Any(x => x.StatusType.Trim().ToUpper() == "OMS");
            bool hasDriveThru = HasDriveThru(_locations.LocationId, _companyId);

            _newPanels = _dashboardService.GetNewPanels(dbType, hasDriveThru, hasOMS);

            return _newPanels;
        }

        private IEnumerable<IPanelViewModel> AddDashBoards(string userId, string defaultJson)
        {
            bool isDeli = IsDeli(_companyId);
            bool hasDriveThru = false;
            if (!isDeli)
            {
                hasDriveThru = HasDriveThru(_locations.LocationId, _companyId);
            }

            // Figure out where to put the panels for this particular user.
            string json = _dashboardService.GetDashboardSettings(_companyId, userId, defaultJson);

            _panels = new List<IPanelViewModel>();

            // Parse through the JSON...
            IEnumerable<JToken> layouts;
            try
            {
                JObject jObject = JObject.Parse(json);
                layouts = jObject["layout"].ToArray();

                // Foreach of the layouts found.
                foreach (JToken panel in layouts)
                {
                    string id = (string)panel["id"];
                    string type = (string)panel["type"];
                    string name = (string)panel["name"];
                    //string title = (string)panel["title"];
                    string column = (string)panel["column"];
                    string position = (string)panel["position"];
                    string locationId = (string)panel["locationid"];
                    string locationName = (string)panel["locationname"];

                    IPanelViewModel newPanel = null;

                    if (!string.IsNullOrEmpty(type))
                    {
                        PanelTypes panelType = (PanelTypes)Enum.Parse(typeof(PanelTypes), type);
                        switch (panelType)
                        {
                            case PanelTypes.ControlPanel:
                                newPanel = GetControlPanelViewModel(locationId);

                                break;
                            case PanelTypes.DeliOnTimePanel:
                                if (isDeli)
                                {
                                    newPanel = GetOnTimePanelViewModel();
                                }
                                break;
                            case PanelTypes.DriveThruAverageQueueTimePanel:
                                newPanel = GetDriveThruAverageQueueTimePanelViewModel();
                                break;
                            case PanelTypes.FullfillmentPanel:
                                newPanel = GetFullfillmentPanelViewModel();
                                break;
                            case PanelTypes.LaborPercentagePanel:
                                newPanel = GetLaborPercentagePanelViewModel();
                                break;
                            case PanelTypes.PerformancePanelKiosk:
                                newPanel = GetPerformancePanelViewModel(isDeli);
                                break;
                            case PanelTypes.PerformancePanelDeli:
                                newPanel = GetPerformancePanelViewModel(isDeli);
                                break;
                            case PanelTypes.TotalSalesPanel:
                                newPanel = GetTotalSalesPanelViewModel();
                                break;
                            case PanelTypes.TransactionCountPanel:
                                newPanel = GetTransactionCountPanelViewModel();
                                break;
                            case PanelTypes.UpsellPanel:
                                newPanel = GetTestPanelViewModel();
                                break;
                            case PanelTypes.AverageTransactionTime:
                                newPanel = GetAvgTransactionTimePanelViewModel();
                                break;
                            case PanelTypes.RecentReportsPanel:
                                newPanel = GetRecentReportsPanelViewModel();
                                break;
                            case PanelTypes.LossPreventionPanel:
                                newPanel = GetLossPreventionViewModel();
                                break;
                            case PanelTypes.LogbookPanel:
                                newPanel = GetLogbookPanelViewModel();
                                break;
                            case PanelTypes.OvertimePanel:
                                newPanel = GetOvertimePanelViewModel();
                                break;
                            case PanelTypes.OrderPerformancePanel:
                                newPanel = GetOrderPerformanceViewModel();
                                break;
                            case PanelTypes.TopSellersPanel:
                                newPanel = GetTopSellersPanelViewModel();
                                break;
                            case PanelTypes.SalesByHourPanel:
                                newPanel = GetSalesByHourPanelViewModel();
                                break;
                            case PanelTypes.SalesByHoursOfOperation:
                                newPanel = GetSalesByHoursOfOperationViewModel();
                                break;
                            case PanelTypes.TotalSalesByStationPanel:
                                newPanel = GetTotalSalesByStationPanelViewModel();
                                break;
                        }
                    }

                    if (newPanel != null)
                    {
                        // Set the id
                        Guid guid = new Guid();
                        if (Guid.TryParse(id, out guid))
                        {
                            newPanel.PanelId = guid;
                        }

                        // Set the column for the new panel.
                        if (column == "0")
                        {
                            newPanel.Column = PanelColumns.Left;
                        }
                        if (column == "1")
                        {
                            newPanel.Column = PanelColumns.Right;
                        }


                        // Set the position for the new panel.
                        int positionInt = 0;
                        string positionString = (string)panel["position"];
                        if (int.TryParse(positionString, out positionInt))
                        {
                            newPanel.Position = positionInt;
                        }

                        // Set location id
                        if (!String.IsNullOrEmpty(locationId))
                        {
                            newPanel.LocationId = locationId;
                        }

                        // Set location name
                        if (!String.IsNullOrEmpty(locationName))
                        {
                            newPanel.LocationName = locationName;
                        }

                        // Add the panel to the list of panels to display.
                        _panels.Add(newPanel);
                    }
                }
            }
            catch (System.Exception ex)
            {
                Log.Logger.Publish(ex);
            }
            return _panels;
        }

        private IPanelViewModel GetLogbookPanelViewModel()
        {
            return new LogbookViewModels {Logbooks = new List<LogbookViewModel>()};
        }

        private IPanelViewModel GetOvertimePanelViewModel()
        {
            return new OvertimeViewModel();
        }


        private IPanelViewModel GetControlPanelViewModel(string locationId)
        {
            return new ControlPanelViewModel();
        }
        private IPanelViewModel GetTransactionCountPanelViewModel()
        {
            return new TransactionCountPanelViewModel();
        }

        private IPanelViewModel GetRecentReportsPanelViewModel()
        {
            return new RecentReportsPanelViewModel();
        }

        private IPanelViewModel GetFullfillmentPanelViewModel()
        {
            return new FullfillmentViewModel();
        }

        private IPanelViewModel GetTotalSalesPanelViewModel()
        {
            return new TotalSalesViewModel();
        }

        private IPanelViewModel GetTotalSalesByStationPanelViewModel()
        {
            return new TotalSalesByStationViewModels { TotalSalesByStation = new List<TotalSalesByStationViewModel>() };
        }

        private IPanelViewModel GetLossPreventionViewModel()
        {
            return new LossPreventionViewModel();
        }

        private IPanelViewModel GetOrderPerformanceViewModel()
        {
            return new OrderPerformanceViewModel();
        }

        private IPanelViewModel GetLaborPercentagePanelViewModel()
        {
            return new LaborPercentageViewModel();
        }

        private IPanelViewModel GetTestPanelViewModel()
        {
            return new UpsellPanelViewModel();
        }

        private IPanelViewModel GetAvgTransactionTimePanelViewModel()
        {
            return new AvgTransactionTimePanelViewModel();
        }

        private IPanelViewModel GetPerformancePanelViewModel(bool isDeli)
        {
            IPanelViewModel result;
            if (isDeli)
            {
                result = new PerformancePanelDeliViewModel();
            }
            else
            {
                result = new PerformancePanelKioskViewModel();
            }
            return result;
        }

        private IPanelViewModel GetOnTimePanelViewModel()
        {
            return new DeliOnTimePanelViewModel();
        }

        private IPanelViewModel GetDriveThruAverageQueueTimePanelViewModel()
        {
            return new DriveThruAverageQueueTimeViewModel();
        }

        private IPanelViewModel GetTopSellersPanelViewModel()
        {
            return new TopSellersViewModels {TopSellers = new List<TopSellersViewModel>()};
        }

        private IPanelViewModel GetSalesByHourPanelViewModel()
        {
            return new SalesByHourViewModels { SalesByHour = new List<SalesByHourViewModel>() };
        }
        private IPanelViewModel GetSalesByHoursOfOperationViewModel()
        {
            return new SalesByHoursOfOperationViewModels { SalesByHoursOfOperation = new List<SalesByHoursOfOperationViewModel>() };
        }

        private bool IsDeli(string companyId)
        {
            bool result = false;
            Modules.DataBaseType dbType = NEXTEP.Gateway.Common.API.Modules.GetDataBaseType(companyId);
            if (dbType == Modules.DataBaseType.Deli)
            {
                result = true;
            }
            return result;
        }

        private bool HasDriveThru(string locationId, string companyId)
        {
            return Locations.HasDriveThru(Guid.Parse(locationId), companyId);
        }
    }
}