using Newtonsoft.Json.Linq;
/// Copyright © 2008 NEXTEP SYSTEMS.  All rights reserved.
using System;
using System.IO;
using System.Xml;

namespace NEXTEP.Gateway.Common.SystemManagement
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BaseSetting
    {
		private string _id;
		private string _attributeName;
		private string _elementPath;
        private string _defaultValue;
		private string _settingValue;
		private string _type;
		private int _index;
		private string _newElementPath;

		private XmlNode _configsettingnode;
		private XmlNode _appsettingsNode;
		private string fileOverride;

		private Panel _panel;
		private XmlNode _configurationFile;

        private bool _encrypted;
        private string _newElement;
        private bool _optionalSave;

		private MultiValueSetting _parentMultiValue;
		private string _uniqueID;

        public string DefValue
        {
			get { return _defaultValue; }
			set { _defaultValue = value; }
        }

        public bool Encrypted
        {
            get { return _encrypted; }
            set { _encrypted = value; }
        }

        public Panel Panel
        {
            get { return _panel; }
            set { _panel = value; }
        }

        public string SettingValue
        {
            get { return (_settingValue == null) ? string.Empty : _settingValue; }
			set { _settingValue = value == null ? this.DefValue : value; }
        }

		public XmlNode AppSettingNode
		{
			get { return _appsettingsNode; }
			set { _appsettingsNode = value; }
		}

		public XmlNode ConfigSettingNode
		{
			get { return _configsettingnode; }
			set { _configsettingnode = value; }
		}

		public string Type
		{
			get { return _type; }
			set { _type = value; }
		}

		public int Index
		{
			get { return _index; }
			set { _index = value; }
		}

        public string ID
        {
            get { return _id; }
            set { _id = value; }
        }

		public string UniqueId
		{
			get { return _uniqueID; }
			set { _uniqueID = value; }
		}

        public string NewElement
        {
            get { return _newElement; }
            set { _newElement = value; }
        }

		public string NewElementPath
		{
			get { return _newElementPath; }
			set { _newElementPath = value; }
		}

		public string AttributeName
		{
			get { return this._attributeName; }
			set { _attributeName = value; }
		}

		public MultiValueSetting ParentMultiValue
		{
			get { return _parentMultiValue; }
			set { _parentMultiValue = value; }
		}

        public XmlNode ConfigurationFile
        {
            get
            {
                if (_configurationFile == null)
                {
                    return Panel.ConfigurationFile;
                }
                else
                {
                    return _configurationFile;
                }
            }

            set { _configurationFile = value; }
        }

        public bool OptionalSave
        {
            get { return _optionalSave; }
            set { _optionalSave = value; }
        }

        public string ElementPath
        {
            get
            {
                return (_elementPath == null) ? string.Empty : this._elementPath;
            }

            set { _elementPath = value; }
        }

        public string SearchPath
        {
            get
            {
				
				if (ParentMultiValue == null)
				{
					if (string.IsNullOrEmpty(fileOverride))
					{
						if (string.IsNullOrEmpty(ElementPath))
						{
							return this.Panel.ElementPath;
						}
						else
						{
							return string.Concat(this.Panel.ElementPath, "/", this.ElementPath);
						}
					}
					else
					{
						return this.ElementPath;
					}
				}
				else
				{
					if (string.IsNullOrEmpty(ElementPath))
					{
						return string.Concat(this.ParentMultiValue.SearchPath, "/", string.Format("{0}[@{1}='{2}']", this.ParentMultiValue.RowNode, this.ParentMultiValue.UniqueIDAttribute, this.UniqueId));
					}
					else
					{
						return string.Concat(this.ParentMultiValue.SearchPath, "/", string.Format("{0}[@{1}='{2}']", this.ParentMultiValue.RowNode, this.ParentMultiValue.UniqueIDAttribute, this.UniqueId), "/", this.ElementPath);
					}
				}

            }
        }

		public string AddNewSearchPath
		{
			get
			{
				if (ParentMultiValue == null)
				{
					if (!string.IsNullOrEmpty(this.NewElementPath))
					{
						return this.Panel.ElementPath + "/" + this.NewElementPath;
					}
					else
					{
						return this.Panel.ElementPath;
					}
					
				}
				else
				{
					if (!string.IsNullOrEmpty(this.NewElementPath))
					{
						return string.Concat(this.ParentMultiValue.SearchPath, "/", string.Format("{0}[@{1}='{2}']", this.ParentMultiValue.RowNode, this.ParentMultiValue.UniqueIDAttribute, this.UniqueId), "/", this.NewElementPath);
					}
					else
					{
						return string.Concat(this.ParentMultiValue.SearchPath, "/", string.Format("{0}[@{1}='{2}']", this.ParentMultiValue.RowNode, this.ParentMultiValue.UniqueIDAttribute, this.UniqueId));
					}
				}
			}
		}

		public void LoadBaseFromNode(System.Xml.XmlNode defaultValueNode, Panel parentPanel)
        {
            this.Panel = parentPanel;

			this.AppSettingNode = defaultValueNode;

			

            if (defaultValueNode.Attributes["elementpath"] != null)
            {
                this.ElementPath = defaultValueNode.Attributes["elementpath"].Value;
            }

			if (defaultValueNode.Attributes["fileid"] != null)
			{
				fileOverride = defaultValueNode.Attributes["fileid"].Value;
			}

            if (defaultValueNode.Attributes["id"] != null)
            {
                this.ID = defaultValueNode.Attributes["id"].Value;
            }

			if (defaultValueNode.Attributes["attributename"] != null)
			{
				this.AttributeName = defaultValueNode.Attributes["attributename"].Value;
			}

			if(defaultValueNode.Attributes["type"] != null){
				this.Type = defaultValueNode.Attributes["type"].Value;
			}

            System.Xml.XmlNodeList lstNew = defaultValueNode.SelectNodes("./newelement");

            if (lstNew.Count > 0)
            {
				this.NewElement = lstNew[0].InnerXml;

				if (lstNew[0].Attributes["elementpath"] != null)
				{
					this.NewElementPath = lstNew[0].Attributes["elementpath"].Value;
				}
            }

            if (defaultValueNode.Attributes["optionalsave"] != null)
            {
                this.OptionalSave = bool.Parse(defaultValueNode.Attributes["optionalsave"].Value);
            }
            else
            {
                this.OptionalSave = false;
            }

            if (defaultValueNode.Attributes["encrypted"] != null)
            {
                this.Encrypted = bool.Parse(defaultValueNode.Attributes["encrypted"].Value);
            }
            else
            {
                this.Encrypted = false;
            }

            if (defaultValueNode.Attributes["defaultvalue"] != null)
            {
				this.DefValue = defaultValueNode.Attributes["defaultvalue"].Value;
            }

			try
			{
				if (this.ConfigurationFile.SelectSingleNode(this.SearchPath) != null)
				{
					ConfigSettingNode = this.ConfigurationFile.SelectSingleNode(this.SearchPath);

					if (!string.IsNullOrEmpty(AttributeName))
					{
						if (this.ConfigurationFile.SelectSingleNode(this.SearchPath).Attributes[this.AttributeName] != null)
						{
							this.SettingValue = this.ConfigurationFile.SelectSingleNode(this.SearchPath).Attributes[this.AttributeName].Value;
						}
						else
						{
							this.ConfigurationFile.SelectSingleNode(this.SearchPath).Attributes.Append(this.ConfigurationFile.OwnerDocument.CreateAttribute(this.AttributeName));
							this.SettingValue = this.DefValue;
						}
					}
					else
					{
						this.SettingValue = this.ConfigurationFile.SelectSingleNode(this.SearchPath).InnerText;
					}
				}
				else
				{
					if (!string.IsNullOrEmpty(this.NewElement))
					{
						XmlReader xmlr = XmlReader.Create(new System.IO.StringReader(this.NewElement));
						XmlNode tempNode = this.ConfigurationFile.OwnerDocument.ReadNode(xmlr);
						if (ConfigurationFile.SelectSingleNode(AddNewSearchPath) != null)
						{
							ConfigurationFile.SelectSingleNode(AddNewSearchPath).AppendChild(tempNode);
						}
					}

					this.SettingValue = this.DefValue;
				}
			}
			catch (Exception)
			{
				Log.Logger.Publish(Log.LogLevel.Informational, "Exception: " + ID);
				this.SettingValue = this.DefValue;
			}

        }

		public abstract void SaveJValues(object value);

        //public abstract void LoadValue();
        //public abstract bool SaveValue();

		public void DeleteNode()
		{
			try
			{
				if (this.ConfigSettingNode != null && this.ConfigSettingNode.ParentNode != null)
				{
					this.ConfigSettingNode.ParentNode.RemoveChild(this.ConfigSettingNode);
				}
			}
			catch (Exception ex)
			{
				Log.Logger.Publish(ex);
				Log.Logger.Publish(Log.LogLevel.Informational, "Panel: {0}, Parent: {1}, Index: {2}, ID: {3}, UId: {4}, Path: {5}", this.Panel, this.ParentMultiValue, this.Index, this.ID, this.UniqueId, this.SearchPath);
			}
		}
	}
}
