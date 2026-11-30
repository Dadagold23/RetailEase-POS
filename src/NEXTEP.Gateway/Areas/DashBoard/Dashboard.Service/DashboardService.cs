using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Configuration;
using NEXTEP.Gateway.Areas.DashBoard.Enums;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Licensing.SoftwareLicensing;
using NEXTEP.Gateway.Common.Repository;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;


namespace NEXTEP.Gateway.Areas.DashBoard.Dashboard.Service
{
    public class DashboardService : IDashboardService
    {
        private readonly IControlPanelService _controlPanelService;
        private IDashboardRepository  _dashboardRepository;

        public DashboardService(IControlPanelService controlPanelService, IDashboardRepository dashboardRepository)
        {
            _controlPanelService = controlPanelService;
            _dashboardRepository = dashboardRepository;
        }

        public WebDashboardDto GetControlPanel(string companyId, Locations locations, string applicationType)
        {
            return _controlPanelService.GetControlPanel(companyId, locations, applicationType);
        }

        public WebDashboardDto GetPerformancePanel(string companyId, Locations locations, string applicationType)
        {
            return _dashboardRepository.GetPerformancePanel(companyId, locations, applicationType);
        }

        public FullfillmentDto GetFullfillmentPanel(string companyId, Locations locations, string applicationType)
        {
            return _dashboardRepository.GetFullfillment(companyId, locations, applicationType);
        }

        public AvgTransactionTimeDto GetAvgTransactionTime(string companyId, Locations locations)
        {
            return _dashboardRepository.GetAvgTransactionTime(companyId, locations);
        }

        public void SaveDashboardSettings(string companyId, string userId, string json)
        {
            _dashboardRepository.SaveDashboardSettings(companyId, userId, json);
        }

        public string GetDashboardSettings(string companyId, string userId, string defaultJson)
        {
            string result = _dashboardRepository.LoadDashboardSettings(companyId, userId);

            // If the database doesn't have the user setting JSON we want... return the default from database
            if (string.IsNullOrEmpty(result))
            {
                result = _dashboardRepository.LoadDefaultDashboardSettings(companyId, userId);
            }

            // If the database doesn't have a result set of default panels, return the default from JSON
            if (string.IsNullOrEmpty(result))
            {
                result = defaultJson;
            }
            return result;
        }


        public LaborPercentageDto GetLaborPercentage(string companyId, Locations locations)
        {
            return  _dashboardRepository.GetLaborPercentage(companyId, locations);
        }

        public LossPreventionDto GetLossPrevention(string companyId, Locations locations)
        {
            return _dashboardRepository.GetLossPrevention(companyId, locations);
        }

        public OrderPerformanceDto GetOrderPerformance(string companyId, Locations locations)
        {
            return _dashboardRepository.GetOrderPerformance(companyId, locations);
        }

        public TotalSalesDto GetTotalSales(string companyId, Locations locations)
        {
            return _dashboardRepository.GetTotalSales(companyId, locations);
        }
        public TransactionCountDto GetTransactionCount(string companyId, Locations locations, string applicationType)
        {
            return _dashboardRepository.GetTransactionCount(companyId, locations, applicationType);
        }
        public DriveThruAverageQueueTimeDto DriveThruAverageQueueTime(string companyId, Locations locations)
        {
            return _dashboardRepository.DriveThruAverageQueueTime(locations, companyId);
        }

        public IEnumerable<PanelTypes> GetSupportedPanels(Modules.DataBaseType dbType, bool hasDriveThru, bool hasOMS)
        {
            List<PanelTypes> result = new List<PanelTypes>();
            IEnumerable<string> panelTypeNames =  _dashboardRepository.SupportedPanelTypeNames(dbType, hasDriveThru, hasOMS);
            foreach (string panelType in panelTypeNames)
            {
                PanelTypes panel;
                Enum.TryParse(panelType, out panel);
                result.Add(panel);
            }

            return result;
        }
        public IEnumerable<PanelTypes> GetNewPanels(Modules.DataBaseType dbType, bool hasDriveThru, bool hasOMS)
        {
            List<PanelTypes> result = new List<PanelTypes>();
            IEnumerable<string> panelTypeNames = _dashboardRepository.NewPanelTypeNames(dbType, hasDriveThru, hasOMS);
            foreach (string panelType in panelTypeNames)
            {
                PanelTypes panel;
                Enum.TryParse(panelType, out panel);
                result.Add(panel);
            }

            return result;
        }

        public RecentReportsDto GetRecentReports(string companyId, string userId)
        {
            return _dashboardRepository.GetRecentReports(companyId, userId);
        }

        public IEnumerable<LogbookDto> GetLogbook(string companyId, Guid locationId, string numberOfMessages)
        {
            short parsedNumberOfMessages;
            if (!short.TryParse(numberOfMessages, out parsedNumberOfMessages))
            {
                parsedNumberOfMessages = 5;
            }

            return _dashboardRepository.LogbookGetEntriesByLocation(companyId, locationId, parsedNumberOfMessages);
        }

        public IEnumerable<TopSellersDto> GetTopSellers(string companyId, Guid locationId, string numberOfRows)
        {
            short parsedNumberOfRows;
            if (!short.TryParse(numberOfRows, out parsedNumberOfRows))
            {
                parsedNumberOfRows = 5;
            }
            return _dashboardRepository.TopSellersGetByLocation(companyId, locationId, parsedNumberOfRows);
        }
            
        public IEnumerable<SalesByHourDto> GetSalesByHour(string companyId, Guid locationId, string numberOfRows)
        {
            short parsedNumberOfRows;
            if (!short.TryParse(numberOfRows, out parsedNumberOfRows))
            {
                parsedNumberOfRows = 4;
            }
            return _dashboardRepository.SalesByHourGetByLocation(companyId, locationId, parsedNumberOfRows);
        }
        public IEnumerable<SalesByHoursOfOperationDto> GetSalesByHoursOfOperation(string companyId, Guid locationId)
        {
            return _dashboardRepository.SalesByHoursOfOperationGetByLocation(companyId, locationId);
        }

        public IEnumerable<SettingsDto> GetPanelSettings(Guid userId, IEnumerable<Guid> panelIds)
        {
            List<SettingsDto> settingsDtos = new List<SettingsDto>();
            panelIds.ToList().ForEach(pid =>
            {
                IList<SettingsDto> panelSettings = _dashboardRepository.GetPanelSettings(userId, pid);
                settingsDtos.AddRange(panelSettings);
            });
            
            return settingsDtos;
        }

        public SettingsDto GetPanelSetting(SettingsDto settingsDto)
        {
            return _dashboardRepository.GetPanelSettings(settingsDto.UserId, settingsDto.PanelId).FirstOrDefault();
        }

        public void UpdatePanelSettings(SettingsDto settingsDto, ModifiedSettingsDto modifiedSettingsDto)
        {
            if (modifiedSettingsDto == null) return;

            //save setting if changed
            if (settingsDto.SettingName == nameof(modifiedSettingsDto.LogbookMessagesToDisplay) && !string.IsNullOrEmpty(modifiedSettingsDto.LogbookMessagesToDisplay))
            {
                settingsDto.SettingValue = modifiedSettingsDto.LogbookMessagesToDisplay;
                _dashboardRepository.SavePanelSettings(settingsDto);
            }
            else if (settingsDto.SettingName == nameof(modifiedSettingsDto.TopSellersRowsToDisplay) && !string.IsNullOrEmpty(modifiedSettingsDto.TopSellersRowsToDisplay))
            {
                settingsDto.SettingValue = modifiedSettingsDto.TopSellersRowsToDisplay;
                _dashboardRepository.SavePanelSettings(settingsDto);
            }
            else if (settingsDto.SettingName == nameof(modifiedSettingsDto.SalesByHourRowsToDisplay) && !string.IsNullOrEmpty(modifiedSettingsDto.SalesByHourRowsToDisplay))
            {
                settingsDto.SettingValue = modifiedSettingsDto.SalesByHourRowsToDisplay;
                _dashboardRepository.SavePanelSettings(settingsDto);
            }
        }

        public void SavePanelSettings(SettingsDto settingsDto)
        {
            _dashboardRepository.SavePanelSettings(settingsDto);
        }

        public SettingsDto GetLogbookSettings(string panelId, string userId)
        {
            SettingsDto newSettingsDto = new SettingsDto
            {
                PanelId = Guid.Parse(panelId),
                PanelType = (int)PanelTypes.LogbookPanel,
                SettingName = "LogbookMessagesToDisplay",
                SettingValue = "5",
                UserId = Guid.Parse(userId)
            };

            SettingsDto settingsDto = GetPanelSetting(newSettingsDto);

            //a new panel has been added so save the default settings
            if (settingsDto == null)
            {
                SavePanelSettings(newSettingsDto);

            }

            return settingsDto ?? newSettingsDto;
        }

        public SettingsDto GetTopSellersSettings(string panelId, string userId)
        {
            SettingsDto newSettingsDto = new SettingsDto
            {
                PanelId = Guid.Parse(panelId),
                PanelType = (int)PanelTypes.TopSellersPanel,
                SettingName = "TopSellersRowsToDisplay",
                SettingValue = "5",
                UserId = Guid.Parse(userId)
            };

            SettingsDto settingsDto = GetPanelSetting(newSettingsDto);

            //a new panel has been added so save the default settings
            if (settingsDto == null)
            {
                SavePanelSettings(newSettingsDto);

            }

            return settingsDto ?? newSettingsDto;
        }

        public SettingsDto GetSalesByHourSettings(string panelId, string userId)
        {
            SettingsDto newSettingsDto = new SettingsDto
            {
                PanelId = Guid.Parse(panelId),
                PanelType = (int)PanelTypes.SalesByHourPanel,
                SettingName = "SalesByHourRowsToDisplay",
                SettingValue = "4",
                UserId = Guid.Parse(userId)
            };

            SettingsDto settingsDto = GetPanelSetting(newSettingsDto);

            //a new panel has been added so save the default settings
            if (settingsDto == null)
            {
                SavePanelSettings(newSettingsDto);

            }

            return settingsDto ?? newSettingsDto;
        }
        public OvertimePanelDTO GetOvertimePanel(string companyId, Locations location)
        {
            return _dashboardRepository.GetOvertime(companyId, location);
        }

        public IEnumerable<TotalSalesByStationDto> GetTotalSalesByStation(string companyId, Locations locations)
        {
            return _dashboardRepository.GetTotalSalesByStation(companyId, locations);
        }
    }

    public interface IDashboardService
    {
        FullfillmentDto GetFullfillmentPanel(string companyId, Locations locations, string applicationType);
        WebDashboardDto GetControlPanel(string companyId, Locations locations, string applicationType);
        TotalSalesDto GetTotalSales(string companyId, Locations locations);
        LaborPercentageDto GetLaborPercentage(string companyId, Locations locations);
        LossPreventionDto GetLossPrevention(string companyId, Locations locations);
        OrderPerformanceDto GetOrderPerformance(string companyId, Locations locations);
        WebDashboardDto GetPerformancePanel(string companyId, Locations locations, string applicationType);
        void SaveDashboardSettings(string companyId, string userId, string json);
        string GetDashboardSettings(string companyId, string userId, string defaultJson);
        TransactionCountDto GetTransactionCount(string companyId, Locations locations, string applicationType);
        DriveThruAverageQueueTimeDto DriveThruAverageQueueTime(string companyId, Locations locations);
        AvgTransactionTimeDto GetAvgTransactionTime(string companyId, Locations locations);
        IEnumerable<PanelTypes> GetSupportedPanels(Modules.DataBaseType dbType, bool hasDriveThru, bool hasOMS);
        IEnumerable<PanelTypes> GetNewPanels(Modules.DataBaseType dbType, bool hasDriveThru, bool hasOMS);
        RecentReportsDto GetRecentReports(string companyId, string userId);
        IEnumerable<LogbookDto> GetLogbook(string companyId, Guid locationId, string numberOfMessages);
        IEnumerable<TopSellersDto> GetTopSellers(string companyId, Guid locationId, string numberOfRows);
        IEnumerable<SalesByHourDto> GetSalesByHour(string companyId, Guid locationId, string numberOfRows);
        IEnumerable<SalesByHoursOfOperationDto> GetSalesByHoursOfOperation(string companyId, Guid locationId);
        IEnumerable<SettingsDto> GetPanelSettings(Guid userId, IEnumerable<Guid> panelIds);               
        SettingsDto GetPanelSetting(SettingsDto settingsDto);
        void UpdatePanelSettings(SettingsDto settingsDto, ModifiedSettingsDto modifiedSettingsDto);
        void SavePanelSettings(SettingsDto settingsDto);
        SettingsDto GetLogbookSettings(string panelId, string userId);
        SettingsDto GetTopSellersSettings(string panelId, string userId);
        SettingsDto GetSalesByHourSettings(string panelId, string userId);
        OvertimePanelDTO GetOvertimePanel(string companyId, Locations location);
        IEnumerable<TotalSalesByStationDto> GetTotalSalesByStation(string companyId, Locations locations);
    }
}