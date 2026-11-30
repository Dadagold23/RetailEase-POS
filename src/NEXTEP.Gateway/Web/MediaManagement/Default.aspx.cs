using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using NEXTEP.Utility.ImageResizer;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.Script.Services;
using System.Xml;

namespace NEXTEP.Gateway.Web.MediaManagement
{
	public partial class Default : BasePage
	{
		private const int DESIRED_IMAGE_WIDTH = 300;
		private const int DESIRED_IMAGE_HEIGHT = 200;
		private const int MAX_FILE_SIZE = 500000;

        private List<string> _filesToUpload = new System.Collections.Generic.List<string>(1);
        
        public override bool AllowCompanyChange
		{
			get
			{
				return true;
			}
		}

		protected void Page_Load(object sender, EventArgs e)
		{
            if (!Page.IsPostBack)
			{
                if (!CurrentUser.IsNEXTEPUser)
                {
                    ddlMediaType.Items.Remove("Other");
                    ddlMediaType.Items.Remove("Sounds");
                }
				// Only set to null if there is not a MediaType
				// already set.
				if (Session["MediaType"] == null)
                {
                    Session["MediaType"] = "Images";

					ddlMediaType.Text = "Images";
                }
				else
				{
					if (ddlMediaType.Items.Count > 0)
					{
						ListItem li = ddlMediaType.Items.FindByValue(Session["MediaType"].ToString());

						if (li != null)
						{
							ddlMediaType.ClearSelection();
							ddlMediaType.SelectedValue = li.Value;
						}
					}
				}

				Common.API.Users.SetLastModule(User.Identity.Name, "MediaManagement");

                InitControls();

			    if (Session["ThemeName"].ToString() == "IMAGECATALOG")
			    {
                    AddImageCatalog();
			    }
			    else
			    {
			        AddMediaTypes();
			    }
				imageUpload.TemporaryFolder = Server.MapPath("~") + "\\UploadedMedia\\";
                Session["WebmSupport"] = true;

                btnTestThemeRefresh.Visible = (CurrentUser.GetRights(Common.Enumerations.Permissions.CustomerMaintenance_Access) == Common.Enumerations.PermissionRights.Full);
            }
        }

        /// <summary>
        /// Add Mediatypes for Image Library to media type dropdown
        /// </summary>
	    private void AddImageCatalog()
        {
            string imageCatalogPath = Path.GetDirectoryName(Server.MapPath(Request.AppRelativeCurrentExecutionFilePath)) +
                                      @"\ImageCatalog";

            ddlMediaType.Items.Clear();

            if (Directory.Exists(imageCatalogPath)) {
                Directory.GetDirectories(imageCatalogPath)
                    .ToList()
                    .ForEach(
                        directory =>
                        {
                            ddlMediaType.Items.Add(new ListItem(Path.GetFileName(directory), Path.GetFileName(directory)));
                        });

                if (ddlMediaType.Items.Count > 0)
                {
                    ddlMediaType.Items[0].Selected = true;
                    Session["MediaType"] = ddlMediaType.Items[0].Value;
                }

                BindMedia();
            }
        }
	    private void AddMediaTypes()
        {
            ddlMediaType.Items.Clear();
            ddlMediaType.Items.Add(new ListItem("Images", "Images"));
	        if (Modules.GetDataBaseType(base.CompanyId) == Modules.DataBaseType.Kiosk)
	        {
	            ddlMediaType.Items.Add(new ListItem("Menu Board Images", "MenuBoardImages"));
	        }
	        ddlMediaType.Items.Add(new ListItem("Shared Images", "SharedImages"));
            ddlMediaType.Items.Add(new ListItem("Ads", "Banners"));
            ddlMediaType.Items.Add(new ListItem("Other", "Other"));
            ddlMediaType.Items.Add(new ListItem("Coupons", "Coupons"));
            ddlMediaType.Items.Add(new ListItem("Videos", "Videos"));
            ListItem li = ddlMediaType.Items.FindByValue(Session["MediaType"].ToString());

            if (li != null)
            {
                ddlMediaType.ClearSelection();
                ddlMediaType.SelectedValue = li.Value;
            }
            else
            {
                ddlMediaType.Items[0].Selected = true;
                Session["MediaType"] = ddlMediaType.Items[0].Value;
            }
            BindMedia();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
		{
			try
			{
				PublishUploadedMedia();

				imageUpload.UploadedFiles.Clear();
                buildInitialImageHtml(ddlMediaType.Text, bool.Parse(HttpContext.Current.Session["WebmSupport"].ToString()));
            }
            catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		protected void imageUpload_FileUploaded(object sender, Telerik.Web.UI.FileUploadedEventArgs e)
		{
			try
			{
				//post back on cancel so don't move file around
				if (Request.Form["ctl00$cph$btnCancel"] != null)
					return;

				if (e.UploadResult.ContentLength > 0)
				{

					if (e.UploadResult.FileName.Contains("\"") ||
							e.UploadResult.FileName.Contains("<") ||
							e.UploadResult.FileName.Contains(">") ||
							e.UploadResult.FileName.Contains("#") ||
							e.UploadResult.FileName.Contains("%") ||
							e.UploadResult.FileName.Contains("{") ||
							e.UploadResult.FileName.Contains("}") ||
							e.UploadResult.FileName.Contains("|") ||
							e.UploadResult.FileName.Contains("\\") ||
							e.UploadResult.FileName.Contains("^") ||
							e.UploadResult.FileName.Contains("[") ||
							e.UploadResult.FileName.Contains("]") ||
							e.UploadResult.FileName.Contains("`") ||
                            e.UploadResult.FileName.Contains("’") ||
                            e.UploadResult.FileName.Contains("'") ||
                            e.UploadResult.FileName.Contains("(") ||
                            e.UploadResult.FileName.Contains(")"))

                    {
						AddNotificationError(string.Format(Resources.ErrorMessages.Media_FileContainsBadChars, e.UploadResult.FileName));
					}
					else
					{
                        string path = Common.Process.TempFileCleanUp.GetProcess().CreateTempFileForSession(Session.SessionID, e.UploadResult.FileName, false);

						e.File.SaveAs(path, true);

                        _filesToUpload.Add(path);
					}
				}
			}
			catch (Exception ex)
			{
				HandleException(ex);
			}
		}

		public override void CompanyChanged()
		{
			InitControls();
		}

		public override void LocationChanged()
		{
			//anything to do here? media is done at the comany/theme level.
		}

		private void InitControls()
		{
            BindThemes();
		}

        private void BindThemes()
        {
            try
            {
                DataSet ds = new DataSet();
                if (CurrentUser.HasCustomerMaintenanceAccess())
                {
                    ds = Themes.GetThemes(CompanyId);
                }
                else
                {
                    ds = Themes.GetThemesByUserId(CompanyId, Session["UserId"].ToString());
                }
                ddlThemeSelector.DataSource = ds.Tables[0];
                ddlThemeSelector.DataValueField = "ThemeName";
                ddlThemeSelector.DataTextField = "Description";
                ddlThemeSelector.DataBind();
                ds.Dispose();

                //todo
                ddlThemeSelector.Items.Insert(0, new ListItem("Image Catalog", "IMAGECATALOG"));

                if (Session["ThemeName"] != null)
                {
                    ListItem item = ddlThemeSelector.Items.FindByValue(Session["ThemeName"].ToString());
                    if (item != null)
                    {
                        ddlThemeSelector.SelectedValue = item.Value;
                    }
                    else
                    {
                        if (ddlThemeSelector.Items.Count > 0)
                            Session["ThemeName"] = ddlThemeSelector.Items[0].Value;
                    }
                }
                else
                {
                    if (ddlThemeSelector.Items.Count > 0)
                        Session["ThemeName"] = ddlThemeSelector.Items[0].Value;
                }


                BindMedia();
            }
            catch (Exception e)
            {
                Logger.Publish(e);
            }
        }

        protected void HandlePanel(Panel showPanel)
        {
            pnlAddMedia.Visible = false;
            pnlList.Visible = false;

            showPanel.Visible = true;
        }

        protected void ddlThemeSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["ThemeName"] = ddlThemeSelector.SelectedValue;

            if (Session["ThemeName"].ToString() == "IMAGECATALOG")
            {
                AddImageCatalog();
            }
            else
            {
                AddMediaTypes();
            }

            BindMedia();
        }

        private void ListImages(string mediaType, bool shared)
        {
            buildInitialImageHtml(mediaType, bool.Parse(HttpContext.Current.Session["WebmSupport"].ToString()));
        }

		private void RemoveFile(string fileName)
		{
			if (IsReadOnly) return;

            UploadFileInfo ufiFileInfo = new UploadFileInfo();

            ufiFileInfo.IsDelete = true;
            ufiFileInfo.Filename = fileName;
            ufiFileInfo.DestPath = Session["MediaType"].ToString();
            ufiFileInfo.SourcePath = "";

            PublishFile(CurrentCompany.CompanyIdentifier, Session["ThemeName"].ToString(), ufiFileInfo, CurrentUser.UserName);

            BindMedia();
		}

		private void BindMedia()
		{
            if (Session["ThemeName"].ToString() == "IMAGECATALOG")
            {
                btnAddMedia.Visible = false;
                spnDeleteItems.Visible = false;
            }
            else
            {
                btnAddMedia.Visible = true;
                spnDeleteItems.Visible = true;
            }
        }


        protected void btnAddMedia_Click(object sender, EventArgs e)
		{
			try
			{
				if (IsReadOnly) return;

				switch (Session["MediaType"].ToString().ToLower())
				{
					case "banners":
						imageUpload.FileFilters.Clear();
						imageUpload.FileFilters.Add(new Telerik.Web.UI.FileFilter("Ads", new string[] { "jpg", "png", "flv", "swf", "f4v", "mov", "mp4", "webm", "svg" }));
						break;
					case "other":
						imageUpload.FileFilters.Clear();
						imageUpload.FileFilters.Add(new Telerik.Web.UI.FileFilter("Other", new string[] { "jpg", "swf", "png", "gif", "webm", "svg" }));
						break;
					case "coupons":
						imageUpload.FileFilters.Clear();
						imageUpload.FileFilters.Add(new Telerik.Web.UI.FileFilter("Coupons", new string[] { "gif", "svg", "webm" }));
						break;
					case "images":
						imageUpload.FileFilters.Clear();
						imageUpload.FileFilters.Add(new Telerik.Web.UI.FileFilter("Images", new string[] { "jpg", "swf", "png", "gif", "svg", "webm" }));
						break;
					case "sounds":
						imageUpload.FileFilters.Clear();
						imageUpload.FileFilters.Add(new Telerik.Web.UI.FileFilter("Sounds", new string[] { "swf" }));
						break;
					case "videos":
						imageUpload.FileFilters.Clear();
						imageUpload.FileFilters.Add(new Telerik.Web.UI.FileFilter("Videos", new string[] { "flv", "swf", "f4v", "mov", "mp4", "webm" }));
						break;
					case "menuboardimages":
						imageUpload.FileFilters.Clear();
						imageUpload.FileFilters.Add(new Telerik.Web.UI.FileFilter("Menu Board Images", new string[] { "jpg", "swf", "png", "gif", "svg", "webm" }));
						break;
				}


				HandlePanel(pnlAddMedia);
            }
            catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
			}
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            HandlePanel(pnlList);
        }

        protected void btnThemeRefresh_Click(object sender, EventArgs e)
        {
            string message = string.Format("<THEMEREFRESH customercode=\"{0}\" theme=\"{1}\" />", CurrentCompany.CompanyIdentifier, CurrentLocation.Theme.ThemeName);
            NEXTEP.Gateway.Common.Utilities.LicensingUtility.SendCommandToAdminService(CurrentCompany.CompanyIdentifier, CurrentLocation.LocationIdentifier, CurrentLocation.ThemeId, "ThemeRefresh", message);
        }

        private void PublishUploadedMedia()
		{
			if (IsReadOnly) return;

			if (base.MasterPage.NotificationPrompt.HasErrors)
				return;

            try
			{
              foreach(string fileTopUpload in _filesToUpload)
				{
					try
					{
                       if (!(CurrentUser.IsNEXTEPUser) && (fileTopUpload.ToUpper().EndsWith(".SWF")))
                        {
                            AddNotificationError("Files with extension" + " .SWF " + " are not allowed");
                            return;
                        }
                        // Only resize if they are images and not swf files
                        if ((fileTopUpload.ToUpper().EndsWith(".SWF") == false) && ddlMediaType.Text.ToUpper().Contains("IMAGES"))
                        {
                            System.Drawing.Image img = System.Drawing.Image.FromFile(fileTopUpload);

                            if (((img.Width > DESIRED_IMAGE_WIDTH) || (img.Height > DESIRED_IMAGE_HEIGHT)) && (File.ReadAllBytes(fileTopUpload).Length > MAX_FILE_SIZE))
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

                                ig.Save(fileTopUpload);
                                ig.Dispose();
                                ig = null;
                            }
                            else
                            {
                                img.Dispose();
                                img = null;
                            }

                        }

                        UploadFileInfo ufiFileInfo = new UploadFileInfo();

                        ufiFileInfo.Filename = Path.GetFileName(fileTopUpload).Replace(Session.SessionID, string.Empty);
                        ufiFileInfo.DestPath = Session["MediaType"].ToString();
                        ufiFileInfo.SourcePath = fileTopUpload;

                        PublishFile(CurrentCompany.CompanyIdentifier, Session["ThemeName"].ToString(), ufiFileInfo, CurrentUser.UserName);
                        
					}
					catch (Exception ex)
					{
						string x = ex.Message;
					}
				}

			}
			catch (Exception ex)
			{
				Common.API.Logger.Publish(ex);
				Response.Redirect("~/Default.aspx?error=unabletouploadfile");
			}

			//re-bind data grid
			BindMedia();
            HandlePanel(pnlList);
        }

		protected override Common.Enumerations.Permissions RequiredPermissionForView
		{
			get { return Common.Enumerations.Permissions.MediaManagement_Access; }
		}

		protected void ddlMediaType_SelectedIndexChanged(object sender, EventArgs e)
		{
			Session["MediaType"] = ddlMediaType.SelectedValue;

            BindMedia();
		}

		protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
		{
			btnAddMedia.Visible = (rights != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);
		}

		protected override NEXTEP.Gateway.Common.Enumerations.PermissionRights PageRights()
		{
			btnAddMedia.Visible = (base.PageRights() != NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly);

			//always read only when viewing shared images.
			if (ddlMediaType.SelectedItem?.Value != null && ddlMediaType.SelectedItem.Value == "SharedImages")
			{
				if (base.PageRights() != NEXTEP.Gateway.Common.Enumerations.PermissionRights.None)
				{
					btnAddMedia.Visible = false;
					return NEXTEP.Gateway.Common.Enumerations.PermissionRights.ReadOnly;
				}
			}

			return base.PageRights();
        }

        [WebMethod]
        [ScriptMethod]
        public static string buildInitialImageHtml(string mediaType, bool webmSupport, string viewMode = "ViewImages")
        {
            HttpContext.Current.Session["WebmSupport"] = webmSupport;
            DataView dvImageList = null;
            StringBuilder sb = new StringBuilder();
            bool shared = false;
            string themeName = string.Empty;
            string companyId = string.Empty;
            string reqUrl = HttpContext.Current.Request.Url.AbsoluteUri;

            if (mediaType.Equals("SharedImages"))
            {
                shared = true;
            }
            themeName = HttpContext.Current.Session["ThemeName"].ToString();
            companyId = HttpContext.Current.Session["CompanyId"].ToString();
            if (themeName.Equals("IMAGECATALOG"))
            {
                dvImageList = getFileListFromDrive(mediaType);
            }
            else if (shared)
            {
                dvImageList = Common.API.MediaManagement.GetSharedMedia(companyId, themeName, mediaType, true);
            }
            else
            {
                dvImageList = Common.API.MediaManagement.GetMedia(companyId, themeName, mediaType, "empty.swf");
            }
            if (dvImageList != null && dvImageList.Count > 0)
            {
                int currentImageNumber = 1;
                int currentLeftNumber = 1;
                string currentCompanyIdentifier;

                DataTable dtImageList = dvImageList.ToTable();
                IEnumerable<DataRow> firstImagesData = dtImageList.AsEnumerable().Skip(0).Take(9);
                DataTable dtFirstImages = firstImagesData.CopyToDataTable();
                Company company = Company.GetCompany(companyId);
                currentCompanyIdentifier = company.CompanyIdentifier;

                switch (viewMode)
                {
                    case "ViewImages":
                        sb.Append("<div class=\"row\">");
                        foreach (DataRow drMedia in dtFirstImages.Rows)
                        {
                            sb.Append(createImageHtml(reqUrl, drMedia[0].ToString(), themeName, mediaType, currentCompanyIdentifier, currentImageNumber, shared, false, webmSupport));

                            currentImageNumber += 1;
                            if (currentImageNumber == currentLeftNumber + 3)
                            {
                                sb.Append("</div>");
                                sb.Append("<div class=\"row\">");
                                currentLeftNumber = currentImageNumber;
                            }
                        }
                        sb.Append("</div>"); //End Row

                        IEnumerable<DataRow> remainingImagesData = null;
                        if (dtImageList.Rows.Count > 9)
                        {
                            remainingImagesData = dtImageList.AsEnumerable().Skip(9);
                            DataTable dtReminingImages = remainingImagesData.CopyToDataTable();
                            sb.Append("<div class=\"row\">");
                            foreach (DataRow drMedia in dtReminingImages.Rows)
                            {
                                sb.Append(createImageHtml(reqUrl, drMedia[0].ToString(), themeName, mediaType, currentCompanyIdentifier, currentImageNumber, shared, true, webmSupport));
                                currentImageNumber += 1;
                                if (currentImageNumber == currentLeftNumber + 3)
                                {
                                    sb.Append("</div>");
                                    sb.Append("<div class=\"row\">");
                                    currentLeftNumber = currentImageNumber;
                                }
                            }
                            sb.Append("</div>"); //End Row
                        }
                        break;
                    case "ViewSelect":
                        sb.Append("<div class=\"row\">");
                        foreach (DataRow drMedia in dtImageList.Rows)
                        {
                            sb.Append(createSelectHtml(drMedia[0].ToString(), mediaType, currentCompanyIdentifier, currentImageNumber));
                            currentImageNumber += 1;
                            if (currentImageNumber == currentLeftNumber + 4)
                            {
                                sb.Append("</div>");
                                sb.Append("<div class=\"row\">");
                                currentLeftNumber = currentImageNumber;
                            }
                        }
                        sb.Append("</div>"); //End Row
                        break;
                }
            }
            return sb.ToString();
        }

        [WebMethod]
        [ScriptMethod]
        public static bool deleteImage(string imageData)
        {
            bool imageDeleted = true;
            try
            {
                char[] delimiterChars = { ',' };
                string[] id = imageData.Split(delimiterChars);
                string fileName = id[0];
                string companyIdentifier = id[1];

                UploadFileInfo ufiFileInfo = new UploadFileInfo();

                ufiFileInfo.IsDelete = true;
                ufiFileInfo.Filename = fileName;
                ufiFileInfo.DestPath = HttpContext.Current.Session["MediaType"].ToString();
                ufiFileInfo.SourcePath = "";

                PublishFile(companyIdentifier, HttpContext.Current.Session["ThemeName"].ToString(), ufiFileInfo, HttpContext.Current.Session["UserName"].ToString());
            }
            catch (Exception ex)
            {
                imageDeleted = false;
                Log.Logger.Publish(ex);
            }
            return imageDeleted;
        }

        [WebMethod]
        [ScriptMethod]
        public static bool deleteImagesBulk(List<string> imageDataArray)
        {
            bool overallResult = true;
            foreach (string imageData in imageDataArray)
            {
                Log.Logger.Publish(Log.LogLevel.Informational,  $"Bulk Delete Data: {imageData}");
                if (!deleteImage(imageData))
                {
                    overallResult = false;
                }
            }
            return overallResult;
        }

        private static string createImageHtml(string reqUrl, string imageName, string themeName, string mediaType, string currentCompanyIdentifier, int currentImageNumber, bool shared, bool emptyImages, bool webmSupport)
        {
            bool fromFileSystem = false;
            if (HttpContext.Current.Session["ThemeName"].ToString().Equals("IMAGECATALOG"))
            {
                fromFileSystem = true;
            }
            StringBuilder sbImage = new StringBuilder();
            string _ImageUrl = string.Empty;
            string _ImageFileName = string.Empty;
            string _FlashStyle = "display:none;";
            string _VideoStyle = "display:none;";
            string _ImageStyle = "display:none;";
            string _FlashPreviewUrl = string.Empty;
            string _VideoPreviewUrl = string.Empty;
            string encodedImageName = string.Empty;
            string extension = string.Empty;
            string _toolTipHtml = string.Empty;
            string _imgTag = string.Empty;
            List<string> _imageExtensions = new List<string> { ".JPG", ".JPE", ".BMP", ".GIF", ".PNG", ".SVG", ".WEBM", ".SWF", ".TIF" };

            encodedImageName = Base64Encode(HttpUtility.UrlEncode(Path.GetFileName(imageName), Encoding.Default));
            _ImageUrl = string.Empty;
            _FlashStyle = "display:none;";
            _VideoStyle = "display:none;";
            _ImageStyle = "display:none;";
            _FlashPreviewUrl = string.Empty;
            _VideoPreviewUrl = string.Empty;
            _toolTipHtml = string.Empty;

            extension = Path.GetExtension(imageName);
            if (_imageExtensions.All(x => x != extension.ToUpper())) //Not a known Content Type
            {
                Log.Logger.Publish(Log.LogLevel.Debug, string.Format("Unknown content type: {0}", extension));
            }
            else
            {
                switch (extension.ToLower())
                {
                    case ".swf":
                        _ImageUrl = "../../Images/playvideo.png";
                        _FlashPreviewUrl = $"{reqUrl.ToString().Split(new string[] { "Web" }, StringSplitOptions.None)[0]}mediaapi/getimage/{encodedImageName}/{themeName}/{currentCompanyIdentifier}/{mediaType}/{shared.ToString().ToLower()}";
                        _FlashStyle = string.Empty;
                        _toolTipHtml = buildToolTip(currentImageNumber, imageName, _FlashPreviewUrl, extension.ToLower(), _FlashStyle, currentImageNumber);
                        break;
                    case ".svg":
                        _ImageUrl = $"{ reqUrl.ToString().Split(new string[] { "Web" }, StringSplitOptions.None)[0]}mediaapi/getimage/{encodedImageName}/{themeName}/{currentCompanyIdentifier}/{mediaType}/{shared.ToString().ToLower()}";
                        _ImageStyle = string.Empty;
                        _toolTipHtml = buildToolTip(currentImageNumber, imageName, _ImageUrl, extension.ToLower(), _VideoStyle, currentImageNumber);
                        break;
                    case ".webm":
                        if (!webmSupport)
                        {
                            _ImageUrl = "../../Images/videonotcomp_browser.png";
                            _VideoPreviewUrl = string.Empty;
                            _VideoStyle = string.Empty;
                        }
                        else
                        {
                            _ImageUrl = "../../Images/playvideo.png";
                            _VideoPreviewUrl = $"{reqUrl.ToString().Split(new string[] { "Web" }, StringSplitOptions.None)[0]}mediaapi/getimage/{encodedImageName}/{themeName}/{currentCompanyIdentifier}/{mediaType}/{shared.ToString().ToLower()}";
                            _VideoStyle = string.Empty;
                        }
                        _toolTipHtml = buildToolTip(currentImageNumber, imageName, _VideoPreviewUrl, extension.ToLower(), _VideoStyle, currentImageNumber);
                        break;
                    default:  //JPG, PNG, GIF, TIFF
                        if (fromFileSystem)
                        {
                            if (extension.ToLower().Equals(".tif"))
                            {
                                _ImageUrl = "../../Images/tiff.png";
                            }
                            else
                            {
                                _ImageUrl = string.Format("{0}{1}/{2}/{3}", reqUrl.ToString().Split(new string[] { "Default" }, StringSplitOptions.None)[0], themeName, mediaType, imageName);
                            }
                        }
                        else
                        {
                            _ImageUrl = $"{reqUrl.ToString().Split(new string[] { "Web" }, StringSplitOptions.None)[0]}mediaapi/getimage/{encodedImageName}/{themeName}/{currentCompanyIdentifier}/{mediaType}/{shared.ToString().ToLower()}";
                        }

                        _ImageUrl = HttpUtility.HtmlEncode(_ImageUrl);
                        _ImageStyle = string.Empty;
                        _toolTipHtml = buildToolTip(currentImageNumber, imageName, _ImageUrl, extension.ToLower(), _VideoStyle, currentImageNumber);
                        break;
                }
            }

            if (emptyImages)
            {
                _imgTag = string.Format("<img id=\"imgTN{0}\" src=\"../../Images/loading.gif\" width=\"150\" style=\"max-height:150px;\" class=\"img-responsive img-thumbnail center-block\" alt=\"\" title=\"{1}\"/>", currentImageNumber, _ImageUrl);
            }
            else
            {
                _imgTag = string.Format("<img id=\"imgTN{0}\" src=\"{1}\" width=\"150\" style=\"max-height:150px;\" class=\"img-responsive img-thumbnail center-block\" alt=\"\" title=\"\"/>", currentImageNumber, _ImageUrl);
            }
       
            sbImage.Append("<div class=\"mediaSearchItem\">");
            sbImage.Append("<div class=\"col-md-4\" style=\"height: 300px;\">");
            sbImage.Append("<div class=\"col-md-10\">");
            sbImage.Append(string.Format("<img src=\"../../Images/Delete.png\" ID=\"ImageDelete{0}\" CssClass=\"col-md-offset-11\" alt=\"Remove\" onclick=\"deleteImage('{1},{2}');\"/>", currentImageNumber, imageName, currentCompanyIdentifier));
            sbImage.Append(string.Format("<a href=\"#\" id=\"imgMenuItem{0}\" class=\"img-hover-thumbnail\" title=\"{1}\">", currentImageNumber, _toolTipHtml));
            sbImage.Append(_imgTag);
            sbImage.Append("</a>");
            sbImage.Append("<hr/>");
            sbImage.Append("</div>");
            sbImage.Append("<div class=\"col-md-10\" style=\"width:300px;\">");
            if (imageName.Length > 40)
            {
                sbImage.Append(string.Format("<h4 class=\"mfn\" style=\"text-align:center;\" Title=\"{0}\">{1}</h4>", imageName, imageName.Substring(0, 37) + "..."));
            }
            else
            {
                sbImage.Append(string.Format("<h4 class=\"mfn\" style=\"text-align:center;\" Title=\"{0}\">{0}</h4>", imageName));
            }
            
            sbImage.Append("</div>");
            sbImage.Append("</div>");
            sbImage.Append("</div>");

            return sbImage.ToString();
        }

        private static string createSelectHtml(string imageName, string mediaType, string currentCompanyIdentifier, int currentImageNumber)
        {
            StringBuilder sbImage = new StringBuilder();

            sbImage.Append("<div class=\"mediaSearchItem\">");
            sbImage.Append("<div class=\"col-md-3\">");
            sbImage.Append("<div class=\"col-sm-2\">");
            sbImage.Append("<h4 style=\"text-align:center;\">");
            sbImage.Append($"<input type=\"checkbox\" class=\"ImageSelect\" id=\"ImageDelete{currentImageNumber}\" name=\"{imageName}\" value=\"{imageName},{currentCompanyIdentifier}\">");
            sbImage.Append("</h4>");
            sbImage.Append("</div>");

            sbImage.Append("<div class=\"col-sm-10\">");
            sbImage.Append(string.Format("<h4 class=\"mfn\" style=\"text-align:center;overflow-wrap:break-word;\" Title=\"{0}\">{0}</h4>", imageName));
            sbImage.Append("</div>");

            sbImage.Append("</div>");
            sbImage.Append("</div>");

            return sbImage.ToString();
        }

        private static string buildToolTip(int iPopupId, string imageFileName, string imageUrl, string fileType, string videoStyle, int currentImageNumber)
        {
            string _labeledBy = string.Format("largeModalLabel-{0}", iPopupId);
            StringBuilder sbtoolTip = new StringBuilder();
            sbtoolTip.Append(string.Format("<div role='dialog' aria-labelledby='{0}' style='width:400px;background-color:white;'>", _labeledBy));
            switch (fileType)
            {
                case ".webm":
                    sbtoolTip.Append(string.Format("<div id='videoPreviewer' style='{0}'>", videoStyle));
                    sbtoolTip.Append("<video class='video' id='videoControl' width='320' height='240' controls loop autoplay runat='server'>");
                    sbtoolTip.Append(string.Format("<source src='{0}' type = 'video/webm'>", imageUrl));
                    sbtoolTip.Append("Your browser does not support the video tag.");
                    sbtoolTip.Append("</video>");
                    sbtoolTip.Append("</div>");
                    break;
                case ".swf":
                    sbtoolTip.Append(string.Format("<div id='flashPreviewer{0}'>", currentImageNumber));
                    sbtoolTip.Append(string.Format("<object id='FlashControl1' type='application/x-shockwave-flash' data='{0}' width='320px' height ='240px'>", imageUrl));
                    sbtoolTip.Append(string.Format(" <param name='movie' value='{0}'/>", imageUrl));
                    sbtoolTip.Append("<param name='quality' value='High'/>");
                    sbtoolTip.Append("<param name='play' value='True'/>");
                    sbtoolTip.Append("<param name='loop' value='False'/>");
                    sbtoolTip.Append("<param name='menu' value='True'/>");
                    sbtoolTip.Append("<param name='scale' value='Showall'/>");
                    sbtoolTip.Append("</object>");
                    sbtoolTip.Append("</div>");
                    break;
                default:
                    sbtoolTip.Append(string.Format("<img src='{0}' class='img-responsive img-rounded center-block' alt='' id='img{1}' />", imageUrl, currentImageNumber));
                    break;
            }
            sbtoolTip.Append("</div>");
            return sbtoolTip.ToString();
        }
        private static string Base64Encode(string plainText)
        {
            byte[] plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }
        private static DataView getFileListFromDrive(string mediaType)
        {
            string imageCatalogPath = Path.GetDirectoryName(HttpContext.Current.Server.MapPath(HttpContext.Current.Request.AppRelativeCurrentExecutionFilePath)) + @"\ImageCatalog\" + mediaType;
            DataTable dtImages = new DataTable();
            DataColumn col1 = new DataColumn("ImageName");

            col1.DataType = Type.GetType("System.String");
            dtImages.Columns.Add(col1);
            if (Directory.Exists(imageCatalogPath))
            {
                Directory.GetFiles(imageCatalogPath)
                    .ToList()
                    .ForEach(
                        file =>
                        {
                            string currentFile = Path.GetFileName(file);
                            string currentFileExtension = Path.GetExtension(file).ToString();
                            if (currentFile!=null && !currentFile.ToLower().Equals("thumbs.db") && !currentFileExtension.Equals(".tif"))
                            {
                                DataRow row = dtImages.NewRow();
                                row[col1] = Path.GetFileName(currentFile);
                                dtImages.Rows.Add(row);
                            }
                        });
            }
            return new DataView(dtImages);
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

    }
    public class ImageResponse
    {
        public string imageData { get; set; }
        public bool moreImages { get; set; }
    }
}