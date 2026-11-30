using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Xml;
using NEXTEP.Log;


namespace NEXTEP.Gateway.OrderProcess.Item
{
	public class ItemCollection : SortedDictionary<string, Item>
	{
		private OrderProcess _orderProcess;
		private bool _isLoaded;

		private Dictionary<int, Item> _itemsById;

		/// <summary>
		/// Creates a new ItemCollection object
		/// </summary>
		/// <param name="orderProcess"></param>
		public ItemCollection(OrderProcess orderProcess)
		{
			_orderProcess = orderProcess;
		}

		
		#region Properties

		/// <summary>
		/// Gets or sets the reference to the OrderProcess instance.
		/// </summary>
		protected OrderProcess OrderProcess
		{
			get { return _orderProcess; }
			set { _orderProcess = value; }
		}

		/// <summary>
		/// Gets or sets whether the collection has been loaded. Returns true if the Load method has been called at least once.
		/// </summary>
		public bool IsLoaded
		{
			get { return _isLoaded; }
			set { _isLoaded = value; }
		}

		#endregion

		#region Internal Methods

		/// <summary>
		/// Will Delete all items from this order process.
		/// </summary>
		internal void DeleteAllItems()
		{
			using (SqlConnection con = new SqlConnection(OrderProcess.ConnectionString))
			{
				con.Open();
				//first delete the existing values since the object structure was loaded up from an XML file 
				//and the xml did not contain an OrderProcessId on the ITEMS element. 
				SqlCommand cmd = new SqlCommand("OrderProcess_DeleteAllItemsForOrderProcess", con);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = OrderProcess.OrderProcessId;
				cmd.ExecuteNonQuery();
				con.Close();
			}

			Clear();
		}

		/// <summary>
		/// Will Delete all items from this order process.
		/// </summary>
		internal void DeleteAllItemsThatHaveAParent()
		{
			using (SqlConnection con = new SqlConnection(OrderProcess.ConnectionString))
			{
				con.Open();
				//first delete the existing values since the object structure was loaded up from an XML file 
				//and the xml did not contain an OrderProcessId on the ITEMS element. 
				SqlCommand cmd = new SqlCommand("OrderProcess_DeleteAllItemsThatHaveParent", con);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = OrderProcess.OrderProcessId;
				cmd.ExecuteNonQuery();
				con.Close();
			}
		}

		/// <summary>
		/// Will Delete all items from this order process if the parent order process has an item with the same posid.
		/// </summary>
		internal void DeleteAllItemsWherePOSIDExistInParent()
		{
			using (SqlConnection con = new SqlConnection(OrderProcess.ConnectionString))
			{
				con.Open();
				//first delete the existing values since the object structure was loaded up from an XML file 
				//and the xml did not contain an OrderProcessId on the ITEMS element. 
				SqlCommand cmd = new SqlCommand("OrderProcess_DeleteAllItemsWherePOSIDExistsInParent", con);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = OrderProcess.OrderProcessId;
				cmd.ExecuteNonQuery();
				con.Close();
			}
		}

		/// <summary>
		/// Move all items from this order process to the passed in order process.
		/// </summary>
		/// <param name="newOrderProcessId"></param>
		internal void MoveItemsToOrderProcess(Guid newOrderProcessId)
		{
			using (SqlConnection con = new SqlConnection(OrderProcess.ConnectionString))
			{
				con.Open();
				//first delete the existing values since the object structure was loaded up from an XML file 
				//and the xml did not contain an OrderProcessId on the ITEMS element. 
				SqlCommand cmd = new SqlCommand("OrderProcess_MoveItemsToOrderProcess", con);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.Add("@FromOrderProcessId", SqlDbType.UniqueIdentifier).Value = OrderProcess.OrderProcessId;
				cmd.Parameters.Add("@ToOrderProcessId", SqlDbType.UniqueIdentifier).Value = newOrderProcessId;
				cmd.ExecuteNonQuery();
				con.Close();
			}

			//no more items
			Clear();
		}

		/// <summary>
		/// Copy all items from this order process to the passed in order process.
		/// </summary>
		internal void CopyItemsToOrderProcess(Guid destinationOrderProcessId)
		{
			using (SqlConnection con = new SqlConnection(OrderProcess.ConnectionString))
			{
				con.Open();
				//first delete the existing values since the object structure was loaded up from an XML file 
				//and the xml did not contain an OrderProcessId on the ITEMS element. 
				SqlCommand cmd = new SqlCommand("OrderProcess_CopyOrderProcess", con);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.Add("@SourceOrderProcessId", SqlDbType.UniqueIdentifier).Value = OrderProcess.OrderProcessId;
				cmd.Parameters.Add("@DestOrderProcessId", SqlDbType.UniqueIdentifier).Value = destinationOrderProcessId;
				cmd.ExecuteNonQuery();
			}
		}

		#endregion

		/// <summary>
		/// 
		/// </summary>
		/// <param name="posid"></param>
		/// <param name="price"></param>
		/// <param name="enabled"></param>
		public void UpdateItemByPOSID(string posid, decimal price, bool enabled)
		{
			using (SqlConnection con = new SqlConnection(OrderProcess.ConnectionString))
			{
				con.Open();
				//first delete the existing values since the object structure was loaded up from an XML file 
				//and the xml did not contain an OrderProcessId on the ITEMS element. 
				SqlCommand cmd = new SqlCommand("OrderProcess_UpdateItemByPOSID", con);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = OrderProcess.LocationId;
				cmd.Parameters.Add("@Posid", SqlDbType.VarChar, 50).Value = posid;
				cmd.Parameters.Add("@Enabled", SqlDbType.Bit).Value = enabled ? 1 : 0;
				cmd.Parameters.Add("@Price", SqlDbType.Money).Value = price;
				cmd.ExecuteNonQuery();
				con.Close();
			}
		}

		#region ICollection Members

		public void Deserialize(string xml)
		{
			try
			{
				//remove all items if deserializing from xml
				this.Clear();

				//load the xml up into a document for searching.
				XmlReaderSettings settings = new XmlReaderSettings();
				settings.IgnoreComments = true;
				XmlReader reader = XmlReader.Create(new StringReader(xml), settings);

				Item item = null;
				Text text = null;
				UOM uom = null;
				UDF udf = null;
				Recipe recipe = null;
				Upsell upsell = null;
				SuggestedModifier suggestedMod = null;
				bool deserializeId = false;
				Price price = null;
				string savedXml;

				// Loop through the nodes.
				while (reader.Read())
				{
					if (!reader.IsStartElement())
					{
						continue;
					}

					switch (reader.Name)
					{
						case "ITEMS":
							if (reader.GetAttribute("order-process-id") != null && reader.GetAttribute("order-process-id").Length > 0)
							{
								Guid orderProcessId = new Guid(reader.GetAttribute("order-process-id"));
								if (orderProcessId != OrderProcess.OrderProcessId)
								{
									Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Order Process ID doesn't match. XML's Id: " + orderProcessId + ", ActualID: " + OrderProcess.OrderProcessId);
									//throw new Exception("Order Process ID doesn't match. XML's Id: " + orderProcessId + ", ActualID: " + OrderProcess.OrderProcessId);
									//_deleteOnSave = true;
								}
								else
								{
                                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Order Process ID: " + OrderProcess.OrderProcessId + " received for deserializing");
								}
							}
							else
							{
                                //Order Process ID does not exist. This should never happen. Log error and raise exception
                                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Order Process ID does not exist in items.xml. An old items.xml must have been uploaded!");
								// throw new Exception("Order Process ID does not exist in items.xml. An old items.xml must have been uploaded. Not saving!");
							}

							DateTime passedTimeStamp = DateTime.MinValue;
							if (reader.GetAttribute("timestamp") != null && reader.GetAttribute("timestamp").Length > 0)
							{
								passedTimeStamp = DateTime.Parse(reader.GetAttribute("timestamp"));
							}
							else
							{
                                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "No timestamp was passed in the items.xml to deserialize. This should not happen!");
							}

							//if there is a saved copy then check the timestamp on that version. This is for informational use only
							if (passedTimeStamp > DateTime.MinValue && NEXTEP.Gateway.OrderProcess.OrderProcess.DoesSavedCopyExistsForLocation(OrderProcess.CurrentCompany, OrderProcess.LocationId, OrderProcess.LocationMenuId))
							{
								//check if the xml for the saved copy matches the xml that was sent down.
								//this should have been checked already in the menumanagement methods....

								//get the saved copies xml file
								DataTable dtItems = NEXTEP.Gateway.OrderProcess.OrderProcess.LoadLocationMenus(OrderProcess.CurrentCompany, OrderProcess.LocationId, true, OrderProcess.LocationMenuId);
								if (dtItems.Rows.Count > 0)
								{
									savedXml = dtItems.Rows[0]["itemsXml"].ToString();
									XmlDocument savedDoc = new XmlDocument();
									savedDoc.LoadXml(savedXml);

									if (xml == savedXml)
									{
                                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Saved copy deserialize, items.xml matched. Deserialize should not have been called. Checking timestamps.");
									}
									else
									{
                                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Saved copy deserialize, but items.xml files did not match. Checking timestamps.");
									}

									DateTime savedTimeStamp;
									XmlNode node = savedDoc.SelectSingleNode("ITEMS");
									if (node != null && node.Attributes["timestamp"] != null && DateTime.TryParse(savedDoc.SelectSingleNode("ITEMS").Attributes["timestamp"].Value, out savedTimeStamp))
									{
										if (passedTimeStamp > savedTimeStamp)
										{
                                            //this shouldn't happen
                                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "The items.xml to deserialize has a newer timestamp than the saved copy. deserialize time: " + passedTimeStamp.ToString("yyyy-MM-dd hh:mm:ss.ffff"));
										}
										else if (passedTimeStamp.Equals(savedTimeStamp))
										{
                                            //they match, but that could mean that a local change was passed up. log this!
                                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "The items.xml to deserialize is the same time as the timestamp in the saved copy. Time: " + savedTimeStamp.ToString("yyyy-MM-dd hh:mm:ss.ffff"));
										}
										else
										{
                                            //passed time stamp was in the past. The saved time is newer.Log this case and go ahead and pull the items from the passed
                                            //this case could happen if multiple publishes happened before the first publish came back
                                            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "The items.xml to deserialize is older than the timestamp in the saved copy. deserialize Time: " + passedTimeStamp.ToString("yyyy-MM-dd hh:mm:ss.ffff"));
										}
									}
									else
									{
                                        Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "No timestamp exists in the saved copy. This should not happen!");
									}
								}
								else
								{
                                    Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "No saved items.xml found. This should not happen!");
								}
							}
							else
							{
								//no saved copy exists. nothing to log.
							}
							break;
						case "ITEM":
							if (item != null)
							{
								//add the previous item
								if (item.Identifier == null || item.Identifier.Length == 0)
								{
									item.Identifier = item.POSId;
								}

								if (!base.ContainsKey(item.Identifier))
								{
									base.Add(item.Identifier, item);
								}
							}
							item = new Item(_orderProcess);
							item.Deserialize(reader, deserializeId);
							break;
						case "DETAIL":
							item.Deserialize(reader, deserializeId);
							break;
						case "TEXT":
							break;
						case "BUTTONTEXT":
						case "RECEIPTTEXT":
						case "POSTEXT":
						case "KITCHENTEXT":
						case "DESCRIPTION":
						case "MENUBOARDDESCRIPTION":
						case "MENUBOARDTEXT":
							text = new Text(_orderProcess);
							text.Deserialize(reader, false);
							text.ParentItem = item;
							if (item.Texts.ContainsKey(text.Type))
							{
								if (item.Texts[text.Type].ContainsKey(text.LanguageId))
								{
									break;
								}
								else
								{
									item.Texts[text.Type].Add(text.LanguageId, text);
								}
							}
							else
							{
								SortedDictionary<string, Text> textLang = new SortedDictionary<string, Text>();
								textLang.Add(text.LanguageId, text);
								item.Texts.Add(text.Type, textLang);
							}
							break;
						case "UNITOFMEASURE":
							uom = new UOM(_orderProcess);
							uom.Deserialize(reader, false);
							item.UOMs.Add(uom);
							uom.ParentItem = item;
							break;
						case "UDF":
							udf = new UDF(_orderProcess);
							udf.Deserialize(reader, false);
							if (item.UDFs.ContainsKey(udf.Number))
								break;
							item.UDFs.Add(udf.Number, udf);
							udf.ParentItem = item;
							break;
						case "RECIPE":
							recipe = new Recipe(_orderProcess, item);
							recipe.Deserialize(reader, false);
							item.UpdateRecipe(recipe.ItemIdentifier, recipe.UseQuantity, null);
							//item.Recipies.Add(recipe);
							//recipe.ParentItem = item;
							break;
						case "UPSELL":
							upsell = new Upsell(_orderProcess, item);
							upsell.Deserialize(reader, false);
							item.UpdateUpsell(upsell.ItemIdentifier, null);
							break;
						case "SUGGESTED":
							suggestedMod = new SuggestedModifier(_orderProcess, item);
							suggestedMod.Deserialize(reader, false);
							item.UpdateSuggestedMod(suggestedMod.ItemIdentifier, null);
							break;
						case "ATTRIBUTE":
							Attribute att = new Attribute(_orderProcess, null);
							att.Deserialize(reader, false);
							item.UpdateAttribute(att.Name, att.Value, att.NutritionalInfoId);

							break;
						case "PRICELEVEL":
							price = new Price(_orderProcess);
							price.Deserialize(reader, false);
							if (item.Prices.Count == 1 && item.Prices.ContainsKey(""))
							{
								item.Prices.Remove("");
							}

							if (item.Prices.ContainsKey(price.Name))
							{
								item.Prices.RemovePrice(price.Name);
							}
							item.Prices.Add(price.Name, price);
							price.ParentItem = item;
							break;
						case "PRICETEXT":
							price.Deserialize(reader, false);
							break;
					   case "INVENTORY":
							item.Deserialize(reader, deserializeId);
							break;
					}
				}

				//add the last item
				if (item != null)
				{
					if (item.Identifier == null || item.Identifier.Length == 0)
					{
						item.Identifier = item.POSId;
					}

					//last one wins
					if (this.ContainsKey(item.Identifier))
					{
                        Common.API.Logger.Publish( LogLevel.Informational, "Item already exist. removing: " + this[item.Identifier].ToString() + ", ADDING: " + item.ToString());
						base.Remove(item.Identifier);
					}

					base.Add(item.Identifier, item);
				}
			}
			catch (Exception ex)
			{
                Common.API.Logger.Publish(ex);
				throw new Exception("Error on deserialize", ex);
			}
		}

		public string Serialize(bool serializeNew)
		{
			//loop through the tree of items to create the xml
			XmlWriterSettings settings = new XmlWriterSettings();
			settings.OmitXmlDeclaration = true;
			StringWriterWithEncoding stringWriter = new StringWriterWithEncoding(Encoding.UTF8);
			XmlWriter writer = XmlWriter.Create(stringWriter, settings);

			writer.WriteStartElement("ITEMS");

			Guid orderProcessidToWrite;
			//for saved copies, always write the non saved copy id to the xml file
			if (OrderProcess.IsSavedCopy)
			{
				orderProcessidToWrite = OrderProcess.NonSavedCopyOrderProcess.OrderProcessId;
			}
			else
			{
				//this is not a saved copy. write out its OPId, This should really not happen though since only saved copies should be published down to locations
				orderProcessidToWrite = _orderProcess.OrderProcessId;
			}

			//this attribute is required and will be used to parsing the xml back out.
			writer.WriteAttributeString("order-process-id", orderProcessidToWrite.ToString());

			//add a timestamp that can be used to compare old saved copies being sent up.
			writer.WriteAttributeString("timestamp", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss.ffff"));

			SerializeItems(writer, true, serializeNew);

			writer.WriteEndElement(); //end ITEMS

			writer.Flush();
			writer.Close();

			stringWriter.Close();

			return stringWriter.ToString();
		}

		public string Serialize()
		{
			return Serialize(false);
		}

		private void SerializeItems(XmlWriter writer, bool serializeParent, bool serializeNew)
		{
			foreach (Item item in this.Values)
			{
				//get the parent to force the isoverride property to be set.
				Item parent = item.Parent;

				// Don't serializes suppressed items!
				if (!item.IsSuppressed)
				{
					//don't write out unsaved records. Only serialize what is in the database
					//don't write out records that are overridden at a child level
					if ((!serializeNew && item.IsNewRecord) || item.IsOverridden)
					{
						//write out the original item if this saved item was never commited
						if (item.IsNewRecord && item.Save_OriginalItem != null && item.Save_OriginalItem.IsOverridden)
						{
							item.Save_OriginalItem.Serialize(writer);
						}

						continue;
					}
					item.Serialize(writer);
				}
			}
			
			//first serialize all non saved copy
			if (OrderProcess.NonSavedCopyOrderProcess != null)
			{
				OrderProcess.NonSavedCopyOrderProcess.Items.SerializeItems(writer, false, serializeNew);
			}

			//then all parent items (recursive)
			if (OrderProcess.ParentOrderProcess != null && serializeParent)
			{
				OrderProcess.ParentOrderProcess.Items.SerializeItems(writer, true, serializeNew);
			}
		}

		/// <summary>
		/// Saves each item and all it's children objects.
		/// </summary>
		/// <param name="connection">The Sql connection instance to access the database.</param>
		/// <param name="transaction"></param>
		/// <param name="timeStamp">The time stamp to be dropped in the records.</param>
		public void Save(string connectionString, DateTime timeStamp)
		{
            foreach (Item item in this.Values)
            {
                SaveItem(connectionString, timeStamp, item);
            }
        }

		public void SaveItem(string connectionString, DateTime timeStamp, Item item)
		{
            // Switch failsafe to avoid issues if problem found with new logic. 
            bool useNew = true;
            if (useNew)
            {
                SaveItemNew(connectionString, timeStamp, item);
            }
            else
            {
                SaveItemOld(connectionString, timeStamp, item);
            }


		}

        public void SaveItemOld(string connectionString, DateTime timeStamp, Item item)
        {
            // Don't save suppressed items that do not have a parent. This makes no sense. Just whack the item from the db.
            if (item.IsSuppressed && item.Parent == null && !item.ContainingOrderProcess.IsSavedCopy)
            {
                item.Delete(connectionString);
                return;
            }

            item.Save(connectionString, OrderProcess.OrderProcessId, typeof(Guid), timeStamp);
            
            foreach (Price price in item.Prices.Values)
            {
                price.Save(connectionString, item.IntId, typeof(int?), timeStamp);
            }

            foreach (UDF udf in item.UDFs.Values)
            {
                udf.Save(connectionString, item.IntId, typeof(int?), timeStamp);
            }

            foreach (UOM uom in item.UOMs)
            {
                uom.Save(connectionString, item.IntId, typeof(int?), timeStamp);
            }

            foreach (Media media in item.Media.Values)
            {
                media.Save(connectionString, item.IntId, typeof(int?), timeStamp);
            }
            foreach (SortedDictionary<string, Text> textLang in item.Texts.Values)
            {
                foreach (Text text in textLang.Values)
                {
                    text.Save(connectionString, item.IntId, typeof(int?), timeStamp);
                }
            }

            foreach (Recipe recipe in item.GetRecipes(true).Values)
            {
                recipe.Save(connectionString, item.IntId, typeof(int?), timeStamp);
            }

            foreach (Upsell upsell in item.GetUpsells(true).Values)
            {
                upsell.Save(connectionString, item.IntId, typeof(int?), timeStamp);
            }

            foreach (SuggestedModifier suggestedMod in item.GetSuggestedMods(true).Values)
            {
                suggestedMod.Save(connectionString, item.IntId, typeof(int?), timeStamp);
            }

            foreach (Attribute att in item.GetAttributes(true).Values)
            {
                att.Save(connectionString, item.IntId, typeof(int?), timeStamp);
            }
        }

        public void SaveItemNew(string connectionString, DateTime timeStamp, Item item)
        {
            // Don't save suppressed items that do not have a parent. This makes no sense. Just whack the item from the db.
            if (item.IsSuppressed && item.Parent == null && !item.ContainingOrderProcess.IsSavedCopy)
            {
                item.Delete(connectionString);
                return;
            }

            //Save Item first to get item int id. 
            item.Save(connectionString, OrderProcess.OrderProcessId, typeof(Guid), timeStamp);

            //Build datatables to save
            DataTable dtPrices = InstantiatePriceDatatable();
            foreach (Price price in item.Prices.Values)
            {
                price.AddDataRow(item.IntId, dtPrices);
            }

            //This is old save methodology but neither of these should have anything. Per Joe. 
            foreach (UDF udf in item.UDFs.Values)
            {
                udf.Save(connectionString, item.IntId, typeof(int?), timeStamp);
            }

            foreach (UOM uom in item.UOMs)
            {
                uom.Save(connectionString, item.IntId, typeof(int?), timeStamp);
            }

            //back to new way. Just incase its the same order its always been.
            DataTable dtMedias = InstantiateMediaDataTable();
            foreach (Media media in item.Media.Values)
            {
                media.AddDataRow(item.IntId, dtMedias);
            }

            DataTable dtTexts = InstantiateTextDatatable();
            foreach (SortedDictionary<string, Text> textLang in item.Texts.Values)
            {
                foreach (Text text in textLang.Values)
                {
                    text.AddDataRow(item.IntId, dtTexts);
                }
            }

            DataTable dtRecipes = InstantiateRecipeDatatable();
            foreach (Recipe recipe in item.GetRecipes(true).Values)
            {
                recipe.AddDataRow(item.IntId, dtRecipes);
            }

            DataTable dtUpsells = InstantiateUpsellDatatable();
            foreach (Upsell upsell in item.GetUpsells(true).Values)
            {
                upsell.AddDataRow(item.IntId, dtUpsells);
            }

            DataTable dtSuggestedMod = InstantiateSuggestedModDatatable();
            foreach (SuggestedModifier suggestedMod in item.GetSuggestedMods(true).Values)
            {
                suggestedMod.AddDataRow(item.IntId, dtSuggestedMod);
            }

            DataTable dtAttributes = InstantiateAttributeDatatable();
            foreach (Attribute att in item.GetAttributes(true).Values)
            {
                att.AddDataRow(item.IntId, dtAttributes);
            }

            SaveItemToDataBase(dtPrices, dtMedias, dtTexts, dtRecipes, dtUpsells, dtSuggestedMod, dtAttributes, connectionString);
            
        }

        private void SaveItemToDataBase(DataTable dtPrices, DataTable dtMedias, DataTable dtText, DataTable dtReceipe, DataTable dtUpsells, DataTable dtSuggestedMod, DataTable dtAttributes, string connectionString)
        {
            string sp = "OrderProcess_SaveItem";
            SqlConnection connection = new SqlConnection(connectionString);            
            SqlCommand cmd = new SqlCommand(sp, connection);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = new SqlParameter();
            cmd.Parameters.Add("@PriceData", SqlDbType.Structured).Value = dtPrices;
            cmd.Parameters.Add("@MediaData", SqlDbType.Structured).Value = dtMedias;
            cmd.Parameters.Add("@TextData", SqlDbType.Structured).Value = dtText;
            cmd.Parameters.Add("@RecipeData", SqlDbType.Structured).Value = dtReceipe;
            cmd.Parameters.Add("@UpsellData", SqlDbType.Structured).Value = dtUpsells;
            cmd.Parameters.Add("@SuggestedModData", SqlDbType.Structured).Value = dtSuggestedMod;
            cmd.Parameters.Add("@AttributeData", SqlDbType.Structured).Value = dtAttributes;
            DataTable dt = SQLUtility.ExecuteDataTable(connection, cmd);
        }

        /// <summary>
        /// Looks up the hierarchy for an Item instance with the given id.
        /// </summary>
        /// <returns>The item that matches the given Id if found. Otherwise null.</returns>
        public Item FindItemRecursive(int itemId)
		{
			Item item = null;

			if (_itemsById.ContainsKey(itemId))
			{
				return _itemsById[itemId];
			}

			if (_orderProcess.IsSavedCopy && _orderProcess.NonSavedCopyOrderProcess != null)
			{
				item = _orderProcess.NonSavedCopyOrderProcess.Items.FindItemRecursive(itemId);
			}
			else
			{
				if (_orderProcess.ParentOrderProcess != null)
				{
					item = _orderProcess.ParentOrderProcess.Items.FindItemRecursive(itemId);
				}
			}

			return item;
		}

		/// <summary>
		/// Looks up the hierarchy for an Item instance with the given identifier.
		/// </summary>
		/// <param name="identifier">The identifier to look up the hierarchy with.</param>
		/// <returns>The item that matches the given identifier if found. Otherwise null.</returns>
		public Item FindItemRecursive(string identifier)
		{
			Item item = null;

			if (this.ContainsKey(identifier))
			{
				return this[identifier];
			}

			if (_orderProcess.IsSavedCopy && _orderProcess.NonSavedCopyOrderProcess != null)
			{
				item = _orderProcess.NonSavedCopyOrderProcess.Items.FindItemRecursive(identifier);
			}
			else
			{
				if (_orderProcess.ParentOrderProcess != null)
				{
					item = _orderProcess.ParentOrderProcess.Items.FindItemRecursive(identifier);
				}
			}

			return item;
		}

		public Item FindByPOSIDRecursive(string posid, Item itemToSkip)
		{
			foreach (Item item in Values)
			{
				if (item.POSId == posid && !item.IsOverridden && !item.IsSuppressed)
                {
					if (itemToSkip == null)
					{
						return item;
					}
					else if (itemToSkip.ID != item.ID)
					{
						return item;
					}
				}
			}

			if (_orderProcess.IsSavedCopy && _orderProcess.NonSavedCopyOrderProcess != null)
			{
				return _orderProcess.NonSavedCopyOrderProcess.Items.FindByPOSIDRecursive(posid, itemToSkip);
			}
			else
			{
				if (_orderProcess.ParentOrderProcess != null)
				{
					return _orderProcess.ParentOrderProcess.Items.FindByPOSIDRecursive(posid, itemToSkip);
				}
			}

			return null;
		}

		/// <summary>
		/// Returns true if the given item is attached to a recipe somewhere.
		/// </summary>
		/// <param name="itemToFind">The item to look for.</param>
		/// <returns>True if the given item is attached to a recipe</returns>
		public bool DoesItemExistInRecipe(Item itemToFind)
		{
			foreach (Item item in Values)
			{
				if (item.GetRecipes().ContainsKey(item.Identifier))
				{
					return true;
				}
			}

			if (_orderProcess.IsSavedCopy && _orderProcess.NonSavedCopyOrderProcess != null)
			{
				return _orderProcess.NonSavedCopyOrderProcess.Items.DoesItemExistInRecipe(itemToFind);
			}
			//else
			//{
			//    if (_orderProcess.ParentOrderProcess != null)
			//    {
			//        return _orderProcess.ParentOrderProcess.Items.DoesItemExistInRecipe(itemToFind);
			//    }
			//}

			return false;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="like"></param>
		/// <param name="returnNutritionalInfo"></param>
		/// <returns></returns>
		public List<string> GetAllUniqueAttributeNames(string like, bool returnNutritionalInfo)
		{
			List<string> foundAttributes = new List<string>();
		    GetAllUniqueAttributeNames(foundAttributes, like.ToLower(), returnNutritionalInfo);
            foundAttributes.Sort();
            return foundAttributes;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="foundAttributes"></param>
		/// <param name="like"></param>
		/// <param name="returnNutritionalInfo"></param>
		private void GetAllUniqueAttributeNames(List<string> foundAttributes, string like, bool returnNutritionalInfo)
		{
			foreach (Item item in Values)
			{
				foreach (Attribute att in item.GetAttributes(true).Values)
				{
					if (!foundAttributes.Contains(att.Name) && (like == string.Empty || att.Name.ToLower().IndexOf(like, StringComparison.OrdinalIgnoreCase) > -1))
					{
						if (att.NutritionalInfoId == null || returnNutritionalInfo)
						{
							foundAttributes.Add(att.Name);
						}
					}
				}
			}

			if (_orderProcess.IsSavedCopy && _orderProcess.NonSavedCopyOrderProcess != null)
			{
				_orderProcess.NonSavedCopyOrderProcess.Items.GetAllUniqueAttributeNames(foundAttributes, like, returnNutritionalInfo);
			}
			else
			{
				_orderProcess.ParentOrderProcess?.Items.GetAllUniqueAttributeNames(foundAttributes, like, returnNutritionalInfo);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="name"></param>
		/// <param name="like"></param>
		/// <returns></returns>
		public List<string> GetAllUniqueAttributeValuesForName(string name, string like)
		{
            List<string> foundAttributes = new List<string>();
            GetAllUniqueAttributeValuesForName(foundAttributes, name.ToLower(), like.ToLower());
            //to handle multipul upcs
            List<string> returnAttributes = new List<string>();
            foreach (string att in foundAttributes)
            {
                if (att.Contains("|"))
                {
                    string[] split = att.Split('|');
                    foreach (string splitStr in split)
                    {
                        returnAttributes.Add(splitStr);
                    }
                }
                else
                {
                    returnAttributes.Add(att);
                }
            }

            returnAttributes.Sort();
            return returnAttributes;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="foundAttributes"></param>
		/// <param name="name"></param>
		/// <param name="like"></param>
		private void GetAllUniqueAttributeValuesForName(List<string> foundAttributes, string name, string like)
		{
			foreach (Item item in Values)
			{
				string value = item.GetValueForAttribute(name);
				if (!string.IsNullOrEmpty(value) && !foundAttributes.Contains(value) && (like == string.Empty || value.IndexOf(like, StringComparison.OrdinalIgnoreCase) > -1))
				{
					foundAttributes.Add(value);
				}
			}

			if (_orderProcess.IsSavedCopy && _orderProcess.NonSavedCopyOrderProcess != null)
			{
				_orderProcess.NonSavedCopyOrderProcess.Items.GetAllUniqueAttributeValuesForName(foundAttributes, name, like);
			}
			else
			{
				_orderProcess.ParentOrderProcess?.Items.GetAllUniqueAttributeValuesForName(foundAttributes, name, like);
			}
		}

		private void AddMissingPrices(Item item)
		{
			Item parentItem = item.Parent;
			if (parentItem == null)
				return;

			foreach (Price price in parentItem.Prices.Values)
			{
				if (!item.Prices.ContainsKey(price.Name))
				{
					Price newPrice = new Price(item.ContainingOrderProcess);
					newPrice.Name = price.Name;
					newPrice.ParentItem = item;
					item.Prices.Add(newPrice.Name, newPrice);
				}
			}
		}

		/// <summary>
		/// Load up all items and child records for this Order Process.
		/// </summary>
		public void Load(bool loadParents)
		{
			SqlConnection connection = null;
			DataTable dt;
			SqlCommand cmd;
			Item item;

			this.Clear();
			_isLoaded = true;

			if (loadParents)
			{
				//recursivly load all objects from the top down
				if (_orderProcess.ParentOrderProcess != null)
				{
					_orderProcess.ParentOrderProcess.Items.Load(loadParents);
				}
			}

			//if this order process is a saved copy, load up the items from non saved copy that are not yet overridden
			if (this.OrderProcess.IsSavedCopy && this.OrderProcess.NonSavedCopyOrderProcess != null)
			{
				this.OrderProcess.NonSavedCopyOrderProcess.Items.Load(false);
			}

			try
			{
				connection = new SqlConnection(_orderProcess.ConnectionString);

                //get all the items
                Common.API.Logger.Publish(Log.LogLevel.Debug, "ItemCollection.Load: Calling proc OrderProcess_GetAllItems with OrderProcessId=" + _orderProcess.OrderProcessId.ToString());
				cmd = new SqlCommand("OrderProcess_GetAllItems", connection);
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcess.OrderProcessId;
				dt = SQLUtility.ExecuteDataTable(connection, cmd);

				//loop through and build the item objects. add them to the collection
				foreach (DataRow dr in dt.Rows)
				{
					item = new Item(_orderProcess);
					item.Load(dr);

					if (!this.ContainsKey(item.Identifier))
					{
						this.Add(item.Identifier, item);
					}
					else
					{
						if (item.TimeStamp < this[item.Identifier].TimeStamp)
						{
                            Common.API.Logger.Publish(LogLevel.Informational, "OrderProcess - duplicate item found. It is older so deleting: " + item.ToString());
							_orderProcess.DeleteObject(item);
						}
						else
						{
							Item oldItem = this[item.Identifier];
                            Common.API.Logger.Publish(LogLevel.Informational, "OrderProcess - duplicate item found. It is new so deleting fist item: " + oldItem.ToString());
							this.Remove(oldItem.Identifier);
							_orderProcess.DeleteObject(oldItem);
							this.Add(item.Identifier, item);
						}
					}
				}

				_itemsById = new Dictionary<int, Item>(this.Count);
				foreach (Item tempItem in this.Values)
				{
                    if (!_itemsById.ContainsKey(tempItem.IntId.Value))
                    {
                        _itemsById.Add(tempItem.IntId.Value, tempItem);
                    }
				}

				//get all the ItemText records
				cmd = new SqlCommand("OrderProcess_GetAllItemText", connection);
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcess.OrderProcessId;
				dt = SQLUtility.ExecuteDataTable(connection, cmd);
				foreach (DataRow dr in dt.Rows)
				{
					if (!_itemsById.ContainsKey((int)dr["ItemIntId"]))
					{
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess.ItemCollection.Load: Skipping ItemText because item does not exist in collection. ItemId:  {0} ", dr["ItemIntId"].ToString()));
						continue;
					}

					Text text = new Text(_orderProcess);
					text.Load(dr);
					//find the item that is the parent to this record and set it
					item = _itemsById[(int)dr["ItemIntId"]];
					text.ParentItem = item;
					if (!item.Texts.ContainsKey(text.Type))
					{
						SortedDictionary<string, Text> textLang = new SortedDictionary<string, Text>();
						item.Texts.Add(text.Type, textLang);
					}

					if (!item.Texts[text.Type].ContainsKey(text.LanguageId))
					{
						item.Texts[text.Type].Add(text.LanguageId, text);
					}
					else
					{
						_orderProcess.DeleteObject(text);
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess: {2} TextType: {0} For Item {1} already loaded", text.Type.ToString(), item.Identifier, _orderProcess.OrderProcessId.ToString()));
					}
				}

				//get all the ItemUDF records
				cmd = new SqlCommand("OrderProcess_GetAllItemUDF", connection);
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcess.OrderProcessId;
				dt = SQLUtility.ExecuteDataTable(connection, cmd);
				foreach (DataRow dr in dt.Rows)
				{
					if (!_itemsById.ContainsKey((int)dr["ItemIntId"]))
					{
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess.ItemCollection.Load: Skipping ItemUDF because item does not exist in collection. ItemId:  {0} ", dr["ItemIntId"].ToString()));
						continue;
					}

					var udf = new UDF(_orderProcess);
					udf.Load(dr);
					//find the item that is the parent to this record and set it
					item = _itemsById[(int)dr["ItemIntId"]];
					udf.ParentItem = item;
					if (!item.UDFs.ContainsKey(udf.Number))
					{
						item.UDFs.Add(udf.Number, udf);
					}
					else
					{
						_orderProcess.DeleteObject(udf);
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess: {2} UDF: {0} For Item {1} already loaded", udf.Number.ToString(), item.Identifier, _orderProcess.OrderProcessId.ToString()));
					}
				}

				//get all the ItemPrice records
				cmd = new SqlCommand("OrderProcess_GetAllItemPrice", connection);
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcess.OrderProcessId;
				dt = SQLUtility.ExecuteDataTable(connection, cmd);
				Price price;
				
				foreach (DataRow dr in dt.Rows)
				{
					if(!_itemsById.ContainsKey((int)dr["ItemIntId"]))
					{
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess.ItemCollection.Load: Skipping ItemPrice because item does not exist in collection. ItemId:  {0} ", dr["ItemIntId"].ToString()));
						continue;
					}

					price = new Price(_orderProcess);
					price.Load(dr);
					//find the item that is the parent to this record and set it
					item = _itemsById[(int)dr["ItemIntId"]];
					price.ParentItem = item;

					if (!item.Prices.ContainsKey(price.Name))
					{
						item.Prices.Add(price.Name, price);
					}
					else
					{
                        if (item.Prices[price.Name].IntId == null)
                        {
                            //empty price already exists, remove empty one add this one from the db
                            item.Prices.Remove(price.Name);
                            item.Prices.Add(price.Name, price);
                        }
                        else
                        {
                            _orderProcess.DeleteObject(price);
                            Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess: {2} Price: {0} For Item {1} already loaded", price.ItemPrice.ToString(), item.Identifier, _orderProcess.OrderProcessId.ToString()));
                        }
					}
				}


                //after all prices are loaded burn through and just make sure all parent prices are added here
                if (_orderProcess.ParentOrderProcessId != Guid.Empty)
                {
                    foreach (Item tempItem in _itemsById.Values)
                    {
                        AddMissingPrices(tempItem);
                    }
                }

				//get all the ItemRecipe records
				cmd = new SqlCommand("OrderProcess_GetAllItemRecipe", connection);
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcess.OrderProcessId;
				dt = SQLUtility.ExecuteDataTable(connection, cmd);
				Recipe recipe;
				foreach (DataRow dr in dt.Rows)
				{
					if(!_itemsById.ContainsKey((int)dr["ItemIntId"]))
					{
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess.ItemCollection.Load: Skipping itemRecipe because item does not exist in collection. ItemId:  {0} ", dr["ItemIntId"].ToString()));
						continue;
					}

					//find the item that is the parent to this record and set it
					item = _itemsById[(int)dr["ItemIntId"]];

					recipe = new Recipe(_orderProcess, item);
					recipe.Load(dr);
					
					item.UpdateRecipe(recipe.ItemIdentifier, recipe.UseQuantity, recipe.IntId);
				}

				//get all the ItemRecipe records
				cmd = new SqlCommand("OrderProcess_GetAllItemUpsell", connection);
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcess.OrderProcessId;
				dt = SQLUtility.ExecuteDataTable(connection, cmd);
				Upsell upsell;
				foreach (DataRow dr in dt.Rows)
				{
					if(!_itemsById.ContainsKey((int)dr["ItemIntId"]))
					{
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess.ItemCollection.Load: Skipping itemUpsell because item does not exist in collection. ItemId:  {0} ", dr["ItemIntId"].ToString()));
						continue;
					}

					item = _itemsById[(int)dr["ItemIntId"]];
					upsell = new Upsell(_orderProcess, item);
					upsell.Load(dr);
					item.UpdateUpsell(upsell.ItemIdentifier, upsell.IntId);
				}

				//get all the ItemRecipe records
				cmd = new SqlCommand("OrderProcess_GetAllItemSuggestedMods", connection);
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcess.OrderProcessId;
				dt = SQLUtility.ExecuteDataTable(connection, cmd);
				SuggestedModifier suggestedMod;
				foreach (DataRow dr in dt.Rows)
				{
					if(!_itemsById.ContainsKey((int)dr["ItemIntId"]))
					{
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess.ItemCollection.Load: Skipping SuggestedModifier because item does not exist in collection. ItemId:  {0} ", dr["ItemIntId"].ToString()));
						continue;
					}

					item = _itemsById[(int)dr["ItemIntId"]];
					suggestedMod = new SuggestedModifier(_orderProcess, item);
					suggestedMod.Load(dr);
					item.UpdateSuggestedMod(suggestedMod.ItemIdentifier, suggestedMod.IntId);
				}

				//get all the ItemMedia records
				cmd = new SqlCommand("OrderProcess_GetAllItemMedia", connection);
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcess.OrderProcessId;
				dt = SQLUtility.ExecuteDataTable(connection, cmd);
				Media media;
				foreach (DataRow dr in dt.Rows)
				{
					if(!_itemsById.ContainsKey((int)dr["ItemIntId"]))
					{
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess.ItemCollection.Load: Skipping ItemMedia because item does not exist in collection. ItemId:  {0} ", dr["ItemIntId"].ToString()));
						continue;
					}

					media = new Media(_orderProcess);
					media.Load(dr);
					//find the item that is the parent to this record and set it
					item = _itemsById[(int)dr["ItemIntId"]];
					media.ParentItem = item;
					if (!item.Media.ContainsKey(media.Type))
					{
						item.Media.Add(media.Type, media);
					}
					else
					{
						_orderProcess.DeleteObject(media);
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess: {2} MediaType: {0} For Item {1} already loaded", media.Type.ToString(), item.Identifier, _orderProcess.OrderProcessId.ToString()));
					}
				}

				//get all the ItemUOM records
				cmd = new SqlCommand("OrderProcess_GetAllItemUOM", connection);
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcess.OrderProcessId;
				dt = SQLUtility.ExecuteDataTable(connection, cmd);
				UOM uom;
				foreach (DataRow dr in dt.Rows)
				{
					if(!_itemsById.ContainsKey((int)dr["ItemIntId"]))
					{
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess.ItemCollection.Load: Skipping ITemUOM because item does not exist in collection. ItemId:  {0} ", dr["ItemIntId"].ToString()));
						continue;
					}

					uom = new UOM(_orderProcess);
					uom.Load(dr);
					//find the item that is the parent to this record and set it
					item = _itemsById[(int)dr["ItemIntId"]];
					uom.ParentItem = item;
					item.UOMs.Add(uom);
				}

				//get all the ItemAttribute records
				cmd = new SqlCommand("OrderProcess_GetAllItemAttribute", connection);
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcess.OrderProcessId;
				dt = SQLUtility.ExecuteDataTable(connection, cmd);

				Attribute att;
				foreach (DataRow dr in dt.Rows)
				{
					if(!_itemsById.ContainsKey((int)dr["ItemIntId"]))
					{
                        Common.API.Logger.Publish(LogLevel.Informational, string.Format("OrderProcess.ItemCollection.Load: Skipping ItemAttributes because item does not exist in collection. ItemId:  {0} ", dr["ItemIntId"].ToString()));
						continue;
					}
					
					//find the item that is the parent to this record and set it
					item = _itemsById[(int)dr["ItemIntId"]];

					att = new Attribute(_orderProcess, item);
					att.Load(dr);

					item.UpdateAttribute(att.Name, att.Value, att.NutritionalInfoId, att.IntId);
				}

				// Get Category & SubCategory descriptions from ItemClass - this can only be done, and is only necessary, if OrderProcess object was instantiated with a CompanyId (like for item export)
				if (_orderProcess.CurrentCompany == null)
				{
                    Common.API.Logger.Publish(LogLevel.Debug, "ItemCollection.Load: Skipping load of ItemClasses because CompanyId on OrderProcess object is not set.");
				}
				else
				{
					DataTable itemClasses = NEXTEP.Gateway.Common.API.ItemClass.GetAllItemClasses(_orderProcess.CurrentCompany.CompanyId.ToString(), _orderProcess.LocationIdentifier, null, null, true);
					if (itemClasses == null)
					{
                        Common.API.Logger.Publish(LogLevel.Informational, "ItemCollection.Load: DataTable itemClasses is null. Unable to add Category and SubCategory descriptions to ItemCollection.");
					}
					else
					{
                        Common.API.Logger.Publish(LogLevel.Debug, "ItemCollection.Load: itemClasses row count: " + itemClasses.Rows.Count.ToString());
						if (itemClasses.Rows.Count > 0)
						{
							bool itemClassesLogged = false;
							foreach (KeyValuePair<string, Item> itemLoop in this)
							{
								if (itemLoop.Value.ItemClassId != null)
								{
									if (itemLoop.Value.ItemClassId != Guid.Empty)
									{
										DataRow[] classRow = itemClasses.Select("ItemClassId='" + itemLoop.Value.ItemClassId.ToString() + "'");
										if (classRow.Length == 0)
										{
                                           // Common.API.Logger.Publish(LogLevel.Informational, "ItemCollection.Load: ItemClassId '" + itemLoop.Value.ItemClassId.ToString() + "' not found in itemClasses DataTable for item '" + itemLoop.Key + "'");
											if (! itemClassesLogged)
											{
												itemClassesLogged = true;
												int itemClassRow = 0;
                                                Common.API.Logger.Publish(LogLevel.Informational, "ItemCollection.Load: ItemClasses defined for Company '" + _orderProcess.CurrentCompany.CompanyIdentifier + "':");
												foreach (DataRow dr in itemClasses.Rows)
												{
													itemClassRow ++;
                                                   // Common.API.Logger.Publish(LogLevel.Informational, "ItemCollection.Load: ItemClass " + itemClassRow.ToString() + ": " + dr["ItemClassId"].ToString());
												}
											}
										}
										else
										{
											// The convoluted logic that follows is because ItemClassId is really the subcategory ID when there is a category and subcategory because the database has ItemClassId and ParentItemClassId instead of Category / SubCategory
											if (itemLoop.Value.ParentItemClassId == null)
											{
												itemLoop.Value.Category = classRow[0]["Name"].ToString();
											}
											else
											{
												if (itemLoop.Value.ParentItemClassId == Guid.Empty)
												{
													itemLoop.Value.Category = classRow[0]["Name"].ToString();
												}
												else
												{
													itemLoop.Value.SubCategory = classRow[0]["Name"].ToString();

													classRow = itemClasses.Select("ItemClassId='" + itemLoop.Value.ParentItemClassId.ToString() + "'");
													if (classRow.Length == 0)
													{
                                                        Common.API.Logger.Publish(LogLevel.Informational, "ItemCollection.Load: ItemClassId '" + itemLoop.Value.ParentItemClassId.ToString() + "' not found in itemClasses DataTable for item " + itemLoop.Key);
														if (! itemClassesLogged)
														{
															itemClassesLogged = true;
															int itemClassRow = 0;
                                                            Common.API.Logger.Publish(LogLevel.Informational, "ItemCollection.Load: ItemClasses defined for Company '" + _orderProcess.CurrentCompany.CompanyIdentifier + "':");
															foreach (DataRow dr in itemClasses.Rows)
															{
																itemClassRow ++;
                                                                Common.API.Logger.Publish(LogLevel.Informational, "ItemCollection.Load: ItemClass " + itemClassRow.ToString() + ": " + dr["ItemClassId"].ToString());
															}
														}
													}
													else
													{
														itemLoop.Value.Category = classRow[0]["Name"].ToString();
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception("ItemCollection.Load: Error in Load", ex);
			}
			finally
			{
				connection?.Close();
			}
		}

		public void Dispose()
		{
			_orderProcess = null;
		}

		#endregion

        private DataTable InstantiatePriceDatatable()
        {
            DataTable dtPrices = new DataTable();
            dtPrices.Columns.Add("TimeStamp", typeof(DateTime));
            dtPrices.Columns.Add("ItemIntId", typeof(int));
            dtPrices.Columns.Add("ParentItemPriceIntId", typeof(int));
            dtPrices.Columns.Add("IsSuppressed", typeof(bool));
            dtPrices.Columns.Add("Price", typeof(decimal));
            dtPrices.Columns.Add("Name", typeof(string));
            dtPrices.Columns.Add("IsUpsell", typeof(bool));
            dtPrices.Columns.Add("Text", typeof(string));
            dtPrices.Columns.Add("Image", typeof(string));
            dtPrices.Columns.Add("UseQuantity", typeof(decimal));
            dtPrices.Columns.Add("ItemPriceIntId", typeof(int));
            return dtPrices;
        }

        private DataTable InstantiateMediaDataTable()
        {
            DataTable dtMedias = new DataTable();
            dtMedias.Columns.Add("TimeStamp", typeof(DateTime));
            dtMedias.Columns.Add("ItemIntId", typeof(int));
            dtMedias.Columns.Add("ParentItemMediaIntId", typeof(int));
            dtMedias.Columns.Add("IsSuppressed", typeof(bool));
            dtMedias.Columns.Add("MediaType", typeof(Int16));
            dtMedias.Columns.Add("MediaPath", typeof(string));
            dtMedias.Columns.Add("FileName", typeof(string));
            dtMedias.Columns.Add("ItemMediaIntId", typeof(int));
            return dtMedias;
        }

        private DataTable InstantiateTextDatatable()
        {
            DataTable dtTexts = new DataTable();
            dtTexts.Columns.Add("TimeStamp", typeof(DateTime));
            dtTexts.Columns.Add("ItemIntId", typeof(int));
            dtTexts.Columns.Add("ParentItemTextIntId", typeof(int));
            dtTexts.Columns.Add("IsSuppressed", typeof(bool));
            dtTexts.Columns.Add("TextType", typeof(Int16));
            dtTexts.Columns.Add("Text", typeof(string));
            dtTexts.Columns.Add("LanguageId", typeof(string));
            dtTexts.Columns.Add("ItemTextIntId", typeof(int));
            return dtTexts;
        }

        private DataTable InstantiateRecipeDatatable()
        {
            DataTable dtRecipes = new DataTable();
            dtRecipes.Columns.Add("TimeStamp", typeof(DateTime));
            dtRecipes.Columns.Add("ItemIntId", typeof(int));
            dtRecipes.Columns.Add("ParentItemRecipeIntId", typeof(int));
            dtRecipes.Columns.Add("IsSuppressed", typeof(bool));
            dtRecipes.Columns.Add("ItemIdentifier", typeof(string));
            dtRecipes.Columns.Add("UseQuantity", typeof(decimal));
            dtRecipes.Columns.Add("ItemRecipeIntId", typeof(int));
            return dtRecipes;
        }

        private DataTable InstantiateUpsellDatatable()
        {
            DataTable dtRecipes = new DataTable();
            dtRecipes.Columns.Add("TimeStamp", typeof(DateTime));
            dtRecipes.Columns.Add("ItemIntId", typeof(int));
            dtRecipes.Columns.Add("ParentItemUpsellIntId", typeof(int));
            dtRecipes.Columns.Add("IsSuppressed", typeof(bool));
            dtRecipes.Columns.Add("ItemIdentifier", typeof(string));
            dtRecipes.Columns.Add("ItemUpsellIntId", typeof(int));
            return dtRecipes;
        }

        private DataTable InstantiateSuggestedModDatatable()
        {
            DataTable dtRecipes = new DataTable();
            dtRecipes.Columns.Add("TimeStamp", typeof(DateTime));
            dtRecipes.Columns.Add("ItemIntId", typeof(int));
            dtRecipes.Columns.Add("ParentItemSuggestedModIntId", typeof(int));
            dtRecipes.Columns.Add("IsSuppressed", typeof(bool));
            dtRecipes.Columns.Add("ItemIdentifier", typeof(string));
            dtRecipes.Columns.Add("ItemSuggestedModIntId", typeof(int));
            return dtRecipes;
        }

        private DataTable InstantiateAttributeDatatable()
        {
            DataTable dtAttributes = new DataTable();
            dtAttributes.Columns.Add("TimeStamp", typeof(DateTime));
            dtAttributes.Columns.Add("ItemIntId", typeof(int));
            dtAttributes.Columns.Add("ParentItemAttributeIntId", typeof(int));
            dtAttributes.Columns.Add("IsSuppressed", typeof(bool));
            dtAttributes.Columns.Add("Name", typeof(string));
            dtAttributes.Columns.Add("Value", typeof(string));
            dtAttributes.Columns.Add("NutritionalInfoId", typeof(int));
            dtAttributes.Columns.Add("ItemAttributeIntId", typeof(int));
            return dtAttributes;
        }
    }
}
