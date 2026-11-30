using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Web.SystemManagement
{
    public class PrivacyPolicy
    {
        public static DataSet GetPrivacyPolicyDetails(string locationId)
        {
            DataSet ds = new DataSet();
            try
            {
                Locations loc = Locations.GetLocation(locationId);
                using (SqlConnection con = Database.GetTransDBSqlConnection(loc.CompanyId))
                using (SqlCommand command = new SqlCommand("PrivacyPolicy_GetDetails", con))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar);
                    prm[0].Value = loc.LocationIdentifier;

                    ds = SqlHelper.ExecuteDataset(con, command.CommandType, command.CommandText, prm);
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "Error getting privacy policy details");
                Common.API.Logger.Publish(ex);
            }

            return ds;
        }

        public bool UploadPrivacyPolicy(int policyType, string locationId, string filename, string fileString, string fileOrUrl, string url)
        {
            bool success = false;
            try
            {
                Locations loc = Locations.GetLocation(locationId);
                using (SqlConnection con = Database.GetTransDBSqlConnection(loc.CompanyId))
                using (SqlCommand command = new SqlCommand("PrivacyPolicy_Update", con))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter[] prm = new SqlParameter[6];
                    prm[0] = new SqlParameter("@PrivacyPolicy", SqlDbType.VarChar);
                    prm[1] = new SqlParameter("@Filename", SqlDbType.VarChar);
                    prm[2] = new SqlParameter("@PolicyType", SqlDbType.Int);
                    prm[3] = new SqlParameter("@LocationNumber", SqlDbType.VarChar);
                    prm[4] = new SqlParameter("@FileOrUrl", SqlDbType.VarChar);
                    prm[5] = new SqlParameter("@Url", SqlDbType.VarChar);

                    prm[0].Value = fileString;
                    prm[1].Value = filename;
                    prm[2].Value = policyType;
                    prm[3].Value = loc.LocationIdentifier;
                    prm[4].Value = fileOrUrl;
                    prm[5].Value = url;

                    DataSet ds = SqlHelper.ExecuteDataset(con, command.CommandType, command.CommandText, prm);
                    success = !ds.HasErrors;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "Error uploading privacy policy");
                Common.API.Logger.Publish(ex);
            }

            return success;
        }

        public string ViewPrivacyPolicy(int policyType, string locationId)
        {
            string fileData = string.Empty;
            try
            {
                Locations loc = Locations.GetLocation(locationId);
                using (SqlConnection con = Database.GetTransDBSqlConnection(loc.CompanyId))
                using (SqlCommand command = new SqlCommand("PrivacyPolicy_Get", con))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter[] prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar);
                    prm[1] = new SqlParameter("@PrivacyPolicy", SqlDbType.VarChar, -1);

                    prm[0].Value = policyType == 3 ? loc.LocationIdentifier : string.Empty;
                    prm[1].Direction = ParameterDirection.Output;

                    SqlHelper.ExecuteScalar(con, command.CommandType, command.CommandText, prm);
                    fileData = (string)prm[1].Value;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "Error viewing uploaded privacy policy");
                Common.API.Logger.Publish(ex);
            }

            return fileData;
        }

        public bool DeletePrivacyPolicy(int policyType, string locationId)
        {
            bool success = false;
            try
            {
                Locations loc = Locations.GetLocation(locationId);
                using (SqlConnection con = Database.GetTransDBSqlConnection(loc.CompanyId))
                using (SqlCommand command = new SqlCommand("PrivacyPolicy_Delete", con))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter[] prm = new SqlParameter[1];
                    prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar);
                    prm[0].Value = policyType == 3 ? loc.LocationIdentifier : string.Empty;

                    DataSet ds = SqlHelper.ExecuteDataset(con, command.CommandType, command.CommandText, prm);
                    success = !ds.HasErrors;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, "Error deleting uploaded privacy policy");
                Common.API.Logger.Publish(ex);
            }

            return success;
        }
    }
}