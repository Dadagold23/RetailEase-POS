using NEXTEP.Gateway.API.Models.Customers;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.API.Interfaces
{
    interface ICustomers
    {
        CustomersArray GetCustomers(Users user, PermissionRights permissionRights);
    }
}