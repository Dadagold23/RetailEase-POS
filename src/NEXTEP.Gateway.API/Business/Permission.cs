using NEXTEP.Gateway.API.Interfaces;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.Provider;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Look up permissions.
    /// </summary>
    public class Permission : IPermission
    {
        /// <summary>
        /// Get permission rights for user.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="permission"></param>
        /// <returns>permission rights</returns>
        public PermissionRights Get(Users user, Permissions permission)
        {
            var provider = new NextepRoleProvider();
            return provider.GetRightsForPermission(user, permission);
        }
    }
}