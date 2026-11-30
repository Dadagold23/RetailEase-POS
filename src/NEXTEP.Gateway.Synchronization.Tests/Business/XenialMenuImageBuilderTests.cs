using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using System.Collections.Generic;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Synchronization.Tests
{
    public class XenialMenuImageBuilderTests
    {
        private XenialMenuImageBuilder _xenialMenuImageBuilder = new XenialMenuImageBuilder();
        private readonly string _smallImageUrl = @"https://media.xenial.com/company_6319e0496f7fc05d2dfd881e/product-images/226204-135_Classic_AllBeef_hotdog.png";
        private readonly string _largeImageUrl = @"https://media.xenial.com/company_6319e0496f7fc05d2dfd881e/product-images/226204-135_Classic_AllBeef_hotdog_large.png";
        private readonly string _menuSmallImageSetEntityId = "MenuSmallImages";
        private readonly string _menuLargeImageSetEntityId = "MenuLargeImages";
        private readonly string _categorySmallImageSetEntityId = "SmallCategoryImages";
        private readonly string _categoryLargeImageSetEntityId = "LargeCategoryImages";
        private readonly string _smallImageDescription = "300973-MMs.png";
        private readonly string _largeImageDescription = "300973-MMs-large.png";
        private readonly string _standardImageSetEntityId = "64061f90b30a47db81320c76";
        private readonly string _standardMediaLibraryEntityId = "64061f90b30a47db81320c76";

        [Fact]
        public void BuildSynchronizationImages_MultipleMenuImages_FiltersByMenuImage()
        {
            XenialData xenialData = new XenialData();
            XenialMenuImage xenialSmallMenuImage = new XenialMenuImage {
                image_set_entity_id = _standardImageSetEntityId,
                media_library_entity_id = _standardMediaLibraryEntityId,
                image_description = _smallImageDescription,
                image_set_id = _menuSmallImageSetEntityId,
                external_url = _smallImageUrl,
                source_url = _smallImageUrl
            };

            XenialMenuImage xenialLargeMenuImage = new XenialMenuImage
            {
                image_set_entity_id = _standardImageSetEntityId,
                media_library_entity_id =_standardMediaLibraryEntityId,
                image_description = _largeImageDescription,
                image_set_id = _menuLargeImageSetEntityId,
                external_url = _largeImageUrl,
                source_url = _largeImageUrl
            };

            XenialMenuImage[] xenialMenuImages = { xenialSmallMenuImage, xenialLargeMenuImage };

            XenialMenu[] xenialMenus = {
                new XenialMenu { images = xenialMenuImages }
            };

            xenialData.menus = xenialMenus;

            List<SynchronizationImage> result = _xenialMenuImageBuilder.BuildSynchronizationImages(xenialData, _menuSmallImageSetEntityId, _categorySmallImageSetEntityId);
            True(result.Count == 1);
            True(result[0].Filename == _smallImageDescription);
            True(result[0].ImageUrl == _smallImageUrl);
        }

        [Fact]
        public void BuildSynchronizationImages_SingleMenuImage_ReturnsEvenIfNotMatchingFilter()
        {
            XenialData xenialData = new XenialData();
            
            XenialMenuImage xenialLargeMenuImage = new XenialMenuImage
            {
                image_set_entity_id = _standardImageSetEntityId,
                media_library_entity_id = _standardMediaLibraryEntityId,
                image_description = _largeImageDescription,
                image_set_id = _menuLargeImageSetEntityId,
                external_url = _largeImageUrl,
                source_url = _largeImageUrl
            };

            XenialMenuImage[] xenialMenuImages = { xenialLargeMenuImage };

            XenialMenu[] xenialMenus = {
                new XenialMenu { images = xenialMenuImages }
            };

            xenialData.menus = xenialMenus;

            List<SynchronizationImage> result = _xenialMenuImageBuilder.BuildSynchronizationImages(xenialData, _menuSmallImageSetEntityId, _categorySmallImageSetEntityId);
            True(result.Count == 1);
            True(result[0].Filename == _largeImageDescription);
            True(result[0].ImageUrl == _largeImageUrl);
        }

        [Fact]
        public void BuildSynchronizationImages_MultipleMenuImagesNoMatch_ReturnsFirstImage()
        {
            XenialData xenialData = new XenialData();
            XenialMenuImage xenialSmallMenuImage = new XenialMenuImage
            {
                image_set_entity_id = _standardImageSetEntityId,
                media_library_entity_id = _standardMediaLibraryEntityId,
                image_description = _smallImageDescription,
                image_set_id = _menuSmallImageSetEntityId,
                external_url = _smallImageUrl,
                source_url = _smallImageUrl
            };

            XenialMenuImage xenialLargeMenuImage = new XenialMenuImage
            {
                image_set_entity_id = _standardImageSetEntityId,
                media_library_entity_id = _standardMediaLibraryEntityId,
                image_description = _largeImageDescription,
                image_set_id = _menuLargeImageSetEntityId,
                external_url = _largeImageUrl,
                source_url = _largeImageUrl
            };

            XenialMenuImage[] xenialMenuImages = { xenialSmallMenuImage, xenialLargeMenuImage };

            XenialMenu[] xenialMenus = {
                new XenialMenu { images = xenialMenuImages }
            };

            xenialData.menus = xenialMenus;

            List<SynchronizationImage> result = _xenialMenuImageBuilder.BuildSynchronizationImages(xenialData, "NonMatchingMenuImageEntityId", _categorySmallImageSetEntityId);
            True(result.Count == 1);
            True(result[0].Filename == _smallImageDescription);
            True(result[0].ImageUrl == _smallImageUrl);
        }

        [Fact]
        public void BuildSynchronizationImages_MultipleCategoryImages_FiltersByCategoryImage()
        {
            XenialImage smallXenialImage = new XenialImage
            {
                image_set_id = _categorySmallImageSetEntityId,
                source_url = _smallImageUrl,
                tag = _smallImageDescription
            };

            XenialImage largeXenialImage = new XenialImage
            {
                image_set_id = _categoryLargeImageSetEntityId,
                source_url = _largeImageUrl,
                tag = _largeImageDescription
            };

            XenialImage[] xenialImages = { smallXenialImage, largeXenialImage };

            XenialMenu[] xenialMenus = 
            {
                new XenialMenu 
                {
                    categories = new XenialCategory[] 
                    {
                        new XenialCategory 
                        {
                            images = xenialImages
                        }
                    }
                }
            };

            XenialData xenialData = new XenialData
            {
                menus = xenialMenus
            };

            List<SynchronizationImage> result = _xenialMenuImageBuilder.BuildSynchronizationImages(xenialData, _menuSmallImageSetEntityId, _categorySmallImageSetEntityId);
            True(result.Count == 1);
            True(result[0].Filename == _smallImageDescription);
            True(result[0].ImageUrl == _smallImageUrl);
        }

        [Fact]
        public void BuildSynchronizationImages_SingleCategoryImage_ReturnsEvenIfNotMatchingFilter()
        {
            XenialImage smallXenialImage = new XenialImage
            {
                image_set_id = _categorySmallImageSetEntityId,
                source_url = _smallImageUrl,
                tag = _smallImageDescription
            };

            XenialImage[] xenialImages = { smallXenialImage };

            XenialMenu[] xenialMenus =
            {
                new XenialMenu
                {
                    categories = new XenialCategory[]
                    {
                        new XenialCategory
                        {
                            images = xenialImages
                        }
                    }
                }
            };

            XenialData xenialData = new XenialData
            {
                menus = xenialMenus
            };

            List<SynchronizationImage> result = _xenialMenuImageBuilder.BuildSynchronizationImages(xenialData, _menuSmallImageSetEntityId, _categoryLargeImageSetEntityId);
            True(result.Count == 1);
            True(result[0].Filename == _smallImageDescription);
            True(result[0].ImageUrl == _smallImageUrl);
        }

        [Fact]
        public void BuildSynchronizationImages_MultipleCategoryImagesNoMatch_ReturnsFirstImage()
        {
            XenialImage smallXenialImage = new XenialImage
            {
                image_set_id = _categorySmallImageSetEntityId,
                source_url = _smallImageUrl,
                tag = _smallImageDescription
            };

            XenialImage largeXenialImage = new XenialImage
            {
                image_set_id = _categoryLargeImageSetEntityId,
                source_url = _largeImageUrl,
                tag = _largeImageDescription
            };

            XenialImage[] xenialImages = { smallXenialImage, largeXenialImage };

            XenialMenu[] xenialMenus =
            {
                new XenialMenu
                {
                    categories = new XenialCategory[]
                    {
                        new XenialCategory
                        {
                            images = xenialImages
                        }
                    }
                }
            };

            XenialData xenialData = new XenialData
            {
                menus = xenialMenus
            };

            List<SynchronizationImage> result = _xenialMenuImageBuilder.BuildSynchronizationImages(xenialData, _menuSmallImageSetEntityId, "NotMatchingFilter");
            True(result.Count == 1);
            True(result[0].Filename == _smallImageDescription);
            True(result[0].ImageUrl == _smallImageUrl);
        }
    }
}
