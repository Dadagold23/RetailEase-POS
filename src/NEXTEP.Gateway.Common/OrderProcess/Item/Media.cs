using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.OrderProcess.Item
{
	public class Media : NEXTEP.Gateway.OrderProcess.BaseObject
	{
		public enum MediaType
		{
			ButtonImage,
			MenuBoardImage,
			CouponImage
		}

		public Media(OrderProcess op)
			: base(op)
		{

		}

		public override void PopulateFromXmlAttribute(bool deserializeIds, string elementName, string attributeName, string attributeValue)
		{

		}

		Media Parent
		{
			get
			{
				if (ParentItem?.Parent == null || !ParentItem.Parent.Media.ContainsKey(_type))
				{
					return null;
				}

				if (_parent == null)
				{
					_parent = ParentItem.Parent.Media[_type];
				}

				return (Media)_parent;
			}
		}


		private MediaType _type;

		public MediaType Type
		{
			get { return _type; }
			set { _type = value; }
		}


		private string _path;
		public string Path
		{
			get
			{
				if (string.IsNullOrEmpty(_path) && Parent != null)
				{
					_path = null;
					return Parent.Path;
				}
				return _path;
			}
			set
			{
				if (Parent != null && Parent.Path == value)
				{
					_path = null;
				}
				else
				{
					_path = value;
				}
			}
		}

		private string _fileName;

		public string FileName
		{
			get
			{
				if (string.IsNullOrEmpty(_fileName) && Parent != null)
				{
					_fileName = null;
					return Parent.FileName;
				} 
				return _fileName;
			}
			set
			{
				if (Parent != null && Parent.FileName == value)
				{
					_fileName = null;
				}
				else
				{
					_fileName = value;
				}
			}
		}


		internal override string UpdateProcedure => "OrderProcess_UpdateItemMedia";

		internal override string InsertProcedure => "OrderProcess_CreateItemMedia";

		internal override string DeleteProcedure => "OrderProcess_DeleteItemMedia";

		internal override string IdColumnName => "ItemMediaIntId";

		internal override bool AppendInsertAndUpdateParameters(SqlCommand cmd, int? primaryTableId)
		{
			cmd.Parameters.Add("@ItemIntId", SqlDbType.Int).Value = primaryTableId;

			if (_path != null && _path.Length == 0)
			{
				_path = null;
			}

			cmd.Parameters.Add("@ParentItemMediaIntId", SqlDbType.Int);
			cmd.Parameters.Add("@IsSuppressed", SqlDbType.Bit).Value = IsSuppressed;
			cmd.Parameters.Add("@MediaType", SqlDbType.SmallInt).Value = _type;
			cmd.Parameters.Add("@MediaPath", SqlDbType.VarChar, 128).Value = _path;
			cmd.Parameters.Add("@FileName", SqlDbType.VarChar, 256).Value = _fileName;
		
			return true;
		}

		public override void Load(DataRow dr)
		{
			base.Load(dr);

			var readInt = SQLUtility.ReadInt(dr, "MediaType");
			if(readInt != null)
			{
				_type = (MediaType)readInt;
			}

			_path = SQLUtility.ReadString(dr, "MediaPath"); 
			_fileName = SQLUtility.ReadString(dr, "FileName"); 
		}

        internal void AddDataRow(int? itemIntId, DataTable dt)
        {
            dt.Rows.Add(this.TimeStamp, itemIntId, null, this.IsSuppressed, this.Type, this.Path, this.FileName, this.IntId);
        }
    }
}
