using System.Collections.Generic;
using System.Collections.Specialized;
using System.Xml;
using NEXTEP.Import;

namespace NEXTEP.Gateway.Common.Commands
{
	public class ItemXmlImportParser : BaseObjectParser
	{
		private int _current;
		private XmlNodeList _itemList;
		private readonly XmlElement _itemsXml;

		public ItemXmlImportParser(XmlElement itemsXml)
		{
			_itemsXml = itemsXml;
		}

		public int ImportCount => _current;

		public override NameValueCollection Current
		{
			get
			{
				NameValueCollection itemProperties = new NameValueCollection();

				XmlElement itemXml = (XmlElement)_itemList[_current - 1];

				itemProperties.Add("POSID", itemXml.GetAttribute("posid"));

				if(itemXml.Attributes["itemtype"] != null)
				{
					itemProperties.Add("ITEM OR MOD", itemXml.GetAttribute("itemtype"));
				}

				if(itemXml.Attributes["price"] != null)
				{
					itemProperties.Add("PRICE", itemXml.GetAttribute("price"));
				}

				if(itemXml.Attributes["alcohol"] != null)
				{
					itemProperties.Add("ALCOHOL", itemXml.GetAttribute("alcohol"));
				}

				if(itemXml.Attributes["enabled"] != null)
				{
					itemProperties.Add("ENABLED", itemXml.GetAttribute("enabled"));
				}

				XmlElement itemTextXml = (XmlElement)itemXml.SelectSingleNode("./TEXT");
				if(itemTextXml != null)
				{
					if(itemTextXml.Attributes["button"] != null)
					{
						itemProperties.Add("Button Text", itemTextXml.GetAttribute("button"));
					}

					if(itemTextXml.Attributes["receipt"] != null)
					{
						itemProperties.Add("Receipt Tex", itemTextXml.GetAttribute("receipt"));
					}

					if(itemTextXml.Attributes["kitchen"] != null)
					{
						itemProperties.Add("Kitchen Text", itemTextXml.GetAttribute("kitchen"));
					}

					if(itemTextXml.Attributes["description"] != null)
					{
						itemProperties.Add("DESCRIPTION", itemTextXml.GetAttribute("description"));
					}

					if(itemTextXml.Attributes["menuboard"] != null)
					{
						itemProperties.Add("Menu Board Text", itemTextXml.GetAttribute("menuboard"));
					}

					if(itemTextXml.Attributes["menuboarddescription"] != null)
					{
						itemProperties.Add("Menu Board Description", itemTextXml.GetAttribute("menuboarddescription"));
					}
				}

				XmlNodeList attributeList = itemXml.SelectNodes("./ATTRIBUTE");
				if(attributeList != null)
				{
					for(int i = 0; i < attributeList.Count; i++)
					{
						XmlElement attributeXml = (XmlElement)attributeList[i];

						itemProperties.Add(string.Format("attr{0}", i), attributeXml.GetAttribute("name"));

						itemProperties.Add(string.Format("attrvalue{0}", i), attributeXml.GetAttribute("value"));
					}
				}

				XmlNodeList recipeList = itemXml.SelectNodes("./RECIPE");
				if(recipeList != null)
				{
					for(int i = 0; i < recipeList.Count; i++)
					{
						XmlElement recipeXml = (XmlElement)recipeList[i];

						itemProperties.Add(string.Format("recipe{0}", i), recipeXml.GetAttribute("posid"));
					}
				}

				return itemProperties;
			}
		}

		public override void Parse()
		{
			_itemList = _itemsXml.SelectNodes("./ITEM");
			List<string> fields = new List<string> {"POSID", "ITEM OR MOD", "PRICE", "ALCOHOL", "ENABLED", "Button Text", "Receipt Text", "Kitchen Text", "DESCRIPTION", "Menu Board Text", "Menu Board Description"};

			int index;

			for(index = 0; index < 100; index++)
			{
				fields.Add(string.Format("attr{0}", index));

				fields.Add(string.Format("attrvalue{0}", index));
			}

			for(index = 0; index < 20; index++)
			{
				fields.Add(string.Format("recipe{0}", index));
			}

			FieldNames = fields.ToArray();
		}

		public override bool MoveNext()
		{
			if(_itemList.Count > _current)
			{
				_current++;
				return true;
			}

			return false;
		}
	}
}