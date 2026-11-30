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
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API
{
    public class Themes
    {

        private string _ThemeId;
        public string ThemeId
        {
            get { return _ThemeId; }
            set { _ThemeId = value; }
        }

        private string _ThemeName;
        public string ThemeName
        {
            get { return _ThemeName; }
            set { _ThemeName = value; }
        }

        public int ProductThemeID { get; set; }
        public string ProductThemeName { get; set; }

        public Themes(string themeId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@ThemeId", SqlDbType.VarChar);
                prm[0].Value = themeId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Themes_GetThemeByThemeId", prm);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    this._ThemeId = dr["ThemeId"].ToString();
                    this._ThemeName = dr["ThemeName"].ToString();
                    this.ProductThemeID = Convert.ToInt32(dr["ProductThemeId"]);
                    this.ProductThemeName = dr["ProductThemeName"].ToString();
                }
                else
                {
                    ThemeId = "";
                    ThemeName = "";
                    ProductThemeID = 0;
                    ProductThemeName = "";
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataRow GetThemeByThemeName(string themeName, string SelectedCompanyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds = new DataSet();

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@ThemeName", SqlDbType.VarChar);
                prm[0].Value = themeName;
                prm[1] = new SqlParameter("@CompanyId", SqlDbType.VarChar);
                prm[1].Value = SelectedCompanyId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Themes_GetThemeByThemeName", prm);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    return dr;
                }
            }
            finally
            {
                sqlConn.Close();
            }
            return null;
        }

        public static DataSet GetThemes(string companyId, string themeId = null)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds;
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@ThemeName", SqlDbType.VarChar, 50);
                prm[1].Value = themeId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Themes_GetThemesByCompanyId", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataSet GetThemesByUserId(string companyId, string userId)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds;
            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@UserId", SqlDbType.VarChar);
                prm[1].Value = userId;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Themes_GetThemesByUserId", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }


        public enum CompanyThemeSettings
        {
            AllowEmptyDotSwf = 0,
            ApplicationType = 1,
            OnlineOrderingUrl = 2
        }

        public static string GetCompanyThemeSetting(string companyId, string themeName, CompanyThemeSettings setting)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            DataSet ds;
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@ThemeName", SqlDbType.VarChar, 50);
                prm[1].Value = themeName;
                prm[2] = new SqlParameter("@Setting", SqlDbType.Int);
                prm[2].Value = (int)setting;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "Company_GetThemeSetting", prm);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    return ds.Tables[0].Rows[0]["Value"].ToString();
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return null;
        }



        public static void UpdateCompanyThemeSetting(string companyId, string themeName, CompanyThemeSettings setting, string settingValue)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@ThemeName", SqlDbType.VarChar, 50);
                prm[1].Value = themeName;
                prm[2] = new SqlParameter("@Setting", SqlDbType.Int);
                prm[2].Value = (int)setting;
                prm[3] = new SqlParameter("@Value", SqlDbType.VarChar, 255);
                prm[3].Value = settingValue;
                prm[4] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[4].Value = Users.GetCurrentLoggedInUserId();

                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Company_UpdateThemeSetting", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static string GetCompanyThemeSetting(string companyId, string themeId, object onlineOrderingUrl)
        {
            throw new NotImplementedException();
        }

        public static void AddThemeToCompany(string companyId, string themeName, string productTheme)
        {
            SqlConnection sqlConn = Utilities.Database.GetMyNextepSqlConnection();
            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.VarChar);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@ThemeName", SqlDbType.VarChar, 50);
                prm[1].Value = themeName;
                prm[2] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                prm[2].Value = Users.GetCurrentLoggedInUserId();
                prm[3] = new SqlParameter("@ProductTheme", SqlDbType.VarChar, 64);
                prm[3].Value = productTheme;
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Company_AddTheme", prm);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }
        public string GetProductThemeMediaPath(string subFolder)
        {
            string mynextepPath = HttpContext.Current.Server.MapPath("~");
            string productThemeName = ProductThemeName;
            string productThemePath = System.IO.Path.Combine(mynextepPath, "ProductThemes", productThemeName, "Media", subFolder);
            return productThemePath;
        }
        public string[] GetProductThemeMediaFiles(string subFolder)
        {
            return System.IO.Directory.GetFiles(GetProductThemeMediaPath(subFolder), "*.html");
        }

        /// <summary>
        /// returns all images in the product theme's Image folder
        /// </summary>
        public List<string> GetProductThemeImages()
        {
            List<string> images = new List<string>();
            string [] imageFiles = System.IO.Directory.GetFiles(GetProductThemeMediaPath("Images"));
            foreach (string imageFile in imageFiles)
            {
                string loweredFile = System.IO.Path.GetFileName(imageFile).ToLower();
                if (loweredFile.EndsWith(".png") || loweredFile.EndsWith(".svg") || loweredFile.EndsWith(".jpg") || loweredFile.EndsWith(".bmp") || loweredFile.EndsWith(".tif"))
                {
                    images.Add(loweredFile);
                }
            }

            return images;
        }
    }
}