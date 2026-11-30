using NEXTEP.Gateway.OrderProcess.Item;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to retrieve item image file name
    /// </summary>
    public static class ItemImageFilename
    {
        /// <summary>
        /// Retrieve item image file name for the provided MediaType (if one exists).
        /// </summary>
        /// <param name="item"></param>
        /// <param name="mediaType"></param>
        /// <returns></returns>
        public static string Get(Item item, Media.MediaType mediaType)
        {
            string itemImageFilename = string.Empty;

            if (item.Media.ContainsKey(mediaType))
            {
                Media media = item.Media[mediaType];
                itemImageFilename = media.FileName;
            }
            return itemImageFilename;
        }
    }
}