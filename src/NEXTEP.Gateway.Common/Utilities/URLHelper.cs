using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class URLHelper
    {

        /// <summary>
        /// return true if the passed in userAgent is mobile device
        /// </summary>
        /// <param name="userAgent"></param>
        /// <returns></returns>
        public static bool IsMobile(HttpRequest request)
        {

            if (request.Browser.IsMobileDevice)
            {
                return true;    
            }

            string userAgent = request.UserAgent.ToLower();

            return userAgent.Contains("iphone") |
                 userAgent.Contains("ppc") |
                 userAgent.Contains("windows ce") |
                 userAgent.Contains("blackberry") |
                 userAgent.Contains("opera mini") |
                 userAgent.Contains("mobile") |
                 userAgent.Contains("palm") |
                 userAgent.Contains("portable");
        }

        /// <summary>
        /// retusn the content teype for the passed in file extesion
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        public static string GetContentType(string extension)
        {
            extension = extension.Replace(".", string.Empty);
            switch (extension.ToLower())
            {
                case "swf":
                    return "application/x-shockwave-flash";
                case "jpg":
                    return "image/jpeg";
                case "png":
                    return "image/png";
                case "xml":
                    return "application/xml";
                case "mp3":
                    return "audio/mpeg3";
                case "wav":
                    return "audio/wav";
                case "flv":
                    return "video/x-flv";
                case "f4v":
                case "mov":
                case "mp4":
                    return "video/mp4";
                case "css":
                    return "text/css";
                case "otf":
                    return "application/x-font-opentype";
                case "svg":
                    return "image/svg+xml";
                case "webm":
                    return "video/webm";
                default:
                    return "text/plain";
            }
        }

        /// <summary>
        /// returns true if the passed in file extension is a video file
        /// </summary>
        public static bool IsVideo(string extension)
        {
            extension = extension.Replace(".", string.Empty);
            switch (extension)
            {
                case "flv":
                case "f4v":
                case "mov":
                case "mp4":
                case "webm":
                    return true;
            }

            return false;
        }

    }
}
