using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.Script.Serialization;
using System.Xml.Linq;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Synchronization.Tests
{
    public class XenialMenuDataBuilderTests
    {
        private XenialMenuDataBuilder _xenialMenuDataBuilder;

        [Fact]
        public void BuildMenuData_Standard_ValuesAreCorrect()
        {
            //menu.json is an actual Xenial menu previously downloaded
            string menu = ReadResource("menu.json");
            string menuCategoryTemplate = "menucategorytemplate";
            string menuItemGroupTemplate = "menucategorytemplate";
            string menuTemplate = "menutemplate";
            string itemOptionsTemplate = "itemoptionstemplate";
            string manyModsTemplate = "manymodstemplate";
            string manyModsQtyTemplate = "manymodsqtytemplate";
            string variationsTemplate = "variationstemplate";
            bool? showPriceFlag = true;

            _xenialMenuDataBuilder = new XenialMenuDataBuilder();
            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings
            {
                MenuCategoryTemplate = menuCategoryTemplate,
                MenuItemGroupTemplate = menuItemGroupTemplate,
                MenuTemplate = menuTemplate,
                ItemOptionsTemplate = itemOptionsTemplate,
                ManyModifierTemplate = manyModsTemplate,
                ManyModifierQuantityTemplate = manyModsQtyTemplate,
                VariationsTemplate = variationsTemplate,
                ShowPriceFlag = showPriceFlag
            };

            XElement menuData = _xenialMenuDataBuilder.Build(menu, Enumerations.MenuDataType.XenialXME, thirdPartyMenuSyncSettings);

            True(menuData.Descendants().Attributes("type").Count() == 1);
            True(menuData.Descendants().Attributes("type").First().Value == "xenialxme");

            True(menuData.Descendants().Attributes("menutemplate").Count() == 1);
            True(menuData.Descendants().Attributes("menutemplate").First().Value == menuTemplate);

            True(menuData.Descendants().Attributes("categorytemplate").Count() == 1);
            True(menuData.Descendants().Attributes("categorytemplate").First().Value == menuCategoryTemplate);

            True(menuData.Descendants().Attributes("grouptemplate").Count() == 1);
            True(menuData.Descendants().Attributes("grouptemplate").First().Value == menuItemGroupTemplate);

            True(menuData.Descendants().Attributes("itemoptionstemplate").Count() == 1);
            True(menuData.Descendants().Attributes("itemoptionstemplate").First().Value == itemOptionsTemplate);

            True(menuData.Descendants().Attributes("variationstemplate").Count() == 1);
            True(menuData.Descendants().Attributes("variationstemplate").First().Value == variationsTemplate);

            True(menuData.Descendants().Attributes("manymodstemplate").Count() == 1);
            True(menuData.Descendants().Attributes("manymodstemplate").First().Value == manyModsTemplate);

            True(menuData.Descendants().Attributes("manymodsqtytemplate").Count() == 1);
            True(menuData.Descendants().Attributes("manymodsqtytemplate").First().Value == manyModsQtyTemplate);

            True(menuData.Descendants().Attributes("showpriceflag").Count() == 1);
            True(menuData.Descendants().Attributes("showpriceflag").First().Value == showPriceFlag.ToString());


            True(menuData.Descendants().Elements("DATA").Count() == 1);
            string decodedMenuJSON = Decode(menuData.Descendants().Elements("DATA").First().Value);
            JavaScriptSerializer js = new JavaScriptSerializer();
            XenialData xenMenus = js.Deserialize<XenialData>(decodedMenuJSON);

            //check data to see that xenMenus was able to be deserialized
            True(xenMenus.menus.Count() == 2);
        }

        [Fact]
        public void BuildMenuData_NullThirdPartySettings_ValuesAreEmptyStrings()
        {
            //menu.json is an actual Xenial menu previously downloaded
            string menu = ReadResource("menu.json");
            
            _xenialMenuDataBuilder = new XenialMenuDataBuilder();
            ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings = new ThirdPartyMenuSyncSettings();
            
            XElement menuData = _xenialMenuDataBuilder.Build(menu, Enumerations.MenuDataType.XenialXME, thirdPartyMenuSyncSettings);

            True(menuData.Descendants().Attributes("type").Count() == 1);
            True(menuData.Descendants().Attributes("type").First().Value == "xenialxme");

            True(menuData.Descendants().Attributes("menutemplate").Count() == 1);
            True(menuData.Descendants().Attributes("menutemplate").First().Value == string.Empty);

            True(menuData.Descendants().Attributes("categorytemplate").Count() == 1);
            True(menuData.Descendants().Attributes("categorytemplate").First().Value == string.Empty);

            True(menuData.Descendants().Attributes("grouptemplate").Count() == 1);
            True(menuData.Descendants().Attributes("grouptemplate").First().Value == string.Empty);

            True(menuData.Descendants().Attributes("itemoptionstemplate").Count() == 1);
            True(menuData.Descendants().Attributes("itemoptionstemplate").First().Value == string.Empty);

            True(menuData.Descendants().Attributes("variationstemplate").Count() == 1);
            True(menuData.Descendants().Attributes("variationstemplate").First().Value == string.Empty);

            True(menuData.Descendants().Attributes("manymodstemplate").Count() == 1);
            True(menuData.Descendants().Attributes("manymodstemplate").First().Value == string.Empty);

            True(menuData.Descendants().Attributes("manymodsqtytemplate").Count() == 1);
            True(menuData.Descendants().Attributes("manymodsqtytemplate").First().Value == string.Empty);

            True(menuData.Descendants().Attributes("showpriceflag").Count() == 1);
            True(menuData.Descendants().Attributes("showpriceflag").First().Value == string.Empty);
        }

        private string Decode(string menuJSONBase64)
        {
            byte[] base64EncodedBytes = System.Convert.FromBase64String(menuJSONBase64);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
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
