using System;
using System.IO;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using NEXTEP.Gateway.Common.API;
using Bewise.Web.UI.WebControls;
using System.Xml;
using System.Text;
using NEXTEP.Log;
using Logger = NEXTEP.Gateway.Common.API.Logger;

namespace NEXTEP.Gateway.WebControls
{
    public partial class MenuImagePopUpPreview : System.Web.UI.UserControl
    {

        private void Page_Load(object sender, System.EventArgs e)
        {
            
        }

        public string ImageName
        {
            get
            {
                if (ViewState["ImageName"] == null)
                {
                    return string.Empty;
                }
                else
                {
                    return ViewState["ImageName"].ToString();
                }
            }
            set
            {
                ViewState["ImageName"] = value;
                TempImageUrl = string.Empty;
            }
        }

        public string ImageFolderName
        {
            get
            {
                if (ViewState["ImageFolderName"] == null)
                {
                    return string.Empty;
                }
                else
                {
                    return ViewState["ImageFolderName"].ToString();
                }
            }
            set
            {
                ViewState["ImageFolderName"] = value;
            }
        }

        private string TempImageUrl
        {
            get
            {
                if (ViewState["TempImageUrl"] == null)
                {
                    return string.Empty;
                }
                else
                {
                    return ViewState["TempImageUrl"].ToString();
                }
            }
            set
            {
                ViewState["TempImageUrl"] = value;
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                if (ImageName.Length > 0)
                {
                    lblPreview.Text = ImageName;
                    lblImageName.Text = ImageName;
                    LoadPreview();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        public void LoadPreview()
        {
            try
            {
                string extension = string.Empty;
                string fileName = string.Empty;

                //get the file if the temp image isn't set...
                this.imgRaster.Src = string.Empty;
                this.imgRaster.Visible = false;             
              
                if (TempImageUrl.Length == 0)
                {
                    Locations oLocation = null;
                    Company oCompany = null;
                    Themes oTheme = null;

                    if (Session["LocationId"] != null)
                    {
                        oLocation = new Locations(Session["LocationId"].ToString());
                        oCompany = new Company(oLocation.CompanyId);
                        oTheme = new Themes(oLocation.ThemeId);
                    }
                    else
                    {
                        oCompany = new Company(Session["CompanyId"].ToString());
                        oTheme = new Themes(Session["ThemeName"].ToString());
                    }

                    string customerID = oCompany.CompanyIdentifier;
                    string themeName = oTheme.ThemeName;

                    PublishSoftwareUpdateWse update = new PublishSoftwareUpdateWse();
                    FileTransferStream stream = null;

                    Logger.Publish(LogLevel.Debug, $"Calling Software Updates Download File.  Customer Id.: {customerID} Theme Name : {themeName} Image Name {ImageName}");

                    string folderPath = string.IsNullOrEmpty(ImageFolderName) ? "Images" : ImageFolderName;  

                    if (ImageName.ToLower().StartsWith("shared\\"))
                    {
                        stream = update.DownloadSharedFile(customerID, themeName, FileType.Media, folderPath, ImageName.Remove(0, 7));
                    }
                    else
                    {

                        stream = update.DownloadFile(customerID, themeName, FileType.Media, folderPath, ImageName);
                    }

                    TempImageUrl = string.Empty;

                    if (stream != null)
                    {
                        string tempPath = Common.Utilities.WebFilePathUtility.MediaTempPath;
                        string tmpFileName = Session.SessionID + Guid.NewGuid().ToString();
                        extension = System.IO.Path.GetExtension(ImageName);

                        fileName = Path.Combine(tempPath, tmpFileName + extension);

                        string relativePath = Request.AppRelativeCurrentExecutionFilePath.Replace("~", "");


                        string urlName = Request.Url.ToString().Replace(relativePath, "/Web/MediaManagement/Media.aspx?file=") + tmpFileName + extension;
                        Logger.Publish(LogLevel.Debug, $"Calling {urlName} with : {tempPath} extension {extension} file name: {fileName}");


                        using (FileStream fs = File.Create(fileName))
                        {
                            fs.Write(stream.fileData, 0, stream.fileData.Length);
                        }

                        if (File.Exists(fileName))
                        {
                            TempImageUrl = urlName;
                        }
                        else
                        {
                            Logger.Publish(LogLevel.Debug, $"Did not find file: {fileName}");
                        }
                    }
                    else
                    {
                        Logger.Publish(LogLevel.Debug, $"Licensing did not find file: {fileName}");

                    }
                }
                else
                {
                    extension = Path.GetExtension(TempImageUrl);
                }

                if (TempImageUrl.Length == 0)
                {
                    this.imgRaster.Src = "~/Images/preview-unavailable.jpg";
                    this.imgRaster.Visible = true;
                }
                else
                {
                    this.imgRaster.Src = TempImageUrl;
                    this.imgRaster.Visible = true;
                }

            }
            catch (Exception ex)
            {
                this.imgRaster.Src = "~/Images/preview-unavailable.jpg";
                this.imgRaster.Visible = true;
                Common.API.Logger.Publish(ex);
            }
        }

        protected void lblPreview_Click(object sender, EventArgs e)
        {
            LoadPreview();
        }
    }
}