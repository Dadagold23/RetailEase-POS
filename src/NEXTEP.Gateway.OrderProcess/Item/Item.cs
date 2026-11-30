using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Data.SqlClient;
using System.Data;

namespace NEXTEP.Gateway.OrderProcess.Item
{
    public class Item : NEXTEP.Gateway.OrderProcess.BaseObject
    {
        /// <summary>
        /// The different item types
        /// </summary>
        public enum ItemType
        {
            Item,
            Modifier
        }

        private bool _isOverridden = false;
        private bool? _isUnit = null;
        private string _buildGroup;
        private string _category1;
        private string _category2;
        private string _dayPart;
        private ItemType? _itemType;
        private bool? _isEmployeeOnly = null;
        private bool? _isTaxExempt = null;
        private bool? _isAlcohol = null;
        private bool? _isUpSell = null;
        private int? _prepTime = null;
        private string _posId;
        private bool? _isEnabled = null;
        private bool? _isSale;
        private bool? _isNew;
        private bool? _isSampleSlice;
        private string _identifier;
        private Guid? _inventoryClassId;
        private Guid? _itemClassId;
        private Guid? _parentItemClassId;
        private bool? _isDiscount;
        private bool? _isLookupOnly;
        private string _category;     // Description for category
        private string _subCategory;  // Description for subcategory

        private SortedDictionary<Text.TextType, SortedDictionary<string, Text>> _texts;
        private SortedDictionary<int, UDF> _udfs;
        private PriceCollection _prices;
        private List<Recipe> _recipes;
        private List<Upsell> _upsells;
        private SortedDictionary<Media.MediaType, Media> _media;
        private List<UOM> _uoms;
        private SortedDictionary<string, Attribute> _attributes;
        private Guid? _save_originalItemId = null;

        private Item _save_OriginalItem = null;

        public Item(OrderProcess op) : base(op)
        {
            _texts = new SortedDictionary<Text.TextType, SortedDictionary<string, Text>>();
            _udfs = new SortedDictionary<int, UDF>();
            _prices = new PriceCollection(op);
            _media = new SortedDictionary<Media.MediaType, Media>();
            _uoms = new List<UOM>(1);
            _recipes = new List<Recipe>();
            _upsells = new List<Upsell>();
            _attributes = new SortedDictionary<string, Attribute>();

            // Create a new guid on the fly for items. This is because item guids need be available before the save due to recipe items needed to do referencing.
            base.ID = Guid.NewGuid();
            IsNewRecord = true;
        }

        internal override bool MatchesParent()
        {
            return false;
        }

        #region Properties

        /// <summary>
        /// Gets or sets whether this record has a child record. (Will be set in code when the collection is loaded).
        /// </summary>
        public bool IsOverridden
        {
            get { return _isOverridden; }
            set { _isOverridden = value; }
        }

        /// <summary>
        /// Gets if this item is the same as it's parent. returns false if there is no parent or if not the same
        /// </summary>
        public bool IsSame
        {
            get { 
                if (this.Parent == null)
                {
                    return false;
                }
                else
                {
                    return this.Equals(Parent);
                }
            }
        }

        /// <summary>
        /// Gets the parent object of this record.
        /// </summary>
        public Item Parent
        {
            get
            {
                //no parent if identifier is not set
                if (Identifier == null)
                {
                    return null;
                }

                Item parent = null;

                if (ContainingOrderProcess.ParentOrderProcess != null)
                {
                    parent = ContainingOrderProcess.ParentOrderProcess.Items.FindItemRecursive(Identifier);
                    if (parent != null)
                        parent.IsOverridden = true;
                }

                return parent;
            }
        }

        /// <summary>
        /// The original item object that this saved copy record is overriding.
        /// </summary>
        public Guid? Save_OriginalItemId
        {
            get
            {
                return _save_originalItemId;
            }
            set
            {
                _save_originalItemId = value;
            }
        }
        
        /// <summary>
        /// will onyl have a value for new cloned items that are part of a saved copy and this item has not been commited to the database yet.
        /// </summary>
        public Item Save_OriginalItem
        {
            get
            {
                return _save_OriginalItem;
            }
            set
            {
                _save_OriginalItem = value;
                _save_originalItemId = value.ID;
            }
        }

        /// <summary>
        /// The column name for the parent column.
        /// </summary>
        internal string ParentIdColumnName
        {
            get
            {
                return "Parent" + IdColumnName;
            }
        }

        public override bool IsNewRecord
        {
            get
            {
                return _newRecord;
            }
            set
            {
                _newRecord = value;
            }
        }

        public bool? IsUnit
        {
            get
            {
                if (_isUnit == null && Parent != null)
                {
                    return Parent.IsUnit;
                }
                return _isUnit;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.IsUnit == value)
                {
                    _isUnit = null;
                }
                else
                {
                    _isUnit = value;
                }
            }
        }

        public string BuildGroup
        {
            get
            {
                Item parent = Parent;
                if ((_buildGroup == null || _buildGroup.Length == 0) && parent != null)
                {
                    _buildGroup = null;
                    return parent.BuildGroup;
                }
                return _buildGroup;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.BuildGroup == value)
                {
                    _buildGroup = null;
                }
                else
                {
                    _buildGroup = value;
                }
            }
        }

        public string Category1
        {
            get
            {
                Item parent = Parent;
                if ((_category1 == null || _category1.Length == 0) && parent != null)
                {
                    _category1 = null;
                    return parent.Category1;
                }
                return _category1;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.Category1 == value)
                {
                    _category1 = null;
                }
                else
                {
                    _category1 = value;
                }
            }
        }

        public bool? IsTaxExempt
        {
            get
            {
                Item parent = Parent;
                if (_isTaxExempt == null && parent != null)
                {
                    return parent.IsTaxExempt;
                }
                return _isTaxExempt;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.IsTaxExempt == value)
                {
                    _isTaxExempt = null;
                }
                else
                {
                    _isTaxExempt = value;
                }
            }
        }

        public string Category2
        {
            get
            {
                Item parent = Parent;
                if ((_category2 == null || _category2.Length == 0) && parent != null)
                {
                    _category2 = null;
                    return parent.Category2;
                }
                return _category2;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.Category2 == value)
                {
                    _category2 = null;
                }
                else
                {
                    _category2 = value;
                }
            }
        }

        public string DayPart
        {
            get
            {
                Item parent = Parent;
                if ((_dayPart == null || _dayPart.Length == 0) && Parent != null)
                {
                    _dayPart = null;
                    return Parent.DayPart;
                }
                return _dayPart;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.DayPart == value)
                {
                    _dayPart = null;
                }
                else
                {
                    _dayPart = value;
                }
            }
        }

        public ItemType? Type
        {
            get
            {
                Item parent = Parent;
                if (_itemType == null && parent != null)
                {
                    return parent.Type;
                }
                return _itemType ?? ItemType.Item;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.Type == value)
                {
                    _itemType = null;
                }
                else
                {
                    _itemType = value;
                }
            }
        }

        public bool? IsEmployeeOnly
        {
            get
            {
                Item parent = Parent;
                if (_isEmployeeOnly == null && parent != null)
                {
                    return parent.IsEmployeeOnly;
                }
                return _isEmployeeOnly;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.IsEmployeeOnly == value)
                {
                    _isEmployeeOnly = null;
                }
                else
                {
                    _isEmployeeOnly = value;
                }
            }
        }

        public bool? IsAlcohol
        {
            get
            {
                Item parent = Parent;
                if (_isAlcohol == null && parent != null)
                {
                    return parent.IsAlcohol;
                }
                return _isAlcohol;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.IsAlcohol == value)
                {
                    _isAlcohol = null;
                }
                else
                {
                    _isAlcohol = value;
                }
            }
        }

        public bool? IsUpSell
        {
            get
            {
                Item parent = Parent;
                if (_isUpSell == null && parent != null)
                {
                    return parent.IsUpSell;
                }
                return _isUpSell;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.IsUpSell == value)
                {
                    _isUpSell = null;
                }
                else
                {
                    _isUpSell = value;
                }
            }
        }

        public int? PrepTime
        {
            get
            {
                Item parent = Parent;
                if (_prepTime == null && parent != null)
                {
                    return parent.PrepTime;
                }
                return _prepTime;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.PrepTime == value)
                {
                    _prepTime = null;
                }
                else
                {
                    _prepTime = value;
                }
            }
        }

        public string POSId
        {
            get
            {
                Item parent = Parent;
                if ((_posId == null || _posId.Length == 0) && parent != null)
                {
                    _posId = null;
                    return parent.POSId;
                }
                return _posId;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.POSId == value)
                {
                    _posId = null;
                }
                else
                {
                    _posId = value;
                }
            }
        }

        public string Identifier
        {
            get { return _identifier; }
            set { _identifier = value; }
        }

        public bool? IsEnabled
        {
            get
            {
                Item parent = Parent;
                if (_isEnabled == null && parent != null)
                {
                    return parent.IsEnabled;
                }
                return _isEnabled;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.IsEnabled == value)
                {
                    _isEnabled = null;
                }
                else
                {
                    _isEnabled = value;
                }
            }
        }

        public bool? IsSampleSlice
        {
            get
            {
                Item parent = Parent;
                if (_isSampleSlice == null && parent != null)
                {
                    return parent.IsSampleSlice;
                }
                return _isSampleSlice;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.IsSampleSlice == value)
                {
                    _isSampleSlice = null;
                }
                else
                {
                    _isSampleSlice = value;
                }
            }
        }

        public bool? IsNew
        {
            get
            {
                Item parent = Parent;
                if (_isNew == null && parent != null)
                {
                    return parent.IsNew;
                }
                return _isNew;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.IsNew == value)
                {
                    _isNew = null;
                }
                else
                {
                    _isNew = value;
                }
            }
        }

        public bool? IsSale
        {
            get
            {
                Item parent = Parent;
                if (_isSale == null && parent != null)
                {
                    return parent.IsSale;
                }
                return _isSale;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.IsSale == value)
                {
                    _isSale = null;
                }
                else
                {
                    _isSale = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the inventory class id that this item ties to.
        /// This piece of data will be used in the selection criteria
        /// to filter the inventory classes for those items having the
        /// attribute specified in the UI.
        /// Inventory classes are stored in the transaction db.
        /// </summary>
        public Guid? InventoryClassId
        {
            get
            {
                if ((_inventoryClassId == null || _inventoryClassId == Guid.Empty) && Parent != null)
                {
                    _inventoryClassId = null;
                    return Parent.InventoryClassId;
                }
                return _inventoryClassId;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.InventoryClassId == value)
                {
                    _inventoryClassId = null;
                }
                else
                {
                    _inventoryClassId = value;
                }
            }
        }

        /// <summary>
        /// ItemClass tied to this item. stored in the transactin db. used for categorizing items
        /// </summary>
        public Guid? ItemClassId
        {
            get
            {
                if ((_itemClassId == null || _itemClassId == Guid.Empty) && Parent != null)
                {
                    _itemClassId = null;
                    return Parent.ItemClassId;
                }
                return _itemClassId;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.ItemClassId == value)
                {
                    _itemClassId = null;
                }
                else
                {
                    _itemClassId = value;
                }
            }
        }


        public Guid? ParentItemClassId
        {
            get
            {
                if ((_parentItemClassId == null || _parentItemClassId == Guid.Empty) && Parent != null)
                {
                    _parentItemClassId = null;
                    return Parent.ParentItemClassId;
                }
                return _parentItemClassId;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.ParentItemClassId == value)
                {
                    _parentItemClassId = null;
                }
                else
                {
                    _parentItemClassId = value;
                }
            }
        }

        public bool? IsDiscount
        {
            get
            {
                if (_isDiscount == null && Parent != null)
                {
                    return Parent.IsDiscount;
                }
                return _isDiscount;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.IsDiscount == value)
                {
                    _isDiscount = null;
                }
                else
                {
                    _isDiscount = value;
                }
            }
        }

        public bool? IsLookupOnly
        {
            get
            {
                if (_isLookupOnly == null && Parent != null)
                {
                    return Parent.IsLookupOnly;
                }
                return _isLookupOnly;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.IsLookupOnly == value)
                {
                    _isLookupOnly = null;
                }
                else
                {
                    _isLookupOnly = value;
                }
            }
        }

        public string Category
        {
            get
            {
                if (_category == null && Parent != null)
                {
                    return Parent.Category;
                }
                return _category;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.Category == value)
                {
                    _category = null;
                }
                else
                {
                    _category = value;
                }
            }
        }

        public string SubCategory
        {
            get
            {
                if (_subCategory == null && Parent != null)
                {
                    return Parent.SubCategory;
                }
                return _subCategory;
            }
            set
            {
                Item parent = Parent;
                if (parent != null && parent.SubCategory == value)
                {
                    _subCategory = null;
                }
                else
                {
                    _subCategory = value;
                }
            }
        }

        public SortedDictionary<Media.MediaType, Media> Media
        {
            get
            {
                return _media;
            }
        }

        public List<Recipe> Recipies
        {
            get
            {
                return _recipes;
            }
        }

        public List<Upsell> Upsells
        {
            get
            {
                return _upsells;
            }
        }

        public SortedDictionary<int, UDF> UDFs
        {
            get
            {
                return _udfs;
            }
        }

        public PriceCollection Prices
        {
            get
            {
                return _prices;
            }
        }

        public int PriceCount
        {
            get
            {
                return Prices.GetPriceCount();
            }
        }

        public SortedDictionary<Text.TextType, SortedDictionary<string, Text>> Texts
        {
            get
            {
                return _texts;
            }
        }

        public List<UOM> UOMs
        {
            get
            {
                return _uoms;
            }
        }

        public SortedDictionary<string, Attribute> Attributes
        {
            get
            {
                return _attributes;
            }
        }

        #endregion

        public void AddPrice(Price price)
        {
            Prices.AddPrice(price);
        }

        public bool RemovePrice(string name)
        {
            return Prices.RemovePrice(name);
        }

        public bool ContainsPrice(string name)
        {
            return (Prices.ContainsKey(name) && !Prices[name].IsSuppressed);
        }

        public Price GetFirstPrice()
        {
            return Prices.GetFirstPrice();
        }

        public Price GetPrice(string name)
        {
            Price price = Prices[name];
            if (price.IsEmpty || price.IsSuppressed)
            {
                return null;
            }

            return price;
        }

        /// <summary>
        /// Returns true if the passed item matches this item.
        /// </summary>
        public bool Equals(Item item)
        {
            // TODO: Do this a more efficient way instead of looping through and creating the xml again.
            StringBuilder sbThis = new StringBuilder();
            StringBuilder sbParam = new StringBuilder();
            XmlWriter writerThis = XmlWriter.Create(sbThis);
            XmlWriter writerParam = XmlWriter.Create(sbParam);

            this.Serialize(writerThis);
            item.Serialize(writerParam);

            writerThis.Flush();
            writerParam.Flush();

            writerThis.Close();
            writerParam.Close();

            string t = sbThis.ToString();
            string p = sbParam.ToString();

            return (t == p && this.IsSuppressed == item.IsSuppressed);
        }

        /// <summary>
        /// Syncronizes this item with the passed in item.
        /// </summary>
        /// <param name="item"></param>
        public void SyncWithItem(Item item)
        {
            // Remove all child objects from this item.
            foreach (Price price in Prices.Values)
            {
                ContainingOrderProcess.DeleteObject(price);
            }
            Prices.Clear();
            foreach (Media media in this.Media.Values)
            {
                ContainingOrderProcess.DeleteObject(media);
            }
            Media.Clear();
            foreach (System.Collections.Generic.SortedDictionary<string, Text> textLang in Texts.Values)
            {
                foreach (Text text in textLang.Values)
                {
                    ContainingOrderProcess.DeleteObject(text);
                }
            }
            Texts.Clear();
            foreach (UOM uom in UOMs)
            {
                ContainingOrderProcess.DeleteObject(uom);
            }
            UOMs.Clear();
            foreach (UDF udf in UDFs.Values)
            {
                ContainingOrderProcess.DeleteObject(udf);
            }
            UDFs.Clear();
            foreach (Recipe recipe in Recipies)
            {
                ContainingOrderProcess.DeleteObject(recipe);
            }
            Recipies.Clear();
            foreach (Attribute att in Attributes.Values)
            {
                ContainingOrderProcess.DeleteObject(att);
            }
            Attributes.Clear();

            foreach (Upsell upsell in Upsells)
            {
                ContainingOrderProcess.DeleteObject(upsell);
            }
            Upsells.Clear();

            // Copy all values from the source item (except IDs).
            Item.CopyFrom(item, this);
        }

        /// <summary>
        /// Write this item and all child elements to an xml writer.
        /// </summary>
        /// <param name="writer">The writer stream to write to.</param>
        public void Serialize(XmlWriter writer)
        {
            writer.WriteStartElement("ITEM");

            writer.WriteAttributeString("enabled", IsEnabled.ToString().ToUpper());

            writer.WriteAttributeString("posid", POSId);
            writer.WriteAttributeString("identifier", Identifier);

            Price firstPrice = Prices.GetFirstPrice();
            if (firstPrice != null)
            {
                writer.WriteAttributeString("price", (firstPrice.ItemPrice ?? 0.00m).ToString("######.00"));
                writer.WriteAttributeString("usequantity", (firstPrice.UseQuantity ?? 0.00m).ToString("########0.00"));
            }
            else
            {
                writer.WriteAttributeString("price", "0.00");
            }

            writer.WriteAttributeString("category1", Category1);
            writer.WriteAttributeString("category2", Category2);

            if (ItemClassId != null && ItemClassId != Guid.Empty)
            {
                writer.WriteAttributeString("itemclassid", ItemClassId.ToString());
            }
            else
            {
                writer.WriteAttributeString("itemclassid", string.Empty);
            }

            if (ParentItemClassId != null && ParentItemClassId != Guid.Empty)
            {
                writer.WriteAttributeString("parentitemclassid", ParentItemClassId.ToString());
            }
            else
            {
                writer.WriteAttributeString("parentitemclassid", string.Empty);
            }

            writer.WriteAttributeString("lookuponly", (IsLookupOnly ?? false).ToString().ToLower());
            writer.WriteAttributeString("IsLookupOnly", (IsLookupOnly ?? false).ToString().ToLower());
            
            // Write the item details element.
            writer.WriteStartElement("DETAIL");

            writer.WriteAttributeString("buildgroup", BuildGroup);
            writer.WriteAttributeString("unitflag", (IsUnit ?? false).ToString().ToLower());
            if (firstPrice != null && Prices.Count > 1)
            {
                writer.WriteAttributeString("upsellflag", (firstPrice.IsUpsell ?? false).ToString().ToLower());
            }
            else
            {
                writer.WriteAttributeString("upsellflag", (IsUpSell ?? false).ToString().ToLower());
            }
            if (Media.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.ButtonImage))
            {
                writer.WriteAttributeString("image", Media[NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.ButtonImage].FileName);
            }
            else
            {
                writer.WriteAttributeString("image", "empty.swf");
            }
            writer.WriteAttributeString("itemtype", Type.Value.ToString());
            writer.WriteAttributeString("daypart", DayPart);
            writer.WriteAttributeString("preptime", PrepTime == null ? "" : PrepTime.ToString());
            writer.WriteAttributeString("alcoholflag", (IsAlcohol ?? false).ToString().ToLower());
            writer.WriteAttributeString("employeeonlyflag", (IsEmployeeOnly ?? false).ToString().ToLower());
            if (Media.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.CouponImage))
            {
                writer.WriteAttributeString("coupon", Media[NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.CouponImage].FileName);
            }
            else
            {
                writer.WriteAttributeString("coupon", "");
            }

            if (Media.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.MenuBoardImage))
            {
                writer.WriteAttributeString("menuboardimage", Media[NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.MenuBoardImage].FileName);
            }
            else
            {
                writer.WriteAttributeString("menuboardimage", "empty.swf");
            }

            writer.WriteAttributeString("saleflag", (IsSale ?? false).ToString().ToLower());
            writer.WriteAttributeString("newflag", (IsNew ?? false).ToString().ToLower());
            writer.WriteAttributeString("samplesliceflag", (IsSampleSlice ?? false).ToString().ToLower());
            writer.WriteAttributeString("discountflag", (IsDiscount ?? false).ToString().ToLower());
            
            writer.WriteEndElement();//end DETAIL

            writer.WriteStartElement("TEXT");

            if (Texts.ContainsKey(Text.TextType.ButtonText))
            {
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.ButtonText])
                {
                    writer.WriteStartElement("BUTTONTEXT");
                    Text text = textLang.Value;
                    // if (writeIds && text.ID != Guid.Empty) writer.WriteAttributeString("id", text.ID.ToString());
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("buttontext", text.ItemText);
                    writer.WriteEndElement();
                }
            }

            if (Texts.ContainsKey(Text.TextType.POSText))
            {
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.POSText])
                {
                    writer.WriteStartElement("POSTEXT");
                    Text text = textLang.Value;
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("postext", text.ItemText);
                    writer.WriteEndElement();
                }
            }
            else if (Texts.ContainsKey(Text.TextType.ButtonText))
            {
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.ButtonText])
                {
                    writer.WriteStartElement("POSTEXT");
                    Text text = textLang.Value;
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("postext", "");
                    writer.WriteEndElement();
                }
            }

            if (Texts.ContainsKey(Text.TextType.ReceiptText))
            {
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.ReceiptText])
                {
                    writer.WriteStartElement("RECEIPTTEXT");
                    Text text = textLang.Value;
                    // if (writeIds && text.ID != Guid.Empty) writer.WriteAttributeString("id", text.ID.ToString());
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("receipttext", text.ItemText);
                    writer.WriteEndElement();
                }
            }
            else if (Texts.ContainsKey(Text.TextType.ButtonText))
            {
                //no RECEIPTTEXT exists, just return an empty one for each button text language
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.ButtonText])
                {
                    writer.WriteStartElement("RECEIPTTEXT");
                    Text text = textLang.Value;
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("receipttext", "");
                    writer.WriteEndElement();
                }
            }

            if (Texts.ContainsKey(Text.TextType.KitchenText))
            {
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.KitchenText])
                {
                    writer.WriteStartElement("KITCHENTEXT");
                    Text text = textLang.Value;
                    // if (writeIds && text.ID != Guid.Empty) writer.WriteAttributeString("id", text.ID.ToString());
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("kitchentext", text.ItemText);
                    writer.WriteEndElement();
                }
            }
            else if (Texts.ContainsKey(Text.TextType.ButtonText))
            {
                //no KITCHENTEXT exists, just return an empty one for each button text language
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.ButtonText])
                {
                    writer.WriteStartElement("KITCHENTEXT");
                    Text text = textLang.Value;
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("kitchentext", "");
                    writer.WriteEndElement();
                }
            }

            if (Texts.ContainsKey(Text.TextType.Description))
            {
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.Description])
                {
                    writer.WriteStartElement("DESCRIPTION");
                    Text text = textLang.Value;
                    // if (writeIds && text.ID != Guid.Empty) writer.WriteAttributeString("id", text.ID.ToString());
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("descriptiontext", text.ItemText);
                    writer.WriteEndElement();
                }
            }
            else if (Texts.ContainsKey(Text.TextType.ButtonText))
            {
                //no DESCRIPTION exists, just return an empty one for each button text language
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.ButtonText])
                {
                    writer.WriteStartElement("DESCRIPTION");
                    Text text = textLang.Value;
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("descriptiontext", "");
                    writer.WriteEndElement();
                }
            }

            if (Texts.ContainsKey(Text.TextType.MenuBoardDescription))
            {
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.MenuBoardDescription])
                {
                    writer.WriteStartElement("MENUBOARDDESCRIPTION");
                    Text text = textLang.Value;
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("menuboarddescription", text.ItemText);
                    writer.WriteEndElement();
                }
            }
            else if (Texts.ContainsKey(Text.TextType.ButtonText))
            {
                // No MENUBOARDDESCRIPTION exists, just return an empty one for each button text language.
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.ButtonText])
                {
                    writer.WriteStartElement("MENUBOARDDESCRIPTION");
                    Text text = textLang.Value;
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("menuboarddescription", "");
                    writer.WriteEndElement();
                }
            }

            if (Texts.ContainsKey(Text.TextType.MenuBoardText))
            {
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.MenuBoardText])
                {
                    writer.WriteStartElement("MENUBOARDTEXT");
                    Text text = textLang.Value;
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("menuboardtext", text.ItemText);
                    writer.WriteEndElement();
                }
            }
            else if (Texts.ContainsKey(Text.TextType.ButtonText))
            {
                //no MENUBOARDTEXT exists, just return an empty one for each button text language
                foreach (KeyValuePair<string, Text> textLang in Texts[Text.TextType.ButtonText])
                {
                    writer.WriteStartElement("MENUBOARDTEXT");
                    Text text = textLang.Value;
                    writer.WriteAttributeString("languageid", text.LanguageId);
                    writer.WriteAttributeString("menuboardtext", "");
                    writer.WriteEndElement();
                }
            }

            writer.WriteEndElement();//end TEXT

            foreach (UOM uom in UOMs)
            {
                writer.WriteStartElement("UNITOFMEASURE");
                writer.WriteAttributeString("type", uom.Type.ToString());
                writer.WriteEndElement();
            }

            UDF udf = null;
            for (int i = 0; i < 10; i++)
            {
                if (UDFs.ContainsKey(i))
                {
                    udf = UDFs[i];
                    writer.WriteStartElement("UDF");
                    writer.WriteAttributeString("number", udf.Number.ToString());
                    writer.WriteAttributeString("name", udf.Name);
                    writer.WriteAttributeString("value", udf.Value);
                    writer.WriteEndElement();
                }
            }

            Item recipeItem = null;
            foreach (Recipe recipe in Recipies)
            {
                recipeItem = ContainingOrderProcess.Items.FindItemRecursive(recipe.ItemIdentifier);
                if (recipeItem != null)
                {
                    writer.WriteStartElement("RECIPE");
                    writer.WriteAttributeString("posid", recipeItem.POSId);
                    writer.WriteAttributeString("identifier", recipeItem.Identifier);
                    if (recipe.UseQuantity != null)
                    {
                        writer.WriteAttributeString("usequantity", (recipe.UseQuantity ?? 0.00m).ToString("########0.00"));
                    }
                    writer.WriteEndElement();
                }
                else
                {
                    Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "unable to serialize recipe item. Item does not exist for recipe: " + recipe.ToString());
                }
            }

            Item upsellItem = null;
            foreach (Upsell upsell in Upsells)
            {
                upsellItem = ContainingOrderProcess.Items.FindItemRecursive(upsell.ItemIdentifier);
                if (upsellItem != null)
                {
                    writer.WriteStartElement("UPSELL");
                    writer.WriteAttributeString("posid", upsellItem.POSId);
                    writer.WriteAttributeString("identifier", upsellItem.Identifier);
                    writer.WriteEndElement();//end UPSELL
                }
                else
                {
                    Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "unable to serialize upsell item. Item does not exist for upsell: " + upsell.ToString());
                }
            }

            foreach (Attribute att in Attributes.Values)
            {
                writer.WriteStartElement("ATTRIBUTE");
                writer.WriteAttributeString("name", att.Name);
                writer.WriteAttributeString("value", att.Value ?? "");
                if (att.NutritionalInfoId != null)
                {
                    writer.WriteAttributeString("ni", att.NutritionalInfoId.ToString());
                }
                writer.WriteEndElement();
            }

            if (Prices.Count > 1)
            {
                // If more than one price, use it!\
                foreach (Price price in Prices.Values)
                {
                    if (!price.IsSuppressed && !price.IsEmpty && price.Name != null && price.Name.Length > 0)
                    {
                        price.Serialize(writer);
                    }
                }
            }
            
           
            if (InventoryClassId != null && InventoryClassId != Guid.Empty)
            {
                writer.WriteStartElement("INVENTORY");
                writer.WriteAttributeString("classid", InventoryClassId.ToString());
                writer.WriteEndElement();
            }

            writer.WriteEndElement();//end ITEM;
        }

        /// <summary>
        /// Clones an item record and all of its child records.
        /// </summary>
        public Item Clone(OrderProcess newOrderProces)
        {
            Item newItem = new Item(newOrderProces);

            // Copy all values over.
            Item.CopyFrom(this, newItem);

            //grab the "live" item if this is a saved copy order process
            if (newOrderProces.IsSavedCopy)
            {
                //use the identifier is this item (the non saved copy) when loadidn the saved copy
                newItem.LoadNonSaveRecord(this.ID);
            }

            // Add the new item to the saved copies collection.
            if (!newOrderProces.Items.ContainsKey(newItem.Identifier))
            {
                newOrderProces.Items.Add(newItem.Identifier, newItem);
            }

            return newItem;
        }

        public static void CopyFrom(Item sourceItem, Item destItem, bool copyParent)
        {
            if (copyParent)
            {
                destItem.Identifier = sourceItem.Identifier;
            }
            // Save each item and all it's child objects.
            destItem.POSId = sourceItem.POSId;
            destItem.IsUnit = sourceItem.IsUnit;
            destItem.BuildGroup = sourceItem.BuildGroup;
            destItem.Category1 = sourceItem.Category1;
            destItem.Category2 = sourceItem.Category2;
            destItem.DayPart = sourceItem.DayPart;
            destItem.Type = sourceItem.Type;
            destItem.IsEmployeeOnly = sourceItem.IsEmployeeOnly;
            destItem.IsAlcohol = sourceItem.IsAlcohol;
            destItem.IsUpSell = sourceItem.IsUpSell;
            destItem.PrepTime = sourceItem.PrepTime;
            destItem.IsTaxExempt = sourceItem.IsTaxExempt;
            destItem.IsEnabled = sourceItem.IsEnabled;
            destItem.IsSampleSlice = sourceItem.IsSampleSlice;
            destItem.IsNew = sourceItem.IsNew;
            destItem.IsSale = sourceItem.IsSale;
            destItem.IsSuppressed = sourceItem.IsSuppressed;
            destItem.InventoryClassId = sourceItem.InventoryClassId;
            destItem.ItemClassId = sourceItem.ItemClassId;
            destItem.IsDiscount = sourceItem.IsDiscount;
            destItem.ParentItemClassId = sourceItem.ParentItemClassId;
            destItem.IsLookupOnly = sourceItem.IsLookupOnly;
            
            Price newPrice;
            foreach (Price price in sourceItem.Prices.Values)
            {
                newPrice = new Price(destItem.ContainingOrderProcess);
                newPrice.Name = price.Name;
                newPrice.ParentItem = destItem;
                newPrice.ItemPrice = price.ItemPrice;
                newPrice.Image = price.Image;
                newPrice.Text = price.Text;
                newPrice.IsUpsell = price.IsUpsell;
                newPrice.UseQuantity = price.UseQuantity;
                destItem.Prices.Add(newPrice.Name, newPrice);
            }

            UDF newUdf;
            foreach (UDF udf in sourceItem.UDFs.Values)
            {
                newUdf = new UDF(destItem.ContainingOrderProcess);
                newUdf.Number = udf.Number;
                newUdf.ParentItem = destItem;
                newUdf.Name = udf.Name;
                newUdf.Value = udf.Value;
                destItem.UDFs.Add(newUdf.Number, newUdf);
            }

            UOM newUom;
            foreach (UOM uom in sourceItem.UOMs)
            {
                newUom = new UOM(destItem.ContainingOrderProcess);
                newUom.Type = uom.Type;
                newUom.ParentItem = destItem;
                destItem.UOMs.Add(newUom);
            }

            Media newMedia;
            foreach (Media media in sourceItem.Media.Values)
            {
                newMedia = new Media(destItem.ContainingOrderProcess);
                newMedia.Type = media.Type;
                newMedia.ParentItem = destItem;
                newMedia.FileName = media.FileName;
                newMedia.Path = media.Path;
                destItem.Media.Add(newMedia.Type, newMedia);
            }

            SortedDictionary<string, Text> newTextLang;
            Text newText;
            foreach (SortedDictionary<string, Text> textLang in sourceItem.Texts.Values)
            {
                newTextLang = new SortedDictionary<string, Text>();

                foreach (Text text in textLang.Values)
                {
                    if (!destItem.Texts.ContainsKey(text.Type))
                    {
                        destItem.Texts.Add(text.Type, newTextLang);
                    }

                    newText = new Text(destItem.ContainingOrderProcess);
                    newText.LanguageId = text.LanguageId;
                    newText.Type = text.Type;
                    newText.ParentItem = destItem;
                    newText.ItemText = text.ItemText;
                    destItem.Texts[text.Type].Add(newText.LanguageId, newText);
                }
            }

            Recipe newRecipie;
            foreach (Recipe recipe in sourceItem.Recipies)
            {
                newRecipie = new Recipe(destItem.ContainingOrderProcess);
                newRecipie.ItemIdentifier = recipe.ItemIdentifier;
                newRecipie.UseQuantity = recipe.UseQuantity;
                newRecipie.ParentItem = destItem;
                destItem.Recipies.Add(newRecipie);
            }

            Upsell newUpsell;
            foreach (Upsell upsell in sourceItem.Upsells)
            {
                newUpsell = new Upsell(destItem.ContainingOrderProcess);
                newUpsell.ItemIdentifier = upsell.ItemIdentifier;
                newUpsell.ParentItem = destItem;
                destItem.Upsells.Add(newUpsell);
            }

            Attribute newAtr;
            foreach (Attribute atr in sourceItem.Attributes.Values)
            {
                newAtr = new Attribute(destItem.ContainingOrderProcess);
                newAtr.ParentItem = destItem;
                newAtr.Name = atr.Name;
                newAtr.Value = atr.Value;
                newAtr.NutritionalInfoId = atr.NutritionalInfoId;
                destItem.Attributes.Add(newAtr.Name.ToLower(), newAtr);
            }
        }

        public static void CopyFrom(Item sourceItem, Item destItem)
        {
            CopyFrom(sourceItem, destItem, true);
        }

        /// <summary>
        /// returns a datatable with all recipe items for this item
        /// </summary>
        /// <returns></returns>
        public DataTable GetRecipeDataTable()
        {
            DataTable dt = new DataTable("Items");
            dt.Columns.Add("PosId", System.Type.GetType("System.String"));
            dt.Columns.Add("Identifier", System.Type.GetType("System.String"));
            dt.Columns.Add("Name", System.Type.GetType("System.String"));
            dt.Columns.Add("ItemId", System.Type.GetType("System.String"));
            dt.Columns.Add("UseQuantity", System.Type.GetType("System.String"));
            dt.Columns.Add("InventoryClassId", System.Type.GetType("System.String"));

            for (int i = 0; i < this.Recipies.Count; i++)
            {
                Item recipeItem = Recipies[i].RecipeItem;
                if (recipeItem != null)
                {
                    string posId = recipeItem.POSId;
                    string identifier = recipeItem.Identifier;
                    string name = recipeItem.Texts[Text.TextType.ButtonText]["English"].ItemText;
                    string itemId = recipeItem.ID.ToString();
                    string usequantity = (Recipies[i].UseQuantity ?? 0.00m).ToString("########.00");
                    string inventoryClassId = string.Empty;
                    if (recipeItem.InventoryClassId != null && recipeItem.InventoryClassId.Value != Guid.Empty)
                    {
                        inventoryClassId = recipeItem.InventoryClassId.Value.ToString();
                    }

                    dt.Rows.Add(posId, identifier, name, itemId, usequantity, inventoryClassId);
                }
            }

            return dt;
        }

        public Recipe GetRecipeByPosid(string posid)
        {
            foreach (Recipe recipe in Recipies)
            {
                if (recipe.ItemIdentifier == posid)
                {
                    return recipe;
                }
            }

            return null;
        }

        /// <summary>
        /// returns a datatable with all upsell items for this item
        /// </summary>
        /// <returns></returns>
        public DataTable GetUpsellDataTable()
        {
            DataTable dt = new DataTable("Items");
            dt.Columns.Add("PosId", System.Type.GetType("System.String"));
            dt.Columns.Add("Identifier", System.Type.GetType("System.String"));
            dt.Columns.Add("Name", System.Type.GetType("System.String"));
            dt.Columns.Add("ItemId", System.Type.GetType("System.String"));

            for (int i = 0; i < this.Upsells.Count; i++)
            {
                if (Upsells[i].UpsellItem != null)
                {
                    string posId = Upsells[i].UpsellItem.POSId;
                    string identifier = Upsells[i].UpsellItem.Identifier;
                    string name = Upsells[i].UpsellItem.Texts[Text.TextType.ButtonText]["English"].ItemText;
                    string itemId = Upsells[i].UpsellItem.ID.ToString();
                    dt.Rows.Add(posId, identifier, name, itemId);
                }
            }

            return dt;
        }

        /// <summary>
        /// returns a datatable with all attributes for this item
        /// </summary>
        /// <returns></returns>
        public DataTable GetAttributesDataTable(bool returnNutrionalInfoAttributes, bool returnUPCAttribute, bool returnOverlays)
        {
            DataTable dt = new DataTable("Items");
            dt.Columns.Add("Name", System.Type.GetType("System.String"));
            dt.Columns.Add("Value", System.Type.GetType("System.String"));

            foreach (Attribute att in Attributes.Values)
            {
                string name = att.Name;
                string value = att.Value;
                if (att.Name.ToUpper() == "UPC")
                {
                    if (returnUPCAttribute)
                    {
                        dt.Rows.Add(name, value);
                    }
                }
				else if (name.ToLower().StartsWith("imageoverlay"))
				{
					if (returnOverlays)
					{
						dt.Rows.Add(name, value);
					}
				}
				else if (att.NutritionalInfoId == null || (att.NutritionalInfoId != null && returnNutrionalInfoAttributes))
                {
                    dt.Rows.Add(name, value);
                }
            }

            return dt;
        }

        /// <summary>
        /// returns a datatable with all prices for this item
        /// </summary>
        /// <returns></returns>
        public DataTable GetPriceDataTable(string languageId)
        {
            DataTable dt = new DataTable("Prices");
            dt.Columns.Add("Name", System.Type.GetType("System.String"));
            dt.Columns.Add("Price", System.Type.GetType("System.String"));
            dt.Columns.Add("Upsell", System.Type.GetType("System.String"));
            dt.Columns.Add("Text", System.Type.GetType("System.String"));
            dt.Columns.Add("Image", System.Type.GetType("System.String"));
            dt.Columns.Add("UseQuantity", System.Type.GetType("System.String"));

            for (int i = 0; i < this.ContainingOrderProcess.PriceLevels.Count; i++)
            {
                string priceLevel = this.ContainingOrderProcess.PriceLevels[i];

                if (this.Prices.ContainsKey(priceLevel) && !Prices[priceLevel].IsSuppressed && !Prices[priceLevel].IsEmpty)
                {
                    string name = Prices[priceLevel].Name;
                    string price = (Prices[priceLevel].ItemPrice ?? 0.00m).ToString("########.00");
                    string isupsell = (Prices[priceLevel].IsUpsell ?? false).ToString();
                    string text = Prices[priceLevel].GetText(languageId);
                    string image = Prices[priceLevel].Image;
                    string usequantity = (Prices[priceLevel].UseQuantity ?? 0.00m).ToString("########.00");
                    dt.Rows.Add(name, price, isupsell, text, image, usequantity);
                }
            }

            return dt;
        }

        /// <summary>
        /// override in child class to do any needed clean up
        /// </summary>
        public override void Dispose()
        {
            base.Dispose();
        }

        public override void PopulateFromXmlAttribute(bool deserializeIds, string elementName, string attributeName, string attributeValue)
        {
			bool tempBool;
			Guid tempGuid;
			int tempInt;

            switch (attributeName.ToLower())
            {
                case "enabled":
                    if (attributeValue.Length == 0)
                        break;

					if (bool.TryParse(attributeValue, out tempBool))
					{
						_isEnabled = tempBool;
					}
					else
					{
						throw new Exception(string.Format("Invalid Boolean: {0} - {1}",  attributeName, attributeValue));
					}
                    //_isEnabled = bool.Parse(attributeValue);
                    break;
                case "posid":
                    _posId = attributeValue;
                    break;
                case "identifier":
                    _identifier = attributeValue;
                    break;
                case "category1":
                    _category1 = attributeValue;
                    break;
                case "category2":
                    _category2 = attributeValue;
                    break;
                case "itemtype":
                    if (attributeValue.Length == 0)
                        break;

					try
					{
						_itemType = (ItemType)Enum.Parse(typeof(ItemType), attributeValue, true);
					}
					catch (Exception)
					{
						throw new Exception(string.Format("Invalid Integer: {0} - {1}",  attributeName, attributeValue));
					}
                    break;
                case "buildgroup":
                    _buildGroup = attributeValue;
                    break;
                case "unitflag":
                    if (attributeValue.Length == 0)
                        break;

					if (bool.TryParse(attributeValue, out tempBool))
					{
						_isUpSell = tempBool;
					}
					else
					{
						throw new Exception(string.Format("Invalid Boolean: {0} - {1}",  attributeName, attributeValue));
					}
                    //_isUnit = bool.Parse(attributeValue);
                    break;
                case "upsellflag":
                    if (attributeValue.Length == 0)
                        break;

					if (bool.TryParse(attributeValue, out tempBool))
					{
						_isUpSell = tempBool;
					}
					else
					{
						throw new Exception(string.Format("Invalid Boolean: {0} - {1}",  attributeName, attributeValue));
					}
                    //_isUpSell = bool.Parse(attributeValue);
                    break;
                case "image":
                    NEXTEP.Gateway.OrderProcess.Item.Media media = new Media(base.ContainingOrderProcess);
                    media.Type = NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.ButtonImage;
                    media.Path = "images";
                    media.FileName = attributeValue;
                    media.ParentItem = this;
                    _media.Add(media.Type, media);
                    break;
                case "daypart":
                    _dayPart = attributeValue;
                    break;
                case "preptime":
                    if (attributeValue.Length == 0)
                        break;

					if (int.TryParse(attributeValue, out tempInt))
					{
						_prepTime = tempInt;
					}
					else
					{
						throw new Exception(string.Format("Invalid Integer: {0} - {1}",  attributeName, attributeValue));
					}
                    //_prepTime = int.Parse(attributeValue);
                    break;
                case "alcoholflag":
                    if (attributeValue.Length == 0)
                        break;

					if (bool.TryParse(attributeValue, out tempBool))
					{
						_isAlcohol = tempBool;
					}
					else
					{
						throw new Exception(string.Format("Invalid Boolean: {0} - {1}",  attributeName, attributeValue));
					}
                    //_isAlcohol = bool.Parse(attributeValue);
                    break;
                case "employeeonlyflag":
                    if (attributeValue.Length == 0)
                        break;

					if (bool.TryParse(attributeValue, out tempBool))
					{
						_isEmployeeOnly = tempBool;
					}
					else
					{
						throw new Exception(string.Format("Invalid Boolean: {0} - {1}",  attributeName, attributeValue));
					}
                    //_isEmployeeOnly = bool.Parse(attributeValue);
                    break;
                case "coupon":
                    NEXTEP.Gateway.OrderProcess.Item.Media couponMedia = new Media(base.ContainingOrderProcess);
                    couponMedia.Type = NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.CouponImage;
                    couponMedia.Path = "images";
                    couponMedia.FileName = attributeValue;
                    couponMedia.ParentItem = this;
                    _media.Add(couponMedia.Type, couponMedia);
                    break;
                case "price":
                    if (attributeValue.Length == 0)
                        break;

                    Price price = GetFirstPrice();
                    price.ParentItem = this;

                    decimal p;
                    if (!decimal.TryParse(attributeValue, out p))
                    {
                        p = 0m;
                    }
                    price.ItemPrice = p;
                    price.ParentItem = this;

                    break;
                case "menuboardimage":
                    NEXTEP.Gateway.OrderProcess.Item.Media menuboardImage = new Media(base.ContainingOrderProcess);
                    menuboardImage.Type = NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.MenuBoardImage;
                    menuboardImage.Path = "images";
                    menuboardImage.FileName = attributeValue;
                    menuboardImage.ParentItem = this;
                    _media.Add(menuboardImage.Type, menuboardImage);
                    break;
                case "saleflag":
                    if (attributeValue.Length == 0)
                        break;

					if (bool.TryParse(attributeValue, out tempBool))
					{
						_isSale = tempBool;
					}
					else
					{
						throw new Exception(string.Format("Invalid Boolean: {0} - {1}",  attributeName, attributeValue));
					}
                    //_isSale = bool.Parse(attributeValue);
                    break;
                case "newflag":
                    if (attributeValue.Length == 0)
                        break;

					if (bool.TryParse(attributeValue, out tempBool))
					{
						_isNew = tempBool;
					}
					else
					{
						throw new Exception(string.Format("Invalid Boolean: {0} - {1}",  attributeName, attributeValue));
					}
                    //_isNew = bool.Parse(attributeValue);
                    break;
                case "samplesliceflag":
                    if (attributeValue.Length == 0)
                        break;

					if (bool.TryParse(attributeValue, out tempBool))
					{
						_isEmployeeOnly = tempBool;
					}
					else
					{
						throw new Exception(string.Format("Invalid Boolean: {0} - {1}",  attributeName, attributeValue));
					}
                    //_isSampleSlice = bool.Parse(attributeValue);
                    break;
                case "classid":
                    if (attributeValue.Length == 0)
                        break;

					if (Guid.TryParse(attributeValue, out tempGuid))
					{
						_inventoryClassId = tempGuid;
					}
					else
					{
						throw new Exception(string.Format("Invalid Guid: {0} - {1}",  attributeName, attributeValue));
					}
                    //_inventoryClassId = Guid.Parse(attributeValue);
                    break;

                case "usequantity":
                    if (attributeValue.Length == 0)
                        break;

                    Price prc = GetFirstPrice();
                    prc.ParentItem = this;
                    decimal useqty = 0.0m;
                    if (!decimal.TryParse(attributeValue, out useqty))
                    {
                        useqty = 0.0m;
                    }
                    prc.UseQuantity = useqty;

                    break;

                case "itemclassid":
                    if (attributeValue.Length == 0)
                        break;

					if (Guid.TryParse(attributeValue, out tempGuid))
					{
						_itemClassId = tempGuid;
					}
					else
					{
						throw new Exception(string.Format("Invalid Guid: {0} - {1}",  attributeName, attributeValue));
					}
                    //_itemClassId = Guid.Parse(attributeValue);
                    break;
                case "parentitemclassid":
                    if (attributeValue.Length == 0)
                        break;

					if (Guid.TryParse(attributeValue, out tempGuid))
					{
						_parentItemClassId = tempGuid;
					}
					else
					{
						throw new Exception(string.Format("Invalid Guid: {0} - {1}",  attributeName, attributeValue));
					}
                    //_parentItemClassId = Guid.Parse(attributeValue);
                    break;
                case "discountflag":
                    if (attributeValue.Length == 0)
                        break;

					if (bool.TryParse(attributeValue, out tempBool))
					{
						_isDiscount = tempBool;
					}
					else
					{
						throw new Exception(string.Format("Invalid Boolean: {0} - {1}",  attributeName, attributeValue));
					}
                    //_isDiscount = bool.Parse(attributeValue);
                    break;
                case "lookuponly":
                    if (attributeValue.Length == 0)
                        break;

					if (bool.TryParse(attributeValue, out tempBool))
					{
						_isLookupOnly = tempBool;
					}
					else
					{
						throw new Exception(string.Format("Invalid Boolean: {0} - {1}", attributeName, attributeValue));
					}
                    //_isLookupOnly = (attributeValue.ToLower() == "true");
                    break;
                

            }
        }


        internal override string UpdateProcedure
        {
            get { return "OrderProcess_UpdateItem"; }
        }

        internal override string InsertProcedure
        {
            get { return "OrderProcess_CreateItem"; }
        }

        internal override string DeleteProcedure
        {
            get { return "OrderProcess_DeleteItem"; }
        }

        internal override string IdColumnName
        {
            get { return "ItemId"; }
        }

        internal override bool AppendInsertAndUpdateParameters(System.Data.SqlClient.SqlCommand cmd, Guid primaryTableId)
        {
            SqlParameter param = null;
            param = cmd.Parameters.Add("@ParentItemId", SqlDbType.UniqueIdentifier);
            if (Parent != null)
            {
                param.Value = Parent.ID;
            }

            // Wipe out emptry strings with nulls for string that are not allowed to be empty.
            if (_buildGroup != null && _buildGroup.Length == 0)
            {
                _buildGroup = null;
            }
            if (_category1 != null && _category1.Length == 0)
            {
                _category1 = null;
            }
            if (_category2 != null && _category2.Length == 0)
            {
                _category2 = null;
            }
            if (_dayPart != null && _dayPart.Length == 0)
            {
                _dayPart = null;
            }
            if (_posId != null && _posId.Length == 0)
            {
                _posId = null;
            }

            cmd.Parameters.Add("@IsSuppressed", SqlDbType.Bit).Value = IsSuppressed;
            cmd.Parameters.Add("@IsUnit", SqlDbType.Bit).Value = _isUnit;
            cmd.Parameters.Add("@BuildGroup", SqlDbType.VarChar, 50).Value = _buildGroup;
            cmd.Parameters.Add("@Category2", SqlDbType.VarChar, 50).Value = _category2;
            cmd.Parameters.Add("@Category1", SqlDbType.VarChar, 50).Value = _category1;
            cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = primaryTableId;
            cmd.Parameters.Add("@Daypart", SqlDbType.VarChar, 50).Value = _dayPart;
            cmd.Parameters.Add("@ItemType", SqlDbType.Int).Value = _itemType;
            cmd.Parameters.Add("@IsEmployeeOnly", SqlDbType.Bit).Value = _isEmployeeOnly;
            cmd.Parameters.Add("@IsAlcohol", SqlDbType.Bit).Value = _isAlcohol;
            cmd.Parameters.Add("@IsUpsell", SqlDbType.Bit).Value = _isUpSell;
            cmd.Parameters.Add("@PrepTime", SqlDbType.Int).Value = _prepTime;
            cmd.Parameters.Add("@IsTaxExempt", SqlDbType.Bit).Value = _isTaxExempt;
            cmd.Parameters.Add("@POSID", SqlDbType.VarChar, 32).Value = _posId;
            cmd.Parameters.Add("@IsEnabled", SqlDbType.Bit).Value = _isEnabled;

            cmd.Parameters.Add("@IsSampleSlice", SqlDbType.Bit).Value = _isSampleSlice;
            cmd.Parameters.Add("@IsNew", SqlDbType.Bit).Value = _isNew;
            cmd.Parameters.Add("@IsSale", SqlDbType.Bit).Value = _isSale;

            // cmd.Parameters.Add("@Save_IsDeleted", SqlDbType.Bit).Value = Save_IsDeleted;
            param = cmd.Parameters.Add("@Save_OriginalItemId", SqlDbType.UniqueIdentifier);
            if (_save_originalItemId != null)
            {
                param.Value = _save_originalItemId;
            }
            cmd.Parameters.Add("@Identifier", SqlDbType.VarChar, 32).Value = _identifier;

            param = cmd.Parameters.Add("@InventoryClassId", SqlDbType.UniqueIdentifier);
            if (_inventoryClassId != null && _inventoryClassId != Guid.Empty)
            {
                param.Value = _inventoryClassId;
            }
            param = cmd.Parameters.Add("@ItemClassId", SqlDbType.UniqueIdentifier);
            if (_itemClassId != null && _itemClassId != Guid.Empty)
            {
                param.Value = _itemClassId;
            }

            cmd.Parameters.Add("@IsDiscount", SqlDbType.Bit).Value = _isDiscount;

            param = cmd.Parameters.Add("@ParentItemClassId", SqlDbType.UniqueIdentifier);
            if (_parentItemClassId != null && _parentItemClassId != Guid.Empty)
            {
                param.Value = _parentItemClassId;
            }

            cmd.Parameters.Add("@IsSame", SqlDbType.Bit).Value = IsSame;
            cmd.Parameters.Add("@IsLookupOnly", SqlDbType.Bit).Value = _isLookupOnly;

            
            return true;
        }

        public override void Load(DataRow dr)
        {
            base.Load(dr);

            //Log.Logger.Publish(Log.LogLevel.Debug, "Item.Load: Item '" + SQLUtility.ReadString(dr, "POSID") + "', ItemClassID '" + SQLUtility.ReadGuid(dr, "ItemClassId").ToString() + "'");

            _isUnit = SQLUtility.ReadBool(dr, "IsUnit");
            _buildGroup = SQLUtility.ReadString(dr, "BuildGroup");
            _category1 = SQLUtility.ReadString(dr, "Category1");
            _category2 = SQLUtility.ReadString(dr, "Category2");
            _dayPart = SQLUtility.ReadString(dr, "Daypart");
            int? itemType = SQLUtility.ReadInt(dr, "ItemType");
            if (itemType != null)
            {
                _itemType = (ItemType)itemType.Value;
            }
            _isEmployeeOnly = SQLUtility.ReadBool(dr, "IsEmployeeOnly");
            _isAlcohol = SQLUtility.ReadBool(dr, "IsAlcohol");
            _isUpSell = SQLUtility.ReadBool(dr, "IsUpsell");
            _prepTime = SQLUtility.ReadInt(dr, "PrepTime");
            _isTaxExempt = SQLUtility.ReadBool(dr, "IsTaxExempt");
            _posId = SQLUtility.ReadString(dr, "POSID");
            _identifier = SQLUtility.ReadString(dr, "Identifier");
            _isEnabled = SQLUtility.ReadBool(dr, "IsEnabled");

            _isSampleSlice = SQLUtility.ReadBool(dr, "IsSampleSlice");
            _isNew = SQLUtility.ReadBool(dr, "IsNew");
            _isSale = SQLUtility.ReadBool(dr, "IsSale");

            _inventoryClassId = SQLUtility.ReadGuid(dr, "InventoryClassId");
            _itemClassId = SQLUtility.ReadGuid(dr, "ItemClassId");
            _parentItemClassId = SQLUtility.ReadGuid(dr, "ParentItemClassId");

            _isDiscount = SQLUtility.ReadBool(dr, "IsDiscount");
            _isLookupOnly = SQLUtility.ReadBool(dr, "IsLookupOnly");

            _save_originalItemId = SQLUtility.ReadGuid(dr, "Save_originalItemId");
            if (_save_originalItemId == Guid.Empty)
            {
                _save_originalItemId = null;
            }
            
            if (_save_originalItemId  != null)
            {
                LoadNonSaveRecord(_save_originalItemId.Value);
            }

            if (Parent != null)
            {
                Parent.IsOverridden = true;
            }
        }

        /// <summary>
        /// Finds the original item object that this saved copy item is overriding
        /// </summary>
        /// <param name="parentId"></param>
        private void LoadNonSaveRecord(Guid nonSavedItemId)
        {
            OrderProcess op = base.ContainingOrderProcess;
            if (op.NonSavedCopyOrderProcess != null)
            {
                _save_OriginalItem = op.NonSavedCopyOrderProcess.Items.FindItemRecursive(nonSavedItemId);
                if (_save_OriginalItem != null)
                {
                    _save_OriginalItem.IsOverridden = true;
                    _save_originalItemId = _save_OriginalItem.ID;
                }
            }
        }

        
        public override string ToString()
        {
            return base.ToString() + ", Identifier: " + Identifier;
        }
    }
}
