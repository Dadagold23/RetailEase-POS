using NEXTEP.Gateway.API.Interfaces;
using NEXTEP.Gateway.API.Models.Locations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System.Collections.Generic;
using System.Data;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class for locations
    /// </summary>
    public class Locations : ILocations
    {
        /// <summary>
        /// Gets an array of locations
        /// </summary>
        public LocationsArray GetLocations(string customerIdentifier, Users user, PermissionRights permissionRights)
        {
            LocationsArray locations = new LocationsArray();
            List<Location> locationList = new List<Location>();
            string customerId = Company.GetCompanyFromCompanyIdentifier(customerIdentifier).CompanyId;

            DataSet ds;
            if (permissionRights != PermissionRights.None)
            {
                ds = Common.API.Locations.GetAllLocations(customerId, false);
            }
            else
            {
                ds = UserLocations.GetAllActiveLocationsByUserByCompany(user.UserName, customerId);
            }

            Common.API.Locations currentLocation;
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                Location location = new Location();
                currentLocation = Common.API.Locations.GetLocation(dr["LocationId"].ToString());
                location.Code = currentLocation.LocationIdentifier;
                location.Name = currentLocation.Name;
                location.Address1 = currentLocation.AddressLine1;
                location.Address2 = currentLocation.AddressLine2;
                location.City = currentLocation.City;
                location.State = currentLocation.State;
                location.PostalCode = currentLocation.PostalCode;
                locationList.Add(location);
            }

            locations.Locations = locationList.ToArray();
            return locations;
        }
    }
}