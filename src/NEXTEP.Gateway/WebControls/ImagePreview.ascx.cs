using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using NEXTEP.Gateway.Common.API;
using Bewise.Web.UI.WebControls;
using Microsoft.Web.Services3;

namespace NEXTEP.Gateway.WebControls
{
    public partial class ImagePreview : System.Web.UI.UserControl
    {
        private string _imageName = "";

        public string ImageName
        {
            get
            {
                return _imageName;
            }

            set
            {
                _imageName = value;
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {

        }

        public void LoadMovie(string customerIdentifier, string themeName)
        {
            try
            {

                if (_imageName != null)
                {

                    PublishSoftwareUpdateWse update = new PublishSoftwareUpdateWse();
                    FileTransferStream stream;

                    if (ImageName.ToLower().StartsWith("shared\\"))
                    {
                        stream = update.DownloadSharedFile(customerIdentifier, themeName, FileType.Media, "Images", ImageName.Remove(0, 7));
                    }
                    else if ((Session["MediaType"] != null && Session["MediaType"].ToString() == "SharedImages"))
                    {
                        stream = update.DownloadSharedFile(customerIdentifier, themeName, FileType.Media, "Images", _imageName);
                    }
                    else
                    {
                        stream = update.DownloadFile(customerIdentifier, themeName, FileType.Media, Session["MediaType"].ToString(), _imageName);
                    }

                    // Make sure something was returned first.
                    if (stream != null)
                    {

                        string tempPath = Common.Utilities.WebFilePathUtility.MediaTempPath;


                        string tmpFileName = Session.SessionID + Guid.NewGuid().ToString();
                        string extension = System.IO.Path.GetExtension(_imageName);

                        string fileName = Path.Combine(tempPath, tmpFileName + extension);

                        string relativePath = Request.AppRelativeCurrentExecutionFilePath.Replace("~", "");

                        string urlName = Request.Url.ToString().Replace(relativePath, "/Web/MediaManagement/Media.aspx?file=") + tmpFileName + extension;

                        using (FileStream fs = File.Create(fileName))
                        {
                            fs.Write(stream.fileData, 0, stream.fileData.Length);
                        }

                        // Make sure the file exists first otherwise set to emptyspace to 
                        // blank out old image.
                        if (File.Exists(fileName))
                        {
                            FlashControl1.MovieUrl = "~/WebControls/image-viewer.swf";
                            FlashControl1.FlashVarsCollection.Add(new FlashVarItem("mediaurl", urlName));
                            //FlashControl1.MovieUrl = urlName;            

                            if (_imageName.Length > 0)
                            {
                                lblImageName.Text = "Previewing: " + _imageName;
                            }
                            else
                            {
                                lblImageName.Text = "No media selected.";
                            }
                        }
                        else
                        {
                            lblImageName.Text = "File not found: " + urlName;
                            FlashControl1.MovieUrl = "~/WebControls/image-viewer.swf";
                        }
                    }
                    else
                    {
                        lblImageName.Text = "Unable to download: " + _imageName;
                        FlashControl1.MovieUrl = "~/WebControls/image-viewer.swf";
                    }
                }
                else
                {
                    FlashControl1.MovieUrl = string.Empty;
                }

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }

        }

        public void ClearImage()
        {
            _imageName = "";
            lblImageName.Text = "No media selected.";
            FlashControl1.MovieUrl = "~/WebControls/image-viewer.swf";
        }

        public void ChangeTargetID(string targetID)
        {
            //this.HoverMenuExtender1.OffsetX = 0;
            //this.HoverMenuExtender1.OffsetY = 0;
            //this.HoverMenuExtender1.PopupPosition = AjaxControlToolkit.HoverMenuPopupPosition.Center;
            //this.HoverMenuExtender1.TargetControlID = targetID;
        }

        protected void Panel1_PreRender(object sender, EventArgs e)
        {
        }

    }
}