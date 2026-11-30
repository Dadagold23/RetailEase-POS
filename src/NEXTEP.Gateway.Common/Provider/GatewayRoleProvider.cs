using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.Provider
{
    public class GatewayRoleProvider : RoleProvider
    {
        public override void AddUsersToRoles(string[] usernames, string[] roleNames)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// This property is not used because the gateway application does not have multiple applications.
        /// </summary>
        public override string ApplicationName
        {
            get
            {
                throw new Exception("The method or operation is not implemented.");
            }
            set
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }

        /// <summary>
        /// Creates a Role in the Roles table of the database.
        /// </summary>
        /// <param name="roleName">The name of the role to add.</param>
        public override void CreateRole(string roleName)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@Name", SqlDbType.Int);
                prm[0].Value = roleName;

                string sqlConnection = ConfigurationManager.ConnectionStrings["nexgateway"].ConnectionString;
                SqlHelper.ExecuteNonQuery(sqlConnection, CommandType.StoredProcedure, "RolesSave", prm);
            }
            catch
            {
                throw new Exception("Method CreateRole failed.");
            }
        }

        /// <summary>
        /// Deletes a Role from the Roles table within the database.
        /// </summary>
        /// <param name="roleName">The name of the role to delete.</param>
        /// <param name="throwOnPopulatedRole">This parameter is not used.</param>
        /// <returns></returns>
        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@Name", SqlDbType.Int);
                prm[0].Value = roleName;

                string sqlConnection = ConfigurationManager.ConnectionStrings["nexgateway"].ConnectionString;
                SqlHelper.ExecuteNonQuery(sqlConnection, CommandType.StoredProcedure, "RolesDelete", prm);
            }
            catch
            {
                throw new Exception("Method DeleteRole failed.");
            }
        }

        public override string[] FindUsersInRole(string roleName, string usernameToMatch)
        {
            throw new Exception("The method FindUsersInRole is not implemented.");
        }

        public override string[] GetAllRoles()
        {
            throw new Exception("The method GetAllRoles is not implemented.");
        }

        public override string[] GetRolesForUser(string username)
        {
            throw new Exception("The method GetRolesForUser is not implemented.");
        }

        public override string[] GetUsersInRole(string roleName)
        {
            throw new Exception("The method GetUsersInRole is not implemented.");
        }

        public override bool IsUserInRole(string username, string roleName)
        {
            //TODO: IsUserInRole
            throw new Exception("The method or operation is not implemented.");
        }

        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override bool RoleExists(string roleName)
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}
