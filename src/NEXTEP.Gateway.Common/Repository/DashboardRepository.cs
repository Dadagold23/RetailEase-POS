using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;
using NEXTEP.Gateway.Common.Utilities;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using NEXTEP.Gateway.Common.OnlineOrderingManagement;
using Newtonsoft.Json.Linq;

namespace NEXTEP.Gateway.Common.Repository
{
    public interface IDashboardRepository
    {
        WebDashboardDto GetControlPanel(string companyId, Locations locations, string applicationType);
        WebDashboardDto GetPerformancePanel(string companyId, Locations locations, string applicationType);
        FullfillmentDto GetFullfillment(string companyId, Locations locations, string applicationType);
        void SaveDashboardSettings(string companyId, string userId, string json);
        string LoadDashboardSettings(string companyId, string userId);
        string LoadDefaultDashboardSettings(string companyId, string userId);
        IEnumerable<string> CallSpRestartLoggingGetAllReasons();
        LaborPercentageDto GetLaborPercentage(string companyId, Locations locations);
        LossPreventionDto GetLossPrevention(string companyId, Locations locations);
        OrderPerformanceDto GetOrderPerformance(string companyId, Locations locations);
        TotalSalesDto GetTotalSales(string companyId, Locations locations);
        TransactionCountDto GetTransactionCount(string companyId, Locations locations, string applicationType);
        DriveThruAverageQueueTimeDto DriveThruAverageQueueTime(Locations locations, string companyId, DateTime fromDateTime, DateTime foDateTime);
        DriveThruAverageQueueTimeDto DriveThruAverageQueueTime(Locations locations, string companyId);
        AvgTransactionTimeDto GetAvgTransactionTime(string companyId, Locations locations);
        RecentReportsDto GetRecentReports(string companyId, string userId);
        OvertimePanelDTO GetOvertime(string companyId, Locations location);
        bool LocationHasNotes(Locations locations);
        IEnumerable<string> SupportedPanelTypeNames(Modules.DataBaseType dbType, bool hasDriveThru, bool hasOMS);
        IEnumerable<string> NewPanelTypeNames(Modules.DataBaseType dbType, bool hasDriveThru, bool hasOMS);
        IEnumerable<LogbookDto> LogbookGetEntriesByLocation(string companyId, Guid locationId, short numberOfMessages);
        IEnumerable<TopSellersDto> TopSellersGetByLocation(string companyId, Guid locationId, short numberOfRows);
        IEnumerable<SalesByHourDto> SalesByHourGetByLocation(string companyId, Guid locationId, short numberOfRows);
        IEnumerable<SalesByHoursOfOperationDto> SalesByHoursOfOperationGetByLocation(string companyId, Guid locationId);
        IEnumerable<TotalSalesByStationDto> GetTotalSalesByStation(string companyId, Locations locations);


        IList<SettingsDto> GetPanelSettings(Guid userId, Guid panelId);
        void SavePanelSettings(SettingsDto settingsDto);
    }

    public class DashboardRepository : IDashboardRepository
    {
        public LaborPercentageDto GetLaborPercentage(string companyId, Locations locations)
        {
            using (IDbConnection transDbConnection = new SqlConnection(Database.GetTransDBSqlConnection(companyId).ConnectionString))
            {
                return CallSp_WebDashboard_LaborPercentage(transDbConnection, locations.LocationId);
            }
        }

        public LossPreventionDto GetLossPrevention(string companyId, Locations locations)
        {
            using (IDbConnection transDbConnection = new SqlConnection(Database.GetTransDBSqlConnection(companyId).ConnectionString))
            {
                return CallSp_WebDashboard_LossPrevention(transDbConnection, locations.LocationIdentifier);
            }
        }

        public OrderPerformanceDto GetOrderPerformance(string companyId, Locations locations)
        {
            using (IDbConnection transDbConnection = new SqlConnection(Database.GetTransDBSqlConnection(companyId).ConnectionString))
            {
                return CallSp_WebDashboard_OrderPerformance(transDbConnection, locations.LocationIdentifier);
            }
        }

        public IEnumerable<string> SupportedPanelTypeNames(Modules.DataBaseType dbType, bool hasDriveThru, bool hasOMS)
        {
            IEnumerable<string> result = new List<string>();
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetMyNextepConnectionSring()))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@DbType", dbType);
                parameters.Add("@HasDriveThru", hasDriveThru);
                parameters.Add("@HasOMS", hasOMS);
                result = myNextepDbConnection.Query<string>("WebDashboard_GetSupportedPanels ", parameters, commandType: CommandType.StoredProcedure);

            }
            return result;
        }

        public IEnumerable<string> NewPanelTypeNames(Modules.DataBaseType dbType, bool hasDriveThru, bool hasOMS)
        {
            IEnumerable<string> result = new List<string>();
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetMyNextepConnectionSring()))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@DbType", dbType);
                parameters.Add("@HasDriveThru", hasDriveThru);
                parameters.Add("@HasOMS", hasOMS);
                result = myNextepDbConnection.Query<string>("WebDashboard_GetNewPanels ", parameters, commandType: CommandType.StoredProcedure);
            }

            return result;
        }

        public IEnumerable<LogbookDto> LogbookGetEntriesByLocation(string companyId, Guid locationId, short numberOfMessages)
        {
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBConnectionString(companyId)))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@LocationId", locationId);
                parameters.Add("@NumberOfMessages", numberOfMessages);

                return myNextepDbConnection.Query<LogbookDto>("LogbookGetEntriesByLocation", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public IEnumerable<TopSellersDto> TopSellersGetByLocation(string companyId, Guid locationId, short numberOfRows)
        {
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBConnectionString(companyId)))
            {
                DynamicParameters currWeekParams = new DynamicParameters();
                currWeekParams.Add("@LocationId", locationId);
                currWeekParams.Add("@SelectCurrentDay", true);
                currWeekParams.Add("@MaxRows", numberOfRows);

                DynamicParameters prevWeekParams = new DynamicParameters();
                prevWeekParams.Add("@LocationId", locationId);
                prevWeekParams.Add("@SelectCurrentDay", false);
                prevWeekParams.Add("@MaxRows", numberOfRows);

                IEnumerable<TopSellersDto> currDay =  myNextepDbConnection.Query<TopSellersDto>("WebDashboard_TopSellers", currWeekParams, commandType: CommandType.StoredProcedure);
                IEnumerable<TopSellersDto> prevWeekDay = myNextepDbConnection.Query<TopSellersDto>("WebDashboard_TopSellers", prevWeekParams, commandType: CommandType.StoredProcedure);
                
                return currDay.Concat(prevWeekDay).ToList();

            }
        }

        public IEnumerable<SalesByHourDto> SalesByHourGetByLocation(string companyId, Guid locationId, short numberOfRows){

            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBConnectionString(companyId)))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@LocationId", locationId);
                parameters.Add("@MaxRows", numberOfRows);

                return myNextepDbConnection.Query<SalesByHourDto>("WebDashboard_SalesByHour", parameters, commandType: CommandType.StoredProcedure);
            }

        }

        public IEnumerable<SalesByHoursOfOperationDto> SalesByHoursOfOperationGetByLocation(string companyId, Guid locationId)
        {

            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBConnectionString(companyId)))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@LocationId", locationId);

                return myNextepDbConnection.Query<SalesByHoursOfOperationDto>("WebDashboard_SalesByHoursOfOperation", parameters, commandType: CommandType.StoredProcedure);
            }

        }

        public IList<SettingsDto> GetPanelSettings(Guid userId, Guid panelId)
        {
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetMyNextepConnectionSring()))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@PanelId", panelId);

                return myNextepDbConnection.Query<SettingsDto>("Users_GetUsersDashboardPanelSettings", parameters, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public void SavePanelSettings(SettingsDto settingsDto)
        {
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetMyNextepConnectionSring()))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@UserId", settingsDto.UserId);
                parameters.Add("@PanelId", settingsDto.PanelId);
                parameters.Add("@PanelType", settingsDto.PanelType);
                parameters.Add("@SettingName", settingsDto.SettingName);
                parameters.Add("@SettingValue", settingsDto.SettingValue);

                myNextepDbConnection.Execute("Users_SaveDashboardSettings", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public TotalSalesDto GetTotalSales(string companyId, Locations locations)
        {
            using (IDbConnection transDbConnection = new SqlConnection(Database.GetTransDBSqlConnection(companyId).ConnectionString))
            {
                return CallSp_WebDashboard_TotalSales(transDbConnection, locations.LocationId);
            }
        }

        public IEnumerable<TotalSalesByStationDto> GetTotalSalesByStation(string companyId, Locations locations)
        {
            using (IDbConnection transDbConnection = new SqlConnection(Database.GetTransDBSqlConnection(companyId).ConnectionString))
            {
                return CallSp_WebDashboard_TotalSalesByStation(transDbConnection, locations.LocationId);
            }
        }



        public WebDashboardDto GetControlPanel(string companyId, Locations locations, string applicationType)
        {
            bool deli = IsDeli(companyId);
            WebDashboardDto webDashboardDto = new WebDashboardDto();
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBSqlConnection(companyId).ConnectionString))
            {
                webDashboardDto = CallSpControlPanel(myNextepDbConnection, locations, applicationType, webDashboardDto, deli);
            }
            webDashboardDto.CompanyId = companyId;

            if (applicationType == "2" || applicationType == "3")
            {
                var onlineDeviceList = new List<DeviceStatus>();

                DeviceStatus onlineDeviceStatus = new DeviceStatus();

                // Create a fake row for online ordering...
                onlineDeviceStatus.Device = "Online Ordering";
                onlineDeviceStatus.StatusType = "onlineordering";
                onlineDeviceStatus.Status = locations.IsOrderDeliveryEnabled.ToString().ToLower();
                onlineDeviceStatus.PreferredStatus = locations.IsOrderDeliveryEnabled.ToString().ToLower();
                
                onlineDeviceList.Add(onlineDeviceStatus);

                try
                {
                    if (Modules.GetDataBaseType(locations.CompanyId) != Modules.DataBaseType.Deli)
                    {
                        /*
                        string serviceUrl = Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

                        Management mgt = new Management();
                        mgt.Url = serviceUrl;
                        string ml = mgt.GetMobileLocations(locations.CompanyIdentifier, locations.LocationIdentifier);
                        JArray mobileLocations = (JArray)JsonConvert.DeserializeObject(ml);

                        if (mobileLocations.Count > 0)
                        {
                            DeviceStatus mobileAppStatus = new DeviceStatus();

                            // Create a fake row for the mobile app...
                            mobileAppStatus.Device = "Mobile App";
                            mobileAppStatus.StatusType = "mobileapp";
                            mobileAppStatus.Status = mobileLocations[0]["Active"].ToString().ToLower();
                            mobileAppStatus.PreferredStatus = mobileLocations[0]["Active"].ToString().ToLower();

                            onlineDeviceList.Add(mobileAppStatus);
                        }
                        */
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                
                IEnumerable<DeviceStatus> onlineDeviceStatusEnum = onlineDeviceList;

                webDashboardDto.DevicesStatus = webDashboardDto.DevicesStatus.Concat(onlineDeviceStatusEnum);
            }

            return webDashboardDto;
        }

        public WebDashboardDto GetPerformancePanel(string companyId, Locations locations, string applicationType)
        {
            bool deli = IsDeli(companyId);
            WebDashboardDto webDashboardDto = new WebDashboardDto();
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBSqlConnection(companyId).ConnectionString))
            {
                if (deli)
                {
                    webDashboardDto = CallSpWebdashboard(myNextepDbConnection, locations, applicationType, webDashboardDto, deli);
                }
                else
                {
                    webDashboardDto = CallSpPerformancePanel(myNextepDbConnection, locations, applicationType, webDashboardDto, deli);
                }
            }
            webDashboardDto.CompanyId = companyId;

            if (applicationType == "2" || applicationType == "3")
            {
                var onlineDeviceList = new List<DeviceStatus>();

                DeviceStatus onlineDeviceStatus = new DeviceStatus();

                // Create a fake row for online ordering...
                onlineDeviceStatus.Device = "Online Ordering";
                onlineDeviceStatus.StatusType = "onlineordering";
                onlineDeviceStatus.Status = locations.IsOrderDeliveryEnabled.ToString().ToLower();
                onlineDeviceStatus.PreferredStatus = locations.IsOrderDeliveryEnabled.ToString().ToLower();

                onlineDeviceList.Add(onlineDeviceStatus);

                try
                {
                    if (Modules.GetDataBaseType(locations.CompanyId) != Modules.DataBaseType.Deli)
                    {
                        /*
                        string serviceUrl = Properties.Settings.Default.NEXTEP_Gateway_Common_OnlineOrderingManagement_Foundation_Management;

                        Management mgt = new Management();
                        mgt.Url = serviceUrl;
                        string ml = mgt.GetMobileLocations(locations.CompanyIdentifier, locations.LocationIdentifier);
                        JArray mobileLocations = (JArray)JsonConvert.DeserializeObject(ml);

                        if (mobileLocations.Count > 0)
                        {
                            DeviceStatus mobileAppStatus = new DeviceStatus();

                            // Create a fake row for the mobile app...
                            mobileAppStatus.Device = "Mobile App";
                            mobileAppStatus.StatusType = "mobileapp";
                            mobileAppStatus.Status = mobileLocations[0]["Active"].ToString().ToLower();
                            mobileAppStatus.PreferredStatus = mobileLocations[0]["Active"].ToString().ToLower();

                            onlineDeviceList.Add(mobileAppStatus);
                        }
                        */
                    }
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
                
                IEnumerable<DeviceStatus> onlineDeviceStatusEnum = onlineDeviceList;
                if(webDashboardDto.DevicesStatus == null)
                {
                    webDashboardDto.DevicesStatus = onlineDeviceList;
                }
                else
                {
                    webDashboardDto.DevicesStatus = webDashboardDto.DevicesStatus.Concat(onlineDeviceStatusEnum);
                }                
            }

            return webDashboardDto;
        }


        public FullfillmentDto GetFullfillment(string companyId, Locations locations, string applicationType)
        {
            FullfillmentDto FullfillmentDto = new FullfillmentDto();
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBSqlConnection(companyId).ConnectionString))
            {
                FullfillmentDto = CallSpFullfillment(myNextepDbConnection, locations, applicationType, FullfillmentDto);
            }

            return FullfillmentDto;
        }

        public AvgTransactionTimeDto GetAvgTransactionTime(string companyId, Locations locations)
        {
            AvgTransactionTimeDto avgTransactionTimeDto = new AvgTransactionTimeDto();
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBSqlConnection(companyId).ConnectionString))
            {
                avgTransactionTimeDto = CallSpAvgTransactionTime(myNextepDbConnection, locations, avgTransactionTimeDto);
            }

            return avgTransactionTimeDto;
        }

        public IEnumerable<string> CallSpRestartLoggingGetAllReasons()
        {
            IEnumerable<string> result;
             using (IDbConnection myNextepDbConnection = Database.GetMyNextepSqlConnection())
             {
                result = myNextepDbConnection.Query<string>("RestartLogging_GetAllReasons", null, commandType: CommandType.StoredProcedure);
             }

            return result;
        }

        public void SaveDashboardSettings(string companyId, string userId, string json)
        {
            if (!JsonUtility.IsValidJson(json))
            {
                throw new ArgumentException("Invalid JSON given.");
            }

            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetMyNextepConnectionSring()))
            {
                CallSpSaveDashboardPositions(myNextepDbConnection, userId, json);
            }
        }

        public string LoadDefaultDashboardSettings(string companyId, string userId)
        {
            Guid test;
            if (!Guid.TryParse(userId, out test))
            {
                throw new ArgumentException("Invalid userId given.");
            }

            string result;
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetMyNextepConnectionSring()))
            {
                result = QueryDefaultDashboardPositions(myNextepDbConnection, userId);
            }
            return result;
        }

        public string LoadDashboardSettings(string companyId, string userId)
        {
            Guid test;
            if (!Guid.TryParse(userId, out test))
            {
                throw new ArgumentException("Invalid userId given.");
            }

            string result;
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetMyNextepConnectionSring()))
            {
                result = QueryDbLoadDashboardPositions(myNextepDbConnection, userId);
            }
            return result;
        }

        public DriveThruAverageQueueTimeDto DriveThruAverageQueueTime(Locations locations, string companyId)
        {
            return CallSpDriveThruAverageQueueTime(locations, companyId, null, null);
        }
        public DriveThruAverageQueueTimeDto DriveThruAverageQueueTime(Locations locations, string companyId, DateTime fromDateTime, DateTime toDateTime)
        {
            return CallSpDriveThruAverageQueueTime(locations, companyId, fromDateTime, toDateTime);
        }
        private DriveThruAverageQueueTimeDto CallSpDriveThruAverageQueueTime(Locations locations, string companyId, DateTime? fromDateTime,
            DateTime? toDateTime)
        {
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBConnectionString(companyId)))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@LocationNumber", locations.LocationIdentifier);
                parameters.Add("@FromDateTime", fromDateTime);
                parameters.Add("@ToDateTime", toDateTime);

                //todo: use myNextepDbConnection.Query<DTOCLASS> instead

                IDataReader queryResult = myNextepDbConnection.ExecuteReader("DriveThruAverageQueueTime", parameters, commandType: CommandType.StoredProcedure);

                while (queryResult.Read())
                {
                    return new DriveThruAverageQueueTimeDto()
                    {
                        DriveThruAverageQueueTime = new TimeSpan(0,0,0,Convert.ToInt32(queryResult["DriveThruAverageQueueTimeSeconds"])),
                        TransactionCount = Convert.ToInt32(queryResult["TransactionCount"])
                    };
                }

                return new DriveThruAverageQueueTimeDto();
            }
        }
        private WebDashboardDto CallSpWebdashboard(IDbConnection myNextepDbConnection, Locations locations, string applicationType, WebDashboardDto webDashboardDto, bool deli)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationNumber", locations.LocationIdentifier);
            parameters.Add("@ApplicationType", applicationType);



            SqlMapper.GridReader resultSets = myNextepDbConnection.QueryMultiple("WebDashboard", parameters, commandType: CommandType.StoredProcedure);
            webDashboardDto.DevicesStatus = resultSets.Read<DeviceStatus>();

            // deli returns 8 columns just like kiosk, but they have completely different values
            if (deli)
            {
                webDashboardDto.PerformanceMetricsDeli = resultSets.Read<PerformanceDeli>();
            }
            else
            {
                webDashboardDto.PerformanceMetrics = resultSets.Read<Performance>();
            }

            IEnumerable<int> systemLoads = resultSets.Read<int>();
            if (systemLoads.Count() > 0)
            {
                webDashboardDto.SystemLoad = systemLoads.First();

                // Read lastactivitydate if we can. Sometimes it doesn't come back from the stored procedure.

                IEnumerable<DateTime?> lastActivityDates = null;
                lastActivityDates = resultSets.Read<DateTime?>() ?? null;

                if (lastActivityDates != null)
                {
                    if (lastActivityDates.Count() > 0)
                    {
                        webDashboardDto.LastActivityDate = lastActivityDates.First();
                    }
                }


            }

            webDashboardDto.Locations = locations;

            return webDashboardDto;
        }
        private WebDashboardDto CallSpControlPanel(IDbConnection myNextepDbConnection, Locations locations, string applicationType, WebDashboardDto webDashboardDto, bool deli)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationNumber", locations.LocationIdentifier);
            parameters.Add("@ApplicationType", applicationType);


            SqlMapper.GridReader resultSets = myNextepDbConnection.QueryMultiple("WebDashboard_ControlPanel", parameters, commandType: CommandType.StoredProcedure);
            webDashboardDto.DevicesStatus = resultSets.Read<DeviceStatus>();


            IEnumerable<DateTime?> lastActivityDates = null;
            lastActivityDates = resultSets.Read<DateTime?>() ?? null;

            if (lastActivityDates != null)
            {
                if (lastActivityDates.Count() > 0)
                {
                    webDashboardDto.LastActivityDate = lastActivityDates.First();
                }
            }

            webDashboardDto.Locations = locations;

            return webDashboardDto;
        }


        private WebDashboardDto CallSpPerformancePanel(IDbConnection myNextepDbConnection, Locations locations, string applicationType, WebDashboardDto webDashboardDto, bool deli)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationNumber", locations.LocationIdentifier);
            parameters.Add("@ApplicationType", applicationType);

            SqlMapper.GridReader resultSets = myNextepDbConnection.QueryMultiple("WebDashboard_PerformancePanel", parameters, commandType: CommandType.StoredProcedure);
            webDashboardDto.DevicesStatus = resultSets.Read<DeviceStatus>();

            if (!resultSets.IsConsumed)
            {
                // deli returns 8 columns just like kiosk, but they have completely different values
                if (deli)
                {
                    webDashboardDto.PerformanceMetricsDeli = resultSets.Read<PerformanceDeli>();
                }
                else
                {
                    webDashboardDto.PerformanceMetrics = resultSets.Read<Performance>();
                }

            }

            webDashboardDto.Locations = locations;

            return webDashboardDto;
        }

        private LaborPercentageDto CallSp_WebDashboard_LaborPercentage(IDbConnection myNextepDbConnection, string locationId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationId", Guid.Parse(locationId), DbType.Guid);

            var queryResult = myNextepDbConnection.ExecuteReader("WebDashboard_LaborPercentage", parameters, commandType: CommandType.StoredProcedure);

            while (queryResult.Read())
            {
                double? laborPercent = (double?)(decimal)queryResult["LaborPercentage"];
                decimal laborCost = Convert.ToDecimal(queryResult["LaborCost"]);
                decimal grossSales = Convert.ToDecimal(queryResult["GrossSales"]);
                return new LaborPercentageDto(laborPercent == -100 ? null : laborPercent, laborCost, grossSales);
            }

            return new LaborPercentageDto();
        }

        private LossPreventionDto CallSp_WebDashboard_LossPrevention(IDbConnection myNextepDbConnection, string locationId)        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationNumber", locationId);
            LossPreventionDto lossPreventionDto = myNextepDbConnection.QuerySingle<LossPreventionDto>("WebDashboard_LossPrevention", parameters, commandType: CommandType.StoredProcedure);
            return lossPreventionDto;
        }

        private OrderPerformanceDto CallSp_WebDashboard_OrderPerformance(IDbConnection myNextepDbConnection, string locationId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationNumber", locationId);
            OrderPerformanceDto orderPerformanceDto = myNextepDbConnection.QuerySingle<OrderPerformanceDto>("WebDashboard_OrderPerformance", parameters, commandType: CommandType.StoredProcedure);
            return orderPerformanceDto;
        }

        private TotalSalesDto CallSp_WebDashboard_TotalSales(IDbConnection myNextepDbConnection, string locationId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationId", Guid.Parse(locationId), DbType.Guid);

            //todo: use myNextepDbConnection.Query<DTOCLASS> instead

            IDataReader queryResult = myNextepDbConnection.ExecuteReader("WebDashboard_TotalSales", parameters, commandType: CommandType.StoredProcedure);

            while (queryResult.Read())
            {
                return new TotalSalesDto((decimal)queryResult["dailyvolume"], (int)queryResult["transactions"]);
            }

            return new TotalSalesDto(0, 0);
        }

        private IEnumerable<TotalSalesByStationDto> CallSp_WebDashboard_TotalSalesByStation(IDbConnection myNextepDbConnection, string locationId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationId", Guid.Parse(locationId), DbType.Guid);

            return myNextepDbConnection.Query<TotalSalesByStationDto>("WebDashboard_TotalSalesByStation", parameters, commandType: CommandType.StoredProcedure);
        }

        private FullfillmentDto CallSpFullfillment(IDbConnection myNextepDbConnection, Locations locations, string applicationType, FullfillmentDto fullfillmentDTO)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationNumber", locations.LocationIdentifier);
            parameters.Add("@ApplicationType", applicationType);

            //todo: use myNextepDbConnection.Query<DTOCLASS> instead

            IDataReader queryResult = myNextepDbConnection.ExecuteReader("WebDashboard_Fullfillment", parameters, commandType: CommandType.StoredProcedure);
            //int resultSets = myNextepDbConnection.QueryFirst<int>("WebDashboard_Fullfillment", parameters, commandType: CommandType.StoredProcedure);

            while (queryResult.Read())
            {
                TimeSpan averageFullfillmentTime = new TimeSpan(0, 0, Convert.ToInt32(queryResult["averagefulfillmenttime"]));
                int transactionCount = Convert.ToInt32(queryResult["transactions"]);
                fullfillmentDTO.AverageFullfillmentTime = averageFullfillmentTime;
                fullfillmentDTO.TransactionCount = transactionCount;
            }

            return fullfillmentDTO;
        }

        private AvgTransactionTimeDto CallSpAvgTransactionTime(IDbConnection myNextepDbConnection, Locations locations, AvgTransactionTimeDto avgTransactionTimeDto)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationNumber", locations.LocationIdentifier);

            //todo: use myNextepDbConnection.Query<DTOCLASS> instead

            IDataReader queryResult = myNextepDbConnection.ExecuteReader("WebDashboard_AvgTransactionTime", parameters, commandType: CommandType.StoredProcedure);

            while (queryResult.Read())
            {
                TimeSpan averageTransactionTime = new TimeSpan(0,0,Convert.ToInt32(queryResult["AverageTime"]));
                int transactionCount = Convert.ToInt32(queryResult["TransactionCount"]);
                avgTransactionTimeDto.AverageTime = averageTransactionTime;
                avgTransactionTimeDto.TransactionCount = transactionCount;
            }

            return avgTransactionTimeDto;
        }

        private int CallSpSaveDashboardPositions(IDbConnection myNextepDbConnection, string userId, string json)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@Dashboard", json);
            int rowCount;

            rowCount = (int)myNextepDbConnection.ExecuteScalar("User_SaveDashboard", parameters, commandType: CommandType.StoredProcedure);

            return rowCount;
        }

        private TransactionCountDto CallSpGetTransactionCount(IDbConnection myNextepDbConnection, string locationId)
        {
            string today = DateTime.Now.ToShortDateString();
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationNumber", locationId);
            parameters.Add("@FromDateTime", today);
            parameters.Add("@ToDateTime", today);

            //todo: use myNextepDbConnection.Query<DTOCLASS> instead

            IDataReader results = myNextepDbConnection.ExecuteReader("WebDashboard_TransactionCount", parameters, commandType: CommandType.StoredProcedure);
            while (results.Read())
            {
                return new TransactionCountDto(Convert.ToInt32(results["TransactionCount"]), Convert.ToInt32(results["TransactionCountLastWeek"]));
            }

            return new TransactionCountDto();
        }

        private RecentReportsDto CallSpGetRecentReports(IDbConnection myNextepDbConnection, string companyId, string userId)
        {
            DataTable dtRecentReports = Reports.GetRecentReports(companyId, userId);

            List<string> recentReports = new List<string>();
            int addeditems = 0;
            for (int i = 0; i < dtRecentReports.Rows.Count; i++)
            {
                recentReports.Add(dtRecentReports.Rows[i].Field<string>("Name"));
                addeditems += 1;
                if (addeditems == 5)
                {
                    break;
                }
            }

            return new RecentReportsDto(recentReports);
        }

        private OvertimePanelDTO CallSpGetOvertimeReports(string companyId, string locationId)
        {
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBConnectionString(companyId)))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@LocationId", locationId);

                return myNextepDbConnection.QuerySingle<OvertimePanelDTO>("WebDashboard_Overtime", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        private string QueryDefaultDashboardPositions(IDbConnection myNextepDbConnection, string userId)
        {
            string result = String.Empty;
            try
            {
                //todo: use myNextepDbConnection.Query<DTOCLASS> instead

                IDataReader results = myNextepDbConnection.ExecuteReader("WebDashboard_GetDefaultDashboardPanels", null, commandType: CommandType.StoredProcedure);
                List<UsersDashboardPanelDto> dashboardList = new List<UsersDashboardPanelDto>();
                while (results.Read())
                {
                    dashboardList.Add(new UsersDashboardPanelDto()
                    {
                        Column = Convert.ToInt32(results["Column"]),
                        Position = Convert.ToInt32(results["Position"]),
                        Title = results["Title"].ToString(),
                        Type = results["Type"].ToString(),
                        UsersDashboardPanelID = Convert.ToInt32(results["UsersDashboardPanelID"]),
                        IsDefault = Convert.ToBoolean(results["IsDefault"])
                    });
                }

                UsersDashboardLayout layout = new UsersDashboardLayout()
                {
                    Layout = dashboardList
                };

                result = JsonConvert.SerializeObject(layout, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() });
            }
            catch (Exception)
            {
                return "";
            }

            return result;
        }

        private string QueryDbLoadDashboardPositions(IDbConnection myNextepDbConnection, string userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            IEnumerable<string> results;
            try
            {
                results = myNextepDbConnection.Query<string>("SELECT dashboard FROM dbo.UsersDashboard WHERE UserId = @UserId", new { UserId = userId });

            }
            catch (Exception)
            {
                // User does not have a dashboard yet. Return empty so they can get the default.
                return String.Empty;
            }


            return results.FirstOrDefault();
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

        public TransactionCountDto GetTransactionCount(string companyId, Locations location, string applicationType)
        {
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetTransDBSqlConnection(companyId).ConnectionString))
            {
                return CallSpGetTransactionCount(myNextepDbConnection, location.LocationIdentifier);
            }
        }

        public bool LocationHasNotes(Locations locations)
        {
            // Just like getting the transaction count... Return whether or not the location has notes.
            using (IDbConnection myNextepDbConnection = new SqlConnection(Database.GetMyNextepSqlConnection().ConnectionString))
            {
                return CallSpLocationNote_ReadAll(myNextepDbConnection, locations.LocationId);
            }
        }

       private static bool CallSpLocationNote_ReadAll(IDbConnection myNextepDbConnection, string locationId)
        {
            bool result = false;
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LocationId", locationId);

            //todo: use myNextepDbConnection.Query<DTOCLASS> instead

            IDataReader results = myNextepDbConnection.ExecuteReader("LocationNote_ReadAll", parameters, commandType: CommandType.StoredProcedure);
            if (results.Read())
            {
                result = true;
            }

            return result;
        }

        public RecentReportsDto GetRecentReports(string companyId, string userId)
        {
            using (IDbConnection myNextepDbConnection = Database.GetMyNextepSqlConnection())
            {
                return CallSpGetRecentReports(myNextepDbConnection, companyId, userId);
            }
        }

        public OvertimePanelDTO GetOvertime(string companyId, Locations location)
        {
            OvertimePanelDTO dto = null;

            dto = CallSpGetOvertimeReports(companyId, location.LocationId);

            return dto;
        }
    }
}