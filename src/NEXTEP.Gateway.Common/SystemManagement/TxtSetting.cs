/// Copyright © 2006 NEXTEP SYSTEMS.  All rights reserved.
using System;
using System.Xml;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace NEXTEP.Gateway.Common.SystemManagement
{
    public class TxtSetting : BaseSetting
    {


		public TxtSetting(XmlNode elem, Panel parentPanel, ref JObject jSetValues, ref JObject jDefaultValues)
        {
			this.LoadBaseFromNode(elem, parentPanel);

			if (this.Encrypted)
			{
				try
				{
					if (!string.IsNullOrEmpty(this.DefValue))
					{
						this.DefValue = NEXTEP.Common.Cryptography.Security.Decrypt(this.DefValue);
					}

					if (!string.IsNullOrEmpty(this.SettingValue))
					{
						this.SettingValue = NEXTEP.Common.Cryptography.Security.Decrypt(this.SettingValue);
					}
				}
				catch (Exception ex)
				{
					Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error Decrypting Setting!\n setting: {0}\n parentMulitValue: {1}\n Path: {2}", this.ID, this.ParentMultiValue, this.SearchPath));
					Log.Logger.Publish(ex);
				}
			}		

			jDefaultValues.Add(new JProperty(this.ID, this.DefValue));
			jSetValues.Add(new JProperty(this.ID, this.SettingValue));

			
        }

		public TxtSetting(XmlNode node, Panel parentPanel, int index, string id, MultiValueSetting parentMulti, ref JObject jSetValues, ref JObject jDefaultValues)
		{
			this.Index = index;
			this.UniqueId = id;
			this.ParentMultiValue = parentMulti;
			this.LoadBaseFromNode(node, parentPanel);

			if (this.Encrypted)
			{
				try
				{
					if (!string.IsNullOrEmpty(this.DefValue))
					{
						this.DefValue = NEXTEP.Common.Cryptography.Security.Decrypt(this.DefValue);
					}

					if (!string.IsNullOrEmpty(this.SettingValue))
					{
						this.SettingValue = NEXTEP.Common.Cryptography.Security.Decrypt(this.SettingValue);
					}
				}
				catch (Exception ex)
				{
					Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error Decrypting Setting!\n setting: {0}\n parentMulitValue: {1}\n Path: {2}", this.ID, this.ParentMultiValue, this.SearchPath));
					Log.Logger.Publish(ex);
				}
			}

			jDefaultValues.Add(new JProperty(this.ID, this.DefValue));
			jSetValues.Add(new JProperty(this.ID, this.SettingValue));
		}

		// created a new node
		public TxtSetting(XmlNode x, Panel panel, string id, MultiValueSetting multiValueSetting, string value)
		{
			// TODO: Complete member initialization
			this.UniqueId = id;
			this.ParentMultiValue = multiValueSetting;
			this.LoadBaseFromNode(x, panel);

			this.SaveJValues(value);
		}

		public override void SaveJValues(object value)
		{

			this.SettingValue = (string)value;

			if (this.ConfigSettingNode == null)
			{
				if (this.ConfigurationFile.SelectSingleNode(this.SearchPath) != null)
				{
					ConfigSettingNode = this.ConfigurationFile.SelectSingleNode(this.SearchPath);
				}
				else if (!string.IsNullOrEmpty(this.NewElement))
				{
					XmlReader xmlr = XmlReader.Create(new System.IO.StringReader(this.NewElement));
					XmlNode tempNode = this.ConfigurationFile.OwnerDocument.ReadNode(xmlr);
					if (ConfigurationFile.SelectSingleNode(AddNewSearchPath) != null)
					{
						ConfigurationFile.SelectSingleNode(AddNewSearchPath).AppendChild(tempNode);
						ConfigSettingNode = tempNode;
					}
				}
			}

			if (this.Encrypted && !string.IsNullOrEmpty(this.SettingValue))
			{
				try
				{
					this.SettingValue = NEXTEP.Common.Cryptography.Security.Encrypt(this.SettingValue);
				}
				catch (Exception ex)
				{
					Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Error Encrypting Setting!\n setting: {0}\n parentMulitValue: {1}\n Path: {2}", this.ID, this.ParentMultiValue, this.SearchPath));
					Log.Logger.Publish(ex);
				}
			}

			try
			{
                if (this.ConfigSettingNode != null)
                {
                    if (!string.IsNullOrEmpty(AttributeName))
                    {
                        if (this.ConfigSettingNode.Attributes[this.AttributeName] != null)
                        {
                            this.ConfigSettingNode.Attributes[this.AttributeName].Value = this.SettingValue;
                        }
                        else
                        {
                            XmlAttribute tempattr = this.ConfigurationFile.OwnerDocument.CreateAttribute(this.AttributeName);
                            tempattr.Value = this.SettingValue;
                            this.ConfigSettingNode.Attributes.Append(tempattr);
                        }
                    }
                    else
                    {
                        this.ConfigSettingNode.InnerText = this.SettingValue;
                    }
                }
			}
			catch (Exception ex)
			{
				Log.Logger.Publish(Log.LogLevel.Informational, string.Format("Configuration Node is Null! Error Saving Setting!\n setting: {0}, Value: {1}\n parentMulitValue: {2}\n Path: {3}", this.ID, (string)value, this.ParentMultiValue, this.SearchPath));
				Log.Logger.Publish(ex);
				//throw ex;
			}
		}
    }
}
