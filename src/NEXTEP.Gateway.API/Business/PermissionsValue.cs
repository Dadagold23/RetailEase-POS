namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class used to populate permission claims on JWT.
    /// </summary>
    public class PermissionsValue
    {
        /// <summary>
        /// The type of permission, value is from NEXTEP.Gateway.Common.Enumerations.Permissions.
        /// </summary>
        public int PermissionType { get; set; }
        /// <summary>
        /// The rights of the permission, value is from NEXTEP.Gateway.Common.Enumerations.PermissionRights.
        /// </summary>
        public int PermissionRight { get; set; }
    }
}