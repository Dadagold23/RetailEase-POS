using NEXTEP.Gateway.Synchronization.Model;
using System.Collections.Generic;
using System.Linq;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to construct SynchronizationImages for Xenial Menu and Menu Categories.
    /// </summary>
    public class XenialMenuImageBuilder
    {
        /// <summary>
        /// Build synchronization image list for menus and menu categories
        /// </summary>
        /// <param name="xenialData"></param>
        /// <param name="menuImage"></param>
        /// <param name="categoryImage"></param>
        /// <returns></returns>
        public List<SynchronizationImage> BuildSynchronizationImages(XenialData xenialData, string menuImage, string categoryImage)
        {
            List<SynchronizationImage> synchronizationImages = new List<SynchronizationImage>();
            if (xenialData.menus != null && xenialData.menus.Length > 0)
            {
                foreach (XenialMenu xenialMenu in xenialData.menus)
                {
                    if (xenialMenu.images != null && xenialMenu.images.Length > 0)
                    {
                        ProcessXenialMenus(xenialMenu, synchronizationImages, menuImage);
                    }
                    if (xenialMenu.categories != null && xenialMenu.categories.Length > 0)
                    {
                        ProcessXenialMenuCategories(xenialMenu, synchronizationImages, categoryImage);
                    }
                }
            }
            return synchronizationImages;
        }

        private void ProcessXenialMenus(XenialMenu xenialMenu, List<SynchronizationImage> synchronizationImages, string menuImage)
        {
            if (xenialMenu.images != null && xenialMenu.images.Length > 0)
            {
                if (xenialMenu.images.Length == 1)
                {
                    ProcessSynchronizationImage(
                                xenialMenu.images[0].source_url,
                                xenialMenu.images[0].image_description,
                                synchronizationImages);
                }
                else
                {
                    bool matchFound = false;
                    foreach (XenialMenuImage xenialMenuImage in xenialMenu.images)
                    {
                        if (xenialMenuImage.image_set_id == menuImage)
                        {
                            ProcessSynchronizationImage(
                                    xenialMenuImage.source_url,
                                    xenialMenuImage.image_description,
                                    synchronizationImages);
                            matchFound = true;
                            break;
                        }
                    }
                    //If no matches were found and there were multiple images we return the first image in the array.
                    if (!matchFound)
                    {
                        ProcessSynchronizationImage(
                                    xenialMenu.images[0].source_url,
                                    xenialMenu.images[0].image_description,
                                    synchronizationImages);
                    }
                }
            }
        }

        private void ProcessXenialMenuCategories(XenialMenu xenialMenu, List<SynchronizationImage> synchronizationImages, string categoryImage)
        {
            foreach (XenialCategory xenialCategory in xenialMenu.categories)
            {
                if (xenialCategory.images != null && xenialCategory.images.Length > 0)
                {
                    if (xenialCategory.images.Length == 0)
                    {
                        ProcessSynchronizationImage(
                                xenialCategory.images[0].source_url,
                                xenialCategory.images[0].tag,
                                synchronizationImages);
                    }
                    else
                    {
                        bool matchFound = false;
                        foreach (XenialImage xenialImage in xenialCategory.images)
                        {
                            if (xenialImage.image_set_id == categoryImage)
                            {
                                ProcessSynchronizationImage(
                                    xenialImage.source_url,
                                    xenialImage.tag,
                                    synchronizationImages);
                                matchFound = true;
                                break;
                            }
                        }
                        //If no matches were found and there were multiple images we return the first image in the array.
                        if (!matchFound)
                        {
                            ProcessSynchronizationImage(
                                    xenialCategory.images[0].source_url,
                                    xenialCategory.images[0].tag,
                                    synchronizationImages);
                        }
                    }
                }
            }
        }

        private void ProcessSynchronizationImage(string imageUrl, string filename, List<SynchronizationImage> synchronizationImages)
        {
            //If we have already found an image with the same values, we don't need to upload it more than once.
            if (!synchronizationImages.Any(x => x.Filename == filename && x.ImageUrl == imageUrl))
            {
                SynchronizationImage synchronizationImage = new SynchronizationImage
                {
                    ImageUrl = imageUrl,
                    Filename = filename
                };
                synchronizationImages.Add(synchronizationImage);
            }
        }
    }
}