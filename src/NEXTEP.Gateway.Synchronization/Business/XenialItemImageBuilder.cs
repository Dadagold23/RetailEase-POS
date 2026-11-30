using NEXTEP.Gateway.Synchronization.Model;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to construct SynchronizationImages for Xenial Item.
    /// </summary>
    public class XenialItemImageBuilder
    {
        /// <summary>
        /// Build synchronization image for item
        /// </summary>
        /// <param name="xenialItem"></param>
        /// <param name="productImage"></param>
        /// <returns></returns>
        public SynchronizationImage BuildSynchronizationImage(XenialItem xenialItem, string productImage)
        {
            SynchronizationImage synchronizationItemImage = null;

            if (xenialItem.images != null && xenialItem.images.Length > 0)
            {
                //If there is only one image, then we always use it.
                if (xenialItem.images.Length == 1)
                {
                    synchronizationItemImage = new SynchronizationImage
                    {
                        ImageUrl = xenialItem.images[0].source_url,
                        Filename = xenialItem.images[0].tag
                    };    
                }
                else
                {
                    //If there is more than one image, then we use the product image to filter
                    foreach (XenialImage image in xenialItem.images)
                    {
                        if (image.image_set_id == productImage)
                        {
                            synchronizationItemImage = new SynchronizationImage
                            {
                                ImageUrl = image.source_url,
                                Filename = image.tag
                            };
                            break;
                        }
                    }

                    //If they had images defined, but none of them match the product image, 
                    //then as a fallback we will return the first image found.
                    if (synchronizationItemImage == null)
                    {
                        synchronizationItemImage = new SynchronizationImage
                        {
                            ImageUrl = xenialItem.images[0].source_url,
                            Filename = xenialItem.images[0].tag
                        };
                    }
                }
            }

            return synchronizationItemImage;
        }
    }
}