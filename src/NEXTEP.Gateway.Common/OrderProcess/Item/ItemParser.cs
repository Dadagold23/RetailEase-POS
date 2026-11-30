using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Import;
using NEXTEP.Log;
using Logger = NEXTEP.Gateway.Common.API.Logger;

namespace NEXTEP.Gateway.OrderProcess.Item
{
	/// <summary>
	///     custom import parser in mynextep. allows for creating itemclass records on the fly to import category and
	///     subcategory
	/// </summary>
	public class ItemParser : BaseObjectParser
	{
		private readonly Locations _location;

		private readonly TextFileParser _parser;

		public ItemParser(SourceFileType importFormat, Locations location, string fileName)
		{
			_parser = new TextFileParser(fileName);
			switch(importFormat)
			{
				case SourceFileType.CSV:
					_parser.Delimiter = ',';
					break;
				case SourceFileType.Tab:
					_parser.Delimiter = '\t';
					break;
			}

			_location = location;
		}

		public override NameValueCollection Current => _parser.Current;

		public override void Parse()
		{
			_parser.Parse();
			FieldNames = _parser.FieldNames;
		}

		public override bool MoveNext()
		{
			return _parser.MoveNext();
		}

		public override void Convert(XmlDocument convertedXml)
		{
			//check for item class in the import and create classes and adjust the converted xml as needed
			Dictionary<string, ItemClass> savedItemClasses = new Dictionary<string, ItemClass>();

			if(convertedXml.DocumentElement != null)
			{
				XmlNodeList items = convertedXml.DocumentElement.SelectNodes("./item");

				string itemClassName;
				string childItemClassName;
				ItemClass itemClass;
				ItemClass childItemClass;

				if(items != null)
				{
					foreach(XmlElement item in items)
					{
						childItemClass = null;

						itemClassName = item.GetAttribute("itemclass");

						if(itemClassName.Length > 0)
						{
							if(savedItemClasses.ContainsKey(itemClassName))
							{
								itemClass = savedItemClasses[itemClassName];
							}
							else
							{
								itemClass = ItemClass.GetItemClassFromName(_location.CompanyId, _location.LocationIdentifier, itemClassName, Guid.Empty);
								if(itemClass == null)
								{
									Logger.Publish(LogLevel.Informational, string.Format("ImportUtility - attempting to import item class: {0}, but class not found. going to create it", itemClassName));
									itemClass = new ItemClass(_location.CompanyId, _location.LocationIdentifier);
									itemClass.Name = itemClassName;
									if(itemClass.Save() == ItemClass.SaveResults.Success)
									{
										Logger.Publish(LogLevel.Informational, string.Format("ImportUtility - item class created: {0}", itemClassName));
									}
									else
									{
										Logger.Publish(LogLevel.Informational, string.Format("ImportUtility - item class failed to save! {0}", itemClassName));
									}
								}

								savedItemClasses.Add(itemClassName, itemClass);
							}

							childItemClassName = item.GetAttribute("childitemclass");

							if(childItemClassName.Length > 0)
							{
								if(savedItemClasses.ContainsKey(string.Format("{0}|{1}", itemClassName, childItemClassName)))
								{
									childItemClass = savedItemClasses[string.Format("{0}|{1}", itemClassName, childItemClassName)];
								}
								else
								{
									childItemClass = ItemClass.GetItemClassFromName(_location.CompanyId, _location.LocationIdentifier, childItemClassName, itemClass.ItemClassId);
									if(childItemClass == null)
									{
										Logger.Publish(LogLevel.Informational, string.Format("ImportUtility - attempting to import child item class: {0}, but class not found. going to create it", childItemClassName));
										childItemClass = new ItemClass(_location.CompanyId, _location.LocationIdentifier);
										childItemClass.Name = childItemClassName;
										childItemClass.ParentItemClassId = itemClass.ItemClassId;
										if(childItemClass.Save() == ItemClass.SaveResults.Success)
										{
											Logger.Publish(LogLevel.Informational, string.Format("ImportUtility - child item class created: {0}", childItemClassName));
										}
										else
										{
											Logger.Publish(LogLevel.Informational, string.Format("ImportUtility - child  item class failed to save! {0}", childItemClassName));
										}
									}

									savedItemClasses.Add(string.Format("{0}|{1}", itemClassName, childItemClassName), childItemClass);
								}
							}

							// If an item has a subcategory (childItemClass) then that ID is saved as the Category (itemClass) and the main category is saved as the parent
							// If it just has a category but no subcategory, that ID is saved in the itemclass
							if(childItemClass != null && itemClass != null)
							{
								item.SetAttribute("itemclassid", childItemClass.ItemClassId.ToString());
								item.SetAttribute("parentitemclassid", itemClass.ItemClassId.ToString());

								item.SetAttribute("update-itemclassid", "True");
								item.SetAttribute("update-parentitemclassid", "True");
							}
							else if(itemClass != null)
							{
								item.SetAttribute("itemclassid", itemClass.ItemClassId.ToString());
								item.SetAttribute("parentitemclassid", string.Empty);

								item.SetAttribute("update-parentitemclassid", "True");
								item.SetAttribute("update-itemclassid", "True");
							}
						}
					}
				}
			}
		}
	}
}