using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.OrderProcess.Item
{
	public class Upsell : NEXTEP.Gateway.OrderProcess.BaseObject
	{

		public Upsell(OrderProcess op, Item parentItem)
			: base(op)
		{
			ParentItem = parentItem;
		}

		private string _itemIdentifier;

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

		public Item UpsellItem => ContainingOrderProcess.Items.FindItemRecursive(_itemIdentifier);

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
			}
		}

		internal override string UpdateProcedure => "OrderProcess_UpdateItemUpsell";

		internal override string InsertProcedure => "OrderProcess_CreateItemUpsell";

		internal override string DeleteProcedure => "OrderProcess_DeleteItemUpsell";

		internal override string IdColumnName => "ItemUpsellIntId";

		internal override bool AppendInsertAndUpdateParameters(System.Data.SqlClient.SqlCommand cmd, int? primaryTableId)
		{

			cmd.Parameters.Add("@ItemIntId", SqlDbType.Int).Value = primaryTableId;

			cmd.Parameters.Add("@ParentItemUpsellIntId", SqlDbType.Int);
			cmd.Parameters.Add("@IsSuppressed", SqlDbType.Bit).Value = IsSuppressed;

			Item recipeItem = ContainingOrderProcess.Items.FindItemRecursive(ItemIdentifier);

			if (recipeItem == null)
			{
				//WTF! this means a recipe item doesn't exist in the item list
				return false;
			}

			cmd.Parameters.Add("@ItemIdentifier", SqlDbType.VarChar, 32).Value = ItemIdentifier;

			return true;
		}

		public override void Load(DataRow dr)
		{
			base.Load(dr);

			_itemIdentifier = SQLUtility.ReadString(dr, "ItemIdentifier"); //dr["RecipePOSID"].ToString();
		}

        internal void AddDataRow(int? itemIntId, DataTable dt)
        {
            dt.Rows.Add(this.TimeStamp, itemIntId, null, this.IsSuppressed, this.ItemIdentifier, this.IntId);
        }
    }
}
