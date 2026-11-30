using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using NEXTEP.Gateway.Common;
using NEXTEP.Gateway.Common.API;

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

        public enum OverrideStates
        {
            Local = 0, 
            Corprate = 1,
            Override = 2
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
		private SortedDictionary<string, Recipe> _recipes;
		private SortedDictionary<string, Upsell> _upsells;
		private SortedDictionary<string, SuggestedModifier> _suggestedMods;
		private SortedDictionary<Media.MediaType, Media> _media;
		private List<UOM> _uoms;
		private SortedDictionary<string, Attribute> _attributes;
		private int? _save_originalItemIntId;
		private Guid _id;

		private Item _save_OriginalItem;

		/// <summary>
		/// holds the primary key value of this item
		/// </summary>
		public Guid ID
		{
			get { return _id; }
			set { _id = value; }
		}

		public Item(OrderProcess op) : base(op)
		{
			_texts = new SortedDictionary<Text.TextType, SortedDictionary<string, Text>>();
			_udfs = new SortedDictionary<int, UDF>();
			_prices = new PriceCollection(op);
			_media = new SortedDictionary<Media.MediaType, Media>();
			_uoms = new List<UOM>(1);
			_recipes = new SortedDictionary<string, Recipe>();
			_upsells = new SortedDictionary<string, Upsell>();
			_attributes = new SortedDictionary<string, Attribute>();
			_suggestedMods = new SortedDictionary<string, SuggestedModifier>();

			// Create a new guid on the fly for items. This is because item guids need be available before the save due to recipe items needed to do referencing.
			ID = Guid.NewGuid();
			IsNewRecord = true;
		}

        public Item() { }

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
            get
            {
				if (this.Parent == null)
				{
					return false;
				}
				else
				{
					return Equals(Parent);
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
		public int? Save_OriginalItemIntId
		{
			get
			{
				return _save_originalItemIntId;
			}
			set
			{
				_save_originalItemIntId = value;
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
				Save_OriginalItemIntId = value.IntId;
			}
		}

		/// <summary>
		/// The column name for the parent column.
		/// </summary>
		internal string ParentIdColumnName => string.Format("Parent{0}", IdColumnName);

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
				if (string.IsNullOrEmpty(_category2) && parent != null)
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
				if (string.IsNullOrEmpty(_dayPart) && Parent != null)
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
				if (string.IsNullOrEmpty(_posId) && parent != null)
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

		public SortedDictionary<Media.MediaType, Media> Media => _media;

		public SortedDictionary<string, Recipe> Recipies => _recipes;


		public SortedDictionary<string, Upsell> Upsells => _upsells;

		public SortedDictionary<string, SuggestedModifier> SuggestedModifiers => _suggestedMods;

		public SortedDictionary<int, UDF> UDFs => _udfs;

		public PriceCollection Prices
		{
			get
			{
				return _prices;
			}
			set
			{
				_prices = value;
			}
		}

		public int PriceCount => Prices.GetPriceCount();

		public SortedDictionary<Text.TextType, SortedDictionary<string, Text>> Texts => _texts;

		public List<UOM> UOMs => _uoms;

		public SortedDictionary<string, Attribute> Attributes => _attributes;

        public OverrideStates OverrideState
        {
            get
            {
                if (this.Parent == null)
                {
                    return OverrideStates.Local;
                }
                else
                {
                    if (this.DifferencesExist())
                    {
                        return OverrideStates.Override;
                    }
                    else
                    {
                        return OverrideStates.Corprate;
                    }
                }
            }
        }
		#endregion


		#region Item Attribute Helper Functions
		public Attribute GetAttribute(string name)
		{
			return GetAttributes().Values.FirstOrDefault(att => att.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
		}

		/// <summary>
		/// builds a list of all attributes using the recursion magic of corporate items
		/// </summary>
		/// <param name="localOnly">when true won't look through any parent corporate items</param>
		public SortedDictionary<string, Attribute> GetAttributes(bool localOnly = false)
		{
			if (localOnly)
			{
				return Attributes;
			}

			//this always returns a "copy" of the attributes if there is a parent order process, if no parent then easy and return the actual
			SortedDictionary<string, Attribute> parentList = null;
			if(Parent != null)
			{
				//return base stuff
				parentList = Parent.GetAttributes();
			}

			if (parentList != null && parentList.Count > 0)
			{
				//merge parent list with own list
				SortedDictionary<string, Attribute> newList = new SortedDictionary<string, Attribute>();
				foreach(Attribute attr in Attributes.Values)
				{
					if (parentList.ContainsKey(attr.Name.ToLower()))
					{
						//merge with parent
						Attribute newAttr = new Attribute(this.ContainingOrderProcess, this);
						newAttr.Name = attr.Name;
						newAttr.Value = attr.Value;
						newAttr.NutritionalInfoId = attr.NutritionalInfoId;
						newList.Add(newAttr.Name.ToLower(), newAttr);
					}
					else
					{
						//not in parent so just add it
						newList.Add(attr.Name.ToLower(), attr);
					}
				}

				//now find parent only ones
				foreach(Attribute attr in parentList.Values)
				{
					if (!newList.ContainsKey(attr.Name.ToLower()))
					{
						//not already added from prior loop so add it now because no local override
						newList.Add(attr.Name.ToLower(), attr);
					}
				}

				return newList;

			}
			else
			{
				//return own list since no parent list
				return Attributes;
			}

		}

		public void UpdateAttribute(string name, string value, int? nutritionId = null, int? attributeId = null)
		{
			if (string.IsNullOrEmpty(name))
			{
				return;
			}

			string key = name.ToLower();

			Attribute parentAttr = null;
			Attribute updateAttr = null;

			//look to see if the attribute already exists from a parent
			if (Parent != null)
			{
				parentAttr = Parent.GetAttribute(name);
			}

			if (parentAttr == null)
			{
				//no parent, just do whatever needs to be done with it
				if (Attributes.ContainsKey(key))
				{
					updateAttr = Attributes[key];
					updateAttr.Value = value;
					updateAttr.NutritionalInfoId = nutritionId;
				}
				else
				{
					updateAttr = new Attribute(this.ContainingOrderProcess, this)
					{
						Name = name,
						Value = value,
						NutritionalInfoId = nutritionId
					};

					if (attributeId != null)
					{
						updateAttr.IntId = attributeId.Value;
					}

					Attributes.Add(key, updateAttr);
				}
			}
			else
			{
				//parent version of this exists! more complex now, if setting matches parent make sure local is removed.
				//if settings don't match create/update the local
				if (parentAttr.Value == value)
				{
					//values match! so remove local if it exists
					if (Attributes.ContainsKey(key))
					{
						updateAttr = Attributes[key];
						this.ContainingOrderProcess.DeleteObject(updateAttr);
						Attributes.Remove(key);
					}
					else if (attributeId != null)
					{
						updateAttr = new Attribute(this.ContainingOrderProcess, this);
						updateAttr.Name = name;
						updateAttr.Value = value;
						updateAttr.NutritionalInfoId = nutritionId;
						updateAttr.IntId = attributeId.Value;
						this.ContainingOrderProcess.DeleteObject(updateAttr);
					}
				}
				else
				{
					//values don't match! either update the local or create it
					if (Attributes.ContainsKey(key))
					{
						updateAttr = Attributes[key];
						updateAttr.Value = value;
						updateAttr.NutritionalInfoId = nutritionId;
					}
					else
					{
						updateAttr = new Attribute(this.ContainingOrderProcess, this);
						updateAttr.Name = name;
						updateAttr.Value = value;
						updateAttr.NutritionalInfoId = nutritionId;
						if (attributeId != null)
						{
							updateAttr.IntId = attributeId.Value;
						}
						this.Attributes.Add(key, updateAttr);
					}
				}
			}
		}

		public bool RemoveAttribute(string name)
		{
			if (Attributes.ContainsKey(name.ToLower()))
			{
				this.ContainingOrderProcess.DeleteObject(Attributes[name.ToLower()]);
				Attributes.Remove(name.ToLower());
				return true;
			}

			return false;
		}


		public string GetValueForAttribute(string attributeName)
		{
			Attribute attr = GetAttribute(attributeName);
			return attr?.Value;
		}
		#endregion


		#region Recipe Helper Methods
		public SortedDictionary<string, Recipe> GetRecipes(bool localOnly = false)
		{
			if (localOnly)
			{
				return Recipies;
			}

			//this always returns a "copy" of the attributes if there is a parent order process, if no parent then easy and return the actual
			SortedDictionary<string, Recipe> parentList = null;

			if (Parent != null)
			{
				//return base stuff
				parentList = Parent.GetRecipes();
			}

			if (parentList != null && parentList.Count > 0)
			{
				//merge parent list with own list
				SortedDictionary<string, Recipe> newList = new SortedDictionary<string, Recipe>();

				foreach (Recipe recipe in this.Recipies.Values)
				{
					//always add local versions...
					newList.Add(recipe.ItemIdentifier, recipe);
				}

				//now find parent only ones
				foreach (Recipe recipe in parentList.Values)
				{

					if (!newList.ContainsKey(recipe.ItemIdentifier))
					{
						//not already added from prior loop so add it now because no local override
						newList.Add(recipe.ItemIdentifier, recipe);
					}
				}

				return newList;

			}
			else
			{
				//return own list since no parent list
				return Recipies;
			}
		}


		public void UpdateRecipe(string posid, decimal? useQuantity, int? itemRecipeId)
		{
			if (string.IsNullOrEmpty(posid))
			{
				return;
			}


			Recipe parentRecipe = null;
			Recipe updateRecipe = null;
			string key = posid;

			//look to see if the attribute already exists from a parent
			if (Parent != null)
			{
				parentRecipe = Parent.GetRecipeByPosid(posid);
			}

			if (parentRecipe == null)
			{
				//no parent, just do whatever needs to be done with it
				if (Recipies.ContainsKey(key))
				{
					updateRecipe = Recipies[key];
					updateRecipe.ItemIdentifier = posid;
					updateRecipe.UseQuantity = useQuantity;
				}
				else
				{
					updateRecipe = new Recipe(this.ContainingOrderProcess, this);
					updateRecipe.ItemIdentifier = posid;
					updateRecipe.UseQuantity = useQuantity;
					if (itemRecipeId != null)
					{
						updateRecipe.IntId = itemRecipeId.Value;
					}
					Recipies.Add(key, updateRecipe);
				}
			}
			else
			{
				//parent version of this exists! more complex now, if setting matches parent make sure local is removed.
				//if settings don't match create/update the local
				if (parentRecipe.UseQuantity.GetValueOrDefault(-1) == useQuantity.GetValueOrDefault(-1))
				{
					//values match! so remove local if it exists
					if (Recipies.ContainsKey(key))
					{
						updateRecipe = Recipies[key];
						this.ContainingOrderProcess.DeleteObject(updateRecipe);
						Recipies.Remove(key);
					}
					else if (itemRecipeId != null)
					{
						updateRecipe = new Recipe(this.ContainingOrderProcess, this);
						updateRecipe.ItemIdentifier = posid;
						updateRecipe.IntId = itemRecipeId.Value;
						this.ContainingOrderProcess.DeleteObject(updateRecipe);
					}
				}
				else
				{
					//values don't match! either update the local or create it
					if (Recipies.ContainsKey(key))
					{
						updateRecipe = Recipies[key];
						updateRecipe.ItemIdentifier = posid;
						updateRecipe.UseQuantity = useQuantity;
					}
					else
					{
						updateRecipe = new Recipe(this.ContainingOrderProcess, this);
						updateRecipe.ItemIdentifier = posid;
						updateRecipe.UseQuantity = useQuantity;
						if (itemRecipeId != null)
						{
							updateRecipe.IntId = itemRecipeId.Value;
						}
						this.Recipies.Add(key, updateRecipe);
					}
				}
			}
		}

		public bool RemoveRecipe(string posid)
		{
			if (Recipies.ContainsKey(posid))
			{
				ContainingOrderProcess.DeleteObject(Recipies[posid]);
				Recipies.Remove(posid);
				return true;
			}

			return false;
		}

        #endregion

        #region AutoModifiers
        public List<AutoModifier> GetAutoModifiers()
        {
            List<AutoModifier> lstAutoModifiers = new List<AutoModifier>();
            string val = GetValueForAttribute("AutoModifiers");
            if (!string.IsNullOrEmpty(val))
            {
                string[] vals = val.Split('|');
                foreach (string autoModifierPOSId in vals)
                {
                    Item autoModifierItem = this.ContainingOrderProcess.Items.FindItemRecursive(autoModifierPOSId);
                    if (autoModifierItem != null && autoModifierItem.Texts.ContainsKey(Text.TextType.ButtonText) && autoModifierItem.Texts[Text.TextType.ButtonText].ContainsKey("English"))
                    {
                        AutoModifier newAutoModifier = new AutoModifier();
                        newAutoModifier.Name = autoModifierItem.Texts[Text.TextType.ButtonText]["English"].ItemText;
                        newAutoModifier.POSId = autoModifierPOSId;
                        lstAutoModifiers.Add(newAutoModifier);
                    }
                }
            }
            return lstAutoModifiers;
        }
        public bool AddAutoModifier (string posId)
        {
            if (GetValueForAttribute("AutoModifiers") != null)
            {
                string[] automodifiers = GetValueForAttribute("AutoModifiers").Split('|');
                foreach (string automodifier in automodifiers)
                {
                    if (automodifier.Equals(posId, StringComparison.OrdinalIgnoreCase))
                    {

                        return false;
                    }
                }
            }

            StringBuilder sbAutoModifiers = new StringBuilder(GetValueForAttribute("AutoModifiers"));
            if (sbAutoModifiers.Length > 0)
            {
                sbAutoModifiers.Append("|");
            }

            sbAutoModifiers.Append(posId);

            UpdateAttribute("AutoModifiers", sbAutoModifiers.ToString());
            return true;
        }
        public bool RemoveAutoModifier(string posId)
        {
            string val = GetValueForAttribute("AutoModifiers");

            if (!string.IsNullOrEmpty(val))
            {
                string[] values = val.Split('|');

                System.Text.StringBuilder sb = new System.Text.StringBuilder();

                for (int i = 0; i < values.Length; i++)
                {
                    if (!values[i].Equals(posId))
                    {
                        if (sb.Length > 0)
                        {
                            sb.Append("|");
                        }
                        sb.Append(values[i]);
                    }
                }

                UpdateAttribute("AutoModifiers", sb.ToString());
                return true;
            }
            return false;
        }

        #endregion


        #region Upsell Helper Methods

        public Upsell GetUpsellByPosid(string posid)
		{

			foreach (Upsell upsell in GetUpsells().Values)
			{
				if (upsell.ItemIdentifier == posid)
				{
					return upsell;
				}
			}

			return null;
		}

		public SortedDictionary<string, Upsell> GetUpsells(bool localOnly = false)
		{
			if (localOnly)
			{
				return this.Upsells;
			}

			//this always returns a "copy" of the attributes if there is a parent order process, if no parent then easy and return the actual
			SortedDictionary<string, Upsell> parentList = null;

			if (Parent != null)
			{
				//return base stuff
				parentList = Parent.GetUpsells();
			}

			if (parentList != null && parentList.Count > 0)
			{
				//merge parent list with own list
				SortedDictionary<string, Upsell> newList = new SortedDictionary<string, Upsell>();

				foreach (Upsell upsell in this.Upsells.Values)
				{
					//always add local versions...
					newList.Add(upsell.ItemIdentifier, upsell);
				}

				//now find parent only ones
				foreach (Upsell upsell in parentList.Values)
				{

					if (!newList.ContainsKey(upsell.ItemIdentifier))
					{
						//not already added from prior loop so add it now because no local override
						newList.Add(upsell.ItemIdentifier, upsell);
					}
				}

				return newList;

			}
			else
			{
				//return own list since no parent list
				return Upsells;
			}
		}


		public void UpdateUpsell(string posid, int? upsellId)
		{
			if (string.IsNullOrEmpty(posid))
			{
				return;
			}

			Upsell parentUpsell = null;
			Upsell updateUpsell = null;
			string key = posid;

			//look to see if the attribute already exists from a parent
			if (Parent != null)
			{
				parentUpsell = Parent.GetUpsellByPosid(posid);
			}

			if (parentUpsell == null)
			{
				//no parent, just do whatever needs to be done with it
				if (!Upsells.ContainsKey(key))
				{
					updateUpsell = new Upsell(this.ContainingOrderProcess, this);
					updateUpsell.ItemIdentifier = posid;
					if (upsellId != null)
					{
						updateUpsell.IntId = upsellId.Value;
					}
					Upsells.Add(key, updateUpsell);
				}
			}
			else
			{
				//parent exists, remove local if it exists
				if (Upsells.ContainsKey(key))
				{
					updateUpsell = Upsells[key];
					this.ContainingOrderProcess.DeleteObject(updateUpsell);
					Upsells.Remove(key);
				}
				else if (upsellId != null)
				{
					updateUpsell = new Upsell(this.ContainingOrderProcess, this);
					updateUpsell.ItemIdentifier = posid;
					updateUpsell.IntId = upsellId.Value;
					this.ContainingOrderProcess.DeleteObject(updateUpsell);
				}
			}
		}

		public bool RemoveUpsell(string posid)
		{
			if (Upsells.ContainsKey(posid))
			{
				ContainingOrderProcess.DeleteObject(Upsells[posid]);
				Upsells.Remove(posid);
				return true;
			}

			return false;
		}

		#endregion

		#region Suggested Modifiers Helper Methods

		public SuggestedModifier GetSuggestedModByPosid(string posid)
		{

			foreach (SuggestedModifier suggestedMod in GetSuggestedMods().Values)
			{
				if (suggestedMod.ItemIdentifier == posid)
				{
					return suggestedMod;
				}
			}

			return null;
		}

		public SortedDictionary<string, SuggestedModifier> GetSuggestedMods(bool localOnly = false)
		{
			if (localOnly)
			{
				return this.SuggestedModifiers;
			}

			//this always returns a "copy" of the attributes if there is a parent order process, if no parent then easy and return the actual
			SortedDictionary<string, SuggestedModifier> parentList = null;

			if (Parent != null)
			{
				//return base stuff
				parentList = Parent.GetSuggestedMods();
			}

			if (parentList != null && parentList.Count > 0)
			{
				//merge parent list with own list
				SortedDictionary<string, SuggestedModifier> newList = new SortedDictionary<string, SuggestedModifier>();

				foreach (SuggestedModifier suggestedMod in this.SuggestedModifiers.Values)
				{
					//always add local versions...
					newList.Add(suggestedMod.ItemIdentifier, suggestedMod);
				}

				//now find parent only ones
				foreach (SuggestedModifier suggestedMod in parentList.Values)
				{

					if (!newList.ContainsKey(suggestedMod.ItemIdentifier))
					{
						//not already added from prior loop so add it now because no local override
						newList.Add(suggestedMod.ItemIdentifier, suggestedMod);
					}
				}

				return newList;

			}
			else
			{
				//return own list since no parent list
				return SuggestedModifiers;
			}
		}


		public void UpdateSuggestedMod(string posid, int? suggestedModId)
		{
			if (string.IsNullOrEmpty(posid))
			{
				return;
			}

			SuggestedModifier parentSuggestedMod = null;
			SuggestedModifier updateSuggestedMod = null;
			string key = posid;

			//look to see if the attribute already exists from a parent
			if (Parent != null)
			{
				parentSuggestedMod = Parent.GetSuggestedModByPosid(posid);
			}

			if (parentSuggestedMod == null)
			{
				//no parent, just do whatever needs to be done with it
				if (!SuggestedModifiers.ContainsKey(key))
				{
					updateSuggestedMod = new SuggestedModifier(this.ContainingOrderProcess, this);
					updateSuggestedMod.ItemIdentifier = posid;
					if (suggestedModId != null)
					{
						updateSuggestedMod.IntId = suggestedModId.Value;
					}
					SuggestedModifiers.Add(key, updateSuggestedMod);
				}
			}
			else
			{
				//parent exists, remove local if it exists
				if (SuggestedModifiers.ContainsKey(key))
				{
					updateSuggestedMod = SuggestedModifiers[key];
					this.ContainingOrderProcess.DeleteObject(updateSuggestedMod);
					SuggestedModifiers.Remove(key);
				}
				else if (suggestedModId != null)
				{
					updateSuggestedMod = new SuggestedModifier(this.ContainingOrderProcess, this);
					updateSuggestedMod.ItemIdentifier = posid;
					updateSuggestedMod.IntId = suggestedModId.Value;
					this.ContainingOrderProcess.DeleteObject(updateSuggestedMod);
				}
			}
		}

		public bool RemoveSuggestedMod(string posid)
		{
			if (SuggestedModifiers.ContainsKey(posid))
			{
				ContainingOrderProcess.DeleteObject(SuggestedModifiers[posid]);
				SuggestedModifiers.Remove(posid);
				return true;
			}

			return false;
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
        /// Returns List of Objects that are the differences between the param entered and this.
        /// </summary>
        /// <param name="item">Local Item</param>
        public List<ThisVsParentDifferences> ParentDifferences()
        {
            Item itemParent = this?.ContainingOrderProcess?.ParentOrderProcess?.Items?.FindItemRecursive(this.Identifier);
            //Build Return List
            

            List<ThisVsParentDifferences> diffList = new List<ThisVsParentDifferences>();
            if (itemParent == null) return diffList;

            //Build XML
            StringBuilder sbThis = new StringBuilder();
            StringBuilder sbParent = new StringBuilder();

            XmlWriter writerThis = XmlWriter.Create(sbThis);
            XmlWriter writerParent = XmlWriter.Create(sbParent);

            this.Serialize(writerThis);
            itemParent.Serialize(writerParent);

            writerThis.Flush();
            writerParent.Flush();

            writerThis.Close();
            writerParent.Close();

            //Finish Building XML This must be done this way to handle custom seralization.
            //Create Documents to convert to datatables.
            XmlDocument thisDoc = new XmlDocument();
            thisDoc.LoadXml(sbThis.ToString());
            XmlDocument parentDoc = new XmlDocument();
            parentDoc.LoadXml(sbParent.ToString());

            //Convert Documents to Readers
            XmlNodeReader thisXmlReader = new XmlNodeReader(thisDoc);
            XmlNodeReader parentXmlReader = new XmlNodeReader(parentDoc);

            //Convert Readers To Dataset
            DataSet thisDataset = new DataSet();            
            thisDataset.ReadXml(thisXmlReader);

            DataSet parentDataset = new DataSet();            
            parentDataset.ReadXml(parentXmlReader);

            foreach (DataTable table in parentDataset.Tables.Cast<DataTable>()
                .Where(table => thisDataset.Tables[table.TableName] == null))
            {
                thisDataset.Tables.Add(parentDataset.Tables[table.TableName].Clone());
                thisDataset.Tables[table.TableName].Rows.Add();
            }

            foreach (DataTable table in thisDataset.Tables.Cast<DataTable>()
                .Where(table => parentDataset.Tables[table.TableName] == null))
            {
                parentDataset.Tables.Add(thisDataset.Tables[table.TableName].Clone());
                parentDataset.Tables[table.TableName].Rows.Add();
            }

            //Loop Through Each Dataset
            for (int t = 0; t < thisDataset.Tables.Count; t++)
            {
                string tableName = thisDataset.Tables[t].TableName.ToString();
                DataTable parentDataTable = null;
                if (parentDataset.Tables.Contains(tableName))
                {
                    parentDataTable = parentDataset.Tables[tableName];
                }
                switch (tableName)
                {
                    case "ITEM":
                    case "DETAIL":
                    case "BUTTONTEXT":
                    case "POSTEXT":
                    case "RECEIPTTEXT":
                    case "KITCHENTEXT":
                    case "DESCRIPTION":
                    case "MENUBOARDDESCRIPTION":
                    case "MENUBOARDTEXT":
                    case "TEXT":
                        //This will work for any table format that is identical. The above tables are identical. 
                        IdenticalTableDifferences(thisDataset.Tables[t], parentDataTable, diffList);
                        break;
                    default:
                        TableDifferences(thisDataset.Tables[t], parentDataTable, diffList, thisDataset);
                        break;
                }
            }
            //Return the list
            //The lookup only field has 2 attributes with different names: LookUpOnly and IsLookupOnly.  Only need to display one of them
            return diffList.ToList();
        }

        private void TableDifferences(DataTable thisDataTable, DataTable parentDataTable, List<ThisVsParentDifferences> diffList, DataSet thisDataSet)
        {
            string tableName = thisDataTable.TableName.ToString();

            foreach (DataRow thisRow in thisDataTable.Rows)
            {
                string keyName = string.Empty;
                string rowName = string.Empty;
                bool change = false; 

                if (thisRow.Table.Columns.Contains("name"))
                {
                    rowName = thisRow.Field<string>("name");
                    keyName = "name";
                }
                if (string.IsNullOrWhiteSpace(rowName))
                {
                    if (thisRow.Table.Columns.Contains("posid"))
                    {
                        rowName = thisRow.Field<string>("posid");
                        keyName = "posid";
                    }                    
                }
                if (string.IsNullOrWhiteSpace(rowName))
                {
                    if (thisRow.Table.Columns.Contains("languageid"))
                    {
                        rowName = thisRow.Field<string>("languageid");
                        keyName = "languageid";
                    }
                }
                if (string.IsNullOrWhiteSpace(rowName))
                {
                    if (thisRow.Table.Columns.Contains("classid"))
                    {
                        rowName = thisRow.Field<string>("classid");
                        keyName = "classid";
                    }
                }
                string thisValue = string.Empty;
                string parentValue = string.Empty;
                DataRow parentData = parentDataTable.AsEnumerable().Where(r => r.Field<string>(keyName) == rowName).FirstOrDefault();
                if(parentData != null)
                {
                    for (int c = 0; c < thisRow.Table.Columns.Count; c++)
                    {
                        if(thisRow.Table.Columns[c].ColumnName == "PRICELEVEL_Id")
                        {
                            continue;
                        }
                        thisValue = thisRow[c].ToString();
                        if (thisDataTable.Columns.Contains("PRICELEVEL_id"))
                        {
                            int col = c - 1;
                            parentValue = parentData[col].ToString();
                        }
                        else
                        {
                            parentValue = parentData[c].ToString(); 
                        }
                        
                        if(thisValue != parentValue)
                        {
                            change = true;
                            break;
                        }
                    }
                }
                else
                {
                    if (thisRow.Table.Columns.Contains("value"))
                    {
                        thisValue = thisRow["value"].ToString();
                    }
                    else if(thisRow.Table.Columns.Contains("buttontext"))
                    {
                        thisValue = thisRow["buttontext"].ToString();
                    }
                    else if (thisRow.Table.Columns.Contains("posid"))
                    {
                        thisValue = thisRow["posid"].ToString();
                    }
                    else if (thisRow.Table.Columns.Contains("classid"))
                    {
                        thisValue = thisRow["classid"].ToString();
                    }
                    if (!string.IsNullOrWhiteSpace(thisValue))
                    {
                        change = true;
                    }                    
                }

                if (change)
                {
                    bool nutritionInfo = false;
                    if (thisRow.Table.Columns.Contains("ni"))
                    {
                        string nutInfo = thisRow["ni"].ToString();
                        if(!string.IsNullOrWhiteSpace(nutInfo) && !string.IsNullOrWhiteSpace(nutInfo))
                        {
                            nutritionInfo = true;
                        }
                    }

                    string languageId = string.Empty;
                    if (thisRow.Table.Columns.Contains("languageid"))
                    {
                        languageId = thisRow.Field<string>("languageid");
                    }
                    

                    string friendlyName = ItemFriendlyNames.GetItemFriendlyName(rowName, tableName);
                    string tabName = ItemFriendlyNames.GetTabName(tableName, thisValue, friendlyName, nutritionInfo);

                    if(tableName == "PRICETEXT")
                    {
                        DataTable thisPriceLeveL = thisDataSet.Tables["PRICELEVEL"];
                        string priceLevelId = thisRow["PRICELEVEL_id"].ToString();
                        for (int r = 0; r < thisPriceLeveL.Rows.Count; r++)
                        {
                            if(thisPriceLeveL.Rows[r]["PRICELEVEL_id"].ToString() == priceLevelId)
                            {
                                rowName = thisPriceLeveL.Rows[r]["name"].ToString();
                            }
                        }
                        //string priceLevelName = thisDataTable.Rows
                    }

                    string parentHiddenValue = string.Empty;
                    string thisHiddenValue = string.Empty;

                    if(tableName == "INVENTORY")
                    {
                        rowName = "Inventory Class";
                        parentHiddenValue = parentValue;
                        thisHiddenValue = thisValue;

                        Locations location = new Locations(this.ContainingOrderProcess.LocationIdentifier.ToString(), this.ContainingOrderProcess.CurrentCompany.CompanyId);

                        if (!string.IsNullOrWhiteSpace(thisValue))
                        {
                            InventoryClass thisInventoryClass = new InventoryClass(new Guid(thisValue), location);
                            thisValue = thisInventoryClass.Name;
                        }
                        else
                        {
                            thisValue = "";
                        }

                        if (!string.IsNullOrWhiteSpace(parentValue))
                        {
                            InventoryClass parentInventoryClass = new InventoryClass(new Guid(parentValue), location);
                            parentValue = parentInventoryClass.Name;
                        }
                        else
                        {
                            parentValue = "";
                        }
                    }

                    ThisVsParentDifferences differ = new ThisVsParentDifferences
                    {
                        TableName = tableName,
                        TabName = tabName,
                        ColumnName = tableName,
                        FieldFriendlyName = rowName,
                        ThisValue = thisValue,
                        ParentValue = parentValue,
                        Visible = (friendlyName != string.Empty).ToString(),
                        RowCanBeDeleted = (tabName != string.Empty).ToString(), 
                        LanguageId = languageId, 
                        ParentHiddenValue = parentHiddenValue,
                        ThisHiddenValue = thisHiddenValue
                    };
                    diffList.Add(differ);
                }
            } 
        }

        private void IdenticalTableDifferences(DataTable thisDataTable, DataTable parentDataTable, List<ThisVsParentDifferences> diffList)
        {
            for (int r = 0; r < parentDataTable.Rows.Count; r++)
            {
                //loop through each column in the current rows
                for (int c = 0; c < parentDataTable.Columns.Count; c++)
                {
                    //Pull the values
                    string tableName = parentDataTable.TableName;
                    string colName = parentDataTable.Columns[c].ColumnName;
                    string parentValue = parentDataTable.Rows[r][c].ToString();
                    string thisValue = thisDataTable.Rows.Count < r + 1 || thisDataTable.Columns.Count < c + 1 ? string.Empty : thisDataTable.Rows[r][c].ToString();

                    //Compare the values
                    bool match = thisValue == parentValue;
                    //if they don't match add it to the thisvsparamdifference list.

                    if (!match)
                    {
                        string friendlyName = ItemFriendlyNames.GetItemFriendlyName(colName, tableName);
                        string tabName = ItemFriendlyNames.GetTabName(tableName, parentValue, colName, false, friendlyName);

                        string languageId = string.Empty;
                        if (thisDataTable.Rows[r].Table.Columns.Contains("languageid"))
                        {
                            languageId = thisDataTable.Rows[r].Field<string>("languageid");
                        }

                        string parenthiddenValue = string.Empty;
                        string thisHiddenValue = string.Empty;

                        if(friendlyName == "Category" || friendlyName == "Sub Category")
                        {
                            parenthiddenValue = parentValue;
                            thisHiddenValue = thisValue;

                            if (!string.IsNullOrWhiteSpace(thisValue))
                            {
                                ItemClass thisItemClass = new ItemClass(new Guid(thisValue), this.ContainingOrderProcess.CurrentCompany.CompanyId, this.ContainingOrderProcess.LocationIdentifier.ToString());
                                thisValue = thisItemClass.Name;
                            }
                            else
                            {
                                thisValue = "";
                            }

                            if (!string.IsNullOrWhiteSpace(parentValue))
                            {
                                ItemClass parentItemClass = new ItemClass(new Guid(parentValue), this.ContainingOrderProcess.CurrentCompany.CompanyId, this.ContainingOrderProcess.LocationIdentifier.ToString());
                                parentValue = parentItemClass.Name;
                            }
                            else
                            {
                                parentValue = "";
                            }     

                            if(friendlyName == "Sub Category" && this.ParentItemClassId == Guid.Empty)
                            {
                                friendlyName = "Category";
                            }
                            
                        }

                        ThisVsParentDifferences differ = new ThisVsParentDifferences
                        {
                            TableName = tableName,
                            TabName = tabName,
                            ColumnName = colName,
                            FieldFriendlyName = friendlyName,
                            ThisValue = thisValue,
                            ParentValue = parentValue,
                            Visible = (friendlyName != string.Empty).ToString(),
                            RowCanBeDeleted = (tabName != string.Empty).ToString(), 
                            LanguageId = languageId,
                            ThisHiddenValue = thisHiddenValue,
                            ParentHiddenValue = parenthiddenValue
                        };
                        if (tableName == "ITEM" && colName == "lookuponly") continue;
                        diffList.Add(differ);
                    }
                }
            }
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
			foreach (Recipe recipe in Recipies.Values)
			{
				ContainingOrderProcess.DeleteObject(recipe);
			}
			Recipies.Clear();
			foreach (Attribute att in Attributes.Values)
			{
				ContainingOrderProcess.DeleteObject(att);
			}
			Attributes.Clear();

			foreach (Upsell upsell in Upsells.Values)
			{
				ContainingOrderProcess.DeleteObject(upsell);
			}
			Upsells.Clear();

			foreach (SuggestedModifier suggestedMod in SuggestedModifiers.Values)
			{
				ContainingOrderProcess.DeleteObject(suggestedMod);
			}
			SuggestedModifiers.Clear();

			// Copy all values from the source item (except IDs).
			Item.CopyFrom(item, this);
		}

		/// <summary>
		/// Write this item and all child elements to an xml writer.
		/// </summary>
		/// <param name="writer">The writer stream to write to.</param>
		public void Serialize(XmlWriter writer)
		{
            bool isDeliLocation = IsDeli(ContainingOrderProcess.CurrentCompany.CompanyId);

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

			if (Media.ContainsKey(NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.MenuBoardImage))
			{
				writer.WriteAttributeString("menuboardimage", Media[NEXTEP.Gateway.OrderProcess.Item.Media.MediaType.MenuBoardImage].FileName);
			}
			else
			{
				writer.WriteAttributeString("menuboardimage", "empty.swf");
			}

			writer.WriteAttributeString("discountflag", (IsDiscount ?? false).ToString().ToLower());

			writer.WriteEndElement();//end DETAIL

			writer.WriteStartElement("TEXT");
            foreach(Text.TextType textType in Enum.GetValues(typeof(Text.TextType)))
            {
                AddTextNode(writer, Texts, textType);
            }
			writer.WriteEndElement();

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
			foreach (Recipe recipe in GetRecipes().Values)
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
                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "unable to serialize recipe item. Item does not exist for recipe: " + recipe.ToString());
				}
			}

			Item upsellItem = null;
			foreach (Upsell upsell in GetUpsells().Values)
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
                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "unable to serialize upsell item. Item does not exist for upsell: " + upsell.ToString());
				}
			}

			Item suggestedModItem = null;
			foreach (SuggestedModifier suggestedMod in GetSuggestedMods().Values)
			{
				suggestedModItem = ContainingOrderProcess.Items.FindItemRecursive(suggestedMod.ItemIdentifier);
				if (suggestedModItem != null)
				{
					writer.WriteStartElement("SUGGESTED");
					writer.WriteAttributeString("posid", suggestedModItem.POSId);
					writer.WriteAttributeString("identifier", suggestedModItem.Identifier);
					writer.WriteEndElement();//end SUGGESTED
				}
				else
				{
                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "unable to serialize suggested mod item. Item does not exist for upsell: " + suggestedMod.ToString());
				}
			}

			foreach (Attribute att in GetAttributes().Values)
			{
				bool addAtt = true;

				if(!isDeliLocation && att.Name == "New")
				{
					addAtt = false;
				}

				if(!isDeliLocation && att.Name == "Sale")
				{
					addAtt = false;
				}

				if (addAtt)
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

        private bool IsDeli(string companyId)
        {
            Modules.DataBaseType dbType = NEXTEP.Gateway.Common.API.Modules.GetDataBaseType(companyId);
            if (dbType == Modules.DataBaseType.Deli)
            {
                return true;
            }
            return false;
        }

        public void AddTextNode(XmlWriter writer, SortedDictionary<Text.TextType, SortedDictionary<string, Text>> itemTexts, Text.TextType textType)
        {
            if (itemTexts.ContainsKey(textType))
            {
                WriteTextElement(writer, itemTexts, textType, textType, false);
            }
            else if(!itemTexts.ContainsKey(textType) && itemTexts.ContainsKey(Text.TextType.ButtonText))
            {
                WriteTextElement(writer, itemTexts, Text.TextType.ButtonText, textType, true);
            }
        }
        private void WriteTextElement(XmlWriter writer, SortedDictionary<Text.TextType, SortedDictionary<string, Text>> itemTexts, Text.TextType textType, Text.TextType origTextType, bool hasEmptyValue)
        {
            string attrName = Text.TextTypeAttrName[(int)origTextType];
            string elementName = Enum.GetName(typeof(Text.TextType), origTextType).ToUpper();

            foreach (KeyValuePair<string, Text> text in itemTexts[textType])
            {
                WriteTextElementXml(writer, hasEmptyValue, attrName, elementName, text);
            }
        }
        private void WriteTextElementXml(XmlWriter writer, bool hasEmptyValue, string attrName, string elementName, KeyValuePair<string, Text> text)
        {
            writer.WriteStartElement(elementName);
            writer.WriteAttributeString("languageid", text.Value.LanguageId);
            if (!hasEmptyValue)
                writer.WriteAttributeString(attrName, text.Value.ItemText);
            else
                writer.WriteAttributeString(attrName, string.Empty);
            writer.WriteEndElement();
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
                newItem.LoadNonSaveRecord(Identifier, null);
            }

            // Add the new item to the saved copies collection.
            if (!newOrderProces.Items.ContainsKey(newItem.Identifier))
			{
				newOrderProces.Items.Add(newItem.Identifier, newItem);
			}

			return newItem;
		}

		public static void CopyFrom(Item sourceItem, Item destItem, bool copyParent, bool copyUpcs)
		{
            
			if(copyParent)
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

			foreach(Price price in sourceItem.Prices.Values)
			{
				Price newPrice = new Price(destItem.ContainingOrderProcess)
				{
					Name = price.Name,
					ParentItem = destItem,
					ItemPrice = price.ItemPrice,
					Image = price.Image,
					Text = price.Text,
					IsUpsell = price.IsUpsell,
					UseQuantity = price.UseQuantity
				};
				destItem.Prices.Add(newPrice.Name, newPrice);
			}

			foreach(UDF udf in sourceItem.UDFs.Values)
			{
				UDF newUdf = new UDF(destItem.ContainingOrderProcess)
				{
					Number = udf.Number,
					ParentItem = destItem,
					Name = udf.Name,
					Value = udf.Value
				};
				destItem.UDFs.Add(newUdf.Number, newUdf);
			}

			foreach(UOM uom in sourceItem.UOMs)
			{
				UOM newUom = new UOM(destItem.ContainingOrderProcess)
				{
					Type = uom.Type,
					ParentItem = destItem
				};
				destItem.UOMs.Add(newUom);
			}

			foreach(Media media in sourceItem.Media.Values)
			{
				Media newMedia = new Media(destItem.ContainingOrderProcess)
				{
					Type = media.Type,
					ParentItem = destItem,
					FileName = media.FileName,
					Path = media.Path
				};
				destItem.Media.Add(newMedia.Type, newMedia);
			}

			foreach(SortedDictionary<string, Text> textLang in sourceItem.Texts.Values)
			{
				SortedDictionary<string, Text> newTextLang = new SortedDictionary<string, Text>();

				foreach(Text text in textLang.Values)
				{
					if (!destItem.Texts.ContainsKey(text.Type))
					{
						destItem.Texts.Add(text.Type, newTextLang);
					}

					Text newText = new Text(destItem.ContainingOrderProcess)
					{
						LanguageId = text.LanguageId,
						Type = text.Type,
						ParentItem = destItem,
						ItemText = text.ItemText
					};
					destItem.Texts[text.Type].Add(newText.LanguageId, newText);
				}
			}

			foreach(Recipe recipe in sourceItem.Recipies.Values)
			{
				destItem.UpdateRecipe(recipe.ItemIdentifier, recipe.UseQuantity, null);
			}

			foreach(Upsell upsell in sourceItem.Upsells.Values)
			{
				destItem.UpdateUpsell(upsell.ItemIdentifier, null);
			}

			foreach(SuggestedModifier suggestedMod in sourceItem.SuggestedModifiers.Values)
			{
				destItem.UpdateSuggestedMod(suggestedMod.ItemIdentifier, null);
			}

			if(copyUpcs)
			{
				foreach(Attribute atr in sourceItem.Attributes.Values)
				{
					destItem.UpdateAttribute(atr.Name, atr.Value, atr.NutritionalInfoId);
				}
			}
			else
			{
				foreach(Attribute atr in sourceItem.Attributes.Values.Where(atr => !atr.Name.Equals("upc", StringComparison.OrdinalIgnoreCase)))
				{
					destItem.UpdateAttribute(atr.Name, atr.Value, atr.NutritionalInfoId);
				}
			}

		}

		public static void CopyFrom(Item sourceItem, Item destItem)
		{
			CopyFrom(sourceItem, destItem, true, true);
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

			foreach(Recipe recipe in this.GetRecipes().Values)
			{
				Item recipeItem = recipe.RecipeItem;
				if (recipeItem != null)
				{
					string posId = recipeItem.POSId;
					string identifier = recipeItem.Identifier;
					string name = recipeItem.Texts[Text.TextType.ButtonText]["English"].ItemText;
					string itemId = recipeItem.ID.ToString();
					string usequantity = (recipe.UseQuantity ?? 0.00m).ToString("########.00");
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

			foreach (Recipe recipe in GetRecipes().Values)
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
		public DataTable GetUpsellDataTable()
		{
			DataTable dt = new DataTable("Items");
			dt.Columns.Add("PosId", System.Type.GetType("System.String"));
			dt.Columns.Add("Identifier", System.Type.GetType("System.String"));
			dt.Columns.Add("Name", System.Type.GetType("System.String"));
			dt.Columns.Add("ItemId", System.Type.GetType("System.String"));


			foreach(Upsell upsell in GetUpsells().Values)
			{
				if (upsell.UpsellItem != null)
				{
					string posId = upsell.UpsellItem.POSId;
					string identifier = upsell.UpsellItem.Identifier;
					string name = upsell.UpsellItem.Texts[Text.TextType.ButtonText]["English"].ItemText;
					string itemId = upsell.UpsellItem.ID.ToString();
					dt.Rows.Add(posId, identifier, name, itemId);
				}
			}

			return dt;
		}

		public DataTable GetSuggestedModsDataTable()
		{
			DataTable dt = new DataTable("Items");
			dt.Columns.Add("PosId", System.Type.GetType("System.String"));
			dt.Columns.Add("Identifier", System.Type.GetType("System.String"));
			dt.Columns.Add("Name", System.Type.GetType("System.String"));
			dt.Columns.Add("ItemId", System.Type.GetType("System.String"));


			foreach (SuggestedModifier suggestedMod in GetSuggestedMods().Values)
			{
				if (suggestedMod.SuggestedModifierItem != null)
				{
					string posId = suggestedMod.SuggestedModifierItem.POSId;
					string identifier = suggestedMod.SuggestedModifierItem.Identifier;
					string name = suggestedMod.SuggestedModifierItem.Texts[Text.TextType.ButtonText]["English"].ItemText;
					string itemId = suggestedMod.SuggestedModifierItem.ID.ToString();
					dt.Rows.Add(posId, identifier, name, itemId);
				}
			}

			return dt;
		}

		/// <summary>
		/// returns a datatable with all attributes for this item
		/// </summary>
		public DataTable GetAttributesDataTable(bool returnReserved)
		{
			DataTable dt = new DataTable("Items");
			dt.Columns.Add("Name", System.Type.GetType("System.String"));
			dt.Columns.Add("Value", System.Type.GetType("System.String"));

			foreach (Attribute att in GetAttributes().Values)
			{
				string name = att.Name;
				string compareName = att.Name.ToLower();
				string value = att.Value;

				if (compareName == "upc"
					|| compareName.StartsWith("imageoverlay", StringComparison.OrdinalIgnoreCase)
					|| compareName == "new"
					|| compareName == "sale"
					|| compareName == "less item"
					|| compareName == "more item"
					|| compareName == "none item"
                    || compareName == "extra item"
                    || compareName == "no item"
					|| compareName == "tax exempt"
					|| compareName == "unitqty"
					|| compareName == "catax"
                    )
                {
					if (returnReserved)
					{
						dt.Rows.Add(name, value);
					}
				}
				else if (att.NutritionalInfoId == null || (att.NutritionalInfoId != null && returnReserved))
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
                        throw new Exception(string.Format("Invalid Boolean: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Integer: {0} - {1}", attributeName, attributeValue));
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
                        _isUnit = tempBool;
					}
					else
					{
                        throw new Exception(string.Format("Invalid Boolean: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Boolean: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Integer: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Boolean: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Boolean: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Boolean: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Boolean: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Boolean: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Guid: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Guid: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Guid: {0} - {1}", attributeName, attributeValue));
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
                        throw new Exception(string.Format("Invalid Boolean: {0} - {1}", attributeName, attributeValue));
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


		internal override string UpdateProcedure => "OrderProcess_UpdateItem";

		internal override string InsertProcedure => "OrderProcess_CreateItem";

		internal override string DeleteProcedure => "OrderProcess_DeleteItem";

		internal override string IdColumnName => "ItemIntId";

		internal override bool AppendInsertAndUpdateParameters(SqlCommand cmd, Guid primaryTableId)
		{
			SqlParameter param = cmd.Parameters.Add("@ParentItemIntId", SqlDbType.Int);

			if (Parent != null)
			{
				param.Value = Parent.IntId;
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

			param = cmd.Parameters.Add("@Save_OriginalItemIntId", SqlDbType.Int);
			if (_save_originalItemIntId != null)
			{
				param.Value = _save_originalItemIntId.Value;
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

			_save_originalItemIntId = SQLUtility.ReadInt(dr, "Save_OriginalItemIntId");

			if (_save_originalItemIntId  != null)
			{
				LoadNonSaveRecord(null, _save_originalItemIntId.Value);
			}

			if (Parent != null)
			{
				Parent.IsOverridden = true;
			}
		}

		/// <summary>
		/// Finds the original item object that this saved copy item is overriding
		/// </summary>
		/// <param name="nonSavedItemId"></param>
		private void LoadNonSaveRecord(string identifier, int? id)
		{
			OrderProcess op = base.ContainingOrderProcess;
			if (op.NonSavedCopyOrderProcess != null)
			{
                if(id != null)
                {
                    _save_OriginalItem = op.NonSavedCopyOrderProcess.Items.FindItemRecursive(id.Value);
                }
                else
                {
                    _save_OriginalItem = op.NonSavedCopyOrderProcess.Items.FindItemRecursive(identifier);
                }


				if(_save_OriginalItem != null)
				{
					_save_OriginalItem.IsOverridden = true;
					_save_originalItemIntId = _save_OriginalItem.IntId;
				}
			}
		}

		public override string ToString()
		{
			return $"{base.ToString()}, Identifier: {Identifier}";
		}

        public class ThisVsParentDifferences{
            public string TableName { get; set; }
            public string ColumnName { get; set; }
            public string FieldFriendlyName { get; set; }
            public string ParentValue { get; set; }
            public string ThisValue { get; set; }
            public string Visible { get; set; }
            public string RowCanBeDeleted { get; set; }
            public string TabName { get; set; }
            public string LanguageId { get; set; }
            public string ParentHiddenValue { get; set; }
            public string ThisHiddenValue { get; set; }
        }

        public bool DifferencesExist()
        {
            bool differencesExist = false;

            if (this.ContainingOrderProcess.ParentOrderProcess != null)
            {
                //there are differences if there exsits a parent for this item and this item has changes from the parent.
                if (this.IsSuppressed)
                {
                    differencesExist = true;
                }
                else
                {
                    Item parentItem =
                        this.ContainingOrderProcess.ParentOrderProcess.Items.FindItemRecursive(this.Identifier);
                    differencesExist = parentItem != null && !(parentItem.Equals(this));
                }
            }
            return differencesExist;
        }
    }
}
