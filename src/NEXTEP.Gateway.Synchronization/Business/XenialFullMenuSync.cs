using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Model;
using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.IO;
using System.Net;
using System.Xml;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Synchronization.Business;
using System.Xml.Linq;
using NEXTEP.Gateway.Synchronization.Enumerations;

namespace NEXTEP.Gateway.Sync.Business
{
    /// <summary>
    /// Xenial Full Menu Sync
    /// </summary>
    public class XenialFullMenuSync : BaseSync
    {
        private const string XENIAL_PUT_MENU = "menu?timestamp=";
        private const string XENIAL_GET_MENU_STATUS = "menu-status/";
        private const string XENIAL_GET_MENU = "menu/";

        public const string METHOD_GET = "GET";
        public const string METHOD_POST = "POST";
        public const string METHOD_PUT = "PUT";

        private XmlElement _settingsXml;
        private OAuth2 _accessToken;
        private Dictionary<string, string> _addedItems;

        //To avoid calling the xenial menu api more than once, store the result of the call so it can 
        //be used to sync images not tied to items.
        private XenialData _xenMenus;
        
        //To avoid calling the xenial menu api more than once, store the result of the JSON menu
        //object so it can be used to persist the menu as a base 64 string in our xml
        private string _xenialMenuJSONFormat = string.Empty;

        private string GetSetting(string setting, string locationId, string defaultValue)
        {
            XmlElement settingsXml = null;
            string settingValue = string.Empty;

            if (string.IsNullOrWhiteSpace(settingValue))
            {
                if (!string.IsNullOrWhiteSpace(locationId))
                {
                    settingsXml = (XmlElement)_settingsXml.SelectSingleNode("xenLocation[@id='" + locationId + "']");
                }
                else
                {
                    settingsXml = _settingsXml;
                }

                if (settingsXml != null)
                {
                    settingValue = settingsXml.GetAttribute(setting);
                }
            }

            if (string.IsNullOrWhiteSpace(settingValue))
            {
                return defaultValue;
            }

            return settingValue;
        }

        private string XPRTApiEndPoint => GetSetting("xprtapiendpoint", string.Empty, ""); // token integrator api
        private string XMEApiEndPoint => GetSetting("xmeapiendpoint", string.Empty, ""); // menu engine api
        private string ProductionCompanyId => GetSetting("productioncompanyid", string.Empty, ""); // designated by Xenial
        private string ProductImage => GetSetting("productimage", string.Empty, string.Empty);
        private string MenuImage => GetSetting("menuimage", string.Empty, string.Empty);
        private string MenuCategoryImage => GetSetting("categoryimage", string.Empty, string.Empty);

        private string SiteId(string locationId)
        {
            return GetSetting("xensiteid", locationId, string.Empty);
        }
        private string APIKeyId(string locationId)
        {
            return GetSetting("apikeyid", locationId, string.Empty);
        }
        private string APIKeySecret(string locationId)
        {
            return GetSetting("apikeysecret", locationId, string.Empty);
        }

        private string ItemNameSyncOption(string locationId)
        {
            return GetSetting("xenitemnamesyncoption", locationId, "1");
        }

        private ItemDescriptionSync ItemDescriptionSyncOption(string locationId)
        {
            ItemDescriptionSync itemDescriptionSync = ItemDescriptionSync.FormalName;
            string setting = GetSetting("xenitemdescriptionsyncoption", locationId, "1");
            if (!string.IsNullOrEmpty(setting))
            {
                if (Enum.TryParse(setting, out ItemDescriptionSync itemDescriptionSyncParsed))
                {
                    itemDescriptionSync = itemDescriptionSyncParsed;
                }
            }
            return itemDescriptionSync;
        }

        private string XMEOrderSourceIds(string locationId)
        {
            return GetSetting("xmeordersourceids", locationId, "Kiosk");
        }
        /// <summary>
        /// Retrieve the POS interface settings from the server config, and request the menu items from the 3rd party api
        /// </summary>
        /// <returns></returns>
        protected override List<SynchronizationItem> GetItemsToProcess()
        {
            List<SynchronizationItem> xenItems = new List<SynchronizationItem>();
            string menuId = string.Empty; // Menu Id passed from webhook

            try
            {
                // grab the xenial POS Interface settings
                _settingsXml = (XmlElement)GetServerConfigXml.SelectSingleNode("configuration/custom-settings/xenial");

                // only sync the items if the xenial settings were found
                if (_settingsXml != null)
                {
                    // check if the webhook sent down the menu id
                    if (!string.IsNullOrEmpty(OptionalData))
                    {
                        menuId = OptionalData;
                    }

                    // if the menuid is provided, the process of building the list of menu items can be skipped
                    if (!string.IsNullOrEmpty(menuId))
                    {
                        xenItems = GetXenialItems(Location.LocationIdentifier, menuId);
                    }
                    else
                    {
                        xenItems = BuildRetrieveXenialItems(Location.LocationIdentifier);
                    }
                }
                else
                {
                    Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.GetItemsToProcess: Failed to retrieve the pos interface settings for location {Location.LocationId}. Unable to request an updated list of menu items.");
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
            }

            return xenItems;
        }

        /// <summary>
        /// For Xenial Sync, we do want to disable items that are currently in the menu 
        /// but are not in the list of items found to sync
        /// </summary>
        /// <returns></returns>
        protected override bool ShouldDisableItemsNotProvidedBySync()
        {
            return true;
        }

        /// <summary>
        /// Xenial specific override to build menu and menu category images
        /// </summary>
        /// <returns></returns>
        protected override List<SynchronizationImage> GetSynchronizationImagesNotLinkedToItems()
        {
            XenialMenuImageBuilder xenialMenuImageBuilder = new XenialMenuImageBuilder();
            List<SynchronizationImage> synchronizationImages = xenialMenuImageBuilder.BuildSynchronizationImages(_xenMenus, MenuImage, MenuCategoryImage);
            return synchronizationImages;
        }

        /// <summary>
        /// Save MENUDATA to MENU node. This is used to save Xenial's menu in JSON format
        /// directly into our menus xml so it can be used for Xenial specific rendering
        /// in the front end.
        /// </summary>
        protected override void SaveMenuData(string locationId, string locationMenuId)
        {
            XenialMenuDataBuilder menuDataBuilder = new XenialMenuDataBuilder();
            XElement menusData = menuDataBuilder.Build(_xenialMenuJSONFormat, Synchronization.Enumerations.MenuDataType.XenialXME, SyncSettings);

            string text = "Saved MENUDATA to LocationMenus via Xenial Full Menu Sync.";

            Audit audit = new Audit(Company.CompanyId, Audit.AuditAction.Add, "LocationMenus", new Guid(locationId), text);
            audit.AddDetail(Audit.AuditAction.Publish, "MenusXml", null);
            audit.Save();

            MenuManagement.SaveLocationMenuDataToLive(Company.CompanyId, locationId, menusData.ToString(SaveOptions.DisableFormatting), audit.AuditId, locationMenuId, UserId);
        }

        /// <summary>
        /// For Xenial Full Menu Sync, because the menusXml is a custom built Xml node
        /// if menu integration is turned on we don't want to FormatMenusXml during publish because
        /// the menus xml is non-standard.
        /// </summary>
        /// <returns></returns>
        protected override bool ShouldFormatMenusXml()
        {
            return !SyncSettings.EnableMenuIntegration;
        }

        private List<SynchronizationItem> BuildRetrieveXenialItems(string locationId)
        {
            List<SynchronizationItem> xenialItems = new List<SynchronizationItem>();

            try
            {
                // make the PUT call to build the menu
                string menuId = string.Empty;
                string timestamp = string.Empty;
                string url = $"{XMEApiEndPoint}{XENIAL_PUT_MENU}{DateTime.Now.ToString("yyyy-MM-dd")}T23:59:59.590Z";

                // menu items build format settings
                XenialMenuBuildParams xenialMenuBuildParams = new XenialMenuBuildParams();
                xenialMenuBuildParams.include_inactive = false;
                xenialMenuBuildParams.include_default_bundle_products = "true";
                xenialMenuBuildParams.order_source_ids = XMEOrderSourceIds(locationId).Split(',');
                xenialMenuBuildParams.include_image_sets = true;

                JavaScriptSerializer js = new JavaScriptSerializer();
                string menuBuildParams = js.Serialize(xenialMenuBuildParams);

                // initiate a new menu build
                string jsonObj = CallAPI(string.Empty, locationId, false, url, METHOD_PUT, menuBuildParams);
                if (jsonObj.Length > 0)
                {
                    BuildMenuResponse buildMenuResp = new BuildMenuResponse();
                    buildMenuResp = js.Deserialize<BuildMenuResponse>(jsonObj);
                    menuId = buildMenuResp.mcid;
                    timestamp = buildMenuResp.timestamp;
                    Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.BuildRetrieveXenialItems: Initiated build for menu {menuId} at {timestamp} for location {locationId}");
                }
                else
                {
                    throw new Exception($"XenialFullMenuSync.BuildRetrieveXenialItems: Failed to initiate menu build for location {locationId}");
                }

                // verify that the menu build process was successful and is now available
                if (!string.IsNullOrEmpty(menuId))
                {
                    string menuStatus = "pending";
                    DateTime timerStart = DateTime.UtcNow;
                    double maxWaitPeriod = 5.0;
                    while (menuStatus.ToLower() == "pending" && DateTime.UtcNow <= timerStart.AddMinutes(maxWaitPeriod))
                    {
                        // allow the menu build process time to complete before verifying the status
                        // set to every 30 seconds to avoid spamming the API
                        Thread.Sleep(TimeSpan.FromMinutes(0.5));

                        // check the menu build status
                        url = $"{XMEApiEndPoint}{XENIAL_GET_MENU_STATUS}{menuId}";
                        jsonObj = CallAPI(string.Empty, locationId, false, url, METHOD_GET);
                        if (jsonObj != null)
                        {
                            MenuStatusResponse menuStatusResp = new MenuStatusResponse();
                            menuStatusResp = js.Deserialize<MenuStatusResponse>(jsonObj);
                            menuStatus = menuStatusResp.status;
                            string xenialSiteId = menuStatusResp.site_id;

                            if (menuStatus.ToLower() == "available")
                            {
                                TimeSpan timeToComplete = DateTime.UtcNow.Subtract(timerStart);
                                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.BuildRetrieveXenialItems: Menu build {menuId} is available for location {locationId} | Xenial site id {xenialSiteId} | Minutes to complete: {timeToComplete.TotalMinutes}");
                                // menu is ready. update the items.
                                xenialItems = GetXenialItems(locationId, menuId);
                            }
                            else if (menuStatus.ToLower() == "pending")
                            {
                                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.BuildRetrieveXenialItems: Menu build {menuId} still pending for location {locationId} | Xenial site id {xenialSiteId}");
                            }
                        }
                        else
                        {
                            menuStatus = "notfound";
                            throw new Exception($"XenialFullMenuSync.BuildRetrieveXenialItems: Failed to confirm menu build status for location {locationId}");
                        }
                    }

                    if (menuStatus.ToLower() == "pending" && DateTime.UtcNow > timerStart.AddMinutes(maxWaitPeriod))
                    {
                        Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.BuildRetrieveXenialItems: Menu build {menuId} was still pending after the max wait period of {maxWaitPeriod} minutes had expired for location {locationId}");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.BuildRetrieveXenialItems: failed for Location {locationId}");
                xenialItems = null;
            }

            return xenialItems;
        }

        private List<SynchronizationItem> GetXenialItems(string locationId, string menuId)
        {
            Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.GetXenialItems: Start for Location {locationId} | Xenial location {SiteId(locationId)}");

            List<SynchronizationItem> xenialItems = new List<SynchronizationItem>();
            string xenialLocationId = SiteId(locationId);
            string posId = string.Empty;
            JavaScriptSerializer js = new JavaScriptSerializer();

            try
            {
                string name = string.Empty;

                // call the xenial api 
                string url = $"{XMEApiEndPoint}{XENIAL_GET_MENU}{menuId}";
                _xenialMenuJSONFormat = CallAPI(string.Empty, locationId, false, url, METHOD_GET);
                if (_xenialMenuJSONFormat.Length > 0)
                {
                    // initialize the dictionary for tracking synced modifiers
                    _addedItems = new Dictionary<string, string>();

                    _xenMenus = new XenialData();
                    _xenMenus = js.Deserialize<XenialData>(_xenialMenuJSONFormat);
                    
                    foreach (XenialMenu xenMenu in _xenMenus.menus)
                    {
                        // get the standard items found down the categories node
                        xenialItems = ParseStandardXenialItems(locationId, xenMenu, xenialItems);

                        // get the modifiers found down the modifier collections node
                        xenialItems = ParseXenialModifierCollections(locationId, xenMenu, xenialItems);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.GetXenialItems: failed on item posid {posId} for Location {locationId} | Xenial location {xenialLocationId}");
            }

            Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.GetXenialItems: successfully returned {xenialItems.Count} items using menuid {menuId} for Location {locationId} | Xenial location {xenialLocationId}");
            return xenialItems;
        }

        private List<SynchronizationItem> ParseStandardXenialItems(string locationId, XenialMenu xenialMenu, List<SynchronizationItem> xenialItems)
        {
            string xenialLocationId = SiteId(locationId);
            string posId = string.Empty;

            try
            {
                decimal unitPrice = 0.0m;
                string nameSyncOption = "Name";

                switch (ItemNameSyncOption(locationId))
                {
                    case "2":
                        nameSyncOption = "Menu Caption"; // caption
                        break;
                    case "3":
                        nameSyncOption = "Item Description"; // description
                        break;
                    case "4":
                        nameSyncOption = "Short Item Description"; // item_description_short
                        break;
                }
                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.ParseStandardXenialItems: The item sync will pull the assigned {nameSyncOption} for all items for Location {locationId} | Xenial location {xenialLocationId}");

                LogItemDescriptionSyncOption(locationId, xenialLocationId);

                foreach (XenialCategory xenCategory in xenialMenu.categories)
                {
                    foreach (XenialItemGroup xenItemGroup in xenCategory.groups)
                    {
                        foreach (XenialItem xenItem in xenItemGroup.items)
                        {
                            unitPrice = 0.0m;
                            posId = xenItem.product_id;
                            string upc = string.Empty;
                            string name = string.Empty;
                            string description = string.Empty;

                            // check to see if alternate plu codes are set
                            if (xenItem.alternate_plu_codes != null && xenItem.alternate_plu_codes.Length > 0)
                            {
                                // include pipes between multiple plu(s)
                                upc = String.Join("|", xenItem.alternate_plu_codes);
                            }

                            XenialItemImageBuilder xenialItemImage = new XenialItemImageBuilder();
                            SynchronizationImage synchronizationItemImage = xenialItemImage.BuildSynchronizationImage(xenItem, ProductImage);

                            List<string> recipeInfo = null;

                            // get the standard unit price
                            if (xenItem.unit_price != null)
                            {
                                unitPrice = Convert.ToDecimal(xenItem.unit_price);

                                string[] itemTextOptArr = new string[4] { xenItem.name, xenItem.caption, xenItem.description, xenItem.item_description_short };
                                name = ParseItemName(locationId, itemTextOptArr);
                                description = ParseItemDescription(locationId, itemTextOptArr);

                                // add the nutritional info
                                Dictionary<NutritionalInfoType, string> nutritionalInfo = AddNutrition(xenItem.nutritional_data);

                                // add the recipe info
                                recipeInfo = AddRecipe(posId, xenItem.default_modifiers_entity_ids, xenItem.modifier_collection_entity_id, xenialMenu);

                                // save the item to the sync list
                                xenialItems = AddSyncItem(locationId, xenialItems, xenItem.product_id, name, description, xenItem.is_available, unitPrice, xenItem.type, upc, nutritionalInfo, synchronizationItemImage, recipeInfo);
                            }
                            else if (xenItem.options != null && xenItem.options.Length > 0) // if the price is not available at the item level, it may be in a collection of item options
                            {
                                foreach (XenialItemOption xenItemOption in xenItem.options)
                                {
                                    unitPrice = 0.0m;
                                    posId = xenItemOption.product_id;

                                    // get the standard unit price
                                    if (xenItemOption.unit_price != null)
                                    {
                                        unitPrice = Convert.ToDecimal(xenItemOption.unit_price);

                                        string[] itemTextOptArr = new string[4] { xenItemOption.name, xenItemOption.caption, xenItemOption.description, xenItemOption.item_description_short };
                                        name = ParseItemName(locationId, itemTextOptArr);
                                        description = ParseItemDescription(locationId, itemTextOptArr);

                                        // add the nutritional info
                                        Dictionary<NutritionalInfoType, string> nutritionalInfo = AddNutrition(xenItemOption.nutritional_data);

                                        // add the recipe info
                                        recipeInfo = AddRecipe(posId, xenItemOption.default_modifiers_entity_ids, xenItemOption.modifier_collection_entity_id, xenialMenu);

                                        // save the item to the sync list
                                        xenialItems = AddSyncItem(locationId, xenialItems, xenItemOption.product_id, name, description, xenItemOption.is_available, unitPrice, xenItemOption.type, upc, nutritionalInfo, synchronizationItemImage, recipeInfo);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.ParseStandardXenialItems: failed on item posid {posId} for Location {locationId} | Xenial location {xenialLocationId}");
            }

            Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.ParseStandardXenialItems: successfully returned {xenialItems.Count} items for menu name: {xenialMenu.name} for Location {locationId} | Xenial location {xenialLocationId}");
            return xenialItems;
        }

        private string ParseItemDescription(string locationId, string[] itemTextOptionArr)
        {
            ItemDescriptionSync itemDescriptionSync = ItemDescriptionSyncOption(locationId);
            return XenialItemDescriptionBuilder.ParseItemDescription(itemTextOptionArr, itemDescriptionSync);
        }

        private void LogItemDescriptionSyncOption(string locationId, string xenialLocationId)
        {
            string descriptionSyncOption;
            switch (ItemDescriptionSyncOption(locationId))
            {
                case ItemDescriptionSync.FormalName:
                    descriptionSyncOption = "Name";
                    break;
                case ItemDescriptionSync.ItemDescription:
                    descriptionSyncOption = "Item Description";
                    break;
                case ItemDescriptionSync.ShortDescription:
                    descriptionSyncOption = "Short Item Description";
                    break;
                case ItemDescriptionSync.MenuCaption:
                    descriptionSyncOption = "Menu Caption";
                    break;
                default:
                    descriptionSyncOption = "Name";
                    break;
            }
            Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.ParseStandardXenialItems: The item sync will pull the assigned {descriptionSyncOption} for all items for item description for Location {locationId} | Xenial location {xenialLocationId}");
        }

        private List<SynchronizationItem> ParseXenialModifierCollections(string locationId, XenialMenu xenialMenu, List<SynchronizationItem> xenialItems)
        {
            string xenialLocationId = SiteId(locationId);
            string posId = string.Empty;

            try
            {
                decimal unitPrice = 0.0m;

                // not all menus have a modifier collection
                if (xenialMenu.modifier_collections != null && xenialMenu.modifier_collections.Length > 0)
                {
                    foreach (XenialModifierCollection xenModifierCollection in xenialMenu.modifier_collections)
                    {
                        foreach (XenialModifierGroup xenModifierGroup in xenModifierCollection.groups)
                        {
                            foreach (XenialModifier xenModifier in xenModifierGroup.modifiers)
                            {
                                unitPrice = 0.0m;
                                posId = xenModifier.product_id;
                                bool isAvailable = true;
                                string upc = string.Empty; // modifiers don't have the option to add an alternate plu code
                                string name = string.Empty;
                                string description = string.Empty;

                                if (ItemNameSyncOption(locationId) == "2")
                                {
                                    name = xenModifier.caption;
                                }
                                else
                                {
                                    name = xenModifier.name;
                                }

                                // check for availabilty flag
                                if (xenModifier.is_available != null)
                                {
                                    isAvailable = (xenModifier.is_available == true);
                                }

                                // get the standard unit price
                                unitPrice = (xenModifier.default_unit_price > 0) ? xenModifier.default_unit_price : 0;

                                description = ParseItemDescription(locationId, new string[4] { xenModifier.name, xenModifier.caption, null, null });

                                // save the mod to the sync list
                                xenialItems = AddSyncItem(locationId, xenialItems, xenModifier.product_id, name, description, isAvailable, unitPrice, xenModifier.type, upc);

                                // get the variations (eg. no cheese, add cheese, extra cheese)
                                foreach (XenialModifierVariation xenModifierVariation in xenModifier.variations)
                                {
                                    unitPrice = 0.0m;
                                    posId = xenModifierVariation.product_id;

                                    // get the standard unit price
                                    unitPrice = (xenModifierVariation.default_unit_price > 0) ? xenModifierVariation.default_unit_price : 0;

                                    // save the mod variant to the sync list
                                    xenialItems = AddSyncItem(locationId, xenialItems, xenModifierVariation.product_id, xenModifierVariation.name, xenModifierVariation.name, isAvailable, unitPrice, xenModifier.type, upc);
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.ParseXenialModifierCollections: failed on modifier posid {posId} for Location {locationId} | Xenial location {xenialLocationId}");
            }

            Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.ParseXenialModifierCollections: successfully returned {xenialItems.Count} modifiers for menu name: {xenialMenu.name} for Location {locationId} | Xenial location {xenialLocationId}");
            return xenialItems;
        }

        private List<SynchronizationItem> AddSyncItem(string locationId, List<SynchronizationItem> xenialItems, string posId, string name, string description, bool? isEnabled, decimal unitPrice,
            string strItemType, string upc, Dictionary<NutritionalInfoType, string> nutritionalInfo = null, SynchronizationImage synchronizationItemImage = null, List<string> recipeInfo = null)
        {
            string xenialLocationId = SiteId(locationId);

            try
            {
                // avoid adding a single item or modifier multiple times if it is part of multiple item groups or modifier collections
                if (!_addedItems.ContainsKey(posId))
                {
                    // check for availabilty flag
                    if (isEnabled != null)
                    {
                        isEnabled = (isEnabled == true);
                    }
                    else
                    {
                        isEnabled = true;
                    }

                    // set the item type
                    Item.ItemType itemType = Item.ItemType.Item;
                    if (!string.IsNullOrEmpty(strItemType) && strItemType == "parent_modifier")
                    {
                        itemType = Item.ItemType.Modifier;
                    }

                    // track modifiers that are added to the list of sync items
                    _addedItems.Add(posId, name);

                    //save to item list for sync 
                    xenialItems.Add(
                                new SynchronizationItem
                                {
                                    POSID = posId,
                                    Text = name,
                                    IsEnabled = Convert.ToBoolean(isEnabled),
                                    Price = unitPrice,
                                    Type = itemType,
                                    Nutrition = nutritionalInfo,
                                    UPC = upc,
                                    SynchronizationItemImage = synchronizationItemImage,
                                    Description = description,
                                    Recipe = recipeInfo
                                }
                        );
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.AddSyncItem: failed on item posid {posId} for Location {locationId} | Xenial location {xenialLocationId}");
            }

            return xenialItems;
        }

        private Dictionary<NutritionalInfoType, string> AddNutrition(XenialItemNutrition[] xenItemNutritions)
        {
            Dictionary<NutritionalInfoType, string> nutrition = new Dictionary<NutritionalInfoType, string>();

            if (xenItemNutritions != null)
            {
                foreach (XenialItemNutrition xenItemNutrition in xenItemNutritions)
                {
                    if (!string.IsNullOrEmpty(xenItemNutrition.name))
                    {
                        switch (xenItemNutrition.name.ToLower())
                        {
                            case "serving size": // not currently available in the Xenial nutritional data
                                nutrition.Add(NutritionalInfoType.ServingSize, xenItemNutrition.value.ToString());
                                break;
                            case "calories":
                                nutrition.Add(NutritionalInfoType.CaloriesPerServing, xenItemNutrition.value.ToString());
                                break;
                            case "total fat": // not currently available in the Xenial nutritional data
                                nutrition.Add(NutritionalInfoType.TotalFat, xenItemNutrition.value.ToString());
                                break;
                            case "saturated fat":
                                nutrition.Add(NutritionalInfoType.SaturatedFat, xenItemNutrition.value.ToString());
                                break;
                            case "trans fat": // not currently available in the Xenial nutritional data
                                nutrition.Add(NutritionalInfoType.TransFat, xenItemNutrition.value.ToString());
                                break;
                            case "cholesterol":
                                nutrition.Add(NutritionalInfoType.Cholesterol, xenItemNutrition.value.ToString());
                                break;
                            case "sodium":
                                nutrition.Add(NutritionalInfoType.Sodium, xenItemNutrition.value.ToString());
                                break;
                            case "carbohydrates":
                                nutrition.Add(NutritionalInfoType.TotalCarbohydrates, xenItemNutrition.value.ToString());
                                break;
                            case "fiber":
                                nutrition.Add(NutritionalInfoType.Fiber, xenItemNutrition.value.ToString());
                                break;
                            case "sugar":
                                nutrition.Add(NutritionalInfoType.Sugar, xenItemNutrition.value.ToString());
                                break;
                            case "protein":
                                nutrition.Add(NutritionalInfoType.Protein, xenItemNutrition.value.ToString());
                                break;
                            case "wellness": // not currently available in the Xenial nutritional data
                                nutrition.Add(NutritionalInfoType.Wellness, xenItemNutrition.value.ToString());
                                break;
                        }
                    }
                }
            }

            return nutrition;
        }

        private string ParseItemName(string locationId, string[] itemTextOptionArr)
        {
            string itemName = string.Empty;

            // default to the "name", if applicable
            if (!string.IsNullOrEmpty(itemTextOptionArr[0]))
            {
                // Option 1: Formal Name; default text
                itemName = itemTextOptionArr[0];
            }

            // Option 2: Menu Caption
            // Option 3: Item Description
            // Option 4: Short Description
            string selectedOption = ItemNameSyncOption(locationId);
            if (!string.IsNullOrEmpty(selectedOption))
            {
                switch (selectedOption)
                {
                    case "2":
                        itemName = (!string.IsNullOrEmpty(itemTextOptionArr[1])) ? itemTextOptionArr[1] : itemName; // caption
                        break;
                    case "3":
                        itemName = (!string.IsNullOrEmpty(itemTextOptionArr[2])) ? itemTextOptionArr[2] : itemName; // description
                        break;
                    case "4":
                        itemName = (!string.IsNullOrEmpty(itemTextOptionArr[3])) ? itemTextOptionArr[3] : itemName; // item_description_short
                        break;
                }
            }

            return itemName;
        }

        private List<string> AddRecipe(string posId, string[] defaultModifiersEntityIds, string modifierCollectionEntityId, XenialMenu xenialMenu)
        {
            try
            {
                if ((defaultModifiersEntityIds != null && defaultModifiersEntityIds.Length > 0) &&
                    !string.IsNullOrEmpty(modifierCollectionEntityId) &&
                    (xenialMenu.modifier_collections != null && xenialMenu.modifier_collections.Length > 0))
                {
                    List<string> recipeInfo = new List<string>();

                    // get the modifier collection required to filter the default mods
                    XenialModifierCollection modCollection = null;
                    foreach (XenialModifierCollection xenModCollection in xenialMenu.modifier_collections)
                    {
                        if (xenModCollection.entity_id == modifierCollectionEntityId)
                        {
                            modCollection = xenModCollection;
                            break; // found the modifier collection
                        }
                    }

                    if (modCollection != null && modCollection.groups.Length > 0)
                    {
                        foreach (string defaultModifierEntityId in defaultModifiersEntityIds)
                        {
                            foreach (XenialModifierGroup xenModGroup in modCollection.groups)
                            {
                                bool nextDefaultMod = false;
                                foreach (XenialModifier xenModifier in xenModGroup.modifiers)
                                {
                                    // match the default modifier entity id
                                    if (xenModifier.entity_id == defaultModifierEntityId)
                                    {
                                        // search for the "add" modifier variation
                                        foreach (XenialModifierVariation xenModVariation in xenModifier.variations)
                                        {
                                            if (xenModVariation.variation_name.ToLower() == "add")
                                            {
                                                recipeInfo.Add(xenModVariation.product_id);
                                                break; // found the variation
                                            }
                                        }
                                        nextDefaultMod = true;
                                        break; // found the group with the matching default modifier entity id
                                    }
                                }
                                if (nextDefaultMod)
                                {
                                    break; // moving on to the next default modifier entity id
                                }
                            }
                        }
                    }
                    return recipeInfo;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.AddRecipe: failed to parse the recipe for item: {posId}");
                return null;
            }
        }

        private OAuth2 GetAccessToken(string pcId, string locationId)
        {
            OAuth2 oAuth2 = null;
            try
            {
                string url = $"{XPRTApiEndPoint}integrator/token";

                XenialIntegratorKey xenIntegratorKey = new XenialIntegratorKey();
                xenIntegratorKey.key_id = APIKeyId(locationId);
                xenIntegratorKey.secret_key = APIKeySecret(locationId);

                // call the api
                JavaScriptSerializer js = new JavaScriptSerializer();
                string data = js.Serialize(xenIntegratorKey);
                string jsonObj = CallAPI(pcId, locationId, false, url, METHOD_POST, data, true);

                oAuth2 = new OAuth2();
                oAuth2 = js.Deserialize<OAuth2>(jsonObj);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.GetAccessToken: failed to generate oauth token");
                return null;
            }

            return oAuth2;
        }

        private string CallAPI(string pcId, string locationId, bool validatingDiscount, string url, string method, string data = null, bool gettingToken = false, int retryAttempts = 0)
        {
            Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.CallAPI: locationid={locationId}, method={method}, URL={url}");

            if (!gettingToken && !string.IsNullOrEmpty(data))
            {
                Logger.Publish(Log.LogLevel.Debug, $"XenialFullMenuSync.CallAPI: DATA={data ?? string.Empty}");
            }

            string content = string.Empty;
            JavaScriptSerializer js = new JavaScriptSerializer();
            try
            {
                // Get the OAuth2 token
                if (!gettingToken && (_accessToken == null || _accessToken.access_token == string.Empty))
                {
                    _accessToken = GetAccessToken(pcId, locationId);
                }

                // security protocol required for thread monitor
                const SslProtocols _Tls12 = (SslProtocols)0x00000C00;
                const SecurityProtocolType Tls12 = (SecurityProtocolType)_Tls12;
                ServicePointManager.SecurityProtocol = Tls12;

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

                request.Headers.Add("Cache-Control", "no-cache");
                request.Headers.Add("Accept-Language", "en-us");

                request.ContentType = "application/json";

                // attach the authentication headers to the request
                if (_accessToken != null && _accessToken.access_token != string.Empty)
                {
                    request.Headers.Add("Authorization", $"Bearer {_accessToken.access_token}");
                    request.Headers.Add("X-Company-Id", $"{ProductionCompanyId}");
                    request.Headers.Add("X-Site-Ids", $"{SiteId(locationId)}");
                }

                request.Method = method.ToUpper();
                request.AutomaticDecompression = DecompressionMethods.Deflate | DecompressionMethods.GZip;

                if ((request.Method.Equals(METHOD_POST) || request.Method.Equals(METHOD_PUT)) && data != null)
                {
                    ASCIIEncoding encoder = new ASCIIEncoding();
                    byte[] bdata = encoder.GetBytes(data);
                    request.ContentLength = bdata.Length;
                    request.GetRequestStream().Write(bdata, 0, bdata.Length);
                }

                using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
                {
                    using (Stream stream = response.GetResponseStream())
                    {
                        using (StreamReader sr = new StreamReader(stream))
                        {
                            content = sr.ReadToEnd();
                        }
                    }
                }

                //Logger.Publish(Log.LogLevel.Debug, $"XenialFullMenuSync.CallAPI: raw content: {content.Replace("\r\n", "")}"); save for debugging
                if (gettingToken)
                {
                    OAuth2 accessToken = new OAuth2();
                    accessToken.access_token = content;
                    content = js.Serialize(accessToken);
                }

                return content;
            }
            catch (WebException wex)
            {
                //if status!=200, then content will contain some error details
                try
                {
                    using (StreamReader sr = new StreamReader(wex.Response.GetResponseStream()))
                    {
                        content = sr.ReadToEnd();
                    }

                    APIError apiErr = APIErrorResponse(content);
                    if (apiErr != null)
                    {
                        // attempt to renew the token, if the request fails due to an authorization error; limit the number of renewal attempts
                        if (retryAttempts < 3 && apiErr.title.ToLower() == "unauthorizederror")
                        {
                            _accessToken = GetAccessToken(pcId, locationId);
                            if (_accessToken != null)
                            {
                                // track the number of attempts to renew the authentication
                                retryAttempts += 1;
                                string recoveredJson = CallAPI(pcId, locationId, false, url, method, data, false, retryAttempts);
                                return recoveredJson;
                            }
                            else
                            {
                                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.CallAPI: Failed to recover from an authorization request error. Integrator token could not be renewed for Revenue Center: {locationId} and PCId: {pcId}");
                                throw new Exception($"Failed to recover from an authorization request error. Integrator token could not be renewed for Revenue Center: {locationId} and PCId: {pcId}");
                            }
                        }

                        Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.CallAPI: Xenial API returned {apiErr.status} --> Error: code='{apiErr.id}', error title='{apiErr.title}', error detail='{apiErr.detail}'");
                    }
                }
                catch
                {
                    HttpWebResponse webResponse = wex.Response as HttpWebResponse;
                    Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.CallAPI: Web Exception StatusCode='{webResponse.StatusCode}', Descr='{webResponse.StatusDescription}'");
                }
                Logger.Publish(wex);
                throw;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                throw;
            }
        }

        /// <summary>
        /// parses out the errors returned from the xenial api
        /// </summary>
        /// <param name="errObject"></param>
        /// <returns></returns>
        private APIError APIErrorResponse(string errObject)
        {
            JavaScriptSerializer js = new JavaScriptSerializer();
            APIError apiErr = new APIError();
            try
            {
                APIErrors apiErrs = new APIErrors();
                apiErrs = js.Deserialize<APIErrors>(errObject);

                if (apiErrs.errors != null)
                {
                    apiErr = apiErrs.errors[0];
                }
                else
                {
                    APIErrorMessage apiErrMessage = new APIErrorMessage();
                    apiErrMessage = js.Deserialize<APIErrorMessage>(errObject);

                    if (apiErrMessage != null)
                    {
                        apiErr.title = apiErrMessage.error_name;
                        apiErr.detail = apiErrMessage.message;
                    }
                }
            }
            catch
            {
                Logger.Publish(Log.LogLevel.Informational, $"XenialFullMenuSync.XenialErrorResponse: Failed to parse error. errObject = {errObject}");
                return null;
            }
            return apiErr;
        }
    }
}