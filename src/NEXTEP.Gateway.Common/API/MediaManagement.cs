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
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using NEXTEP.Log;

namespace NEXTEP.Gateway.Common.API
{
    public class MediaManagement
    {
        /// <summary>
        /// Does nothing
        /// </summary>
        public MediaManagement()
        {

        }

        public static DataView GetMedia(string companyId, string themeName, string mediaType)
        {
            return GetMedia(companyId, themeName, mediaType, null);
        }

        public static DataView GetMedia(string companyId, string themeName, string mediaType, string excludeFiles)
        {
            return GetMedia(companyId, themeName, mediaType, excludeFiles, 100);
        }

        public static DataView GetMedia(string companyId, string themeName, string mediaType, string excludeFiles, int batchSize)
        {
            try
            {
                Company comp = Company.GetCompany(companyId);
                PublishSoftwareUpdateWse ws = new PublishSoftwareUpdateWse();
                string[] media = ws.GetMediaFileList(comp.CompanyIdentifier, themeName, mediaType);
                if (media == null)
                {
                    Logger.Publish(LogLevel.Debug, $"Did not retrive media Company: {companyId}, Theme {themeName}, Exclude Files {excludeFiles}");
                    return null;
                }

                DataTable dt = new DataTable("Media");
                dt.Columns.Add("FileName", Type.GetType("System.String"));

                foreach (string file in media)
                {
                    if (!file.ToLower().StartsWith("delete-") && (excludeFiles == null || !excludeFiles.Contains(file.ToLower())) && file.ToLower().EndsWith(".fla") == false && !file.ToLower().Equals("thumbs.db"))
                    {
                        dt.Rows.Add(file);
                    }
                }

                dt.DefaultView.Sort = "FileName ASC";
                return dt.DefaultView;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return null;
            }
        }

        public static DataView GetSharedMedia(string companyId, string themeName, string mediaType, bool addSharedFolder)
        {
            return GetSharedMedia(companyId, themeName, mediaType, addSharedFolder, null);
        }

        public static DataView GetSharedMedia(string companyId, string themeName, string mediaType, bool addSharedFolder, string excludeFiles)
        {
            try
            {
                Company comp = Company.GetCompany(companyId);
                PublishSoftwareUpdateWse ws = new PublishSoftwareUpdateWse();
                string[] media = ws.GetSharedMediaFileList(comp.CompanyIdentifier, themeName, mediaType);
                if (media == null)
                {
                    return null;
                }
                DataTable dt = new DataTable("Media");
                dt.Columns.Add("FileName", Type.GetType("System.String"));

                string shared = (addSharedFolder) ? "Shared\\" : string.Empty;

                foreach (string file in media)
                {
                    if (!file.ToLower().StartsWith("delete-") && (excludeFiles == null || !excludeFiles.Contains(file.ToLower())))
                    {
                        dt.Rows.Add(shared + file);
                    }
                }

                dt.DefaultView.Sort = "FileName ASC";
                return dt.DefaultView;
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                return null;
            }
        }

        public static string[] GetMediaList(string companyId, string themeName, string mediaType)
        {
            string[] media;
            PublishSoftwareUpdateWse ws = new PublishSoftwareUpdateWse();
            Company comp = Company.GetCompany(companyId);
            media = ws.GetMediaFileList(comp.CompanyIdentifier, themeName, mediaType);
            if (media == null)
            {
                Logger.Publish(LogLevel.Debug, $"Did not retrive media Company: {companyId}, Theme {themeName}");
            }
            return media;
        }

        public static void BindImages(DropDownList ddl, API.Locations location, bool includeProductTheme)
        {
            try
            {

                ddl.Items.Clear();
                int count = 0;

                if (includeProductTheme && location.Theme.ProductThemeID > 0)
                {
                    ListItem productHeader = new ListItem("----Product Theme----", "-1");
                    productHeader.Attributes.Add("disabled", "true");
                    ddl.Items.Add(productHeader);
                    List<string> ptimages = location.Theme.GetProductThemeImages();
                    foreach (string file in ptimages)
                    {
                        ddl.Items.Add(new ListItem(file, "PT_" + count));
                        count++;
                    }
                }

                //Images
                PublishSoftwareUpdateWse ws = new PublishSoftwareUpdateWse();
                string[] mediaFiles = ws.GetMediaFileList(location.Company.CompanyIdentifier, location.Theme.ThemeName, "Images");
                if (mediaFiles == null)
                {
                    Logger.Publish(LogLevel.Informational, $"Did not retrive media Company: {location.Company.CompanyIdentifier}, Theme { location.Theme.ThemeName}");
                    return;
                }


                if (includeProductTheme && location.Theme.ProductThemeID > 0)
                {
                    ListItem customerHeader = new ListItem("----Customer Theme----", "-1");
                    customerHeader.Attributes.Add("disabled", "true");
                    ddl.Items.Add(customerHeader);
                }

                foreach (string mediaFile in mediaFiles)
                {
                    ddl.Items.Add(new ListItem(mediaFile, "CT_" + count));
                    count++;
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

        }
    }
}
