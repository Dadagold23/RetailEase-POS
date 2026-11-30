using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.OrderProcess.Item
{
	public class Recipe : NEXTEP.Gateway.OrderProcess.BaseObject
	{

		private string _itemIdentifier;
		private decimal? _useQuantity = null;

		public Recipe(OrderProcess op, Item parentItem)
			: base(op)
		{
			this.ParentItem = parentItem;
		}

	   
		public string ItemIdentifier
		{
			get {
				if (_itemIdentifier == null && ParentItem != null)
				{
					_itemIdentifier = ParentItem.Identifier;
				}

				if (_itemIdentifier == null)
				{
					return _itemIdentifier = _recipePOSId;
				}
				return _itemIdentifier; 
			}
			set { _itemIdentifier = value; }
		}


		public decimal? UseQuantity
		{
			get
			{
				return _useQuantity;
			}
			set
			{
				_useQuantity = value;
			}
		}


		public Item RecipeItem => ContainingOrderProcess.Items.FindItemRecursive(_itemIdentifier);

		private string _recipePOSId;

		public override void PopulateFromXmlAttribute(bool deserializeIds, string elementName, string attributeName, string attributeValue)
		{
			switch (attributeName)
			{
				case "posid":
					_recipePOSId = attributeValue;
					break;
				case "identifier":
					_itemIdentifier = attributeValue;
					break;
				case "usequantity":
					if (!string.IsNullOrEmpty(attributeValue))
					{
						decimal qty = 0;
						if (decimal.TryParse(attributeValue, out qty))
						{
							_useQuantity = qty;
						}
						else
						{
							_useQuantity = null;
						}
					}
					break;
			}
		}

		internal override string UpdateProcedure => "OrderProcess_UpdateItemRecipe";

		internal override string InsertProcedure => "OrderProcess_CreateItemRecipe";

		internal override string DeleteProcedure => "OrderProcess_DeleteItemRecipe";

		internal override string IdColumnName => "ItemRecipeIntId";

		internal override bool AppendInsertAndUpdateParameters(System.Data.SqlClient.SqlCommand cmd, int? primaryTableId)
		{

			cmd.Parameters.Add("@ItemIntId", SqlDbType.Int).Value = primaryTableId;

			cmd.Parameters.Add("@ParentItemRecipeIntId", SqlDbType.Int);
			cmd.Parameters.Add("@IsSuppressed", SqlDbType.Bit).Value = IsSuppressed;

			Item recipeItem = ContainingOrderProcess.Items.FindItemRecursive(this.ItemIdentifier);

			if (recipeItem == null)
			{
				//WTF! this means a recipe item doesn't exist in the item list
				return false;
			}

			cmd.Parameters.Add("@ItemIdentifier", SqlDbType.VarChar, 32).Value = this.ItemIdentifier;

			SqlParameter param = cmd.Parameters.Add("@UseQuantity", SqlDbType.Decimal);
			param.Precision = 18;
			param.Scale = 4;
			param.Value = UseQuantity;

			return true;
		}

		public override void Load(DataRow dr)
		{
			base.Load(dr);
			_itemIdentifier = SQLUtility.ReadString(dr, "ItemIdentifier"); //dr["RecipePOSID"].ToString();
			_useQuantity = SQLUtility.ReadDecimal(dr, "UseQuantity");
		}

        internal void AddDataRow(int? itemIntId, DataTable dt)
        {
            dt.Rows.Add(this.TimeStamp, itemIntId, null, this.IsSuppressed, this.ItemIdentifier, this.UseQuantity, this.IntId);
        }
    }
}
