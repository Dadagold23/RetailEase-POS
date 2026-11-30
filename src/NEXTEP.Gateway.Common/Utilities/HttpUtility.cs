using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
namespace NEXTEP.Gateway.Common.Utilities
{
    public class HttpUtility
    {

        public static void SendFileToClient(HttpResponse response, string displayName, string contentType, string filePath)
        {
            string attachment = "attachment; filename=" + displayName;
            response.Clear();
            response.ClearHeaders();
            response.ClearContent();
            response.AddHeader("content-disposition", attachment);
            response.ContentType = contentType; // "text/xml", "text/plain", etc;
            response.AddHeader("Pragma", "public");
            response.WriteFile(filePath);
            response.End();
        }

        public static void SendRawToClient(HttpResponse response, string displayName, string contentType, string rawText)
        {
            string attachment = "attachment; filename=" + displayName;
            response.Clear();
            response.ClearHeaders();
            response.ClearContent();
            response.AddHeader("content-disposition", attachment);
            response.ContentType = contentType; // "text/xml";
            response.AddHeader("Pragma", "public");
            response.Write(rawText);
            response.End();
        }

         public static void SendRawToClient(HttpResponse response, string displayName, string contentType, byte[] rawBytes)
        {
            string attachment = "attachment; filename=" + displayName;
            response.Clear();
            response.ClearHeaders();
            response.ClearContent();
            response.AddHeader("content-disposition", attachment);
            response.ContentType = contentType; // "text/xml";
            response.AddHeader("Pragma", "public");
            response.BinaryWrite(rawBytes);
            response.Flush();
            response.End();
        }
    }
}
