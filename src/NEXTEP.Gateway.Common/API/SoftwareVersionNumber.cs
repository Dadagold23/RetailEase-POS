
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.Common.API
{
    public class SoftwareVersionNumber
    {
        public string TMVersion { get; set; }
        public string FeatureVersion { get; set; }

        public static string GetLatestTransactionManagerVersionFromConfiguration(string companyCode, string locationNumber)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyCode);
            SqlParameter[] parameters = new SqlParameter[1];
            string retVal = string.Empty;

            try
            {
                sqlConn.Open();

                parameters[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar) { Value = locationNumber };

                retVal = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Configuration_GetTransactionManagerVersionNumber", parameters) as string;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return retVal;
        }
        public string GetSoftwareFeatureVersionNumber(SoftwareFeatures feature, string companyCode)
        {
            SqlConnection sqlConn = Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@FeatureId", SqlDbType.Int)
                {
                    Value = (int)feature
                };

                string featureVersion = (string)SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "GetFeatureMinimumVersion", prm);
                return featureVersion;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return string.Empty;
        }
        public string GetTMSoftwareVersion(string companyCode, string locationNumber)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyCode);
            SqlParameter[] parameters = new SqlParameter[1];
            string retVal = string.Empty;

            try
            {
                sqlConn.Open();

                parameters[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar) { Value = locationNumber };

                retVal = SqlHelper.ExecuteScalar(sqlConn, CommandType.StoredProcedure, "Configuration_GetTransactionManagerVersionNumber", parameters) as string;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return retVal;
        }

        public bool CompareFeatureAndTMVersion(string FeatureVersion, string TMVersion)
        {
            if (string.IsNullOrWhiteSpace(FeatureVersion) || string.IsNullOrWhiteSpace(TMVersion))
            {
                return false;
            }

            VersionNumberBreakdown featureVersionBreakdown = new VersionNumberBreakdown(FeatureVersion);
            VersionNumberBreakdown tmVersionBreakdown = new VersionNumberBreakdown(TMVersion);

            int formattedFeatureVersion = featureVersionBreakdown.FormatAsInteger();
            int formattedTMVersion = tmVersionBreakdown.FormatAsInteger();

            if (formattedFeatureVersion == -1 || formattedTMVersion == -1)
            {
                return false;
            }
            else
            {
                return formattedTMVersion >= formattedFeatureVersion;
            }

        }
    }
}
