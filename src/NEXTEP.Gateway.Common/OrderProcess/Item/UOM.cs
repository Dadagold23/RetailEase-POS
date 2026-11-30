using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.OrderProcess.Item
{
	public class UOM : NEXTEP.Gateway.OrderProcess.BaseObject
	{
		public enum UOMType
		{
			Pound = 0,
			Slice = 1,
			Container = 2,
			Quantity = 3
		}

		public UOM(OrderProcess op)
			: base(op)
		{
		}

		private UOMType _type;

		public UOMType Type
		{
			get { return _type; }
			set { _type = value; }
		}

		public override void PopulateFromXmlAttribute(bool deserializeIds, string elementName, string attributeName, string attributeValue)
		{
			switch (attributeName)
			{
				case "type":
					if (attributeValue.Length == 0)
						break;
					_type = (UOMType)Enum.Parse(typeof(UOMType), attributeValue, true);
					
					break;
			}
		}

		internal override string UpdateProcedure => "OrderProcess_UpdateItemUOM";

		internal override string InsertProcedure => "OrderProcess_CreateItemUOM";

		internal override string DeleteProcedure => "OrderProcess_DeleteItemUOM";

		internal override string IdColumnName => "ItemUOMIntId";

		internal override bool AppendInsertAndUpdateParameters(System.Data.SqlClient.SqlCommand cmd, int? primaryTableId)
		{
			cmd.Parameters.Add("@ItemIntId", SqlDbType.Int).Value = primaryTableId;

			cmd.Parameters.Add("@ParentItemUOMIntId", SqlDbType.Int);
			cmd.Parameters.Add("@IsSuppressed", SqlDbType.Bit).Value = IsSuppressed;
			cmd.Parameters.Add("@UnitOfMeasure", SqlDbType.Int).Value = _type;
			return true;
		}

		public override void Load(DataRow dr)
		{
			base.Load(dr);

			int? readInt = SQLUtility.ReadInt(dr, "UnitOfMeasure");
			if(readInt != null) _type = (UOMType)readInt;
		}
	}
}
