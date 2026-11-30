using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using NEXTEP.Gateway.Common.API;

namespace NEXTEP.Gateway.Web.MediaManagement
{
    public partial class Media : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string fileName = string.Empty;
            string path = string.Empty;

            try
            {
                fileName = Request.QueryString["file"];

                path = Path.Combine(Common.Utilities.WebFilePathUtility.MediaTempPath, fileName);
                path = path.Replace("?corp=true", "");
                if (File.Exists(path))
                {
                    Logger.Publish(Log.LogLevel.Debug, $"Found media file:  {fileName}");
                    string extension = Path.GetExtension(fileName);
                    //now stream the conents of the file back up to the client in the response
                    string attachment = "attachment; filename=" + fileName;
                    Response.Clear();
                    Response.ClearHeaders();
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = NEXTEP.Gateway.Common.Utilities.URLHelper.GetContentType(extension);
                    Response.AddHeader("Pragma", "public");
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);

                    try
                    {
                        Response.WriteFile(path);
                    }
                    catch (Exception ex)
                    {
                        Logger.Publish(ex);
                        Logger.Publish(Log.LogLevel.Informational, $"Unable to write media file:  {fileName} {path}");
                    }
                    Response.End();
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Debug, $"Media file not found:  {fileName}");
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                //will always throw on response.end()...
            }
            catch (Exception ex)
            {
                Common.API.Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"Media get failed for {fileName}  {path}");
            }
        }
    }
}