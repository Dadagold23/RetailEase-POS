using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;
using System.Data.SqlClient;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
    public class LocationStatus
    {

        public enum LocationStatuses
        {
            Active = 0,
            Warning = 1,
            Unknown = 2,
            Error = 3,

            Group_Active = 100,
            Group_Warning = 101,
            Group_Unknown = 102,
            Group_Error = 103
        }


        /// <summary>
        /// returns trues if this location has a value in the LocationStatus table
        /// </summary>
        public static bool LocationHasStatus(Guid locationId)
        {


            return false;

        }


        /// <summary>
        /// Returns all locations with a status using the passed in filters. companyId can be null.
        /// </summary>
        /// <returns></returns>
        public static DataSet GetAllLocationStatus(string companyId, bool error, bool active, bool warning, bool unknown, double? lat, double? lon)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds;
            try
            {

                SqlParameter[] prm = new SqlParameter[7];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                if (companyId != null)
                {
                    prm[0].Value = new Guid(companyId);
                }
                else
                {
                    prm[0].Value = null;
                }
                prm[1] = new SqlParameter("@ShowError", SqlDbType.Bit);
                prm[1].Value = error;
                prm[2] = new SqlParameter("@ShowActive", SqlDbType.Bit);
                prm[2].Value = active;
                prm[3] = new SqlParameter("@ShowWarning", SqlDbType.Bit);
                prm[3].Value = warning;
                prm[4] = new SqlParameter("@ShowUnknown", SqlDbType.Bit);
                prm[4].Value = unknown;
                prm[5] = new SqlParameter("@Lat", SqlDbType.Float);
                prm[5].Value = lat;
                prm[6] = new SqlParameter("@Lon", SqlDbType.Float);
                prm[6].Value = lon;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "LocationStatus_GetLocationStatuses", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }


		public static void SaveStatus(string companyId, string locationId, LocationStatuses status, bool updateLastActivity)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(companyId);
                prm[1] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[1].Value = new Guid(locationId);
                prm[2] = new SqlParameter("@Status", SqlDbType.Int);
                prm[2].Value = (int)status;
				prm[3] = new SqlParameter("@UpdateLastActive", SqlDbType.Bit);
				prm[3].Value = updateLastActivity;

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationStatus_SaveLocationStatus", prm);
            }
            finally
            {
                sqlConn.Close();
            }
        }

		public static void SaveWorstLocationStatus(string companyId, string locationId, string statusXml, Common.API.Dashboard dash, bool updateLastActivity)
        {
            try
            {
               
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }


        public static void Write(string companyIdentifier, string locationIdentifier, string statusXML, bool updateLastActivity)
        {

            SqlConnection con = null;

            try
            {
                Common.API.Company comp = Common.API.Company.GetCompanyFromCompanyIdentifier(companyIdentifier);

                //just skip if the companyid is bad or not active
                if (comp == null || comp.SupportState == SupportStateType.Archive)// IsArchived || !comp.IsApproved )
                {
                    return;
                }

                string transactionDBConnectionString = Common.API.Modules.GetSettingByCompanyIdentifier(companyIdentifier, "TransactionDatabase");
                con = new SqlConnection(transactionDBConnectionString);

                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 10);
                param[0].Value = locationIdentifier;
                param[1] = new SqlParameter("@StatusXML", SqlDbType.Xml);
                param[1].Value = statusXML;
				param[2] = new SqlParameter("@UpdateLastActive", SqlDbType.Bit);
				param[2].Value = updateLastActivity;

                SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "LocationStatus_SaveLocationStatus", param);

                //update the most recent status in the db. TODO: do this easier...
                Common.API.Locations loc = Common.API.Locations.GetLocation(comp.CompanyId, locationIdentifier);
                if (loc != null && loc.IsPopulated)
                {
					Common.API.LocationStatus.SaveWorstLocationStatus(comp.CompanyId, loc.LocationId, statusXML, null, updateLastActivity);
                }
                
            }
            catch (Exception ex)
            {
                if (locationIdentifier == null) locationIdentifier = String.Empty;
                if (companyIdentifier == null) companyIdentifier = String.Empty;

                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Debug, "LocationStatus.Write threw an exception. Passed in CompanyId: " + companyIdentifier + ", LocationId: " + locationIdentifier);
                Common.API.Logger.Publish(ex);
                throw new Exception("LocationStatus.Write threw an exception. Passed in CompanyId: " + companyIdentifier + ", LocationId: " + locationIdentifier, ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }
    }
}
