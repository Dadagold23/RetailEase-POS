using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Orders;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Web.Http;
using System.Xml.Linq;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Voids an Order
    /// </summary>
    public class VoidOrderController : BaseController
    {
        /// <summary>
        /// Voids an Order
        /// </summary>
        /// <param name="companyIdentifier"></param>
        /// <param name="locationIdentifier"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public IHttpActionResult PostVoidOrder(string companyIdentifier, string locationIdentifier, string orderId)
        {
            try
            {
                if (!IsAuthorized(companyIdentifier, locationIdentifier, Permissions.VoidOrder_Access, true))
                {
                    return Unauthorized();
                }

                string requestUsername = string.Empty;
                ClaimsPrincipal principal = (ClaimsPrincipal)Thread.CurrentPrincipal;
                Claim userClaim = principal.Claims.Where(x => x.Type == ClaimTypes.UserData).FirstOrDefault();

                if (userClaim != null)
                {
                    requestUsername = userClaim.Value;
                }

                // retrieve user placing request
                Users requestUser = new Users(requestUsername);

                if (requestUser == null)
                {
                    return BadRequest("Unable to void order");
                }

                Orders orders = new Orders();
                
                Company company = new Company(companyIdentifier, true);
                OrderManagement om = new OrderManagement(company.CompanyId, orderId);

                OrderRemoteVoidStatus orderRemoteVoidStatus = new OrderRemoteVoidStatus();
                if (!orderRemoteVoidStatus.IsRemoteVoidable(om, Properties.Settings.Default.RemoteVoidMaxOrderAge, DateTime.Now))
                {
                    return BadRequest("Unable to void order");
                }

                // submit remote void order command
                Common.API.Locations loc = Common.API.Locations.GetLocation(company.CompanyId, locationIdentifier);

                XDocument commandDoc = new XDocument();
                XElement rootelement = new XElement("REMOTEVOIDORDER");
                rootelement.SetAttributeValue("orderid", om.LocationOrderId);
                rootelement.SetAttributeValue("ordernum", om.OrderNumber);
                rootelement.SetAttributeValue("source", "MMA-API");
                rootelement.SetAttributeValue("totalamount", om.Total);
                rootelement.SetAttributeValue("email", requestUser.UserName);
                rootelement.SetAttributeValue("name", (requestUser.FirstName ?? string.Empty) + " " + (requestUser.LastName ?? string.Empty));
                rootelement.SetAttributeValue("apiremotevoidorderflag", true);
                commandDoc.Add(rootelement);

                // send remote void order command
                bool commandResponse = Common.Utilities.LicensingUtility.SendCommand(loc, "REMOTEVOIDORDER", commandDoc.ToString());

                if (!commandResponse)
                {
                    return BadRequest("Unable to void order");
                }
                else
                {
                    return Ok($"Void Order Command Submitted for Order ID {orderId}");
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