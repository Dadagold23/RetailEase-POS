using System.Collections.Generic;
using AutoMapper;
using NEXTEP.Gateway.Areas.DashBoard.Enums;
using NEXTEP.Gateway.Areas.DashBoard.Models;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;
using System;

namespace NEXTEP.Gateway
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<WebDashboardDto, ControlPanelViewModel>()
                .ForMember(dest => dest.DevicesStatusViewModels, opt => opt.MapFrom(src => src.DevicesStatus))
                .ForMember(dest => dest.PerformanceMetrics, opt => opt.MapFrom(src => src.PerformanceMetrics))
                .AfterMap((dto, model) => model.SetDeviceDisplays())
                .AfterMap((dto, model) => model.SetLocationState());

            CreateMap<DeviceStatus, DeviceStatusViewModel>();
            CreateMap<Performance, PerformancePanelKioskViewModel>();
            CreateMap<PerformanceDeli, PerformancePanelDeliViewModel>()
                .ForMember(dest => dest.OnTimePercentage, opt => opt.MapFrom(src => src.OnTimePercentage / 100)); // seems to be stored in the database as 78 rather than .78 for 78 percent
            CreateMap<DriveThruAverageQueueTimeDto, DriveThruAverageQueueTimeViewModel>();
            CreateMap<TotalSalesDto, TotalSalesViewModel>();
            CreateMap<LaborPercentageDto, LaborPercentageViewModel>();
            CreateMap<OrderPerformanceDto, OrderPerformanceViewModel>()
                .ForMember(dest => dest.AverageFulfillmentTime, opt => opt.MapFrom(src => new TimeSpan(0, 0, Convert.ToInt32(src.AverageFulfillmentTime))))
                .ForMember(dest => dest.AverageFulfillmentTime7, opt => opt.MapFrom(src => new TimeSpan(0, 0, Convert.ToInt32(src.AverageFulfillmentTime7))))
                .ForMember(dest => dest.AverageTransactionTime, opt => opt.MapFrom(src => new TimeSpan(0, 0, Convert.ToInt32(src.AverageTransactionTime))))
                .ForMember(dest => dest.AverageTransactionTime7, opt => opt.MapFrom(src => new TimeSpan(0, 0, Convert.ToInt32(src.AverageTransactionTime7))));
            CreateMap<LossPreventionDto, LossPreventionViewModel>()
                .ForMember(dest => dest.DrawerShortPercent, opt => opt.MapFrom(src => src.TotalSales != 0 ? src.DrawerShortAmount / src.TotalSales : 0))
                .ForMember(dest => dest.CancelledOrdersPercent, opt => opt.MapFrom(src => src.TotalSales != 0 ? src.CancelledOrdersAmount / src.TotalSales : 0))
                .ForMember(dest => dest.VoidedOrdersAmount, opt => opt.MapFrom(src => Math.Abs(src.VoidedOrdersAmount)))
                .ForMember(dest => dest.VoidedOrdersPercent, opt => opt.MapFrom(src => Math.Abs(src.TotalSales != 0 ? src.VoidedOrdersAmount / src.TotalSales : 0)))
                .ForMember(dest => dest.DiscountedOrdersPercent, opt => opt.MapFrom(src => src.TotalSales != 0 ? src.DiscountedOrdersAmount / src.TotalSales : 0))
                .ForMember(dest => dest.AbandonedOrderPercent, opt => opt.MapFrom(src => src.TotalSales != 0 ? src.AbandonedOrderAmount / src.TotalSales : 0));
            CreateMap<LogbookDto, LogbookViewModel>();
            CreateMap<SettingsDto, SettingsViewModel>()
                .ForMember(dest => dest.PanelType, opt => opt.MapFrom(src => (PanelTypes)src.PanelType));
            CreateMap<SettingsViewModel, SettingsDto>()
               .ForMember(dest => dest.PanelType, opt => opt.MapFrom(src => (PanelTypes)src.PanelType));
            CreateMap<SettingsViewModel, ModifiedSettingsDto>();
            CreateMap<TopSellersDto, TopSellersViewModel>();
            CreateMap<SalesByHourDto, SalesByHourViewModel>();
        }
    }
}