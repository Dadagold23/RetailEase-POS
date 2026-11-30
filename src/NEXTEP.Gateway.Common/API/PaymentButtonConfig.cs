using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Common.Utilities;

namespace NEXTEP.Gateway.Common.API
{
	/// <summary>
	/// The POS Payment Button layout, colors, default button.
	/// </summary>
	public class PaymentButtonConfig
	{

		#region Constants

		// What audit notes to put in the database on an update.
		private const string _AUDIT_NOTES = "Updated POS Button Layout XML";

		// Default color.
		private const string _DEFAULT_COLOR = "0000FF";

		// Default button.
		private const string _DEFAULT_BUTTON = "TenderCredit";

		// Exception loading from database.
		private const string _EXCEPTION_JSON_LOAD = "Exception trying to load the JSON for the button layout from the database.";

		// Exception saving to database.
		private const string _EXCEPTION_JSON_SAVE = "Exception trying to save the JSON for the button layout.";

		// Throw this exception if we get a status code back of 0 from the database, indicating something went wrong.
		private const string _EXCEPTION_WRITE_CONFIG = "Exception trying to write the configuration to the database. Returned status code 0.";

		#endregion

		#region Private Properties
		// Utility for fetching data from the license server, database, etc.
		private PaymentButtonUtility _paymentButtonUtility;

		// Buttons as they are in the enum.
		private List<SaleButtonData> _enumButtonsList;

		// Metadata file for the buttons.
		private XmlDocument _metaButtonsXmlDoc;

		// The above XML document converted into a POCO object (plain old CLR object).
		private List<MetaData> _metaButtonsList;

		// Default button layout file.
		private XmlDocument _buttonLayoutDefault;

		// Button layout saved to the database.
		private XmlDocument _buttonLayoutDb;

		// The default button.
		private string _buttonIdDefault;

		// Buttons that are enabled, with their friendly names.
		private List<SaleButtonData> _filteredButtonList;

        private XmlDocument _discountDoc;

		private string _locationId;

		#endregion

		public XmlDocument PaymentButtonConfigXml { get; private set; }

		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="locationId"></param>
		public PaymentButtonConfig(string locationId)
		{
			_paymentButtonUtility = new PaymentButtonUtility(locationId);
			_locationId = locationId;
		}

		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="companyIdentifier">3 character company code</param>
		/// <param name="locationId"></param>
		/// <param name="themeIdentifier">Theme name</param>
		/// <param name="metaButtonDefaults">XML from paymentbuttons-metadata.xml</param>
		/// <param name="defaultButtonLayout">XML from paymentbuttons.xml</param>
		public PaymentButtonConfig(string companyIdentifier, string locationId, string themeIdentifier, string metaButtonDefaults, string defaultButtonLayout)
		{
			// Initialize properties.
			_paymentButtonUtility = new PaymentButtonUtility(locationId);
			_locationId = locationId;

			// Meta data file for the payment buttons.
			_metaButtonsXmlDoc = new XmlDocument();
			if (XmlUtility.IsValidXml(metaButtonDefaults))
			{
				_metaButtonsXmlDoc.LoadXml(metaButtonDefaults);
				_metaButtonsList = GetMetaData(_metaButtonsXmlDoc);
			}

			// Default button layout XML file.
			_buttonLayoutDefault = new XmlDocument();
			if (XmlUtility.IsValidXml(defaultButtonLayout))
			{
				_buttonLayoutDefault.LoadXml(defaultButtonLayout);
			}

			// What is saved previously in the database for the button layout.
			_buttonLayoutDb = _paymentButtonUtility.ReadPaymentButtonsXml();

			// Set the default button.
			_buttonIdDefault = GetDefaultButtonId(_buttonLayoutDefault, _buttonLayoutDb);

			// Default the list of sales buttons.
			_enumButtonsList = EnumToButtons();

            // Add one click discounts.
            _enumButtonsList.Add(CreateButton("TenderDiscount1", "Discount1", "Discount"));
            _enumButtonsList.Add(CreateButton("TenderDiscount2", "Discount2", "Discount"));
            _enumButtonsList.Add(CreateButton("TenderDiscount3", "Discount3", "Discount"));
            _enumButtonsList.Add(CreateButton("TenderDiscount4", "Discount4", "Discount"));
            _enumButtonsList.Add(CreateButton("TenderDiscount5", "Discount5", "Discount"));

            _discountDoc = _paymentButtonUtility.ReadDiscountXml();

            // We want to show more friendly names for the buttons, and filter the list
            // down to just what this customer has.
            SetNamesAndFilter(companyIdentifier, themeIdentifier);
		}

		/// <summary>
		/// Helper method to override the names with the friendly ones,
		/// and not show unused buttons.
		/// </summary>
		/// <param name="companyIdentifier"></param>
		/// <param name="themeIdentifier"></param>
		private void SetNamesAndFilter(string companyIdentifier, string themeIdentifier)
		{
			// KioskText file on the license server.
			var licenseServerKioskText = _paymentButtonUtility.DownloadKioskTextXml(companyIdentifier, themeIdentifier);

			// Kiosk text file in the database.
			var dbKioskText = _paymentButtonUtility.ReadKioskXml();

			// Override names to the friendly names.

			// 1. Use what is in the meta data file if we can.
			UseMetafileNames(_metaButtonsList, _enumButtonsList);

			// 2. Then, override that with what we find in the kiosk text on the license server.
			OverrideNames(_metaButtonsList, licenseServerKioskText, _enumButtonsList);

			// 3. Then, override that with what we find in the kiosk text for the database.
			OverrideNames(_metaButtonsList, dbKioskText, _enumButtonsList);

			// 4. Set the filtered list of buttons, and override generic button names.
			_filteredButtonList = CreateFilteredButtons(_enumButtonsList);
		}

		/// <summary>
		/// Return the default button ID from the configuration in the database,
		/// if available, or the default XML document.
		/// </summary>
		/// <param name="defaultLayout"></param>
		/// <param name="dbLayout"></param>
		/// <returns></returns>
		private static string GetDefaultButtonId(XmlDocument defaultLayout, XmlDocument dbLayout)
		{
			string result = _DEFAULT_BUTTON;
			if (XmlUtility.IsValidXmlDoc(dbLayout))
			{
				XmlElement rootElement = (XmlElement)dbLayout.ChildNodes[0];
				result = rootElement.GetAttribute("defaultbutton");
			}
			else if (XmlUtility.IsValidXmlDoc(defaultLayout))
			{
				XmlElement rootElement = (XmlElement)defaultLayout.ChildNodes[0];
				result = rootElement.GetAttribute("defaultbutton");
			}
			return result;
		}

        private string GetDiscountText(string id)
        {
            return ((XmlElement)_discountDoc.SelectSingleNode($"DISCOUNTS/DISCOUNT[@ID='{id}']"))?.GetAttribute("name");
        }

		/// <summary>
		/// Returns a JSON representation of the button layout for the UI.
		/// </summary>
		public string Load()
		{
			string json;

			try
			{
				// Pick the data in the database if it is there; otherwise, the default XML.
				XmlDocument chosenDocument = Pick(_buttonLayoutDb, _buttonLayoutDefault);

				// Override names in the XML document
				XmlNodeList nodes = chosenDocument.GetElementsByTagName("BUTTON");
				foreach (XmlNode node in nodes)
				{
					XmlElement element = (XmlElement) node;
					string id = element.GetAttribute("id");
                    string type = element.GetAttribute("type");
					if (!string.IsNullOrWhiteSpace(id))
					{
						// Check the filtered button list for button text first.
						// This one has text changes in the PAYMENT PROFILE.
						SaleButtonData data = GetButtonAndUpdateTitle(id);
						element.SetAttribute("title", data.Title);
                        if (element.HasChildNodes)
                        {
                            XmlElement discountElement = (XmlElement) node.SelectSingleNode("DISCOUNT");
                            if (discountElement != null)
                            {
                                string discountId = discountElement.GetAttribute("id");
                                if (!String.IsNullOrEmpty(discountId))
                                {
                                    // Set XML up like this:
                                    discountElement.InnerText = GetDiscountText(discountId);
                                }
                            }
                        }
					}
                }

				PaymentButtonConfigXml = chosenDocument;
				
				// Convert it to JSON.
				json = JsonUtility.XmlDocToJson(chosenDocument);
			}
			catch (Exception ex)
			{
				throw new Exception(_EXCEPTION_JSON_LOAD, ex);
			}

			return json;
		}

		public string GetDefaultButton()
		{
			return _buttonIdDefault;
		}

        private static XmlElement GetElement(string xml)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml);
            return doc.DocumentElement;
        }

        /// <summary>
        /// Tie discounts to specific buttons.
        /// </summary>
        /// <param name="doc"></param>
        public void AddDiscounts(XmlDocument doc)
        {
            XmlNodeList nodes = doc.SelectNodes("/PAYMENTBUTTONS/BUTTONGROUP/BUTTON[@type='Discount']");
            if (nodes.Count == 0)
            {
                nodes = doc.SelectNodes("/PAYMENTBUTTONS/BUTTONGROUP/BUTTON[@type='TenderDiscount']");
            }
            foreach (XmlNode node in nodes)
            {
                XmlElement element = (XmlElement)node;
                string attributeValue = element.GetAttribute("childxml");
                if (!string.IsNullOrEmpty(attributeValue))
                {
                    string discountXml = System.Net.WebUtility.HtmlDecode(attributeValue);


                    XmlElement newElement = doc.CreateElement("DISCOUNT");
                    string discountId = GetElement(discountXml).GetAttribute("id");
                    newElement.SetAttribute("id", discountId);

                    element.AppendChild(newElement);

                }
                if (element.HasAttribute("childxml"))
                {
                    element.RemoveAttribute("childxml");
                }
            }

        }

        /// <summary>
        /// Cleanup empty properties that are not needed.
        /// </summary>
        /// <param name="doc"></param>
        public void RemoveEmptyProperties(XmlDocument doc)
        {
            XmlNodeList nodes = doc.SelectNodes("/PAYMENTBUTTONS/BUTTONGROUP/BUTTON");
            foreach (XmlNode node in nodes)
            {
                XmlElement element = (XmlElement)node;
                if (String.IsNullOrEmpty(element.GetAttribute("childxml")))
                {
                    element.RemoveAttribute("childxml");
                }
                if (String.IsNullOrEmpty(element.GetAttribute("type")))
                {
                    element.RemoveAttribute("type");
                }
            }
        }


        /// <summary>
        /// Saves a JSON representation of the configuration back to the database.
        /// </summary>
        public void Save(string json, XmlNode speedPayNode, XmlNode cashDenomNode)
		{
			try
			{
				// Convert the JSON to XML.
				XmlDocument doc = JsonUtility.JsonToXmlDoc(json);
                XmlNode root = doc.DocumentElement;

                // Deserialize any additional XML that was put into the JSON
                if (doc != null)
                {
                    AddDiscounts(doc);
                    RemoveEmptyProperties(doc);
                }

                XmlNode cashDenomXML = doc.SelectSingleNode("/PAYMENTBUTTONS/CASHDENOM");
                XmlNode speedPayXml = doc.SelectSingleNode("/PAYMENTBUTTONS/SPEEDPAY");

				if(speedPayXml != null)
				{
					doc.DocumentElement?.RemoveChild(speedPayXml);
				}

				if(speedPayNode != null)
				{
					speedPayNode = doc.ImportNode(speedPayNode, true);
					doc.DocumentElement?.AppendChild(speedPayNode);
				}

                if(cashDenomXML != null)

                {
                    doc.DocumentElement?.RemoveChild(cashDenomXML);
                }

                if (cashDenomNode != null)
                {
                    cashDenomNode = doc.ImportNode(cashDenomNode, true);
                    doc.DocumentElement?.AppendChild(cashDenomNode);
                }

                // Update the XML.
                int returnValue = _paymentButtonUtility.UpdateButtonsXml(doc, _AUDIT_NOTES);

				// Check the return value. It returns 0 if there was an issue.
				if (returnValue == 0)
				{
					throw new Exception(_EXCEPTION_WRITE_CONFIG);
				}
			}
			catch (Exception ex)
			{
				throw new Exception(_EXCEPTION_JSON_SAVE, ex);
			}
		}

		/// <summary>
		/// Returns the XML from the database if it is valid; otherwise, the default XML.
		/// </summary>
		/// <param name="dbXml"></param>
		/// <param name="defaultXml"></param>
		private static XmlDocument Pick(XmlDocument dbXml, XmlDocument defaultXml)
		{
			XmlDocument result = dbXml;
			if (!XmlUtility.IsValidXmlDoc(result))
			{
				result = defaultXml;
			}
			return result;
		}

		/// <summary>
		/// Return the XML document converted to a list of data transfer objects.
		/// </summary>
		/// <param name="doc"></param>
		/// <returns></returns>
		private static List<MetaData> GetMetaData(XmlDocument doc)
		{
			List<MetaData> items = new List<MetaData>();
			XmlNodeList nodes = doc.GetElementsByTagName("BUTTON");
			foreach (XmlElement element in nodes)
			{
				MetaData dto = new MetaData
				{
					Id = element.GetAttribute("id"),
					DefaultColor = element.GetAttribute("defaultcolor"),
					DefaultText =  element.GetAttribute("defaulttext"),
					TextAttribute = element.GetAttribute("textattribute"),
					FlagAttribute = element.GetAttribute("flagattribute"),
					PaymentType = element.GetAttribute("paymenttype")
				};
				items.Add(dto);
			}
			return items;
		} 

		/// <summary>
		/// Loop through the enumerations and return back a DTO.
		/// </summary>
		private static List<SaleButtonData> EnumToButtons()
		{
			List<SaleButtonData> result = new List<SaleButtonData>();
			foreach (string name in Enum.GetNames(typeof(PaymentButtonType)))
			{
				result.Add(CreateButton(name, name));
			}
			return result;
		}

        private static SaleButtonData CreateButton(string id, string title)
        {
            return new SaleButtonData
            {
                Id = id,
                Color = _DEFAULT_COLOR,
                Title = title
            };
        }

        private static SaleButtonData CreateButton(string id, string title, string type)
        {
            return new SaleButtonData
            {
                Id = id,
                Color = _DEFAULT_COLOR,
                Title = title,
                Type = type
            };
        }

        /// <summary>
        /// Helper method to override the text on a particular POS sale button.
        /// </summary>
        /// <param name="saleButtons">The sales buttons are they are currently.</param>
        /// <param name="id">The id of the sale button to update.</param>
        /// <param name="newTitle">What its new friendly name should be.</param>
        /// <param name="newColor"></param>
        private static void OverrideName(IEnumerable<SaleButtonData> saleButtons, string id, string newTitle, string newColor = "")
		{
			// Search through all the buttons.
			foreach (SaleButtonData button in saleButtons)
			{
				// if the id matches ...
				if (button.Id == id)
				{
					button.OverrideTitle(newTitle);
					button.OverrideColor(newColor);
					break;
				}
			}
		}

		/// <summary>
		/// Override names with what is in the metadata file.
		/// </summary>
		/// <param name="metaData"></param>
		/// <param name="saleButtons"></param>
		private static void UseMetafileNames(
			List<MetaData> metaData,
			List<SaleButtonData> saleButtons)
		{
			// Foreach of the meta data elements.
			foreach (MetaData dto in metaData)
			{
				// See if that attribute name is specified.
				string id = dto.Id;
				string defaultText = dto.DefaultText;
				string defaultColor = dto.DefaultColor;

				OverrideName(saleButtons, id, defaultText, defaultColor);
			}
		}

		/// <summary>
		/// Override the names on all the POS sale buttons.
		/// </summary>
		/// <param name="metaData">XML found for the metadata file.</param>
		/// <param name="doc">XML that describes what the text should be for the buttons.</param>
		/// <param name="saleButtons">The sale buttons to update.</param>
		/// <returns></returns>
		private static void OverrideNames(
			List<MetaData> metaData,
			XmlDocument doc,
			List<SaleButtonData> saleButtons)
		{
			// Read through the KIOSTEXT data. See if we can get the friendly names from it.
			if (XmlUtility.IsValidXmlDoc(doc))
			{
				// Some older XML files call it EOSPAYMENT instead of payment.
				XmlNode node = doc.SelectSingleNode("//EOSPAYMENT");
				if (node == null)
				{
					node = doc.SelectSingleNode("//PAYMENT");
				}
				if (node != null) {
				// Read the first node. Should only be one.
					XmlElement element = (XmlElement)node;

					// Foreach of the meta data elements.
					foreach (MetaData dto in metaData)
					{
						// See if that attribute name is specified.
						string id = dto.Id;
						string attributeName = dto.TextAttribute;

						// If it is specified, see if it is in the KIOSKTEXT XML
						if (element.HasAttribute(attributeName))
						{
							// if it is in the XML, get the new text to use
							string newText = element.GetAttribute(attributeName);

							// Update the sales button text.
							OverrideName(saleButtons, id, newText);
						}
					}

				}
			}
		}

		/// <summary>
		/// Return a single button by its id.
		/// </summary>
		/// <param name="id"></param>
		/// <param name="overrideTitle"></param>
		/// <returns></returns>
		private SaleButtonData GetButtonAndUpdateTitle(string id, string overrideTitle="")
		{
			SaleButtonData result = null;
			foreach (SaleButtonData button in _enumButtonsList)
			{
				if (button.Id == id)
				{
					if (!string.IsNullOrWhiteSpace(overrideTitle))
					{
						button.Title = overrideTitle;
					}
					result = button;
				}
				
			}
			return result;
		}

		/// <summary>
		/// Return the sale buttons they have configured in their TM as not set to false.
		/// </summary>
		/// <returns></returns>
		public List<SaleButtonData> CreateFilteredButtons(List<SaleButtonData> enumButtonList)
		{
			List<SaleButtonData> result = new List<SaleButtonData>();
			XmlDocument doc = _paymentButtonUtility.ReadTransactionManagerXml();

			// Enable all non-tenders.
			foreach (MetaData dto in _metaButtonsList)
			{
				if (!dto.Id.StartsWith("Tender"))
				{
					dto.Enabled = true;
				}
			}

			// For tenders, if they don't have a PAYMENT profile... enable all tenders.
			if (!XmlUtility.IsValidXmlDoc(doc))
			{
				// Enable all tenders
				foreach (MetaData dto in _metaButtonsList)
				{
					// If the tag starts with tender and not tender generic,
					// it is automatically enabled.
					if (dto.Id.StartsWith("Tender") && (!dto.Id.StartsWith("TenderGeneric")))
					{
						dto.Enabled = true;
					}
				}
			}
			else
			{
				// If they have a PAYMENT profile... enable the buttons they have specifically.
				XmlNodeList tenderNodes = doc.SelectNodes("//TENDER"); 
				if (tenderNodes != null)
				{
					foreach (XmlNode tenderNode in tenderNodes)
					{
						// For tenders, check the attributes on the tender node.
						XmlAttributeCollection attributes = tenderNode.Attributes;
						if (attributes != null)
						{
							foreach (XmlAttribute attribute in attributes)
							{
								string name = attribute.Name;
								string value = attribute.Value;
								foreach (MetaData dto in _metaButtonsList)
								{
									if (dto.FlagAttribute == name)
									{
										if (value == "true")
										{
											// If it is enabled in the meta data file, flag it as enabled.
											dto.Enabled = true;
										}
									}
								}
							}
						}

						// For generics, check the child nodes on the tender node.
						XmlNodeList childNodes = tenderNode.ChildNodes;
						if (childNodes.Count >= 1)
						{
							foreach (XmlNode node in childNodes)
							{
								try
								{
									XmlElement element = (XmlElement)node;

									bool matches = element.Name.Equals("GENERIC",
									StringComparison.InvariantCultureIgnoreCase);
									if(matches)
									{
										var genericPaymentType = element.GetAttribute("paymenttype");
										var isEnabled = element.GetAttribute("enabled");
										var genericPaymentName = element.GetAttribute("name");

										if(isEnabled == "true")
										{
											foreach(MetaData dto in _metaButtonsList)
											{
												if(dto.PaymentType == genericPaymentType)
												{
													// If it is enabled in the meta data file, flag it as enabled.
													dto.Enabled = true;

													// Also, update the text.
													dto.GenericText = genericPaymentName;
												}
											}
										}
									}
								}
								catch(InvalidCastException)
								{
									
								}
							}
						}
					}
				}
			}

			// Iterate through all the enabled buttons ...
			Locations location = Locations.GetLocation(_locationId);
			string caFirstNationType = PaymentButtonType.CaFirstNation.GetDescription();
			foreach (MetaData dto in _metaButtonsList)
			{
				//Dont use CaFirstNation button if location is not Canadian
				if (dto.Id == caFirstNationType && !location.Country.Equals("CA"))
				{
					continue;
				}

				if (dto.Enabled)
				{
					// Add them to the list.
					SaleButtonData newButton = GetButtonAndUpdateTitle(dto.Id, dto.GenericText);
					if (newButton != null)
					{
						result.Add(newButton);
					}
					
				}
			}

			return result;
			
		}

		/// <summary>
		/// Return a dictionary of the buttons.
		/// </summary>
		/// <returns></returns>
		public Dictionary<string, string> GetDictionaryButtons()
		{
			Dictionary<string, string> result = new Dictionary<string, string>();
			foreach (SaleButtonData dto in _filteredButtonList)
			{
				if (dto.Id != "Blank")
				{
					// Sometimes customers name multiple buttons the same thing.
					// When this happens, we want to be able to tell them apart.
					if (result.ContainsValue(dto.Title))
					{
						result.Add(dto.Id, dto.Title + "(" + dto.Id + ")");
					}
					else
					{
						result.Add(dto.Id, dto.Title);
					}
				}
			}
			// Return the sorted dictionary.
			return result.OrderBy(x => x.Value).ToDictionary(x => x.Key, x => x.Value);
		}


		/// <summary>
		/// Return a simple JSON style string for all the available buttons.
		/// </summary>
		/// <returns></returns>
		public string GetAllButtonsAsJson()
		{
			StringBuilder result = new StringBuilder();

			// New object with array called 'buttons'.
			result.Append(@"{ ""buttons"": [");
			int count = _enumButtonsList.Count;
			int index = 0;
			foreach (SaleButtonData button in _enumButtonsList)
			{
				// Add a single button to the JSON.
				string buttonString = Serialize(button);
				result.Append(buttonString);

				// Add commas between items for proper JSON.
				if (index < (count - 1))
				{
					result.Append(",");
				}
				index++;
			}
			// End of array and end of the object.
			result.Append("]}");
			return result.ToString();
		}


		/// <summary>
		/// Return a simple JSON style string for the filtered buttons
		/// </summary>
		/// <returns></returns>
		public string GetFilteredButtonsAsJson()
		{
			StringBuilder result = new StringBuilder();

			// New object with array called 'buttons'.
			result.Append(@"{ ""buttons"": [");
			int count = _filteredButtonList.Count;
			int index = 0;
			foreach (SaleButtonData button in _filteredButtonList)
			{
				// Add a single button to the JSON.
				string buttonString = Serialize(button);
				result.Append(buttonString);

				// Add commas between items for proper JSON.
				if (index < (count - 1))
				{
					result.Append(",");
				}
				index++;
			}
			// End of array and end of the object.
			result.Append("]}");
			return result.ToString();
		}


        /// <summary>
        /// Return a JSON style string for the discounts.
        /// </summary>
        /// <returns></returns>
        public string GetDiscountsAsJson()
        {
            if (_discountDoc == null || _discountDoc.SelectNodes("DISCOUNTS/DISCOUNT").Count == 0)
            {
                return "";
            }

            StringBuilder result = new StringBuilder();
            result.Append(@"[");
            foreach (XmlElement discountElement in _discountDoc.SelectNodes("DISCOUNTS/DISCOUNT"))
            {
                // Add a single button to the JSON.
                string key = discountElement.GetAttribute("ID");
                string val = discountElement.GetAttribute("name");
                string obj = "{\"key\": \"" + key + "\", \"val\": \"" + val.Replace("\"", "") + "\"},";

                result.Append(obj);
            }
            result.Length -= 1;
            // End of array and end of the object.
            result.Append("]");
            return result.ToString();
        }

        /// <summary>
        /// Serialize a single sales button to JSON.
        /// </summary>
        /// <param name="button"></param>
        /// <returns></returns>
        private static string Serialize(SaleButtonData button)
		{
			MemoryStream stream = new MemoryStream();
			DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(SaleButtonData));
			ser.WriteObject(stream, button);
			stream.Position = 0;
			StreamReader sr = new StreamReader(stream);
			return sr.ReadToEnd();
		}

		#region Data transfer objects
		// These data transfer objects help get data out of the XML or JSON and into
		// a plain old CLR Object (POCO) so we can easily manipulate the values.

		/// <summary>
		/// Used for getting the button layout from the JSON.
		/// </summary>
		[DataContract]
		public class ButtonLayoutData
		{
			// The root element of the payment buttons.
			[DataMember(Name = "PAYMENTBUTTONS")]
			public PaymentButtonLayoutData PaymentButtonLayout;

			public ButtonLayoutData()
			{
				PaymentButtonLayout = new PaymentButtonLayoutData();
			}
		}

		/// <summary>
		/// Data transfer object for the whole button layout, with default button
		/// and button groups.
		/// </summary>
		[DataContract]
		public class PaymentButtonLayoutData
		{
			[DataMember(Name = "@defaultbutton")]
			public string DefaultButton;

			[DataMember(Name = "BUTTONGROUP")]
			public IList<SaleButtonData> ButtonGroup;

			public PaymentButtonLayoutData()
			{
				DefaultButton = "";
				ButtonGroup = new List<SaleButtonData>();
			}
		}

		/// <summary>
		/// Data transfer object for a single sales button.
		/// </summary>
		[DataContract]
		public class SaleButtonData
		{
			[DataMember]
			public string Id;

            [DataMember]
            public string Type;

            [DataMember]
			public string Title;

			[DataMember]
			public string Color;

            [DataMember]
            public string ChildXml;


            /// <summary>
            /// Override the title with a new title.
            /// </summary>
            /// <param name="newTitle"></param>
            public void OverrideTitle(string newTitle)
			{
				if (!string.IsNullOrWhiteSpace(newTitle))
				{
					Title = newTitle;
				}
			}

			/// <summary>
			/// Override the color with a new color
			/// </summary>
			/// <param name="newColor"></param>
			public void OverrideColor(string newColor)
			{
				if (!string.IsNullOrWhiteSpace(newColor))
				{
					// 6 hex digits
					if (newColor.Length == 6)
					{
						Color = newColor;
					}
				}
			}
		}

		/// <summary>
		/// Data transfer object for the data in paymentbuttons-metadata.xml.
		/// </summary>
		public class MetaData
		{
			public string Id;
            public string Type;
			public string TextAttribute;
			public string DefaultText;
			public string DefaultColor;

			// For filtering
			public string FlagAttribute;
			public string PaymentType;
			public bool Enabled;

			// Text found in the PAYMENT PROFILE
			public string GenericText;
		}
		#endregion
	}
}
