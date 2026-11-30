using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.OrderProcess.Item
{
	public class Attribute : NEXTEP.Gateway.OrderProcess.BaseObject
	{

		public Attribute(OrderProcess op, Item parentItem)
			: base(op)
		{
		}
		

		Attribute Parent
		{
			get
			{
				if (ParentItem == null || ParentItem.Parent == null)
				{
					return null;
				}

				if (_parent == null)
				{
					_parent = ParentItem.GetAttribute(_name);
				}

				return (Attribute)_parent;
			}
		}


		private string _name;

		public string Name
		{
			get { return _name; }
			set { _name = value; }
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

		private int? _nutritionalInfoId;


		public int? NutritionalInfoId
		{
			get
			{
				if (_nutritionalInfoId == null && Parent != null)
				{
					return Parent.NutritionalInfoId;
				}
				return _nutritionalInfoId;
			}
			set
			{
				if (Parent != null && Parent.NutritionalInfoId == value)
				{
					_nutritionalInfoId = null;
				}
				else
				{
					_nutritionalInfoId = value;
				}
			}
		}

		public override void PopulateFromXmlAttribute(bool deserializeIds, string elementName, string attributeName, string attributeValue)
		{
			switch (attributeName)
			{
				case "value":
					_value = attributeValue;
					break;
				case "name":
					_name = attributeValue;
                    break;
				case "ni":
					_nutritionalInfoId = int.Parse(attributeValue);
					break;
			}
		}

		internal override string UpdateProcedure
		{
			get { return "OrderProcess_UpdateItemAttribute"; }
		}

		internal override string InsertProcedure
		{
			get { return "OrderProcess_CreateItemAttribute"; }
		}
		internal override string DeleteProcedure
		{
			get { return "OrderProcess_DeleteItemAttribute"; }
		}

		internal override string IdColumnName
		{
			get { return "ItemAttributeIntId"; }
		}

		internal override bool AppendInsertAndUpdateParameters(System.Data.SqlClient.SqlCommand cmd, int? primaryTableId)
		{
			cmd.Parameters.Add("@ItemIntId", SqlDbType.Int).Value = primaryTableId;

			cmd.Parameters.Add("@ParentItemAttributeIntId", SqlDbType.Int);
			cmd.Parameters.Add("@IsSuppressed", SqlDbType.Bit).Value = IsSuppressed;
			cmd.Parameters.Add("@Name", SqlDbType.VarChar, 32).Value = _name;
			cmd.Parameters.Add("@Value", SqlDbType.VarChar, 512).Value = _value;
			cmd.Parameters.Add("@NutritionalInfoId", SqlDbType.Int).Value = _nutritionalInfoId;
			return true;
		}

        public override void Load(DataRow dr)
        {
            base.Load(dr);

            _name = SQLUtility.ReadString(dr, "Name");
            _value = SQLUtility.ReadString(dr, "Value");
            _nutritionalInfoId = SQLUtility.ReadInt(dr, "NutritionalInfoId");
            if (_nutritionalInfoId == null || _nutritionalInfoId.Value <= 0)
            {
                switch (Name.Replace(" ", ""))
                {
                    case "ServingSize":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.ServingSize;
                        break;
                    case "CaloriesPerServing":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.CaloriesPerServing;
                        break;
                    case "TotalFat":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.TotalFat;
                        break;
                    case "Sodium":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.Sodium;
                        break;
                    case "TotalCarbohydrates":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.TotalCarbohydrates;
                        break;
                    case "Sugar":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.Sugar;
                        break;
                    case "Protein":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.Protein;
                        break;
                    case "SaturatedFat":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.SaturatedFat;
                        break;
                    case "TransFat":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.TransFat;
                        break;
                    case "Cholesterol":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.Cholesterol;
                        break;
                    case "Fiber":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.Fiber;
                        break;
                    case "Wellness":
                        _nutritionalInfoId = (int)NEXTEP.Common.Enumerations.NutritionalInfoType.Wellness;
                        break;
                }
            }
        }

        internal void AddDataRow(int? itemIntId, DataTable dt)
        {
            dt.Rows.Add(this.TimeStamp, itemIntId, null, this.IsSuppressed, this.Name, this.Value, this.NutritionalInfoId, this.IntId);
        }
    }
}
