using NEXTEP.Gateway.API.Models.Locations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.API.Interfaces
{
    interface ILocations
    {
        LocationsArray GetLocations(string customerIdentifier, Users user, PermissionRights permissionRights);
    }
}