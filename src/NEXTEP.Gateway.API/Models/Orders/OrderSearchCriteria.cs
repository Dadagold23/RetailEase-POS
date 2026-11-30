using System;

namespace NEXTEP.Gateway.API.Models.Orders
{
    /// <summary>
    /// Search criteria for the orders
    /// </summary>
    public class OrderSearchCriteria
    {
        /// <summary>
        /// Company Identifier of the orders
        /// </summary>
        public string CompanyIdentifier { get; set; }
        /// <summary>
        /// Location of the orders
        /// </summary>
        public string LocationIdentifier { get; set; }
        /// <summary>
        /// Start date of the order
        /// </summary>
        public DateTime StartDate { get; set; }
        /// <summary>
        /// End date of the order
        /// </summary>
        public DateTime EndDate { get; set; }
        /// <summary>
        /// Search criteria to use for the orders - only used when SearchBy = 1. When set to 1 the dates are not used.
        /// </summary>
        public string SearchFor { get; set; }
        /// <summary>
        /// 1 = search by LocationOrderId, otherwise search by dates
        /// </summary>
        public int SearchBy { get; set; }
    }
}