using NEXTEP.Gateway.API.Models.Dashboard;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Licensing.SoftwareLicensing;
using NEXTEP.Gateway.Common.Repository;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;
using System;
using System.Linq;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class to retrieve performance data.
    /// </summary>
    public class Performance
    {
        /// <summary>
        /// Retrieve performance by companyIdentifier and locationIdentifier
        /// </summary>
        /// <param name="companyIdentifier"></param>
        /// <param name="locationIdentifier"></param>
        /// <returns>PerformanceData object</returns>
        public PerformanceData Get(string companyIdentifier, string locationIdentifier)
        {
            PerformanceData performanceData = new PerformanceData();
            try
            {
                DashboardRepository repository = new DashboardRepository();
                Company company = new Company(companyIdentifier, true);
                Common.API.Locations location = new Common.API.Locations(locationIdentifier, company.CompanyId);
                ApplicationType appType = ApplicationType.KioskAndOnlineOrdering;
                WebDashboardDto dashboardDto = repository.GetPerformancePanel(company.CompanyId, location, ((int)appType).ToString());
                TransactionCountDto transactionCountDto = repository.GetTransactionCount(company.CompanyId, location, ((int)appType).ToString());

                if (dashboardDto.PerformanceMetricsDeli != null)
                {
                    performanceData.Upsell = dashboardDto.PerformanceMetricsDeli.FirstOrDefault().Upsell;
                    performanceData.TotalSales = dashboardDto.PerformanceMetricsDeli.FirstOrDefault().DailyVolume;
                    performanceData.AverageOrderSize = dashboardDto.PerformanceMetricsDeli.FirstOrDefault().AverageCheckSize;
                    performanceData.AverageOrderTime = dashboardDto.PerformanceMetricsDeli.FirstOrDefault().AverageTransactionTime;
                }
                else
                {
                    performanceData.Upsell = dashboardDto.PerformanceMetrics.FirstOrDefault().Upsell;
                    performanceData.TotalSales = dashboardDto.PerformanceMetrics.FirstOrDefault().DailyVolume;
                    performanceData.AverageOrderSize = dashboardDto.PerformanceMetrics.FirstOrDefault().AverageCheckSize;
                    performanceData.AverageOrderTime = dashboardDto.PerformanceMetrics.FirstOrDefault().AverageTransactionTime;
                }
                performanceData.OrderCount = transactionCountDto.TransactionCount;
                performanceData.OrderCountLastWeek = transactionCountDto.TransactionCountLastWeek;

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return performanceData;
        }
    }
}