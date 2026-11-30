using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Common.API
{
    public class WebHookToken
    {

        /// <summary>
        /// Insert/Update a Webhook token to the mynextep database
        /// </summary>
        /// <param name="token"></param>
        /// <param name="companyId"></param>
        /// <param name="locationId"></param>
        /// <param name="pcId"></param>
        /// <param name="custom"></param>
        /// <param name="minutesUntilExpires">Max 1 day</param>
        public static void TokenCreate(Guid token, string companyId, string locationId, string pcId, string custom=null, int? minutesUntilExpires=null)
        {

			Log.Logger.Publish(Log.LogLevel.Informational, $"WebHookToken.TokenCreate: guid={token} companyId={companyId} locationId={locationId} pcid={pcId} custom={custom} minutesuntilexpires={minutesUntilExpires}");
			SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();		
            try
            {            
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@Token", SqlDbType.UniqueIdentifier);
                prm[0].Value = token;              
                prm[1] = new SqlParameter("@CompanyCode", SqlDbType.VarChar, 3);
                prm[1].Value = companyId;
                prm[2] = new SqlParameter("@LocationCode", SqlDbType.VarChar, 8);
                prm[2].Value = locationId;
                prm[3] = new SqlParameter("@PcId", SqlDbType.VarChar, 100);
                prm[3].Value = pcId;
                prm[4] = new SqlParameter("@Custom", SqlDbType.Text);
                prm[4].Value = custom;
                prm[5] = new SqlParameter("@MinutesUntilExpires", SqlDbType.Int);
                prm[5].Value = minutesUntilExpires;

                SqlHelper.NullifyEmptyParameters(prm);
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "WebHookToken_Create", prm);

                Log.Logger.Publish(Log.LogLevel.Informational, $"WebHookToken_Create ExecuteNonQuery finished");

            }
            finally
            {
                sqlConn.Close();
            }

        }

        /// <summary>
        /// Retrieve a Webhooktoken DataRow from mynextep database and optionally delete it form the table
        /// </summary>
        /// <param name="token"></param>
        /// <param name="deleteFlag"></param>
        /// <returns></returns>
        public static DataRow TokenLookup(Guid token, bool deleteFlag=true)
        {

            Log.Logger.Publish(Log.LogLevel.Informational, $"WebHookToken.TokenLookup: requested token={token}");
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@Token", SqlDbType.UniqueIdentifier);
                prm[0].Value = token;
                prm[1] = new SqlParameter("@DeleteFlag", SqlDbType.Bit);
                prm[1].Value = deleteFlag;

                SqlHelper.NullifyEmptyParameters(prm);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "WebHookToken_Lookup", prm);

                Log.Logger.Publish(Log.LogLevel.Informational, $"WebHookToken_Lookup returning {ds?.Tables[0]?.Rows?.Count} row(s)");                
                return ds?.Tables[0]?.Rows?.Count > 0 ? ds.Tables[0].Rows[0] : null;
            }
            finally
            {
                sqlConn.Close();
            }

        }

        /// <summary>
        /// Returns location and company info based on the Xenial Site Id found in the LocationAttribute table
        /// </summary>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public static DataRow XenialSiteLookup(string siteId)
        {

            Log.Logger.Publish(Log.LogLevel.Informational, $"WebHookToken.XenialSiteLookup: requested siteid={siteId}");
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@SiteId", SqlDbType.VarChar);
                prm[0].Value = siteId;

                SqlHelper.NullifyEmptyParameters(prm);
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "WebHookToken_XenialSiteLookup", prm);

                Log.Logger.Publish(Log.LogLevel.Informational, $"WebHookToken_XenialSiteLookup returning {ds?.Tables[0]?.Rows?.Count} row(s)");
                return ds?.Tables[0]?.Rows?.Count > 0 ? ds.Tables[0].Rows[0] : null;
            }
            catch
            {
                throw;
            }
            finally
            {
                sqlConn.Close();
            }

        }

    }

}
