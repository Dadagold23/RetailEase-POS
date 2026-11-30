using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class LocationMenuImages
    {
        public string CompanyId { get; set; }
        public string LocationId { get; set; }
        public string ThemeId { get; set; }
        public bool PreviewInMobileApp { get; set; }
        public string ImagesXml { get; set; }
        public DateTime SaveDate { get; set; }
        public Guid UserId { get; set; }
        public bool PreviewInOnlineOrdering { get; set; }


        public LocationMenuImages GetLocationMenuImagesByLocationAndTheme(string companyId, string locationId, string themeId)
        {
            LocationMenuImages locationMenuImages = new LocationMenuImages();

            DataTable dt = GetDataTableByLocationAndTheme(companyId, locationId, themeId);

            if (dt != null && dt.Rows.Count > 0)
            {
               DataRow dr = dt.Rows[0];

                locationMenuImages.LocationId = locationId;
                locationMenuImages.ThemeId = themeId;
                locationMenuImages.PreviewInMobileApp = (bool)dr["PreviewInMobileApp"];
                locationMenuImages.ImagesXml = (string)dr["ImagesXml"];
                locationMenuImages.SaveDate = (DateTime)dr["SaveDate"];
                locationMenuImages.UserId = (Guid)dr["UserId"];
                locationMenuImages.PreviewInOnlineOrdering = (bool)dr["PreviewInOnlineOrdering"];
            }

            return locationMenuImages;
        }


        public DataTable GetDataTableByLocationAndTheme(string companyId, string locationId, string themeId)
        {
            SqlConnection sqlConn = Database.GetTransDBSqlConnection(companyId);
            DataTable dt = null;
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@locationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId); ;
                prm[1] = new SqlParameter("@themeId", SqlDbType.VarChar, 50);
                prm[1].Value = themeId;

                DataSet ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetLocationMenuImagesByLocationAndTheme", prm);

                if (ds.Tables.Count > 0)
                {
                    dt = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }

            return dt;
        }


        public bool SaveLocationMenuImages(string companyId, string locationId, string themeId, bool previewInMobileApp, bool previewInOnlineOrdering, string imagesXml, string userId)
        {
            bool result = false;
            SqlConnection sqlConn = Database.GetTransDBSqlConnection(companyId);
            try
            {
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@locationId", SqlDbType.UniqueIdentifier);
                prm[0].Value = new Guid(locationId); ;
                prm[1] = new SqlParameter("@themeId", SqlDbType.VarChar, 50);
                prm[1].Value = themeId;
                prm[2] = new SqlParameter("@previewInMobileApp", SqlDbType.Bit);
                prm[2].Value = previewInMobileApp;
                prm[3] = new SqlParameter("@previewInOnlineOrdering", SqlDbType.Bit);
                prm[3].Value = previewInOnlineOrdering;
                prm[4] = new SqlParameter("@imagesXml", SqlDbType.Xml);
                prm[4].Value = imagesXml;
                prm[5] = new SqlParameter("@userId", SqlDbType.UniqueIdentifier);
                prm[5].Value = new Guid(userId);

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "LocationMenuImages_Save", prm);

                result = true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                result = false;
            }
            finally
            {
                sqlConn.Close();
            }

            return result;
        }
    }
}
