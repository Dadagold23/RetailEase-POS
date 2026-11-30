using Newtonsoft.Json;
using NEXTEP.Gateway.API.Attributes;
using NEXTEP.Gateway.API.Business;
using NEXTEP.Gateway.API.Models.Locations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Web.Http;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Base Controller
    /// </summary>
    [RequireHttps]
    [ValidateAccessTokenWithMultiFactor]
    [Logging]
    public class BaseController : ApiController
    {
        /// <summary>
        /// Check rights for the user in the JWT against the permissionToCheck.
        /// </summary>
        /// <param name="permissionToCheck">Permission to check</param>
        /// <returns>PermissionRights</returns>
        protected PermissionRights GetPermission(Permissions permissionToCheck)
        {
            PermissionRights rights = PermissionRights.None;
            try
            {
                ClaimsPrincipal principal = (ClaimsPrincipal)Thread.CurrentPrincipal;
                List<Claim> permissionClaims = principal.Claims.Where(x => x.Type == "Permissions").ToList();

                foreach (Claim permissionClaim in permissionClaims)
                {
                    PermissionsValue value = JsonConvert.DeserializeObject<PermissionsValue>(permissionClaim.Value);
                    if (value.PermissionType == (int)permissionToCheck)
                    {
                        rights = (PermissionRights)value.PermissionRight;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            
            return rights;
        }

        /// <summary>
        /// return a list of approved location identifiers for the passed in companyIdentifier for the user
        /// in the claim.
        /// </summary>
        /// <param name="companyIdentifier"></param>
        /// <returns>List of LocationIdentifiers</returns>
        protected List<string> ApprovedLocationIdentifiers(string companyIdentifier)
        {
            List<string> authorizedLocationIdentifiers = new List<string>();
            Users user = GetUser();
            
            var permissionRight = GetPermission(Permissions.CustomerMaintenance_Access);
            Business.Locations locations = new Business.Locations();
            LocationsArray locationsArray = locations.GetLocations(companyIdentifier, user, permissionRight);

            foreach (Location location in locationsArray.Locations)
            {
                authorizedLocationIdentifiers.Add(location.Code);
            }
            return authorizedLocationIdentifiers;
        }

        /// <summary>
        /// Determine if user in claim is allowed to the passed in location, as well as if they are authorized to the permission.
        /// </summary>
        /// <param name="requiredPermissions"></param>
        /// <param name="fullRightsRequired"></param>
        /// <returns>bool indicating whether authorized</returns>
        protected bool IsAuthorized(Permissions requiredPermissions, bool fullRightsRequired)
        {
            bool authorized = false;

            try
            {
                PermissionRights permissionRights = GetPermission(requiredPermissions);
                if (fullRightsRequired)
                {
                    authorized = permissionRights == PermissionRights.Full;
                }
                else
                {
                    authorized = (permissionRights == PermissionRights.ReadOnly || permissionRights == PermissionRights.Full);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            
            return authorized;
        }

        /// <summary>
        /// Determine if user in claim is allowed to the passed in location, as well as if they are authorized to the permission.
        /// </summary>
        /// <param name="companyIdentifier"></param>
        /// <param name="locationIdentifier"></param>
        /// <param name="requiredPermissions"></param>
        /// <param name="fullRightsRequired"></param>
        /// <returns>bool indicating whether authorized</returns>
        protected bool IsAuthorized(string companyIdentifier, string locationIdentifier, Permissions requiredPermissions, bool fullRightsRequired)
        {
            bool authorized = false;
            try
            {
                if (ApprovedLocationIdentifiers(companyIdentifier).Contains(locationIdentifier))
                {
                    authorized = IsAuthorized(requiredPermissions, fullRightsRequired);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return authorized;
        }

        /// <summary>
        /// Get user from the Claim
        /// </summary>
        /// <returns>User derived from the user claim</returns>
        protected Users GetUser()
        {
            Users user = null;
            try
            {
                ClaimsPrincipal principal = (ClaimsPrincipal)Thread.CurrentPrincipal;
                Claim userClaim = principal.Claims.Where(x => x.Type == ClaimTypes.UserData).FirstOrDefault();
                if (userClaim != null)
                {
                    user = new Users(userClaim.Value);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return user;
        }
    }
}