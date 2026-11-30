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
using System.Text.RegularExpressions;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview
{
    public partial class Media : BasePage
    {
        private static string ReplaceCaseInsensitive(string input, string search, string replacement)
        {
            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(search) || string.IsNullOrEmpty(replacement))
            {
                return "";
            }

            // http://stackoverflow.com/questions/6275980/string-replace-ignoring-case
            return Regex.Replace(input,Regex.Escape(search),replacement.Replace("$", "$$"),RegexOptions.IgnoreCase);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string companyIdentifier = Utility.CompanyIdentifier;
                string themename = Utility.ThemeName;
                bool isProductTheme = false;

                string mediaRequest = Request.Url.Query;
                // check to see if the request is for low vision media
                if (mediaRequest.Contains("&lowvision=true"))
                {
                    mediaRequest = mediaRequest.Replace("&lowvision=true", string.Empty);
                    Utility.LoadLowVisionTheme = true;
                }

                // check to see if the request is for product theme
                // don't do it if low vision is on
                if (mediaRequest.Contains("&producttheme=true") && Utility.LoadLowVisionTheme == false)
                {
                    mediaRequest = mediaRequest.Replace("&producttheme=true", string.Empty);
                    isProductTheme = true;
                }
                if (mediaRequest.Contains("?producttheme=true") && Utility.LoadLowVisionTheme == false)
                {
                    mediaRequest = mediaRequest.Replace("?producttheme=true", string.Empty);
                    isProductTheme = true;
                }

                string mediaFolder = mediaRequest.Replace("?media=", string.Empty).Replace("&media=", string.Empty);

                mediaFolder = Server.UrlDecode(mediaFolder).ToLower();
                mediaFolder = mediaFolder.Replace("\\" + themename.ToLower() + "\\media\\", string.Empty);

                string mediaFile = Path.GetFileName(mediaFolder);
                mediaFolder = Path.GetDirectoryName(mediaFolder);

                //load the media file into the temp location and get the full path for sending back up to the client
                string fullPath = Utility.LoadMediaFile(mediaFolder, ref mediaFile, false, isProductTheme);
                string extension = Path.GetExtension(mediaFile);

                //now stream the conents of the file back up to the client in the response
                string attachment = "attachment; filename=" + mediaFile;
                Response.Clear();
                Response.ClearHeaders();
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = NEXTEP.Gateway.Common.Utilities.URLHelper.GetContentType(extension);
                Response.AddHeader("Pragma", "public");
                Response.Cache.SetCacheability(HttpCacheability.NoCache);

                try
                {
                    if (mediaFile.EndsWith(".css"))
                    {
                        // Create a preprocessed file if there isn't one already.
                        string outputPath = fullPath + "preview.css";
                        if (!File.Exists(outputPath) || PreviewOutOfDate(fullPath, outputPath))
                        {
                            using (StreamReader input = File.OpenText(fullPath))
                            using (StreamWriter output = new StreamWriter(outputPath))
                            {
                                string line;
                                while (null != (line = input.ReadLine()))
                                {
                                    // Do some preprocessing of kiosk.css and kioskcssoverride.css.
                                    string prodtheme = "";
                                    if (isProductTheme)
                                    {
                                        prodtheme = "producttheme=true&";
                                    }
                                    // html/images
                                    if (Utility.CurrentlyPreviewing == Utility.CurrentPreviewTypes.DDMDUX)
                                    {
                                        line = ReplaceCaseInsensitive(line, "../../../images/", $"Media.aspx?{prodtheme}media=images/");
                                        line = ReplaceCaseInsensitive(line, "../../images/", $"Media.aspx?{prodtheme}media=images/");
                                        line = ReplaceCaseInsensitive(line, "../images/", $"Media.aspx?{prodtheme}media=images/");
                                    }
                                    else
                                    {
                                        line = ReplaceCaseInsensitive(line, "../../../images/", $"Media.aspx?{prodtheme}media=html/images/");
                                        line = ReplaceCaseInsensitive(line, "../../images/", $"Media.aspx?{prodtheme}media=html/images/");
                                        line = ReplaceCaseInsensitive(line, "../images/", $"Media.aspx?{prodtheme}media=html/images/");
                                    }

                                    // html/banners
                                    line = ReplaceCaseInsensitive(line, "../../../banners/", $"Media.aspx?{prodtheme}media=banners/");
                                    line = ReplaceCaseInsensitive(line, "../../banners/", $"Media.aspx?{prodtheme}media=banners/");
                                    line = ReplaceCaseInsensitive(line, "../banners/", $"Media.aspx?{prodtheme}media=banners/");
                                    // html/fonts
                                    //line = ReplaceCaseInsensitive(line, "../../../../../fonts/", "Media.aspx?media=html/fonts/");
                                    line = ReplaceCaseInsensitive(line, "../../../fonts/", $"Media.aspx?{prodtheme}media=html/fonts/");
                                    line = ReplaceCaseInsensitive(line, "../../fonts/", $"Media.aspx?{prodtheme}media=html/fonts/");
                                    line = ReplaceCaseInsensitive(line, "../fonts/", $"Media.aspx?{prodtheme}media=html/fonts/");
                                    // other/assets
                                    line = ReplaceCaseInsensitive(line, "../../../other/assets/", $"Media.aspx?{prodtheme}media=other/assets/");
                                    line = ReplaceCaseInsensitive(line, "../../other/assets/", $"Media.aspx?{prodtheme}media=other/assets/");
                                    line = ReplaceCaseInsensitive(line, "../other/assets/", $"Media.aspx?{prodtheme}media=other/assets/");

                                    // global assets
                                    string globalAssetsFolderPath = Request.Url.Scheme + "://" + Request.Url.Host + Request.ApplicationPath;
                                    line = ReplaceCaseInsensitive(line, "../../../../../../Assets/styling/", $"{globalAssetsFolderPath}/Assets/styling/");

                                    output.WriteLine(line);
                                }
                            }
                            //File.Replace(fullPath, outputPath, null);
                        }

                        // Return the preprocessed file.
                        Response.WriteFile(outputPath);
                    }
                    else
                    {
                        Response.WriteFile(fullPath);
                    }

                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);// temporary
                }
                Response.End();

            }
            catch (System.Threading.ThreadAbortException)
            {
                //will always throw on response.end()...
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
            }
        }

        private bool PreviewOutOfDate(string mediaFilePath, string previewFilePath)
        {
            //If the media file path write time is after the write time of the preview file, then the preview file is out of date.
            return File.GetLastWriteTime(mediaFilePath) > File.GetLastWriteTime(previewFilePath);
        }

        private static void ReplaceTextInFile(string originalFile, string outputFile, string searchTerm, string replaceTerm)
        {
            string tempLineValue;
            using (FileStream inputStream = File.OpenRead(originalFile))
            {
                using (StreamReader inputReader = new StreamReader(inputStream))
                {
                    using (StreamWriter outputWriter = File.AppendText(outputFile))
                    {
                        while (null != (tempLineValue = inputReader.ReadLine()))
                        {
                            outputWriter.WriteLine(tempLineValue.Replace(searchTerm, replaceTerm));
                        }
                    }
                }
            }
        }

        protected override Common.Enumerations.Permissions RequiredPermissionForView
        {
            get { return Common.Enumerations.Permissions.MenuManagement_Access; }
        }

        protected override Common.Enumerations.Permissions[] AllPermissionForView
        {
            get
            {
                Common.Enumerations.Permissions[] perms = new Common.Enumerations.Permissions[3];
                perms[0] = Common.Enumerations.Permissions.MenuManagement_Access;
                perms[1] = Common.Enumerations.Permissions.MenuManagement_PriceManagement;
                perms[2] = Common.Enumerations.Permissions.Previews_Access;
                return perms;
            }
        }

        protected override void SetControlsForPageRights(NEXTEP.Gateway.Common.Enumerations.PermissionRights rights)
        {
            
        }
    }
}
