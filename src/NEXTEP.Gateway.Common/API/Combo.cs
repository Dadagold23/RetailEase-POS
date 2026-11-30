using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;
using System.Xml;

namespace NEXTEP.Gateway.Common.API
{
	public class Detail
	{
		public string DayPart { get; set; }
		public string Image { get; set; }
		public string MenuBoardImage { get; set; }
	}

	public class Receipt
	{
		public string LanguageId { get; set; }
		public string ReceiptText { get; set; }
	}

	public class MenuBoardDescription
	{
		public string LanguageId { get; set; }
		public string MenuBoardDesc { get; set; }
	}

	public class MenuBoard
	{
		public string LanguageId { get; set; }
		public string MenuBoardText { get; set; }
	}

	public class ComboItem
	{
		public int ComboItemType { get; set; }
		public string PosId { get; set; }
		public string Name { get; set; }
		public string PriceLevel { get; set; }
		public decimal Price { get; set; }
		public string Category { get; set; }
		public string Subcategory { get; set; }
		public string ItemClassId { get; set; }
		public string ParentItemClassId { get; set; }
		public string AttributeName { get; set; }
		public string AttributeValue { get; set; }
	}

	public class Combo
	{

		private static XmlWriter CreateComboXmlWriter(StringBuilder builder)
		{
			XmlWriterSettings settings = new XmlWriterSettings
			{
				OmitXmlDeclaration = true
			};
			XmlWriter writer = XmlWriter.Create(builder, settings);
			return writer;
		}
		private static XmlNode GetCombosFromStringXml(string combosXml)
		{
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(combosXml);

			XmlNodeList list = doc.DocumentElement.SelectNodes("/COMBOS/COMBO");
			StringBuilder validCombos = new StringBuilder("<COMBOS >");
			foreach (XmlNode combo in list)
			{
				string isEnabled = combo.Attributes["enabled"]?.Value;
				if (!string.IsNullOrWhiteSpace(isEnabled) && isEnabled.ToLower() == "true")
				{
					validCombos.Append(combo.OuterXml);
				}
				else if (string.IsNullOrWhiteSpace(isEnabled))
				{
					validCombos.Append(combo.OuterXml);
				}
			}
			validCombos.Append("</COMBOS>");
			if (!string.IsNullOrWhiteSpace(validCombos.ToString()))
			{
				doc = new XmlDocument();
				doc.LoadXml(validCombos.ToString());
			}
			else
			{
				validCombos = new StringBuilder("<COMBOS />");
				doc = new XmlDocument();
				doc.LoadXml(validCombos.ToString());
			}

			return doc.DocumentElement;
		}

		public Guid comboDefId { get; set; }
		public string comboName { get; set; }
		public string comboPrice { get; set; }

		public bool? IsEnabled { get; set; }
		public bool? IsCorpCombo { get; set; }

		public Detail detail = new Detail();
		public Receipt receiptText = new Receipt();
		public MenuBoardDescription menuBoardDescription = new MenuBoardDescription();
		public MenuBoard menuBoardText = new MenuBoard();

		public List<ComboItem> items = new List<ComboItem>();

		public string WriteComboXml(List<Combo> combos)
		{
			try
			{
				bool allComboItemsValid = true;
				XmlDocument combosXmlDoc = new XmlDocument();
				XmlNode rootNode = combosXmlDoc.CreateElement("COMBOS");
				combosXmlDoc.AppendChild(rootNode);

				XmlNode comboNode, detailNode, textNode, receiptTextNode, menuBoardDescriptionNode, menuBoardTextNode, comboItemsNode, comboItemNode;
				XmlAttribute comboAttr, detailAttr, receiptTextAttr, menuBoardDescriptionAttr, menuBoardTextAttr, comboItemAttr;

				foreach (Combo combo in combos)
				{
					try
					{
						decimal priceTotal = 0;


						// COMBO Element
						comboNode = combosXmlDoc.CreateElement("COMBO");
						comboAttr = combosXmlDoc.CreateAttribute("id");
						comboAttr.Value = combo.comboDefId.ToString();
						comboNode.Attributes.Append(comboAttr);
						comboAttr = combosXmlDoc.CreateAttribute("name");
						comboAttr.Value = combo.comboName;
						comboNode.Attributes.Append(comboAttr);
						comboAttr = combosXmlDoc.CreateAttribute("enabled");
						comboAttr.Value = combo.IsEnabled == null ? "true" : combo.IsEnabled.ToString().ToLower();
						comboNode.Attributes.Append(comboAttr);
						comboAttr = combosXmlDoc.CreateAttribute("iscorpcombo");
						comboAttr.Value = combo.IsCorpCombo == null ? "false" : combo.IsCorpCombo.ToString().ToLower();
						comboNode.Attributes.Append(comboAttr);
						rootNode.AppendChild(comboNode);

						// DETAIL Element
						detailNode = combosXmlDoc.CreateElement("DETAIL");
						detailAttr = combosXmlDoc.CreateAttribute("daypart");
						detailAttr.Value = combo.detail.DayPart;
						detailNode.Attributes.Append(detailAttr);
						detailAttr = combosXmlDoc.CreateAttribute("image");
						detailAttr.Value = combo.detail.Image;
						detailNode.Attributes.Append(detailAttr);
						detailAttr = combosXmlDoc.CreateAttribute("menuboardimage");
						detailAttr.Value = combo.detail.MenuBoardImage;
						detailNode.Attributes.Append(detailAttr);
						comboNode.AppendChild(detailNode);

						// TEXT Element
						textNode = combosXmlDoc.CreateElement("TEXT");
						//RECEIPTTEXT Element
						receiptTextNode = combosXmlDoc.CreateElement("RECEIPTTEXT");
						receiptTextAttr = combosXmlDoc.CreateAttribute("languageid");
						receiptTextAttr.Value = combo.receiptText.LanguageId;
						receiptTextNode.Attributes.Append(receiptTextAttr);
						receiptTextAttr = combosXmlDoc.CreateAttribute("receipttext");
						receiptTextAttr.Value = combo.receiptText.ReceiptText;
						receiptTextNode.Attributes.Append(receiptTextAttr);
						textNode.AppendChild(receiptTextNode);
						comboNode.AppendChild(textNode);
						//MENUBOARDDESCRIPTION Element
						menuBoardDescriptionNode = combosXmlDoc.CreateElement("MENUBOARDDESCRIPTION");
						menuBoardDescriptionAttr = combosXmlDoc.CreateAttribute("languageid");
						menuBoardDescriptionAttr.Value = combo.menuBoardDescription.LanguageId;
						menuBoardDescriptionNode.Attributes.Append(menuBoardDescriptionAttr);
						menuBoardDescriptionAttr = combosXmlDoc.CreateAttribute("menuboarddescription");
						menuBoardDescriptionAttr.Value = combo.menuBoardDescription.MenuBoardDesc;
						menuBoardDescriptionNode.Attributes.Append(menuBoardDescriptionAttr);
						textNode.AppendChild(menuBoardDescriptionNode);
						comboNode.AppendChild(textNode);
						//MENUBOARDTEXT Element
						menuBoardTextNode = combosXmlDoc.CreateElement("MENUBOARDTEXT");
						menuBoardTextAttr = combosXmlDoc.CreateAttribute("languageid");
						menuBoardTextAttr.Value = combo.menuBoardText.LanguageId;
						menuBoardTextNode.Attributes.Append(menuBoardTextAttr);
						menuBoardTextAttr = combosXmlDoc.CreateAttribute("menuboardtext");
						menuBoardTextAttr.Value = combo.menuBoardText.MenuBoardText;
						menuBoardTextNode.Attributes.Append(menuBoardTextAttr);
						textNode.AppendChild(menuBoardTextNode);
						comboNode.AppendChild(textNode);

						//COMBOITEMS Element
						comboItemsNode = combosXmlDoc.CreateElement("COMBOITEMS");
						foreach (ComboItem comboItem in combo.items)
						{
							try
							{
								//COMBOITEM Element
								comboItemNode = combosXmlDoc.CreateElement("COMBOITEM");
								comboItemAttr = combosXmlDoc.CreateAttribute("comboitemtype");
								comboItemAttr.Value = comboItem.ComboItemType.ToString();
								comboItemNode.Attributes.Append(comboItemAttr);
								comboItemAttr = combosXmlDoc.CreateAttribute("posid");
								comboItemAttr.Value = comboItem.PosId;
								comboItemNode.Attributes.Append(comboItemAttr);
								comboItemAttr = combosXmlDoc.CreateAttribute("name");
								comboItemAttr.Value = comboItem.Name;
								comboItemNode.Attributes.Append(comboItemAttr);
								comboItemAttr = combosXmlDoc.CreateAttribute("category");
								comboItemAttr.Value = comboItem.Category;
								comboItemNode.Attributes.Append(comboItemAttr);
								comboItemAttr = combosXmlDoc.CreateAttribute("subcategory");
								comboItemAttr.Value = comboItem.Subcategory;
								comboItemNode.Attributes.Append(comboItemAttr);
								comboItemAttr = combosXmlDoc.CreateAttribute("itemclassid");
								comboItemAttr.Value = comboItem.ItemClassId;
								comboItemNode.Attributes.Append(comboItemAttr);
								comboItemAttr = combosXmlDoc.CreateAttribute("parentitemclassid");
								comboItemAttr.Value = comboItem.ParentItemClassId;
								comboItemNode.Attributes.Append(comboItemAttr);
								comboItemAttr = combosXmlDoc.CreateAttribute("attributename");
								comboItemAttr.Value = comboItem.AttributeName;
								comboItemNode.Attributes.Append(comboItemAttr);
								comboItemAttr = combosXmlDoc.CreateAttribute("attributevalue");
								comboItemAttr.Value = comboItem.AttributeValue;
								comboItemNode.Attributes.Append(comboItemAttr);
								comboItemAttr = combosXmlDoc.CreateAttribute("pricelevel");
								comboItemAttr.Value = comboItem.PriceLevel;
								comboItemNode.Attributes.Append(comboItemAttr);
								comboItemAttr = combosXmlDoc.CreateAttribute("price");
								comboItemAttr.Value = comboItem.Price.ToString("##0.00");
								comboItemNode.Attributes.Append(comboItemAttr);

								comboItemsNode.AppendChild(comboItemNode);

								priceTotal += comboItem.Price;

							}
							catch (Exception ex)
							{
								Logger.Publish(NEXTEP.Log.LogLevel.Informational, "WriteComboXml - Error adding combo item: " + ex.InnerException);

								// if one combo item is invalid, do not create the combo
								allComboItemsValid = false;
								break;
							}
						}

						comboAttr = combosXmlDoc.CreateAttribute("price");
						comboAttr.Value = priceTotal.ToString("##0.00");

						// don't add the combo if the item data is invalid
						if (allComboItemsValid)
						{
							comboNode.Attributes.Append(comboAttr);
							rootNode.AppendChild(comboNode);
							comboNode.AppendChild(comboItemsNode);
							rootNode.AppendChild(comboNode);

							Logger.Publish(NEXTEP.Log.LogLevel.Informational, "WriteComboXml - Combo successfully added to combos.xml - id: " + combo.comboDefId.ToString());
						}
					}
					catch (Exception ex)
					{
						Logger.Publish(NEXTEP.Log.LogLevel.Informational, "WriteComboXml - Error adding combo: " + ex.InnerException);
					}
				}

				return combosXmlDoc.OuterXml;
			}
			catch (Exception ex)
			{
				Logger.Publish(NEXTEP.Log.LogLevel.Informational, "WriteComboXml - Error generating combos xml: " + ex.InnerException);
				Logger.Publish(NEXTEP.Log.LogLevel.Informational, "WriteComboXml - Resetting combos xml");
				return "<COMBOS />";
			}
		}

		public static XmlElement GetLocationCombosXml(string companyId, string locationIdentifier)
		{
			XmlElement combosXml = null;

			try
			{
				SqlConnection conn;
				if (companyId.Length == 3)//Mobile information
				{
					conn = Database.GetTransDBSqlConnectionByIdentifier(companyId);
				}
				else
				{
					conn = Database.GetTransDBSqlConnection(companyId);
				}

				using (conn)
				{

					SqlParameter prm = new SqlParameter("@LocationId", SqlDbType.VarChar)
					{
						Value = locationIdentifier
					};
					string xml = SqlHelper.ExecuteScalar(conn, CommandType.StoredProcedure, "OrderProcess_GetOrderProcessCombosXml", prm).ToString();
					XmlDocument doc = new XmlDocument();
					doc.LoadXml(xml);
					combosXml = doc.DocumentElement;
				}
			}
			catch (Exception ex)
			{
				Log.Logger.Publish(Log.LogLevel.Informational, $"Error retreiving combos for {companyId}: {locationIdentifier}");
				Log.Logger.Publish(Log.LogLevel.Informational, ex.Message);
			}

			return combosXml;
		}

		public static string RetrieveEnabledCombosXml(string combosXml)
		{
			StringBuilder builder = new StringBuilder();

			if (!string.IsNullOrWhiteSpace(combosXml))
			{
				XmlWriter comboWriter = CreateComboXmlWriter(builder);

				XmlNode list = GetCombosFromStringXml(combosXml);
				if (list != null)
				{
					list.WriteTo(comboWriter);
				}
				comboWriter.Close();
			}

			return builder.ToString();
		}

		public static string MergeCombosXml(XmlElement locationComboSet, XmlElement corpComboSet, bool firstSetIsFromLocation)
		{
			if (locationComboSet == null && corpComboSet == null)
			{
				return string.Empty;
			}
			else if (corpComboSet == null)
			{
				return locationComboSet.OuterXml;
			}
			else if (locationComboSet == null)
			{
				return corpComboSet.OuterXml;
			}
			else
			{
				StringBuilder mergedCombos = new StringBuilder("<COMBOS>");
				if (firstSetIsFromLocation)
				{
					mergedCombos.Append(MergeLocationWithCorpCombos(locationComboSet, corpComboSet));
				}
				else
				{
					mergedCombos.Append(MergeTwoCorpComboLists(locationComboSet, corpComboSet));
				}
				mergedCombos.Append("</COMBOS>");
				return mergedCombos.ToString();
			}
		}

		private static string MergeTwoCorpComboLists(XmlElement locationComboSet, XmlElement corpComboSet)
		{
			StringBuilder mergedCombos = new StringBuilder();
			XmlNodeList childComboNodes = locationComboSet.SelectNodes("/COMBOS/COMBO");
			XmlNodeList parentComboNodes = corpComboSet.SelectNodes("/COMBOS/COMBO");
			List<string> list = new List<string>();
			foreach (XmlElement node in childComboNodes)
			{
				list.Add(node.OuterXml);
			}

			foreach (XmlElement node in parentComboNodes)
			{
				list.Add(node.OuterXml);
			}
			// this assumes the duplicate combo nodes are identical
			list = list.Distinct().ToList();
			foreach (string node in list)
			{
				mergedCombos.Append(node);
			}

			return mergedCombos.ToString();
		}

		private static string MergeLocationWithCorpCombos(XmlElement locationComboSet, XmlElement corpComboSet)
		{
			StringBuilder mergedCombos = new StringBuilder();
			XmlNodeList locCombos = locationComboSet.SelectNodes("/COMBOS/COMBO[@iscorpcombo=\"false\"]");
			foreach (XmlElement combo in locCombos)
			{
				mergedCombos.Append(combo.OuterXml);
			}
			mergedCombos.Append(corpComboSet.InnerXml);
			return mergedCombos.ToString();
		}

		public static XmlElement GetCombosXmlFromString(string xmlString)
		{
			if (string.IsNullOrWhiteSpace(xmlString))
			{
				xmlString = "<COMBOS/>";
			}
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(xmlString);
			return doc.DocumentElement;
		}
	}
}
