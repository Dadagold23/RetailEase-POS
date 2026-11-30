using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Synchronization.Tests
{
    public class XenialItemImageBuilderTests
    {
        private XenialItemImageBuilder _xenialItemImage = new XenialItemImageBuilder();
        private readonly string _mediumImageSetEntityId = "Medium";
        private readonly string _largeImageSetEntityId = "Large";
        private readonly string _mediumFilename = "226204-135_Classic_AllBeef_hotdog.png";
        private readonly string _largeFilename = "226204-135_Classic_AllBeef_hotdog_large.png";
        private readonly string _mediumImageUrl = @"https://media.xenial.com/company_6319e0496f7fc05d2dfd881e/product-images/226204-135_Classic_AllBeef_hotdog.png";
        private readonly string _largeImageUrl = @"https://media.xenial.com/company_6319e0496f7fc05d2dfd881e/product-images/226204-135_Classic_AllBeef_hotdog_large.png";

        [Fact]
        public void BuildSynchronizationImages_MultipleImages_FiltersByProductImage()
        {
            XenialItem xenialItem = new XenialItem();
            XenialImage mediumXenialImage = new XenialImage
            {
                image_set_entity_id = _mediumImageSetEntityId,
                source_url = _mediumImageUrl,
                tag = _mediumFilename
            };

            XenialImage largeXenialImage = new XenialImage
            {
                image_set_entity_id = _largeImageSetEntityId,
                source_url = _largeImageUrl,
                tag = _largeFilename
            };

            XenialImage[] xenialImages = { mediumXenialImage, largeXenialImage };
            xenialItem.images = xenialImages;

            SynchronizationImage result = _xenialItemImage.BuildSynchronizationImage(xenialItem, _mediumImageSetEntityId);
            True(result.Filename == _mediumFilename);
            True(result.ImageUrl == _mediumImageUrl);
        }

        [Fact]
        public void BuildSynchronizationImages_SingleImage_ReturnsEvenIfNotMatchingFilter()
        {
            string nonMatchingImageSetEntityId = "No Match";
            
            XenialItem xenialItem = new XenialItem();
            XenialImage xenialImage = new XenialImage
            {
                image_set_entity_id = _mediumImageSetEntityId,
                source_url = _mediumImageUrl,
                tag = _mediumFilename
            };

            XenialImage[] xenialImages = { xenialImage };
            xenialItem.images = xenialImages;

            SynchronizationImage result = _xenialItemImage.BuildSynchronizationImage(xenialItem, nonMatchingImageSetEntityId);
            True(result.Filename == _mediumFilename);
            True(result.ImageUrl == _mediumImageUrl);
        }

        [Fact]
        public void BuildSynchronizationImages_MultipleImagesNoMatch_ReturnsFirstImage()
        {
            string smallImageSetEntityId = "Small";
            
            XenialItem xenialItem = new XenialItem();
            XenialImage mediumXenialImage = new XenialImage
            {
                image_set_entity_id = _mediumImageSetEntityId,
                source_url = _mediumImageUrl,
                tag = _mediumFilename
            };

            XenialImage largeXenialImage = new XenialImage
            {
                image_set_entity_id = _largeImageSetEntityId,
                source_url = _largeImageUrl,
                tag = _largeFilename
            };

            XenialImage[] xenialImages = { mediumXenialImage, largeXenialImage };
            xenialItem.images = xenialImages;

            //Pass the entity id that does not match either of the images
            SynchronizationImage result = _xenialItemImage.BuildSynchronizationImage(xenialItem, smallImageSetEntityId);
            True(result.Filename == _mediumFilename);
            True(result.ImageUrl == _mediumImageUrl);
        }

        [Fact]
        public void BuildSynchronizationImages_NoImages_ReturnsNull()
        {
            XenialItem xenialItem = new XenialItem();
            
            XenialImage[] xenialImages = { };
            xenialItem.images = xenialImages;

            //Pass the entity id that does not match either of the images
            SynchronizationImage result = _xenialItemImage.BuildSynchronizationImage(xenialItem, string.Empty);
            True(result == null);
        }
    }
}
