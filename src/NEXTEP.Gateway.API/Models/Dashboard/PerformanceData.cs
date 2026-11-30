namespace NEXTEP.Gateway.API.Models.Dashboard
{
    /// <summary>
    /// Summary performance data
    /// </summary>
    public class PerformanceData
    {
        /// <summary>
        /// Upsell value
        /// </summary>
        public decimal Upsell { get; set; }
        /// <summary>
        /// Total sales for location
        /// </summary>
        public decimal TotalSales { get; set; }
        /// <summary>
        /// Average order size for location
        /// </summary>
        public decimal AverageOrderSize { get; set; }
        /// <summary>
        /// Average order time for location
        /// </summary>
        public decimal AverageOrderTime { get; set; }
        /// <summary>
        /// Order count for location
        /// </summary>
        public int OrderCount { get; set; }
        /// <summary>
        /// Order count for location for last week.
        /// </summary>
        public int OrderCountLastWeek { get; set; }
        /// <summary>
        /// Upsell percentage for location
        /// </summary>
        public decimal UpsellPerformance
        {
            get
            {
                decimal result = 0.0m;
                if (TotalSales > 0)
                {
                    result = Upsell / TotalSales;
                }
                return result;
            }

        }
    }
}