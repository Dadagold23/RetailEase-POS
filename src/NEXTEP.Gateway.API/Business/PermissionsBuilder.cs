using NEXTEP.Gateway.API.Interfaces;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System.Collections.Generic;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Look up permissions needed by API.
    /// </summary>
    public class PermissionsBuilder
    {
        readonly IPermission _permission;

        private readonly List<Permissions> permissionsToLookup = new List<Permissions> {
            Permissions.CustomerMaintenance_Access,
            Permissions.OrderManagement_Access,
            Permissions.Dashboard_Access,
            Permissions.MenuManagement_EditPrice,
            Permissions.MenuManagement_EnableDisableItems,
            Permissions.MenuManagement_Access,
            Permissions.VoidOrder_Access
        };

        /// <summary>
        /// Helper class to build list of permissions used by NEXTEP.Gateway.API
        /// </summary>
        /// <param name="permission"></param>
        public PermissionsBuilder(IPermission permission)
        {
            _permission = permission;
        }

        /// <summary>
        /// Return list of permission values for the passed in user for the 
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public List<PermissionsValue> Get(Users user)
        {
            List<PermissionsValue> permissionValues = new List<PermissionsValue>();

            foreach (Permissions permissions in permissionsToLookup)
            {
                permissionValues.Add(new PermissionsValue { 
                    PermissionType = (int)permissions, 
                    PermissionRight = (int)_permission.Get(user, permissions) 
                });
            }

            return permissionValues;
        }
    }
}