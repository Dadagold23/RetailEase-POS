using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Customers;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Controller to get customers for user
    /// </summary>
    public class CustomersController : BaseController
    {
        /// <summary>
        /// Get a list of available customers for current user
        /// </summary>
        public IHttpActionResult GetCustomers()
        {
            try
            {
                Users user = GetUser();

                if (user != null)
                {
                    Customers customers = new Customers();
                    PermissionRights permissionRights = GetPermission(Permissions.CustomerMaintenance_Access);
                    CustomersArray customersArray = customers.GetCustomers(user, permissionRights);
                    return Ok(customersArray);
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