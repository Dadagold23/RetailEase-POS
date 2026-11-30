using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    class LocationInfo
    {
        public string LocationId { get; set; }
        public string CompanyId { get; set; }
        public string LocationIdentifier { get; set; }
        public string CompanyIdentifier { get; set; }
        public string ThemeName { get; set; }
        public DateTime SoftwareExpirationDate { get; set; }
    }

    class LocationFutureArchive
    {
        
        public LocationFutureArchive()
        {
        }

        /// <summary>
        /// Return dataset of location expired with the future archive status, and return list
        /// </summary>
        /// <param name="days">Maximum days to check</param>
        /// <returns>List<LocationInfo></returns>
        public static List<LocationInfo> GetFutureArchiveExpired(int days = 0)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();

            DataSet ds = new DataSet();

            SqlParameter[] param = null;

            List<LocationInfo> FutureArchiveList = new List<LocationInfo>();
            try
            {
                if (days > 0)
                {
                    param = new SqlParameter[1];
                    param[0] = new SqlParameter("@DaysToExpire", SqlDbType.Int);
                    param[0].Value = days;
                }

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Location_UpdateFutureArchive", param);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    // add each location row to the list
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        DateTime dtOut;

                        LocationInfo locInfo = new LocationInfo();

                        DateTime.TryParse(dr["SoftwareExpirationDate"].ToString(), out dtOut);

                        locInfo.LocationId = dr["LocationId"].ToString();
                        locInfo.CompanyId = dr["CompanyId"].ToString();
                        locInfo.LocationIdentifier = dr["LocationIdentifier"].ToString();
                        locInfo.CompanyIdentifier = dr["CompanyIdentifier"].ToString();
                        locInfo.ThemeName = dr["ThemeName"].ToString();

                        locInfo.SoftwareExpirationDate = dtOut;

                        FutureArchiveList.Add(locInfo);
                    }
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return FutureArchiveList;
        }
    }
}
