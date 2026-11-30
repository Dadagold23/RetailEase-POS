using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using NEXTEP.Utility.ImageResizer;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Xml;
using System.Linq;
using System.Xml.Linq;
using System.Web.UI;
using Svg;
using System.Drawing.Imaging;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;
using NEXTEP.Gateway.Web.MediaManagement;

namespace NEXTEP.Gateway.Web.LocationMaintenance
{
    public partial class MenuImagesManagement : BasePage
    {
        #region page properties

        public const string MEDIA_TYPE = "MenuImages";
        private const int DESIRED_IMAGE_WIDTH = 600;
        private const int DESIRED_IMAGE_HEIGHT = 800;
        private const int MAX_FILE_SIZE = 5 * 1024 * 1024;
        private List<string> FileBadChars = new List<string> { "\"", "<", ">", "#", "%", "{", "}", "|", "\\", "^", "[", "]", "`", "’", "'", "(", ")" };
            
        public bool PreviewInMobileApp
        {
            get
            {
                if (ViewState["PreviewInMobileApp"] == null)
                {
                    ViewState["PreviewInMobileApp"] = false;
                }
                return (bool)ViewState["PreviewInMobileApp"];
            }
            set
            {
                ViewState["PreviewInMobileApp"] = value;
            }
        }

        public bool PreviewInOnlineOrdering
        {
            get
            {
                if (ViewState["PreviewInOnlineOrdering"] == null)
                {
                    ViewState["PreviewInOnlineOrdering"] = false;
                }
                return (bool)ViewState["PreviewInOnlineOrdering"];
            }
            set
            {
                ViewState["PreviewInOnlineOrdering"] = value;
            }
        }

        public IList<MenuImage> MenuImages
        {
            get
            {
                object obj = ViewState["MenuImages"];
                if (obj == null)
                {
                    obj = new List<MenuImage>();
                }
                return (IList<MenuImage>)obj;
            }
            set { ViewState["MenuImages"] = value; }
        }

        private List<FileToUpload> filesToUpload = new List<FileToUpload>();

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Common.API.Users.SetLastModule(User.Identity.Name, "LocationMenuImages");              
                GetMenuImagesFromDB();
                InitPreviewInAppButton();          
            }

            // Add confirmations to breadcrumb.
            SiteMapPath oSiteMapPath = (SiteMapPath)this.Master.FindControl("SiteMapPath");
            int i = 0;
            while (i < 5)
            {
                SiteMapNodeItem oBreadCrumb = (SiteMapNodeItem)oSiteMapPath.Controls[i];
                oBreadCrumb.Attributes.Add("onclick", "return confirm('Are you sure you want to leave? If you leave any changes you have not saved will be lost.');");
                i += 2;
            }
        }

        #region override base events

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get
            {
                //this doesn't matter because AllPermissionForView is being returned
                return Common.Enumerations.Permissions.LocationMaintenance_Access;
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {

        }

        #endregion

        #region page events

        /// <summary>
        /// upload images to theme
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!PublishUploadedImages())
                {
                    return;
                }

                HandlePanel(pnlList);
                grdMenuImages.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnHide_Click(object sender, EventArgs e)
        {
            HandlePanel(pnlList);
        }

        /// <summary>
        /// save data to DB
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string imagesXml = GetImagesXml();
            new Common.API.LocationMenuImages().SaveLocationMenuImages(CurrentCompany.CompanyId, CurrentLocation.LocationId, CurrentLocation.Theme.ThemeName, PreviewInMobileApp, PreviewInOnlineOrdering, imagesXml, CurrentUser.UserId);
            Response.Redirect("RevenueCenter.aspx");
        }

        protected void ImageUpload_FileUploaded(object sender, Telerik.Web.UI.FileUploadedEventArgs e)
        {
            try
            {
                //post back on cancel so don't move file around
                if (Request.Form["ctl00$cph$btnCancel"] != null)
                    return;

                if (e.UploadResult.ContentLength > 0)
                {
                    if (ValidateFileName(e))
                    {
                        SaveTempFileToLocal(e);                      
                    }
                    else
                    {
                        AddNotificationError(string.Format(Resources.ErrorMessages.Media_FileContainsBadChars, e.UploadResult.FileName));
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            Response.Redirect("RevenueCenter.aspx");
        }

        protected void btnAddImage_Click(object sender, EventArgs e)
        {
            imageUpload.FileFilters.Clear();
            imageUpload.FileFilters.Add(new Telerik.Web.UI.FileFilter("Location Menu Images", new string[] { "png", "jpg", "jpeg", "svg" }));
            HandlePanel(pnlAddImage);
        }

        protected void lnkPreviewInApp_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (TogglePreviewShowButton(lnkPreviewInApp, PreviewInMobileApp))
            {
                PreviewInMobileApp = !PreviewInMobileApp;
            }
        }

        protected void lnkPreviewInOnlineOrdering_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (TogglePreviewShowButton(lnkPreviewInOnlineOrdering, PreviewInOnlineOrdering)) 
            {
                PreviewInOnlineOrdering = !PreviewInOnlineOrdering;
            }
        }

        private bool TogglePreviewShowButton(ImageButton imageButton, bool flag)
        {
            if (flag == false && MenuImages.Count <= 0)
            {
                AddNotificationError("There are no images to display.");
                return false;
            }
            else if (flag == false && MenuImages.Count > 0 && !MenuImages.Any(img => img.Display == true))
            {
                AddNotificationError("There are no images to display. Please select at least one image to display.");
                return false;
            }
            else
            {
                SetShowPreviewButtonStatus(imageButton, (!flag).ToString().ToLower());
                return true;
            }
        }

        private void DisablePreviewShowButton()
        {
            if (PreviewInMobileApp)
            {
                PreviewInMobileApp = false;
                SetShowPreviewButtonStatus(lnkPreviewInApp, PreviewInMobileApp.ToString().ToLower());
            }

            if (PreviewInOnlineOrdering)
            {
                PreviewInOnlineOrdering = false;
                SetShowPreviewButtonStatus(lnkPreviewInOnlineOrdering, PreviewInOnlineOrdering.ToString().ToLower());
            }
        }

        #endregion

        #region private methods

        private bool ValidateFileName(FileUploadedEventArgs e)
        {
            return !FileBadChars.Any(x => e.UploadResult.FileName.Contains(x));
        }

        private void SaveTempFileToLocal(FileUploadedEventArgs e)
        {
            var path = Common.Process.TempFileCleanUp.GetProcess().CreateTempFileForMenuImages(CurrentLocation.LocationIdentifier, e.UploadResult.FileName);

            if (e.File.GetExtension().ToLower().Contains("svg"))
            {
                path = path.Substring(0, path.Length - 3) + "png";
                var svgDocument = SvgDocument.Open<SvgDocument>(e.File.InputStream);
                using (var bitmap = svgDocument.Draw())
                {
                    bitmap.Save(path, ImageFormat.Png);
                }
            }
            else
            {
                e.File.SaveAs(path, true);
            }

            filesToUpload.Add(new FileToUpload { FilePath = path, FileName = Path.GetFileName(path) });
        }

        private bool PublishUploadedImages()
        {
            if (IsReadOnly || base.MasterPage.NotificationPrompt.HasErrors)
            {
                return false;
            }

            try
            {
                foreach (var fileToUpload in filesToUpload)
                {
                    try
                    {
                        ResizeImage(fileToUpload);

                        
                        UploadFileInfo ufiFileInfo = new UploadFileInfo();

                        ufiFileInfo.Filename = Path.GetFileName(fileToUpload.FileName).Replace(Session.SessionID, string.Empty);
                        ufiFileInfo.DestPath = MEDIA_TYPE;
                        ufiFileInfo.SourcePath = fileToUpload.FilePath;

                        Common.API.Logger.Publish(Log.LogLevel.Informational, $"Publishing Menu Image: {CurrentLocation.LocationIdentifier}/{CurrentLocation.Theme.ThemeName}, {fileToUpload.FilePath}");

                        PublishFile(CurrentCompany.CompanyIdentifier, CurrentLocation.Theme.ThemeName, ufiFileInfo, CurrentUser.UserName);
                        if (!MenuImages.Any(x => x.ImageName.Equals(fileToUpload.FileName)))
                        {
                            MenuImages.Add(new MenuImage { ImageId = Guid.NewGuid().ToString(), ImageName = fileToUpload.FileName, ImageNumber = GetNewImageNumber() });
                        }
                    }
                    catch (Exception ex)
                    {
                        AddNotificationError($"Unable to upload the image {fileToUpload.FileName}, please try again! ex: {ex.ToString()}");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                Response.Redirect("~/Default.aspx?error=unabletouploadfile");
            }


            imageUpload.UploadedFiles.Clear(); 
            return true;
        }

        private static void PublishFile(string sCompanyIdentifier, string sTheme, UploadFileInfo ufiFileInfo, string userEmail)
        {
            Byte[] bytes = null;
            String fileContents = string.Empty;
            if (!ufiFileInfo.IsDelete)
            {
                bytes = File.ReadAllBytes(ufiFileInfo.SourcePath);
                fileContents = Convert.ToBase64String(bytes);
            }

            new SoftwareUpdateManagement().PublishMediaFile(new MediaFile()
            {
                CustomerIds = new string[] { sCompanyIdentifier },
                Theme = sTheme,
                FileName = ufiFileInfo.Filename,
                FilePath = ufiFileInfo.DestPath,
                SourceFilePath = ufiFileInfo.SourcePath,
                Contents = fileContents,
                IsDelete = ufiFileInfo.IsDelete,
                IsMobile = false,
                AppService = null,
                LastChangeUserEmail = userEmail
            });
        }


        private void ResizeImage(FileToUpload fileToUpload)
        {
            if (!fileToUpload.FileName.ToLower().EndsWith(".svg"))
            {
                System.Drawing.Image img = System.Drawing.Image.FromFile(fileToUpload.FilePath);

                if (((img.Width > DESIRED_IMAGE_WIDTH) || (img.Height > DESIRED_IMAGE_HEIGHT)) && (File.ReadAllBytes(fileToUpload.FilePath).Length > MAX_FILE_SIZE))
                {
                    ImageResizer ir = new ImageResizer();

                    // Default to 1 which is not a change at all
                    double ratio = 1;

                    if (ratio >= 1)
                    {
                        if (img.Width <= img.Height)
                        {
                            ratio = ((float)DESIRED_IMAGE_WIDTH / (float)img.Width);
                        }
                        else
                        {
                            ratio = ((float)DESIRED_IMAGE_HEIGHT / (float)img.Height);
                        }
                    }

                    if ((img.Width <= DESIRED_IMAGE_WIDTH) && (img.Height >= DESIRED_IMAGE_HEIGHT))
                    {
                        ratio = ((float)DESIRED_IMAGE_WIDTH / (float)img.Width);
                    }

                    if ((img.Width >= DESIRED_IMAGE_WIDTH) && (img.Height <= DESIRED_IMAGE_HEIGHT))
                    {
                        ratio = ((float)DESIRED_IMAGE_HEIGHT / (float)img.Height);
                    }

                    System.Drawing.Image ig = ir.ResizeImage(img, ratio);

                    img.Dispose();
                    img = null;

                    ig.Save(fileToUpload.FilePath);
                    ig.Dispose();
                    ig = null;
                }
                else
                {
                    img.Dispose();
                    img = null;
                }
            }           
        }

        protected void HandlePanel(Panel showPanel)
        {
            pnlAddImage.Visible = false;
            pnlList.Visible = false;
            showPanel.Visible = true;
        }

        private string GetImagesXml()
        {
            XmlDocument imagesXmlDoc = new XmlDocument();
            XmlElement rootElement = imagesXmlDoc.CreateElement("MENUIMAGES");
            imagesXmlDoc.AppendChild(rootElement);

            foreach (var image in MenuImages)
            {
                XmlElement tmpElement = imagesXmlDoc.CreateElement("MENUIMAGE");
                tmpElement.SetAttribute("imagenumber", image.ImageNumber);
                tmpElement.SetAttribute("imageid", Guid.NewGuid().ToString());
                tmpElement.SetAttribute("imagename", image.ImageName);
                tmpElement.SetAttribute("display", image.Display.ToString().ToLower());
                rootElement.AppendChild(tmpElement);
            }

            return imagesXmlDoc.OuterXml;
        }

        private string GetNewImageNumber()
        {
            int nextNumber = 1;
            if (MenuImages != null && MenuImages.Any())
            {
                int maxNumber = MenuImages.Count;
                nextNumber = maxNumber + 1;
            }
            return nextNumber.ToString();
        }

        private void ReOrderMenuImages()
        {
            for (int i = 0; i < MenuImages.Count; i++)
            {
                MenuImages[i].ImageNumber = (i + 1).ToString();
            }
        }

        private void GetMenuImagesFromDB()
        {
            IList<MenuImage> results = new List<MenuImage>();

            var menuImages = new Common.API.LocationMenuImages().GetLocationMenuImagesByLocationAndTheme(CurrentCompany.CompanyId, CurrentLocation.LocationId, CurrentLocation.Theme.ThemeName);

            PreviewInMobileApp = menuImages.PreviewInMobileApp;
            PreviewInOnlineOrdering = menuImages.PreviewInOnlineOrdering;

            if (!string.IsNullOrWhiteSpace(menuImages.ImagesXml) && menuImages.ImagesXml.Length > "<MENUIMAGES></MENUIMAGES>".Length)
            {
                System.IO.StringReader sr = new System.IO.StringReader(menuImages.ImagesXml);
                XmlReader reader = XmlTextReader.Create(sr);
                DataSet ds = new DataSet();
                ds.ReadXml(reader);

                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var imageNumber = dr["imagenumber"];
                        var imageId = dr["imageid"];
                        var imageName = dr["imagename"];
                        var display = dr["display"];

                        results.Add(
                            new MenuImage
                            {
                                ImageNumber = imageNumber != null ? imageNumber.ToString() : "",
                                ImageId = imageId != null ? imageId.ToString() : "",
                                ImageName = imageName != null ? imageName.ToString() : "",
                                Display = display != null ? Convert.ToBoolean(display) : false
                            }
                        );
                    }
                }
            }

            MenuImages = results;
        }

        private MenuImage GetMenuImage(IEnumerable<MenuImage> imagesToSearchIn, string imageId)
        {
            foreach (MenuImage image in imagesToSearchIn)
            {
                if (image.ImageId == imageId)
                {
                    return image;
                }
            }
            return null;
        }

        private void SetMenuImageDisplay(string imageId, bool display)
        {
            foreach (MenuImage image in MenuImages)
            {
                if (image.ImageId == imageId)
                {
                    image.Display = display;
                    break;
                }
            }
        }

        private void InitPreviewInAppButton()
        {
            SetShowPreviewButtonStatus(lnkPreviewInApp, PreviewInMobileApp.ToString().ToLower());
            SetShowPreviewButtonStatus(lnkPreviewInOnlineOrdering, PreviewInOnlineOrdering.ToString().ToLower());
        }

        private void SetShowPreviewButtonStatus(ImageButton imageButton, string currentValue)
        {
            imageButton.AlternateText = currentValue;

            if (imageButton.AlternateText.ToLower() == "true")
            {
                imageButton.ImageUrl = "~/Images/enable.png";
                imageButton.ToolTip = "On";
            }
            else
            {
                imageButton.ImageUrl = "~/Images/Disable.png";
                imageButton.ToolTip = "Off";
            }
        }

        #endregion

        #region RadGrid Events
        protected void grdMenuImages_OnRowDrop(object sender, GridDragDropEventArgs e)
        {
            try
            {
                GridDataItem dest = e.DestDataItem;
                if (dest == null)
                {
                    return;
                }
                IList<MenuImage> tmpMenuImages = MenuImages;
                MenuImage order = GetMenuImage(tmpMenuImages, (string)dest.GetDataKeyValue("ImageId"));
                int destinationIndex = tmpMenuImages.IndexOf(order);

                if (e.DropPosition == GridItemDropPosition.Above && dest.ItemIndex > e.DraggedItems[0].ItemIndex)
                {
                    destinationIndex -= 1;
                }
                if (e.DropPosition == GridItemDropPosition.Below && dest.ItemIndex < e.DraggedItems[0].ItemIndex)
                {
                    destinationIndex += 1;
                }
                List<MenuImage> ordersToMove = new List<MenuImage>();
                foreach (GridDataItem draggedItem in e.DraggedItems)
                {
                    MenuImage tmpOrder = GetMenuImage(tmpMenuImages, (string)draggedItem.GetDataKeyValue("ImageId"));
                    if (tmpOrder != null)
                    {
                        ordersToMove.Add(tmpOrder);
                    }
                }
                foreach (MenuImage orderToMove in ordersToMove)
                {
                    tmpMenuImages.Remove(orderToMove);
                    tmpMenuImages.Insert(destinationIndex, orderToMove);
                }
                for (int i = 0; i < tmpMenuImages.Count; i++)
                {
                    tmpMenuImages[i].ImageNumber = (i + 1).ToString();
                }
                MenuImages = tmpMenuImages;
                grdMenuImages.Rebind();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        protected void grdMenuImages_ItemCommand(object sender, GridCommandEventArgs e)
        {
            var currentImageId = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "Enable":
                    ImageButton btnEnable = (ImageButton)e.Item.FindControl("btnEnable");
                                    
                    if (btnEnable.AlternateText.ToLower() == "true")
                    {
                        if ((PreviewInMobileApp || PreviewInOnlineOrdering) && !MenuImages.Any(img => img.Display == true && img.ImageId != currentImageId))
                        {
                            AddNotificationError("Preview Menu Images has been disabled because there are no images to display.");
                            DisablePreviewShowButton();
                        }
                        SetMenuImageDisplay(currentImageId, false);
                    }
                    else
                    {
                        if (MenuImages.Count(x => x.Display) < 20)
                        {
                            SetMenuImageDisplay(currentImageId, true);                          
                        }
                        else
                        {
                            AddNotificationError("You have already selected 20 images to display.");
                        }
                    }

                    break;
                case "Delete":

                    if (PreviewInMobileApp || PreviewInOnlineOrdering)
                    {
                        var enabledImgs = MenuImages.Where(item => item.Display == true).Select(img => img);
                        if (enabledImgs != null && enabledImgs.Count() == 1 && enabledImgs.FirstOrDefault(x => x.Display == true && x.ImageId == currentImageId) != null)
                        {
                            AddNotificationError("Preview Menu Images has been disabled because there are no images to display.");
                            DisablePreviewShowButton();
                        }
                    }
                    var currentImage = MenuImages.FirstOrDefault(x => x.ImageId == currentImageId);
                    if (currentImage != null)
                    {
                        MenuImages.Remove(currentImage);
                        ReOrderMenuImages();
                    }
                    break;
                default:
                    break;
            }

            grdMenuImages.Rebind();
        }

        protected void grdMenuImages_PreRender(object sender, EventArgs e)
        {
            foreach (GridDataItem row in grdMenuImages.Items)
            {
                ImageButton btnEnable = (ImageButton)row["Enable"].FindControl("btnEnable");
                ImageButton btnRemove = (ImageButton)row["Remove"].FindControl("btnDeleteItem");

                if (btnEnable != null)
                {
                    if (btnEnable.AlternateText.ToLower() == "true")
                    {
                        btnEnable.ImageUrl = "~/Images/enable.png";
                        btnEnable.ToolTip = "On";
                    }
                    else
                    {
                        btnEnable.ImageUrl = "~/Images/Disable.png";
                        btnEnable.ToolTip = "Off";
                    }
                }

                if (btnRemove != null)
                {
                    btnRemove.OnClientClick = "return confirm('Are you sure you want to delete this image?');";
                }
            }
        }

        protected void grdMenuImages_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            grdMenuImages.DataSource = MenuImages;
        }

        #endregion

    }
}

    [Serializable]
    public class FileToUpload
    {
        public string FileName { get; set; }

        public string FilePath { get; set; }
    }

    [Serializable]
    public class MenuImage
    {
        public string ImageNumber { get; set; }

        public string ImageId { get; set; }

        public string ImageName { get; set; }

        public bool Display { get; set; }
    }