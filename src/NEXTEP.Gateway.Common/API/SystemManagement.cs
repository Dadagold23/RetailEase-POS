using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Xml;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;
using System.Text;

namespace NEXTEP.Gateway.Common.API
{
    public class SystemManagement
    {
        protected SystemManagement()
        {
        }

        private const string USER_TABLE_NAME = "USER";

        public static void WriteUsers(string companyIdentifier, string locationIdentifier, string usersXml)
        {
            Logger.Publish(Log.LogLevel.Informational, "WriteUsers " + companyIdentifier + " - " + locationIdentifier);

            Common.API.Company company = Common.API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
            if (company == null) return;

            Common.API.Locations location = Common.API.Locations.GetLocation(company.CompanyId, locationIdentifier);
            if (location == null) return;

            DataSet dsUsers = new DataSet();
            ASCIIEncoding encoding = new ASCIIEncoding();
            MemoryStream ms = new MemoryStream(encoding.GetBytes(usersXml));

            dsUsers.ReadXml(ms);

            if (dsUsers != null)
            {
                if (dsUsers.Tables.Contains(USER_TABLE_NAME) == true)
                {
                    if (dsUsers.Tables[USER_TABLE_NAME].Columns.Contains("userid"))
                    {
                        foreach (DataRow dr in dsUsers.Tables[USER_TABLE_NAME].Rows)
                        {
                            if (dr["userid"] != DBNull.Value && dr["userid"].ToString().Length > 0)
                            {
                                Common.API.SystemManagement.AddUser(company.CompanyId, location.LocationId, dr["userid"].ToString(),
                                     dr["name"].ToString(), dr["role"].ToString());

                                Common.API.SystemManagement.UpdateUser(company.CompanyId, dr["userid"].ToString(),
                                     dr["name"].ToString(), dr["role"].ToString(), dr["admincardhash"].ToString(), dr["sequence"].ToString());
                            }
                        }
                    }
                }
            }
        }

        public static DataTable GetUsers(string companyId, string locationId)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            DataTable dt = new DataTable("Users");

            try
            {
                dt.Columns.Add("userid", Type.GetType("System.String"));
                dt.Columns.Add("name", Type.GetType("System.String"));
                dt.Columns.Add("role", Type.GetType("System.String"));
                dt.Columns.Add("admincardhash", Type.GetType("System.String"));
                dt.Columns.Add("sequence", Type.GetType("System.String"));

                DataSet ds;
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@LocationId", SqlDbType.VarChar, 128);
                prm[0].Value = locationId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "UsersGetAll", prm);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    string _userId = dr["userid"].ToString();
                    string _name = dr["name"].ToString();
                    string _role = dr["roleId"].ToString();
                    string _admincardhash = dr["admincardhash"].ToString();
                    string _seq = dr["sequence"].ToString();
                    dt.Rows.Add(_userId, _name, _role, _admincardhash, _seq);
                }

                dt.DefaultView.Sort = "sequence ASC";
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return dt;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void UpdateUser(string companyId, string userId, string name, string role, string adminCardHash, string sequence)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);

            try
            {
                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar, 256);
                prm[0].Value = userId;
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 32);
                prm[1].Value = name;
                prm[2] = new SqlParameter("@RoleId", SqlDbType.Int);
                prm[2].Value = role;
                prm[3] = new SqlParameter("@AdminCardHash", SqlDbType.VarChar, 256);
                prm[3].Value = adminCardHash;
                prm[4] = new SqlParameter("@Sequence", SqlDbType.Int);
                prm[4].Value = sequence;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UserUpdate", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static void DeleteUser(string companyId, string userId)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);

            try
            {
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar, 256);
                prm[0].Value = userId;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UsersDelete", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static Boolean AddUser(string companyId, string locationid, string userId, string name, string role)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);

            try
            {
                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar, 256);
                prm[0].Value = userId;
                prm[1] = new SqlParameter("@LocationId", SqlDbType.VarChar, 256);
                prm[1].Value = locationid;
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 32);
                prm[2].Value = name;
                prm[3] = new SqlParameter("@RoleId", SqlDbType.Int);
                prm[3].Value = role;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UsersAdd", prm);

                return true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static string GetUserSequence(string companyId, string userId)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar, 256);
                prm[0].Value = userId;
                prm[1] = new SqlParameter("@Sequence", SqlDbType.Int);
                prm[1].Value = "0";
                prm[1].Direction = ParameterDirection.Output;

                SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "UsersGetSequence", prm);

                return prm[1].Value.ToString();
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static Boolean CardHashExists(string companyId, string userId, string cardhash)
        {
            string transactionDBConnectionString = Modules.GetSettingByCompanyId(companyId, "TransactionDatabase");
            SqlConnection sqlConn = new SqlConnection(transactionDBConnectionString);
            try
            {
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@UserId", SqlDbType.VarChar, 256);
                prm[0].Value = userId;
                prm[1] = new SqlParameter("@AdminCardHash", SqlDbType.VarChar, 256);
                prm[1].Value = cardhash;
                prm[2] = new SqlParameter("@Count", SqlDbType.Int);
                prm[2].Value = "0";
                prm[2].Direction = ParameterDirection.Output;

                SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "UsersCardHashExists", prm);

                if (prm[2].Value.ToString() == "0")
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static string GetPrintRules(string companyId, string locationId)
        {
            string systemRawXml = string.Empty;
            //
            try
            {
				Locations loc = Locations.GetLocation(locationId);
				Configuration printRules = new Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.PrintJobs, loc);

				systemRawXml = printRules.GetConfiguration();
            }
            catch (Exception e)
            {
                Logger.Publish(e);
            }
            return systemRawXml;
        }

        // Return a list of all locations for the company that have ConfigurationXml for the passed fileType, along with their current setting for the given path/attribute
        public static DataTable GetCompanyLocationsSetting(string companyId, int fileType, string xPath, string settingAttribute)
        {
            DataTable locations = null;

        	SqlConnection conn = Database.GetTransDBSqlConnection(companyId);
			try
			{
				SqlParameter[] prm = new SqlParameter[3];
				prm[0] = new SqlParameter("@FileType", SqlDbType.SmallInt);
				prm[0].Value = fileType;

				prm[1] = new SqlParameter("@Xpath", SqlDbType.VarChar, 1024);
				prm[1].Value = xPath;

				prm[2] = new SqlParameter("@Attribute", SqlDbType.VarChar, 128);
				prm[2].Value = "@" + settingAttribute;

				DataSet locationsDataSet = SqlHelper.ExecuteDataset(conn, CommandType.StoredProcedure, "Locations_GetSetting", prm);
                if (locationsDataSet != null && locationsDataSet.Tables[0] != null)
                {
                    locations = locationsDataSet.Tables[0];
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, String.Format(
                    "SystemManagement.GetCompanyLocationsSetting: Error attempting to retrieve list of company locations and their current system setting for CompanyId [{0}], FileType [{1}], xPath [{2}], Attribute [{3}]",
                    (String.IsNullOrEmpty(companyId) ? "" : companyId),
                    fileType,
                    (String.IsNullOrEmpty(xPath) ? "" : xPath),
                    (String.IsNullOrEmpty(settingAttribute) ? "" : settingAttribute)));
                Logger.Publish(ex);                    
            }
            finally
            {
                conn.Close();
            }

            return locations;
        }  // GetCompanyLocationsSetting

    }  // SystemManagement
}
