using System;
using System.Xml;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace NEXTEP.Gateway.Common.SystemManagement
{
    class BoolSetting : BaseSetting
    {
        public BoolSetting(XmlNode elem, Panel parentPanel, ref JObject jSetValues, ref JObject jDefaultValues)
        {
            this.LoadBaseFromNode(elem, parentPanel);
            bool tdef;
            if (bool.TryParse(this.DefValue, out tdef))
            {
                jDefaultValues.Add(new JProperty(this.ID, tdef));
            }
            else
            {
                tdef = false;
                jDefaultValues.Add(new JProperty(this.ID, tdef));
            }

            bool tset;
            if (bool.TryParse(this.SettingValue, out tset))
            {
                jSetValues.Add(new JProperty(this.ID, tset));
            }
            else {
                jSetValues.Add(new JProperty(this.ID, tdef));
            }
        }

        public BoolSetting(XmlNode node, Panel parentPanel, int index, string id, MultiValueSetting parentMulti, ref JObject jSetValues, ref JObject jDefaultValues)
        {
            this.Index = index;
            this.UniqueId = id;
            this.ParentMultiValue = parentMulti;
            this.LoadBaseFromNode(node, parentPanel);

            bool tdef;
            if (bool.TryParse(this.DefValue, out tdef))
            {
                jDefaultValues.Add(new JProperty(this.ID, tdef));
            }
            else
            {
                tdef = false;
                jDefaultValues.Add(new JProperty(this.ID, tdef));
            }

            bool tset;
            if (bool.TryParse(this.SettingValue, out tset))
            {
                jSetValues.Add(new JProperty(this.ID, tset));
            }
            else
            {
                jSetValues.Add(new JProperty(this.ID, tdef));
            }
        }

        public BoolSetting(XmlNode x, Panel panel, string id, MultiValueSetting multiValueSetting, string value)
        {
            this.UniqueId = id;
            this.ParentMultiValue = multiValueSetting;
            this.LoadBaseFromNode(x, panel);
            this.SaveJValues(value);
        }

        public override void SaveJValues(object value)
        {
            bool tempBool;

            if (bool.TryParse((string)value, out tempBool))
            {
                this.SettingValue = tempBool.ToString().ToLower();
            }
            else
            {
                this.SettingValue = ((string)value).ToLower();
            }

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

            try
            {
                if (this.ConfigSettingNode != null)
                {
                    if (!string.IsNullOrEmpty(AttributeName))
                    {
                        if (this.ConfigSettingNode.Attributes[this.AttributeName] != null)
                        {
                            this.ConfigSettingNode.Attributes[this.AttributeName].Value = this.SettingValue.ToLower();
                        }
                        else
                        {
                            XmlAttribute tempattr = this.ConfigurationFile.OwnerDocument.CreateAttribute(this.AttributeName);
                            tempattr.Value = this.SettingValue.ToLower();
                            this.ConfigSettingNode.Attributes.Append(tempattr);
                        }
                    }
                    else
                    {
                        this.ConfigSettingNode.InnerText = this.SettingValue.ToLower();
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
