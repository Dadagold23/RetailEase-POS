using System;
using System.Data;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
    public class Templates
    {
        public const string MENUBOARDFOLDER = "MenuBoards";
        public const string MENUBOARDFILE = "menuboard-templates.xml";
        public const string TEMPLATEFOLDER = "Templates";
        public const string TEMPLATEFILE = "templates.xml";
        public const string EOSTEMPLATEFOLDER = "EOS";
        public const string EOSTEMPLATEFILE = "eos-templates.xml";
        public const string MEDIAFOLDER = "Media";
        public const string PRODUCTTHEMESFOLDER = "ProductThemes";
        public const string DDMDFOLDER = "DDMD";
        public const string DDMDFILE = "ddmd-templates.xml";


        public enum Usage
        {
            Kiosk = 0,
            MenuBoard = 1
        }


        protected Templates()
        {
        }

        public static string GetKioskTemplateXml(Company comp, Locations loc, string themeName)
        {
            try
            {
                if (loc.Theme.ProductThemeName.Length > 0)
                {
                    string mynextepPath = HttpContext.Current.Server.MapPath("~");
                    string productThemeName = loc.Theme.ProductThemeName;

                    string templateFilePath = Path.Combine(mynextepPath, PRODUCTTHEMESFOLDER, productThemeName, MEDIAFOLDER, TEMPLATEFOLDER, TEMPLATEFILE);

                    if (File.Exists(templateFilePath))
                    {
                        return System.Text.ASCIIEncoding.ASCII.GetString(File.ReadAllBytes(templateFilePath));
                    }
                    else
                    {
                        Logger.Publish(Log.LogLevel.Informational, $"Could not find template path {templateFilePath}");
                    }

                    Logger.Publish(Log.LogLevel.Informational, $"Could not find kiosk template file for theme {themeName}");
                }
                else
                {
                    Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse update = new Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse();
                    Licensing.PublishSoftwareUpdate.FileTransferStream fts = update.DownloadFile(comp.CompanyIdentifier, themeName, Licensing.PublishSoftwareUpdate.FileType.Media, TEMPLATEFOLDER, TEMPLATEFILE);

                    if (fts != null)
                    {
                        return System.Text.ASCIIEncoding.ASCII.GetString(fts.fileData);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, $"Exception in GetKioskTemplateXml: {ex}");
            }

            return null;
        }

        public static string GetMenuBoardTemplateXml(Company comp, string themeName)
        {
            Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse update = new Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse();
            Licensing.PublishSoftwareUpdate.FileTransferStream fts = update.DownloadFile(comp.CompanyIdentifier, themeName, Licensing.PublishSoftwareUpdate.FileType.Media, MENUBOARDFOLDER, MENUBOARDFILE);

            if (fts != null)
            {
                return System.Text.ASCIIEncoding.ASCII.GetString(fts.fileData);
            }
            else
            {
                return null;
            }
        }

        public static string GetDDMDTemplateXml(Company comp, Locations loc, string themeName)
        {
            try
            {
                if (loc.Theme.ProductThemeName.Length > 0)
                {
                    string mynextepPath = HttpContext.Current.Server.MapPath("~");
                    string productThemeName = loc.Theme.ProductThemeName;

                    string templateFilePath = Path.Combine(mynextepPath, PRODUCTTHEMESFOLDER, productThemeName, MEDIAFOLDER, DDMDFOLDER, DDMDFILE);

                    if (File.Exists(templateFilePath))
                    {
                        return System.Text.ASCIIEncoding.ASCII.GetString(File.ReadAllBytes(templateFilePath));
                    }
                    else
                    {
                        Logger.Publish(Log.LogLevel.Informational, $"Could not find template path {templateFilePath}");
                    }

                    Logger.Publish(Log.LogLevel.Informational, $"Could not find kiosk template file for theme {themeName}");
                }
                else
                {
                    Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse update = new Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse();
                    Licensing.PublishSoftwareUpdate.FileTransferStream fts = update.DownloadFile(comp.CompanyIdentifier, themeName, Licensing.PublishSoftwareUpdate.FileType.Media, DDMDFOLDER, DDMDFILE);

                    if (fts != null)
                    {
                        return System.Text.ASCIIEncoding.ASCII.GetString(fts.fileData);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, $"Exception in GetDDMDTemplateXml: {ex}");
            }

            return null;
        }

        public static string GetEOSTemplateXml(Company comp, Locations loc, string themeName)
        {
            try
            {
                if (loc.Theme.ProductThemeName.Length > 0)
                {
                    string mynextepPath = HttpContext.Current.Server.MapPath("~");
                    string productThemeName = loc.Theme.ProductThemeName;

                    string eosTemplateFilePath = Path.Combine(mynextepPath, PRODUCTTHEMESFOLDER, productThemeName, MEDIAFOLDER, EOSTEMPLATEFOLDER, EOSTEMPLATEFILE);

                    if (File.Exists(eosTemplateFilePath))
                    {
                        return System.Text.ASCIIEncoding.ASCII.GetString(File.ReadAllBytes(eosTemplateFilePath));
                    }
                    else
                    {
                        Logger.Publish(Log.LogLevel.Informational, $"Could not find template path {eosTemplateFilePath}");
                    }

                    Logger.Publish(Log.LogLevel.Informational, $"Could not find EOS template file for theme {themeName}");
                }
                else
                {
                    Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse update = new Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse();
                    Licensing.PublishSoftwareUpdate.FileTransferStream fts = update.DownloadFile(comp.CompanyIdentifier, themeName, Licensing.PublishSoftwareUpdate.FileType.Media, EOSTEMPLATEFOLDER, EOSTEMPLATEFILE);

                    if (fts != null)
                    {
                        return System.Text.ASCIIEncoding.ASCII.GetString(fts.fileData);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(Log.LogLevel.Informational, $"Exception in GetEOSTemplateXml: {ex}");
            }

            return null;
        }


        public static void SaveKioskTemplate(Company comp, string themeName, string templateXml)
        {
            SaveTemplateInternal(comp, themeName, System.Text.ASCIIEncoding.ASCII.GetBytes(templateXml), Usage.Kiosk);
        }

        public static void SaveMenuBoardTemplate(Company comp, string themeName, string templateXml)
        {
            SaveTemplateInternal(comp, themeName, System.Text.ASCIIEncoding.ASCII.GetBytes(templateXml), Usage.MenuBoard);
        }



        public static void SaveKioskTemplate(Company comp, string themeName, byte[] templateXmlBuffer)
        {
            SaveTemplateInternal(comp, themeName, templateXmlBuffer, Usage.Kiosk);
        }


        public static void SaveMenuBoardTemplate(Company comp, string themeName, byte[] templateXmlBuffer)
        {
            SaveTemplateInternal(comp, themeName, templateXmlBuffer, Usage.MenuBoard);
        }


        private static void SaveTemplateInternal(Company comp, string themeName, byte[] templateXmlBuffer, Usage usage)
        {
            Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse update = new Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse();
            Licensing.PublishSoftwareUpdate.FileTransferStream fts = new Licensing.PublishSoftwareUpdate.FileTransferStream();

            if (usage == Usage.MenuBoard)
            {
                fts.fileName = MENUBOARDFILE;
                fts.folderPath = MENUBOARDFOLDER;
            }
            else
            {
                fts.fileName = TEMPLATEFILE;
                fts.folderPath = TEMPLATEFOLDER;
            }

            fts.fileData = templateXmlBuffer;
            update.PublishFile(comp.CompanyIdentifier, themeName, Licensing.PublishSoftwareUpdate.FileType.Media, fts);
        }


        public static void DeleteKioskTemplate(Company comp, string themeName)
        {
            DeleteTemplateInternal(Usage.Kiosk, comp, themeName);
        }


        public static void DeleteMenuBoardTemplate(Company comp, string themeName)
        {
            DeleteTemplateInternal(Usage.MenuBoard, comp, themeName);
        }



        private static void DeleteTemplateInternal(Usage usage, Company comp, string themeName)
        {
            Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse update = new Licensing.PublishSoftwareUpdate.PublishSoftwareUpdateWse();

            string fileName;
            string folderPath;
            if (usage == Usage.MenuBoard)
            {
                fileName = MENUBOARDFILE;
                folderPath = MENUBOARDFOLDER;
            }
            else
            {
                fileName = TEMPLATEFILE;
                folderPath = TEMPLATEFOLDER;
            }

            update.DeleteFile(comp.CompanyIdentifier, themeName, Licensing.PublishSoftwareUpdate.FileType.Media, folderPath, fileName);
        }


        public static DataSet GetAllTemplateTypes(Usage usage)
        {
            SqlConnection con = new SqlConnection(Database.GetMyNextepConnectionSring());

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@Usage", SqlDbType.Int);
                prm[0].Value = (int)usage;

                return SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Templates_GetTemplateTypes", prm);
            }
            finally
            {
                con.Close();
            }
        }


        public static TemplateType GetTemplateType(string name)
        {
            SqlConnection con = new SqlConnection(Database.GetMyNextepConnectionSring());

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[0].Value = name;

                DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Templates_GetTemplateTypeByName", prm);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    return new TemplateType(ds.Tables[0].Rows[0]);
                }
                else
                {
                    return null;
                }
            }
            finally
            {
                con.Close();
            }
        }

        public class TemplateType
        {
            public TemplateType(DataRow dr)
            {
                this.Name = Convert.ToString(dr["Name"]);
                this.Description = Convert.ToString(dr["Description"]);
                this.Template = Convert.ToString(dr["Template"]);
                this.IsEditable = Convert.ToBoolean(dr["IsEditable"]);
                this.IsScrollable = Convert.ToBoolean(dr["IsScrollable"]);
                if (dr["ClassName"] != DBNull.Value)
                {
                    this.ClassName = Convert.ToString(dr["ClassName"]);
                }
            }

            private Guid _id;

            public Guid Id
            {
                get { return _id; }
                set { _id = value; }
            }

            private string _name;

            public string Name
            {
                get { return _name; }
                set { _name = value; }
            }

            private string _description;

            public string Description
            {
                get { return _description; }
                set { _description = value; }
            }


            private string _template;

            public string Template
            {
                get { return _template; }
                set { _template = value; }
            }

            private bool _isEditable;

            public bool IsEditable
            {
                get { return _isEditable; }
                set { _isEditable = value; }
            }

            private bool _isScrollable;

            public bool IsScrollable
            {
                get { return _isScrollable; }
                set { _isScrollable = value; }
            }


            private string _classNAme;

            public string ClassName
            {
                get { return _classNAme; }
                set { _classNAme = value; }
            }
        }
    }
}
