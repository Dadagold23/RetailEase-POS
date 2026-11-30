using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class EmployeeRoleCapability
    {
        public static DataTable GetCapabilityToRoleAssignmentsForLocation(string companyId, string locationIdentifier, DataTable role)
        {
            DataTable roles = role == null ? EmployeeRole.GetRolesForLocation(companyId, locationIdentifier).Tables[0] : role;
            DataTable capabilities = EmployeeCapability.GetAllCapabilities(companyId).Tables[0];

            DataTable matrix = new DataTable();
            matrix.Columns.Add("EmployeeCapability_Id", typeof(int));
            matrix.Columns.Add("EmployeeCapability_Name", typeof(string));
            matrix.Columns.Add("EmployeeCapability_Description", typeof(string));
            int roleColumnMark = 0;
            foreach (DataRow rdr in roles.Rows)
            {
                matrix.Columns.Add(string.Format("R{0}_Assigned", (++roleColumnMark).ToString()), typeof(bool));
            }
            foreach (DataRow cdr in capabilities.Rows)
            {
                object[] rowData = new object[3 + roles.Rows.Count];
                int itemDataIndx = 0;
                rowData[0] = cdr.ItemArray[itemDataIndx++];
                rowData[1] = cdr.ItemArray[itemDataIndx++];
                rowData[2] = cdr.ItemArray[4];
                itemDataIndx++;
                foreach (DataRow rdr in roles.Rows)
                {
                    rowData[itemDataIndx++] = IsCapabilityAssignedToRole(companyId, (int)cdr.ItemArray[0], (Guid)rdr.ItemArray[0]);
                }
                matrix.Rows.Add(rowData);
            }
            return matrix;
        }

        public static bool IsCapabilityAssignedToRole(string companyId, int capabilityId, Guid roleId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@CapabilityId", SqlDbType.Int);
                prm[0].Value = capabilityId;
                prm[1] = new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier);
                prm[1].Value = roleId;
                prm[2] = new SqlParameter("@RETURN_VALUE", SqlDbType.Bit);
                prm[2].Direction = ParameterDirection.ReturnValue;
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeRoleCapability_IsCapabilityAssignedToRole", prm);
                return (int)prm[2].Value == 1;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void UpdateCapabilityToRoleAssignment(string companyId, int capabilityId, Guid roleId, bool assigned)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@CapabilityId", SqlDbType.Int);
                prm[0].Value = capabilityId;
                prm[1] = new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier);
                prm[1].Value = roleId;
                prm[2] = new SqlParameter("@Assigned", SqlDbType.Bit);
                prm[2].Value = assigned ? (uint)1 : (uint)0;
                prm[3] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[3].Value = Users.GetCurrentLoggedInUserId();
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "EmployeeRoleCapability_UpdateCapabilityToRoleAssignment", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
