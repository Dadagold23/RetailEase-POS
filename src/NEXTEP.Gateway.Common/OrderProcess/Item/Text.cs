using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Common.Extensions;

namespace NEXTEP.Gateway.OrderProcess.Item
{
	public class Text : NEXTEP.Gateway.OrderProcess.BaseObject
	{
		public enum TextType
		{
			ButtonText = 0,
			ReceiptText = 1,
			KitchenText =2,
			Description = 3,
			MenuBoardText = 4,
			MenuBoardDescription =5,
			POSText = 6,
			LTOText = 7
		}
        public static List<string> TextTypeAttrName
        {
            get
            {
                return new List<string>()
                {
                    "buttontext",
                    "receipttext",
                    "kitchentext",
                    "descriptiontext",
                    "menuboardtext",
                    "menuboarddescription",
                    "postext",
					"ltotext"
                };
            }
        }

		public Text(OrderProcess op)
			: base(op)
		{
		}

        public Text() { }

		public Text(OrderProcess op, TextType textType, string languageId, string itemText)
			: base(op)
		{
			this.Type = textType;
			this.LanguageId = languageId;
			this.ItemText = itemText; 
		}


		Text Parent
		{
			get
			{
				if (ParentItem == null || ParentItem.Parent == null || !ParentItem.Parent.Texts.ContainsKey(_type) || !ParentItem.Parent.Texts[_type].ContainsKey(_languageId))
				{
					return null;
				}

				if (_parent == null)
				{
					_parent = ParentItem.Parent.Texts[_type][_languageId];
				}

				return (Text)_parent;
			}
		}



		private TextType _type;

		public TextType Type
		{
			get { return _type; }
			set { _type = value; }
		}

		private string _languageId;

		public string LanguageId
		{
			get { return _languageId; }
			set { _languageId = value; }
		}

		private string  _text;

		public string  ItemText
		{
			get
			{
				if (_text == null && Parent != null)
				{
					return Parent.ItemText;
				}
				return _text;
			}
			set
			{
				if (Parent != null && Parent.ItemText == value)
				{
					_text = null;
				}
				else
				{
					if (value != null)
					{
						_text = value.Replace("\\", "");
					}
					else
					{
						_text = null;
					}
				}
			}

		}



		public override void PopulateFromXmlAttribute(bool deserializeIds, string elementName, string attributeName, string attributeValue)
		{
			switch (attributeName)
			{
				case "languageid":
					_languageId = attributeValue;
					break;
				default:
					//set the type based on the element name
					switch (elementName.ToUpper())
					{
						case "BUTTONTEXT":
							_type = TextType.ButtonText;
							break;
						case "POSTEXT":
							_type = TextType.POSText;
							break;
						case "RECEIPTTEXT":
							_type = TextType.ReceiptText;
							break;
						case "KITCHENTEXT":
							_type = TextType.KitchenText;
							break;
						case "DESCRIPTION":
							_type = TextType.Description;
							break;
						case "MENUBOARDTEXT":
							_type = TextType.MenuBoardText;
							break;
						case "MENUBOARDDESCRIPTION":
							_type = TextType.MenuBoardDescription;
							break;
						case "ltoText":
							_type = TextType.LTOText;
							break;
					}

					_text = attributeValue;
					break;
			}
		}

		internal override string UpdateProcedure
		{
			get { return "OrderProcess_UpdateItemText"; }
		}

		internal override string InsertProcedure
		{
			get { return "OrderProcess_CreateItemText"; }
		}

		internal override string DeleteProcedure
		{
			get { return "OrderProcess_DeleteItemText"; }
		}

		internal override string IdColumnName
		{
			get { return "ItemTextIntId"; }
		}

        internal override bool AppendInsertAndUpdateParameters(System.Data.SqlClient.SqlCommand cmd, int? primaryTableId)
		{
			cmd.Parameters.Add("@ItemIntId", SqlDbType.Int).Value = primaryTableId;

			if (_text != null && _text.Length == 0)
			{
				_text = null;
			}
			if (_text != null && _text.Length == 0)
			{
				_text = null;
			}

			cmd.Parameters.Add("@ParentItemTextIntId", SqlDbType.Int);
			cmd.Parameters.Add("@IsSuppressed", SqlDbType.Bit).Value = IsSuppressed;
			cmd.Parameters.Add("@TextType", SqlDbType.SmallInt).Value = this.Type;
            cmd.Parameters.Add("@Text", SqlDbType.NVarChar, 1024).Value = _text;
            cmd.Parameters.Add("@LanguageId", SqlDbType.VarChar, 50).Value = this.LanguageId;

			return true;
		}

		public override void Load(DataRow dr)
		{
			base.Load(dr);

			int? readInt = SQLUtility.ReadInt(dr, "TextType");
			if(readInt != null) Type = (TextType)readInt;

			_text = SQLUtility.ReadString(dr, "Text");
			LanguageId = SQLUtility.ReadString(dr, "LanguageId");
		}

        internal void AddDataRow(int? itemIntId, DataTable dt)
        {
            dt.Rows.Add(this.TimeStamp, itemIntId, null, this.IsSuppressed, this.Type, this.ItemText, this.LanguageId, this.IntId);
        }
    }
}
