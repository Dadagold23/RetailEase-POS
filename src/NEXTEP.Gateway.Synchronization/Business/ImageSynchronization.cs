using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;
using NEXTEP.Gateway.Synchronization.Model;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to synchronize images.
    /// </summary>
    public class ImageSynchronization
    {
        /// <summary>
        /// HttpClient to use to download image data.
        /// </summary>
        public HttpClient Client { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="synchronizationImageInput"></param>
        /// <returns></returns>
        public async Task ProcessImagesAsync(SynchronizationImageInput synchronizationImageInput)
        {
            SoftwareUpdateManagement softwareUpdateManagement = new SoftwareUpdateManagement();
            Locations location = new Locations(synchronizationImageInput.OrderProcess.LocationId.ToString());
            string themeName = location.Theme.ThemeName;
            string mediaType = "Images";

            string[] existingThemeImages = MediaManagement.GetMediaList(synchronizationImageInput.OrderProcess.CurrentCompany.CompanyId, themeName, mediaType);
            bool errorPublishingOccurred = false;

            foreach (SynchronizationImage synchronizationImage in synchronizationImageInput.SynchronizationImages)
            {
                //if image with the same filename already exists in the theme, we will not download and publish
                if (!Array.Exists(existingThemeImages, themeImage => themeImage == synchronizationImage.Filename))
                {
                    var imageBytes = await Client.GetByteArrayAsync(synchronizationImage.ImageUrl);
                    string fileContents = Convert.ToBase64String(imageBytes);

                    //If an issue occurs publishing a media file, an exception is thrown. We don't want the entire
                    //sync to fail if a publish fails, so we will log details for the failed media file and continue the sync.
                    try
                    {
                        softwareUpdateManagement.PublishMediaFile(new MediaFile()
                        {
                            CustomerIds = new string[] { synchronizationImageInput.OrderProcess.CurrentCompany.CompanyIdentifier },
                            Theme = location.Theme.ThemeName,
                            FileName = synchronizationImage.Filename,
                            FilePath = mediaType,
                            SourceFilePath = string.Empty,
                            Contents = fileContents,
                            IsDelete = false,
                            IsMobile = false,
                            AppService = null,
                            LastChangeUserEmail = "Sync API"
                        });
                    }
                    catch (Exception ex)
                    {
                        errorPublishingOccurred = true;
                        Logger.Publish(Log.LogLevel.Informational,
                            $"Error occurred publishing media file. Filename {synchronizationImage.Filename} Image Url {synchronizationImage.ImageUrl} Theme {location.Theme.ThemeName}");
                        Logger.Publish(ex);
                    }
                }

                if (!errorPublishingOccurred && synchronizationImageInput.Item != null)
                {
                    //add the media to the item, or update the media on the item if it already exists
                    OrderProcess.Item.Media media;
                    if (!synchronizationImageInput.Item.Media.ContainsKey(OrderProcess.Item.Media.MediaType.ButtonImage))
                    {
                        media = new OrderProcess.Item.Media(synchronizationImageInput.Item.ContainingOrderProcess)
                        {
                            Type = OrderProcess.Item.Media.MediaType.ButtonImage,
                            ParentItem = synchronizationImageInput.Item
                        };
                        synchronizationImageInput.Item.Media.Add(OrderProcess.Item.Media.MediaType.ButtonImage, media);
                    }
                    else
                    {
                        media = synchronizationImageInput.Item.Media[OrderProcess.Item.Media.MediaType.ButtonImage];
                    }

                    media.FileName = synchronizationImage.Filename;
                }
            }
        }
    }
}