using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.API.Interfaces
{
    /// <summary>
    /// Public interface for permission object
    /// </summary>
    public interface IPermission
    {
        /// <summary>
        /// Get permission rights for specific user
        /// </summary>
        /// <param name="user"></param>
        /// <param name="permission"></param>
        /// <returns>PermissionRights</returns>
        PermissionRights Get(Users user, Permissions permission);
    }
}