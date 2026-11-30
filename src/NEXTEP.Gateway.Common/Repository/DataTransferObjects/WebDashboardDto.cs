using System;
using System.Collections.Generic;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Common.Repository.DataTransferObjects
{
    public class DeviceStatus
    {
        public string Device { get; set; }
        public string StatusType { get; set; }
        public string Status { get; set; }
        public string PreferredStatus { get; set; }
        public string Temperature { get; set; }
        public string TemperatureTime { get; set; }
        public string AzureMyNextepStatus { get; set; }
        public string AzureLicensingStatus { get; set; }
        public string AzurePublic1Status { get; set; }
        public string AzurePublic2Status { get; set; }
        public string ActiveTm { get; set; }
        public string PrimaryTm { get; set; }
        public string SortValue { get; set; }
        public bool DeviceNeedsAttention { get; set; }
        public bool DeviceHasNotes { get; set; }
    }

   public class Performance
    {
        public DateTime? Lastactivitydate { get; set; }
        public Decimal Upsell { get; set; }
        public Decimal DailyVolume { get; set; }
        public int Transactions { get; set; }
        public Decimal AverageCheckSize { get; set; }
        public Decimal AverageTransactionSize { get; set; }
        public int AverageTransactionTime { get; set; }
        public int AverageFulfillmentTime { get; set; }
        public int OnTimePercentage { get; set; }

    }

    public class PerformanceDeli
    {
        public DateTime? Lastactivitydate { get; set; }
        public Decimal Upsell { get; set; }
        public Decimal DailyVolume { get; set; }
        public int Transactions{ get; set; }
        public int CounterOrders { get; set; }
        public int KioskOrders { get; set; }
        public int OnlineOrders { get; set; }
        public decimal AverageCheckSize { get; set; }
        public decimal AverageTransactionSize { get; set; }
        public int AverageTransactionTime { get; set; }
        public int AverageFullfillmentTime { get; set; }
        public decimal OnTimePercentage { get; set; }

    }

    public class WebDashboardDto
    {
        public string CompanyId { get; set; }
        public Locations Locations { get; set; }
        public bool HasAlcohol { get; set; }
        public IEnumerable<Performance> PerformanceMetrics { get; set; }
        public IEnumerable<PerformanceDeli> PerformanceMetricsDeli { get; set; }
        public IEnumerable<DeviceStatus> DevicesStatus { get; set; }
        public int SystemLoad { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public bool AlcoholEnabled { get; set; }
        //public object TransactionCountDto { get; set; }
        public bool LocationHasNotes { get; set; }
    }

    public class TransactionCountDto
    {
        public TransactionCountDto()
        {
            this.TransactionCount = 0;
            this.TransactionCountLastWeek = 0;
        }

        public TransactionCountDto(int transactionCount, int transactionCountLastWeek)
        {
            this.TransactionCount = transactionCount;
            this.TransactionCountLastWeek = transactionCountLastWeek;
        }

        public int TransactionCount { get; set; }
        public int TransactionCountLastWeek { get; set; }
    }

    public class RecentReportsDto
    {
        public RecentReportsDto()
        {
            this.RecentReports = new List<string>();
        }

        public RecentReportsDto(List<String> recentReports)
        {
            this.RecentReports = recentReports;
        }

        public List<string> RecentReports { get; set; }
    }

    public class TotalSalesDto
    {
        public TotalSalesDto()
        {
            this.TotalSales = 0;
            this.TransactionCount = 0;
        }
        public TotalSalesDto(decimal totalSales, int transactionCount)
        {
            this.TotalSales = totalSales;
            this.TransactionCount = transactionCount;
        }

        public decimal TotalSales { get; set; }
        public int TransactionCount { get; set; }
    }

    public class TotalSalesByStationDto
    {
        public string StationId { get; set; }
        public decimal? TotalSales { get; set; }
        public int? TotalTransactions { get; set; }
    }

    public class LaborPercentageDto
    {
        public LaborPercentageDto()
        {
            this.LaborPercentage = 0;
            this.LaborCost = 0;
            this.TotalSales = 0;
        }
        public LaborPercentageDto(double? laborPercentage, decimal LaborCost, decimal TotalSales)
        {
            this.LaborPercentage = laborPercentage;
            this.LaborCost = LaborCost;
            this.TotalSales = TotalSales;
        }

        public double? LaborPercentage { get; set; }
        public decimal LaborCost { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class LossPreventionDto
    {
        public LossPreventionDto()
        {
            this.TotalSales = 0;
            this.DrawerShortAmount = 0;
            this.CancelledOrdersAmount = 0;            
            this.DiscountedOrdersAmount = 0;
            this.VoidedOrdersAmount = 0;
            this.AbandonedOrderAmount = 0;
            this.NoSaleCount = 0;
        }
        public LossPreventionDto(decimal totalSales, decimal drawerShortAmount, decimal cancelledOrdersAmount, decimal discountedOrdersAmount, decimal voidedOrdersAmount, decimal abandonedOrderAmount, int noSaleCount)
        {
            this.TotalSales = totalSales;
            this.DrawerShortAmount = drawerShortAmount;
            this.CancelledOrdersAmount = cancelledOrdersAmount;
            this.DiscountedOrdersAmount = discountedOrdersAmount;
            this.VoidedOrdersAmount = voidedOrdersAmount;
            this.AbandonedOrderAmount = abandonedOrderAmount;
            this.NoSaleCount = noSaleCount;
        }

        public decimal TotalSales { get; set; }
        public decimal DrawerShortAmount { get; set; }
        public decimal CancelledOrdersAmount { get; set; }
        public decimal VoidedOrdersAmount { get; set; }
        public decimal DiscountedOrdersAmount { get; set; }
        public decimal AbandonedOrderAmount { get; set; }
        public int NoSaleCount { get; set; }

    }

    public class OrderPerformanceDto
    {
        public DateTime LastActivityDate { get; set; }
        public int Transactions { get; set; }
        public int AverageTransactionTime { get; set; }
        public int AverageFulfillmentTime { get; set; }
        public decimal OnTimePercentage { get; set; }
        public DateTime LastActivityDate7 { get; set; }
        public int Transactions7 { get; set; }
        public int AverageTransactionTime7 { get; set; }
        public int AverageFulfillmentTime7 { get; set; }
        public decimal OnTimePercentage7 { get; set; }

    }

    public class FullfillmentDto
    {
        public TimeSpan AverageFullfillmentTime { get; set;}
        public int TransactionCount { get; set; }
    }

    public class AvgTransactionTimeDto
    {
        public TimeSpan AverageTime { get; set; }
        public int TransactionCount { get; set; }
    }

    public class UsersDashboardPanelDto
    {
        public int UsersDashboardPanelID { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public int Column { get; set; }
        public int Position { get; set; }
        public bool IsDefault { get; set; }
    }

    public class OvertimePanelDTO
    {
        public bool IsDailyOvertime { get; set; }
        public double CurrentOvertimeHours { get; set; }
        public double PreviousOvertimeHours { get; set; }
    }

    public class TopSellersDto
    {
        public string ItemText { get; set; }
        public int ItemQuantity { get; set; }        
        public decimal ItemRevenue { get; set; }
        public int IsCurrentDay { get; set; }
    }

    public class SalesByHourDto
    {
        public string OrdersHour { get; set; }        
        public decimal? OrdersTotalToday { get; set; }
        public decimal? OrdersTotalLastWeek { get; set; }
    }

    public class SalesByHoursOfOperationDto
    {
        public string OrderHour { get; set; }
        public decimal? Sales { get; set; }
        public decimal? NumberOfSales { get; set; }
    }

    public class UsersDashboardLayout
    {
        public List<UsersDashboardPanelDto> Layout { get; set; }
    }
}
