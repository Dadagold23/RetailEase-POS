using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Orders;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Controller to process order messages.
    /// </summary>
    public class OrderDetailController : BaseController
    {
        /// <summary>
        /// Get details of an individual order.
        /// </summary>
        /// <param name="companyIdentifier">Three character code indicating the company.</param>
        /// <param name="orderId">The GUID of the order.</param>
        /// <returns></returns>
        public IHttpActionResult GetOrderDetail(string companyIdentifier, string orderId)
        {
            try
            {
                if (IsAuthorized(Permissions.OrderManagement_Access, false))
                {
                    Orders orders = new Orders();
                    OrderDetail orderDetail = orders.GetOrderDetail(companyIdentifier, orderId);
                    if (ApprovedLocationIdentifiers(companyIdentifier).Contains(orderDetail.LocationIdentifier))
                    {
                        return Ok(orderDetail);
                    }
                }

                return Unauthorized();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return InternalServerError();
            }           
        }
    }
}