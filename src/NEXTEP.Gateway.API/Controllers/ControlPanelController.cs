using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.ControlPanel;
using NEXTEP.Gateway.Common.API;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Controller for Control Panel Data
    /// </summary>
    public class ControlPanelController : BaseController
    {
        /// <summary>
        /// Get the control panel data
        /// </summary>
        /// <param name="companyIdentifier">Three character code indicating the company.</param>
        /// <param name="locationIdentifier">Eight character code indicating the location.</param>
        /// <returns>ControlPanelData</returns>
        public IHttpActionResult GetControlPanelData(string companyIdentifier, string locationIdentifier)
        {
            try
            {
                if (IsAuthorized(companyIdentifier, locationIdentifier, Common.Enumerations.Permissions.Dashboard_Access, false))
                {
                    ControlPanel controlPanel = new ControlPanel();
                    List<ControlPanelData> controlPanelDatas = controlPanel.Get(companyIdentifier, locationIdentifier);
                    return Ok(controlPanelDatas);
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