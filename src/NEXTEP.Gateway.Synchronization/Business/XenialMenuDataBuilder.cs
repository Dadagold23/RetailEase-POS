using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.Synchronization.Enumerations;
using System.Text;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Synchronization.Business
{
    /// <summary>
    /// Helper class to construct MENUDATA element
    /// </summary>
    public class XenialMenuDataBuilder
    {
        /// <summary>
        /// Construct XElement containing attributes for type, menutemplate, categorytemplate, group template, and
        /// base64 string of JSON menu passed in
        /// </summary>
        /// <param name="menuJSON"></param>
        /// <param name="menuDataType"></param>
        /// <param name="thirdPartyMenuSyncSettings"></param>
        /// <returns></returns>
        public XElement Build(string menuJSON, MenuDataType menuDataType, ThirdPartyMenuSyncSettings thirdPartyMenuSyncSettings)
        {
            var menuJSONBytes = Encoding.UTF8.GetBytes(menuJSON);
            var menuJSONBase64 = System.Convert.ToBase64String(menuJSONBytes);

            XElement menu = new XElement("MENUS",
                                new XElement("MENUDATA",
                                    new XAttribute("type", menuDataType.ToString().ToLower()),
                                    new XAttribute("menutemplate", thirdPartyMenuSyncSettings.MenuTemplate ?? string.Empty),
                                    new XAttribute("categorytemplate", thirdPartyMenuSyncSettings.MenuCategoryTemplate ?? string.Empty),
                                    new XAttribute("grouptemplate", thirdPartyMenuSyncSettings.MenuItemGroupTemplate ?? string.Empty),
                                    new XAttribute("itemoptionstemplate", thirdPartyMenuSyncSettings.ItemOptionsTemplate ?? string.Empty),
                                    new XAttribute("variationstemplate", thirdPartyMenuSyncSettings.VariationsTemplate ?? string.Empty),
                                    new XAttribute("manymodsqtytemplate", thirdPartyMenuSyncSettings.ManyModifierQuantityTemplate ?? string.Empty),
                                    new XAttribute("manymodstemplate", thirdPartyMenuSyncSettings.ManyModifierTemplate ?? string.Empty),
                                    new XAttribute("showpriceflag", thirdPartyMenuSyncSettings.ShowPriceFlag?.ToString() ?? string.Empty),
                                        new XElement("DATA", menuJSONBase64)));

            return menu;
        }
    }
}