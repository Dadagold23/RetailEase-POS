using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace NEXTEP.Gateway.OrderProcess.Item
{
	public class PriceCollection : System.Collections.Generic.SortedDictionary<string, Price>
	{
		private OrderProcess _orderProcess;

		public PriceCollection(OrderProcess orderProcess)
		{
			_orderProcess = orderProcess;
		}

		public PriceCollection() { }

		/// <summary>
		/// Gets or sets the reference to the order process instance.
		/// </summary>
		protected OrderProcess OrderProcess
		{
			get
			{
				return _orderProcess;
			}
			set
			{
				_orderProcess = value;
			}
		}

		/// <summary>
		/// Removes the item with the given key, if found.
		/// </summary>
		/// <param name="name">The key to search for.</param>
		/// <returns>True if the given key was found.</returns>
		public bool RemovePrice(string name)
		{
			if (ContainsKey(name))
			{
				Price price = this[name];
				if (price.Parent != null)
				{
					price.IsSuppressed = true;
					return false;
				}
				else
				{
					this.Remove(name);
					return true;
				}
			}
			else
			{
				return false;
			}
		}

		/// <summary>
		/// Adds the given Price instance to the colection, if its key was NOT found in the collection. Otherwise it updates the instance with the matching key.
		/// </summary>
		/// <param name="price">The price instance to be added.</param>
		public void AddPrice(Price price)
		{
			if (ContainsKey(price.Name))
			{
				Price oldPrice = this[price.Name];
				oldPrice.ItemPrice = price.ItemPrice;
				oldPrice.IsUpsell = price.IsUpsell;
				oldPrice.Text = price.Text;
				oldPrice.Image = price.Image;
				oldPrice.IsSuppressed = false;
				oldPrice.UseQuantity = price.UseQuantity;
			}
			else
			{
				this.Add(price.Name, price);
			}
		}

		public int GetPriceCount()
		{
			int priceCount = 0;
			foreach (Price searchPrice in Values)
			{
				if (!searchPrice.IsSuppressed && !searchPrice.IsEmpty)
				{
					priceCount++;
				}
			}

			return priceCount;
		}


		/// <summary>
		/// returns a sorted list of price levels. level are sorted on the order they appear in the pricelevels.xml file
		/// </summary>
		/// <returns></returns>
		public List<Price> GetSortedPricesByPriceLevel()
		{
			List<Price> prices = new List<Price>(this.Count);

			if (_orderProcess.PriceLevels != null && _orderProcess.PriceLevels.Count > 0)
			{
				foreach (string priceLevel in _orderProcess.PriceLevels)
				{
					if (ContainsKey(priceLevel) && !this[priceLevel].IsSuppressed && !this[priceLevel].IsEmpty)
					{
						prices.Add(this[priceLevel]);
					}
				}
			}
			else
			{
				//in case price levels aren't set for some reason
				foreach (Price price in this.Values)
				{
					if (!price.IsSuppressed && !price.IsEmpty)
					{
						prices.Add(price);
					}
				}
			}

			if (prices.Count == 0 && this.Count > 0 && this.ContainsKey(string.Empty))
			{
				//if no prices found then use the base price if it exists
				prices.Add(this[string.Empty]);
			}
			return prices;
		}

		/// <summary>
		/// returns the first price found for this item. this is the items 'default' price
		/// </summary>
		public Price GetFirstPrice()
		{
			List<Price> prices = GetSortedPricesByPriceLevel();
			Price price = null;

			if (prices.Count == 0)
			{
				//this would be odd, should not succeed
				if (this.ContainsKey(string.Empty))
				{
					return this[string.Empty];
				}

				price = new Price(_orderProcess);
				price.ItemPrice = 0m;
				price.Name = string.Empty;

				Add(string.Empty, price);
			}
			else
			{
				price = prices[0];
			}

			return price;

		}

    }

	/// <summary>
	/// Describes the item price tied to an item.
	/// </summary>
	public class Price : NEXTEP.Gateway.OrderProcess.BaseObject, IComparable<Price>
	{
		private const string DELIMITER = "|";

		#region Fields

		private decimal? _price;
		private string _name;
		private string _text;
		private string _image;
		private bool? _isUpsell;
		private decimal? _useQuantity;

		#endregion

		public int CompareTo(Price other)
		{
			return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
		}

        public void ClearAllOverrides()
        {
            _price = null;
            _text = null;
            _image = null;
            _isUpsell = null;
            _useQuantity = null;
        }

		public Price(OrderProcess op)
			: base(op)
		{

		}

		public Price() { }

		#region Properties

		internal Price Parent
		{
			get
			{
				if (ParentItem == null || ParentItem.Parent == null || !ParentItem.Parent.Prices.ContainsKey(_name))
				{
					return null;
				}

				if (_parent == null)
				{
					_parent = ParentItem.Parent.Prices[_name];
				}

				return (Price)_parent;
			}
		}

		/// <summary>
		/// Returns true if all values are empty and there is no parent for this record.
		/// </summary>
		public bool IsEmpty
		{
			get
			{
				if (Parent == null && _price == null && _text == null && _isUpsell == null && _image == null && _useQuantity == null)
				{
					return true;
				}

				return Parent != null && Parent.IsSuppressed && _price == null && _text == null && _isUpsell == null && _image == null && _useQuantity == null;
			}
		}

		/// <summary>
		/// Gets or sets the price for this item price.
		/// </summary>
		public decimal? ItemPrice
		{
			get
			{
				if (_price == null && Parent != null)
				{
					return Parent.ItemPrice;
				}
				return _price;
			}
			set
			{
				if (Parent != null && Parent.ItemPrice == value)
				{
					_price = null;
				}
				else
				{
					_price = value;
				}
			}
		}

		/// <summary>
		/// Gets or sets the name for this price item.
		/// </summary>
		public string Name
		{
			get { return _name; }
			set { _name = value; }
		}

		/// <summary>
		/// Gets or sets the string that will be displayed in the screen button.
		/// </summary>
		internal string Text
		{
			get
			{
				if (string.IsNullOrEmpty(_text) && Parent != null)
				{
					_text = null;
					return Parent.Text;
				}
				return _text;
			}
			set
			{
				if (Parent != null && Parent.Text == value)
				{
					_text = null;
				}
				else
				{
					_text = value;
				}

			}
		}

		/// <summary>
		/// Gets or sets the image to be displayed in the touch screeen.
		/// </summary>
		public string Image
		{
			get
			{
				if (string.IsNullOrEmpty(_image) && Parent != null)
				{
					_image = null;
					return Parent.Image;
				}
				return _image;
			}
			set
			{
				if (Parent != null && Parent.Image == value)
				{
					_image = null;
				}
				else
				{
					_image = value;
				}
			}
		}

		/// <summary>
		/// Gets os sets whether this item price refers to an upsell item.
		/// </summary>
		public bool? IsUpsell
		{
			get
			{
				if (_isUpsell == null && Parent != null)
				{
					return Parent.IsUpsell;
				}
				return _isUpsell;
			}
			set
			{
				if (Parent != null && Parent.IsUpsell == value)
				{
					_isUpsell = null;
				}
				else
				{
					_isUpsell = value;
				}
			}
		}

		/// <summary>
		/// Gets or sets the use quantity which unit is specified in the inventory class instance (if any) tied to the parent item.
		/// </summary>
		public decimal? UseQuantity
		{
			get
			{
				if (_useQuantity == null && Parent != null)
				{
					return Parent.UseQuantity;
				}
				return _useQuantity;
			}
			set
			{
				if (Parent != null && Parent.UseQuantity == value)
				{
					_useQuantity = null;
				}
				else
				{
					_useQuantity = value;
				}
			}
		}

		#endregion

		public string GetText(string languageId)
		{
			string currentTextValue = Text ?? string.Empty;

			int langStart = currentTextValue.IndexOf($"[{languageId}]", StringComparison.OrdinalIgnoreCase);
			if (langStart < 0)
			{
				return string.Empty;
			}
			else
			{
				int langEnd = currentTextValue.IndexOf(DELIMITER, langStart, StringComparison.OrdinalIgnoreCase);
				int textStart = langStart + ($"[{languageId}]").Length;
				return currentTextValue.Substring(textStart, langEnd - textStart);
			}
		}

		public void SetText(string languageId, string buttonText)
		{
			// Pipes are not allowed since they are the delimiter.
			buttonText = buttonText.Replace('|', ' ');

			string currentTextValue = Text ?? string.Empty;

			int langStart = currentTextValue.IndexOf($"[{languageId}]", StringComparison.OrdinalIgnoreCase);
			if (langStart < 0)
			{
				// Text does not exist, add it to the end.
				string text = currentTextValue;
				Text = $"{text}[{languageId}]{buttonText}{DELIMITER}";
			}
			else
			{
				int langEnd = currentTextValue.IndexOf(DELIMITER, langStart, StringComparison.OrdinalIgnoreCase);
				int textStart = langStart + ($"[{languageId}]").Length;
				string replaceText = currentTextValue.Substring(textStart, langEnd - textStart);

				Text = currentTextValue.Replace($"[{languageId}]{replaceText}{DELIMITER}", $"[{languageId}]{buttonText}{DELIMITER}");
			}
		}

		internal void Serialize(System.Xml.XmlWriter writer)
		{
			writer.WriteStartElement("PRICELEVEL");
			writer.WriteAttributeString("name", Name);
			writer.WriteAttributeString("price", (ItemPrice ?? 0.00m).ToString("########0.00"));
			writer.WriteAttributeString("upsellflag", IsUpsell.ToString().ToLower() ?? "");
			writer.WriteAttributeString("buttonimage", Image);
			writer.WriteAttributeString("usequantity", (UseQuantity ?? 0.00m).ToString("########0.00"));

			// Write out child node for each button text.
			string currentText = Text;
			if (currentText != null)
			{
				string[] texts = currentText.Split('|');
				foreach (string text in texts)
				{
					if (text.Length > 3)
					{
						int start = text.IndexOf("]", StringComparison.OrdinalIgnoreCase);
						string langid = text.Substring(1, start - 1);
						writer.WriteStartElement("PRICETEXT");
						writer.WriteAttributeString("languageid", langid);
						writer.WriteAttributeString("buttontext", text.Substring(start + 1));
						writer.WriteEndElement();
					}
				}
			}

			writer.WriteEndElement();//end PRICELEVEL;
		}

		#region Overrides

		public override void PopulateFromXmlAttribute(bool deserializeIds, string elementName, string attributeName, string attributeValue)
		{
			switch (attributeName.ToLower())
			{
				case "name":
					_name = attributeValue;
					break;
				case "upsellflag":
					if (attributeValue.Length == 0)
						break;
					_isUpsell = bool.Parse(attributeValue);
					break;
				case "price":
					if (attributeValue.Length == 0)
						break;
					decimal price;
					_price = decimal.TryParse(attributeValue, out price) ? price : 0.0m;
					break;
				case "buttonimage":
					_image = attributeValue;
					break;
				case "languageid":
					_text += "[" + attributeValue + "]";
					break;
				case "buttontext":
					_text += attributeValue + DELIMITER;
					break;
				case "usequantity":
					if (attributeValue.Length == 0)
						break;
					decimal useQty;
					if (decimal.TryParse(attributeValue, out useQty))
					{
						_useQuantity = useQty;
					}
					else
					{
						_useQuantity = 0.0m;
					}
					break;
			}
		}

		internal override string UpdateProcedure => "OrderProcess_UpdateItemPrice";

		internal override string InsertProcedure => "OrderProcess_CreateItemPrice";

		internal override string DeleteProcedure => "OrderProcess_DeleteItemPrice";

		internal override string IdColumnName => "ItemPriceIntId";

		internal override bool AppendInsertAndUpdateParameters(System.Data.SqlClient.SqlCommand cmd, int? primaryTableId)
		{
			// Get rid of price if is was emptied as part of the maintenance of the item.
			if (IsEmpty)
			{
				this.Delete(cmd.Connection.ConnectionString);
				return false;
			}

			cmd.Parameters.Add("@ItemIntId", SqlDbType.Int).Value = primaryTableId;

			SqlParameter param = null;
			param = cmd.Parameters.Add("@ParentItemPriceIntId", SqlDbType.Int);
			cmd.Parameters.Add("@IsSuppressed", SqlDbType.Bit).Value = IsSuppressed;
			cmd.Parameters.Add("@Price", SqlDbType.Money).Value = _price;
			cmd.Parameters.Add("@Name", SqlDbType.VarChar, 32).Value = _name;
			cmd.Parameters.Add("@IsUpsell", SqlDbType.Bit).Value = _isUpsell;
			cmd.Parameters.Add("@Text", SqlDbType.VarChar, 512).Value = _text;
			cmd.Parameters.Add("@Image", SqlDbType.VarChar, 64).Value = _image;
			param = cmd.Parameters.Add("@UseQuantity", SqlDbType.Decimal);
			param.Precision = 18;
			param.Scale = 4;
			param.Value = _useQuantity;

			return true;
		}

		public override void Load(DataRow dr)
		{
			base.Load(dr);
			_price = SQLUtility.ReadDecimal(dr, "Price");
			_name = SQLUtility.ReadString(dr, "Name");
			_isUpsell = SQLUtility.ReadBool(dr, "IsUpsell");
			_text = SQLUtility.ReadString(dr, "Text");
			_image = SQLUtility.ReadString(dr, "Image");
			_useQuantity = SQLUtility.ReadDecimal(dr, "UseQuantity");
		}

        internal void AddDataRow(int? itemIntId, DataTable dt)
        {          
            dt.Rows.Add(this.TimeStamp, itemIntId, null, this.IsSuppressed, this._price, this.Name, this.IsUpsell, this.Text, this.Image, this.UseQuantity, this.IntId);
        }

        #endregion
    }
}
