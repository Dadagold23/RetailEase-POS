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
    public partial class ImagePopUpPreview : System.Web.UI.UserControl
    {
        private bool _webmSupported = true;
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
                if (Request.Browser.Type.Contains("InternetExplorer") || Request.Browser.Type.Contains("Safari"))
                {
                    _webmSupported = false;  //WebM not support in IE 11 or Safari
                }
                //always render the movie if the Image is set
                if (ImageName.Length > 0)
                {
                    LoadPreview();
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private void LoadPreview()
        {
            try
            {
                string extension = string.Empty;
                string fileName = string.Empty;
                //get the file if the temp image isn't set...
                this.imgSVG.Src = string.Empty;
                this.imgSVG.Visible = false;
                this.imgRaster.Src = string.Empty;
                this.imgRaster.Visible = false;
                this.videoPreviewer.Src = string.Empty;
                this.videoPreviewer.Attributes["type"] = string.Empty;
                this.videoPreviewer.Visible = false;
                this.FlashControl1.MovieUrl = string.Empty;
                this.FlashControl1.Visible = false;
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

                    if (ImageName.ToLower().StartsWith("shared\\"))
                    {
                        stream = update.DownloadSharedFile(customerID, themeName, FileType.Media, "Images", ImageName.Remove(0, 7));
                    }
                    else
                    {

                        stream = update.DownloadFile(customerID, themeName, FileType.Media, "Images", ImageName);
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
                    switch (extension.ToLower())
                    {
                        case ".swf":
                            this.FlashControl1.MovieUrl = "~/WebControls/image-viewer.swf";
                            this.FlashControl1.FlashVarsCollection.Add(new FlashVarItem("mediaurl", TempImageUrl));
                            this.FlashControl1.Visible = true;
                            break;
                        case ".svg":
                            string svgXML = "";
                            using (var reader = new StreamReader(fileName, Encoding.UTF8))
                            {
                                svgXML = reader.ReadToEnd();
                            }
                            if (svgXML.StartsWith("<svg ")) //No header
                            {
                                svgXML = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""no""?>" + svgXML;
                            }

                            XmlDocument svgXMLDoc = new XmlDocument();
                            svgXMLDoc.LoadXml(svgXML);
                            svgXMLDoc.DocumentElement.SetAttribute("width", "320px");
                            svgXMLDoc.DocumentElement.SetAttribute("height", "240px");
                            svgXMLDoc.DocumentElement.SetAttribute("preserveAspectRatio", "xMidYMid meet");

                            using (StringWriter stringWriter = new StringWriter())
                            using (XmlWriter xmlTextWriter = XmlWriter.Create(stringWriter))
                            {
                                svgXMLDoc.WriteTo(xmlTextWriter);
                                xmlTextWriter.Flush();
                                svgXML = stringWriter.GetStringBuilder().ToString();
                            }

                            svgXML = svgXML.Replace("\"", "\'");
                            this.imgSVG.Src = string.Format("data:image/svg+xml,{0}", svgXML);
                            this.imgSVG.Visible = true;
                            break;
                        case ".webm":
                            if (!_webmSupported)
                            {
                                this.imgRaster.Src = "~/Images/videonotcomp_browser.png";
                                this.imgRaster.Visible = true;
                            }
                            else
                            {
                                this.videoPreviewer.Src = TempImageUrl;
                                this.videoPreviewer.Attributes["type"] = "video/webm";
                                this.videoPreviewer.Visible = true;
                            }
                            break;
                        default: //JPG, PNG, GIF...
                            this.imgRaster.Src = TempImageUrl;
                            this.imgRaster.Visible = true;
                            break;
                    }
                }

            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        public void ChangeTargetID(string targetID)
        {
            this.HoverMenuExtender1.OffsetX = 0;
            this.HoverMenuExtender1.OffsetY = 0;
            this.HoverMenuExtender1.PopupPosition = AjaxControlToolkit.HoverMenuPopupPosition.Center;
            this.HoverMenuExtender1.TargetControlID = targetID;
        }

        protected void Panel1_PreRender(object sender, EventArgs e)
        {
        }

        private static Stream GetStreamFromUrl(string url)
        {
            byte[] imageData = null;

            using (var wc = new System.Net.WebClient())
                imageData = wc.DownloadData(url);

            return new MemoryStream(imageData);
        }

        private static string Base64Encode(string plainText)
        {
            byte[] plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

    }
}