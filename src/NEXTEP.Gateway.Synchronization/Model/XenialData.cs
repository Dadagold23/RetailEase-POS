namespace NEXTEP.Gateway.Synchronization.Model
{
    #region Full Menu Properties
    /// <summary>
    /// Full Menu Data
    /// </summary>
    public class XenialData
    {
        public string menu_type { get; set; }

        public XenialMenu[] menus { get; set; }
    }

    public class XenialMenu
    {
        public string name { get; set; }

        public string entity_id { get; set; }

        public XenialCategory[] categories { get; set; }

        public XenialModifierCollection[] modifier_collections { get; set; }

        public XenialMenuImage[] images { get; set; }
    }

    public class XenialCategory
    {
        public string name { get; set; }

        public string entity_id { get; set; }

        public XenialItemGroup[] groups { get; set; }
        
        public XenialImage[] images { get; set; }
    }

    public class XenialModifierCollection
    {
        public string name { get; set; }

        public string entity_id { get; set; }

        public XenialModifierGroup[] groups { get; set; }
    }

    public class XenialItemGroup
    {
        public string name { get; set; }

        public string entity_id { get; set; }

        public XenialItem[] items { get; set; }
    }

    public class XenialItem
    {
        public decimal? unit_price { get; set; }

        public string name { get; set; }

        public string caption { get; set; }

        public string product_id { get; set; }

        public string description { get; set; }

        public string item_description_short { get; set; }

        public string[] alternate_plu_codes { get; set; }

        public string type { get; set; }

        public bool? is_available { get; set; }

        public bool? is_bundle { get; set; }

        public XenialItemOption[] options { get; set; }

        public XenialBundleComponent[] bundle_components { get; set; }

        public XenialItemNutrition[] nutritional_data { get; set; }

        public string modifier_collection_entity_id { get; set; }

        public string[] default_modifiers_entity_ids { get; set; }

        public XenialImage[] images { get; set; }

        public XenialTag[] tags { get; set; }
    }

    public class XenialItemOption
    {
        public decimal? unit_price { get; set; }

        public string name { get; set; }

        public string caption { get; set; }

        public string product_id { get; set; }

        public string description { get; set; }

        public string item_description_short { get; set; }

        public string type { get; set; }

        public bool? is_available { get; set; }

        public bool? is_bundle { get; set; }

        public XenialBundleComponent[] bundle_components { get; set; }

        public XenialItemNutrition[] nutritional_data { get; set; }

        public string modifier_collection_entity_id { get; set; }

        public string[] default_modifiers_entity_ids { get; set; }

        public XenialTag[] tags { get; set; }
    }

    public class XenialBundleComponent
    {
        public string name { get; set; }

        public string entity_id { get; set; }

        public bool? main_item { get; set; }
    }

    public class XenialBundleComponentItem
    {
        public decimal unit_price { get; set; }

        public string name { get; set; }

        public string product_id { get; set; }

        public string description { get; set; }

        public bool? is_default { get; set; }

        public string modifier_collection_entity_id { get; set; }

        public XenialTag[] tags { get; set; }

        public XenialBundleComponentItemOption[] options { get; set; }
    }

    public class XenialBundleComponentItemOption
    {
        public decimal unit_price { get; set; }

        public string name { get; set; }

        public string product_id { get; set; }

        public string description { get; set; }

        public string modifier_collection_entity_id { get; set; }

        public XenialTag[] tags { get; set; }

        public string variant_name { get; set; }

        public string variant_type { get; set; }

        public string variant_entity_id { get; set; }

        public bool? is_default { get; set; }

        public bool? is_default_option { get; set; }
    }

    public class XenialModifierGroup
    {
        public string name { get; set; }

        public string entity_id { get; set; }

        public int minimum_quantity { get; set; }

        public int maximum_quantity { get; set; }

        public XenialModifier[] modifiers { get; set; }
    }

    public class XenialModifier
    {
        public decimal default_unit_price { get; set; }

        public string name { get; set; }

        public string entity_id { get; set; }

        public string caption { get; set; }

        public string product_id { get; set; }

        public string type { get; set; }

        public bool? is_available { get; set; }

        public XenialModifierVariation[] variations { get; set; }
    }

    public class XenialModifierVariation
    {
        public string product_id { get; set; }

        public string name { get; set; }

        public string variation_name { get; set; }

        public decimal default_unit_price { get; set; }
    }

    public class XenialImage
    {
        public string image_set_entity_id { get; set; }

        public string tag { get; set; }

        public string source_url { get; set; }

        public string image_source { get; set; }

        public string image_set_id { get; set; }
    }

    public class XenialMenuImage
    {
        public string image_set_entity_id { get; set; }
        public string media_library_entity_id { get; set; }

        public string image_description { get; set; }

        public string image_set_id { get; set; }

        public string source_url { get; set; }

        public string external_url { get; set; }
    }


    public class XenialTag
    {
        public string name { get; set; }

        public string external_id { get; set; }
    }

    public class XenialItemNutrition
    {
        public string name { get; set; }

        public string unit { get; set; }

        public string value { get; set; }
    }
    #endregion

    #region Price Formatted Properties
    /// <summary>
    /// Price Formatted Menu Data
    /// </summary>
    public class XenialPriceFormattedItems
    {
        public string menu_type { get; set; }

        public XenialPriceFormattedItem[] items { get; set; }
    }

    public class XenialPriceFormattedItem
    {
        public XenialProduct[] products { get; set; }
    }

    public class XenialProduct
    {
        public string name { get; set; }

        public string product_id { get; set; }

        public string product_type { get; set; }

        public bool? is_available { get; set; }

        public bool? is_bundle { get; set; }

        public string[] default_bundle_product_ids { get; set; }

        public decimal unit_price { get; set; }

        public XenialPrice[] prices { get; set; }
    }

    public class XenialPrice
    {
        public decimal unit_price { get; set; }

        public string[] parent_product_ids { get; set; }
    }
    #endregion

    #region Xenial API Utility Properties
    /// <summary>
    /// XME Utility Data
    /// </summary>
    public class XenialIntegratorKey
    {
        public string key_id { get; set; }

        public string secret_key { get; set; }
    }

    public class XenialMenuBuildParams
    {
        public bool include_inactive { get; set; }

        public string menu_type { get; set; }

        public string include_default_bundle_products { get; set; }

        public string[] order_source_ids { get; set; }
        /// <summary>
        /// If true, include image set id in the payload result
        /// </summary>
        public bool include_image_sets { get; set; }
    }

    public class OAuth2
    {
        public string access_token { get; set; }
    }

    public class BuildMenuResponse
    {
        public string mcid { get; set; }
        public string timestamp { get; set; }
    }

    public class MenuStatusResponse
    {
        public string status { get; set; }
        public string site_id { get; set; }
    }

    public class APIErrors
    {
        public APIError[] errors { get; set; }
    }

    public class APIError
    {
        public string id { get; set; }
        public string status { get; set; }
        public string title { get; set; }
        public string detail { get; set; }
    }

    public class APIErrorMessage
    {
        public string error_name { get; set; }
        public string message { get; set; }
    }
    #endregion
}