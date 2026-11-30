using System.IO;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Web;
using NEXTEP.Log;
using NEXTEP.Gateway.Common.Licensing.PublishSoftwareUpdate;
using System;

namespace NEXTEP.Gateway.Web.MediaManagement
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, ConcurrencyMode = ConcurrencyMode.Multiple)]
    public class MediaApi : IMediaApi
    {
        [WebInvoke(UriTemplate = "getimage/{filename}/{themeName}/{customerid}/{mediaType}/{shared}", Method = "GET", BodyStyle = WebMessageBodyStyle.Bare)]
        public Stream GetImage(string fileName, string themeName, string customerId, string mediaType, string shared)
        {
            Logger.Publish(LogLevel.Informational, string.Format("MediaAPI.GetImage called"));
            Logger.Publish(LogLevel.Informational, string.Format("MediaAPI.GetImage - customer: {0}; theme: {1}; filename: {2}", customerId, themeName, fileName));
            PublishSoftwareUpdateWse update = new PublishSoftwareUpdateWse();
            fileName = HttpUtility.UrlDecode(Base64Decode(fileName), System.Text.Encoding.Default);
            if (WebOperationContext.Current != null)
            {
                OutgoingWebResponseContext context = WebOperationContext.Current.OutgoingResponse;
                context.Headers.Add(System.Net.HttpResponseHeader.CacheControl, "public");
                if (fileName.ToLower().EndsWith(".svg"))
                {
                    context.ContentType = "image/svg+xml";
                }
                else
                {
                    context.ContentType = "application/octet-stream";
                }

                context.LastModified = DateTime.Now;
                context.StatusCode = System.Net.HttpStatusCode.OK;
            }

            if (string.IsNullOrEmpty(mediaType)) mediaType = "Images";
            FileTransferStream fileTransferStream = null;

            if (shared.ToLower() == "true")
            {
                fileTransferStream = update.DownloadSharedFile(customerId, themeName, FileType.Media, mediaType, fileName);
            }
            else
            {
                fileTransferStream = update.DownloadFile(customerId, themeName, FileType.Media, mediaType, fileName);
            }

            if (fileTransferStream == null) Logger.Publish(LogLevel.Informational, $"Image not found on Licensing Service for CustomerId: {customerId} Theme: {themeName} File Name: {fileName}.");

            return fileTransferStream != null ? new MemoryStream(fileTransferStream.fileData) : new MemoryStream();
        }

        [WebInvoke(UriTemplate = "getsharedimage/{filename}/{customerid}/{mediaType}", Method = "GET", BodyStyle = WebMessageBodyStyle.Bare)]
        public Stream GetSharedMedia(string fileName, string themeName, string customerId, string mediaType)
        {
            OutgoingWebResponseContext context = WebOperationContext.Current.OutgoingResponse;
            PublishSoftwareUpdateWse update = new PublishSoftwareUpdateWse();
            fileName = HttpUtility.UrlDecode(Base64Decode(fileName), System.Text.Encoding.Default);

            context.Headers.Add(System.Net.HttpResponseHeader.CacheControl, "public");
            if (fileName.ToLower().EndsWith(".svg"))
            {
                context.ContentType = "image/svg+xml";
            }
            else
            {
                context.ContentType = "application/octet-stream";
            }

            context.LastModified = DateTime.Now;
            context.StatusCode = System.Net.HttpStatusCode.OK;

            if (string.IsNullOrEmpty(mediaType)) mediaType = "Images";
            FileTransferStream fileTransferStream = update.DownloadSharedFile(customerId, themeName, FileType.Media, mediaType, fileName);

            if (fileTransferStream == null) Logger.Publish(LogLevel.Informational, $"Shared image not found on Licensing Service for CustomerId: {customerId} Theme: {themeName} File Name: {fileName}.");

            return fileTransferStream != null ? new MemoryStream(fileTransferStream.fileData) : new MemoryStream();
        }
        private static string Base64Decode(string base64EncodedData)
        {
            byte[] base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }
    }
}