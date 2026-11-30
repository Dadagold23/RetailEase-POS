using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.WebControls
{

    public partial class ImageList : System.Web.UI.UserControl
    {
        public bool IsReadOnly { get; set; }
        public string CurrentCompanyIdentifier { get; set; }
        public string ThemeName { get; set; }
        public string CompanyId { get; set; }
        public string MediaType { get; set; }
        public bool Shared { get; set; }
        private bool _webmSupported = true;
        //private StringBuilder builder;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Browser.Type.Contains("InternetExplorer") || Request.Browser.Type.Contains("Safari"))
            {
                _webmSupported = false;  //WebM not support in IE 11 or Safari
            }
        }

        /// <summary>
        /// Load thumbnail images for media library
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="themeName"></param>
        /// <param name="companyIdentifier"></param>
        /// <param name="isReadOnly"></param>
        /// <param name="mediaType"></param>
        public void LoadImages(string companyId, string themeName, string companyIdentifier, bool isReadOnly,
            string mediaType, bool shared)
        {
            IsReadOnly = isReadOnly;
            CurrentCompanyIdentifier = companyIdentifier;
            ThemeName = themeName;
            CompanyId = companyId;
            MediaType = mediaType;
            Shared = shared;

            FileRepeater.Visible = false;
            ListEmptyMessage.Visible = true;

            if (themeName == "IMAGECATALOG")
            {
                LoadImagesFromFileSystem(mediaType);
                if (FileRepeater.HasControls())
                {
                    SetDeleteButtonsToHidden();
                }
            }
            else
            {
                LoadImagesFromApi();
                if (Shared)
                {
                    SetDeleteButtonsToHidden();
                }
            }
        }

        /// <summary>
        /// Cannot delete image catalog images
        /// </summary>
        private void SetDeleteButtonsToHidden()
        {
            foreach (RepeaterItem control in FileRepeater.Items)
            {
                Control imageDelete = control.FindControl("ImageDelete");
                if (imageDelete != null)
                {
                    imageDelete.Visible = false;
                }
            }
        }

        // <summary>
        // Load Image Catalog from file system
        // </summary>
        // <param name = "mediaType" ></ param >
        private void LoadImagesFromFileSystem(string mediaType)
        {
            string imageCatalogPath =
                Path.GetDirectoryName(Server.MapPath(Request.AppRelativeCurrentExecutionFilePath)) +
                $"\\ImageCatalog\\{mediaType}";

            if (!Directory.Exists(imageCatalogPath)) return;
            IList<MyImage> imageFileNames = new List<MyImage>();

            Directory.GetFiles(imageCatalogPath)
                .Where(x => Path.GetExtension(x) != ".db").ToList() //Windows creates .db files in file explorer in thumnail view
                .ForEach(fileName =>
                {
                    string relativePath = Request.AppRelativeCurrentExecutionFilePath.Replace("~", "");

                    string urlName =
                        Request.Url.ToString().Replace(relativePath, $"/Web/MediaManagement/ImageCatalog/{mediaType}/") +
                        Path.GetFileName(fileName);

                    imageFileNames.Add(new MyImage
                    {
                        ImageUrl = urlName,
                        ImageFileName = Path.GetFileName(fileName),
                        ItemIndex = 0,
                        VideoStyle = "display:none;",
                        ImageStyle = ""
                    });
                });

            ListEmptyMessage.Visible = false;
            FileRepeater.Visible = true;

            FileRepeater.DataSource = imageFileNames;

            FileRepeater.DataBind();
        }
        private void LoadImagesFromApi()
        {
            List<string> imageExtensions = new List<string> { ".JPG", ".JPE", ".BMP", ".GIF", ".PNG", ".SVG", ".WEBM", ".SWF" };
            DataView imageList = null;

            if (Shared)
            {
                imageList = Common.API.MediaManagement.GetSharedMedia(CompanyId, ThemeName, MediaType, true);
            }
            else
            {
                imageList = Common.API.MediaManagement.GetMedia(CompanyId, ThemeName, MediaType, "empty.swf");
            }
            IList<MyImage> imageFileNames = new List<MyImage>();
            if (imageList == null) return;

            string _ImageUrl = string.Empty;
            string _ImageFileName = string.Empty;
            string _FlashStyle = "display:none;";
            string _VideoStyle = "display:none;";
            string _ImageStyle = "display:none;";
            string _FlashPreviewUrl = string.Empty;
            string _VideoPreviewUrl = string.Empty;
            string _ImagePreviewUrl = string.Empty;
            string _AssetMediaType = string.Empty;
            string imageName = string.Empty;
            string encodedImageName = string.Empty;
            string extension = string.Empty;

            foreach (DataRowView rowView in imageList)
            {
                imageName = rowView.Row[0].ToString();
                encodedImageName = Base64Encode(HttpUtility.UrlEncode(Path.GetFileName(imageName), System.Text.Encoding.Default));
                FileRepeater.Visible = true;
                _ImageUrl = string.Empty;
                _FlashStyle = "display:none;";
                _VideoStyle = "display:none;";
                _ImageStyle = "display:none;";
                _FlashPreviewUrl = string.Empty;
                _VideoPreviewUrl = string.Empty;
                _ImagePreviewUrl = string.Empty;
                _AssetMediaType = string.Empty;

                extension = Path.GetExtension(imageName);

                if (imageExtensions.All(x => x != extension.ToUpper())) //Not a known Content Type
                {
                    _ImageUrl = "../../Images/preview-unavailable.jpg";
                    _ImageStyle = "";
                }
                else
                {
                    switch (extension.ToLower())
                    {
                        case ".swf":
                            _ImageUrl = "../../Images/playvideo.png";
                            _FlashPreviewUrl = $"{Request.Url.ToString().Split(new string[] { "Web" }, StringSplitOptions.None)[0]}mediaapi/getimage/{encodedImageName}/{ThemeName}/{CurrentCompanyIdentifier}/{MediaType}/{Shared.ToString().ToLower()}";
                            _AssetMediaType = "application/x-shockwave-flash";
                            _FlashStyle = string.Empty;
                            break;
                        case ".svg":
                            Web.MediaManagement.MediaApi mediaAPI = new Web.MediaManagement.MediaApi();
                            Stream s = null;
                            s = mediaAPI.GetImage(encodedImageName, ThemeName, CurrentCompanyIdentifier, MediaType, Shared.ToString().ToLower());
                            string svgXML = "";
                            string svgPreviewXML = "";
                            using (var reader = new StreamReader(s, Encoding.UTF8))
                            {
                                svgXML = reader.ReadToEnd();
                            }

                            if (svgXML.StartsWith("<svg ")) //No header
                            {
                                svgXML = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""no""?>" + svgXML;
                            }

                            XmlDocument svgXMLDoc = new XmlDocument();
                            svgXMLDoc.LoadXml(svgXML);
                            svgXMLDoc.DocumentElement.SetAttribute("width", "200px");
                            svgXMLDoc.DocumentElement.SetAttribute("height", "100px");
                            svgXMLDoc.DocumentElement.SetAttribute("preserveAspectRatio", "xMidYMid meet");

                            svgXML = WriteSVGFileData(svgXMLDoc, false);

                            svgXMLDoc.DocumentElement.SetAttribute("width", "100%");
                            svgXMLDoc.DocumentElement.SetAttribute("height", "272px");
                            svgXMLDoc.DocumentElement.SetAttribute("preserveAspectRatio", "xMidYMid meet");

                            svgPreviewXML = WriteSVGFileData(svgXMLDoc, true);

                            _ImageUrl = "data:image/svg+xml;utf8," + svgXML;
                            _ImagePreviewUrl = svgPreviewXML;
                            _AssetMediaType = "image/svg+xml";
                            _ImageStyle = string.Empty;
                            break;
                        case ".webm":
                            if (!_webmSupported)
                            {
                                _ImageUrl = "../../Images/videonotcomp_browser.png";
                                _VideoPreviewUrl = string.Empty;
                                _AssetMediaType = string.Empty;
                                _VideoStyle = string.Empty;
                            }
                            else
                            {
                                _ImageUrl = "../../Images/playvideo.png";
                                _VideoPreviewUrl = $"{Request.Url.ToString().Split(new string[] { "Web" }, StringSplitOptions.None)[0]}mediaapi/getimage/{encodedImageName}/{ThemeName}/{CurrentCompanyIdentifier}/{MediaType}/{Shared.ToString().ToLower()}";
                                _AssetMediaType = "video/webm";
                                _VideoStyle = string.Empty;
                            }
                            break;
                        default:  //JPG, PNG, GIF
                            _ImageUrl = $"{Request.Url.ToString().Split(new string[] { "Web" }, StringSplitOptions.None)[0]}mediaapi/getimage/{encodedImageName}/{ThemeName}/{CurrentCompanyIdentifier}/{MediaType}/{Shared.ToString().ToLower()}";
                            _ImagePreviewUrl = $"{Request.Url.ToString().Split(new string[] { "Web" }, StringSplitOptions.None)[0]}mediaapi/getimage/{encodedImageName}/{ThemeName}/{CurrentCompanyIdentifier}/{MediaType}/{Shared.ToString().ToLower()}";
                            _ImageStyle = string.Empty;
                            break;
                    }

                }
                MyImage mi = new MyImage
                {
                    ImageUrl = _ImageUrl,
                    ImageFileName = imageName,
                    CurrentCompanyIdentifier = CurrentCompanyIdentifier,
                    ImagePreviewUrl = _ImagePreviewUrl,
                    VideoPreviewUrl = _VideoPreviewUrl,
                    FlashPreviewUrl = _FlashPreviewUrl,
                    AssetMediaType = _AssetMediaType,
                    FlashStyle = _FlashStyle,
                    VideoStyle = _VideoStyle,
                    ImageStyle = _ImageStyle
                };
                imageFileNames.Add(mi);
            }

            ListEmptyMessage.Visible = false;
            FileRepeater.Visible = true;

            FileRepeater.DataSource = imageFileNames;

            FileRepeater.DataBind();
        }

        private static string Base64Encode(string plainText)
        {
            byte[] plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        protected void ImageDelete_Command(object sender, CommandEventArgs e)
        {
            RemoveFile(e.CommandArgument.ToString().Split(',')[0], e.CommandArgument.ToString().Split(',')[1]);
            LoadImagesFromApi();
        }

        private void RemoveFile(string fileName, string currentCompanyIdentifier)
        {
            if (IsReadOnly) return;
            PublishSoftwareUpdate oWebService = new PublishSoftwareUpdate();
            oWebService.DeleteFile(currentCompanyIdentifier, Session["ThemeName"].ToString(), FileType.Media,
                Session["MediaType"].ToString(), fileName);

            FileTransferStream file = new FileTransferStream();
            file.fileName = ("DELETE-" + fileName);
            file.folderPath = Session["MediaType"].ToString();
            byte[] emptyFile = new byte[2];
            file.fileData = emptyFile;

            PublishSoftwareUpdateWse update = new PublishSoftwareUpdateWse();
            update.RequireMtom = true;
            update.PublishFile(currentCompanyIdentifier, Session["ThemeName"].ToString(), FileType.Media, file);
            Response.Redirect(HttpContext.Current.Request.Url.AbsoluteUri);
        }
        private string WriteSVGFileData(XmlDocument svgXMLDoc, bool previewIamge)
        {
            string svgXML = "";
            using (StringWriter stringWriter = new StringWriter())
            using (XmlWriter xmlTextWriter = XmlWriter.Create(stringWriter))
            {
                svgXMLDoc.WriteTo(xmlTextWriter);
                xmlTextWriter.Flush();
                svgXML = stringWriter.GetStringBuilder().ToString();
            }
            return svgXML;
        }
    }

    /// <summary>
    /// Used by web for to house  details of image to display.
    /// </summary>
    public class MyImage
    {
        public string CurrentCompanyIdentifier { get; set; }
        public string ImageUrl { get; set; }
        public string ImagePreviewUrl { get; set; }
        public string VideoPreviewUrl { get; set; }
        public string FlashPreviewUrl { get; set; }
        public string ImageFileName { get; set; }
        public string AssetMediaType { get; set; }
        public int ItemIndex { get; set; }
        public string VideoStyle { get; set; }
        public string ImageStyle { get; set; }
        public string FlashStyle { get; set; }
    }
}