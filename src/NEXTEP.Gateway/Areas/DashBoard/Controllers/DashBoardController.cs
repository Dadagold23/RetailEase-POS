using System;
using System.Collections.Generic;
using System.Web.Mvc;
using AutoMapper;
using NEXTEP.Gateway.Areas.DashBoard.Dashboard.Service;
using NEXTEP.Gateway.Areas.DashBoard.Models;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;
using System.IO;
using System.Linq;
using NEXTEP.Gateway.Areas.DashBoard.Enums;
using Newtonsoft.Json;
using System.Net;
using NEXTEP.Gateway.Common.API;
using Newtonsoft.Json.Linq;
using Telerik.Web.UI;
using WebGrease.Css.Extensions;

namespace NEXTEP.Gateway.Areas.DashBoard.Controllers
{
    [Authorize]
    public class DashBoardController : BaseController
    {
        private const string DASHBOARD_SETTINGS_FILE_PATH = @"~/App_Data/DashboardSettings.json";
        private readonly IDashboardService _dashBoardService;
        private readonly IControlPanelService _controlPanelService;

        private WebDashboardDto _webDashBoardDto;


        public DashBoardController(IDashboardService dashboardService, IControlPanelService controlPanelService)
        {
            _dashBoardService = dashboardService;
            _controlPanelService = controlPanelService;
        }

        // GET: DashBoard/DashBoard
        public ActionResult Index()
        {
            try
            {
                //redirect to the webforms container page if routed from menu
                //otherwise we are already in the dashboard page so return the MVC dashboard view
                if (Request.UrlReferrer == null || !Request.UrlReferrer.LocalPath.ToUpper().Contains("WEBDASHBOARD"))
                {
                    string page = $"{Request.Url.Scheme}://{Request.Url.Authority}{Request.ApplicationPath.TrimEnd('/') + "/"}{Url.Content("~")}Web/WebDashboard/";

                    return Redirect(page);
                }

                string defaultJson = GetJsonSettings();
                string jsonDropdown = GetJsonLocations(CompanyId);
                bool isNextepUser = CurrentUser.IsNEXTEPUser;
                DashboardViewModel dashboardViewModel = new DashboardViewModel(CompanyId, Locations, ((int)ApplicationType).ToString(), _dashBoardService, UserId, isNextepUser, defaultJson, jsonDropdown);

                IEnumerable<Guid> panelIdsWithSettings = dashboardViewModel.Panels.Where(x => ((BasePanelViewModel)x).HasSettings).Select(x => x.PanelId);
                IEnumerable<SettingsDto> settingsDtos = _dashBoardService.GetPanelSettings(Guid.Parse(UserId), panelIdsWithSettings);
                dashboardViewModel.CustomSettingsViewModels = new CustomSettingsViewModels
                {
                    SettingsViewModels = Mapper.Map<IList<SettingsViewModel>>(settingsDtos)
                };

                return View(dashboardViewModel);
            }
            catch (Exception ex)
            {
                // The JavaScript side will pick up that there was an error and handle it.
                NEXTEP.Log.Logger.Publish(ex);
                JsonResult errorResult = Json(new { message = ex.ToString() });
                return errorResult;
            }
        }

        private string GetJsonSettings()
        {
            return System.IO.File.ReadAllText(Server.MapPath(DASHBOARD_SETTINGS_FILE_PATH));
        }

        private string GetJsonLocations(string companyId)
        {
            List<Common.API.UserLocations.LocationOption> options = NEXTEP.Gateway.Common.API.UserLocations.GetLocationOptions(companyId);
            string json = JsonConvert.SerializeObject(options);

            return json;
        }
        
        public ActionResult UserIsAuthenticated()
        {
            JsonResult nonAuthenticatedResult = Json(new { message = "unauthenticated" });
            JsonResult authenticatedResult = Json(new { message = "authenticated" });

            if (!System.Web.HttpContext.Current.User.Identity.IsAuthenticated)// || Session["UserId"] == null)
            {
                return nonAuthenticatedResult;
            }
            else
            {
                if (Session["UserId"] == null)
                {
                    return nonAuthenticatedResult;
                }
            }

            return authenticatedResult;
        }

        public ActionResult GetPanelByType(PanelTypes panelType, string locationId, string panelId)
        {
            string locationIdForPanel = String.Empty;
            if (!String.IsNullOrEmpty(locationId))
            {
                Guid testGuid;
                if (Guid.TryParse(locationId, out testGuid))
                {
                    locationIdForPanel = locationId;
                }
            }
            ActionResult result = null;
            switch (panelType)
            {
                case PanelTypes.ControlPanel:
                    result = ControlPanel(locationIdForPanel);
                    break;
                case PanelTypes.DeliOnTimePanel:
                    result = DeliOnTimePanel(locationIdForPanel);
                    break;
                case PanelTypes.DriveThruAverageQueueTimePanel:
                    result = DriveThruAverageQueueTime(locationIdForPanel);
                    break;
                case PanelTypes.FullfillmentPanel:
                    result = FullfillmentPanel(locationIdForPanel);
                    break;
                case PanelTypes.LaborPercentagePanel:
                    result = LaborPercentagePanel(locationIdForPanel);
                    break;
                case PanelTypes.LossPreventionPanel:
                    result = LossPreventionPanel(locationIdForPanel);
                    break;
                case PanelTypes.PerformancePanelKiosk:
                    result = KioskPerformancePanel(locationIdForPanel);
                    break;
                case PanelTypes.PerformancePanelDeli:
                    result = DeliPerformancePanel(locationIdForPanel);
                    break;
                case PanelTypes.TotalSalesPanel:
                    result = TotalSalesPanel(locationIdForPanel);
                    break;
                case PanelTypes.TransactionCountPanel:
                    result = TransactionCountPanel(locationIdForPanel);
                    break;
                case PanelTypes.UpsellPanel:
                    result = UpsellPanel(locationIdForPanel);
                    break;
                case PanelTypes.AverageTransactionTime:
                    result = AverageTransactionTime(locationIdForPanel);
                    break;
                case PanelTypes.RecentReportsPanel:
                    result = RecentReportsPanel(locationIdForPanel);
                    break;
                case PanelTypes.LogbookPanel:
                    result = LogBookPanel(locationIdForPanel, panelId);
                    break;
                case PanelTypes.OrderPerformancePanel:
                    result = OrderPerformancePanel(locationIdForPanel);
                    break;
                case PanelTypes.OvertimePanel:
                    result = OvertimePanel(locationIdForPanel);
                    break;
                case PanelTypes.TopSellersPanel:
                    result = TopSellersPanel(locationIdForPanel, panelId);
                    break;
                case PanelTypes.SalesByHourPanel:
                    result = SalesByHourPanel(locationIdForPanel, panelId);
                    break;
                case PanelTypes.SalesByHoursOfOperation:
                    result = SalesByHoursOfOperation(locationIdForPanel, panelId);
                    break;
                case PanelTypes.TotalSalesByStationPanel:
                    result = TotalSalesByStationPanel(locationIdForPanel);
                    break;
            }

            if (result == null)
            {
                result = PartialView("_BlankPanel");
            }

            return result;
        }

        private Common.API.Locations GetLocation(string locationId)
        {
            Common.API.Locations result;
            if (!String.IsNullOrEmpty(locationId))
            {
                result = Common.API.Locations.GetLocation(locationId);
            }
            else
            {
                result = Locations;
            }
            return result;
        }

        private void AddLocationInfo(IPanelViewModel viewModel, Common.API.Locations location)
        {
            viewModel.LocationId = location.LocationId;
            viewModel.LocationIdentifier = location.LocationIdentifier;
            viewModel.LocationName = location.Name;
        }

        // GET: DashBoard/DashBoard/ControlPanel
        public ActionResult ControlPanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            _webDashBoardDto = _controlPanelService.GetControlPanel(CompanyId, location, ((int)ApplicationType).ToString());
            ControlPanelViewModel controlPanelViewModel = Mapper.Map<ControlPanelViewModel>(_webDashBoardDto);
            AddLocationInfo(controlPanelViewModel, location);
            return PartialView("../ControlPanel/_ControlPanel", controlPanelViewModel);
        }

        public ActionResult KioskPerformancePanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            _webDashBoardDto = _dashBoardService.GetPerformancePanel(CompanyId, location, ((int)ApplicationType).ToString());
            PerformancePanelKioskViewModel performancePanelViewModel = new PerformancePanelKioskViewModel();
            if (_webDashBoardDto.PerformanceMetrics != null)
            {
                performancePanelViewModel = Mapper.Map<PerformancePanelKioskViewModel>(_webDashBoardDto.PerformanceMetrics.FirstOrDefault());
                //todo: this code should be in the service
                if (_webDashBoardDto.DevicesStatus != null)
                {
                    performancePanelViewModel.DeviceTemperatures = new List<Common.API.Dash.DeviceTemperature>();
                    foreach (DeviceStatus status in _webDashBoardDto.DevicesStatus)
                    {
                        double temperature = 0.0;
                        string timestamp = status.TemperatureTime;
                        if (!string.IsNullOrEmpty(status.Temperature))
                        {
                            if (Double.TryParse(status.Temperature, out temperature))
                            {
                                var deviceTemperature = new Common.API.Dash.DeviceTemperature(Locations, status.Device, temperature, timestamp);
                                performancePanelViewModel.DeviceTemperatures.Add(deviceTemperature);
                            }
                        }
                    }
                    
                }
                
            }
            AddLocationInfo(performancePanelViewModel, location);
            return PartialView("_PerformancePanelKiosk", performancePanelViewModel);
        }

        public ActionResult DeliPerformancePanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            _webDashBoardDto = _dashBoardService.GetPerformancePanel(CompanyId, location, ((int)ApplicationType).ToString());
            PerformancePanelDeliViewModel performancePanelViewModel = Mapper.Map<PerformancePanelDeliViewModel>(_webDashBoardDto.PerformanceMetricsDeli.FirstOrDefault());
            AddLocationInfo(performancePanelViewModel, location);
            return PartialView("_PerformancePanelDeli", performancePanelViewModel);
        }

        public ActionResult DeliOnTimePanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            _webDashBoardDto = _dashBoardService.GetPerformancePanel(CompanyId, location, ((int)ApplicationType).ToString());
            DeliOnTimePanelViewModel viewModel = new DeliOnTimePanelViewModel();
            //todo: should use auto-mapper:

            if (_webDashBoardDto.PerformanceMetricsDeli != null)
            {
                viewModel.OnTimePercent = _webDashBoardDto.PerformanceMetricsDeli.FirstOrDefault().OnTimePercentage / 100;
            }
            AddLocationInfo(viewModel, location);
            return PartialView("_DeliOnTimePanel", viewModel);
        }

        public ActionResult UpsellPanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            _webDashBoardDto = _dashBoardService.GetPerformancePanel(CompanyId, location, ((int)ApplicationType).ToString());
            UpsellPanelViewModel upsellPanelViewModel = new UpsellPanelViewModel();
            //todo: should use auto-mapper:

            if (_webDashBoardDto.PerformanceMetricsDeli != null)
            {
                upsellPanelViewModel.Upsell = _webDashBoardDto.PerformanceMetricsDeli.FirstOrDefault().Upsell;
                upsellPanelViewModel.Total = _webDashBoardDto.PerformanceMetricsDeli.FirstOrDefault().DailyVolume;
            }
            else
            {
                upsellPanelViewModel.Upsell = _webDashBoardDto.PerformanceMetrics.FirstOrDefault().Upsell;
                upsellPanelViewModel.Total = _webDashBoardDto.PerformanceMetrics.FirstOrDefault().DailyVolume;
            }
            AddLocationInfo(upsellPanelViewModel, location);
            return PartialView("_UpsellPanel", upsellPanelViewModel);
        }

        public ActionResult TotalSalesPanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            TotalSalesDto totalSalesDto = _dashBoardService.GetTotalSales(CompanyId, location);
            TotalSalesViewModel viewModel = Mapper.Map<TotalSalesDto, TotalSalesViewModel>(totalSalesDto);
            AddLocationInfo(viewModel, location);
            return PartialView("_TotalSalesPanel", viewModel);
        }

        public ActionResult LaborPercentagePanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            LaborPercentageDto laborPercentageDto = _dashBoardService.GetLaborPercentage(CompanyId, location);
            LaborPercentageViewModel viewModel = Mapper.Map<LaborPercentageDto, LaborPercentageViewModel>(laborPercentageDto);
            AddLocationInfo(viewModel, location);
            return PartialView("_LaborPercentagePanel", viewModel);
        }

        public ActionResult LossPreventionPanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            LossPreventionDto result = _dashBoardService.GetLossPrevention(CompanyId, location);
            LossPreventionViewModel lossPreventionPanelViewModel = Mapper.Map<LossPreventionDto, LossPreventionViewModel>(result);
            AddLocationInfo(lossPreventionPanelViewModel, location);
            return PartialView("_LossPreventionPanel", lossPreventionPanelViewModel);
        }

        public ActionResult OrderPerformancePanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            OrderPerformanceDto result = _dashBoardService.GetOrderPerformance(CompanyId, location);
            OrderPerformanceViewModel orderPerformanceViewModel = Mapper.Map<OrderPerformanceDto, OrderPerformanceViewModel>(result);
            AddLocationInfo(orderPerformanceViewModel, location);
            return PartialView("_OrderPerformancePanel", orderPerformanceViewModel);
        }

        public ActionResult TransactionCountPanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            TransactionCountDto result = _dashBoardService.GetTransactionCount(CompanyId, location, ((int)ApplicationType).ToString());
            TransactionCountPanelViewModel transactionCountPanelViewModel = new TransactionCountPanelViewModel();
            //todo: should use auto-mapper:
            transactionCountPanelViewModel.TransactionCount = result.TransactionCount;
            transactionCountPanelViewModel.TransactionCountLastWeek = result.TransactionCountLastWeek;
            AddLocationInfo(transactionCountPanelViewModel, location);
            return PartialView("_TransactionCountPanel", transactionCountPanelViewModel);
        }

        public ActionResult RecentReportsPanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            RecentReportsDto result = _dashBoardService.GetRecentReports(location.CompanyId, Session["UserId"].ToString());
            RecentReportsPanelViewModel recentReportsPanelViewModel = new RecentReportsPanelViewModel();
            //todo: should use auto-mapper:
            recentReportsPanelViewModel.RecentReports = result.RecentReports;
            AddLocationInfo(recentReportsPanelViewModel, location);
            return PartialView("_RecentReportsPanel", recentReportsPanelViewModel);
        }

        public ActionResult FullfillmentPanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            FullfillmentDto fullfillmentDto = _dashBoardService.GetFullfillmentPanel(CompanyId, location, ((int)ApplicationType).ToString());
            FullfillmentViewModel fullfillmentPanelViewModel = new FullfillmentViewModel();
            //todo: should use auto-mapper:
            fullfillmentPanelViewModel.AverageFullfillmentTime = fullfillmentDto.AverageFullfillmentTime;                   
            AddLocationInfo(fullfillmentPanelViewModel, location);
            fullfillmentPanelViewModel.TransactionCount = fullfillmentDto.TransactionCount;                 
            return PartialView("_FullfillmentPanel", fullfillmentPanelViewModel);
        }

        public ActionResult DriveThruAverageQueueTime(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            DriveThruAverageQueueTimeDto driveThruAverageQueueTimeDto = _dashBoardService.DriveThruAverageQueueTime(CompanyId, location);
            DriveThruAverageQueueTimeViewModel driveThruAverageQueueTimeViewModel =  Mapper.Map<DriveThruAverageQueueTimeViewModel>(driveThruAverageQueueTimeDto);
            AddLocationInfo(driveThruAverageQueueTimeViewModel, location);
            return PartialView("_DriveThruAverageQueueTimePanel", driveThruAverageQueueTimeViewModel);
        }

        public ActionResult AverageTransactionTime(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);
            AvgTransactionTimeDto avgTransactionTimeDto = _dashBoardService.GetAvgTransactionTime(CompanyId, location);
            AvgTransactionTimePanelViewModel avgTransactionTimePanelViewModel = new AvgTransactionTimePanelViewModel();
            //todo: should use auto-mapper:
            avgTransactionTimePanelViewModel.AverageTime = avgTransactionTimeDto.AverageTime;
            avgTransactionTimePanelViewModel.TransactionCount = avgTransactionTimeDto.TransactionCount;
            return PartialView("_AvgTransactionTimePanel", avgTransactionTimePanelViewModel);
        }

        public ActionResult LogBookPanel(string locationId, string panelId)
        {
            if (string.IsNullOrEmpty(locationId))
            {
                locationId = Locations.LocationId;
            }

            SettingsDto settingsDto = _dashBoardService.GetLogbookSettings(panelId, UserId);

            IEnumerable<LogbookDto> logbookDtos = _dashBoardService.GetLogbook(CompanyId, Guid.Parse(locationId), settingsDto?.SettingValue);
            LogbookViewModels logbookViewModels = new LogbookViewModels
            {
                Logbooks = Mapper.Map<IEnumerable<LogbookViewModel>>(logbookDtos)
            };

            return PartialView("_LogbookPanel", logbookViewModels);
        }

        public ActionResult TopSellersPanel(string locationId, string panelId)
        {
            if (string.IsNullOrEmpty(locationId))
            {
                locationId = Locations.LocationId;
            }

            SettingsDto settingsDto = _dashBoardService.GetTopSellersSettings(panelId, UserId);

            IEnumerable<TopSellersDto> topSellersDtos = _dashBoardService.GetTopSellers(CompanyId, Guid.Parse(locationId), settingsDto?.SettingValue);
            TopSellersViewModels topSellersViewModels = new TopSellersViewModels
            {
                TopSellers = Mapper.Map<IEnumerable<TopSellersViewModel>>(topSellersDtos)
            };

            topSellersViewModels.HasCurrentRows = topSellersViewModels.TopSellers.Where(m => m.IsCurrentDay == true).Any();

            return PartialView("_TopSellersPanel", topSellersViewModels);
        }

        public ActionResult SalesByHourPanel(string locationId, string panelId)
        {
            if (string.IsNullOrEmpty(locationId))
            {
                locationId = Locations.LocationId;
            }

            SettingsDto settingsDto = _dashBoardService.GetSalesByHourSettings(panelId, UserId);

            IEnumerable<SalesByHourDto> salesByHourDtos = _dashBoardService.GetSalesByHour(CompanyId, Guid.Parse(locationId), settingsDto?.SettingValue);
            SalesByHourViewModels salesByHourViewModels = new SalesByHourViewModels
            {
                SalesByHour = Mapper.Map<IEnumerable<SalesByHourViewModel>>(salesByHourDtos)
            };


            return PartialView("_SalesByHourPanel", salesByHourViewModels);
        }
        public ActionResult SalesByHoursOfOperation(string locationId, string panelId)
        {
            if (string.IsNullOrEmpty(locationId))
            {
                locationId = Locations.LocationId;
            }
            
            IEnumerable<SalesByHoursOfOperationDto> salesByHourDtos = _dashBoardService.GetSalesByHoursOfOperation(CompanyId, Guid.Parse(locationId));
            SalesByHoursOfOperationViewModels salesByHourViewModels = new SalesByHoursOfOperationViewModels();
            List<SalesByHoursOfOperationViewModel>  salesByHoursOfOperation = new List<SalesByHoursOfOperationViewModel>();
            foreach (SalesByHoursOfOperationDto temp in salesByHourDtos)
            {
                SalesByHoursOfOperationViewModel model = new SalesByHoursOfOperationViewModel();
                model.OrderHour = temp.OrderHour;
                model.Sales = temp.Sales;
                model.NumberOfSales = temp.NumberOfSales;

                salesByHoursOfOperation.Add(model);
            }

            salesByHourViewModels.SalesByHoursOfOperation = salesByHoursOfOperation;

            return PartialView("_SalesByHoursOfOperation", salesByHourViewModels);
        }

        public ActionResult OvertimePanel(string locationId)
        {
            if (string.IsNullOrEmpty(locationId))
            {
                locationId = Locations.LocationId;
            }

            Common.API.Locations location = GetLocation(locationId);

            OvertimePanelDTO overtimeDto = _dashBoardService.GetOvertimePanel(CompanyId, location);

            OvertimeViewModel overtimeViewModel = new OvertimeViewModel()
            {
                IsDailyOvertime = overtimeDto.IsDailyOvertime,
                CurrentOvertimeHours = overtimeDto.CurrentOvertimeHours,
                PreviousOvertimeHours = overtimeDto.PreviousOvertimeHours
            };

            return PartialView("_OvertimePanel", overtimeViewModel);
        }

        public ActionResult TotalSalesByStationPanel(string locationId)
        {
            Common.API.Locations location = GetLocation(locationId);

            IEnumerable<TotalSalesByStationDto> totalSalesByStationDtos = _dashBoardService.GetTotalSalesByStation(CompanyId, location);
            TotalSalesByStationViewModels totalSalesByStationViewModels = new TotalSalesByStationViewModels();
            List<TotalSalesByStationViewModel> totalSalesByStation = new List<TotalSalesByStationViewModel>();
            foreach (TotalSalesByStationDto temp in totalSalesByStationDtos)
            {
                TotalSalesByStationViewModel model = new TotalSalesByStationViewModel();
                model.StationId = temp.StationId;
                model.TotalSales = temp.TotalSales;
                model.TotalTransactions = temp.TotalTransactions;

                totalSalesByStation.Add(model);
            }

            totalSalesByStationViewModels.TotalSalesByStation = totalSalesByStation;

            return PartialView("_TotalSalesByStationPanel", totalSalesByStationViewModels);
        }

        public ActionResult ShowReport()
        {
            JsonResult jsonResult = null;
            try
            {
                string json;
                using (var reader = new StreamReader(Request.InputStream))
                {
                    json = reader.ReadToEnd();
                }
                JObject o = JObject.Parse(json);
                ReportSettings settings = Common.API.Reports.GetLastRunSettings(CurrentCompany.CompanyId, CurrentUser.UserId, o["reportName"].ToString(),CurrentLocation.LocationIdentifier);
                if (settings != null)
                {
                    Session["ReportSettings"] = settings;
                    jsonResult = Json(new { message = "success", reportsLocation = "../Reporting/ViewReport.aspx" });
                }
                else
                {
                    jsonResult = Json(new { message = "error" });
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest, "{ message: 'Error viewing Report!' }");
            }
            return jsonResult;
            
        }

        public ActionResult ShowLossPreventionReport()
        {
            JsonResult jsonResult = null;
            try
            {
                string json;
                using (var reader = new StreamReader(Request.InputStream))
                {
                    json = reader.ReadToEnd();
                }
                JObject o = JObject.Parse(json);
                //ReportSettings settings = Common.API.Reports.GetLastRunSettings(CurrentCompany.CompanyId, CurrentUser.UserId, o["reportName"].ToString(), CurrentLocation.LocationIdentifier);

                Common.API.Locations location = GetLocation(o["locationId"].ToString());


                ReportSettings settings = new ReportSettings();
                settings.Location = location.LocationIdentifier;
                settings.ReportName = o["reportName"].ToString();
                settings.StartDate = DateTime.Now.ToShortDateString();
                settings.StartTime = "00:00:00";
                settings.EndDate = DateTime.Now.ToShortDateString();
                settings.EndTime = "23:59:59.997";
                settings.CompanyIdentifier = CurrentCompany.CompanyIdentifier;
                settings.Format = "Text";
                settings.Details = "false";
                settings.ReportParamLocation = location.Name;

                Session["ReportSettings"] = settings;
                jsonResult = Json(new { message = "success", reportsLocation = "../Reporting/ViewReport.aspx" });

            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest, "{ message: 'Error viewing Report!' }");
            }
            return jsonResult;

        }

        public ActionResult SavePanelPositions()
        {
            JsonResult jsonResult = Json(new { message = "success" });
            try
            {
                string json;
                using (var reader = new StreamReader(Request.InputStream))
                {
                    json = reader.ReadToEnd();
                }
                _dashBoardService.SaveDashboardSettings(CompanyId, UserId, json);
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(ex);
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest, "{ message: 'Error saving panel positions!' }");
            }
            return jsonResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SaveSettings(DashboardViewModel dashboardViewModel)
        {
            if (dashboardViewModel.CustomSettingsViewModels != null )
            {
                dashboardViewModel.CustomSettingsViewModels.SettingsViewModels.ForEach(x =>
                {
                    SettingsDto settingsDto = Mapper.Map<SettingsViewModel, SettingsDto>(x);
                    settingsDto.UserId = Guid.Parse(CurrentUser.UserId);
                    ModifiedSettingsDto modifiedSettingsDto = Mapper.Map<SettingsViewModel, ModifiedSettingsDto>(x);
                    _dashBoardService.UpdatePanelSettings(settingsDto, modifiedSettingsDto);
                });
            }
          
            JsonResult jsonResult = Json(new { message = "success" });
            return jsonResult;
        }

        protected override Permissions RequiredPermissionForView { get; }
        protected override void SetControlsForPageRights(PermissionRights rights)
        {
        }
    }
}