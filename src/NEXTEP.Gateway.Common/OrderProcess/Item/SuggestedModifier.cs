using System;
using System.Data;
using System.Data.SqlClient;

// ReSharper disable once CheckNamespace
namespace NEXTEP.Gateway.OrderProcess.Item
{
	public class SuggestedModifier : BaseObject
	{
		private string _itemIdentifier;

		public SuggestedModifier(OrderProcess op, Item parentItem)
			: base(op)
		{
			ParentItem = parentItem;
		}

		public string ItemIdentifier
		{
			get
			{
				if(_itemIdentifier == null && ParentItem != null)
				{
					_itemIdentifier = ParentItem.Identifier;
				}

				return _itemIdentifier;
			}
			set
			{
				_itemIdentifier = value;
			}
		}

		public Item SuggestedModifierItem => ContainingOrderProcess.Items.FindItemRecursive(_itemIdentifier);


		public override void PopulateFromXmlAttribute(bool deserializeIds, string elementName, string attributeName, string attributeValue)
		{
			_itemIdentifier = attributeValue;
		}

		internal override string UpdateProcedure => "OrderProcess_UpdateItemSuggestedMod";

		internal override string InsertProcedure => "OrderProcess_CreateItemSuggestedMod";

		internal override string DeleteProcedure => "OrderProcess_DeleteItemSuggestedMod";

		internal override string IdColumnName => "ItemSuggestedModIntId";

		internal override bool AppendInsertAndUpdateParameters(SqlCommand cmd, int? primaryTableId)
		{

			cmd.Parameters.Add("@ItemIntId", SqlDbType.Int).Value = primaryTableId;

			cmd.Parameters.Add("@ParentItemSuggestedModIntId", SqlDbType.Int);

			cmd.Parameters.Add("@IsSuppressed", SqlDbType.Bit).Value = IsSuppressed;

			Item item = ContainingOrderProcess.Items.FindItemRecursive(ItemIdentifier);

			if(item == null)
			{
				// item doesn't exist in the item list
				return false;
			}

			cmd.Parameters.Add("@ItemIdentifier", SqlDbType.VarChar, 32).Value = ItemIdentifier;

			return true;
		}

		public override void Load(DataRow dr)
		{
			base.Load(dr);

			_itemIdentifier = SQLUtility.ReadString(dr, "ItemIdentifier");
		}

        internal void AddDataRow(int? itemIntId, DataTable dt)
        {
            dt.Rows.Add(this.TimeStamp, itemIntId, null, this.IsSuppressed, this.ItemIdentifier, this.IntId);
        }
    }
}
