//----------------------------------------------------------------------------
// Author: Christopher Brallier
// Created: January 6, 2007
// Description: Modified Role Provider to work with nexgateway database.
//----------------------------------------------------------------------------
using System;
using System.Web.Security;
using System.Web;
using System.Web.Configuration;
using System.Security.Principal;
using System.Security.Permissions;
using System.Globalization;
using System.Runtime.Serialization;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Text;
using System.Configuration.Provider;
using System.Configuration;
using System.Web.Hosting;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.Common.Enumerations;


namespace NEXTEP.Gateway.Common.Provider
{
    public class NextepRoleProvider : RoleProvider
    {
        
        public static NEXTEP.Gateway.Common.Provider.NextepRoleProvider Provider
        {
            get
            {
                return (NEXTEP.Gateway.Common.Provider.NextepRoleProvider)Roles.Provider;
            }
        }

        private string _AppName = "mynextep.net";

        public override void Initialize(string name, NameValueCollection config)
        {
            if (config == null)
                throw new ArgumentNullException("config");

            name = "NextepRoleProvider";

            base.Initialize(name, config);

        }

        public void SetSecurityProfileRightsForPermission(Guid securityProfileId, Permissions permission, PermissionRights rights)
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SecurityProfilePermission_Update", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p = new SqlParameter("@ReturnValue", SqlDbType.Int);
                p.Direction = ParameterDirection.ReturnValue;
                cmd.Parameters.Add(p);
                cmd.Parameters.Add(CreateInputParam("@SecurityProfileId", SqlDbType.UniqueIdentifier, securityProfileId));
                cmd.Parameters.Add(CreateInputParam("@PermissionId", SqlDbType.Int, (int)permission));
                cmd.Parameters.Add(CreateInputParam("@Rights", SqlDbType.Int, (int)rights));
                cmd.Parameters.Add(CreateInputParam("@LastChangedUserId", SqlDbType.UniqueIdentifier, NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId()));
                cmd.ExecuteNonQuery();
            }
            finally
            {
                con.Close();
            }
        }

        public PermissionRights GetSecurityProfileRightsForPermission(Guid securityProfileId, Permissions permission)
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();
            PermissionRights rights = PermissionRights.None;

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SecurityProfilePermission_GetRights", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p = new SqlParameter("@ReturnValue", SqlDbType.Int);
                p.Direction = ParameterDirection.ReturnValue;
                cmd.Parameters.Add(p);
                cmd.Parameters.Add(CreateInputParam("@SecurityProfileId", SqlDbType.UniqueIdentifier, securityProfileId));
                cmd.Parameters.Add(CreateInputParam("@PermissionId", SqlDbType.Int, (int)permission));
                cmd.ExecuteNonQuery();
                int ret = GetReturnValue(cmd);

                //less than 0 is an error, no access
                if (ret < 0)
                {
                    rights = PermissionRights.None;
                }
                else
                {
                    rights = (PermissionRights)ret;
                }
            }
            finally
            {
                con.Close();
            }

            return rights;
        }


        public PermissionRights GetRightsForPermission(Common.API.Users user, Permissions permission)
        {
            if (user.SecurityProfileId == null)
            {
                return PermissionRights.None;
            }
            return this.GetSecurityProfileRightsForPermission(user.SecurityProfileId.Value, permission);
        }


        public override bool IsUserInRole(string username, string roleName)
        {
            return false;
        }


        public override string[] GetRolesForUser(string username)
        {
            string[] roles = new string[1];
            roles[0] = string.Empty;
            return roles;
        }


        public override void CreateRole(string roleName)
        {
            throw new NotImplementedException("not implemented");
        }

        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
        {
            throw new NotImplementedException("not implemented");
        }

        public override bool RoleExists(string roleName)
        {
            throw new NotImplementedException("not implemented");
        }

        public override void AddUsersToRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException("not implemented");
        }

        private void AddUsersToRolesCore(SqlConnection conn, string usernames, string roleNames)
        {
            throw new NotImplementedException("not implemented");
        }

        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException("not implemented");
        }

        private void RemoveUsersFromRolesCore(SqlConnection conn, string usernames, string roleNames)
        {
            throw new NotImplementedException("not implemented");
        }

        public override string[] GetUsersInRole(string roleName)
        {
            throw new NotImplementedException("not implemented");
        }

        
        public override string[] GetAllRoles()
        {
            throw new NotImplementedException("not implemented");
        }


        public override string[] FindUsersInRole(string roleName, string usernameToMatch)
        {
            throw new NotImplementedException("not implemented");
        }


        public override string ApplicationName
        {
            get { return _AppName; }
            set
            {
                _AppName = value;

                if (_AppName.Length > 256)
                {
                    throw new ProviderException(SR.GetString(SR.Provider_application_name_too_long));
                }
            }
        }

        private SqlParameter CreateInputParam(string paramName, SqlDbType dbType, object objValue)
        {
            SqlParameter param = new SqlParameter(paramName, dbType);
            if (objValue == null)
                objValue = String.Empty;
            param.Value = objValue;
            return param;
        }
        
        private int GetReturnValue(SqlCommand cmd)
        {
            foreach (SqlParameter param in cmd.Parameters)
            {
                if (param.Direction == ParameterDirection.ReturnValue && param.Value != null && param.Value is int)
                    return (int)param.Value;
            }
            return -1;
        }


        /// <summary>
        /// returns all of the permissions tied to a given role
        /// </summary>
        public static DataTable SearchPermissions(Guid? roleId, string permissionName = null)
        {
            SqlConnection con = Utilities.Database.GetMyNextepSqlConnection();

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier);
                if (roleId != null)
                {
                    prm[0].Value = roleId.Value;
                }
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 50 );
                prm[1].Value = permissionName;

                DataSet ds = Utilities.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Permissions_Search", prm);
                return ds.Tables[0];
            }
            finally
            {
                con.Close();
            }
            
        }


    }
}