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
using NEXTEP.Gateway.Common.Enumerations;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API
{
    public class UserLocations 
    {
        

        public static bool UserLocationExists(string locationName, string userName, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = userName;
                prm[1] = new SqlParameter("@LocationName", SqlDbType.VarChar, 256);
                prm[1].Value = locationName;
                prm[2] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                prm[2].Value = companyId;
                prm[3] = new SqlParameter("@ReturnValue", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UserLocations_IsUserInLocation", prm);
                if (Convert.ToInt32(prm[3].Value) == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// Returns all location and groups for the user's company. returns a bit indicating if the user is authorized for each location/group
        /// </summary>
        public static DataSet GetAllAvailalbeLocationsAndGroupsForUserSecurity(Guid userId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = userId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "UserLocations_GetAllForUser", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }



        public static DataSet GetAllActiveLocations(string userName)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = userName;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationsByUser", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataSet GetAllActiveLocationsByUserByCompany(string userName, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 256);
                prm[0].Value = userName;
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar, 256);
                prm[1].Value = companyId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetAllActiveLocationsByUserByCompany", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// Retuns all active locaions for the current session's user and company.
        /// DO NOT call this method from outside of an autheticated web session. it will blow up.
        /// </summary>
        public static DataSet GetLocationsForCurrentUserAndCompany()
        {
            API.Users user = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser();
            if (user.HasCustomerMaintenanceAccess())
            {
                return Locations.GetAllLocations(HttpContext.Current.Session["CompanyId"].ToString(), false);
            }
            else
            {
                return UserLocations.GetAllActiveLocationsByUserByCompany(user.UserName, HttpContext.Current.Session["CompanyId"].ToString());
            }
        }

        public static DataSet GetLocationsForUserAndCompany(API.Users user, Company company, bool useCompany = false)
        {
            if (user.HasCustomerMaintenanceAccess())
            {
                return Locations.GetAllLocations(company.CompanyId, false);
            }
            else if (useCompany)
            {
                return UserLocations.GetAllActiveLocationsByUserByCompany(user.UserName, company.CompanyId);
            }
            else
            {
                return UserLocations.GetAllActiveLocations(user.UserName);
            }
        }

        public static DataSet GetLocationsForUserAndCompany(string userName, Company company)
        {
            Users user = Users.GetCurrentLoggedInUser();
            if(user != null && user.HasCustomerMaintenanceAccess()) 
            {
                return Locations.GetAllLocations(company.CompanyId, false);
            }
            else
            {
                return UserLocations.GetAllActiveLocations(userName);
            }
        }

      
        public static void BindLocationDropdown(DropDownList ddlLocationSelector, string companyId)
        {
            Company comp = Company.GetCompany(companyId);
            DataSet ds = UserLocations.GetLocationsForUserAndCompany(Users.GetCurrentLoggedInUser(), comp, true);

            ddlLocationSelector.Items.Clear();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                if (dr["City"].ToString() != String.Empty)
                {
                    ddlLocationSelector.Items.Add(new ListItem(dr["Name"].ToString() + " (" + dr["City"].ToString() + ", " + dr["State"].ToString() + ")", dr["LocationId"].ToString()));
                }
                else
                {
                    ddlLocationSelector.Items.Add(new ListItem(dr["Name"].ToString(), dr["LocationId"].ToString()));
                }
            }

            ds.Dispose();
        }

        public class LocationOption
        {
            public string LocationId;
            public string LocationLabel;
        }

        /// <summary>
        /// Similar to the above method but adapted to return a generic list of location options.
        /// This is for ASP.NET MVC
        /// </summary>
        public static List<LocationOption> GetLocationOptions(string companyId)
        {
            List<LocationOption> result = new List<LocationOption>();
            

            Company comp = Company.GetCompany(companyId);
            DataSet ds = UserLocations.GetLocationsForUserAndCompany(Users.GetCurrentLoggedInUser(), comp);

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                LocationOption option = new LocationOption();
                if (dr["City"].ToString() != String.Empty)
                {
                    option.LocationLabel = dr["Name"].ToString() + " (" + dr["City"].ToString() + ", " + dr["State"].ToString() + ")";
                }
                else
                {
                    option.LocationLabel = dr["Name"].ToString();
                }
                option.LocationId = dr["LocationId"].ToString();


                result.Add(option);
            }

            ds.Dispose();

            return result;
        }


        /// <summary>
        /// returns all location groups that the current user/company is allowed to see
        /// returns all groups if the user is part of customer maintenance role
        /// </summary>
        public static DataSet GetGroupsForUserAndCompany(Users user, Company company)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(company.CompanyId);
                prm[1] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                if (!user.HasCustomerMaintenanceAccess())
                {
                    prm[1].Value = new Guid(user.UserId);
                }
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationGroups_Search", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataSet GetLocationGroupsByUser(Guid userId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = userId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationGroups_GetLocationGroupsByUser", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        /// <summary>
        /// saves the selected locations in the locationsToAuthorizedTable to the user. 
        /// Also will email the appropriate users of any pending authorizations
        /// </summary>
        public static void SaveUserLocations(Guid userId, DataTable locationsToAuthorizedTable)
        {
            API.Users user = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUser();
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            string approvers = string.Empty;

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
                prm[0].Value = userId;

                prm[1] = new SqlParameter("@Locations", SqlDbType.Structured);
                prm[1].Value = locationsToAuthorizedTable;
                prm[1].TypeName = "IDListType";

                prm[2] = new SqlParameter("@LastChangedUser", SqlDbType.UniqueIdentifier);
                prm[2].Value = Users.GetCurrentLoggedInUserId();
               

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn,CommandType.StoredProcedure, "UserLocations_Save", prm);

                if (ds.Tables.Count == 0)
                {
                    return;
                }

                //loop through the returned list and send an email to notify them of pending approvals that were created
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    Approval.SendApprovalEmail(dr["UserName"].ToString(), dr["FirstName"].ToString(), dr["LastName"].ToString());

                    //store approvers in case unknown domain email is sent
                    approvers += dr["UserName"].ToString() + ",";
                }

                //validate the new users information
                foreach (DataRow dr in Common.API.Approval.IsCompanyDomainByUserId(userId).Rows)
                {
                    //if the new users email domain is unknown
                    if (Convert.ToInt16(dr["DomainCount"]) > 0 && Convert.ToInt16(dr["IsDomain"]) == 0)
                    {
                        Approval.SendUnknownDomainEmail(user, dr["UserName"].ToString(), dr["CompanyName"].ToString(), approvers.TrimEnd(','));
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// helps method to load a SQL param with all of the available locationids this user has access to for this company
        /// </summary>
        public static void LoadSQLLocationsParam(SqlParameter param, API.Users user, Company company)
        {
            DataTable locationsDt;
            if (user.HasCustomerMaintenanceAccess())
            {
                locationsDt = Locations.GetAllLocations(company.CompanyId, false).Tables[0];
            }
            else
            {
                locationsDt = UserLocations.GetAllActiveLocations(user.UserName).Tables[0];
            }

            DataTable paramDt = new DataTable();
            paramDt.Columns.Add("ID", typeof(Guid));

            foreach (DataRow locationDr in locationsDt.Rows)
            {
                DataRow paramDr = paramDt.NewRow();
                paramDr["ID"] = locationDr["LocationId"].ToString();
                paramDt.Rows.InsertAt(paramDr, 0);
            }

            //set the sql param properly
            param.SqlDbType = SqlDbType.Structured;
            param.TypeName = "IDListType";
            param.Value = paramDt;
        }
    }
}
