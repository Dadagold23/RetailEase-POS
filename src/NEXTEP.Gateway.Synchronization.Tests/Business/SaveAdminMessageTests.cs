using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Synchronization.Tests
{
    public class SaveAdminMessageTests
    {
        private readonly SaveAdminMessage _saveAdminMessage = new SaveAdminMessage();
        
        [Fact]
        public void BuildSaveAdminMessage_OnlyItems_ReturnsExpectedSaveAdminMessage()
        {
            SaveAdminMessageParameters saveAdminMessageParameters = GetBaseSaveAdminMessageParameters();

            XElement itemsXml = XElement.Parse(ReadResource("Items.xml"));

            saveAdminMessageParameters.Items = itemsXml.ToString();

            string result = _saveAdminMessage.Build(saveAdminMessageParameters);
            XDocument saveAdminMessage = XDocument.Parse(result);
            XDocument expectedContents = XDocument.Parse(ReadResource("ItemsAdminMessage.xml"));

            True(XNode.DeepEquals(saveAdminMessage.Root, expectedContents.Root));
        }

        [Fact]
        public void BuildSaveAdminMessage_WithEOSMenus_ReturnsExpectedSaveAdminMessage()
        {
            SaveAdminMessageParameters saveAdminMessageParameters = GetBaseSaveAdminMessageParameters();

            saveAdminMessageParameters.EosMenus = "<EOSMENUS/>";
            string result = _saveAdminMessage.Build(saveAdminMessageParameters);
            XDocument saveAdminMessage = XDocument.Parse(result);
            XDocument expectedContents = XDocument.Parse(ReadResource("ItemsAdminMessageWithEOSMenus.xml"));

            True(XNode.DeepEquals(saveAdminMessage.Root, expectedContents.Root));
        }

        [Fact]
        public void BuildSaveAdminMessage_WithMenus_ReturnsExpectedSaveAdminMessage()
        {
            SaveAdminMessageParameters saveAdminMessageParameters = GetBaseSaveAdminMessageParameters();

            saveAdminMessageParameters.Menus = "<MENUS/>";
            string result = _saveAdminMessage.Build(saveAdminMessageParameters);
            XDocument saveAdminMessage = XDocument.Parse(result);
            XDocument expectedContents = XDocument.Parse(ReadResource("ItemsAdminMessageWithMenus.xml"));

            True(XNode.DeepEquals(saveAdminMessage.Root, expectedContents.Root));
        }

        [Fact]
        public void BuildSaveAdminMessage_WithMenuBoards_ReturnsExpectedSaveAdminMessage()
        {
            SaveAdminMessageParameters saveAdminMessageParameters = GetBaseSaveAdminMessageParameters();

            saveAdminMessageParameters.MenuBoards = "<MENUBOARDS/>";
            string result = _saveAdminMessage.Build(saveAdminMessageParameters);
            XDocument saveAdminMessage = XDocument.Parse(result);
            XDocument expectedContents = XDocument.Parse(ReadResource("ItemsAdminMessageWithMenuBoards.xml"));

            True(XNode.DeepEquals(saveAdminMessage.Root, expectedContents.Root));
        }

        [Fact]
        public void BuildSaveAdminMessage_WithAll_ReturnsExpectedSaveAdminMessage()
        {
            SaveAdminMessageParameters saveAdminMessageParameters = GetBaseSaveAdminMessageParameters();

            saveAdminMessageParameters.MenuBoards = "<MENUBOARDS/>";
            saveAdminMessageParameters.Menus = "<MENUS/>";
            saveAdminMessageParameters.EosMenus = "<EOSMENUS/>";
            string result = _saveAdminMessage.Build(saveAdminMessageParameters);
            XDocument saveAdminMessage = XDocument.Parse(result);
            XDocument expectedContents = XDocument.Parse(ReadResource("ItemsAdminMessageWithAllOptional.xml"));

            True(XNode.DeepEquals(saveAdminMessage.Root, expectedContents.Root));
        }

        private SaveAdminMessageParameters GetBaseSaveAdminMessageParameters()
        {
            XElement itemsXml = XElement.Parse(ReadResource("Items.xml"));

            SaveAdminMessageParameters saveAdminMessageParameters = new SaveAdminMessageParameters
            {
                LocationIdentifier = "NLWHA004",
                LocationMenuId = "3887",
                Source = "1",
                SourceText = "Item synchronization",
                ItemClasses = "<ITEMCLASSES/>",
                Items = itemsXml.ToString()
            };

            return saveAdminMessageParameters;
        }

        private string ReadResource(string name)
        {
            var assembly = Assembly.GetExecutingAssembly();
            string resourcePath = name;

            resourcePath = assembly.GetManifestResourceNames()
                .Single(str => str.EndsWith(name));

            using (Stream stream = assembly.GetManifestResourceStream(resourcePath))
            using (StreamReader reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
