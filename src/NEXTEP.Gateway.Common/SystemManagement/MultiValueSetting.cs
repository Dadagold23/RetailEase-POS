/// Copyright © 2008 NEXTEP SYSTEMS.  All rights reserved.
using System;
using System.Xml;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq;

namespace NEXTEP.Gateway.Common.SystemManagement
{
    /// <summary>
    /// Describes a list of values.
    /// </summary>
    public class MultiValueSetting : BaseSetting
    {
        #region Fields
        private string _uniqueIdAttribute;
		private string _jsonUniqueIdAttribute;
        private string _rowNode;
        private List<BaseSetting> _values;

        #endregion

        #region Constructors
		public MultiValueSetting(XmlNode elem, Panel parentPanel, ref JObject jSetValues, ref JObject jDefaultValues)
        {
			_values = new List<BaseSetting>();
			
			if (elem.Attributes["rownode"] != null)
			{
				this.RowNode = elem.Attributes["rownode"].Value;
			}

			if (elem.Attributes["uniqueid"] != null)
			{
				this.UniqueIDAttribute = elem.Attributes["uniqueid"].Value;
			}

			if (elem.Attributes["jsonuniqueid"] != null)
			{
				this.JsonUniqueIDAttribute = elem.Attributes["jsonuniqueid"].Value;
			}

			this.LoadBaseFromNode(elem, parentPanel);
			this.EnsureUniqueAtributes();

			JArray sja = new JArray();
			JArray dja = new JArray();

			int i = 0;
			foreach (XmlElement settingsNode in ConfigurationFile.SelectNodes(SearchPath + "/" + RowNode))
			{
				JObject tsjao = new JObject();
				sja.Add(new JObject(new JProperty("index", i), new JProperty("data", tsjao)));

				JObject tdjao = new JObject();
				dja.Add(new JObject(new JProperty("index", i), new JProperty("data", tdjao)));

				string tempUniqeId = settingsNode.GetAttribute(UniqueIDAttribute);

				foreach (XmlNode x in elem.SelectNodes("setting"))
				{
					switch (x.Attributes["type"].Value) 
					{
						case "num":
						case "txt":
							try
							{
								_values.Add(new TxtSetting(x, parentPanel, i, tempUniqeId, this, ref tsjao, ref tdjao));
							}
							catch (Exception ex)
							{
								Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error! MultiValue: {0}\nSetting: {1}", ID, x.Attributes["id"].Value));
								Log.Logger.Publish(ex);
								throw;
							}
							break;
						case "bool":
							try
							{
								_values.Add(new BoolSetting(x, parentPanel, i, tempUniqeId, this, ref tsjao, ref tdjao));
							}
							catch (Exception ex)
							{
								Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error! MultiValue: {0}\nSetting: {1}", ID, x.Attributes["id"].Value));
								Log.Logger.Publish(ex);
								throw;
							}
							break;
						case "multivalue":
							try
							{
								
								_values.Add(new MultiValueSetting(x, parentPanel, i, tempUniqeId, this, ref tsjao, ref tdjao));
							}
							catch (Exception ex)
							{
								Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error! MultiValue: {0}\nSetting: {1}", ID, x.Attributes["id"].Value));
								Log.Logger.Publish(ex);
								throw;
							}
							break;
					}
				}
				i++;
			}

			jDefaultValues.Add(new JProperty(this.ID, dja));
			jSetValues.Add(new JProperty(this.ID, sja));
        }

		public MultiValueSetting(XmlNode elem, Panel parentPanel, int index, string id, MultiValueSetting parentMulti, ref JObject jSetValues, ref JObject jDefaultValues)
		{
			this.Index = index;
			this.UniqueId = id;
			_values = new List<BaseSetting>();

			this.ParentMultiValue = parentMulti;

			if (elem.Attributes["rownode"] != null)
			{
				this.RowNode = elem.Attributes["rownode"].Value;
			}

			if (elem.Attributes["uniqueid"] != null)
			{
				this.UniqueIDAttribute = elem.Attributes["uniqueid"].Value;
			}

			if (elem.Attributes["jsonuniqueid"] != null)
			{
				this.JsonUniqueIDAttribute = elem.Attributes["jsonuniqueid"].Value;
			}

			this.LoadBaseFromNode(elem, parentPanel);
			this.EnsureUniqueAtributes();

			JArray sja = new JArray();
			JArray dja = new JArray();

			int i = 0;
			foreach (XmlNode settingsNode in ConfigurationFile.SelectNodes(SearchPath + "/" + RowNode))
			{
				JObject tsjao = new JObject();
				sja.Add(new JObject(new JProperty("index", i), new JProperty("data", tsjao)));

				JObject tdjao = new JObject();
				dja.Add(new JObject(new JProperty("index", i), new JProperty("data", tdjao)));

				string tempUniqeId = settingsNode.Attributes[UniqueIDAttribute].Value;

				foreach (XmlNode x in elem.SelectNodes("setting"))
				{
					switch (x.Attributes["type"].Value)
					{
						case "num":
						case "txt":
							try{
								_values.Add(new TxtSetting(x, parentPanel, i, tempUniqeId, this, ref tsjao, ref tdjao));
							}
							catch (Exception ex)
							{
								Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error! MultiValue: {0}\nSetting: {1}", ID, x.Attributes["id"].Value));
								Log.Logger.Publish(ex);
								throw;
							}
							break;
						case "bool":
							try{
								_values.Add(new BoolSetting(x, parentPanel, i, tempUniqeId, this, ref tsjao, ref tdjao));
							}
							catch (Exception ex)
							{
								Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error! MultiValue: {0}\nSetting: {1}", ID, x.Attributes["id"].Value));
								Log.Logger.Publish(ex);
								throw;
							}
							break;
						case "multivalue":
							try{
								_values.Add(new MultiValueSetting(x, parentPanel, i, tempUniqeId, this, ref tsjao, ref tdjao));
							}
							catch (Exception ex)
							{
								Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error! MultiValue: {0}\nSetting: {1}", ID, x.Attributes["id"].Value));
								Log.Logger.Publish(ex);
								throw;
							}
							break;
					}
				}
				i++;
			}

			jDefaultValues.Add(new JProperty(this.ID, dja));
			jSetValues.Add(new JProperty(this.ID, sja));
		}

		public MultiValueSetting(XmlNode x, SystemManagement.Panel panel, string id, MultiValueSetting multiValueSetting, JArray data)
		{

			_values = new List<BaseSetting>();
			this.UniqueId = id;
			this.ParentMultiValue = multiValueSetting;

			if (x.Attributes["rownode"] != null)
			{
				this.RowNode = x.Attributes["rownode"].Value;
			}

			if (x.Attributes["uniqueid"] != null)
			{
				this.UniqueIDAttribute = x.Attributes["uniqueid"].Value;
			}

			if (x.Attributes["jsonuniqueid"] != null)
			{
				this.JsonUniqueIDAttribute = x.Attributes["jsonuniqueid"].Value;
			}
			
			this.LoadBaseFromNode(x, panel);

			this.EnsureUniqueAtributes();

			this.SaveJValues(data);

		}
        #endregion

        #region Properties
        public string UniqueIDAttribute
        {
			get { return _uniqueIdAttribute; }
			set { _uniqueIdAttribute = value; }
        }

		public string JsonUniqueIDAttribute
		{
			get { return _jsonUniqueIdAttribute; }
			set { _jsonUniqueIdAttribute = value; }
		}

        public string RowNode
        {
            get { return _rowNode; }
            set { _rowNode = value; }
        }

		public override void SaveJValues(object value)
		{
			if (value == null)
			{
				return;
			}

			JArray javalue = (JArray)value;

			// edits
			foreach (JObject job in javalue)
			{
				JProperty index = job.Property("index");
				JObject data = (JObject)job["data"];
				JProperty _destroy = job.Property("_destroy");
				JProperty _edit = job.Property("_edit");

				if ((string)index.Value != "_new")
				{
					if (_destroy == null || (_destroy != null && !((bool)_destroy.Value)))
					{
						foreach (BaseSetting subsetting in _values)
						{
							if (subsetting.Index == (int)index.Value)
							{
								try
								{
									if (subsetting.Type == "multivalue")
									{
										if (data.Property(subsetting.ID) != null)
										{
											subsetting.SaveJValues((JArray)data.Property(subsetting.ID).Value);
										}
									}
									else
									{
										if (data.Property(subsetting.ID) != null)
										{
											subsetting.SaveJValues((string)data.Property(subsetting.ID).Value);
										}
										else
										{
											Log.Logger.Publish(Log.LogLevel.Informational, "Data Property is Null: " + subsetting.ID + ". Did not save Value");
										}
									}
								}
								catch (Exception ex)
								{
									Log.Logger.Publish(Log.LogLevel.Informational, "Exception Editing! Multivalue Setting:" + ID + "\nSubSetting: " + subsetting.ID);
									Log.Logger.Publish(ex);
								}

							}
						}
					}
				}
			}

			// deletes
			foreach (JObject job in javalue)
			{
				JProperty index = job.Property("index");
				JObject data = (JObject)job["data"];
				JProperty _destroy = job.Property("_destroy");
				JProperty _edit = job.Property("_edit");

				if ((string)index.Value != "_new")
				{
					if (_destroy != null && ((bool)_destroy.Value))
					{
						foreach (BaseSetting subsetting in _values)
						{
							if (subsetting.Index == (int)index.Value)
							{
								try
								{
									subsetting.DeleteNode();
								}
								catch (Exception ex)
								{
									Log.Logger.Publish(Log.LogLevel.Informational, "Exception Deleting! Multivalue Setting:" + ID + "\nSubSetting: " + subsetting.ID);
									Log.Logger.Publish(ex);
								}
							}
						}
					}
				}
			}


			// Adds
			foreach (JObject job in javalue)
			{
				JProperty index = job.Property("index");
				JObject data = (JObject)job["data"];
				JProperty _destroy = job.Property("_destroy");
				JProperty _edit = job.Property("_edit");

				if ((string)index.Value == "_new")
				{
					if (_destroy == null || (_destroy != null && !((bool)_destroy.Value)))
					{
						try
						{
							
							XmlReader xmlr = XmlReader.Create( new System.IO.StringReader(this.NewElement));
							XmlNode tempNode = this.ConfigurationFile.OwnerDocument.ReadNode(xmlr);

                            if (this.ConfigSettingNode != null)
                            {
                                this.ConfigSettingNode.AppendChild(tempNode);

                                string tempID = string.Empty;

                                if (string.IsNullOrEmpty(this.JsonUniqueIDAttribute))
                                {
                                    tempID = (string)data.Property(this.UniqueIDAttribute).Value;
                                }
                                else
                                {
                                    tempID = (string)data.Property(this.JsonUniqueIDAttribute).Value;
                                }


                                tempNode.Attributes[this.UniqueIDAttribute].Value = tempID;

                                // pass in the tempNode to the settings to save the values
                                if (this.AppSettingNode != null)
                                {
                                    foreach (XmlNode x in this.AppSettingNode.SelectNodes("setting"))
                                    {
                                        string settingid = x.Attributes["id"].Value;
                                        string val;
                                        JArray javal;

                                        switch (x.Attributes["type"].Value)
                                        {
                                            case "num":
                                            case "txt":
                                                try
                                                {
                                                    val = (string)data.Property(settingid).Value;
                                                    _values.Add(new TxtSetting(x, this.Panel, tempID, this, val));
                                                }
                                                catch (Exception ex)
                                                {
                                                    Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error Adding! MultiValue: {0}\nSetting: {1}", ID, settingid));
                                                    Log.Logger.Publish(ex);
                                                    throw;
                                                }
                                                break;
                                            case "bool":
                                                try
                                                {
                                                    val = (string)data.Property(settingid).Value;
                                                    _values.Add(new BoolSetting(x, this.Panel, tempID, this, val));
                                                }
                                                catch (Exception ex)
                                                {
                                                    Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error Adding! MultiValue: {0}\nSetting: {1}", ID, settingid));
                                                    Log.Logger.Publish(ex);
                                                    throw;
                                                }
                                                break;
                                            case "multivalue":
                                                try
                                                {
                                                    javal = (JArray)data.Property(settingid).Value;
                                                    _values.Add(new MultiValueSetting(x, this.Panel, tempID, this, javal));
                                                }
                                                catch (Exception ex)
                                                {
                                                    Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error Adding! MultiValue: {0}\nSetting: {1}", ID, settingid));
                                                    Log.Logger.Publish(ex);
                                                    throw;
                                                }
                                                break;
                                        }
                                    }
                                }
                             
                            }
							
						}
						catch (Exception ex)
						{
							Log.Logger.Publish(Log.LogLevel.Informational, "Exception Saving! Multivalue Setting:" + ID);
							Log.Logger.Publish(ex);
						}
					}
				}
			}
		}

        #endregion

        #region Methods

		private void EnsureUniqueAtributes()
		{
			int uniqueindex = 0;
			foreach (XmlElement node in this.ConfigurationFile.SelectNodes(string.Concat(this.SearchPath, "/", RowNode)))
			{
				if (!node.HasAttribute(UniqueIDAttribute))
				{
					node.SetAttribute(UniqueIDAttribute, uniqueindex.ToString());
					uniqueindex++;
				}
			}
		}

        #endregion
    }
}
