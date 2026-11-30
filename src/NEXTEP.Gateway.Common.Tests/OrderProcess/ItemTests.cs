
using NEXTEP.Gateway.OrderProcess.Item;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Xunit;
using static Xunit.Assert;
namespace Common.API.Tests.OrderProcess
{
    public class ItemTests
    {
        private SortedDictionary<Text.TextType, SortedDictionary<string, Text>> _textSortedDictionary;
        private XmlWriter _writer;
        private StringBuilder _builder;
        private Item _item;
        private Text _text;

        private void SetupXmlWriter()
        {
            _builder = new StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            _writer = XmlWriter.Create(_builder, settings);
        }
        private SortedDictionary<string, Text> CreateTextSubSet()
        {
            SortedDictionary<string, Text> subSet = new SortedDictionary<string, Text>();
            subSet.Add("English", _text);
            return subSet;
        }

        public ItemTests()
        {
            _textSortedDictionary = new SortedDictionary<Text.TextType, SortedDictionary<string, Text>>();
            SetupXmlWriter();
            _item = new Item();
            _text = new Text();
        }

        [Fact(DisplayName = "AddTextNode(): Dictionary is empty. Writer string is empty.")]
        public void DictionaryIsEmpty_ReturnsWriterWithEmptyString()
        {
            _item.AddTextNode(_writer, _textSortedDictionary, Text.TextType.POSText);
            _writer.Close();
            Empty(_builder.ToString());
        }
        [Fact(DisplayName = "AddTextNode(): Dictionary has data, but none we're looking for. Writer string is empty.")]
        public void DictionaryHasData_NoneThatMatch_StringBuilderWillBeEmpty()
        {
            _textSortedDictionary.Add(Text.TextType.ReceiptText, CreateTextSubSet());
            _item.AddTextNode(_writer, _textSortedDictionary, Text.TextType.POSText);
            _writer.Close();
            Empty(_builder.ToString());
        }
        [Theory(DisplayName = "AddTextNode(): Has specific element xml")]
        [InlineData(Text.TextType.ButtonText, "BUTTONTEXT", "buttontext")]
        [InlineData(Text.TextType.ReceiptText, "RECEIPTTEXT", "receipttext")]
        [InlineData(Text.TextType.KitchenText, "KITCHENTEXT", "kitchentext")]
        [InlineData(Text.TextType.Description, "DESCRIPTION", "descriptiontext")]
        [InlineData(Text.TextType.MenuBoardText, "MENUBOARDTEXT", "menuboardtext")]
        [InlineData(Text.TextType.MenuBoardDescription, "MENUBOARDDESCRIPTION", "menuboarddescription")]
        [InlineData(Text.TextType.POSText, "POSTEXT", "postext")]
        public void DictionaryHasDataWeWant_ReturnsStringWithXml(Text.TextType textType, string elName, string attrName)
        {
            _text.LanguageId = "English";
            _text.ItemText = "TestText";

            _textSortedDictionary.Add(textType, CreateTextSubSet());
            _item.AddTextNode(_writer, _textSortedDictionary, textType);
            _writer.Close();
            Equal($"<{elName} languageid=\"English\" {attrName}=\"TestText\" />", _builder.ToString());
        }
        [Theory(DisplayName = "AddTextNode(): Has button text but not specified element.")]
        [InlineData(Text.TextType.ReceiptText, "RECEIPTTEXT", "receipttext")]
        [InlineData(Text.TextType.KitchenText, "KITCHENTEXT", "kitchentext")]
        [InlineData(Text.TextType.Description, "DESCRIPTION", "descriptiontext")]
        [InlineData(Text.TextType.MenuBoardText, "MENUBOARDTEXT", "menuboardtext")]
        [InlineData(Text.TextType.MenuBoardDescription, "MENUBOARDDESCRIPTION", "menuboarddescription")]
        [InlineData(Text.TextType.POSText, "POSTEXT", "postext")]
        public void ButtonTextExists_NotTheSpecifiedElement_ReturnXmlWillHaveAnEmptyAttributeValue(Text.TextType textType, string elName, string attrName)
        {
            _text.LanguageId = "English";
            _text.ItemText = "TestText";

            _textSortedDictionary.Add(Text.TextType.ButtonText, CreateTextSubSet());
            _item.AddTextNode(_writer, _textSortedDictionary, textType);
            _writer.Close();
            Equal($"<{elName} languageid=\"English\" {attrName}=\"\" />", _builder.ToString());
        }
    }
}
