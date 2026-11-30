using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.ControlPanel;
using NEXTEP.Gateway.Common.API;
using System;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Controller for Control Panel Data
    /// </summary>
    public class DeviceController : BaseController
    {
        /// <summary>-
        /// Update device state
        /// </summary>
        /// <param name="deviceStatusUpdate">Object used to update device status.</param>
        public IHttpActionResult ChangeDeviceState([FromBody]DeviceStatusUpdate deviceStatusUpdate)
        {
            try
            {
                ControlPanel controlPanel = new ControlPanel();

                if (IsAuthorized(deviceStatusUpdate.CompanyIdentifier, deviceStatusUpdate.LocationIdentifier, Common.Enumerations.Permissions.Dashboard_Access, true))
                {
                    controlPanel.ChangeDeviceState(deviceStatusUpdate, GetUser().UserId);
                    return Ok("Device status change submitted.");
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