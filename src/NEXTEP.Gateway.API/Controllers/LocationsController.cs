using NEXTEP.Gateway.API.Models.Locations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Controller to get locations for user
    /// </summary>
    public class LocationsController : BaseController
    {
        /// <summary>
        /// Get a list of available locations for current user and customer code
        /// </summary>
        /// <param name="customerIdentifier">Three character code indicating the company.</param>
        public IHttpActionResult GetLocations(string customerIdentifier)
        {
            try
            {
                Users user = GetUser();

                if (user != null)
                {
                    Business.Locations locations = new Business.Locations();
                    var permissionRight = GetPermission(Permissions.CustomerMaintenance_Access);
                    LocationsArray locationsArray = locations.GetLocations(customerIdentifier, user, permissionRight);
                    return Ok(locationsArray);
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