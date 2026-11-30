using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Orders;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Controller to process order messages.
    /// </summary>
    public class OrderController : BaseController
    {
        /// <summary>
        /// Controller to return orders using OrderSearchCriteria.
        /// </summary>
        /// <param name="searchCriteria">Object used to search for orders.</param>
        /// <returns></returns>
        public IHttpActionResult GetOrderHistory([FromUri]OrderSearchCriteria searchCriteria)
        {
            try
            {
                if (string.IsNullOrEmpty(searchCriteria.LocationIdentifier))
                {
                    return BadRequest("Location Identifier is required.");
                }

                if(IsAuthorized(searchCriteria.CompanyIdentifier, searchCriteria.LocationIdentifier, Permissions.OrderManagement_Access, false))                
                {
                    Orders orders = new Orders();
                    List<OrderSummary> ordersList = orders.GetOrders(searchCriteria);
                    return Ok(ordersList);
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