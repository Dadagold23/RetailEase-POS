using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API
{
    public class EmployeeRole
    {
        public enum SQLResults
        {
            Success = 0,
            SaveFail_DuplicateRoleName = -100,
            DeleteFail_RoleTiedToEmployees = -101,
            InsertFail_DuplicateRoleName = -102,
            Fail_Other = -1
        }

        #region Fields

        private Guid _roleId = Guid.Empty;
        private string _name;
        //
        private string _companyId;
        private string _locationIdentifier;

        #endregion

        #region Constructors

        /// <summary>
        /// Empty role record. Set all properties prior to save.
        /// </summary>
        public EmployeeRole(string companyId, string locationIdentifier)
        {
            _companyId = companyId;
            _locationIdentifier = locationIdentifier;
        }

        /// <summary>
        /// Initializes a role object with data from the db.
        /// </summary>
        public EmployeeRole(Guid roleId, string companyId)
        {
            _companyId = companyId;
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = roleId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "EmployeeRole_Get", prm);
                DataRow dr = ds.Tables[0].Rows[0];

                _roleId = roleId;
                _locationIdentifier = dr["LocationNumber"].ToString();

                Name = dr["Name"].ToString();
            }
            finally
            {
                sqlConn.Close();
            }
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the role id (GUID).
        /// </summary>
        public Guid RoleId
        {
            get { return _roleId; }
        }

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// Gets the location identifier as the 8 characters long unique code.
        /// </summary>
        public string LocationIdentifier
        {
            get { return _locationIdentifier; }
        }

        /// <summary>
        /// Gets the Location object this role is bound with.
        /// </summary>
        public Locations Location
        {
            get
            {
                return API.Locations.GetLocation(_companyId, _locationIdentifier);
            }
        }

        #endregion

        /// <summary>
        /// Will insert or update the record...
        /// </summary>
        public SQLResults Save()
        {
            try
            {
                SQLResults result = SQLResults.Success;
                if (_roleId == Guid.Empty)
                {
                    // Insert.
                    result = CreateRole(Guid.NewGuid());
                }
                else
                {
                    // Udpate.
                    result = UpdateRole();
                }
                return result;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return SQLResults.Fail_Other;
            }
        }

        private SQLResults CreateRole(Guid roleId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                // Properties.
                prm[0] = new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = roleId;
                prm[1] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[1].Value = _locationIdentifier;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[2].Value = Name;

                prm[3] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;

                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = Users.GetCurrentLoggedInUserId();

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeRole_Create", prm);
                int ret = Convert.ToInt32(prm[3].Value);
                if (ret == 0)
                {
                    _roleId = roleId;
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SQLResults.SaveFail_DuplicateRoleName;
                    }
                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private SQLResults UpdateRole()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                // Properties.
                prm[0] = new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = RoleId;
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[1].Value = Name;

                prm[2] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[2].Direction = ParameterDirection.ReturnValue;

                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeRole_Update", prm);
                int ret = Convert.ToInt32(prm[2].Value);
                if (ret == 0)
                {
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SQLResults.SaveFail_DuplicateRoleName;
                    }
                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Use this when the Guid is known but the record needs to be inserted and cannot be changed.
        /// </summary>
        /// <param name="roleId">The given role id (GUID).</param>
        /// <returns>SQLResults.Success if creation was succesful.</returns>
        public SQLResults Insert(Guid roleId)
        {
            return CreateRole(roleId);
        }

        public static DataSet GetRolesForLocation(string companyId, string locationIdentifier)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
                prm[0].Value = locationIdentifier;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "EmployeeRole_GetForLocation", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static SQLResults Delete(Guid roleId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = roleId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeRole_Delete", prm);
                int ret = Convert.ToInt32(prm[1].Value);
                if (ret == 0)
                {
                    return SQLResults.Success;
                }
                else
                {
                    if (ret == -101)
                    {
                        return SQLResults.DeleteFail_RoleTiedToEmployees;
                    }
                    return SQLResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static bool IsRoleAssignedToEmployee(Guid roleId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier);
                prm[0].Value = roleId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeRole_IsRoleAssignedToEmployee", prm);
                return (int)prm[1].Value == 1;
            }
            finally
            {
                sqlConn.Close();
            }
        }

		public static bool PublishRoles(Locations location)
		{
			try
			{
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				XmlWriter writer = XmlTextWriter.Create(sb);
				writer.WriteStartElement("SAVEEMPLOYEESECURITY");
				writer.WriteAttributeString("locationid", location.LocationIdentifier);
                WriteXml(writer, location);
				writer.WriteEndElement();
				writer.Close();

				System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
				doc.LoadXml(sb.ToString());
				NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommand(location.CompanyIdentifier, location.LocationIdentifier, doc.DocumentElement);

				PublishItemTracking.TrackPublishItemChange(location.LocationId, PublishItemCategory.EmployeeData, PublishItemType.EmployeeRoles, true);

				return true;
			}
			catch (Exception ex)
			{
				Logger.Publish(ex);
				return false;
			}
		}

        public static void WriteXml(XmlWriter writer, Locations location)
        {
            try
            {
                DataTable roles = GetRolesForLocation(location.CompanyId, location.LocationIdentifier).Tables[0];
                DataTable capabilitiesToRoles = EmployeeRoleCapability.GetCapabilityToRoleAssignmentsForLocation(location.CompanyId, location.LocationIdentifier, roles);

                writer.WriteStartElement("EMPLOYEEROLES");

                int roleColumnsIndex = 2;

                foreach (DataRow roleRow in roles.Rows)
                {
                    writer.WriteStartElement("ROLE");
                    writer.WriteAttributeString("guid", roleRow.ItemArray[0].ToString());
                    writer.WriteAttributeString("name", roleRow.ItemArray[1].ToString());
                    roleColumnsIndex++;

                    foreach (DataRow capabilityRow in capabilitiesToRoles.Rows)
                    {
                        bool assigned = (bool)capabilityRow.ItemArray[roleColumnsIndex];
                        if (assigned)
                        {
                            writer.WriteStartElement("CAPABILITY");
                            writer.WriteAttributeString("id", capabilityRow.ItemArray[0].ToString());
                            writer.WriteEndElement();
                        }
                    }
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }
    }
}
