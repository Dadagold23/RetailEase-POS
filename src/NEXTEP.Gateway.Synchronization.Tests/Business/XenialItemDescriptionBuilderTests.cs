using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Enumerations;
using NEXTEP.Gateway.Synchronization.Model;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Synchronization.Tests
{
    public class XenialItemDescriptionBuilderTests
    {
        private string _formalName = "Formal Name";
        private string _menuCaption = "Menu Caption";
        private string _itemDescription = "Description";
        private string _shortDescription = "ItemDescription";

        [Fact]
        public void ParseItemDescription_FormalNameWithMultipleOptions_ReturnsExpectedValue()
        {
            ItemDescriptionSync itemDescriptionSync = ItemDescriptionSync.FormalName;
            string[] itemDescriptionOptionArray = new string[4] { _formalName, _menuCaption, _itemDescription, _shortDescription };
            
            string description = XenialItemDescriptionBuilder.ParseItemDescription(itemDescriptionOptionArray, itemDescriptionSync);

            True(description == _formalName);
        }

        [Fact]
        public void ParseItemDescription_MenuCaptionWithMultipleOptions_ReturnsExpectedValue()
        {
            ItemDescriptionSync itemDescriptionSync = ItemDescriptionSync.MenuCaption;
            string[] itemDescriptionOptionArray = new string[4] { _formalName, _menuCaption, _itemDescription, _shortDescription };

            string description = XenialItemDescriptionBuilder.ParseItemDescription(itemDescriptionOptionArray, itemDescriptionSync);

            True(description == _menuCaption);
        }

        [Fact]
        public void ParseItemDescription_ItemDescriptionWithMultipleOptions_ReturnsExpectedValue()
        {
            ItemDescriptionSync itemDescriptionSync = ItemDescriptionSync.ItemDescription;
            string[] itemDescriptionOptionArray = new string[4] { _formalName, _menuCaption, _itemDescription, _shortDescription };

            string description = XenialItemDescriptionBuilder.ParseItemDescription(itemDescriptionOptionArray, itemDescriptionSync);

            True(description == _itemDescription);
        }

        [Fact]
        public void ParseItemDescription_ShortDescriptionWithMultipleOptions_ReturnsExpectedValue()
        {
            ItemDescriptionSync itemDescriptionSync = ItemDescriptionSync.ShortDescription;
            string[] itemDescriptionOptionArray = new string[4] { _formalName, _menuCaption, _itemDescription, _shortDescription };

            string description = XenialItemDescriptionBuilder.ParseItemDescription(itemDescriptionOptionArray, itemDescriptionSync);

            True(description == _shortDescription);
        }

        [Fact]
        public void ParseItemDescription_ShortDescriptionEmpty_ReturnsFormalName()
        {
            ItemDescriptionSync itemDescriptionSync = ItemDescriptionSync.ShortDescription;
            string[] itemDescriptionOptionArray = new string[4] { _formalName, _menuCaption, _itemDescription, null };

            string description = XenialItemDescriptionBuilder.ParseItemDescription(itemDescriptionOptionArray, itemDescriptionSync);

            True(description == _formalName);
        }

        [Fact]
        public void ParseItemDescription_ItemDescriptionEmpty_ReturnsFormalName()
        {
            ItemDescriptionSync itemDescriptionSync = ItemDescriptionSync.ItemDescription;
            string[] itemDescriptionOptionArray = new string[4] { _formalName, _menuCaption, null, _shortDescription };

            string description = XenialItemDescriptionBuilder.ParseItemDescription(itemDescriptionOptionArray, itemDescriptionSync);

            True(description == _formalName);
        }

        [Fact]
        public void ParseItemDescription_MenuCaptionEmpty_ReturnsFormalName()
        {
            ItemDescriptionSync itemDescriptionSync = ItemDescriptionSync.MenuCaption;
            string[] itemDescriptionOptionArray = new string[4] { _formalName, null, _itemDescription, _shortDescription };

            string description = XenialItemDescriptionBuilder.ParseItemDescription(itemDescriptionOptionArray, itemDescriptionSync);

            True(description == _formalName);
        }

        [Fact]
        public void ParseItemDescription_FormalNameEmpty_ReturnsEmptyString()
        {
            ItemDescriptionSync itemDescriptionSync = ItemDescriptionSync.FormalName;
            string[] itemDescriptionOptionArray = new string[4] { null, _menuCaption, _itemDescription, _shortDescription };

            string description = XenialItemDescriptionBuilder.ParseItemDescription(itemDescriptionOptionArray, itemDescriptionSync);

            True(description == string.Empty);
        }

        [Fact]
        public void ParseItemDescription_ItemDescriptionAndShortDescriptionEmpty_ReturnsFormalName()
        {
            ItemDescriptionSync itemDescriptionSync = ItemDescriptionSync.FormalName;
            string[] itemDescriptionOptionArray = new string[4] { _formalName, _menuCaption, null, null };

            string description = XenialItemDescriptionBuilder.ParseItemDescription(itemDescriptionOptionArray, itemDescriptionSync);

            True(description == _formalName);
        }
    }
}
