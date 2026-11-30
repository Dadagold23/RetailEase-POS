using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.OrderProcess.Item
{
	public class UDF : NEXTEP.Gateway.OrderProcess.BaseObject
	{
		public UDF(OrderProcess op)
			: base(op)
		{

		}

		UDF Parent
		{
			get
			{
				if (ParentItem?.Parent == null || !ParentItem.Parent.UDFs.ContainsKey(_number) )
				{
					return null;
				}

				if (_parent == null)
				{
					_parent = ParentItem.Parent.UDFs[_number];
				}

				return (UDF)_parent;
			}
		}


		private int _number;

		public int Number
		{
			get { return _number; }
			set { _number = value; }
		}

		private string _value;

		public string Value
		{
			 get
			{
				if (_value == null && Parent != null)
				{
					return Parent.Value;
				}
				return _value;
			}
			set
			{
				if (Parent != null && Parent.Value == value)
				{
					_value = null;
				}
				else
				{
					_value = value;
				}
			}
		}

		private string _name;

		public string Name
		{

			get
			{
				if (_name == null && Parent != null)
				{
					return Parent.Name;
				}
				return _name;
			}
			set
			{
				if (Parent != null && Parent.Name == value)
				{
					_name = null;
				}
				else
				{
					_name = value;
				}
			}
		}


		public override void PopulateFromXmlAttribute(bool deserializeIds, string elementName, string attributeName, string attributeValue)
		{
			switch (attributeName)
			{
				case "number":
					if (attributeValue.Length == 0)
						break;
					_number = int.Parse(attributeValue);
					break;
				case "value":
					_value = attributeValue;
					break;
				case "name":
					_name = attributeValue;
					break;
			}
		}
		internal override string UpdateProcedure => "OrderProcess_UpdateItemUDF";

		internal override string InsertProcedure => "OrderProcess_CreateItemUDF";

		internal override string DeleteProcedure => "OrderProcess_DeleteItemUDF";

		internal override string IdColumnName => "ItemUDFIntId";

		internal override bool AppendInsertAndUpdateParameters(System.Data.SqlClient.SqlCommand cmd, int? primaryTableId)
		{
			cmd.Parameters.Add("@ItemIntId", SqlDbType.Int).Value = primaryTableId;

			cmd.Parameters.Add("@ParentItemUDFIntId", SqlDbType.Int);
			cmd.Parameters.Add("@IsSuppressed", SqlDbType.Bit).Value = IsSuppressed;
			cmd.Parameters.Add("@Number", SqlDbType.Int).Value = _number;
			cmd.Parameters.Add("@Value", SqlDbType.VarChar, 256).Value = _value;
			cmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _name;

			return true;
		}

		public override void Load(DataRow dr)
		{
			base.Load(dr);

			int? readInt = SQLUtility.ReadInt(dr, "Number");
			if(readInt != null) _number = readInt.Value;

			_value = SQLUtility.ReadString(dr, "Value"); //dr["Value"].ToString();
			_name = SQLUtility.ReadString(dr, "Name");  //dr["Name"].ToString();
		}
	}
}
