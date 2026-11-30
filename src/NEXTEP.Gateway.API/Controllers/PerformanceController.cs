using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Dashboard;
using NEXTEP.Gateway.Common.API;
using System;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Controller for Performance Data
    /// </summary>
    public class PerformanceController : BaseController
    {
        /// <summary>
        /// Get the performance data
        /// </summary>
        /// <param name="companyIdentifier">Three character code indicating the company.</param>
        /// <param name="locationIdentifier">Eight character code indicating the location.</param>
        public IHttpActionResult GetPerformanceData(string companyIdentifier, string locationIdentifier)
        {
            try
            {
                if(IsAuthorized(companyIdentifier, locationIdentifier, Common.Enumerations.Permissions.Dashboard_Access, false))
                {
                    Performance performance = new Performance();
                    PerformanceData performanceData = performance.Get(companyIdentifier, locationIdentifier);

                    return Ok(performanceData);
                }
                else
                {
                    return Unauthorized();
                }                
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return InternalServerError();
            }
        }
    }
}